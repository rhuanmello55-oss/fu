using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace FutPro.AnimationMeasurementLab
{
    /// <summary>
    /// Analisa um AnimationClip lendo curvas diretamente do Unity (Editor only).
    /// N�o modifica o FBX, n�o ativa Root Motion, n�o altera o prefab Player_Sandbox.
    /// </summary>
    public static class AnimationClipAnalyzer
    {
        // Limiares de contato (configur�veis)
        public const float ContactHeightThreshold = 0.025f;   // 2,5 cm do ch�o estimado = prov�vel apoio
        public const float ContactVerticalVelThreshold = 0.15f; // m/s
        public const int MinStanceFrames = 2;                 // m\u00ednimo de frames consecutivos para considerar apoio
        public const float SlideThreshold = 0.015f;           // 1,5 cm de deslocamento horizontal durante apoio = sliding candidato

        /// <summary>
        /// Analisa um clip completamente.
        /// </summary>
        public static ClipMeasurementResult Analyze(AnimationClip clip, Avatar avatar = null)
        {
            var result = new ClipMeasurementResult
            {
                clipName = clip.name,
                clipAssetPath = AssetDatabase.GetAssetPath(clip),
                avatarName = avatar != null ? avatar.name : "n�o atribu\u00eddo",
                clipLength = clip.length,
                frameRate = clip.frameRate,
                sampleCount = Mathf.CeilToInt(clip.length * clip.frameRate),
                applyRootMotion = false, // preserva a configura\u00e7\u00e3o do gameplay; n�o alteramos
                limitations = new List<string>(),
                unverifiedMetrics = new List<string>()
            };

            // --- Dados do FBX / asset ---
            var fbx = TryFindSourceFbx(clip);
            result.fbxName = fbx != null ? fbx.name : "n\u00e3o encontrado";
            result.fbxAssetPath = fbx != null ? AssetDatabase.GetAssetPath(fbx) : "n\u00e3o dispon\u00edvel";

            if (fbx == null)
                result.limitations.Add("FBX de origem n\u00e3o localizado para este clip.");

            // --- Curvas de Root Transform ---
            var rootPosBindings = FindCurveBindings(clip, new[]
            {
                "m_RootPosition", "Root Transform Position", "rootPosition", "m_LocalPosition"
            }, new[] { "" }); // path vazio = root do clip
            result.hasRootTransformPositionCurves = rootPosBindings.Count > 0;

            var rootRotBindings = FindCurveBindings(clip, new[]
            {
                "m_RootRotation", "Root Transform Rotation", "rootRotation", "m_LocalEulerAnglesRaw"
            }, new[] { "" });
            result.hasRootTransformRotationCurves = rootRotBindings.Count > 0;

            if (!result.hasRootTransformPositionCurves)
                result.limitations.Add("Curvas de posi\u00e7\u00e3o do Root n\u00e3o encontradas no clip.");
            if (!result.hasRootTransformRotationCurves)
                result.limitations.Add("Curvas de rota\u00e7\u00e3o do Root n\u00e3o encontradas no clip.");

            // --- Curvas de quadril e p\u00e9s ---
            var hipBindings = FindCurveBindings(clip, new[] { "m_LocalPosition" }, new[]
            {
                "Hips", "hips", "Pelvis", "pelvis", "m_Hips", "Hip"
            });
            var leftFootBindings = FindCurveBindings(clip, new[] { "m_LocalPosition" }, new[]
            {
                "LeftFoot", "leftfoot", "LeftFoot", "LeftToes", "LeftToe", "LeftFootIndex"
            });
            var rightFootBindings = FindCurveBindings(clip, new[] { "m_LocalPosition" }, new[]
            {
                "RightFoot", "rightfoot", "RightFoot", "RightToes", "RightToe", "RightFootIndex"
            });

            if (hipBindings.Count == 0)
                result.limitations.Add("Curvas do quadril (Hips) n\u00e3o encontradas.");
            if (leftFootBindings.Count == 0)
                result.limitations.Add("Curvas do p\u00e9 esquerdo n\u00e3o encontradas.");
            if (rightFootBindings.Count == 0)
                result.limitations.Add("Curvas do p\u00e9 direito n\u00e3o encontradas.");

            // --- Amostragem por frame ---
            int totalFrames = result.sampleCount;
            if (totalFrames < 2) totalFrames = 2;

            var frames = new List<FrameMeasurement>(totalFrames);
            float dt = totalFrames > 1 ? clip.length / (totalFrames - 1) : 0f;

            // Curvas individuais para amostragem r\u00e1pida
            var rootX = GetCurve(clip, rootPosBindings, "x");
            var rootY = GetCurve(clip, rootPosBindings, "y");
            var rootZ = GetCurve(clip, rootPosBindings, "z");
            var rootRotX = GetCurve(clip, rootRotBindings, "x");
            var rootRotY = GetCurve(clip, rootRotBindings, "y");
            var rootRotZ = GetCurve(clip, rootRotBindings, "z");

            var hipX = GetCurve(clip, hipBindings, "x");
            var hipY = GetCurve(clip, hipBindings, "y");
            var hipZ = GetCurve(clip, hipBindings, "z");

            var lfX = GetCurve(clip, leftFootBindings, "x");
            var lfY = GetCurve(clip, leftFootBindings, "y");
            var lfZ = GetCurve(clip, leftFootBindings, "z");

            var rfX = GetCurve(clip, rightFootBindings, "x");
            var rfY = GetCurve(clip, rightFootBindings, "y");
            var rfZ = GetCurve(clip, rightFootBindings, "z");

            // Primeiro passe: coletar dados brutos por frame
            for (int i = 0; i < totalFrames; i++)
            {
                float t = i * dt;
                float nt = totalFrames > 1 ? (float)i / (totalFrames - 1) : 0f;

                var frame = new FrameMeasurement
                {
                    frameIndex = i,
                    time = t,
                    normalizedTime = nt
                };

                // Root
                frame.rootPosition = new Vector3(
                    Eval(rootX, t), Eval(rootY, t), Eval(rootZ, t));
                frame.rootEulerAngles = new Vector3(
                    Eval(rootRotX, t), Eval(rootRotY, t), Eval(rootRotZ, t));
                frame.rootOrigin = rootPosBindings.Count > 0 ? DataOrigin.Measured : DataOrigin.NotAvailable;

                // Quadril
                frame.hipPosition = new Vector3(
                    Eval(hipX, t), Eval(hipY, t), Eval(hipZ, t));
                frame.hipOrigin = hipBindings.Count > 0 ? DataOrigin.Measured : DataOrigin.NotAvailable;

                // P\u00e9s (local)
                frame.leftFootLocalPosition = new Vector3(
                    Eval(lfX, t), Eval(lfY, t), Eval(lfZ, t));
                frame.rightFootLocalPosition = new Vector3(
                    Eval(rfX, t), Eval(rfY, t), Eval(rfZ, t));
                frame.leftFootOrigin = leftFootBindings.Count > 0 ? DataOrigin.Measured : DataOrigin.NotAvailable;
                frame.rightFootOrigin = rightFootBindings.Count > 0 ? DataOrigin.Measured : DataOrigin.NotAvailable;

                frames.Add(frame);
            }

            // Estimar ch�o como a altura m\u00ednima de qualquer p� ao longo do clip
            float minFootY = float.MaxValue;
            foreach (var fr in frames)
            {
                minFootY = Mathf.Min(minFootY, fr.leftFootLocalPosition.y, fr.rightFootLocalPosition.y);
            }
            result.estimatedGroundY = minFootY;
            result.groundOrigin = minFootY == float.MaxValue ? DataOrigin.NotAvailable : DataOrigin.Estimated;
            if (minFootY == float.MaxValue)
                result.limitations.Add("N\u00e3o foi poss\u00edvel estimar o ch�o (sem curvas de p\u00e9s).");

            // Segundo passe: world positions, velocidades, fases, alturas
            for (int i = 0; i < totalFrames; i++)
            {
                var fr = frames[i];

                // World position aproximada = root + local (marcado como estimado)
                // \u00c9 uma aproxima\u00e7\u00e3o; para precis\u00e3o total seria necess\u00e1rio FK completo com a hierarquia do Avatar.
                fr.leftFootWorldPosition = fr.rootPosition + fr.leftFootLocalPosition;
                fr.rightFootWorldPosition = fr.rootPosition + fr.rightFootLocalPosition;

                // Altura em rela��o ao ch�o estimado
                fr.leftFootHeight = fr.leftFootWorldPosition.y - result.estimatedGroundY;
                fr.rightFootHeight = fr.rightFootWorldPosition.y - result.estimatedGroundY;

                // Velocidade do personagem (root) entre frames
                if (i > 0)
                {
                    float prevDt = fr.time - frames[i - 1].time;
                    if (prevDt > 0f)
                    {
                        fr.characterVelocity = (fr.rootPosition - frames[i - 1].rootPosition) / prevDt;
                        fr.characterSpeed = fr.characterVelocity.magnitude;
                    }
                }

                // Velocidade dos p\u00e9s (mundo) entre frames
                if (i > 0)
                {
                    float prevDt = fr.time - frames[i - 1].time;
                    if (prevDt > 0f)
                    {
                        fr.leftFootVelocity = (fr.leftFootWorldPosition - frames[i - 1].leftFootWorldPosition) / prevDt;
                        fr.rightFootVelocity = (fr.rightFootWorldPosition - frames[i - 1].rightFootWorldPosition) / prevDt;
                    }
                }

                frames[i] = fr;
            }

            // Terceiro passe: classificar fases de apoio e balan�o
            ClassifyFootPhases(frames, result.estimatedGroundY);

            // Quarto passe: detectar intervalos de apoio
            DetectStanceIntervals(frames, result, FootSide.Left);
            DetectStanceIntervals(frames, result, FootSide.Right);

            // Deslocamento durante apoio (sliding candidato)
            ComputeStanceDisplacement(frames, result);

            // Raiz: posi\u00e7\u00e3o inicial/final e deslocamento
            if (frames.Count > 0)
            {
                result.rootPositionStart = frames[0].rootPosition;
                result.rootPositionEnd = frames[frames.Count - 1].rootPosition;
                result.rootRotationStart = Quaternion.Euler(frames[0].rootEulerAngles);
                result.rootRotationEnd = Quaternion.Euler(frames[frames.Count - 1].rootEulerAngles);
                var disp = result.rootPositionEnd - result.rootPositionStart;
                result.rootDisplacementMagnitude = disp.magnitude;
                result.rootDisplacementX = disp.x;
                result.rootDisplacementZ = disp.z;
            }

            // Fechamento de ciclo
            ComputeCycleClosure(frames, result);

            // Contagem de frames por fase
            CountFootPhases(frames, result);

            // Incerteza de contato
            ComputeContactUncertainty(frames, result);

            result.frames = frames;
            return result;
        }

        // =====================================================================
        // Helpers privados
        // =====================================================================

        private enum FootSide { Left, Right }

        private static UnityEngine.Object TryFindSourceFbx(AnimationClip clip)
        {
            var path = AssetDatabase.GetAssetPath(clip);
            if (string.IsNullOrEmpty(path)) return null;

            // Tenta encontrar o .fbx com mesmo nome base (ou sufixo _Humanoid_Test)
            var folder = System.IO.Path.GetDirectoryName(path);
            var nameWithoutExt = System.IO.Path.GetFileNameWithoutExtension(path);

            // Estrat\u00e9gia 1: mesmo nome sem sufixo
            var baseName = nameWithoutExt.Replace("_Humanoid_Test", "");
            var candidate1 = System.IO.Path.Combine(folder, baseName + ".fbx");
            var obj1 = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(candidate1);
            if (obj1 != null) return obj1;

            // Estrat\u00e9gia 2: qualquer .fbx na mesma pasta com nome base semelhante
            var fbxFiles = AssetDatabase.FindAssets("t:fbx", new[] { folder });
            foreach (var guid in fbxFiles)
            {
                var fbxPath = AssetDatabase.GUIDToAssetPath(guid);
                var fbxName = System.IO.Path.GetFileNameWithoutExtension(fbxPath);
                if (fbxName.Contains(baseName) || baseName.Contains(fbxName))
                {
                    var fbxObj = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(fbxPath);
                    if (fbxObj != null) return fbxObj;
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

        private static AnimationCurve GetCurve(AnimationClip clip, List<EditorCurveBinding> bindings, string axis)
        {
            foreach (var b in bindings)
            {
                if (b.propertyName.EndsWith("." + axis, StringComparison.OrdinalIgnoreCase))
                    return AnimationUtility.GetEditorCurve(clip, b);
            }
            return null;
        }

        private static float Eval(AnimationCurve curve, float time)
        {
            if (curve == null || curve.keys.Length == 0) return 0f;
            return curve.Evaluate(time);
        }

        private static void ClassifyFootPhases(List<FrameMeasurement> frames, float groundY)
        {
            for (int i = 0; i < frames.Count; i++)
            {
                var fr = frames[i];

                // P\u00e9 esquerdo
                bool leftNearGround = fr.leftFootHeight <= ContactHeightThreshold;
                bool leftLowVertVel = Mathf.Abs(fr.leftFootVelocity.y) <= ContactVerticalVelThreshold;
                if (leftNearGround && leftLowVertVel)
                    fr.leftFootPhase = FootPhase.Stance;
                else if (fr.leftFootHeight > ContactHeightThreshold * 2f)
                    fr.leftFootPhase = FootPhase.Swing;
                else
                    fr.leftFootPhase = FootPhase.Transition;

                // P\u00e9 direito
                bool rightNearGround = fr.rightFootHeight <= ContactHeightThreshold;
                bool rightLowVertVel = Mathf.Abs(fr.rightFootVelocity.y) <= ContactVerticalVelThreshold;
                if (rightNearGround && rightLowVertVel)
                    fr.rightFootPhase = FootPhase.Stance;
                else if (fr.rightFootHeight > ContactHeightThreshold * 2f)
                    fr.rightFootPhase = FootPhase.Swing;
                else
                    fr.rightFootPhase = FootPhase.Transition;

                frames[i] = fr;
            }

            // Suavizar transi\u00f5es isoladas (filtro de m\u00e9dia m\u00f3vel simples de 3 frames)
            for (int i = 1; i < frames.Count - 1; i++)
            {
                var f = frames[i];
                var prev = frames[i - 1];
                var next = frames[i + 1];

                // Se um frame est\u00e1 isolado em Stance entre dois Swing, reclassifica como Transition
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
                        intervals.Add(BuildStanceInterval(frames, start, end, side));
                    }
                    start = -1;
                }
            }

            // Fechar \u00fatimo intervalo se chegar ao fim
            if (start >= 0)
            {
                int end = frames.Count - 1;
                if (end - start + 1 >= MinStanceFrames)
                    intervals.Add(BuildStanceInterval(frames, start, end, side));
            }

            if (side == FootSide.Left)
                result.leftFootStanceIntervals = intervals;
            else
                result.rightFootStanceIntervals = intervals;
        }

        private static StanceInterval BuildStanceInterval(List<FrameMeasurement> frames, int start, int end, FootSide side)
        {
            var interval = new StanceInterval
            {
                startFrame = start,
                endFrame = end,
                startTime = frames[start].time,
                endTime = frames[end].time,
                duration = frames[end].time - frames[start].time,
                origin = DataOrigin.Measured
            };

            float maxVertVel = 0f;
            float heightSum = 0f;
            int count = 0;

            // Posi\u00e7\u00e3o inicial do p� durante o apoio (para calcular deslocamento)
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
            }

            interval.avgFootHeight = count > 0 ? heightSum / count : 0f;
            interval.maxVerticalVelocity = maxVertVel;

            // Deslocamento horizontal do p� durante o apoio (sliding candidato)
            Vector3 footEndWorld = side == FootSide.Left
                ? frames[end].leftFootWorldPosition
                : frames[end].rightFootWorldPosition;
            interval.horizontalDisplacementDuringStance = (footEndWorld - footStartWorld).magnitude;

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

            // Erro de fechamento da raiz
            result.cycleClosureErrorRoot = (last.rootPosition - first.rootPosition).magnitude;

            // Erro de fechamento dos p\u00e9s (posi\u00e7\u00e3o mundial)
            result.cycleClosureErrorLeftFoot = (last.leftFootWorldPosition - first.leftFootWorldPosition).magnitude;
            result.cycleClosureErrorRightFoot = (last.rightFootWorldPosition - first.rightFootWorldPosition).magnitude;

            bool rootClosed = result.cycleClosureErrorRoot < 0.02f;   // 2 cm
            bool feetClosed = result.cycleClosureErrorLeftFoot < 0.02f && result.cycleClosureErrorRightFoot < 0.02f;
            result.cycleIsClosed = rootClosed && feetClosed;
            result.cycleOrigin = DataOrigin.Measured;

            if (!result.cycleIsClosed)
                result.limitations.Add($"Ciclo n\u00e3o fechado: raiz {result.cycleClosureErrorRoot:F3} m, p\u00e9 esquerdo {result.cycleClosureErrorLeftFoot:F3} m, p\u00e9 direito {result.cycleClosureErrorRightFoot:F3} m.");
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

        private static void ComputeContactUncertainty(List<FrameMeasurement> frames, ClipMeasurementResult result)
        {
            // Incerteza baseada na propor\u00e7\u00e3o de frames em Transition (amb\u00edguos)
            int leftTransition = 0, rightTransition = 0;
            foreach (var fr in frames)
            {
                if (fr.leftFootPhase == FootPhase.Transition) leftTransition++;
                if (fr.rightFootPhase == FootPhase.Transition) rightTransition++;
            }

            float total = frames.Count;
            result.leftFootContactUncertainty = total > 0 ? leftTransition / total : 1f;
            result.rightFootContactUncertainty = total > 0 ? rightTransition / total : 1f;

            if (result.leftFootContactUncertainty > 0.3f)
                result.limitations.Add($"P\u00e9 esquerdo: {result.leftFootContactUncertainty:P0} dos frames em transi\u00e7\u00e3o (contato incerto).");
            if (result.rightFootContactUncertainty > 0.3f)
                result.limitations.Add($"P\u00e9 direito: {result.rightFootContactUncertainty:P0} dos frames em transi\u00e7\u00e3o (contato incerto).");
        }
    }
}
