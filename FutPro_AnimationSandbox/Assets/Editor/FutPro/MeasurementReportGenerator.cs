using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

namespace FutPro.AnimationMeasurementLab
{
    /// <summary>
    /// Gera relat�rios JSON, CSV e Markdown para o Laborat�rio de Medi��o.
    /// Salva em: Assets/ExternalAnimationTests/Reports/Fase7I/MeasurementLab/
    /// </summary>
    public static class MeasurementReportGenerator
    {
        private const string ReportRoot = "Assets/ExternalAnimationTests/Reports/Fase7I/MeasurementLab";

        public static void EnsureOutputDirectory()
        {
            Directory.CreateDirectory(ReportRoot);
        }

        public static string GetReportPath(string fileName)
        {
            return Path.Combine(ReportRoot, fileName);
        }

        /// <summary>
        /// Gera todos os relat�rios (JSON agregado, CSV por clip, Markdown).
        /// </summary>
        public static void GenerateAll(List<ClipMeasurementResult> results)
        {
            EnsureOutputDirectory();

            var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss");

            // JSON agregado
            var labReport = new LabReport
            {
                generatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                unityVersion = Application.unityVersion,
                projectPath = Path.GetFullPath(Path.Combine(Application.dataPath, "..")),
                clips = results,
                overallConclusion = BuildOverallConclusion(results),
                globalLimitations = BuildGlobalLimitations(results)
            };

            var json = JsonUtility.ToJson(labReport, true);
            var jsonPath = GetReportPath($"Fase7I7_MeasurementResults_{timestamp}.json");
            File.WriteAllText(jsonPath, json, Encoding.UTF8);
            Debug.Log($"[Fase7I7] JSON gravado: {jsonPath}");

            // C�pia com nome fixo
            File.WriteAllText(GetReportPath("Fase7I7_MeasurementResults.json"), json, Encoding.UTF8);

            // CSV por clip
            foreach (var clipResult in results)
            {
                var csvPath = GetReportPath($"Fase7I7_{SafeFileName(clipResult.clipName)}_frames_{timestamp}.csv");
                WriteCsv(clipResult, csvPath);
                Debug.Log($"[Fase7I7] CSV gravado: {csvPath}");
            }

            // Markdown geral
            var mdPath = GetReportPath($"Fase7I7_MeasurementReport_{timestamp}.md");
            WriteMarkdown(labReport, mdPath);
            Debug.Log($"[Fase7I7] Markdown gravado: {mdPath}");

            // C�pia com nome fixo
            File.WriteAllText(GetReportPath("Fase7I7_MeasurementReport.md"),
                File.ReadAllText(mdPath, Encoding.UTF8), Encoding.UTF8);

            AssetDatabase.Refresh();
        }

        private static void WriteCsv(ClipMeasurementResult result, string path)
        {
            var sb = new StringBuilder();
            sb.AppendLine("frame,time,normalized_time,mode,");
            sb.AppendLine("root_pos_x,root_pos_y,root_pos_z,root_rot_x,root_rot_y,root_rot_z,root_rot_w,");
            sb.AppendLine("hip_pos_x,hip_pos_y,hip_pos_z,");
            sb.AppendLine("left_foot_world_x,left_foot_world_y,left_foot_world_z,left_foot_height,");
            sb.AppendLine("left_foot_vel_x,left_foot_vel_y,left_foot_vel_z,");
            sb.AppendLine("left_foot_vel_rel_x,left_foot_vel_rel_y,left_foot_vel_rel_z,");
            sb.AppendLine("left_foot_phase,left_foot_confidence,");
            sb.AppendLine("right_foot_world_x,right_foot_world_y,right_foot_world_z,right_foot_height,");
            sb.AppendLine("right_foot_vel_x,right_foot_vel_y,right_foot_vel_z,");
            sb.AppendLine("right_foot_vel_rel_x,right_foot_vel_rel_y,right_foot_vel_rel_z,");
            sb.AppendLine("right_foot_phase,right_foot_confidence,");
            sb.AppendLine("char_vel_x,char_vel_y,char_vel_z,char_speed,");
            sb.AppendLine("sim_ext_vel_x,sim_ext_vel_y,sim_ext_vel_z,sim_ext_speed,");
            sb.AppendLine("left_stance_disp,right_stance_disp,cycle_error_acc,ground_y");

            foreach (var fr in result.frames)
            {
                sb.Append($"{fr.frameIndex},");
                sb.Append($"{Format(fr.time)},");
                sb.Append($"{Format(fr.normalizedTime)},");
                sb.Append($"{fr.mode},");
                sb.Append($"{Format(fr.rootPosition.x)},{Format(fr.rootPosition.y)},{Format(fr.rootPosition.z)},");
                sb.Append($"{Format(fr.rootRotation.x)},{Format(fr.rootRotation.y)},{Format(fr.rootRotation.z)},{Format(fr.rootRotation.w)},");
                sb.Append($"{Format(fr.hipPosition.x)},{Format(fr.hipPosition.y)},{Format(fr.hipPosition.z)},");
                sb.Append($"{Format(fr.leftFootWorldPosition.x)},{Format(fr.leftFootWorldPosition.y)},{Format(fr.leftFootWorldPosition.z)},{Format(fr.leftFootHeight)},");
                sb.Append($"{Format(fr.leftFootVelocity.x)},{Format(fr.leftFootVelocity.y)},{Format(fr.leftFootVelocity.z)},");
                sb.Append($"{Format(fr.leftFootVelocityRelative.x)},{Format(fr.leftFootVelocityRelative.y)},{Format(fr.leftFootVelocityRelative.z)},");
                sb.Append($"{fr.leftFootPhase},{fr.leftFootConfidence},");
                sb.Append($"{Format(fr.rightFootWorldPosition.x)},{Format(fr.rightFootWorldPosition.y)},{Format(fr.rightFootWorldPosition.z)},{Format(fr.rightFootHeight)},");
                sb.Append($"{Format(fr.rightFootVelocity.x)},{Format(fr.rightFootVelocity.y)},{Format(fr.rightFootVelocity.z)},");
                sb.Append($"{Format(fr.rightFootVelocityRelative.x)},{Format(fr.rightFootVelocityRelative.y)},{Format(fr.rightFootVelocityRelative.z)},");
                sb.Append($"{fr.rightFootPhase},{fr.rightFootConfidence},");
                sb.Append($"{Format(fr.characterVelocity.x)},{Format(fr.characterVelocity.y)},{Format(fr.characterVelocity.z)},{Format(fr.characterSpeed)},");
                sb.Append($"{Format(fr.simulatedExternalVelocity.x)},{Format(fr.simulatedExternalVelocity.y)},{Format(fr.simulatedExternalVelocity.z)},{Format(fr.simulatedExternalSpeed)},");
                sb.Append($"{Format(fr.leftFootStanceDisplacement)},{Format(fr.rightFootStanceDisplacement)},{Format(fr.cycleErrorAccumulated)},{Format(result.groundReference.estimatedGroundY)}");
                sb.AppendLine();
            }

            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }

        private static void WriteMarkdown(LabReport report, string path)
        {
            var sb = new StringBuilder();

            sb.AppendLine("# Fase 7I.7 — Relatório do Laboratório de Medi��o de Animações Humanoid");
            sb.AppendLine();
            sb.AppendLine($"Gerado em: {report.generatedAt}");
            sb.AppendLine($"Unity: {report.unityVersion}");
            sb.AppendLine($"Projeto: {report.projectPath}");
            sb.AppendLine($"Clips analisados: {report.clips.Count}");
            sb.AppendLine();

            sb.AppendLine("## Seguran�a");
            sb.AppendLine("- Ferramenta executada exclusivamente no Editor (sandbox).");
            sb.AppendLine("- Nenhum FBX original foi modificado.");
            sb.AppendLine("- Nenhuma anima\u00e7\u00e3o foi corrigida nesta fase.");
            sb.AppendLine("- Root Motion n�o foi ativado (applyRootMotion=false preservado).");
            sb.AppendLine("- O prefab Player_Sandbox n�o foi alterado.");
            sb.AppendLine("- O preview \u00e9 uma inst\u00e2ncia tempor\u00e1ria e independente (HideFlags.HideAndDontSave).");
            sb.AppendLine();

            sb.AppendLine("## Resumo por clip");
            sb.AppendLine();
            sb.AppendLine("| Clip | Modo | Dura\u00e7\u00e3o (s) | FPS | Amostras | Ch�o Y | Root disp. (m) | Ciclo fechado | P� Esq. apoio | P� Dir. apoio | Conf. Esq. | Conf. Dir. | Sliding Esq. | Sliding Dir. | Status |");
            sb.AppendLine("|---|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|");

            foreach (var c in report.clips)
            {
                sb.Append($"| {c.clipName} ");
                sb.Append($"| {c.mode} ");
                sb.Append($"| {c.clipLength:F4} ");
                sb.Append($"| {c.frameRate:F1} ");
                sb.Append($"| {c.sampleCount} ");
                sb.Append($"| {c.groundReference.estimatedGroundY:F3} ");
                sb.Append($"| {c.rootDisplacementMagnitude:F3} ");
                sb.Append($"| {(c.cycleIsClosed ? "sim" : "n\u00e3o")} ");
                sb.Append($"| {c.leftFootStanceFrameCount} ");
                sb.Append($"| {c.rightFootStanceFrameCount} ");
                sb.Append($"| {c.leftFootContactConfidence} ");
                sb.Append($"| {c.rightFootContactConfidence} ");
                sb.Append($"| {(c.leftFootLikelySliding ? "suspeito" : "n\u00e3o")} ");
                sb.Append($"| {(c.rightFootLikelySliding ? "suspeito" : "n\u00e3o")} ");
                sb.Append($"| {(c.limitations.Count > 0 ? "revisar" : "ok")} |");
                sb.AppendLine();
            }

            sb.AppendLine();

            // Detalhes por clip
            foreach (var c in report.clips)
            {
                sb.AppendLine($"## {c.clipName}");
                sb.AppendLine();
                sb.AppendLine($"- **Caminho do clip:** {c.clipAssetPath}");
                sb.AppendLine($"- **GUID do clip:** {c.clipGUID}");
                sb.AppendLine($"- **FBX:** {c.fbxName} ({c.fbxAssetPath})");
                sb.AppendLine($"- **GUID do FBX:** {c.fbxGUID}");
                sb.AppendLine($"- **Avatar:** {c.avatarName} ({c.avatarGUID})");
                sb.AppendLine($"- **AnimatorController:** {c.animatorControllerPath}");
                sb.AppendLine($"- **Modo de an�lise:** {c.mode}");
                if (c.mode == MeasurementMode.GameplaySimulation)
                    sb.AppendLine($"- **Velocidade externa simulada:** {c.simulatedExternalSpeed:F3} m/s");
                sb.AppendLine($"- **Dura\u00e7\u00e3o (AnimationClip.length):** {c.clipLength:F4} s");
                sb.AppendLine($"- **Frame rate:** {c.frameRate:F2} FPS");
                sb.AppendLine($"- **Amostras estimadas:** {c.sampleCount}");
                sb.AppendLine($"- **Curvas Root Position:** {(c.hasRootTransformPositionCurves ? "encontradas" : "n\u00e3o encontradas")}");
                sb.AppendLine($"- **Curvas Root Rotation:** {(c.hasRootTransformRotationCurves ? "encontradas" : "n\u00e3o encontradas")}");
                sb.AppendLine($"- **Root start:** ({c.rootPositionStart.x:F3}, {c.rootPositionStart.y:F3}, {c.rootPositionStart.z:F3})");
                sb.AppendLine($"- **Root end:** ({c.rootPositionEnd.x:F3}, {c.rootPositionEnd.y:F3}, {c.rootPositionEnd.z:F3})");
                sb.AppendLine($"- **Deslocamento Root:** {c.rootDisplacementMagnitude:F3} m (X: {c.rootDisplacementX:F3}, Z: {c.rootDisplacementZ:F3})");

                sb.AppendLine();
                sb.AppendLine("### Refer�ncia de Ch�o");
                sb.AppendLine($"- **Origem:** {c.groundReference.origin}");
                sb.AppendLine($"- **Ch�o estimado (Y):** {c.groundReference.estimatedGroundY:F3} m");
                sb.AppendLine($"- **Descri\u00e7\u00e3o:** {c.groundReference.description}");
                sb.AppendLine($"- **CharacterController:** {(c.groundReference.hasCharacterController ? "sim" : "n\u00e3o")}");
                sb.AppendLine($"- **Collider:** {(c.groundReference.hasCollider ? "sim" : "n\u00e3o")}");
                if (c.groundReference.hasCharacterController)
                    sb.AppendLine($"- **CC Height:** {c.groundReference.characterControllerHeight:F3} m, **Center:** ({c.groundReference.characterControllerCenter.x:F3}, {c.groundReference.characterControllerCenter.y:F3}, {c.groundReference.characterControllerCenter.z:F3})");

                sb.AppendLine();
                sb.AppendLine("### Ciclo");
                sb.AppendLine($"- **Ciclo fechado:** {c.cycleIsClosed}");
                sb.AppendLine($"- **Erro raiz:** {c.cycleClosureErrorRoot:F4} m");
                sb.AppendLine($"- **Erro p� esquerdo:** {c.cycleClosureErrorLeftFoot:F4} m");
                sb.AppendLine($"- **Erro p� direito:** {c.cycleClosureErrorRightFoot:F4} m");

                sb.AppendLine();
                sb.AppendLine("### Quadril (Hips)");
                sb.AppendLine($"- **Altura m\u00ednima:** {c.hipHeightMin:F3} m");
                sb.AppendLine($"- **Altura m\u00e1xima:** {c.hipHeightMax:F3} m");
                sb.AppendLine($"- **Range vertical:** {c.hipHeightRange:F3} m");

                sb.AppendLine();
                sb.AppendLine("### P�s");
                sb.AppendLine($"- **Esquerdo:** {c.leftFootStanceFrameCount} frames de apoio, {c.leftFootSwingFrameCount} de balan�o");
                sb.AppendLine($"- **Direito:** {c.rightFootStanceFrameCount} frames de apoio, {c.rightFootSwingFrameCount} de balan�o");
                sb.AppendLine($"- **Incerteza contato esquerdo:** {c.leftFootContactUncertainty:P0} (confian�a: {c.leftFootContactConfidence})");
                sb.AppendLine($"- **Incerteza contato direito:** {c.rightFootContactUncertainty:P0} (confian�a: {c.rightFootContactConfidence})");
                sb.AppendLine($"- **Sliding m\u00e1x. esquerdo:** {c.maxLeftFootStanceDisplacement:F4} m {(c.leftFootLikelySliding ? "— SUSPEITO" : "")}");
                sb.AppendLine($"- **Sliding m\u00e1x. direito:** {c.maxRightFootStanceDisplacement:F4} m {(c.rightFootLikelySliding ? "— SUSPEITO" : "")}");

                if (c.limitations.Count > 0)
                {
                    sb.AppendLine();
                    sb.AppendLine("### Limitações desta clip");
                    foreach (var lim in c.limitations)
                        sb.AppendLine($"- {lim}");
                }

                if (c.unverifiedMetrics.Count > 0)
                {
                    sb.AppendLine();
                    sb.AppendLine("### Métricas n�o verificadas");
                    foreach (var um in c.unverifiedMetrics)
                        sb.AppendLine($"- {um}");
                }

                if (c.simulatedMetrics.Count > 0)
                {
                    sb.AppendLine();
                    sb.AppendLine("### Métricas simuladas (Modo B)");
                    foreach (var sm in c.simulatedMetrics)
                        sb.AppendLine($"- {sm}");
                }

                sb.AppendLine();
                sb.AppendLine($"Intervalos de apoio — p� esquerdo ({c.leftFootStanceIntervals.Count}):");
                foreach (var iv in c.leftFootStanceIntervals)
                {
                    sb.AppendLine($"- Frames {iv.startFrame}–{iv.endFrame} ({iv.startTime:F3}s–{iv.endTime:F3}s, {iv.duration:F3}s), desloc. {iv.horizontalDisplacementDuringStance:F4} m, vel. vert. m\u00e1x {iv.maxVerticalVelocity:F4} m/s, conf. {iv.confidence}");
                }
                sb.AppendLine();

                sb.AppendLine($"Intervalos de apoio — p� direito ({c.rightFootStanceIntervals.Count}):");
                foreach (var iv in c.rightFootStanceIntervals)
                {
                    sb.AppendLine($"- Frames {iv.startFrame}–{iv.endFrame} ({iv.startTime:F3}s–{iv.endTime:F3}s, {iv.duration:F3}s), desloc. {iv.horizontalDisplacementDuringStance:F4} m, vel. vert. m\u00e1x {iv.maxVerticalVelocity:F4} m/s, conf. {iv.confidence}");
                }
                sb.AppendLine();
                sb.AppendLine("---");
                sb.AppendLine();
            }

            // Conclusão geral
            sb.AppendLine("## Conclusão geral");
            sb.AppendLine();
            sb.AppendLine(report.overallConclusion);
            sb.AppendLine();

            if (report.globalLimitations.Count > 0)
            {
                sb.AppendLine("## Limitações globais");
                sb.AppendLine();
                foreach (var lim in report.globalLimitations)
                    sb.AppendLine($"- {lim}");
                sb.AppendLine();
            }

            sb.AppendLine("## Classificaçăo dos dados");
            sb.AppendLine();
            sb.AppendLine("- **Medido:** obtido diretamente via AnimationMode.SampleAnimationClip + Animator.GetBoneTransform (posi��es mundiais reais dos ossos ap�s retargeting Humanoid).");
            sb.AppendLine("- **Estimado:** calculado a partir de medi��es com suposi��o declarada (ex: ch�o = altura m�nima dos p�s quando n�o h� CharacterController/Collider).");
            sb.AppendLine("- **Simulado:** resultado de simula��o matem�tica (Modo B) com velocidade externa informada; n�o \u00e9 medi��o direta de gameplay.");
            sb.AppendLine("- **N�o dispon\u00edvel:** dado que n�o pôde ser obtido (osso ausente, asset n�o encontrado).");
            sb.AppendLine("- **Inconclusivo:** resultado amb�guo ou abaixo do limiar de confian�a.");
            sb.AppendLine();
            sb.AppendLine("---");
            sb.AppendLine("*Fase 7I.7 — Laboratório de Medição de Animações Humanoid — FUTPRO MOBILE*");

            File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
        }

        private static string BuildOverallConclusion(List<ClipMeasurementResult> results)
        {
            var sb = new StringBuilder();

            var clipsWithSliding = results.FindAll(c => c.leftFootLikelySliding || c.rightFootLikelySliding);
            var clipsWithOpenCycle = results.FindAll(c => !c.cycleIsClosed);
            var clipsWithMissingCurves = results.FindAll(c => !c.hasRootTransformPositionCurves || !c.hasRootTransformRotationCurves);
            var clipsWithLowConfidence = results.FindAll(c => c.leftFootContactConfidence == ContactConfidence.Low || c.rightFootContactConfidence == ContactConfidence.Low);
            var simulatedClips = results.FindAll(c => c.mode == MeasurementMode.GameplaySimulation);

            sb.AppendLine($"Foram analisados {results.Count} clips Humanoid diretamente no Editor.");
            sb.AppendLine();

            if (simulatedClips.Count > 0)
            {
                sb.AppendLine($"- {simulatedClips.Count} clip(s) analisado(s) em Modo B (simula��o de gameplay). M�tricas de sliding s�o estimativas, n�o medi��o direta.");
            }

            if (clipsWithMissingCurves.Count > 0)
            {
                sb.AppendLine($"- {clipsWithMissingCurves.Count} clip(s) n�o possui(em) curvas completas de Root Transform; dados de posi\u00e7\u00e3o do root podem estar incompletos (compatibilidade FBX bruto vs Humanoid).");
            }

            if (clipsWithSliding.Count > 0)
            {
                sb.AppendLine($"- {clipsWithSliding.Count} clip(s) apresenta(m) candidato a foot sliding (deslocamento do p� durante suposta fase de apoio acima de {AnimationClipAnalyzer.SlideThreshold:F3} m).");
            }

            if (clipsWithOpenCycle.Count > 0)
            {
                sb.AppendLine($"- {clipsWithOpenCycle.Count} clip(s) n�o fecha o ciclo (posi\u00e7\u00e3o do root ou dos p�s difere entre in\u00edcio e fim).");
            }

            if (clipsWithLowConfidence.Count > 0)
            {
                sb.AppendLine($"- {clipsWithLowConfidence.Count} clip(s) tem(em) confian�a baixa de contato (refer�ncia de ch�o n�o confirmada ou muitos frames em transi\u00e7\u00e3o).");
            }

            if (clipsWithSliding.Count == 0 && clipsWithOpenCycle.Count == 0 && clipsWithMissingCurves.Count == 0 && clipsWithLowConfidence.Count == 0)
            {
                sb.AppendLine("- Nenhum ind�cio de sliding, ciclo aberto, curvas faltantes ou confian�a baixa foi detectado nos clips analisados.");
            }

            sb.AppendLine();
            sb.AppendLine("A compara��o entre o FBX bruto (20 chaves a 30 FPS = 0,633 s) e o clip Humanoid importado no Unity (relatando 1,000 s) deve ser verificada usando AnimationClip.length diretamente, conforme relatado na auditoria da Descoberta 1.");

            return sb.ToString();
        }

        private static List<string> BuildGlobalLimitations(List<ClipMeasurementResult> results)
        {
            var list = new List<string>
            {
                "A posi\u00e7\u00e3o mundial dos p�s � lida diretamente dos ossos via Animator.GetBoneTransform() ap�s AnimationMode.SampleAnimationClip (retargeting Humanoid real).",
                "O ch�o \u00e9 obtido de CharacterController/Collider quando dispon\u00edvel; caso contr\u00e1rio, \u00e9 estimado pela altura m�nima dos p�s (classificado como estimado).",
                "applyRootMotion=false � preservado; n�o houve ativa\u00e7\u00e3o autom\u00e1tica de Root Motion.",
                "O preview KinemIQ n�o foi utilizado como evid\u00eancia de comportamento no Player_Sandbox.",
                "O preview \u00e9 uma inst\u00e2ncia tempor\u00e1ria do Player_Sandbox com HideFlags.HideAndDontSave; n�o altera o prefab original.",
                "M�tricas do Modo B (simula��o de gameplay) s�o estimativas matem�ticas, n�o medi��o direta de gameplay em execu��o."
            };

            foreach (var c in results)
            {
                if (c.leftFootContactUncertainty > 0.3f || c.rightFootContactUncertainty > 0.3f)
                {
                    list.Add($"Incerteza de contato elevada em {c.clipName} (muitos frames em transi\u00e7\u00e3o).");
                }
            }

            return list;
        }

        private static string SafeFileName(string name)
        {
            var invalid = Path.GetInvalidFileNameChars();
            var sb = new StringBuilder();
            foreach (var c in name)
                sb.Append(Array.IndexOf(invalid, c) >= 0 ? '_' : c);
            return sb.ToString();
        }

        private static string Format(float v)
        {
            return v.ToString("G4", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
