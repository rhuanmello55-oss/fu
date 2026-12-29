using System;
using FutPro;
using UnityEditor;
using UnityEngine;

// Fase 7B — testes de logica da simulacao de bola (sem cena).
// Uso: Unity -batchmode -projectPath <projeto> -executeMethod Fase7BTests.Run
[Unity.Scripting.LifecycleManagement.NoAutoStaticsCleanup]
public static class Fase7BTests
{
    static int fails;

    static void Check(string name, bool ok, string detail = "")
    {
        Debug.Log($"[Fase7B] {(ok ? "PASS" : "FAIL")} {name} {detail}");
        if (!ok) fails++;
    }

    static PlayerDto Mk(int attr) => new PlayerDto { ritmo = attr, chute = attr, passe = attr, drible = attr, defesa = attr, fisico = attr };

    static MatchState Fresh()
    {
        var home = new PlayerDto[11];
        var away = new PlayerDto[11];
        for (var i = 0; i < 11; i++) { home[i] = Mk(80); away[i] = Mk(80); }
        var m = MatchSim.Create(home, away);
        m.freezeUntil = 0f;
        m.time = 10f;
        m.phase = "primeiro";
        m.duration = 180f;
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
        // 1) Kick agenda contato sem lancar a bola; token errado/duplicado nao executa.
        var m = Fresh();
        m.owner = 9; m.control = 9;
        var okKick = MatchSim.Kick(m, "passe_curto");
        var p9 = m.players[9];
        Check("kick-pending", okKick && p9.pendingActive && m.owner == 9 && m.ballVx == 0f && m.ballVz == 0f,
            $"pending={p9.pendingActive} owner={m.owner}");
        var token = p9.pendingToken;
        Check("wrong-token", !MatchSim.TryExecutePendingContact(m, 9, token + 999) && m.owner == 9);
        Check("correct-token", MatchSim.TryExecutePendingContact(m, 9, token) && m.owner == -1 && !p9.pendingActive
            && (m.ballVx != 0f || m.ballVz != 0f), $"vx={m.ballVx:F1} vz={m.ballVz:F1} receiver={m.passReceiver}");
        Check("duplicate-token", !MatchSim.TryExecutePendingContact(m, 9, token));

        // 2) Failsafe temporal sem ator.
        var m2 = Fresh();
        m2.owner = 9; m2.control = 9;
        MatchSim.Kick(m2, "chute");
        StepFor(m2, 0.4f);
        var stillPending = m2.players[9].pendingActive && m2.owner == 9;
        StepFor(m2, 0.8f);
        Check("failsafe", stillPending && m2.owner == -1, $"owner={m2.owner}");

        // 3) Cancelamento ao perder a bola.
        var m3 = Fresh();
        m3.owner = 9; m3.control = 9;
        MatchSim.Kick(m3, "chute");
        m3.owner = 14;
        StepFor(m3, 0.2f);
        Check("cancel-on-steal", !m3.players[9].pendingActive && m3.owner == 14);

        // 4) Curvatura (folha seca).
        var m4 = Fresh();
        m4.owner = 9; m4.control = 9; m4.inputZ = 0.8f;
        MatchSim.Kick(m4, "chute_folha");
        MatchSim.TryExecutePendingContact(m4, 9, m4.players[9].pendingToken);
        Check("curve", Math.Abs(m4.ballCurve) > 0.01f, $"curve={m4.ballCurve:F1}");

        // 5) Tipos de passe agendam com receptor.
        foreach (var kind in new[] { "passe_longo", "enfiada", "cruzamento", "passe_rasteiro", "passe_elevado" })
        {
            var mm = Fresh();
            mm.owner = 9; mm.control = 9;
            var ok = MatchSim.Kick(mm, kind);
            Check("kind-" + kind, ok && mm.players[9].pendingActive && mm.players[9].pendingReceiver >= 0,
                $"receiver={mm.players[9].pendingReceiver}");
        }

        // 6) Bola volta a ser controlada apos o passe.
        var m6 = Fresh();
        m6.owner = 9; m6.control = 9;
        MatchSim.Kick(m6, "passe_curto");
        MatchSim.TryExecutePendingContact(m6, 9, m6.players[9].pendingToken);
        StepFor(m6, 6f);
        Check("ball-resumes", m6.owner >= 0 || m6.lastTouch >= 0, $"owner={m6.owner} lastTouch={m6.lastTouch}");

        // 7) Simulacao longa com ator simulado disparando o contato.
        var m7 = Fresh();
        for (var s = 0; s < 1800; s++)
        {
            m7.inputX = 0.3f; m7.inputZ = 0.1f;
            if (m7.owner == m7.control && s % 420 == 200) MatchSim.Kick(m7, s % 840 == 200 ? "chute" : "passe");
            MatchSim.Step(m7, 1f / 60f);
            var cp = m7.players[m7.control];
            if (cp.pendingActive && cp.action == cp.pendingAction)
                MatchSim.TryExecutePendingContact(m7, m7.control, cp.pendingToken);
        }
        Check("sim-30s", m7.time > 0f && m7.players.Length == 22, $"time={m7.time:F1} gols={m7.homeGoals}x{m7.awayGoals} fase={m7.phase}");

        Debug.Log(fails == 0 ? "[Fase7B] ALL_PASS" : $"[Fase7B] FAILURES={fails}");
        EditorApplication.Exit(fails);
    }
}
