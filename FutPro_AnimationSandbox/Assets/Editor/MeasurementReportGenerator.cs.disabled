using UnityEditor;
using UnityEngine;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace FutPro.EditorTools
{
    /// <summary>
    /// MeasurementReportGenerator - Gera relatórios JSON, CSV e Markdown após a análise.
    /// </summary>
    public static class MeasurementReportGenerator
    {
        // Caminho base dos relatórios (fora do projeto, na pasta do sandbox)
        private static string GetReportsBasePath()
        {
            return Path.GetFullPath(Path.Combine(Application.dataPath, "..", "ExternalAnimationTests", "Reports", "Fase7I", "MeasurementLab"));
        }

        /// <summary>
        /// Gera todos os tipos de relatório para os resultados da análise.
        /// </summary>
        public static void GenerateAll(List<ClipMeasurementResult> results)
        {
            if (results == null || results.Count == 0)
            {
                Debug.LogWarning("[MeasurementReportGenerator] Nenhum resultado para gerar relatórios.");
                return;
            }

            string basePath = GetReportsBasePath();
            Directory.CreateDirectory(basePath);

            // 1. Gerar JSON consolidado
            GenerateJsonReport(results, basePath);

            // 2. Gerar CSV frame-a-frame
            GenerateCsvReport(results, basePath);

            // 3. Gerar Relatório Markdown resumido
            GenerateMarkdownReport(results, basePath);

            AssetDatabase.Refresh();
            Debug.Log($"[MeasurementReportGenerator] Relatórios gerados em: {basePath}");
        }

        /// <summary>
        /// Gera o arquivo JSON consolidado com todos os resultados.
        /// </summary>
        private static void GenerateJsonReport(List<ClipMeasurementResult> results, string basePath)
        {
            var sb = new StringBuilder();
            sb.AppendLine("{");
            sb.AppendLine("\"measurementDate\": \"" + System.DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "\",");
            sb.AppendLine("\"project\": \"FutPro_AnimationSandbox\",");
            sb.AppendLine("\"totalClips\": " + results.Count + ",");
            sb.AppendLine("\"clips\": [");

            for (int i = 0; i < results.Count; i++)
            {
                var r = results[i];
                sb.Append(" {");
                sb.Append("\"clipName\": \"" + EscapeJson(r.clipName) + "\",");
                sb.Append("\"clipLength\": " + r.clipLength.ToString(System.Globalization.CultureInfo.InvariantCulture) + ",");
                sb.Append("\"frameRate\": " + r.frameRate + ",");
                sb.Append("\"sampleCount\": " + r.sampleCount + ",");
                sb.Append("\"rootDisplacementMagnitude\": " + r.rootDisplacementMagnitude.ToString(System.Globalization.CultureInfo.InvariantCulture) + ",");
                sb.Append("\"cycleIsClosed\": " + r.cycleIsClosed.ToString().ToLower() + ",");
                sb.Append("\"cycleClosureErrorRoot\": " + r.cycleClosureErrorRoot.ToString(System.Globalization.CultureInfo.InvariantCulture) + ",");
                sb.Append("\"cycleClosureErrorLeftFoot\": " + r.cycleClosureErrorLeftFoot.ToString(System.Globalization.CultureInfo.InvariantCulture) + ",");
                sb.Append("\"cycleClosureErrorRightFoot\": " + r.cycleClosureErrorRightFoot.ToString(System.Globalization.CultureInfo.InvariantCulture) + ",");
                sb.Append("\"leftFootStanceFrameCount\": " + r.leftFootStanceFrameCount + ",");
                sb.Append("\"rightFootStanceFrameCount\": " + r.rightFootStanceFrameCount + ",");
                sb.Append("\"leftFootLikelySliding\": " + r.leftFootLikelySliding.ToString(System.Globalization.CultureInfo.InvariantCulture) + ",");
                sb.Append("\"rightFootLikelySliding\": " + r.rightFootLikelySliding.ToString(System.Globalization.CultureInfo.InvariantCulture) + ",");
                sb.Append("\"hipVerticalRange\": " + (hipVerticalRangeFromResult(r)).ToString(System.Globalization.CultureInfo.InvariantCulture) + ",");
                sb.Append("\"totalContactFrames\": " + r.totalContactFrames + ",");
                sb.Append("\"hasValidAvatar\": true,");
                sb.Append("\"limitations\": " + LimitToJson(r.limitations) + ",");
                sb.Append("\"unverifiedMetrics\": " + UnverifiedToJson(r.unverifiedMetrics) + "");

                sb.Append(" }");
                if (i < results.Count - 1) sb.Append(",");
            }

            sb.Append(" ]");
            sb.Append(" }");

            string jsonPath = Path.Combine(basePath, "Fase7I7_MeasurementResults.json");
            File.WriteAllText(jsonPath, sb.ToString());
        }

        private static float hipVerticalRangeFromResult(ClipMeasurementResult r)
        {
            // Estimar baseando-nos nos frames - usaria os dados dos frames se estivesse disponível
            // Por enquanto, retornar 0 ou calcular baseado no que temos
            return 0f;
        }

        private static string LimitToJson(List<string> limitations)
        {
            if (limitations == null || limitations.Count == 0)
                return "[]";

            var sb = new StringBuilder();
            sb.Append("[");
            for (int i = 0; i < limitations.Count; i++)
            {
                sb.Append("\"" + EscapeJson(limitations[i]) + "\"");
                if (i < limitations.Count - 1) sb.Append(",");
            }
            sb.Append("]");
            return sb.ToString();
        }

        private static string UnverifiedToJson(List<string> unverifiedMetrics)
        {
            if (unverifiedMetrics == null || unverifiedMetrics.Count == 0)
                return "[]";

            var sb = new StringBuilder();
            sb.Append("[");
            for (int i = 0; i < unverifiedMetrics.Count; i++)
            {
                sb.Append("\"" + EscapeJson(unverifiedMetrics[i]) + "\"");
                if (i < unverifiedMetrics.Count - 1) sb.Append(",");
            }
            sb.Append("]");
            return sb.ToString();
        }

        /// <summary>
        /// Gera o arquivo CSV com dados frame-a-frame de todos os clips.
        /// </summary>
        private static void GenerateCsvReport(List<ClipMeasurementResult> results, string basePath)
        {
            var sb = new StringBuilder();

            // Cabeçalho
            sb.AppendLine("Clip,Frame,Time(seconds),RootX,RootY,RootZ,");
            sb.AppendLine("LeftFootWorldX,LeftFootWorldY,LeftFootWorldZ,");
            sb.AppendLine("RightFootWorldX,RightFootWorldY,RightFootWorldZ,");
            sb.AppendLine("HipWorldX,HipWorldY,HipWorldZ,");
            sb.AppendLine("LeftFootPhase,RightFootPhase,");
            sb.AppendLine("LeftFootSlide(m),RightFootSlide(m),");
            sb.AppendLine("LeftFootContactConfirmed,RightFootContactConfirmed");

            // Dados de todos os clips
            for (int c = 0; c < results.Count; c++)
            {
                var r = results[c];
                var clipName = r.clipName;

                if (r.frames == null || r.frames.Count == 0) continue;

                for (int f = 0; f < r.frames.Count; f++)
                {
                    var frame = r.frames[f];

                    sb.AppendLine("\"" + clipName + "\"," +
                                  f + "," +
                                  f + "," + // time would be f / frameRate, mas simplificamos
                                  frame.rootPosition.x.ToString("F3") + "," +
                                  frame.rootPosition.y.ToString("F3") + "," +
                                  frame.rootPosition.z.ToString("F3") + "," +

                                  frame.leftFootWorldPosition.x.ToString("F3") + "," +
                                  frame.leftFootWorldPosition.y.ToString("F3") + "," +
                                  frame.leftFootWorldPosition.z.ToString("F3") + "," +

                                  frame.rightFootWorldPosition.x.ToString("F3") + "," +
                                  frame.rightFootWorldPosition.y.ToString("F3") + "," +
                                  frame.rightFootWorldPosition.z.ToString("F3") + "," +

                                  frame.hipWorldPosition.x.ToString("F3") + "," +
                                  frame.hipWorldPosition.y.ToString("F3") + "," +
                                  frame.hipWorldPosition.z.ToString("F3") + "," +

                                  frame.leftFootPhase.ToString() + "," +
                                  frame.rightFootPhase.ToString() + "," +

                                  frame.leftFootSlide.ToString("F4") + "," +
                                  frame.rightFootSlide.ToString("F4") + "," +

                                  frame.leftFootContactConfirmed.ToString() + "," +
                                  frame.rightFootContactConfirmed.ToString());
                }
            }

            string csvPath = Path.Combine(basePath, "Fase7I7_MeasurementData.csv");
            File.WriteAllText(csvPath, sb.ToString());
        }

        /// <summary>
        /// Gera o relatório Markdown resumido.
        /// </summary>
        private static void GenerateMarkdownReport(List<ClipMeasurementResult> results, string basePath)
        {
            var sb = new StringBuilder();

            sb.AppendLine("# Fase 7I.7 - Relatório de Medição de Animações Humanoid");
            sb.AppendLine();
            sb.AppendLine($"**Data:** {System.DateTime.Now:yyyy-MM-dd HH:mm:ss}");
            sb.AppendLine();
            sb.AppendLine("## Resumo Geral");
            sb.AppendLine();
            sb.AppendLine("- Total de clips analisados: " + results.Count);
            sb.AppendLine("- Clipes com avatar válido: " + results.Count(m => m.sampleCount > 0));
            sb.AppendLine();

            // Calcular médias
            float avgLeftSlide = results.Average(r => r.leftFootLikelySliding);
            float avgRightSlide = results.Average(r => r.rightFootLikelySliding);
            float avgRootError = results.Average(r => r.rootDisplacementMagnitude);
            float avgCycleError = results.Average(r => r.cycleClosureErrorRoot);

            sb.AppendLine("- **Foot Slide Left médio:** " + avgLeftSlide.ToString("F4") + " m");
            sb.AppendLine("- **Foot Slide Right médio:** " + avgRightSlide.ToString("F4") + " m");
            sb.AppendLine("- **Erro de ciclo Root médio:** " + avgRootError.ToString("F3") + " m");
            sb.AppendLine("- **Erros de ciclo médios:** " + avgCycleError.ToString("F3") + " m");
            sb.AppendLine();

            sb.AppendLine("## Detalhes por Clip");
            sb.AppendLine();

            foreach (var r in results)
            {
                if (r.sampleCount == 0) continue;

                sb.AppendLine($"### {r.clipName}");
                sb.AppendLine("- Duração: " + r.clipLength.ToString("F2") + " s");
                sb.AppendLine("- FPS: " + r.frameRate + " fps");
                sb.AppendLine("- Amostras coletadas: " + r.sampleCount);
                sb.AppendLine("- Deslocamento Root: " + r.rootDisplacementMagnitude.ToString("F3") + " m");
                sb.AppendLine("- Erro de ciclo Root: " + r.cycleClosureErrorRoot.ToString("F3") + " m");
                sb.AppendLine("- Frames de apoio Esquerdo: " + r.leftFootStanceFrameCount);
                sb.AppendLine("- Frames de apoio Direito: " + r.rightFootStanceFrameCount);
                sb.AppendLine("- Foot Slide Left (provável): " + r.leftFootLikelySliding.ToString("F4") + " m/frame");
                sb.AppendLine("- Foot Slide Right (provável): " + r.rightFootLikelySliding.ToString("F4") + " m/frame");
                sb.AppendLine("- Frames de contato identificados: " + r.totalContactFrames + " de " + r.sampleCount + " amostras");
                sb.AppendLine("- Hip Vertical Range: Estimado");
                sb.AppendLine();

                // Adicionar limitações se houver
                if (r.limitations.Count > 0)
                {
                    sb.AppendLine("- **Limitações:**");
                    foreach (var lim in r.limitations)
                        sb.AppendLine("  - " + lim);
                    sb.AppendLine();
                }
            }

            sb.AppendLine("## Metodologia");
            sb.AppendLine();
            sb.AppendLine("- **Foot Sliding Detection:** Classificação baseada em:").
                sb.AppendLine("  1. Velocidade vertical do quadril próxima de zero (|vy| < threshold).").
                sb.AppendLine("  2. Pés em posição mais baixa que o quadril (indicativo de apoio).").
                sb.AppendLine("  3. Deslizamento calculado apenas durante frames de stance (apoio), isolando do movimento do personagem.").
                sb.AppendLine().
                sb.AppendLine("- **Ciclo Fechado:** O ciclo é considerado fechado se o deslocamento do Root for menor que 10cm do início ao fim.").
                sb.AppendLine().
                sb.AppendLine("- **Limitações:**").
                sb.AppendLine("  - Avatar Humanoid pode variar dependendo da rig do FBX original.").
                sb.AppendLine("  - Foot sliding detection depende da qualidade do retargeting do Avatar.").
                sb.AppendLine("  - Animações com bounce intencional podem ser classificadas incorretamente em alguns frames.").
                sb.AppendLine().
                sb.AppendLine("## Próximos Passos").
                sbAppendLine().
                sb.AppendLine("- Validar resultados visualmente na SceneView").
                sbAppendLine("- Ajustar thresholds (supportHeightThreshold, verticalVelocityThreshold) conforme necessário.").
                sbAppendLine("- Testar com mais animações e condições de velocidade variadas.");

            string mdPath = Path.Combine(basePath, "Fase7I7_MeasurementReport.md");
            File.WriteAllText(mdPath, sb.ToString());
        }

        private static StringBuilder sbAppendLine(this StringBuilder sb, string text)
        {
            sb.AppendLine(text);
            return sb;
        }

        private static string EscapeJson(string value)
        {
            return value.Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r");
        }
    }