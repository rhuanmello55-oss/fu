using Unity.Scripting.LifecycleManagement;

namespace FutPro
{
    // Fase 7B — definicoes de contato bola/jogador.
    //
    // Auditoria (Fase 7A): nenhum clip possui Animation Events e nenhum ponto
    // de contato foi visualmente confirmado em Kick Soccerball/Pass/Header.
    // Por isso SyncFinalized=false: a sincronizacao NAO esta finalizada.
    // Os tempos abaixo sao apenas duracoes/failsafes; NormalizedTime=-1 marca
    // contato nao confirmado (pendencia registrada). Quando um frame de
    // contato for confirmado no Animation window do Unity, adicionar o
    // Animation Event OnBallContactMoment no clip e marcar Confirmed=true
    // com o NormalizedTime real — nenhum tempo deve ser chutado aqui.
    [NoAutoStaticsCleanup]
    public static class BallContactDefinitions
    {
        public sealed class Def
        {
            public string AnimAction;       // MatchPlayer.action ("chute"/"passe")
            public string AnimatorState;    // estado no Animator
            public float ClipDuration;      // s (auditoria Fase 4/7A)
            public float NormalizedTime;    // -1 = nao confirmado
            public bool Confirmed;
            public float FailsafeSeconds;   // executa mesmo sem ator (ex.: rig reserva)
        }

        public static readonly Def Kick = new Def
        {
            AnimAction = "chute", AnimatorState = "Kick",
            ClipDuration = 0.567f, NormalizedTime = -1f, Confirmed = false,
            FailsafeSeconds = 0.65f
        };

        public static readonly Def Pass = new Def
        {
            AnimAction = "passe", AnimatorState = "Pass",
            ClipDuration = 1.600f, NormalizedTime = -1f, Confirmed = false,
            FailsafeSeconds = 0.90f
        };

        public static readonly Def Throw = new Def
        {
            AnimAction = "reposicao", AnimatorState = "Throw",
            ClipDuration = 3.833f, NormalizedTime = -1f, Confirmed = false,
            FailsafeSeconds = 0.90f
        };

        public static Def ForAction(string action)
        {
            if (action == "chute") return Kick;
            if (action == "passe") return Pass;
            if (action == "reposicao") return Throw;
            return null;
        }

        // Com contato nao confirmado, o disparo provisório ocorre assim que o
        // Animator entra no estado da acao (mesma temporizacao de hoje). Assim
        // que NormalizedTime for confirmado, passa a valer o marcador real.
        public static bool IsDue(Def def, float normalizedTime)
        {
            if (def == null) return false;
            return def.Confirmed ? normalizedTime >= def.NormalizedTime : normalizedTime >= 0f;
        }
    }
}
