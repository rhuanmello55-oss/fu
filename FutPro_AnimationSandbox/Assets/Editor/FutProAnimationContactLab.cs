using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace FutPro.EditorTools
{
    public sealed class FutProAnimationContactLab : EditorWindow
    {
        enum ContactPart { LeftFoot, RightFoot, Head, LeftHand, RightHand }
        enum Confidence { Low, Medium, High }

        [Serializable]
        sealed class ContactCandidate
        {
            public string fbx;
            public string clip;
            public string prefab;
            public float fps;
            public int frame;
            public float timeSeconds;
            public string bodyPart;
            public Vector3 observedPosition;
            public string observation;
            public string confidence;
        }

        [Serializable]
        sealed class CandidateFile { public List<ContactCandidate> candidates = new List<ContactCandidate>(); }

        sealed class BoneMarker
        {
            public string label;
            public HumanBodyBones bone;
            public Color color;
            public GameObject sphere;
            public LineRenderer direction;
            public Transform transform;
            public Vector3 previous;
            public Vector3 current;
            public bool available;
        }

        static readonly string[] AnimationFolders =
        {
            "Assets/Game/Animations/Players",
            "Assets/ExternalAnimationTests"
        };
        static readonly string[] PreviewPrefabPaths =
        {
            "Assets/ExternalAnimationTests/Player_Sandbox.prefab",
            "Assets/ExternalAnimationTests/Goalkeeper_Sandbox.prefab",
            "Assets/Resources/Player.prefab",
            "Assets/Resources/Goalkeeper.prefab"
        };

        GameObject selectedPrefab;
        AnimationClip selectedClip;
        GameObject ballPrefabCandidate;
        bool useLocatedBallPrefab;
        bool showBall = true;
        bool showBoneMarkers = true;
        bool playing;
        bool loopPlayback;
        float playbackSpeed = 0.25f;
        float sampleTime;
        int currentFrame;
        ContactPart contactPart;
        Confidence confidence = Confidence.Medium;
        string observation = "";
        string compatibilityMessage = "Selecione um prefab e um Animation Clip.";
        Vector3 ballPosition = new Vector3(0.35f, 0.22f, 0.8f);
        Vector3 ballRotation;
        float ballScale = 0.22f;
        Vector2 candidateScroll;
        readonly List<ContactCandidate> candidates = new List<ContactCandidate>();

        PreviewRenderUtility preview;
        GameObject previewCharacter;
        Animator previewAnimator;
        GameObject previewBall;
        Material markerMaterial;
        readonly List<Material> ownedMaterials = new List<Material>();
        PlayableGraph graph;
        AnimationClipPlayable clipPlayable;
        bool graphValid;
        double lastEditorTime;
        readonly List<BoneMarker> markers = new List<BoneMarker>();

        [MenuItem("Tools/FutPro/Animation Contact Lab")]
        static void OpenWindow()
        {
            var window = GetWindow<FutProAnimationContactLab>();
            window.titleContent = new GUIContent("FutPro Contact Lab");
            window.minSize = new Vector2(760f, 680f);
            window.Show();
        }

        void OnEnable()
        {
            titleContent = new GUIContent("FutPro Contact Lab");
            if (selectedPrefab == null)
            {
                foreach (var path in PreviewPrefabPaths)
                {
                    selectedPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                    if (selectedPrefab != null) break;
                }
            }
            FindBallPrefabCandidate();
            RebuildClipMenuSelection("Kick Soccerball");
            RebuildPreview();
            EditorApplication.update += EditorTick;
        }

        void OnDisable()
        {
            EditorApplication.update -= EditorTick;
            DisposePreview();
        }

        void OnGUI()
        {
            EditorGUILayout.LabelField("FUTPRO ANIMATION CONTACT LAB", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox("Preview isolado de uma cópia do prefab. O clip é reproduzido pelo Animator e Avatar desse prefab. A esfera é somente referência visual; nenhum contato é inferido ou gravado automaticamente.", MessageType.Info);

            DrawAssetSelection();
            DrawTimeline();
            DrawPreview();
            DrawBoneReadout();
            DrawBallControls();
            DrawCandidateControls();
        }

        void DrawAssetSelection()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Preview", EditorStyles.boldLabel);

            var prefab = (GameObject)EditorGUILayout.ObjectField("Personagem", selectedPrefab, typeof(GameObject), false);
            if (prefab != selectedPrefab)
            {
                selectedPrefab = prefab;
                RebuildPreview();
            }
            EditorGUILayout.HelpBox(selectedPrefab != null
                ? "Personagem carregado: " + selectedPrefab.name + " (" + AssetDatabase.GetAssetPath(selectedPrefab) + ")"
                : "Nenhum prefab de teste encontrado. Verifique Player_Sandbox.prefab e Goalkeeper_Sandbox.prefab em Assets/ExternalAnimationTests.",
                selectedPrefab != null ? MessageType.Info : MessageType.Error);

            var clipOptions = GetProjectClips();
            var clipNames = new string[clipOptions.Count];
            var selectedIndex = -1;
            for (var i = 0; i < clipOptions.Count; i++)
            {
                var path = AssetDatabase.GetAssetPath(clipOptions[i]);
                var importer = AssetImporter.GetAtPath(path) as ModelImporter;
                var rig = importer == null ? "anim" : importer.animationType.ToString();
                clipNames[i] = "[" + rig + "] " + path + " — " + clipOptions[i].name;
                if (clipOptions[i] == selectedClip) selectedIndex = i;
            }
            if (clipOptions.Count > 0)
            {
                var nextIndex = EditorGUILayout.Popup("Animation Clip", Mathf.Max(0, selectedIndex), clipNames);
                if (selectedClip != clipOptions[nextIndex]) SetClip(clipOptions[nextIndex]);
            }
            else
            {
                selectedClip = (AnimationClip)EditorGUILayout.ObjectField("Animation Clip", selectedClip, typeof(AnimationClip), false);
            }

            if (GUILayout.Button("Refresh clips (recursive)"))
            {
                AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
                RebuildClipMenuSelection(selectedClip != null ? selectedClip.name : "");
            }

            EditorGUILayout.LabelField("Ball prefab search", ballPrefabCandidate != null
                ? AssetDatabase.GetAssetPath(ballPrefabCandidate)
                : "Nenhum prefab de bola adequado encontrado; esfera de calibração disponível.");
            if (ballPrefabCandidate != null)
            {
                var nextUseLocatedBallPrefab = EditorGUILayout.Toggle("Usar prefab encontrado", useLocatedBallPrefab);
                if (nextUseLocatedBallPrefab != useLocatedBallPrefab)
                {
                    useLocatedBallPrefab = nextUseLocatedBallPrefab;
                    RebuildPreview();
                }
            }

            EditorGUILayout.HelpBox(compatibilityMessage, compatibilityMessage.StartsWith("OK:", StringComparison.Ordinal) ? MessageType.None : MessageType.Warning);
            EditorGUILayout.EndVertical();
        }

        void DrawTimeline()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Timeline", EditorStyles.boldLabel);

            using (new EditorGUI.DisabledScope(selectedClip == null || previewAnimator == null))
            {
                EditorGUILayout.BeginHorizontal();
                if (GUILayout.Button(playing ? "Pause" : "Play", GUILayout.Width(70f)))
                {
                    if (playing) playing = false;
                    else
                    {
                        if (currentFrame >= FrameCount - 1) SetFrame(0);
                        playing = true;
                        lastEditorTime = EditorApplication.timeSinceStartup;
                    }
                }
                if (GUILayout.Button("Stop", GUILayout.Width(70f)))
                {
                    playing = false;
                    SetFrame(0);
                }
                if (GUILayout.Button("◀ Frame", GUILayout.Width(85f))) StepFrame(-1);
                if (GUILayout.Button("Frame ▶", GUILayout.Width(85f))) StepFrame(1);
                loopPlayback = GUILayout.Toggle(loopPlayback, "Loop", "Button", GUILayout.Width(55f));
                playbackSpeed = EditorGUILayout.Slider("Speed", playbackSpeed, 0.05f, 2f);
                EditorGUILayout.EndHorizontal();

                var maxFrame = Mathf.Max(0, FrameCount - 1);
                EditorGUI.BeginChangeCheck();
                var nextFrame = EditorGUILayout.IntSlider("Frame", currentFrame, 0, maxFrame);
                if (EditorGUI.EndChangeCheck()) { playing = false; SetFrame(nextFrame); }

                var fps = selectedClip != null ? Mathf.Max(1f, selectedClip.frameRate) : 30f;
                var duration = selectedClip != null ? selectedClip.length : 0f;
                EditorGUILayout.LabelField("Time", $"{sampleTime:0.000} s / {duration:0.000} s");
                EditorGUILayout.LabelField("FPS / Total frames", $"{fps:0.##} / {FrameCount}");
            }
            EditorGUILayout.EndVertical();
        }

        void DrawPreview()
        {
            var rect = GUILayoutUtility.GetRect(100f, 300f, GUILayout.ExpandWidth(true));
            EditorGUI.DrawRect(rect, new Color(0.12f, 0.13f, 0.15f));
            if (preview == null || preview.camera == null || previewCharacter == null)
            {
                GUI.Label(rect, "Selecione Player.prefab ou Goalkeeper.prefab para iniciar o preview.", EditorStyles.centeredGreyMiniLabel);
                return;
            }

            preview.camera.rect = new Rect(0f, 0f, 1f, 1f);
            preview.camera.aspect = Mathf.Max(0.1f, rect.width / rect.height);
            preview.BeginPreview(rect, GUIStyle.none);
            preview.camera.Render();
            var image = preview.EndPreview();
            GUI.DrawTexture(rect, image, ScaleMode.StretchToFill, false);

            if (showBall && previewBall != null)
            {
                Handles.SetCamera(rect, preview.camera);
                EditorGUI.BeginChangeCheck();
                var nextPosition = Handles.PositionHandle(previewBall.transform.position, previewBall.transform.rotation);
                if (EditorGUI.EndChangeCheck())
                {
                    ballPosition = nextPosition;
                    previewBall.transform.position = nextPosition;
                    RefreshBoneReadout();
                    Repaint();
                }
                Handles.color = new Color(1f, 1f, 1f, 0.75f);
                foreach (var marker in markers)
                    if (marker.available) Handles.DrawLine(marker.current, previewBall.transform.position);
            }
        }

        void DrawBoneReadout()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField("Humanoid bones", EditorStyles.boldLabel);
            showBoneMarkers = EditorGUILayout.ToggleLeft("Show markers", showBoneMarkers, GUILayout.Width(110f));
            EditorGUILayout.EndHorizontal();

            if (previewAnimator == null || previewAnimator.avatar == null || !previewAnimator.avatar.isHuman)
            {
                EditorGUILayout.HelpBox("Avatar Humanoid válido indisponível; os ossos humanos não podem ser mapeados.", MessageType.Warning);
                EditorGUILayout.EndVertical();
                return;
            }

            foreach (var marker in markers)
            {
                var boneTransform = previewAnimator.GetBoneTransform(marker.bone);
                if (boneTransform == null)
                {
                    EditorGUILayout.LabelField(marker.label, "UNAVAILABLE on this Avatar");
                    continue;
                }
                var distance = previewBall != null ? Vector3.Distance(boneTransform.position, previewBall.transform.position) : float.NaN;
                var direction = marker.current - marker.previous;
                EditorGUILayout.LabelField(marker.label,
                    $"pos {FormatVector(boneTransform.position)}   Δ/frame {FormatVector(direction)}   ball {distance:0.000} m");
            }
            EditorGUILayout.EndVertical();
        }

        void DrawBallControls()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            showBall = EditorGUILayout.Toggle("Show test ball", showBall);
            if (previewBall != null) previewBall.SetActive(showBall);
            using (new EditorGUI.DisabledScope(!showBall || previewBall == null))
            {
                EditorGUI.BeginChangeCheck();
                ballPosition = EditorGUILayout.Vector3Field("Position", ballPosition);
                ballRotation = EditorGUILayout.Vector3Field("Rotation", ballRotation);
                ballScale = EditorGUILayout.Slider("Scale", ballScale, 0.04f, 1.2f);
                if (EditorGUI.EndChangeCheck()) ApplyBallTransform();
            }
            EditorGUILayout.EndVertical();
        }

        void DrawCandidateControls()
        {
            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.LabelField("Contact candidate", EditorStyles.boldLabel);
            contactPart = (ContactPart)EditorGUILayout.EnumPopup("Body part", contactPart);
            confidence = (Confidence)EditorGUILayout.EnumPopup("Confidence", confidence);
            observation = EditorGUILayout.TextField("Manual observation", observation);
            using (new EditorGUI.DisabledScope(selectedClip == null || previewAnimator == null))
            {
                if (GUILayout.Button("REGISTER CONTACT CANDIDATE")) RegisterCandidate();
            }

            EditorGUILayout.BeginHorizontal();
            EditorGUILayout.LabelField($"Registered candidates: {candidates.Count}", EditorStyles.miniLabel);
            if (GUILayout.Button("EXPORT CALIBRATION REPORT", GUILayout.Width(220f))) ExportReport();
            EditorGUILayout.EndHorizontal();

            candidateScroll = EditorGUILayout.BeginScrollView(candidateScroll, GUILayout.Height(105f));
            for (var i = 0; i < candidates.Count; i++)
            {
                var c = candidates[i];
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"{c.clip} | {c.bodyPart} | frame {c.frame} | {c.timeSeconds:0.000}s | {c.confidence}");
                if (GUILayout.Button("×", GUILayout.Width(24f))) { candidates.RemoveAt(i); i--; }
                EditorGUILayout.EndHorizontal();
            }
            EditorGUILayout.EndScrollView();
            EditorGUILayout.EndVertical();
        }

        int FrameCount
        {
            get
            {
                if (selectedClip == null) return 1;
                var fps = Mathf.Max(1f, selectedClip.frameRate);
                return Mathf.Max(1, Mathf.RoundToInt(selectedClip.length * fps) + 1);
            }
        }

        void EditorTick()
        {
            if (!playing || selectedClip == null || !graphValid) return;
            var now = EditorApplication.timeSinceStartup;
            var delta = Math.Max(0d, now - lastEditorTime);
            lastEditorTime = now;
            sampleTime += (float)delta * playbackSpeed;
            if (sampleTime >= selectedClip.length)
            {
                if (loopPlayback) sampleTime %= Mathf.Max(0.0001f, selectedClip.length);
                else { sampleTime = selectedClip.length; playing = false; }
            }
            currentFrame = Mathf.Clamp(Mathf.RoundToInt(sampleTime * Mathf.Max(1f, selectedClip.frameRate)), 0, FrameCount - 1);
            SampleCurrentTime();
            Repaint();
        }

        void StepFrame(int amount)
        {
            if (selectedClip == null) return;
            playing = false;
            SetFrame(Mathf.Clamp(currentFrame + amount, 0, FrameCount - 1));
        }

        void SetFrame(int frame)
        {
            if (selectedClip == null) return;
            currentFrame = Mathf.Clamp(frame, 0, FrameCount - 1);
            sampleTime = Mathf.Min(selectedClip.length, currentFrame / Mathf.Max(1f, selectedClip.frameRate));
            SampleCurrentTime();
            Repaint();
        }

        void SampleCurrentTime()
        {
            if (!graphValid) return;
            var previousTime = Mathf.Max(0f, sampleTime - 1f / Mathf.Max(1f, selectedClip.frameRate));
            clipPlayable.SetTime(previousTime);
            graph.Evaluate(0f);
            foreach (var marker in markers)
            {
                var bone = previewAnimator.GetBoneTransform(marker.bone);
                marker.previous = bone != null ? bone.position : Vector3.zero;
            }
            clipPlayable.SetTime(sampleTime);
            graph.Evaluate(0f);
            RefreshBoneReadout();
        }

        void RefreshBoneReadout()
        {
            if (previewAnimator == null) return;
            foreach (var marker in markers)
            {
                var bone = previewAnimator.GetBoneTransform(marker.bone);
                marker.available = bone != null;
                marker.transform = bone;
                if (!marker.available)
                {
                    if (marker.sphere != null) marker.sphere.SetActive(false);
                    if (marker.direction != null) marker.direction.enabled = false;
                    continue;
                }
                marker.current = bone.position;
                var visible = showBoneMarkers;
                marker.sphere.SetActive(visible);
                marker.sphere.transform.position = marker.current;
                if (marker.direction != null)
                {
                    marker.direction.enabled = visible;
                    marker.direction.SetPosition(0, marker.previous);
                    marker.direction.SetPosition(1, marker.current);
                }
            }
        }

        void SetClip(AnimationClip clip)
        {
            playing = false;
            selectedClip = clip;
            sampleTime = 0f;
            currentFrame = 0;
            RebuildPlayable();
            CheckCompatibility();
            SampleCurrentTime();
            Repaint();
        }

        void RebuildPreview()
        {
            playing = false;
            DisposePreview();
            if (selectedPrefab == null) { compatibilityMessage = "Selecione um prefab."; Repaint(); return; }

            try
            {
                preview = new PreviewRenderUtility(true);
                var instance = (GameObject)PrefabUtility.InstantiatePrefab(selectedPrefab);
                if (instance == null) instance = Instantiate(selectedPrefab);
                instance.name = selectedPrefab.name + "_ContactLabPreview";
                instance.hideFlags = HideFlags.HideAndDontSave;
                preview.AddSingleGO(instance);
                previewCharacter = instance;
                foreach (var behaviour in previewCharacter.GetComponentsInChildren<MonoBehaviour>(true)) behaviour.enabled = false;
                previewAnimator = previewCharacter.GetComponentInChildren<Animator>(true);
                if (previewAnimator == null)
                {
                    compatibilityMessage = "ERRO: o prefab não contém Animator. Não foi usado o modelo interno do FBX.";
                    Repaint();
                    return;
                }
                previewAnimator.applyRootMotion = false;
                previewAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;
                previewAnimator.runtimeAnimatorController = null;
                CreateMarkerObjects();
                CreateBallObject();
                FrameCamera();
                RebuildPlayable();
                CheckCompatibility();
                if (selectedClip != null) SetFrame(0);
            }
            catch (Exception ex)
            {
                compatibilityMessage = "ERRO ao criar preview isolado: " + ex.GetType().Name + ": " + ex.Message;
                DisposePreview();
            }
            Repaint();
        }

        void CreateMarkerObjects()
        {
            markers.Clear();
            markerMaterial = new Material(Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color") ?? Shader.Find("Standard"));
            markerMaterial.hideFlags = HideFlags.HideAndDontSave;
            ownedMaterials.Add(markerMaterial);
            AddMarker("Left Foot", HumanBodyBones.LeftFoot, new Color(0.2f, 0.85f, 1f));
            AddMarker("Right Foot", HumanBodyBones.RightFoot, new Color(0.2f, 1f, 0.35f));
            AddMarker("Head", HumanBodyBones.Head, new Color(1f, 0.85f, 0.15f));
            AddMarker("Left Hand", HumanBodyBones.LeftHand, new Color(1f, 0.3f, 0.75f));
            AddMarker("Right Hand", HumanBodyBones.RightHand, new Color(1f, 0.35f, 0.2f));
        }

        void AddMarker(string label, HumanBodyBones bone, Color color)
        {
            var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = "ContactLab_" + label;
            sphere.hideFlags = HideFlags.HideAndDontSave;
            var collider = sphere.GetComponent<Collider>();
            if (collider != null) DestroyImmediate(collider);
            sphere.transform.localScale = Vector3.one * 0.075f;
            var renderer = sphere.GetComponent<Renderer>();
            var material = new Material(markerMaterial) { hideFlags = HideFlags.HideAndDontSave };
            ownedMaterials.Add(material);
            SetMaterialColor(material, color);
            renderer.sharedMaterial = material;
            preview.AddSingleGO(sphere);

            var lineObject = new GameObject("ContactLab_Direction_" + label) { hideFlags = HideFlags.HideAndDontSave };
            var line = lineObject.AddComponent<LineRenderer>();
            line.useWorldSpace = true;
            line.positionCount = 2;
            line.startWidth = line.endWidth = 0.018f;
            line.sharedMaterial = material;
            line.startColor = line.endColor = color;
            preview.AddSingleGO(lineObject);
            markers.Add(new BoneMarker { label = label, bone = bone, color = color, sphere = sphere, direction = line });
        }

        void CreateBallObject()
        {
            GameObject ball;
            if (useLocatedBallPrefab && ballPrefabCandidate != null)
            {
                ball = (GameObject)PrefabUtility.InstantiatePrefab(ballPrefabCandidate);
                if (ball == null) ball = Instantiate(ballPrefabCandidate);
                foreach (var behaviour in ball.GetComponentsInChildren<MonoBehaviour>(true)) behaviour.enabled = false;
                foreach (var collider in ball.GetComponentsInChildren<Collider>(true)) collider.enabled = false;
                foreach (var body in ball.GetComponentsInChildren<Rigidbody>(true)) body.isKinematic = true;
            }
            else
            {
                ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                var collider = ball.GetComponent<Collider>();
                if (collider != null) DestroyImmediate(collider);
                var renderer = ball.GetComponent<Renderer>();
                if (renderer != null)
                {
                    var mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                    mat.hideFlags = HideFlags.HideAndDontSave;
                    ownedMaterials.Add(mat);
                    SetMaterialColor(mat, Color.white);
                    renderer.sharedMaterial = mat;
                }
            }
            ball.name = "ContactLab_TestBall";
            ball.hideFlags = HideFlags.HideAndDontSave;
            preview.AddSingleGO(ball);
            previewBall = ball;
            ApplyBallTransform();
        }

        void ApplyBallTransform()
        {
            if (previewBall == null) return;
            previewBall.transform.position = ballPosition;
            previewBall.transform.rotation = Quaternion.Euler(ballRotation);
            previewBall.transform.localScale = Vector3.one * ballScale;
            RefreshBoneReadout();
            Repaint();
        }

        void FrameCamera()
        {
            if (preview == null || previewCharacter == null) return;
            var renderers = previewCharacter.GetComponentsInChildren<Renderer>(true);
            var bounds = new Bounds(previewCharacter.transform.position, Vector3.one);
            var hasBounds = false;
            foreach (var renderer in renderers)
            {
                if (renderer == null) continue;
                if (!hasBounds) { bounds = renderer.bounds; hasBounds = true; }
                else bounds.Encapsulate(renderer.bounds);
            }
            var center = hasBounds ? bounds.center : previewCharacter.transform.position + Vector3.up;
            var size = hasBounds ? Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z) : 2f;
            preview.cameraFieldOfView = 30f;
            preview.camera.nearClipPlane = 0.01f;
            preview.camera.farClipPlane = Mathf.Max(50f, size * 20f);
            preview.camera.transform.position = center + new Vector3(size * 0.85f, size * 0.35f, size * 2.7f);
            preview.camera.transform.LookAt(center + Vector3.up * size * 0.02f);
        }

        void RebuildPlayable()
        {
            if (graphValid) graph.Destroy();
            graphValid = false;
            if (previewAnimator == null || selectedClip == null) return;
            try
            {
                graph = PlayableGraph.Create("FutPro Animation Contact Lab");
                graph.SetTimeUpdateMode(DirectorUpdateMode.Manual);
                clipPlayable = AnimationClipPlayable.Create(graph, selectedClip);
                clipPlayable.SetApplyFootIK(false);
                clipPlayable.SetApplyPlayableIK(false);
                var output = AnimationPlayableOutput.Create(graph, "Contact Lab Animator", previewAnimator);
                output.SetSourcePlayable(clipPlayable);
                graph.Play();
                graphValid = true;
            }
            catch (Exception ex)
            {
                compatibilityMessage = "ERRO ao conectar o clip ao Animator/Avatar: " + ex.GetType().Name + ": " + ex.Message;
                if (graph.IsValid()) graph.Destroy();
                graphValid = false;
            }
        }

        void CheckCompatibility()
        {
            if (previewAnimator == null)
            {
                compatibilityMessage = "ERRO: o prefab selecionado não possui Animator.";
                return;
            }
            if (previewAnimator.avatar == null)
            {
                compatibilityMessage = "ERRO: o Animator do prefab não tem Avatar associado.";
                return;
            }
            if (!previewAnimator.avatar.isValid)
            {
                compatibilityMessage = "ERRO: o Avatar do prefab é inválido.";
                return;
            }
            if (!previewAnimator.avatar.isHuman)
            {
                compatibilityMessage = "ERRO: o Avatar do prefab não é Humanoid; os clips Mixamo não serão retargetados.";
                return;
            }
            if (selectedClip == null)
            {
                compatibilityMessage = "Selecione um clip para validar a compatibilidade.";
                return;
            }
            var path = AssetDatabase.GetAssetPath(selectedClip);
            var importer = AssetImporter.GetAtPath(path) as ModelImporter;
            if (importer != null && importer.animationType != ModelImporterAnimationType.Human)
            {
                compatibilityMessage = $"ERRO: clip carregado de {path} está como {importer.animationType}, não Humanoid. Escolha a cópia *_Humanoid_Test.fbx.";
                return;
            }
            compatibilityMessage = "OK: clip Humanoid conectado ao Animator Humanoid. Origem: " + path + ". Confira visualmente o retarget antes de registrar contato.";
        }

        void RegisterCandidate()
        {
            var bone = previewAnimator != null && previewAnimator.avatar != null && previewAnimator.avatar.isHuman
                ? previewAnimator.GetBoneTransform(ToHumanBone(contactPart)) : null;
            if (bone == null)
            {
                compatibilityMessage = "ERRO: o osso selecionado não existe no Avatar deste prefab; candidato não foi registrado.";
                return;
            }

            candidates.Add(new ContactCandidate
            {
                fbx = AssetDatabase.GetAssetPath(selectedClip),
                clip = selectedClip.name,
                prefab = AssetDatabase.GetAssetPath(selectedPrefab),
                fps = selectedClip.frameRate,
                frame = currentFrame,
                timeSeconds = sampleTime,
                bodyPart = contactPart.ToString(),
                observedPosition = bone.position,
                observation = observation,
                confidence = confidence.ToString()
            });
        }

        void ExportReport()
        {
            var path = EditorUtility.SaveFilePanel("Export calibration report", Path.GetFullPath(Path.Combine(Application.dataPath, "..")), "futpro-contact-calibration.json", "json");
            if (string.IsNullOrEmpty(path)) return;
            var file = new CandidateFile { candidates = new List<ContactCandidate>(candidates) };
            File.WriteAllText(path, JsonUtility.ToJson(file, true));
            EditorUtility.RevealInFinder(path);
        }

        void FindBallPrefabCandidate()
        {
            ballPrefabCandidate = null;
            var ids = AssetDatabase.FindAssets("t:Prefab");
            foreach (var id in ids)
            {
                var path = AssetDatabase.GUIDToAssetPath(id);
                var name = Path.GetFileNameWithoutExtension(path);
                if (name.IndexOf("ball", StringComparison.OrdinalIgnoreCase) < 0 &&
                    name.IndexOf("soccerball", StringComparison.OrdinalIgnoreCase) < 0 &&
                    name.IndexOf("football", StringComparison.OrdinalIgnoreCase) < 0) continue;
                ballPrefabCandidate = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (ballPrefabCandidate != null) return;
            }
        }

        void RebuildClipMenuSelection(string preferredName)
        {
            var clips = GetProjectClips();
            if (clips.Count == 0) { selectedClip = null; return; }
            var match = clips.Find(c => string.Equals(Path.GetFileNameWithoutExtension(AssetDatabase.GetAssetPath(c)), preferredName, StringComparison.OrdinalIgnoreCase));
            if (match == null)
                match = clips.Find(c => string.Equals(c.name, preferredName, StringComparison.OrdinalIgnoreCase));
            if (match == null) match = clips[0];
            SetClip(match);
        }

        static List<AnimationClip> GetProjectClips()
        {
            var result = new List<AnimationClip>();
            var guids = new HashSet<string>();
            foreach (var folder in AnimationFolders)
            {
                foreach (var guid in AssetDatabase.FindAssets("t:Model", new[] { folder }))
                    guids.Add(guid);
                foreach (var guid in AssetDatabase.FindAssets("t:AnimationClip", new[] { folder }))
                    guids.Add(guid);
            }
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                if (!path.EndsWith(".fbx", StringComparison.OrdinalIgnoreCase) && !path.EndsWith(".anim", StringComparison.OrdinalIgnoreCase)) continue;
                var assets = AssetDatabase.LoadAllAssetsAtPath(path);
                foreach (var asset in assets)
                {
                    var clip = asset as AnimationClip;
                    if (clip != null && !clip.name.StartsWith("__preview__", StringComparison.OrdinalIgnoreCase) && !result.Contains(clip))
                        result.Add(clip);
                }
                if (assets.Length == 0)
                {
                    var directClip = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
                    if (directClip != null && !result.Contains(directClip))
                        result.Add(directClip);
                }
            }
            result.Sort((a, b) => string.Compare(a.name, b.name, StringComparison.OrdinalIgnoreCase));
            return result;
        }

        void DisposePreview()
        {
            if (graphValid && graph.IsValid()) graph.Destroy();
            graphValid = false;
            previewAnimator = null;
            previewCharacter = null;
            previewBall = null;
            markers.Clear();
            if (preview != null)
            {
                preview.Cleanup();
                preview = null;
            }
            foreach (var material in ownedMaterials)
                if (material != null) DestroyImmediate(material);
            ownedMaterials.Clear();
            markerMaterial = null;
        }

        static HumanBodyBones ToHumanBone(ContactPart part)
        {
            switch (part)
            {
                case ContactPart.LeftFoot: return HumanBodyBones.LeftFoot;
                case ContactPart.RightFoot: return HumanBodyBones.RightFoot;
                case ContactPart.Head: return HumanBodyBones.Head;
                case ContactPart.LeftHand: return HumanBodyBones.LeftHand;
                default: return HumanBodyBones.RightHand;
            }
        }

        static string FormatVector(Vector3 value) => $"({value.x:0.000}, {value.y:0.000}, {value.z:0.000})";

        static void SetMaterialColor(Material material, Color color)
        {
            if (material == null) return;
            if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", color);
            if (material.HasProperty("_Color")) material.SetColor("_Color", color);
        }
    }
}
