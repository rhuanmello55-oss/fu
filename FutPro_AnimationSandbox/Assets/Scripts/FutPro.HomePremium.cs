using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FutPro
{
    public partial class FutProApp
    {
        int homeSlide;

        void DrawPremiumHome()
        {
            Backdrop("Stadium");
            var dim = Panel(root, new Color(0.01f, 0.01f, 0.02f, 0.42f));
            dim.GetComponent<Image>().raycastTarget = false;
            var safe = SafeArea();

            DrawPremiumTop(safe);
            DrawPremiumRail(safe);
            DrawPremiumShowcase(safe);
            DrawPremiumSquad(safe);
            DrawPremiumBottom(safe);
            DrawPremiumTicker(safe);
        }

        void DrawPremiumTop(RectTransform safe)
        {
            var bar = HomePanel(safe, "TopBar", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -78f), new Vector2(0f, 0f), new Color(0.03f, 0.03f, 0.04f, 0.94f), null);
            bar.GetComponent<Image>().raycastTarget = false;
            var goldLine = HomePanel(bar, "GoldLine", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(12f, 0f), new Vector2(-12f, 2f), HomeChrome.Gold, null);
            goldLine.GetComponent<Image>().raycastTarget = false;

            var profile = HomeButton(bar, "Perfil", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(12f, -30f), new Vector2(318f, 30f), new Color(0.08f, 0.07f, 0.05f, 0.96f), ShowClub);
            profile.GetComponent<Image>().sprite = HomeChrome.Pill();
            profile.GetComponent<Image>().type = Image.Type.Sliced;

            var crest = Raw("CrestMini", profile, Resources.Load<Texture2D>("Menu/Home/crest"));
            crest.rectTransform.anchorMin = crest.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            crest.rectTransform.anchoredPosition = new Vector2(28f, 0f);
            crest.rectTransform.sizeDelta = new Vector2(40f, 48f);
            crest.raycastTarget = false;

            var club = HomeClub();
            var name = HomeText(profile, "TÉCNICO", 18, Color.white, TextAlignmentOptions.MidlineLeft, true);
            Stretch(name);
            name.offsetMin = new Vector2(56f, 20f);
            name.offsetMax = new Vector2(-10f, -4f);

            var level = Mathf.Max(1, SaveGame.Current.level);
            var need = Progress.XpToNext(level);
            var meta = HomeText(profile, "Nível " + level + "   " + club, 13, HomeChrome.Mute, TextAlignmentOptions.MidlineLeft, false);
            Stretch(meta);
            meta.offsetMin = new Vector2(56f, 18f);
            meta.offsetMax = new Vector2(-10f, -26f);

            var xpBack = HomePanel(profile, "XpBack", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(56f, 7f), new Vector2(-12f, 16f), new Color(0.12f, 0.1f, 0.07f, 1f), HomeChrome.Pill());
            xpBack.GetComponent<Image>().raycastTarget = false;
            var fill = Mathf.Clamp01(SaveGame.Current.xp / (float)Mathf.Max(1, need));
            var xpFill = HomePanel(xpBack, "XpFill", new Vector2(0f, 0f), new Vector2(Mathf.Max(0.04f, fill), 1f), Vector2.zero, Vector2.zero, HomeChrome.Gold, HomeChrome.Pill());
            xpFill.GetComponent<Image>().raycastTarget = false;
            var xpLabel = HomeText(profile, SaveGame.Current.xp + "/" + need + " XP", 11, HomeChrome.GoldHot, TextAlignmentOptions.MidlineRight, false);
            Stretch(xpLabel);
            xpLabel.offsetMin = new Vector2(56f, 16f);
            xpLabel.offsetMax = new Vector2(-12f, -28f);

            PremiumCurrency(bar, "fut-coin", SaveGame.Current.coins.ToString("N0"), -430f, ShowShop);
            PremiumCurrency(bar, "gema", SaveGame.Current.gems.ToString("N0"), -280f, () => ShowSoon("Gemas"));
            PremiumCurrency(bar, "fut-points", SaveGame.Current.footPoints.ToString("N0"), -130f, () => ShowSoon("Foot Points"));

            var inbox = HomeButton(bar, "InboxTopo", new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-86f, -22f), new Vector2(-46f, 22f), new Color(0.1f, 0.09f, 0.06f, 0.96f), ShowInbox);
            inbox.GetComponent<Image>().sprite = HomeChrome.Circle();
            HomeSprite(inbox, HomeChrome.Icon("inbox"), new Vector2(20f, 20f));

            var settings = HomeButton(bar, "AjustesTopo", new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-40f, -22f), new Vector2(-8f, 22f), new Color(0.1f, 0.09f, 0.06f, 0.96f), ShowSettings);
            settings.GetComponent<Image>().sprite = HomeChrome.Circle();
            HomeSprite(settings, HomeChrome.Icon("ajustes"), new Vector2(20f, 20f));
        }

        void PremiumCurrency(RectTransform bar, string icon, string value, float x, UnityEngine.Events.UnityAction plus)
        {
            var pill = HomePanel(bar, "Moeda" + icon, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(x - 68f, -18f), new Vector2(x + 68f, 18f), new Color(0.08f, 0.07f, 0.05f, 0.96f), HomeChrome.Pill());
            pill.GetComponent<Image>().type = Image.Type.Sliced;
            var tex = Resources.Load<Texture2D>(icon);
            if (tex != null)
            {
                var image = Raw(icon, pill, tex);
                image.rectTransform.anchoredPosition = new Vector2(-46f, 0f);
                image.rectTransform.sizeDelta = new Vector2(22f, 22f);
                image.raycastTarget = false;
            }
            var amount = HomeText(pill, value, 15, Color.white, TextAlignmentOptions.Center, true);
            amount.anchoredPosition = new Vector2(-2f, 0f);
            amount.sizeDelta = new Vector2(72f, 22f);
            var add = HomeButton(pill, "Mais" + icon, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-26f, -13f), new Vector2(-4f, 13f), HomeChrome.Gold, plus);
            add.GetComponent<Image>().sprite = HomeChrome.Circle();
            var plusLabel = HomeText(add, "+", 16, new Color(0.08f, 0.06f, 0.02f), TextAlignmentOptions.Center, true);
            Stretch(plusLabel);
        }

        void DrawPremiumRail(RectTransform safe)
        {
            var side = HomePanel(safe, "SideBar", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(8f, 36f), new Vector2(108f, -86f), new Color(0.04f, 0.035f, 0.03f, 0.94f), HomeChrome.Pill());
            side.GetComponent<Image>().sprite = null;
            RailItem(side, "INÍCIO", "inicio", 0.88f, true, ShowHome);
            RailItem(side, "INBOX", "inbox", 0.69f, false, ShowInbox);
            RailItem(side, "MERCADO", "mercado", 0.50f, false, ShowMarket);
            RailItem(side, "TROFÉUS", "trofeus", 0.31f, false, ShowTrophies);
            RailItem(side, "LOJA", "loja", 0.12f, false, ShowShop);
        }

        void RailItem(RectTransform side, string title, string icon, float anchorY, bool active, UnityEngine.Events.UnityAction click)
        {
            var item = HomeButton(side, title, new Vector2(0.5f, anchorY), new Vector2(0.5f, anchorY), new Vector2(-44f, -32f), new Vector2(44f, 32f), active ? new Color(0.28f, 0.2f, 0.06f, 0.96f) : new Color(0.07f, 0.06f, 0.05f, 0.4f), click);
            item.GetComponent<Image>().sprite = null;
            if (active)
            {
                item.GetComponent<Image>().color = HomeChrome.Gold;
                var activeFill = HomePanel(item, "AtivoFill", Vector2.zero, Vector2.one, new Vector2(2f, 2f), new Vector2(-2f, -2f), new Color(0.11f, 0.085f, 0.025f, 1f), null);
                activeFill.GetComponent<Image>().raycastTarget = false;
                var mark = HomePanel(item, "Ativo", new Vector2(0f, 0.18f), new Vector2(0f, 0.82f), Vector2.zero, new Vector2(4f, 0f), HomeChrome.Gold, null);
                mark.GetComponent<Image>().raycastTarget = false;
            }
            HomeSprite(item, HomeChrome.Icon(icon), new Vector2(22f, 22f), new Vector2(0f, 8f));
            var label = HomeText(item, title, 11, active ? HomeChrome.GoldHot : Color.white, TextAlignmentOptions.Center, true);
            Pin(label, new Vector2(0.5f, 0.5f), new Vector2(0f, -14f));
            label.sizeDelta = new Vector2(86f, 16f);
        }

        void DrawPremiumShowcase(RectTransform safe)
        {
            // Let the hero continue behind the team card, like the reference home layout.
            var stage = HomePanel(safe, "Showcase", new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(116f, 196f), new Vector2(-10f, -86f), new Color(0.02f, 0.02f, 0.03f, 0.35f), HomeChrome.GoldFrame());
            stage.GetComponent<Image>().sprite = null;
            stage.GetComponent<Image>().color = new Color(0.02f, 0.02f, 0.03f, 0.35f);
            stage.GetComponent<Image>().raycastTarget = false;

            var fill = HomePanel(stage, "Fill", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0.02f, 0.02f, 0.03f, 1f), null);
            fill.GetComponent<Image>().raycastTarget = false;
            fill.gameObject.AddComponent<RectMask2D>();

            var slides = LoadHomeSlides();
            if (slides.Length > 0)
            {
                homeSlide = Mathf.Clamp(homeSlide, 0, slides.Length - 1);
                var image = Raw("Heroi", fill, slides[homeSlide]);
                image.raycastTarget = false;
                var cover = image.gameObject.AddComponent<MenuArtCover>();
                cover.art = slides[homeSlide];
                cover.cover = true;
                var carousel = fill.gameObject.AddComponent<HomeCarousel>();
                carousel.image = image;
                carousel.cover = cover;
                carousel.slides = slides;
                carousel.index = homeSlide;
            }

            var fade = HomePanel(fill, "Fade", new Vector2(0f, 0f), new Vector2(1f, 0.38f), Vector2.zero, Vector2.zero, Color.white, HomeChrome.Fade());
            fade.GetComponent<Image>().raycastTarget = false;

            var kicker = HomeText(fill, "DESTAQUE DO CLUBE", 13, HomeChrome.Gold, TextAlignmentOptions.BottomLeft, true);
            Stretch(kicker);
            kicker.offsetMin = new Vector2(16f, 52f);
            kicker.offsetMax = new Vector2(-140f, -8f);
            var title = HomeText(fill, "ELENCO ORIGINAL", 26, Color.white, TextAlignmentOptions.BottomLeft, true);
            Stretch(title);
            title.offsetMin = new Vector2(16f, 22f);
            title.offsetMax = new Vector2(-140f, -28f);

            var play = HomeButton(fill, "JogarHome", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-128f, 16f), new Vector2(-16f, 56f), HomeChrome.Gold, StartMatch);
            play.GetComponent<Image>().sprite = HomeChrome.Pill();
            play.GetComponent<Image>().type = Image.Type.Sliced;
            var playLabel = HomeText(play, "JOGAR", 18, new Color(0.1f, 0.07f, 0.02f), TextAlignmentOptions.Center, true);
            Stretch(playLabel);
        }

        Texture2D[] LoadHomeSlides()
        {
            var names = new[] { "Menu/Home/heroes", "Menu/Home/carousel-a", "Menu/Home/carousel-b", "Menu/Home/carousel-c", "Menu/Home/carousel-d" };
            var list = new System.Collections.Generic.List<Texture2D>();
            foreach (var name in names)
            {
                var tex = Resources.Load<Texture2D>(name);
                if (tex != null) list.Add(tex);
            }
            return list.ToArray();
        }

        void DrawPremiumSquad(RectTransform safe)
        {
            Squad.Ensure();
            if (Squad.Evaluate(Squad.CurrentLineup).filled < 11) Squad.FillEmptySlots();
            var lineup = Squad.CurrentLineup;
            var eval = Squad.Evaluate(lineup);
            var formation = Squad.Formations.ContainsKey(lineup.formation) ? Squad.Formations[lineup.formation] : Squad.Formations["4-3-3"];

            var panel = HomeButton(safe, "MeuTimePainel", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-434f, 300f), new Vector2(-10f, -102f), new Color(0.05f, 0.045f, 0.03f, 1f), ShowTeam);
            panel.GetComponent<Image>().sprite = null;
            panel.GetComponent<Image>().color = HomeChrome.Gold;

            // The center of the frame stays opaque over the hero art.
            var panelFill = HomePanel(panel, "PanelFill", Vector2.zero, Vector2.one, new Vector2(2f, 2f), new Vector2(-2f, -2f), new Color(0.018f, 0.018f, 0.02f, 0.98f), null);
            panelFill.GetComponent<Image>().raycastTarget = false;

            var header = HomeText(panel, "MEU TIME", 18, HomeChrome.GoldHot, TextAlignmentOptions.MidlineLeft, true);
            header.anchorMin = header.anchorMax = new Vector2(0f, 1f);
            header.pivot = new Vector2(0f, 1f);
            header.anchoredPosition = new Vector2(16f, -12f);
            header.sizeDelta = new Vector2(160f, 24f);

            var ovr = HomeText(panel, eval.ovr.ToString(), 42, HomeChrome.GoldHot, TextAlignmentOptions.MidlineLeft, true);
            ovr.anchorMin = ovr.anchorMax = new Vector2(0f, 1f);
            ovr.pivot = new Vector2(0f, 1f);
            ovr.anchoredPosition = new Vector2(16f, -36f);
            ovr.sizeDelta = new Vector2(90f, 48f);
            var ovrCap = HomeText(panel, "OVR", 12, HomeChrome.Mute, TextAlignmentOptions.MidlineLeft, true);
            ovrCap.anchorMin = ovrCap.anchorMax = new Vector2(0f, 1f);
            ovrCap.pivot = new Vector2(0f, 1f);
            ovrCap.anchoredPosition = new Vector2(78f, -58f);
            ovrCap.sizeDelta = new Vector2(50f, 18f);

            var form = HomeText(panel, lineup.formation, 16, Color.white, TextAlignmentOptions.MidlineRight, true);
            form.anchorMin = form.anchorMax = new Vector2(1f, 1f);
            form.pivot = new Vector2(1f, 1f);
            form.anchoredPosition = new Vector2(-16f, -28f);
            form.sizeDelta = new Vector2(120f, 22f);

            var pitch = HomePanel(panel, "MiniPitch", new Vector2(0.04f, 0.12f), new Vector2(0.96f, 0.75f), Vector2.zero, Vector2.zero, new Color(0.055f, 0.22f, 0.095f, 1f), HomeChrome.Pill());
            pitch.GetComponent<Image>().raycastTarget = false;

            // Soft mowing stripes and a midfield mark keep the lineup readable as a pitch.
            for (var stripe = 0; stripe < 5; stripe++)
            {
                var y0 = stripe / 5f;
                var y1 = (stripe + 1) / 5f;
                var band = HomePanel(pitch, "GrassStripe" + stripe, new Vector2(0f, y0), new Vector2(1f, y1), Vector2.zero, Vector2.zero,
                    stripe % 2 == 0 ? new Color(0.32f, 0.62f, 0.28f, 0.08f) : new Color(0.01f, 0.08f, 0.02f, 0.08f), null);
                band.GetComponent<Image>().raycastTarget = false;
            }
            var midline = HomePanel(pitch, "Midline", new Vector2(0.05f, 0.5f), new Vector2(0.95f, 0.5f), new Vector2(0f, -1f), new Vector2(0f, 1f), new Color(0.86f, 0.94f, 0.8f, 0.28f), null);
            midline.GetComponent<Image>().raycastTarget = false;
            var centerMark = HomePanel(pitch, "CenterMark", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-20f, -20f), new Vector2(20f, 20f), new Color(0.7f, 0.9f, 0.65f, 0.12f), HomeChrome.Circle());
            centerMark.GetComponent<Image>().raycastTarget = false;

            for (var i = 0; i < 11; i++)
            {
                var card = SaveGame.Card(lineup.slots[i]);
                var pos = PitchAnchor(formation, i);
                SquadCardButton(pitch, card, formation.labels[i], pos, new Vector2(44f, 56f), ShowTeam);
            }

            var chemBack = HomePanel(panel, "ChemBack", new Vector2(0.08f, 0.06f), new Vector2(0.92f, 0.14f), Vector2.zero, Vector2.zero, new Color(0.1f, 0.09f, 0.06f, 1f), HomeChrome.Pill());
            chemBack.GetComponent<Image>().raycastTarget = false;
            var chemFill = Mathf.Clamp01(eval.chemistry / 100f);
            var chemBar = HomePanel(chemBack, "ChemFill", new Vector2(0f, 0f), new Vector2(Mathf.Max(0.04f, chemFill), 1f), Vector2.zero, Vector2.zero, new Color(0.28f, 0.72f, 0.32f, 1f), HomeChrome.Pill());
            chemBar.GetComponent<Image>().raycastTarget = false;
            var chemLabel = HomeText(panel, "ENTROSAMENTO  " + eval.chemistry, 12, Color.white, TextAlignmentOptions.Center, true);
            chemLabel.anchorMin = chemLabel.anchorMax = new Vector2(0.5f, 0.1f);
            chemLabel.sizeDelta = new Vector2(220f, 18f);
        }

        void DrawPremiumBottom(RectTransform safe)
        {
            PremiumTile(safe, "EVENTOS", "JORNADA DO CLUBE", "Complete desafios e ganhe recompensas.", "Menu/Home/eventos", 0.116f, 0.40f, ShowEvents);
            PremiumTile(safe, "DIVISÕES RIVAIS", Progress.DivisionName().ToUpperInvariant(), "Suba de divisão e ganhe recompensas.", "Menu/Home/divisoes", 0.408f, 0.69f, ShowDivisions);
            PremiumTile(safe, "LOJA", "PACOTES", "Monte seu elenco com moedas do jogo.", "Menu/Home/loja", 0.698f, 0.992f, ShowShop);
        }

        void PremiumTile(RectTransform safe, string title, string kicker, string subtitle, string artPath, float x0, float x1, UnityEngine.Events.UnityAction click)
        {
            var tile = HomeButton(safe, title, new Vector2(x0, 0f), new Vector2(x1, 0f), new Vector2(6f, 36f), new Vector2(-6f, 188f), Color.white, click);
            tile.GetComponent<Image>().sprite = null;
            tile.GetComponent<Image>().color = HomeChrome.Gold;
            var fill = HomePanel(tile, "Fill", Vector2.zero, Vector2.one, new Vector2(2f, 2f), new Vector2(-2f, -2f), new Color(0.03f, 0.03f, 0.03f, 1f), null);
            fill.GetComponent<Image>().raycastTarget = false;
            fill.gameObject.AddComponent<RectMask2D>();
            var art = Resources.Load<Texture2D>(artPath);
            if (art != null)
            {
                var image = Raw("Arte", fill, art);
                image.raycastTarget = false;
                var cover = image.gameObject.AddComponent<MenuArtCover>();
                cover.art = art;
                cover.cover = true;
            }
            var fade = HomePanel(fill, "Fade", new Vector2(0f, 0f), new Vector2(1f, 0.7f), Vector2.zero, Vector2.zero, Color.white, HomeChrome.Fade());
            fade.GetComponent<Image>().raycastTarget = false;
            var kickerLabel = HomeText(fill, kicker, 12, HomeChrome.Gold, TextAlignmentOptions.BottomLeft, true);
            Stretch(kickerLabel);
            kickerLabel.offsetMin = new Vector2(12f, 46f);
            kickerLabel.offsetMax = new Vector2(-10f, -8f);
            var titleLabel = HomeText(fill, title, 20, Color.white, TextAlignmentOptions.BottomLeft, true);
            Stretch(titleLabel);
            titleLabel.offsetMin = new Vector2(12f, 22f);
            titleLabel.offsetMax = new Vector2(-10f, -24f);
            var sub = HomeText(fill, subtitle, 12, HomeChrome.Mute, TextAlignmentOptions.BottomLeft, false);
            Stretch(sub);
            sub.offsetMin = new Vector2(12f, 6f);
            sub.offsetMax = new Vector2(-10f, -46f);
        }

        void DrawPremiumTicker(RectTransform safe)
        {
            var bar = HomePanel(safe, "Ticker", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0f, 0f), new Vector2(0f, 34f), new Color(0.04f, 0.035f, 0.02f, 0.98f), null);
            bar.GetComponent<Image>().raycastTarget = false;
            bar.gameObject.AddComponent<RectMask2D>();
            var text = HomeText(bar, "Novidades: jogue partidas offline, complete eventos e fortaleça o elenco com cartas originais.", 15, HomeChrome.GoldHot, TextAlignmentOptions.MidlineLeft, false);
            text.anchorMin = text.anchorMax = new Vector2(0f, 0.5f);
            text.pivot = new Vector2(0f, 0.5f);
            text.anchoredPosition = new Vector2(24f, 0f);
            text.sizeDelta = new Vector2(1200f, 26f);
            var ticker = bar.gameObject.AddComponent<HomeTicker>();
            ticker.label = text;
        }

        void ShowInbox()
        {
            screen = "inbox";
            ClearWorld();
            ClearUi();
            Backdrop("Stadium");
            Panel(root, new Color(0.02f, 0.02f, 0.02f, 0.78f));
            Label(root, "INBOX", 34, new Vector2(0f, 120f), new Vector2(600f, 44f), FontStyle.Bold, Color.white);
            Label(root, "Este jogo é local e offline.", 20, new Vector2(0f, 70f), new Vector2(800f, 30f), FontStyle.Bold, new Color(0.95f, 0.82f, 0.35f));
            Label(root, "Não há caixa de mensagens online nem dados inventados de outros jogadores.", 16, new Vector2(0f, 30f), new Vector2(900f, 28f), FontStyle.Normal, Color.white);
            Label(root, "Avisos do clube aparecem nos Eventos e no save do aparelho.", 16, new Vector2(0f, 0f), new Vector2(860f, 28f), FontStyle.Normal, Color.white);
            Button(root, "VER EVENTOS", new Vector2(-120f, -70f), ShowEvents, new Vector2(200f, 48f));
            Button(root, "VOLTAR", new Vector2(120f, -70f), ShowHome, new Vector2(180f, 48f));
        }

        void ShowTrophies()
        {
            screen = "trofeus";
            ClearWorld();
            ClearUi();
            Backdrop("Stadium");
            Panel(root, new Color(0.02f, 0.02f, 0.02f, 0.78f));
            Label(root, "TROFÉUS", 34, new Vector2(0f, 150f), new Vector2(600f, 44f), FontStyle.Bold, Color.white);
            Label(root, "Progresso local deste aparelho. Sem ranking online.", 18, new Vector2(0f, 104f), new Vector2(860f, 28f), FontStyle.Normal, new Color(0.95f, 0.82f, 0.35f));
            Label(root, "Divisão " + Progress.DivisionName() + "    " + Progress.DivisionPoints() + " pts", 20, new Vector2(0f, 60f), new Vector2(800f, 28f), FontStyle.Bold, Color.white);
            Label(root, "Vitórias " + SaveGame.Current.wins + "    Empates " + SaveGame.Current.draws + "    Derrotas " + SaveGame.Current.losses, 18, new Vector2(0f, 24f), new Vector2(860f, 28f), FontStyle.Normal, Color.white);
            Label(root, "Nível " + SaveGame.Current.level + "    Cartas " + SaveGame.Current.cards.Length, 18, new Vector2(0f, -10f), new Vector2(700f, 28f), FontStyle.Normal, Color.white);
            Button(root, "DIVISÕES", new Vector2(-120f, -80f), ShowDivisions, new Vector2(200f, 48f));
            Button(root, "VOLTAR", new Vector2(120f, -80f), ShowHome, new Vector2(180f, 48f));
        }
    }

    public class HomeCarousel : MonoBehaviour
    {
        public RawImage image;
        public MenuArtCover cover;
        public Texture2D[] slides;
        public int index;
        float t;

        void Update()
        {
            if (slides == null || slides.Length < 2 || image == null) return;
            t += Time.unscaledDeltaTime;
            if (t < 4.2f) return;
            t = 0f;
            index = (index + 1) % slides.Length;
            image.texture = slides[index];
            if (cover != null) cover.art = slides[index];
        }
    }

    public class HomeTicker : MonoBehaviour
    {
        public RectTransform label;
        float x = 24f;

        void Update()
        {
            if (label == null) return;
            x -= 36f * Time.unscaledDeltaTime;
            if (x < -1280f) x = 1280f;
            label.anchoredPosition = new Vector2(x, 0f);
        }
    }
}
