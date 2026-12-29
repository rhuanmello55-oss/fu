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

            // C\u00f3pias com nomes fixos para facilitar localiza\u00e7\u00e3o
            File.WriteAllText(GetReportPath("Fase7I7_MeasurementResults.json"), json, Encoding.UTF8);
            File.WriteAllText(GetReportPath("Fase7I7_MeasurementReport.md"),
                File.ReadAllText(mdPath, Encoding.UTF8), Encoding.UTF8);

            AssetDatabase.Refresh();
        }

        private static void WriteCsv(ClipMeasurementResult result, string path)
        {
            var sb = new StringBuilder();
            sb.AppendLine("frame,time,normalized_time,");
            sb.AppendLine("root_pos_x,root_pos_y,root_pos_z,");
            sb.AppendLine("root_rot_x,root_rot_y,root_rot_z,");
            sb.AppendLine("hip_pos_x,hip_pos_y,hip_pos_z,");
            sb.AppendLine("left_foot_local_x,left_foot_local_y,left_foot_local_z,");
            sb.AppendLine("left_foot_world_x,left_foot_world_y,left_foot_world_z,");
            sb.AppendLine("left_foot_height,left_foot_vel_x,left_foot_vel_y,left_foot_vel_z,");
            sb.AppendLine("left_foot_phase,");
            sb.AppendLine("right_foot_local_x,right_foot_local_y,right_foot_local_z,");
            sb.AppendLine("right_foot_world_x,right_foot_world_y,right_foot_world_z,");
            sb.AppendLine("right_foot_height,right_foot_vel_x,right_foot_vel_y,right_foot_vel_z,");
            sb.AppendLine("right_foot_phase,");
            sb.AppendLine("char_vel_x,char_vel_y,char_vel_z,char_speed,");
            sb.AppendLine("left_stance_disp,right_stance_disp,cycle_error_acc");

            foreach (var fr in result.frames)
            {
                sb.Append($"{fr.frameIndex},");
                sb.Append($"{fr.TimeString(fr.time)},");
                sb.Append($"{fr.TimeString(fr.normalizedTime)},");
                sb.Append($"{fr.TimeString(fr.rootPosition.x)},{fr.TimeString(fr.rootPosition.y)},{fr.TimeString(fr.rootPosition.z)},");
                sb.Append($"{fr.TimeString(fr.rootEulerAngles.x)},{fr.TimeString(fr.rootEulerAngles.y)},{fr.TimeString(fr.rootEulerAngles.z)},");
                sb.Append($"{fr.TimeString(fr.hipPosition.x)},{fr.TimeString(fr.hipPosition.y)},{fr.TimeString(fr.hipPosition.z)},");
                sb.Append($"{fr.TimeString(fr.leftFootLocalPosition.x)},{fr.TimeString(fr.leftFootLocalPosition.y)},{fr.TimeString(fr.leftFootLocalPosition.z)},");
                sb.Append($"{fr.TimeString(fr.leftFootWorldPosition.x)},{fr.TimeString(fr.leftFootWorldPosition.y)},{fr.TimeString(fr.leftFootWorldPosition.z)},");
                sb.Append($"{fr.TimeString(fr.leftFootHeight)},{fr.TimeString(fr.leftFootVelocity.x)},{fr.TimeString(fr.leftFootVelocity.y)},{fr.TimeString(fr.leftFootVelocity.z)},");
                sb.Append($"{fr.leftFootPhase},");
                sb.Append($"{fr.TimeString(fr.rightFootLocalPosition.x)},{fr.TimeString(fr.rightFootLocalPosition.y)},{fr.TimeString(fr.rightFootLocalPosition.z)},");
                sb.Append($"{fr.TimeString(fr.rightFootWorldPosition.x)},{fr.TimeString(fr.rightFootWorldPosition.y)},{fr.TimeString(fr.rightFootWorldPosition.z)},");
                sb.Append($"{fr.TimeString(fr.rightFootHeight)},{fr.TimeString(fr.rightFootVelocity.x)},{fr.TimeString(fr.rightFootVelocity.y)},{fr.TimeString(fr.rightFootVelocity.z)},");
                sb.Append($"{fr.rightFootPhase},");
                sb.Append($"{fr.TimeString(fr.characterVelocity.x)},{fr.TimeString(fr.characterVelocity.y)},{fr.TimeString(fr.characterVelocity.z)},{fr.TimeString(fr.characterSpeed)},");
                sb.Append($"{fr.TimeString(fr.leftFootStanceDisplacement)},{fr.TimeString(fr.rightFootStanceDisplacement)},{fr.TimeString(fr.cycleErrorAccumulated)}");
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

            sb.AppendLine("## Seguran\u00e7a");
            sb.AppendLine("- Ferramenta executada exclusivamente no Editor (sandbox).");
            sb.AppendLine("- Nenhum FBX original foi modificado.");
            sb.AppendLine("- Nenhuma anima\u00e7\u00e3o foi corrigida nesta fase.");
            sb.AppendLine("- Root Motion n�o foi ativado (applyRootMotion=false preservado).");
            sb.AppendLine("- O prefab Player_Sandbox n�o foi alterado.");
            sb.AppendLine();

            sb.AppendLine("## Resumo por clip");
            sb.AppendLine();
            sb.AppendLine("| Clip | Dura\u00e7\u00e3o (s) | FPS | Amostras | Root disp. (m) | Ciclo fechado | P� Esq. apoio | P� Dir. apoio | Sliding Esq. | Sliding Dir. | Status |");
            sb.AppendLine("|---|---:|---:|---:|---:|---:|---:|---:|---:|---:|---|");

            foreach (var c in report.clips)
            {
                sb.Append($"| {c.clipName} ");
                sb.Append($"| {c.clipLength:F3} ");
                sb.Append($"| {c.frameRate:F1} ");
                sb.Append($"| {c.sampleCount} ");
                sb.Append($"| {c.rootDisplacementMagnitude:F3} ");
                sb.Append($"| {(c.cycleIsClosed ? "sim" : "n\u00e3o")} ");
                sb.Append($"| {c.leftFootStanceFrameCount} ");
                sb.Append($"| {c.rightFootStanceFrameCount} ");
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
                sb.AppendLine($"- **FBX:** {c.fbxName} ({c.fbxAssetPath})");
                sb.AppendLine($"- **Avatar:** {c.avatarName}");
                sb.AppendLine($"- **Dura\u00e7\u00e3o (AnimationClip.length):** {c.clipLength:F4} s");
                sb.AppendLine($"- **Frame rate:** {c.frameRate:F2} FPS");
                sb.AppendLine($"- **Amostras estimadas:** {c.sampleCount}");
                sb.AppendLine($"- **Curvas Root Position:** {(c.hasRootTransformPositionCurves ? "encontradas" : "n\u00e3o encontradas")}");
                sb.AppendLine($"- **Curvas Root Rotation:** {(c.hasRootTransformRotationCurves ? "encontradas" : "n\u00e3o encontradas")}");
                sb.AppendLine($"- **Root start:** ({c.rootPositionStart.x:F3}, {c.rootPositionStart.y:F3}, {c.rootPositionStart.z:F3})");
                sb.AppendLine($"- **Root end:** ({c.rootPositionEnd.x:F3}, {c.rootPositionEnd.y:F3}, {c.rootPositionEnd.z:F3})");
                sb.AppendLine($"- **Deslocamento Root:** {c.rootDisplacementMagnitude:F3} m (X: {c.rootDisplacementX:F3}, Z: {c.rootDisplacementZ:F3})");
                sb.AppendLine($"- **Ch�o estimado (Y):** {c.estimatedGroundY:F3} m");
                sb.AppendLine($"- **Ciclo fechado:** {c.cycleIsClosed}");
                sb.AppendLine($"  - Erro raiz: {c.cycleClosureErrorRoot:F4} m");
                sb.AppendLine($"  - Erro p� esquerdo: {c.cycleClosureErrorLeftFoot:F4} m");
                sb.AppendLine($"  - Erro p� direito: {c.cycleClosureErrorRightFoot:F4} m");
                sb.AppendLine($"- **P� esquerdo:** {c.leftFootStanceFrameCount} frames de apoio, {c.leftFootSwingFrameCount} de balan�o");
                sb.AppendLine($"- **P� direito:** {c.rightFootStanceFrameCount} frames de apoio, {c.rightFootSwingFrameCount} de balan�o");
                sb.AppendLine($"- **Sliding m\u00e1x. esquerdo:** {c.maxLeftFootStanceDisplacement:F4} m {(c.leftFootLikelySliding ? "— suspeito" : "")}");
                sb.AppendLine($"- **Sliding m\u00e1x. direito:** {c.maxRightFootStanceDisplacement:F4} m {(c.rightFootLikelySliding ? "— suspeito" : "")}");
                sb.AppendLine($"- **Incerteza contato esquerdo:** {c.leftFootContactUncertainty:P0}");
                sb.AppendLine($"- **Incerteza contato direito:** {c.rightFootContactUncertainty:P0}");
                sb.AppendLine();

                if (c.limitations.Count > 0)
                {
                    sb.AppendLine("### Limitações desta clip");
                    foreach (var lim in c.limitations)
                        sb.AppendLine($"- {lim}");
                    sb.AppendLine();
                }

                if (c.unverifiedMetrics.Count > 0)
                {
                    sb.AppendLine("### Métricas não verificadas");
                    foreach (var um in c.unverifiedMetrics)
                        sb.AppendLine($"- {um}");
                    sb.AppendLine();
                }

                sb.AppendLine($"Intervalos de apoio — p� esquerdo ({c.leftFootStanceIntervals.Count}):");
                foreach (var iv in c.leftFootStanceIntervals)
                {
                    sb.AppendLine($"- Frames {iv.startFrame}–{iv.endFrame} ({iv.startTime:F3}s–{iv.endTime:F3}s, {iv.duration:F3}s), desloc. {iv.horizontalDisplacementDuringStance:F4} m, vel. vert. m\u00e1x {iv.maxVerticalVelocity:F4} m/s");
                }
                sb.AppendLine();

                sb.AppendLine($"Intervalos de apoio — p� direito ({c.rightFootStanceIntervals.Count}):");
                foreach (var iv in c.rightFootStanceIntervals)
                {
                    sb.AppendLine($"- Frames {iv.startFrame}–{iv.endFrame} ({iv.startTime:F3}s–{iv.endTime:F3}s, {iv.duration:F3}s), desloc. {iv.horizontalDisplacementDuringStance:F4} m, vel. vert. m\u00e1x {iv.maxVerticalVelocity:F4} m/s");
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
            sb.AppendLine("- **Medido:** obtido diretamente do AnimationClip via AnimationUtility (curvas, duração, FPS).");
            sb.AppendLine("- **Estimado:** calculado a partir de medições com suposição declarada (ex: chão = altura mínima dos pés, world position = root + local offset).");
            sb.AppendLine("- **Năo disponível:** dado que n�o pôde ser obtido (curva ausente, asset n�o encontrado).");
            sb.AppendLine("- **Inconclusivo:** resultado ambíguo ou abaixo do limiar de confiança.");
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

            sb.AppendLine($"Foram analisados {results.Count} clips Humanoid diretamente no Editor.");
            sb.AppendLine();

            if (clipsWithMissingCurves.Count > 0)
            {
                sb.AppendLine($"- {clipsWithMissingCurves.Count} clip(s) n�o possui(em) curvas completas de Root Transform; dados de posi\u00e7\u00e3o do root podem estar incompletos.");
            }

            if (clipsWithSliding.Count > 0)
            {
                sb.AppendLine($"- {clipsWithSliding.Count} clip(s) apresenta(m) candidato a foot sliding (deslocamento do p� durante suposta fase de apoio acima de {AnimationClipAnalyzer.SlideThreshold:F3} m).");
            }

            if (clipsWithOpenCycle.Count > 0)
            {
                sb.AppendLine($"- {clipsWithOpenCycle.Count} clip(s) n�o fecha o ciclo (posi\u00e7\u00e3o do root ou dos p�s difere entre in\u00edcio e fim).");
            }

            if (clipsWithSliding.Count == 0 && clipsWithOpenCycle.Count == 0 && clipsWithMissingCurves.Count == 0)
            {
                sb.AppendLine("- Nenhum indício de sliding ou ciclo aberto foi detectado nos clips analisados.");
            }

            sb.AppendLine();
            sb.AppendLine("A comparação entre o FBX bruto (20 chaves a 30 FPS = 0,633 s) e o clip Humanoid importado no Unity (relatando 1,000 s) deve ser verificada usando AnimationClip.length diretamente, conforme relatado na auditoria da Descoberta 1.");

            return sb.ToString();
        }

        private static List<string> BuildGlobalLimitations(List<ClipMeasurementResult> results)
        {
            var list = new List<string>
            {
                "A posi\u00e7\u00e3o mundial dos p�s � uma aproxima\u00e7\u00e3o (root + offset local); FK completo com a hierarquia do Avatar n�o foi implementado.",
                "O ch�o � estimado como a altura m\u00ednima de qualquer p� ao longo do clip, n�o medido via raycast ou colisor.",
                "applyRootMotion=false � preservado; n�o houve ativa\u00e7\u00e3o autom\u00e1tica de Root Motion.",
                "O preview KinemIQ n�o foi utilizado como evid\u00eancia de comportamento no Player_Sandbox."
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
                sb.Append(invalid.Contains(c) ? '_' : c);
            return sb.ToString();
        }
    }

    // Extension para formata��o de tempo no CSV
    internal static class FrameMeasurementExtensions
    {
        public static string TimeString(this FrameMeasurement _, float v)
        {
            return v.ToString("G4", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
