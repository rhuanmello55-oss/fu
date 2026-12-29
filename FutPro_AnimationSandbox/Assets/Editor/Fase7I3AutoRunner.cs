using System;
using System.IO;
using UnityEditor;
using UnityEngine;

// Fase 7I.3: executa setup+testes+captura na instancia JA ABERTA do Editor,
// sem fechar o Unity e sem batchmode. Disparo: arquivo Fase7I3_REQUEST.txt
// na raiz do projeto (apagado no disparo para nao repetir).
// Resultados: Logs/Fase7I3_Results.txt
[InitializeOnLoad]
public static class Fase7I3AutoRunner
{
    static string Root => Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
    static string RequestFile => Path.Combine(Root, "Fase7I3_REQUEST.txt");
    static string ActiveFile => Path.Combine(Root, "Fase7I3_CAPTURE_ACTIVE.txt");
    static string ResultsFile => Path.Combine(Root, "Logs", "Fase7I3_Results.txt");
    static bool armed;

    static Fase7I3AutoRunner()
    {
        EditorApplication.update += OnEditorUpdate;
        if (File.Exists(RequestFile) && !armed)
        {
            armed = true;
            try { File.Delete(RequestFile); } catch { }
            EditorApplication.delayCall += ExecuteAll;
        }
    }

    static void Log(string line)
    {
        Debug.Log("[Fase7I3] " + line);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(ResultsFile));
            File.AppendAllText(ResultsFile, DateTime.Now.ToString("HH:mm:ss") + " " + line + "\n");
        }
        catch { }
    }

    static void ExecuteAll()
    {
        try
        {
            var setup = Fase7I2Setup.AddLocomotionStatesCore();
            Log($"setup7I2 exit={setup} (idempotente: estados existentes sao ignorados)");
            var tests72 = Fase7I2Tests.RunCore();
            Log($"tests7I2 failures={tests72}");
            var tests7J = Fase7JTests.RunCore();
            Log($"tests7J failures={tests7J}");

            // Captura individual (Fase 7I.1B): entra em Play Mode na cena da galeria
            // ja aberta; FutProLocomotionGalleryRuntime.CaptureIndividualFrames roda.
            File.WriteAllText(ActiveFile, DateTime.UtcNow.ToString("o"));
            Log("entering playmode for capture");
            EditorApplication.EnterPlaymode();
        }
        catch (Exception e)
        {
            Log("EXCEPTION " + e);
        }
    }

    static void OnEditorUpdate()
    {
        if (!File.Exists(ActiveFile)) return;
        if (!EditorApplication.isPlaying) return;
        // Sai do Play Mode 30s apos a marcacao (captura leva poucos segundos;
        // a margem cobre compilacao/reimport).
        var marked = File.GetCreationTimeUtc(ActiveFile);
        if (DateTime.UtcNow - marked > TimeSpan.FromSeconds(30))
        {
            try { File.Delete(ActiveFile); } catch { }
            Log("capture window done, exiting playmode");
            EditorApplication.ExitPlaymode();
        }
    }
}
