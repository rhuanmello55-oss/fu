using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Fase 7I.4: validacao segura dentro do Editor aberto.
// NENHUM item de menu chama EditorApplication.Exit — apenas os wrappers
// BatchMode (Fase7I2Setup.AddLocomotionStates / Fase7I2Tests.Run /
// Fase7JTests.Run) encerram o processo, e so em batchmode.
public static class Fase7I4ValidationMenu
{
    const string MenuRoot = "Tools/FutPro/Fase 7I.4/";

    [MenuItem(MenuRoot + "1. Setup Locomotion States (7I.2)")]
    static void SetupFromMenu()
    {
        var code = Fase7I2Setup.AddLocomotionStatesCore();
        var msg = code == 0
            ? "Setup 7I.2 concluido (estados Walk/Jog/Sprint/Lateral/Backward garantidos no Player.controller do sandbox)."
            : $"Setup 7I.2 falhou (codigo {code}). Veja o Console.";
        Debug.Log("[Fase7I4] " + msg);
        EditorUtility.DisplayDialog("Fase 7I.4", msg, "OK");
    }

    [MenuItem(MenuRoot + "2. Run Validation 7I.2 + 7J (no exit)")]
    static void RunValidationFromMenu()
    {
        var fails72 = Fase7I2Tests.RunCore();
        var fails7J = Fase7JTests.RunCore();

        var report = new StringBuilder();
        report.AppendLine("# Fase 7I.4 — Relatorio de validacao (execucao no Editor aberto)");
        report.AppendLine();
        report.AppendLine($"Data: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        report.AppendLine();
        report.AppendLine("## Fase 7I.2 — locomoção");
        foreach (var line in Fase7I2Tests.Results) report.AppendLine("- " + line);
        report.AppendLine($"**Falhas 7I.2: {fails72}**");
        report.AppendLine();
        report.AppendLine("## Fase 7J — recepção/domínio");
        foreach (var line in Fase7JTests.Results) report.AppendLine("- " + line);
        report.AppendLine($"**Falhas 7J: {fails7J}**");
        report.AppendLine();
        report.AppendLine("Execução nao encerra o Editor. Aprovação visual continua pendente onde aplicável.");

        var root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        var logPath = Path.Combine(root, "Logs", "Fase7I4_Report.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(logPath));
        File.WriteAllText(logPath, report.ToString());
        var mdPath = Path.Combine(Application.dataPath, "ExternalAnimationTests/Reports/Fase7I/Fase7I4_Validation_Report.md");
        Directory.CreateDirectory(Path.GetDirectoryName(mdPath));
        File.WriteAllText(mdPath, report.ToString());
        AssetDatabase.Refresh();

        var total = fails72 + fails7J;
        var msg = total == 0
            ? $"Validação concluída: 7I.2 e 7J sem falhas.\nRelatório: Logs/Fase7I4_Report.txt"
            : $"Validação concluída com {total} falha(s) (7I.2={fails72}, 7J={fails7J}).\nRelatório: Logs/Fase7I4_Report.txt";
        Debug.Log("[Fase7I4] " + msg);
        EditorUtility.DisplayDialog("Fase 7I.4", msg, "OK");
    }

    [MenuItem(MenuRoot + "3. Capture Locomotion Frames (Play Mode)")]
    static void CaptureFromMenu()
    {
        // Reusa o runner da 7I.3: ao entrar em Play Mode, a galeria captura
        // 12 frames por clip; o runner sai do Play Mode apos a janela.
        var root = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        File.WriteAllText(Path.Combine(root, "Fase7I3_REQUEST.txt"), "setup+tests+capture");
        Debug.Log("[Fase7I4] Captura agendada (Fase7I3_REQUEST.txt). O runner entra em Play Mode e sai sozinho.");
        EditorUtility.DisplayDialog("Fase 7I.4",
            "Captura agendada. O Editor vai recompilar/entrar em Play Mode e sair sozinho apos capturar.\nResultados em Logs/Fase7I3_Results.txt", "OK");
    }
}
