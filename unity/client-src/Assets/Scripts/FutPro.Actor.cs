using UnityEngine;

namespace FutPro
{
    public class FutProActor : MonoBehaviour
    {
        public bool goalkeeper;
        Animator animator;
        string current;
        Renderer[] skins;

        void Awake()
        {
            animator = GetComponentInChildren<Animator>();
            if (animator != null) animator.applyRootMotion = false;
            skins = GetComponentsInChildren<Renderer>();
            if (animator != null) animator.cullingMode = AnimatorCullingMode.CullUpdateTransforms;
        }

        public void Tint(Color color)
        {
            if (skins == null) return;
            foreach (var skin in skins)
            {
                if (skin == null) continue;
                foreach (var material in skin.materials)
                {
                    if (material.HasProperty("_BaseColor")) material.SetColor("_BaseColor", Color.Lerp(material.GetColor("_BaseColor"), color, 0.45f));
                    else if (material.HasProperty("_Color")) material.color = Color.Lerp(material.color, color, 0.45f);
                }
            }
        }

        public void Apply(MatchPlayer player)
        {
            if (animator == null) return;
            var next = StateOf(player);
            if (next == current) return;
            current = next;
            animator.CrossFadeInFixedTime(next, 0.12f, 0);
        }

        string StateOf(MatchPlayer player)
        {
            if (goalkeeper)
            {
                if (player.action == "defesa") return "Catch";
                if (player.action == "mergulho") return "Dive";
                if (player.action == "bloqueio") return "Block";
                if (player.action == "reposicao") return "Throw";
                if (player.speed > 1.2f) return "Sidestep";
                return "Idle";
            }
            if (player.action == "chute") return "Kick";
            if (player.action == "passe") return "Pass";
            if (player.action == "carrinho") return "Tackle";
            if (player.action == "cabeceio") return "Header";
            if (player.action == "controle") return "Receive";
            if (player.action == "drible") return "Dribble";
            if (player.speed > 4.2f) return "Run";
            if (player.speed > 1.1f) return "Dribble";
            return "Idle";
        }
    }
}
