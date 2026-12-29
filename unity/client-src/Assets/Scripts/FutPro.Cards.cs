using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FutPro
{
    public static class CardArt
    {
        public static Texture2D Frame(string raridade)
        {
            return Resources.Load<Texture2D>(Catalog.FrameOf(raridade));
        }

        public static bool HasBakedStats(string raridade)
        {
            return raridade != "idolo-raro";
        }

        public static Color CoverColor(string raridade)
        {
            return raridade switch
            {
                "prata" => new Color(0.16f, 0.16f, 0.18f, 0.94f),
                "ouro-comum" => new Color(0.38f, 0.28f, 0.08f, 0.94f),
                "ouro-raro" => new Color(0.12f, 0.08f, 0.16f, 0.94f),
                "elite" => new Color(0.28f, 0.05f, 0.05f, 0.94f),
                "lendario" => new Color(0.16f, 0.06f, 0.24f, 0.94f),
                "idolo-comum" => new Color(0.04f, 0.16f, 0.13f, 0.94f),
                _ => new Color(0.16f, 0.08f, 0.05f, 0.94f)
            };
        }

        public static string Surname(string nome)
        {
            if (string.IsNullOrWhiteSpace(nome)) return "";
            var parts = nome.Split(' ');
            return parts[parts.Length - 1].ToUpperInvariant();
        }
    }

    public partial class FutProApp
    {
        void PaintLiveCard(Transform parent, OwnedCard card, PlayerDto player, string posLabel, bool compact = false)
        {
            if (player == null) return;
            var rarity = player.raridade ?? "bronze";
            if (CardArt.HasBakedStats(rarity))
            {
                var cover = HomePanel(parent, "CoverStats", new Vector2(0.07f, 0.50f), new Vector2(0.44f, 0.84f), Vector2.zero, Vector2.zero, CardArt.CoverColor(rarity), HomeChrome.Pill());
                cover.GetComponent<Image>().raycastTarget = false;
            }

            var ovrValue = card != null ? Squad.CardOvr(card) : player.overall;
            var ovr = HomeText(parent, ovrValue.ToString(), compact ? 12 : 18, HomeChrome.GoldHot, TextAlignmentOptions.Center, true);
            ovr.anchorMin = ovr.anchorMax = new Vector2(0.25f, 0.74f);
            ovr.sizeDelta = new Vector2(compact ? 28f : 42f, compact ? 16f : 24f);

            var role = HomeText(parent, string.IsNullOrEmpty(posLabel) ? player.posicao : posLabel, compact ? 9 : 12, HomeChrome.Gold, TextAlignmentOptions.Center, true);
            role.anchorMin = role.anchorMax = new Vector2(0.25f, 0.60f);
            role.sizeDelta = new Vector2(compact ? 28f : 42f, compact ? 12f : 16f);

            if (compact) return;
            var namePlate = HomePanel(parent, "NamePlate", new Vector2(0.12f, 0.08f), new Vector2(0.88f, 0.22f), Vector2.zero, Vector2.zero, new Color(0.02f, 0.02f, 0.03f, 0.72f), HomeChrome.Pill());
            namePlate.GetComponent<Image>().raycastTarget = false;
            var surname = HomeText(namePlate, CardArt.Surname(player.nome), 11, Color.white, TextAlignmentOptions.Center, true);
            Stretch(surname);
        }
    }
}
