using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.AnimationMode;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace FutPro.AnimationMeasurementLab
{
    /// <summary>
    /// Analisa AnimationClips Humanoid utilizando amostragem real no Unity Editor.
    ///
    /// Utiliza AnimationMode.SampleAnimationClip para avaliar o clip em um GameObject
    /// com Animator + Avatar Humanoid, e l� as transforma��es mundiais dos ossos via
    /// Animator.GetBoneTransform(). N�o modifica FBXs, n�o ativa Root Motion,
    /// n�o altera o prefab Player_Sandbox.
    /// </summary>
    public static class AnimationClipAnalyzer
    {
        // =====================================================================
        // Limiares de contato (configur�veis)
        // =====================================================================
        public const float ContactHeightThreshold = 0.025f;   // 2,5 cm do ch�o = prov�vel apoio
        public const float ContactVerticalVelThreshold = 0.15f; // m/s
        public const int MinStanceFrames = 2;                 // m\u00ednimo frames consecutivos para apoio
        public const float SlideThreshold = 0.015f;           // 1,5 cm deslocamento horizontal durante apoio

        // Histerese para evitar alternancia incorreta apoio/balan�o
        public const float HysteresisHeightMargin = 0.005f;   // 0,5 cm de margem
        public const float HysteresisVelMargin = 0.05f;       // 0,05 m/s de margem

        // =====================================================================
        // Ponto de entrada principal
        // =====================================================================

        /// <summary>
        /// Analisa um clip completamente utilizando amostragem Humanoid real.
        /// </summary>
        /// <param name="clip">AnimationClip a ser analisado.</param>
        /// <param name="previewObject">GameObject tempor\u00e1rio com Animator + Avatar Humanoid (Player_Sandbox instanciado).</param>
        /// <param name="animator">Animator do previewObject.</param>
        /// <param name="groundReference">Refer�ncia de ch�o (pode ser null, ser� estimada).</param>
        /// <param name="mode">Modo de an�lise (ClipAnalysis ou GameplaySimulation).</param>
        /// <param name="simulatedExternalVelocity">Velocidade externa simulada (apenas Modo B).</param>
        public static ClipMeasurementResult Analyze(
            AnimationClip clip,
            GameObject previewObject,
            Animator animator,
            GroundReference groundReference = null,
            MeasurementMode mode = MeasurementMode.ClipAnalysis,
            Vector3 simulatedExternalVelocity = default(Vector3))
        {
            var result = new ClipMeasurementResult
            {
                clipName = clip.name,
                clipAssetPath = AssetDatabase.GetAssetPath(clip),
                clipGUID = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(clip)),
                avatarName = animator.avatar != null ? animator.avatar.name : "n�o atribu\u00eddo",
                avatarGUID = animator.avatar != null ? AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(animator.avatar)) : "n�o dispon\u00edvel",
                clipLength = clip.length,
                frameRate = clip.frameRate,
                sampleCount = Mathf.CeilToInt(clip.length * clip.frameRate),
                applyRootMotion = false, // preserva a configura��o do gameplay
                mode = mode,
                simulatedExternalSpeed = simulatedExternalVelocity.magnitude,
                limitations = new List<string>(),
                unverifiedMetrics = new List<string>(),
                simulatedMetrics = new List<string>()
            };

            // --- Dados do FBX de origem ---
            var fbx = TryFindSourceFbx(clip);
            result.fbxName = fbx != null ? fbx.name : "n\u00e3o encontrado";
            result.fbxAssetPath = fbx != null ? AssetDatabase.GetAssetPath(fbx) : "n\u00e3o dispon\u00edvel";
            result.fbxGUID = fbx != null ? AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(fbx)) : "n\u00e3o dispon\u00edvel";
            if (fbx == null)
                result.limitations.Add("FBX de origem n\u00e3o localizado para este clip.");

            // --- AnimatorController do clip (se houver) ---
            var controller = AnimationUtility.GetAnimationClipSettings(clip) != null
                ? TryFindControllerForClip(clip)
                : null;
            result.animatorControllerPath = controller != null ? AssetDatabase.GetAssetPath(controller) : "n�o dispon\u00edvel";

            // --- Curvas de Root Transform (para relat�rio de compatibilidade FBX vs Humanoid) ---
            var rootPosBindings = FindCurveBindings(clip, new[] { "m_RootPosition", "Root Transform Position", "rootPosition", "m_LocalPosition" }, new[] { "" });
            result.hasRootTransformPositionCurves = rootPosBindings.Count > 0;
            var rootRotBindings = FindCurveBindings(clip, new[] { "m_RootRotation", "Root Transform Rotation", "rootRotation", "m_LocalEulerAnglesRaw" }, new[] { "" });
            result.hasRootTransformRotationCurves = rootRotBindings.Count > 0;

            if (!result.hasRootTransformPositionCurves)
                result.limitations.Add("Curvas de posi\u00e7\u00e3o do Root n\u00e3o encontradas no clip (curvas de anima\u00e7\u00e3o legacy).");
            if (!result.hasRootTransformRotationCurves)
                result.limitations.Add("Curvas de rota\u00e7\u00e3o do Root n\u00e3o encontradas no clip (curvas de anima\u00e7\u00e3o legacy).");

            // --- Refer�ncia de ch�o ---
            if (groundReference != null)
                result.groundReference = groundReference;
            else
                result.groundReference = EstimateGroundReference(previewObject, animator);

            // --- Amostragem por frame ---
            int totalFrames = result.sampleCount;
            if (totalFrames < 2) totalFrames = 2;

            var frames = new List<FrameMeasurement>(totalFrames);
            float dt = totalFrames > 1 ? clip.length / (totalFrames - 1) : 0f;

            // Bone transforms (cacheados)
            Transform hipBone = animator.GetBoneTransform(HumanBodyBones.Hips);
            Transform leftFootBone = animator.GetBoneTransform(HumanBodyBones.LeftFoot);
            Transform rightFootBone = animator.GetBoneTransform(HumanBodyBones.RightFoot);
            Transform leftToesBone = animator.GetBoneTransform(HumanBodyBones.LeftToes);
            Transform rightToesBone = animator.GetBoneTransform(HumanBodyBones.RightToes);

            if (hipBone == null)
                result.limitations.Add("Osso Hips n\u00e3o encontrado no Avatar Humanoid.");
            if (leftFootBone == null)
                result.limitations.Add("Osso LeftFoot n\u00e3o encontrado no Avatar Humanoid.");
            if (rightFootBone == null)
                result.limitations.Add("Osso RightFoot n\u00e3o encontrado no Avatar Humanoid.");

            // Primeiro passe: amostrar o clip em cada frame e ler transforma��es reais
            for (int i = 0; i < totalFrames; i++)
            {
                float t = i * dt;
                float nt = totalFrames > 1 ? (float)i / (totalFrames - 1) : 0f;

                // Amostrar o clip no GameObject no instante t
                // Isso atualiza as transforma��es de todos os ossos da hierarquia
                AnimationMode.SampleAnimationClip(previewObject, clip, t);

                // Forçar atualização do Animator para ler poses retargetadas
                animator.Update(0f);

                var frame = new FrameMeasurement
                {
                    frameIndex = i,
                    time = t,
                    normalizedTime = nt,
                    mode = mode,
                    simulatedExternalVelocity = simulatedExternalVelocity
                };

                // Root (posi��o do GameObject raiz do Animator)
                frame.rootPosition = animator.transform.position;
                frame.rootRotation = animator.transform.rotation;
                frame.rootEulerAngles = animator.transform.eulerAngles;
                frame.rootOrigin = DataOrigin.Measured;

                // Quadril (posi��o mundial real do osso ap�s retargeting)
                if (hipBone != null)
                {
                    frame.hipPosition = hipBone.position;
                    frame.hipOrigin = DataOrigin.Measured;
                }
                else
                {
                    frame.hipPosition = frame.rootPosition;
                    frame.hipOrigin = DataOrigin.NotAvailable;
                }

                // P� esquerdo (posi��o mundial real)
                if (leftFootBone != null)
                {
                    frame.leftFootWorldPosition = leftFootBone.position;
                    frame.leftFootOrigin = DataOrigin.Measured;
                }
                else
                {
                    frame.leftFootWorldPosition = frame.rootPosition;
                    frame.leftFootOrigin = DataOrigin.NotAvailable;
                }

                // P� direito (posi��o mundial real)
                if (rightFootBone != null)
                {
                    frame.rightFootWorldPosition = rightFootBone.position;
                    frame.rightFootOrigin = DataOrigin.Measured;
                }
                else
                {
                    frame.rightFootWorldPosition = frame.rootPosition;
                    frame.rightFootOrigin = DataOrigin.NotAvailable;
                }

                // Posi��o local dos p�s (relativa ao pai imediato do osso)
                if (leftFootBone != null)
                    frame.leftFootLocalPosition = leftFootBone.localPosition;
                if (rightFootBone != null)
                    frame.rightFootLocalPosition = rightFootBone.localPosition;

                // Altura dos p�s em rela��o ao ch�o
                frame.leftFootHeight = frame.leftFootWorldPosition.y - result.groundReference.estimatedGroundY;
                frame.rightFootHeight = frame.rightFootWorldPosition.y - result.groundReference.estimatedGroundY;

                frames.Add(frame);
            }

            // Segundo passe: velocidades, fases, deslocamentos
            for (int i = 0; i < totalFrames; i++)
            {
                var fr = frames[i];
                float prevDt = i > 0 ? fr.time - frames[i - 1].time : 0f;

                // Velocidade do personagem (Root)
                if (i > 0 && prevDt > 0f)
                {
                    fr.characterVelocity = (fr.rootPosition - frames[i - 1].rootPosition) / prevDt;
                    fr.characterSpeed = fr.characterVelocity.magnitude;
                }

                // Velocidade dos p�s (mundo)
                if (i > 0 && prevDt > 0f)
                {
                    fr.leftFootVelocity = (fr.leftFootWorldPosition - frames[i - 1].leftFootWorldPosition) / prevDt;
                    fr.rightFootVelocity = (fr.rightFootWorldPosition - frames[i - 1].rightFootWorldPosition) / prevDt;

                    // Velocidade relativa ao personagem (subtrai movimento do Root)
                    fr.leftFootVelocityRelative = fr.leftFootVelocity - fr.characterVelocity;
                    fr.rightFootVelocityRelative = fr.rightFootVelocity - fr.characterVelocity;
                }

                frames[i] = fr;
            }

            // Terceiro passe: classificar fases de apoio com histerese
            ClassifyFootPhasesWithHysteresis(frames, result.groundReference.estimatedGroundY);

            // Quarto passe: detectar intervalos de apoio
            DetectStanceIntervals(frames, result, FootSide.Left);
            DetectStanceIntervals(frames, result, FootSide.Right);

            // Quinto passe: deslocamento durante apoio (sliding candidato)
            ComputeStanceDisplacement(frames, result);

            // Raiz: posi\u00e7\u00e3o inicial/final e deslocamento
            if (frames.Count > 0)
            {
                result.rootPositionStart = frames[0].rootPosition;
                result.rootPositionEnd = frames[frames.Count - 1].rootPosition;
                result.rootRotationStart = frames[0].rootRotation;
                result.rootRotationEnd = frames[frames.Count - 1].rootRotation;
                var disp = result.rootPositionEnd - result.rootPositionStart;
                result.rootDisplacementMagnitude = disp.magnitude;
                result.rootDisplacementX = disp.x;
                result.rootDisplacementZ = disp.z;
            }

            // Fechamento de ciclo
            ComputeCycleClosure(frames, result);

            // Altura do quadril
            ComputeHipHeightRange(frames, result);

            // Contagem de frames por fase
            CountFootPhases(frames, result);

            // Incerteza e confian�a de contato
            ComputeContactConfidence(frames, result);

            // Se Modo B (simula��o), marcar m�tricas simuladas
            if (mode == MeasurementMode.GameplaySimulation)
            {
                result.simulatedMetrics.Add($"Modo B: velocidade externa simulada = {result.simulatedExternalSpeed:F3} m/s");
                result.simulatedMetrics.Add("Deslocamento dos p�s durante apoio inclui contribui\u00e7\u00e3o da velocidade externa simulada.");
                result.simulatedMetrics.Add("M�tricas de sliding s�o estimativas de simula��o, n�o medi��o direta de gameplay.");
            }

            result.frames = frames;
            return result;
        }

        // =====================================================================
        // Helpers privados
        // =====================================================================

        private enum FootSide { Left, Right }

        private static GroundReference EstimateGroundReference(GameObject previewObject, Animator animator)
        {
            var ground = new GroundReference();

            // Procurar CharacterController no previewObject
            var cc = previewObject.GetComponent<CharacterController>();
            if (cc != null)
            {
                ground.hasCharacterController = true;
                ground.characterControllerHeight = cc.height;
                ground.characterControllerCenter = cc.center;
                ground.pivotY = cc.transform.position.y;
                // Ch�o estimado: p� do CharacterController (base = pivot - height/2 + center.y)
                ground.estimatedGroundY = cc.transform.position.y - cc.height / 2f + cc.center.y;
                ground.origin = DataOrigin.Measured;
                ground.description = $"CharacterController: height={cc.height:F3}, center={cc.center:F3}, pivotY={cc.transform.position.y:F3}, groundY={ground.estimatedGroundY:F3}";
                return ground;
            }

            // Procurar Collider no previewObject ou filhos
            var collider = previewObject.GetComponentInChildren<Collider>();
            if (collider != null)
            {
                ground.hasCollider = true;
                var bounds = collider.bounds;
                ground.pivotY = previewObject.transform.position.y;
                ground.estimatedGroundY = bounds.min.y;
                ground.origin = DataOrigin.Measured;
                ground.description = $"Collider: {collider.GetType().Name}, bounds.min.y={bounds.min.y:F3}, pivotY={ground.pivotY:F3}";
                return ground;
            }

            // Fallback: estimativa baseada na altura m�nima dos ossos de p�
            ground.origin = DataOrigin.Estimated;
            ground.pivotY = previewObject.transform.position.y;
            ground.estimatedGroundY = previewObject.transform.position.y; // ser� sobrescrito na an�lise
            ground.description = "Nenhum CharacterController/Collider encontrado. Ch�o estimado pela altura m�nima dos p�s (estimado, n�o confirmado).";
            return ground;
        }

        private static void EstimateGroundFromSampledFrames(List<FrameMeasurement> frames, GroundReference ground)
        {
            if (ground.origin == DataOrigin.Measured) return; // j� tem refer�ncia confiavel

            float minFootY = float.MaxValue;
            foreach (var fr in frames)
            {
                minFootY = Mathf.Min(minFootY, fr.leftFootWorldPosition.y, fr.rightFootWorldPosition.y);
            }

            if (minFootY != float.MaxValue)
            {
                ground.estimatedGroundY = minFootY;
                ground.origin = DataOrigin.Estimated;
                ground.description = $"Ch�o estimado pela altura m�nima dos p�s amostrados: {minFootY:F3} m (estimado, n�o confirmado por colisor).";
            }
            else
            {
                ground.limitations = new List<string> { "N�o foi poss\u00edvel estimar o ch�o (sem dados de p�s)." };
            }
        }

        private static UnityEngine.Object TryFindSourceFbx(AnimationClip clip)
        {
            var path = AssetDatabase.GetAssetPath(clip);
            if (string.IsNullOrEmpty(path)) return null;

            var folder = Path.GetDirectoryName(path);
            var nameWithoutExt = Path.GetFileNameWithoutExtension(path);

            // Estrat\u00e9gia 1: mesmo nome sem sufixo _Humanoid_Test
            var baseName = nameWithoutExt.Replace("_Humanoid_Test", "");
            var candidate1 = Path.Combine(folder, baseName + ".fbx");
            var obj1 = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(candidate1);
            if (obj1 != null) return obj1;

            // Estrat\u00e9gia 2: qualquer .fbx na mesma pasta com nome semelhante
            var fbxGuids = AssetDatabase.FindAssets("t:fbx", new[] { folder });
            foreach (var guid in fbxGuids)
            {
                var fbxPath = AssetDatabase.GUIDToAssetPath(guid);
                var fbxName = Path.GetFileNameWithoutExtension(fbxPath);
                if (fbxName.Contains(baseName) || baseName.Contains(fbxName))
                {
                    var fbxObj = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(fbxPath);
                    if (fbxObj != null) return fbxObj;
                }
            }

            return null;
        }

        private static RuntimeAnimatorController TryFindControllerForClip(AnimationClip clip)
        {
            // Busca controllers que referenciam este clip
            var guids = AssetDatabase.FindAssets("t:RuntimeAnimatorController");
            foreach (var guid in guids)
            {
                var path = AssetDatabase.GUIDToAssetPath(guid);
                var controller = AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>(path);
                if (controller != null)
                {
                    // Verifica se o controller usa este clip (busca simplificada por nome)
                    var animatorController = controller as AnimatorController;
                    if (animatorController != null)
                    {
                        foreach (var layer in animatorController.layers)
                        {
                            var sm = layer.stateMachine;
                            foreach (var childState in sm.states)
                            {
                                var motion = childState.state.motion as AnimationClip;
                                if (motion != null && motion.name == clip.name)
                                    return controller;
                            }
                        }
                    }
                }
            }
            return null;
        }

        private static List<EditorCurveBinding> FindCurveBindings(AnimationClip clip, string[] propertyNameHints, string[] pathHints)
        {
            var result = new List<EditorCurveBinding>();
            var allBindings = AnimationUtility.GetCurveBindings(clip);
            foreach (var b in allBindings)
            {
                bool pathMatch = pathHints.Length == 0 ||
                    pathHints.Any(h => string.Equals(b.path, h, StringComparison.OrdinalIgnoreCase) ||
                                       b.path.Contains(h));
                bool propMatch = propertyNameHints.Any(h =>
                    b.propertyName.Contains(h, StringComparison.OrdinalIgnoreCase));
                if (pathMatch && propMatch)
                    result.Add(b);
            }
            return result;
        }

        private static void ClassifyFootPhasesWithHysteresis(List<FrameMeasurement> frames, float groundY)
        {
            // Primeiro passe: classifica��o bruta com histerese
            bool leftWasStance = false;
            bool rightWasStance = false;

            for (int i = 0; i < frames.Count; i++)
            {
                var fr = frames[i];

                // P\u00e9 esquerdo
                bool leftNearGround = fr.leftFootHeight <= ContactHeightThreshold + (leftWasStance ? HysteresisHeightMargin : 0f);
                bool leftLowVertVel = Mathf.Abs(fr.leftFootVelocity.y) <= ContactVerticalVelThreshold + (leftWasStance ? HysteresisVelMargin : 0f);
                bool leftCurrentlyStance = leftNearGround && leftLowVertVel;

                if (leftCurrentlyStance)
                    fr.leftFootPhase = FootPhase.Stance;
                else if (fr.leftFootHeight > ContactHeightThreshold * 2f + HysteresisHeightMargin)
                    fr.leftFootPhase = FootPhase.Swing;
                else
                    fr.leftFootPhase = FootPhase.Transition;

                leftWasStance = fr.leftFootPhase == FootPhase.Stance;

                // P\u00e9 direito
                bool rightNearGround = fr.rightFootHeight <= ContactHeightThreshold + (rightWasStance ? HysteresisHeightMargin : 0f);
                bool rightLowVertVel = Mathf.Abs(fr.rightFootVelocity.y) <= ContactVerticalVelThreshold + (rightWasStance ? HysteresisVelMargin : 0f);
                bool rightCurrentlyStance = rightNearGround && rightLowVertVel;

                if (rightCurrentlyStance)
                    fr.rightFootPhase = FootPhase.Stance;
                else if (fr.rightFootHeight > ContactHeightThreshold * 2f + HysteresisHeightMargin)
                    fr.rightFootPhase = FootPhase.Swing;
                else
                    fr.rightFootPhase = FootPhase.Transition;

                rightWasStance = fr.rightFootPhase == FootPhase.Stance;

                frames[i] = fr;
            }

            // Segundo passe: suavizar transi\u00f5es isoladas (filtro de 3 frames)
            for (int i = 1; i < frames.Count - 1; i++)
            {
                var f = frames[i];
                var prev = frames[i - 1];
                var next = frames[i + 1];

                if (f.leftFootPhase == FootPhase.Stance &&
                    prev.leftFootPhase == FootPhase.Swing &&
                    next.leftFootPhase == FootPhase.Swing)
                {
                    f.leftFootPhase = FootPhase.Transition;
                }
                if (f.rightFootPhase == FootPhase.Stance &&
                    prev.rightFootPhase == FootPhase.Swing &&
                    next.rightFootPhase == FootPhase.Swing)
                {
                    f.rightFootPhase = FootPhase.Transition;
                }

                frames[i] = f;
            }
        }

        private static void DetectStanceIntervals(List<FrameMeasurement> frames, ClipMeasurementResult result, FootSide side)
        {
            var intervals = new List<StanceInterval>();
            int start = -1;

            for (int i = 0; i < frames.Count; i++)
            {
                bool isStance = side == FootSide.Left
                    ? frames[i].leftFootPhase == FootPhase.Stance
                    : frames[i].rightFootPhase == FootPhase.Stance;

                if (isStance && start < 0)
                    start = i;
                else if (!isStance && start >= 0)
                {
                    int end = i - 1;
                    if (end - start + 1 >= MinStanceFrames)
                    {
                        intervals.Add(BuildStanceInterval(frames, start, end, side, result.groundReference));
                    }
                    start = -1;
                }
            }

            if (start >= 0)
            {
                int end = frames.Count - 1;
                if (end - start + 1 >= MinStanceFrames)
                    intervals.Add(BuildStanceInterval(frames, start, end, side, result.groundReference));
            }

            if (side == FootSide.Left)
                result.leftFootStanceIntervals = intervals;
            else
                result.rightFootStanceIntervals = intervals;
        }

        private static StanceInterval BuildStanceInterval(List<FrameMeasurement> frames, int start, int end, FootSide side, GroundReference ground)
        {
            var interval = new StanceInterval
            {
                startFrame = start,
                endFrame = end,
                startTime = frames[start].time,
                endTime = frames[end].time,
                duration = frames[end].time - frames[start].time,
                origin = DataOrigin.Measured,
                confidence = ContactConfidence.High
            };

            float maxVertVel = 0f;
            float heightSum = 0f;
            int count = 0;
            int transitionCount = 0;

            Vector3 footStartWorld = side == FootSide.Left
                ? frames[start].leftFootWorldPosition
                : frames[start].rightFootWorldPosition;

            for (int i = start; i <= end; i++)
            {
                var fr = frames[i];
                float footHeight = side == FootSide.Left ? fr.leftFootHeight : fr.rightFootHeight;
                float vertVel = side == FootSide.Left
                    ? Mathf.Abs(fr.leftFootVelocity.y)
                    : Mathf.Abs(fr.rightFootVelocity.y);

                maxVertVel = Mathf.Max(maxVertVel, vertVel);
                heightSum += footHeight;
                count++;

                if (side == FootSide.Left && fr.leftFootPhase == FootPhase.Transition) transitionCount++;
                if (side == FootSide.Right && fr.rightFootPhase == FootPhase.Transition) transitionCount++;
            }

            interval.avgFootHeight = count > 0 ? heightSum / count : 0f;
            interval.maxVerticalVelocity = maxVertVel;

            // Deslocamento horizontal do p� durante o apoio (em rela��o ao ch�o)
            Vector3 footEndWorld = side == FootSide.Left
                ? frames[end].leftFootWorldPosition
                : frames[end].rightFootWorldPosition;
            interval.horizontalDisplacementDuringStance = (footEndWorld - footStartWorld).magnitude;

            // Confian�a baseada na refer�ncia de ch�o e transi\u00f5es
            if (ground.origin != DataOrigin.Measured)
                interval.confidence = ContactConfidence.Medium;
            if (transitionCount > count * 0.3f)
                interval.confidence = ContactConfidence.Low;

            return interval;
        }

        private static void ComputeStanceDisplacement(List<FrameMeasurement> frames, ClipMeasurementResult result)
        {
            float maxLeft = 0f;
            float maxRight = 0f;

            foreach (var iv in result.leftFootStanceIntervals)
                maxLeft = Mathf.Max(maxLeft, iv.horizontalDisplacementDuringStance);
            foreach (var iv in result.rightFootStanceIntervals)
                maxRight = Mathf.Max(maxRight, iv.horizontalDisplacementDuringStance);

            result.maxLeftFootStanceDisplacement = maxLeft;
            result.maxRightFootStanceDisplacement = maxRight;

            // Sliding candidato: deslocamento durante apoio acima do limiar
            // Nota: no Modo B, isso inclui velocidade externa simulada
            result.leftFootLikelySliding = maxLeft > SlideThreshold;
            result.rightFootLikelySliding = maxRight > SlideThreshold;

            if (result.leftFootLikelySliding)
                result.unverifiedMetrics.Add($"P\u00e9 esquerdo: sliding candidato de {maxLeft:F3} m durante apoio.");
            if (result.rightFootLikelySliding)
                result.unverifiedMetrics.Add($"P\u00e9 direito: sliding candidato de {maxRight:F3} m durante apoio.");
        }

        private static void ComputeCycleClosure(List<FrameMeasurement> frames, ClipMeasurementResult result)
        {
            if (frames.Count < 2) return;

            var first = frames[0];
            var last = frames[frames.Count - 1];

            result.cycleClosureErrorRoot = (last.rootPosition - first.rootPosition).magnitude;
            result.cycleClosureErrorLeftFoot = (last.leftFootWorldPosition - first.leftFootWorldPosition).magnitude;
            result.cycleClosureErrorRightFoot = (last.rightFootWorldPosition - first.rightFootWorldPosition).magnitude;

            bool rootClosed = result.cycleClosureErrorRoot < 0.02f;
            bool feetClosed = result.cycleClosureErrorLeftFoot < 0.02f && result.cycleClosureErrorRightFoot < 0.02f;
            result.cycleIsClosed = rootClosed && feetClosed;
            result.cycleOrigin = DataOrigin.Measured;

            if (!result.cycleIsClosed)
                result.limitations.Add($"Ciclo n\u00e3o fechado: raiz {result.cycleClosureErrorRoot:F3} m, p� esquerdo {result.cycleClosureErrorLeftFoot:F3} m, p� direito {result.cycleClosureErrorRightFoot:F3} m.");
        }

        private static void ComputeHipHeightRange(List<FrameMeasurement> frames, ClipMeasurementResult result)
        {
            if (frames.Count == 0) return;

            float minHip = float.MaxValue;
            float maxHip = float.MinValue;

            foreach (var fr in frames)
            {
                minHip = Mathf.Min(minHip, fr.hipPosition.y);
                maxHip = Mathf.Max(maxHip, fr.hipPosition.y);
            }

            result.hipHeightMin = minHip;
            result.hipHeightMax = maxHip;
            result.hipHeightRange = maxHip - minHip;
        }

        private static void CountFootPhases(List<FrameMeasurement> frames, ClipMeasurementResult result)
        {
            int leftStance = 0, leftSwing = 0;
            int rightStance = 0, rightSwing = 0;

            foreach (var fr in frames)
            {
                if (fr.leftFootPhase == FootPhase.Stance) leftStance++;
                else if (fr.leftFootPhase == FootPhase.Swing) leftSwing++;

                if (fr.rightFootPhase == FootPhase.Stance) rightStance++;
                else if (fr.rightFootPhase == FootPhase.Swing) rightSwing++;
            }

            result.leftFootStanceFrameCount = leftStance;
            result.leftFootSwingFrameCount = leftSwing;
            result.rightFootStanceFrameCount = rightStance;
            result.rightFootSwingFrameCount = rightSwing;
        }

        private static void ComputeContactConfidence(List<FrameMeasurement> frames, ClipMeasurementResult result)
        {
            int leftTransition = 0, rightTransition = 0;
            foreach (var fr in frames)
            {
                if (fr.leftFootPhase == FootPhase.Transition) leftTransition++;
                if (fr.rightFootPhase == FootPhase.Transition) rightTransition++;
            }

            float total = frames.Count;
            result.leftFootContactUncertainty = total > 0 ? leftTransition / total : 1f;
            result.rightFootContactUncertainty = total > 0 ? rightTransition / total : 1f;

            // Confian�a do p� esquerdo
            if (result.groundReference.origin != DataOrigin.Measured)
                result.leftFootContactConfidence = ContactConfidence.Medium;
            else if (result.leftFootContactUncertainty > 0.3f)
                result.leftFootContactConfidence = ContactConfidence.Low;
            else if (result.leftFootContactUncertainty > 0.1f)
                result.leftFootContactConfidence = ContactConfidence.Medium;
            else
                result.leftFootContactConfidence = ContactConfidence.High;

            // Confian�a do p� direito
            if (result.groundReference.origin != DataOrigin.Measured)
                result.rightFootContactConfidence = ContactConfidence.Medium;
            else if (result.rightFootContactUncertainty > 0.3f)
                result.rightFootContactConfidence = ContactConfidence.Low;
            else if (result.rightFootContactUncertainty > 0.1f)
                result.rightFootContactConfidence = ContactConfidence.Medium;
            else
                result.rightFootContactConfidence = ContactConfidence.High;

            if (result.leftFootContactUncertainty > 0.3f)
                result.limitations.Add($"P� esquerdo: {result.leftFootContactUncertainty:P0} dos frames em transi\u00e7\u00e3o (contato incerto).");
            if (result.rightFootContactUncertainty > 0.3f)
                result.limitations.Add($"P� direito: {result.rightFootContactUncertainty:P0} dos frames em transi\u00e7\u00e3o (contato incerto).");
        }
    }
}
