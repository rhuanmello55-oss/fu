using System;
using FutPro;
using UnityEditor;
using UnityEngine;

// Fase 7J (sandbox): classificacao de dominio + recepcao integrada.
// Uso: -executeMethod Fase7JTests.Run  (requer Editor fechado no projeto)
public static class Fase7JTests
{
    static int fails;
    // Fase 7I.4: resultados estruturados para relatorio (limpos a cada RunCore).
    public static readonly System.Collections.Generic.List<string> Results = new System.Collections.Generic.List<string>();

    static void Check(string name, bool ok, string detail = "")
    {
        var line = $"{(ok ? "PASS" : "FAIL")} {name} {detail}";
        Debug.Log("[Fase7J] " + line);
        Results.Add(line);
        if (!ok) fails++;
    }

    static PlayerDto Mk(int attr) => new PlayerDto { ritmo = attr, chute = attr, passe = attr, drible = attr, defesa = attr, fisico = attr };

    static MatchState Fresh(out MatchPlayer receiver, int receiverSlot = 9)
    {
        var home = new PlayerDto[11];
        var away = new PlayerDto[11];
        for (var i = 0; i < 11; i++) { home[i] = Mk(100); away[i] = Mk(90); }
        var m = MatchSim.Create(home, away);
        m.freezeUntil = 0f;
        m.time = 10f;
        m.phase = "primeiro";
        m.duration = 180f;
        receiver = m.players[receiverSlot];
        receiver.x = 0f; receiver.z = 0f; receiver.vx = 0f; receiver.vz = 0f; receiver.dir = Mathf.PI * 0.5f;
        receiver.speed = 0f;
        // Afasta os demais para nao interferirem no contato.
        for (var i = 0; i < 22; i++)
        {
            if (i == receiverSlot) continue;
            m.players[i].x = i < 11 ? -40f : 40f;
            m.players[i].z = -30f + i;
            m.players[i].vx = m.players[i].vz = 0f;
            m.players[i].speed = 0f;
            m.players[i].homeX = m.players[i].x;
            m.players[i].homeZ = m.players[i].z;
        }
        m.owner = -1;
        m.lastTouch = 7;
        m.passReceiver = receiverSlot;
        m.ballCurve = 0f;
        m.touchLockSlot = -1;
        return m;
    }

    static void StepFor(MatchState m, float seconds)
    {
        var t = 0f;
        while (t < seconds)
        {
            MatchSim.Step(m, 1f / 60f);
            t += 1f / 60f;
        }
    }

    public static void Run()
    {
        EditorApplication.Exit(RunCore());
    }

    // Sem Exit: seguro para a instancia aberta do Editor (Fase 7I.3/7I.4).
    public static int RunCore()
    {
        fails = 0;
        Results.Clear();
        // Classificacao pura (sem cena).
        Check("classify-chapa", MatchSim.ClassifyReception(0.3f, 6f, 0f, 2f, true, out _) == "dominio_chapa");
        Check("classify-sola", MatchSim.ClassifyReception(0.3f, 5f, 0f, 0f, true, out _) == "dominio_sola");
        Check("classify-primeiro-toque", MatchSim.ClassifyReception(0.3f, 13f, 0f, 3f, true, out var lead1) == "primeiro_toque" && lead1 > 0.8f);
        Check("classify-amortecimento-rapida", MatchSim.ClassifyReception(0.3f, 10f, 0f, 1f, true, out _) == "amortecimento");
        Check("classify-coxa", MatchSim.ClassifyReception(1.0f, 5f, -1f, 1f, true, out _) == "dominio_coxa");
        Check("classify-peito", MatchSim.ClassifyReception(1.5f, 8f, -1f, 1f, true, out _) == "dominio_peito");
        Check("classify-cushion-queda", MatchSim.ClassifyReception(1.4f, 9f, -5f, 1f, true, out _) == "amortecimento");
        Check("classify-cabecio-alta", MatchSim.ClassifyReception(2.0f, 8f, -1f, 1f, false, out _) == "cabeceio");
        Check("classify-controle-proximo", MatchSim.ClassifyReception(0.3f, 4f, 0f, 1f, false, out _) == "controle_proximo");

        // Integracao: passe rasteiro lento -> dominio_chapa com posse.
        var sawChapa = false;
        for (var attempt = 0; attempt < 12 && !sawChapa; attempt++)
        {
            var m = Fresh(out var recv);
            recv.vx = 2f; recv.vz = 0f; recv.speed = 2f;
            m.ballX = -3f; m.ballZ = 0f; m.ballY = 0.3f; m.ballVy = 0f;
            m.ballVx = 6f; m.ballVz = 0f;
            StepFor(m, 1.2f);
            sawChapa = m.owner == 9 && recv.action == "dominio_chapa";
        }
        Check("integration-chapa", sawChapa);

        // Integracao: bola alta caindo no receptor pretendido -> dominio_peito.
        var sawPeito = false;
        for (var attempt = 0; attempt < 12 && !sawPeito; attempt++)
        {
            var m = Fresh(out var recv);
            recv.dir = Mathf.PI * 0.5f;
            m.ballX = -2.5f; m.ballZ = 0f; m.ballY = 2.2f; m.ballVy = -6f;
            m.ballVx = 7f; m.ballVz = 0f;
            StepFor(m, 1.2f);
            sawPeito = recv.action == "dominio_peito" || recv.action == "amortecimento";
        }
        Check("integration-peito", sawPeito);

        // Integracao: toque pesado nao cola — bola segue livre apos primeiro contato.
        var heavyFree = false;
        var mH = Fresh(out var recvH);
        recvH.vx = 3f; recvH.vz = 0f; recvH.speed = 3f;
        mH.ballX = -1.2f; mH.ballZ = 0f; mH.ballY = 0.3f; mH.ballVy = 0f;
        mH.ballVx = 16f; mH.ballVz = 0f;
        for (var step = 0; step < 90 && !heavyFree; step++)
        {
            MatchSim.Step(mH, 1f / 60f);
            if (recvH.action == "primeiro_toque" && mH.owner < 0) heavyFree = true;
        }
        Check("integration-heavy-touch", heavyFree, $"owner={mH.owner} action={recvH.action}");

        Debug.Log(fails == 0 ? "[Fase7J] ALL_PASS" : $"[Fase7J] FAILURES={fails}");
        return fails;
    }
}
