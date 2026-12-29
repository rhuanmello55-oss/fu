using System;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Fase 7I.4: validação segura INSTANTÂNEA na instancia aberta do Editor,
// sem fechar o Unity e sem precisar de Play Mode. Disparo: arquivo
// Fase7I4_VALIDATION_REQUEST.txt na raiz do projeto.
// Resultados: Logs/Fase7I4_Request_Results.txt
[InitializeOnLoad]
public static class Fase7I4ValidationRunner
{
    static string Root => Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
    static string RequestFile => Path.Combine(Root, "Fase7I4_VALIDATION_REQUEST.txt");
    static string ResultsFile => Path.Combine(Root, "Logs", "Fase7I4_Request_Results.txt");
    static bool armed;

    static Fase7I4ValidationRunner()
    {
        EditorApplication.update += OnEditorUpdate;
        if (File.Exists(RequestFile) && !armed)
        {
            armed = true;
            try { File.Delete(RequestFile); } catch { }
            EditorApplication.delayCall += ExecuteValidation;
        }
    }

    static void Log(string line)
    {
        Debug.Log("[Fase7I4] " + line);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ResultsFile));
            File.AppendAllText(ResultsFile, DateTime.Now.ToString("HH:mm:ss") + " " + line + "\n");
        }
        catch { }
    }

    static void ExecuteValidation()
    {
        var report = new StringBuilder();
        report.AppendLine("# Fase 7I.4 — Relatorio de validacao (execucao no Editor aberto)");
        report.AppendLine();
        report.AppendLine($"Data: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        report.AppendLine();

        // 1. Setup Locomotion States
        Log("Executando setup 7I.2...");
        report.AppendLine("## 1. Setup Locomotion States (7I.2)");
        var setupCode = Fase7I2Setup.AddLocomotionStatesCore();
        var setupMsg = setupCode == 0
            ? "Setup 7I.2 concluido (estados Walk/Jog/Sprint/Lateral/Backward garantidos)"
            : $"Setup 7I.2 falhou (codigo {setupCode})";
        report.AppendLine($"- {setupMsg}");
        Log(setupMsg);

        // 2. Run Fase 7I.2 Tests
        Log("Executando testes 7I.2...");
        report.AppendLine();
        report.AppendLine("## 2. Testes Fase 7I.2 — locomocao");
        var fails72 = Fase7I2Tests.RunCore();
        foreach (var line in Fase7I2Tests.Results)
        {
            report.AppendLine($"- {line}");
            Log($"7I.2: {line}");
        }
        report.AppendLine($"**Falhas 7I.2: {fails72}**");

        // 3. Run Fase 7J Tests
        Log("Executando testes 7J...");
        report.AppendLine();
        report.AppendLine("## 3. Testes Fase 7J — recepcao/domínio");
        var fails7J = Fase7JTests.RunCore();
        foreach (var line in Fase7JTests.Results)
        {
            report.AppendLine($"- {line}");
            Log($"7J: {line}");
        }
        report.AppendLine($"**Falhas 7J: {fails7J}**");

        // 4. Summary
        report.AppendLine();
        report.AppendLine("## 4. Resumo");
        var total = fails72 + fails7J;
        var summary = total == 0
            ? "TODOS OS TESTES PASSARAM"
            : $"{total} falha(s) (7I.2={fails72}, 7J={fails7J})";
        report.AppendLine($"**Resultado: {summary}**");
        report.AppendLine();
        report.AppendLine("Execução concluída SEM fechar o Editor.");

        // Salvar relatório
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ResultsFile));
            File.WriteAllText(ResultsFile, report.ToString());
        }
        catch { }

        Log($"Validação concluída: {summary}");
    }

    static void OnEditorUpdate()
    {
        // Limpa a flag após execução
        if (armed && !File.Exists(RequestFile))
        {
            // Mantém o listener ativo caso novo pedidos cheguem
        }
    }
}