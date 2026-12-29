using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Playables;

namespace FutPro.AnimationMeasurementLab
{
    /// <summary>
    /// Janela do Laborat�rio de Medi��o de Anima��es Humanoid.
    /// Menu: Tools > FutPro > Animation Measurement Lab
    ///
    /// Seguran�a:
    /// - Executado exclusivamente no Editor (sandbox).
    /// - N�o modifica FBXs originais.
    /// - N�o corrige anima\u00e7\u00f5es.
    /// - N�o ativa Root Motion (applyRootMotion=false preservado).
    /// - N�o altera o prefab Player_Sandbox.
    /// - N�o modifica a ferramenta Fase7I.4.
    /// - O preview \u00e9 uma inst\u00e2ncia tempor\u00e1ria e independente (HideFlags.HideAndDontSave).
    /// </summary>
    public class AnimationMeasurementLab : EditorWindow
    {
        private const string MenuPath = "Tools/FutPro/Animation Measurement Lab";

        // Os quatro clips da Descoberta 2 / planejamento 7I.7
        private static readonly string[] TargetClipNames = new[]
        {
            "Jog Forward Diagonal_Humanoid_Test",
            "Run_sprint_Humanoid_Test",
            "Jog Strafe Right_Humanoid_Test",
            "Jog Backward Diagonal_Humanoid_Test"
        };

        private Vector2 _scroll;
        private AnimationClip[] _clips = new AnimationClip[4];
        private Avatar _avatar;
        private GameObject _previewObject;
        private Animator _previewAnimator;
        private bool _previewReady;

        // Estado de reprodu��o
        private bool _isPlaying;
        private float _playSpeed = 1f;
        private int _currentFrame = 0;
        private int _totalFrames = 0;
        private float _playTime = 0f;
        private double _lastUpdateTime;

        // �ndice do clip atualmente visualizado
        private int _currentClipIndex = 0;

        // Op��es de visualiza��o
        private bool _showMarkers = true;
        private bool _showRootTrajectory = true;
        private bool _showStanceIntervals = true;
        private bool _showFootTrajectories = true;

        // Modo de an�lise
        private MeasurementMode _analysisMode = MeasurementMode.ClipAnalysis;
        private Vector3 _simulatedExternalVelocity = Vector3.zero;
        private float _simulatedExternalSpeed = 0f;

        // Refer�ncia de ch�o
        private GroundReference _groundReference;
        private bool _useExplicitGround = false;
        private float _explicitGroundY = 0f;

        // Resultados
        private List<ClipMeasurementResult> _results = new List<ClipMeasurementResult>();
        private bool _analysisDone;
        private string _analysisStatus = "Nenhuma an\u00e1lise executada ainda.";

        [MenuItem(MenuPath, priority = 100)]
        private static void OpenWindow()
        {
            var window = GetWindow<AnimationMeasurementLab>("Animation Measurement Lab");
            window.minSize = new Vector2(750, 550);
            window.Show();
        }

        private void OnEnable()
        {
            LoadTargetClips();
            _avatar = FindAvatarInProject();
            _lastUpdateTime = EditorApplication.timeSinceStartup;

            // Garantir que n�o haja preview objeto �\u00f3rf\u00e3o deixado para tr�s
            CleanupPreview();
        }

        private void OnDisable()
        {
            _isPlaying = false;
            CleanupPreview();
        }

        private void OnDestroy()
        {
            _isPlaying = false;
            CleanupPreview();
        }

        private void Update()
        {
            if (!_isPlaying || !_previewReady) return;

            double now = EditorApplication.timeSinceStartup;
            float delta = (float)(now - _lastUpdateTime);
            _lastUpdateTime = now;

            _playTime += delta * _playSpeed;

            if (_totalFrames > 0 && _clips[_currentClipIndex] != null)
            {
                float clipLen = _clips[_currentClipIndex].length;
                if (clipLen > 0f)
                {
                    float t = _playTime % clipLen;
                    _currentFrame = Mathf.FloorToInt(t / clipLen * (_totalFrames - 1));
                    if (_currentFrame < 0) _currentFrame = 0;
                    if (_currentFrame >= _totalFrames) _currentFrame = _totalFrames - 1;
                }
            }

            Repaint();
        }

        private void OnGUI()
        {
            EditorGUILayout.Space(10);
            EditorGUILayout.LabelField("FUTPRO MOBILE — Fase 7I.7", EditorStyles.boldLabel);
            EditorGUILayout.LabelField("Laborat�rio de Medi��o de Anima\u00e7\u00f5es Humanoid", EditorStyles.miniBoldLabel);
            EditorGUILayout.Space(5);

            DrawPreviewStatus();
            EditorGUILayout.Space(5);

            DrawClipSelection();
            EditorGUILayout.Space(5);

            DrawAnalysisMode();
            EditorGUILayout.Space(5);

            DrawPlaybackControls();
            EditorGUILayout.Space(5);

            DrawGroundReference();
            EditorGUILayout.Space(5);

            DrawAnalysisSection();
            EditorGUILayout.Space(5);

            DrawResults();

            // Registro para desenho na SceneView
            if (_showMarkers || _showRootTrajectory || _showStanceIntervals || _showFootTrajectories)
            {
                SceneView.duringSceneGui -= OnSceneGui;
                SceneView.duringSceneGui += OnSceneGui;
            }
            else
            {
                SceneView.duringSceneGui -= OnSceneGui;
            }
        }

        private void DrawPreviewStatus()
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("0. Inst\u00e2ncia do Player_Sandbox (Preview)", EditorStyles.boldLabel);

            if (_previewReady && _previewObject != null && _previewAnimator != null)
            {
                EditorGUILayout.LabelField("Status: Preview ativo (inst\u00e2ncia tempor\u00e1ria)", EditorStyles.miniLabel);
                EditorGUILayout.LabelField($"Animator: applyRootMotion = {_previewAnimator.applyRootMotion}", EditorStyles.miniLabel);
                EditorGUILayout.LabelField($"Avatar: {(_previewAnimator.avatar != null ? _previewAnimator.avatar.name : "n�o atribu�do")}", EditorStyles.miniLabel);
                if (GUILayout.Button("Recriar Preview", GUILayout.Width(100)))
                {
                    CleanupPreview();
                    CreatePreview();
                }
            }
            else
            {
                EditorGUILayout.LabelField("Status: Preview n�o inicializado", EditorStyles.miniLabel);
                if (GUILayout.Button("Criar Preview do Player_Sandbox", GUILayout.Height(24)))
                {
                    CreatePreview();
                }
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawClipSelection()
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("1. Selecionar os quatro clips Humanoid", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Analise individualmente: Jog Forward Diagonal_Humanoid_Test, Run_sprint_Humanoid_Test, " +
                "Jog Strafe Right_Humanoid_Test, Jog Backward Diagonal_Humanoid_Test. " +
                "N�o utilize o preview KinemIQ como evid\u00eancia.", MessageType.Info);

            for (int i = 0; i < 4; i++)
            {
                EditorGUILayout.BeginHorizontal();
                _clips[i] = (AnimationClip)EditorGUILayout.ObjectField(
                    $"Clip {i + 1}", _clips[i], typeof(AnimationClip), false);
                if (_clips[i] != null)
                {
                    var path = AssetDatabase.GetAssetPath(_clips[i]);
                    var guid = AssetDatabase.AssetPathToGUID(path);
                    EditorGUILayout.LabelField($"[{guid}] {path}", EditorStyles.miniLabel, GUILayout.Width(300));
                }
                EditorGUILayout.EndHorizontal();
            }

            _avatar = (Avatar)EditorGUILayout.ObjectField("Avatar Humanoid", _avatar, typeof(Avatar), false);

            if (GUILayout.Button("Localizar clips automaticamente"))
                LoadTargetClips();

            EditorGUILayout.EndVertical();
        }

        private void DrawAnalysisMode()
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("2. Modo de an�lise", EditorStyles.boldLabel);

            _analysisMode = (MeasurementMode)EditorGUILayout.EnumPopup("Modo", _analysisMode);

            if (_analysisMode == MeasurementMode.GameplaySimulation)
            {
                EditorGUILayout.HelpBox(
                    "Modo B: Simula��o de gameplay. Informe uma velocidade externa de deslocamento " +
                    "do jogador. As m�tricas de sliding s�o estimativas de simula��o, n�o medi��o direta.",
                    MessageType.Info);

                _simulatedExternalSpeed = EditorGUILayout.FloatField("Velocidade externa (m/s)", _simulatedExternalSpeed);
                _simulatedExternalSpeed = Mathf.Max(0f, _simulatedExternalSpeed);

                // Dire��o: X (lateral) e Z (frente/tr�s)
                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField("Dire��o", GUILayout.Width(70));
                var dirX = EditorGUILayout.FloatField("X (lateral)", 0f, GUILayout.Width(100));
                var dirZ = EditorGUILayout.FloatField("Z (frente/tr�s)", 1f, GUILayout.Width(100));
                EditorGUILayout.EndHorizontal();

                var dir = new Vector3(dirX, 0f, dirZ).normalized;
                _simulatedExternalVelocity = dir * _simulatedExternalSpeed;
            }
            else
            {
                EditorGUILayout.HelpBox(
                    "Modo A: An�lise do clip no personagem Humanoid. Avalia o movimento dos p�s " +
                    "separando as transforma��es do Root.", MessageType.Info);
                _simulatedExternalVelocity = Vector3.zero;
                _simulatedExternalSpeed = 0f;
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawPlaybackControls()
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("3. Controles de reprodu��o (visual lab)", EditorStyles.boldLabel);

            bool canPlay = _previewReady && _clips[_currentClipIndex] != null;
            EditorGUI.BeginDisabledGroup(!canPlay);
            if (GUILayout.Button(_isPlaying ? "Pausar" : "Reproduzir", GUILayout.Width(90)))
                _isPlaying = !_isPlaying;
            EditorGUI.EndDisabledGroup();

            if (GUILayout.Button("Reiniciar", GUILayout.Width(80)))
            {
                _isPlaying = false;
                _playTime = 0f;
                _currentFrame = 0;
            }

            if (GUILayout.Button("Frame anterior", GUILayout.Width(100)))
            {
                _isPlaying = false;
                _currentFrame = Mathf.Max(0, _currentFrame - 1);
            }

            if (GUILayout.Button("Frame seguinte", GUILayout.Width(100)))
            {
                _isPlaying = false;
                _currentFrame = Mathf.Min(_totalFrames - 1, _currentFrame + 1);
            }

            _playSpeed = EditorGUILayout.Slider("Velocidade", _playSpeed, 0f, 3f);
            _showMarkers = EditorGUILayout.Toggle("Marcadores visuais (p�s, quadril)", _showMarkers);
            _showRootTrajectory = EditorGUILayout.Toggle("Trajet\u00f3ria do Root", _showRootTrajectory);
            _showFootTrajectories = EditorGUILayout.Toggle("Trajet\u00f3rias dos p�s", _showFootTrajectories);
            _showStanceIntervals = EditorGUILayout.Toggle("Intervalos de apoio", _showStanceIntervals);

            if (_totalFrames > 0)
            {
                EditorGUILayout.LabelField($"Frame: {_currentFrame} / {Mathf.Max(0, _totalFrames - 1)}", EditorStyles.miniLabel);
                EditorGUILayout.LabelField($"Tempo: {_playTime:F3} s", EditorStyles.miniLabel);
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawGroundReference()
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("4. Refer�ncia de Ch�o", EditorStyles.boldLabel);

            _useExplicitGround = EditorGUILayout.Toggle("Usar calibra��o expl�cita do ch�o", _useExplicitGround);

            if (_useExplicitGround)
            {
                _explicitGroundY = EditorGUILayout.FloatField("Altura do ch�o (Y)", _explicitGroundY);
                _groundReference = new GroundReference
                {
                    estimatedGroundY = _explicitGroundY,
                    origin = DataOrigin.Estimated,
                    description = $"Calibra��o expl�cita: Y = {_explicitGroundY:F3} m (estimado, n�o confirmado por colisor)."
                };
            }
            else if (_groundReference != null)
            {
                EditorGUILayout.LabelField($"Origem: {_groundReference.origin}", EditorStyles.miniLabel);
                EditorGUILayout.LabelField($"Ch�o (Y): {_groundReference.estimatedGroundY:F3} m", EditorStyles.miniLabel);
                EditorGUILayout.LabelField(_groundReference.description, EditorStyles.wordWrappedLabel, GUILayout.ExpandWidth(true));
            }
            else
            {
                EditorGUILayout.LabelField("Nenhuma refer�ncia de ch�o dispon\u00edvel. Crie o Preview primeiro.", EditorStyles.miniLabel);
            }

            EditorGUILayout.EndVertical();
        }

        private void DrawAnalysisSection()
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("5. An\u00e1lise automatizada dos quatro clips", EditorStyles.boldLabel);

            bool allClipsAssigned = _clips.All(c => c != null);
            bool previewReady = _previewReady && _previewAnimator != null;
            bool canAnalyze = allClipsAssigned && previewReady && !_analysisDone;

            EditorGUI.BeginDisabledGroup(!canAnalyze);
            if (GUILayout.Button("Analisar os quatro clips agora", GUILayout.Height(30)))
                RunAnalysis();
            EditorGUI.EndDisabledGroup();

            if (!allClipsAssigned)
                EditorGUILayout.HelpBox("Atribua os quatro clips antes de analisar.", MessageType.Warning);
            else if (!previewReady)
                EditorGUILayout.HelpBox("Crie o Preview do Player_Sandbox antes de analisar.", MessageType.Warning);
            else if (_analysisDone)
                EditorGUILayout.HelpBox("An\u00e1lise conclu\u00edda. Verifique os resultados abaixo e os relat�rios gerados.", MessageType.Info);

            EditorGUILayout.LabelField(_analysisStatus, EditorStyles.wordWrappedLabel);
            EditorGUILayout.EndVertical();
        }

        private void DrawResults()
        {
            EditorGUILayout.BeginVertical("box");
            EditorGUILayout.LabelField("6. Resultados", EditorStyles.boldLabel);

            if (!_analysisDone || _results.Count == 0)
            {
                EditorGUILayout.HelpBox("Execute a an\u00e1lise para ver os resultados.", MessageType.Info);
                EditorGUILayout.EndVertical();
                return;
            }

            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            foreach (var r in _results)
            {
                EditorGUILayout.BeginVertical("box");
                EditorGUILayout.LabelField(r.clipName, EditorStyles.boldLabel);

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"Modo: {r.mode}", GUILayout.Width(90));
                EditorGUILayout.LabelField($"Dura\u00e7\u00e3o: {r.clipLength:F4} s", GUILayout.Width(110));
                EditorGUILayout.LabelField($"FPS: {r.frameRate:F1}", GUILayout.Width(60));
                EditorGUILayout.LabelField($"Amostras: {r.sampleCount}", GUILayout.Width(80));
                EditorGUILayout.LabelField($"Root disp: {r.rootDisplacementMagnitude:F3} m", GUILayout.Width(100));
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"Ciclo fechado: {(r.cycleIsClosed ? "sim" : "n\u00e3o")}", GUILayout.Width(110));
                EditorGUILayout.LabelField($"P� Esq apoio: {r.leftFootStanceFrameCount}", GUILayout.Width(100));
                EditorGUILayout.LabelField($"P� Dir apoio: {r.rightFootStanceFrameCount}", GUILayout.Width(100));
                EditorGUILayout.LabelField($"Conf. Esq: {r.leftFootContactConfidence}", GUILayout.Width(80));
                EditorGUILayout.LabelField($"Conf. Dir: {r.rightFootContactConfidence}", GUILayout.Width(80));
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"Sliding Esq: {(r.leftFootLikelySliding ? "SUSPEITO" : "n\u00e3o")}", GUILayout.Width(100));
                EditorGUILayout.LabelField($"Sliding Dir: {(r.rightFootLikelySliding ? "SUSPEITO" : "n\u00e3o")}", GUILayout.Width(100));
                EditorGUILayout.LabelField($"Erro ciclo raiz: {r.cycleClosureErrorRoot:F4} m", GUILayout.Width(130));
                EditorGUILayout.LabelField($"Erro ciclo p� Esq: {r.cycleClosureErrorLeftFoot:F4} m", GUILayout.Width(130));
                EditorGUILayout.LabelField($"Erro ciclo p� Dir: {r.cycleClosureErrorRightFoot:F4} m", GUILayout.Width(130));
                EditorGUILayout.EndHorizontal();

                EditorGUILayout.BeginHorizontal();
                EditorGUILayout.LabelField($"Ch�o Y: {r.groundReference.estimatedGroundY:F3} m ({r.groundReference.origin})", GUILayout.Width(200));
                EditorGUILayout.LabelField($"Hip range: {r.hipHeightRange:F3} m", GUILayout.Width(90));
                EditorGUILayout.EndHorizontal();

                if (r.limitations.Count > 0)
                {
                    EditorGUILayout.LabelField("Limitações:", EditorStyles.miniBoldLabel);
                    foreach (var lim in r.limitations)
                        EditorGUILayout.LabelField("- " + lim, EditorStyles.wordWrappedLabel, GUILayout.ExpandWidth(true));
                }

                if (r.unverifiedMetrics.Count > 0)
                {
                    EditorGUILayout.LabelField("N�o verificadas:", EditorStyles.miniBoldLabel);
                    foreach (var um in r.unverifiedMetrics)
                        EditorGUILayout.LabelField("- " + um, EditorStyles.wordWrappedLabel, GUILayout.ExpandWidth(true));
                }

                if (r.simulatedMetrics.Count > 0)
                {
                    EditorGUILayout.LabelField("Simuladas:", EditorStyles.miniBoldLabel);
                    foreach (var sm in r.simulatedMetrics)
                        EditorGUILayout.LabelField("- " + sm, EditorStyles.wordWrappedLabel, GUILayout.ExpandWidth(true));
                }

                EditorGUILayout.EndVertical();
                EditorGUILayout.Space(3);
            }

            EditorGUILayout.EndScrollView();

            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("Abrir pasta de relat�rios"))
                OpenReportsFolder();
            if (GUILayout.Button("Gerar relat�rio 7I.7.2"))
                Generate7I72Reports();
            if (GUILayout.Button("Limpar resultados"))
                ClearResults();
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.EndVertical();
        }

        // =====================================================================
        // Preview e amostragem
        // =====================================================================

        private void CreatePreview()
        {
            CleanupPreview();

            // Instanciar Player_Sandbox.prefab como preview tempor�rio
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/ExternalAnimationTests/Player_Sandbox.prefab");
            if (prefab == null)
            {
                Debug.LogError("[Fase7I7] Player_Sandbox.prefab n�o encontrado em Assets/ExternalAnimationTests/");
                _analysisStatus = "Player_Sandbox.prefab n�o encontrado.";
                return;
            }

            _previewObject = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            if (_previewObject == null)
            {
                Debug.LogError("[Fase7I7] Falha ao instanciar Player_Sandbox.prefab.");
                _analysisStatus = "Falha ao instanciar Player_Sandbox.prefab.";
                return;
            }

            _previewObject.name = "Player_Sandbox_Preview";
            _previewObject.hideFlags = HideFlags.HideAndDontSave;

            _previewAnimator = _previewObject.GetComponentInChildren<Animator>();
            if (_previewAnimator == null)
            {
                Debug.LogError("[Fase7I7] Player_Sandbox n�o possui Animator.");
                _analysisStatus = "Player_Sandbox n�o possui Animator.";
                CleanupPreview();
                return;
            }

            _previewAnimator.applyRootMotion = false;
            _previewAnimator.cullingMode = AnimatorCullingMode.AlwaysAnimate;

            // Usar Avatar do prefab se n�o houver um atribu�do
            if (_avatar == null && _previewAnimator.avatar != null)
                _avatar = _previewAnimator.avatar;

            if (_avatar != null)
                _previewAnimator.avatar = _avatar;

            _previewReady = true;

            // Estimar refer�ncia de ch�o
            _groundReference = AnimationClipAnalyzer.EstimateGroundReference(_previewObject, _previewAnimator);

            Debug.Log($"[Fase7I7] Preview criado: {_previewObject.name}, Animator: {_previewAnimator.name}, applyRootMotion=false");
            _analysisStatus = "Preview criado. Atribua os clips e execute a an\u00e1lise.";
        }

        private void CleanupPreview()
        {
            if (_previewObject != null)
            {
                DestroyImmediate(_previewObject);
                _previewObject = null;
            }
            _previewAnimator = null;
            _previewReady = false;
        }

        // =====================================================================
        // Análise
        // =====================================================================

        private void LoadTargetClips()
        {
            for (int i = 0; i < TargetClipNames.Length; i++)
            {
                var found = FindAssetByName<AnimationClip>(TargetClipNames[i]);
                if (found != null && _clips[i] == null)
                    _clips[i] = found;
            }

            if (_avatar == null)
                _avatar = FindAvatarInProject();
        }

        private static T FindAssetByName<T>(string name) where T : UnityEngine.Object
        {
            var guids = AssetDatabase.FindAssets($"t:{typeof(T).Name} {name}");
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var asset = AssetDatabase.LoadAssetAtPath<T>(path);
                if (asset != null && asset.name.Contains(name))
                    return asset;
            }
            return null;
        }

        private static Avatar FindAvatarInProject()
        {
            var avatars = Resources.FindObjectsOfTypeAll<Avatar>();
            foreach (var a in avatars)
            {
                if (!string.IsNullOrEmpty(a.name) && a.isValid)
                    return a;
            }
            return null;
        }

        private void RunAnalysis()
        {
            CleanupPreview();
            CreatePreview();

            if (!_previewReady) return;

            _results.Clear();
            _analysisDone = false;
            _analysisStatus = "Analisando clips...";

            foreach (var clip in _clips)
            {
                if (clip == null) continue;
                try
                {
                    var result = AnimationClipAnalyzer.Analyze(
                        clip,
                        _previewObject,
                        _previewAnimator,
                        _groundReference,
                        _analysisMode,
                        _simulatedExternalVelocity);
                    _results.Add(result);
                }
                catch (Exception ex)
                {
                    Debug.LogError($"[Fase7I7] Erro ao analisar {clip.name}: {ex.Message}");
                    _analysisStatus = $"Erro ao analisar {clip.name}: {ex.Message}";
                }
            }

            // Atualizar refer�ncia de ch�o com base nos dados amostrados (se estimado)
            if (_groundReference != null && _groundReference.origin != DataOrigin.Measured && _results.Count > 0)
            {
                var allFrames = new List<FrameMeasurement>();
                foreach (var r in _results)
                    allFrames.AddRange(r.frames);
                AnimationClipAnalyzer.EstimateGroundFromSampledFrames(allFrames, _groundReference);
            }

            if (_results.Count > 0)
            {
                MeasurementReportGenerator.GenerateAll(_results);
                _analysisDone = true;
                _analysisStatus = $"An\u00e1lise conclu\u00edda: {_results.Count} clip(es) processado(s). Relat�rios em Assets/ExternalAnimationTests/Reports/Fase7I/MeasurementLab/";
                Debug.Log("[Fase7I7] " + _analysisStatus);
            }
            else
            {
                _analysisStatus = "Nenhum clip foi analisado.";
            }
        }

        private void Generate7I72Reports()
        {
            if (_results.Count == 0)
            {
                EditorUtility.DisplayDialog("Nenhum Dado", "Execute a an\u00e1lise primeiro.", "OK");
                return;
            }

            var reportsDir = MeasurementReportGenerator.GetReportPath("");
            Directory.CreateDirectory(reportsDir);

            // Fase7I7_2_Results.json
            var json = JsonUtility.ToJson(new LabReport
            {
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                unityVersion = Application.unityVersion,
                projectPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..")),
                clips = _results,
                overallConclusion = BuildOverallConclusion(_results),
                globalLimitations = BuildGlobalLimitations(_results)
            }, true);
            File.WriteAllText(Path.Combine(reportsDir, "Fase7I7_2_Results.json"), json, Encoding.UTF8);

            // Fase7I7_2_Validation.md
            var md = BuildValidationMarkdown(_results);
            File.WriteAllText(Path.Combine(reportsDir, "Fase7I7_2_Validation.md"), md, Encoding.UTF8);

            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("Relat�rios 7I.7.2",
                $"Gerados em:\n{reportsDir}", "OK");
            Debug.Log($"[Fase7I7] Relat�rios 7I.7.2 gerados em {reportsDir}");
        }

        private string BuildOverallConclusion(List<ClipMeasurementResult> results)
        {
            var sb = new StringBuilder();
            var clipsWithSliding = results.FindAll(c => c.leftFootLikelySliding || c.rightFootLikelySliding);
            var clipsWithOpenCycle = results.FindAll(c => !c.cycleIsClosed);
            var clipsWithLowConfidence = results.FindAll(c => c.leftFootContactConfidence == ContactConfidence.Low || c.rightFootContactConfidence == ContactConfidence.Low);

            sb.AppendLine($"Foram analisados {results.Count} clips Humanoid diretamente no Editor.");
            sb.AppendLine();

            if (clipsWithSliding.Count > 0)
                sb.AppendLine($"- {clipsWithSliding.Count} clip(s) apresenta(m) candidato a foot sliding.");
            if (clipsWithOpenCycle.Count > 0)
                sb.AppendLine($"- {clipsWithOpenCycle.Count} clip(s) n�o fecha o ciclo.");
            if (clipsWithLowConfidence.Count > 0)
                sb.AppendLine($"- {clipsWithLowConfidence.Count} clip(s) tem(em) confian�a baixa de contato.");

            if (clipsWithSliding.Count == 0 && clipsWithOpenCycle.Count == 0 && clipsWithLowConfidence.Count == 0)
                sb.AppendLine("- Nenhum ind�cio relevante detectado nos clips analisados.");

            return sb.ToString();
        }

        private List<string> BuildGlobalLimitations(List<ClipMeasurementResult> results)
        {
            var list = new List<string>
            {
                "Posi��es mundiais dos p�s lidas via Animator.GetBoneTransform() ap�s AnimationMode.SampleAnimationClip.",
                "Ch�o obtido de CharacterController/Collider quando dispon\u00edvel; estimado por altura m�nima dos p�s caso contr\u00e1rio.",
                "applyRootMotion=false preservado; n�o h� ativa\u00e7\u00e3o autom\u00e1tica de Root Motion.",
                "Preview KinemIQ n�o utilizado como evid\u00eancia.",
                "M�tricas do Modo B s�o estimativas de simula��o, n�o medi��o direta."
            };
            return list;
        }

        private string BuildValidationMarkdown(List<ClipMeasurementResult> results)
        {
            var sb = new StringBuilder();
            sb.AppendLine("# Fase 7I.7.2 — Validação de Análise de Animações Humanoid");
            sb.AppendLine();
            sb.AppendLine($"Gerado em: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine($"Unity: {Application.unityVersion}");
            sb.AppendLine();

            sb.AppendLine("## Clips Analisados");
            sb.AppendLine();
            sb.AppendLine("| Clip | Modo | Duraçăo (s) | FPS | Amostras | Ch�o Y | Root Disp. (m) | Ciclo | Sliding Esq. | Sliding Dir. | Conf. Esq. | Conf. Dir. |");
            sb.AppendLine("|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|");

            foreach (var c in results)
            {
                sb.Append($"| {c.clipName} | {c.mode} | {c.clipLength:F4} | {c.frameRate:F1} | {c.sampleCount} | {c.groundReference.estimatedGroundY:F3} | {c.rootDisplacementMagnitude:F3} | {(c.cycleIsClosed ? "sim" : "n\u00e3o")} | {(c.leftFootLikelySliding ? "SUSPEITO" : "n\u00e3o")} | {(c.rightFootLikelySliding ? "SUSPEITO" : "n\u00e3o")} | {c.leftFootContactConfidence} | {c.rightFootContactConfidence} |");
                sb.AppendLine();
            }

            sb.AppendLine();
            sb.AppendLine("## Detalhes por Clip");
            sb.AppendLine();

            foreach (var c in results)
            {
                sb.AppendLine($"### {c.clipName}");
                sb.AppendLine($"- **Caminho:** {c.clipAssetPath}");
                sb.AppendLine($"- **GUID:** {c.clipGUID}");
                sb.AppendLine($"- **FBX:** {c.fbxName} ({c.fbxAssetPath})");
                sb.AppendLine($"- **GUID FBX:** {c.fbxGUID}");
                sb.AppendLine($"- **Avatar:** {c.avatarName} ({c.avatarGUID})");
                sb.AppendLine($"- **Modo:** {c.mode}");
                if (c.mode == MeasurementMode.GameplaySimulation)
                    sb.AppendLine($"- **Velocidade externa simulada:** {c.simulatedExternalSpeed:F3} m/s");
                sb.AppendLine($"- **Duraçăo:** {c.clipLength:F4} s (AnimationClip.length)");
                sb.AppendLine($"- **Frame rate:** {c.frameRate:F2} FPS");
                sb.AppendLine($"- **Amostras:** {c.sampleCount}");
                sb.AppendLine($"- **Root start:** ({c.rootPositionStart.x:F3}, {c.rootPositionStart.y:F3}, {c.rootPositionStart.z:F3})");
                sb.AppendLine($"- **Root end:** ({c.rootPositionEnd.x:F3}, {c.rootPositionEnd.y:F3}, {c.rootPositionEnd.z:F3})");
                sb.AppendLine($"- **Deslocamento Root:** {c.rootDisplacementMagnitude:F3} m (X: {c.rootDisplacementX:F3}, Z: {c.rootDisplacementZ:F3})");
                sb.AppendLine($"- **Ciclo fechado:** {c.cycleIsClosed}");
                sb.AppendLine($"- **Erro ciclo raiz:** {c.cycleClosureErrorRoot:F4} m");
                sb.AppendLine($"- **Erro ciclo p� esquerdo:** {c.cycleClosureErrorLeftFoot:F4} m");
                sb.AppendLine($"- **Erro ciclo p� direito:** {c.cycleClosureErrorRightFoot:F4} m");
                sb.AppendLine($"- **Quadril — m\u00edn:** {c.hipHeightMin:F3} m, **m\u00e1x:** {c.hipHeightMax:F3} m, **range:** {c.hipHeightRange:F3} m");
                sb.AppendLine($"- **Refer�ncia ch�o:** {c.groundReference.origin} — Y = {c.groundReference.estimatedGroundY:F3} m");
                sb.AppendLine($"- **P� esquerdo:** {c.leftFootStanceFrameCount} apoio / {c.leftFootSwingFrameCount} balanço — sliding m\u00e1x {c.maxLeftFootStanceDisplacement:F4} m — conf. {c.leftFootContactConfidence}");
                sb.AppendLine($"- **P� direito:** {c.rightFootStanceFrameCount} apoio / {c.rightFootSwingFrameCount} balanço — sliding m\u00e1x {c.maxRightFootStanceDisplacement:F4} m — conf. {c.rightFootContactConfidence}");

                if (c.limitations.Count > 0)
                {
                    sb.AppendLine("- **Limitaçőes:**");
                    foreach (var lim in c.limitations)
                        sb.AppendLine($"  - {lim}");
                }

                sb.AppendLine();
            }

            sb.AppendLine("## Classificaçăo dos Dados");
            sb.AppendLine();
            sb.AppendLine("- **Medido:** via AnimationMode.SampleAnimationClip + Animator.GetBoneTransform() (posiçőes mundiais reais ap�s retargeting Humanoid).");
            sb.AppendLine("- **Estimado:** ch�o por altura m\u00ednima dos p\u00e9s quando n\u00e3o h\u00e1 CharacterController/Collider.");
            sb.AppendLine("- **Simulado (Modo B):** estimativa matem\u00e1tica com velocidade externa; n\u00e3o \u00e9 medi\u00e7\u00e3o direta de gameplay.");
            sb.AppendLine("- **N\u00e3o dispon\u00edvel:** osso/asset n\u00e3o encontrado.");
            sb.AppendLine("- **Inconclusivo:** abaixo do limiar de confian\u00ea.");

            sb.AppendLine();
            sb.AppendLine("---");
            sb.AppendLine("*Fase 7I.7.2 — Validação — FUTPRO MOBILE — Sem correção de animações*");

            return sb.ToString();
        }

        // =====================================================================
        // SceneView visualization
        // =====================================================================

        private void OnSceneGui(SceneView sceneView)
        {
            if (_results == null || _results.Count == 0 || _currentClipIndex >= _results.Count)
                return;

            var result = _results[_currentClipIndex];
            if (result.frames == null || result.frames.Count == 0)
                return;

            int frame = Mathf.Clamp(_currentFrame, 0, result.frames.Count - 1);
            var fr = result.frames[frame];

            Handles.color = Color.yellow;
            if (_showRootTrajectory && result.frames.Count > 1)
            {
                for (int i = 1; i < result.frames.Count; i++)
                {
                    Handles.DrawLine(result.frames[i - 1].rootPosition, result.frames[i].rootPosition);
                }
                Handles.DrawSolidDisc(fr.rootPosition, Vector3.up, 0.05f);
            }

            if (_showMarkers)
            {
                // Quadril
                Handles.color = Color.cyan;
                Handles.DrawSolidDisc(fr.hipPosition, Vector3.up, 0.04f);

                // P\u00e9 esquerdo
                Handles.color = fr.leftFootPhase == FootPhase.Stance ? Color.green : Color.red;
                Handles.DrawSolidDisc(fr.leftFootWorldPosition, Vector3.up, 0.045f);

                // P\u00e9 direito
                Handles.color = fr.rightFootPhase == FootPhase.Stance ? Color.green : Color.red;
                Handles.DrawSolidDisc(fr.rightFootWorldPosition, Vector3.up, 0.045f);

                // Altura dos p�s atr�s do ch�o estimado
                Handles.color = new Color(1f, 1f, 1f, 0.4f);
                Handles.DrawLine(fr.leftFootWorldPosition, fr.leftFootWorldPosition + Vector3.down * fr.leftFootHeight);
                Handles.DrawLine(fr.rightFootWorldPosition, fr.rightFootWorldPosition + Vector3.down * fr.rightFootHeight);
            }

            if (_showStanceIntervals)
            {
                Handles.color = new Color(0f, 1f, 0f, 0.2f);
                var intervals = fr.leftFootPhase == FootPhase.Stance
                    ? result.leftFootStanceIntervals
                    : result.rightFootStanceIntervals;
                if (intervals != null)
                {
                    foreach (var iv in intervals)
                    {
                        if (frame >= iv.startFrame && frame <= iv.endFrame)
                        {
                            var footPos = fr.leftFootPhase == FootPhase.Stance
                                ? fr.leftFootWorldPosition
                                : fr.rightFootWorldPosition;
                            Handles.DrawSolidDisc(footPos, Vector3.up, 0.07f);
                        }
                    }
                }
            }

            Handles.color = Color.white;
        }

        // =====================================================================
        // Helpers
        // =====================================================================

        private void ClearResults()
        {
            _results.Clear();
            _analysisDone = false;
            _analysisStatus = "Resultados limpos.";
        }

        private static void OpenReportsFolder()
        {
            var fullPath = Path.GetFullPath(MeasurementReportGenerator.GetReportPath(""));
            if (Directory.Exists(fullPath))
                System.Diagnostics.Process.Start("explorer.exe", fullPath);
            else
                Debug.LogWarning("[Fase7I7] Pasta de relat�rios n�o encontrada.");
        }
    }
}
