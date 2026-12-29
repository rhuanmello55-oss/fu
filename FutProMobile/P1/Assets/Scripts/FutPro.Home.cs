using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace FutPro
{
    public partial class FutProApp
    {
        static Sprite roundedSprite;

        void DrawHomeMenu()
        {
            DrawPremiumHome();
        }

        void DrawHeroHome(RectTransform safe)
        {
            var profile = HomeButton(safe, "Perfil", new Vector2(0f, 1f), new Vector2(0f, 1f), new Vector2(18f, -86f), new Vector2(292f, -14f), new Color(0.03f, 0.08f, 0.16f, 0.92f), ShowClub);
            profile.GetComponent<Image>().sprite = HomeChrome.Pill();
            profile.GetComponent<Image>().type = Image.Type.Sliced;
            var crest = Raw("CrestMini", profile, Resources.Load<Texture2D>("Menu/Home/crest"));
            crest.rectTransform.anchorMin = crest.rectTransform.anchorMax = new Vector2(0f, 0.5f);
            crest.rectTransform.anchoredPosition = new Vector2(28f, 0f);
            crest.rectTransform.sizeDelta = new Vector2(42f, 52f);
            crest.raycastTarget = false;

            var club = HomeClub();
            var name = HomeText(profile, "TÉCNICO", 18, Color.white, TextAlignmentOptions.MidlineLeft, true);
            Stretch(name);
            name.offsetMin = new Vector2(56f, 22f);
            name.offsetMax = new Vector2(-10f, -4f);
            var level = Mathf.Max(1, SaveGame.Current.level);
            var need = Progress.XpToNext(level);
            var meta = HomeText(profile, "Nível " + level + "   " + club, 13, HomeChrome.Mute, TextAlignmentOptions.MidlineLeft, false);
            Stretch(meta);
            meta.offsetMin = new Vector2(56f, 22f);
            meta.offsetMax = new Vector2(-10f, -28f);

            var xpBack = HomePanel(profile, "XpBack", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(56f, 8f), new Vector2(-12f, 18f), new Color(0.08f, 0.14f, 0.24f, 1f), HomeChrome.Pill());
            xpBack.GetComponent<Image>().raycastTarget = false;
            var fill = Mathf.Clamp01(SaveGame.Current.xp / (float)Mathf.Max(1, need));
            var xpFill = HomePanel(xpBack, "XpFill", new Vector2(0f, 0f), new Vector2(Mathf.Max(0.04f, fill), 1f), Vector2.zero, Vector2.zero, HomeChrome.Gold, HomeChrome.Pill());
            xpFill.GetComponent<Image>().raycastTarget = false;

            HomeHeroCurrency(safe, "fut-coin", SaveGame.Current.coins.ToString("N0"), -250f, ShowShop);
            HomeHeroCurrency(safe, "gema", SaveGame.Current.gems.ToString("N0"), -120f, () => ShowSoon("Gemas"));
            var settings = HomeButton(safe, "AjustesHero", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-70f, -70f), new Vector2(-18f, -18f), new Color(0.06f, 0.14f, 0.28f, 0.95f), ShowSettings);
            settings.GetComponent<Image>().sprite = HomeChrome.Circle();
            HomeSprite(settings, HomeChrome.Icon("ajustes"), new Vector2(26f, 26f));

            var logo = Resources.Load<Texture2D>("Menu/Home/logo");
            if (logo != null)
            {
                var image = Raw("Logo", safe, logo);
                image.rectTransform.anchorMin = image.rectTransform.anchorMax = new Vector2(0f, 0.68f);
                image.rectTransform.anchoredPosition = new Vector2(168f, -4f);
                image.rectTransform.sizeDelta = new Vector2(300f, 158f);
                image.raycastTarget = false;
            }
            else
            {
                var title = HomeText(safe, "FUT PRO MOBILE", 42, HomeChrome.GoldHot, TextAlignmentOptions.MidlineLeft, true);
                Pin(title, new Vector2(0f, 0.62f), new Vector2(210f, 0f));
                title.sizeDelta = new Vector2(380f, 60f);
            }

            var row = HomePanel(safe, "MenuRow", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(16f, 14f), new Vector2(-16f, 118f), new Color(0.02f, 0.05f, 0.1f, 0.55f), HomeChrome.Pill());
            row.GetComponent<Image>().type = Image.Type.Sliced;
            row.GetComponent<Image>().raycastTarget = false;

            HeroButton(row, "JOGAR", "jogar", 0, true, StartMatch);
            HeroButton(row, "ELENCO", "elenco", 1, false, ShowTeam);
            HeroButton(row, "MERCADO", "mercado", 2, false, ShowMarket);
            HeroButton(row, "EVENTOS", "eventos", 3, false, ShowEvents);
            HeroButton(row, "LOJA", "loja", 4, false, ShowShop);
            HeroButton(row, "MEU CLUBE", "clube", 5, false, ShowClub);
            HeroButton(row, "DIVISÕES RIVAIS", "divisoes", 6, false, ShowDivisions);
        }

        void HeroButton(RectTransform row, string title, string icon, int index, bool featured, UnityEngine.Events.UnityAction click)
        {
            var x0 = index / 7f;
            var x1 = (index + 1) / 7f;
            var button = HomeButton(row, title, new Vector2(x0, 0f), new Vector2(x1, 1f), new Vector2(6f, 8f), new Vector2(-6f, -8f), featured ? new Color(0.86f, 0.66f, 0.2f, 1f) : new Color(0.05f, 0.12f, 0.24f, 0.96f), click);
            button.GetComponent<Image>().sprite = featured ? HomeChrome.GoldFrame() : HomeChrome.BlueFrame();
            button.GetComponent<Image>().type = Image.Type.Sliced;
            if (featured)
            {
                var fill = HomePanel(button, "Fill", Vector2.zero, Vector2.one, new Vector2(8f, 8f), new Vector2(-8f, -8f), new Color(0.9f, 0.7f, 0.22f, 1f), HomeChrome.Pill());
                fill.GetComponent<Image>().raycastTarget = false;
            }
            button.gameObject.AddComponent<HomeIntro>().delay = 0.04f * index;
            HomeSprite(button, HomeChrome.Icon(icon), new Vector2(28f, 28f), new Vector2(0f, 12f));
            var label = HomeText(button, title, title.Length > 10 ? 12 : 15, featured ? new Color(0.12f, 0.08f, 0.02f) : Color.white, TextAlignmentOptions.Center, true);
            Pin(label, new Vector2(0.5f, 0.5f), new Vector2(0f, -22f));
            label.sizeDelta = new Vector2(150f, 22f);
        }

        void HomeHeroCurrency(RectTransform safe, string icon, string value, float x, UnityEngine.Events.UnityAction plus)
        {
            var pill = HomePanel(safe, "Hero" + icon, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(x - 108f, -68f), new Vector2(x + 62f, -22f), new Color(0.03f, 0.08f, 0.16f, 0.94f), HomeChrome.Pill());
            pill.GetComponent<Image>().type = Image.Type.Sliced;
            var tex = Resources.Load<Texture2D>(icon);
            if (tex != null)
            {
                var image = Raw(icon, pill, tex);
                image.rectTransform.anchoredPosition = new Vector2(-52f, 0f);
                image.rectTransform.sizeDelta = new Vector2(24f, 24f);
                image.raycastTarget = false;
            }
            var amount = HomeText(pill, value, 16, Color.white, TextAlignmentOptions.Center, true);
            amount.anchoredPosition = new Vector2(-4f, 0f);
            amount.sizeDelta = new Vector2(92f, 24f);
            var add = HomeButton(pill, "MaisHero" + icon, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-26f, -13f), new Vector2(-4f, 13f), HomeChrome.Gold, plus);
            add.GetComponent<Image>().sprite = HomeChrome.Circle();
            var plusLabel = HomeText(add, "+", 18, new Color(0.08f, 0.06f, 0.02f), TextAlignmentOptions.Center, true);
            Stretch(plusLabel);
        }

        void ShowClub()
        {
            screen = "clube";
            ClearWorld();
            ClearUi();
            Backdrop("Stadium");
            Panel(root, new Color(0.02f, 0.05f, 0.1f, 0.72f));
            var eval = Squad.Evaluate(Squad.CurrentLineup);
            Label(root, "MEU CLUBE", 34, new Vector2(0f, 180f), new Vector2(600f, 44f), FontStyle.Bold, Color.white);
            Label(root, HomeClub(), 24, new Vector2(0f, 130f), new Vector2(700f, 34f), FontStyle.Bold, new Color(0.95f, 0.82f, 0.35f));
            Label(root, "OVR " + eval.ovr + "    Química " + eval.chemistry + "    Cartas " + SaveGame.Current.cards.Length, 20, new Vector2(0f, 80f), new Vector2(800f, 30f), FontStyle.Normal, Color.white);
            Label(root, "Nível " + SaveGame.Current.level + "    XP " + SaveGame.Current.xp + "/" + Progress.XpToNext(SaveGame.Current.level), 18, new Vector2(0f, 44f), new Vector2(700f, 28f), FontStyle.Normal, Color.white);
            Label(root, "Divisão " + Progress.DivisionName() + "    " + Progress.DivisionPoints() + " pts", 18, new Vector2(0f, 10f), new Vector2(700f, 28f), FontStyle.Normal, Color.white);
            Button(root, "ABRIR ELENCO", new Vector2(-120f, -70f), ShowTeam, new Vector2(200f, 48f));
            Button(root, "VOLTAR", new Vector2(120f, -70f), ShowHome, new Vector2(180f, 48f));
        }

        void ShowEvents()
        {
            screen = "eventos";
            ClearWorld();
            ClearUi();
            Backdrop("Stadium");
            Panel(root, new Color(0.02f, 0.05f, 0.1f, 0.72f));
            Progress.EnsureDay();
            Label(root, "EVENTOS", 34, new Vector2(0f, 200f), new Vector2(600f, 44f), FontStyle.Bold, Color.white);
            Label(root, "Desafio do dia: vença 1 partida    " + Mathf.Min(1, SaveGame.Current.eventWins) + "/1", 20, new Vector2(0f, 140f), new Vector2(860f, 28f), FontStyle.Bold, new Color(0.95f, 0.82f, 0.35f));
            Label(root, SaveGame.Current.eventClaimed ? "Recompensa do desafio já resgatada." : "Prêmio: 250 Fut Coins e 25 XP", 16, new Vector2(0f, 108f), new Vector2(700f, 24f), FontStyle.Normal, Color.white);
            Label(root, "Noite de jogo: dispute 1 partida    " + Mathf.Min(1, SaveGame.Current.eventPlays) + "/1", 20, new Vector2(0f, 64f), new Vector2(860f, 28f), FontStyle.Bold, new Color(0.95f, 0.82f, 0.35f));
            Label(root, SaveGame.Current.eventPlayClaimed ? "Recompensa da noite já resgatada." : "Prêmio: 100 Fut Coins e 15 XP", 16, new Vector2(0f, 32f), new Vector2(700f, 24f), FontStyle.Normal, Color.white);
            Button(root, "JOGAR", new Vector2(-280f, -50f), StartMatch, new Vector2(150f, 48f));
            Button(root, "RESGATAR DIA", new Vector2(-90f, -50f), () => { marketNotice = Progress.ClaimEvent(); ShowEvents(); }, new Vector2(180f, 48f));
            Button(root, "RESGATAR NOITE", new Vector2(110f, -50f), () => { marketNotice = Progress.ClaimPlayEvent(); ShowEvents(); }, new Vector2(200f, 48f));
            Button(root, "VOLTAR", new Vector2(290f, -50f), ShowHome, new Vector2(140f, 48f));
            if (!string.IsNullOrEmpty(marketNotice))
                Label(root, marketNotice, 16, new Vector2(0f, -120f), new Vector2(800f, 26f), FontStyle.Normal, new Color(0.95f, 0.82f, 0.4f));
        }

        void ShowDivisions()
        {
            screen = "divisoes";
            ClearWorld();
            ClearUi();
            Backdrop("Stadium");
            Panel(root, new Color(0.02f, 0.05f, 0.1f, 0.72f));
            Label(root, "DIVISÕES RIVAIS", 34, new Vector2(0f, 170f), new Vector2(700f, 44f), FontStyle.Bold, Color.white);
            Label(root, Progress.DivisionName().ToUpperInvariant(), 28, new Vector2(0f, 110f), new Vector2(500f, 36f), FontStyle.Bold, new Color(0.95f, 0.82f, 0.35f));
            Label(root, "Pontos " + Progress.DivisionPoints() + "    Vitórias " + SaveGame.Current.wins + "    Empates " + SaveGame.Current.draws + "    Derrotas " + SaveGame.Current.losses, 18, new Vector2(0f, 64f), new Vector2(900f, 28f), FontStyle.Normal, Color.white);
            Label(root, "Bronze 0   ·   Prata 9   ·   Ouro 18   ·   Elite 30", 16, new Vector2(0f, 28f), new Vector2(800f, 26f), FontStyle.Normal, new Color(0.75f, 0.84f, 0.94f));
            Button(root, "JOGAR", new Vector2(-120f, -60f), StartMatch, new Vector2(180f, 48f));
            Button(root, "VOLTAR", new Vector2(120f, -60f), ShowHome, new Vector2(180f, 48f));
        }

        RectTransform SafeArea()
        {
            var go = new GameObject("SafeArea");
            go.transform.SetParent(root, false);
            var rect = go.AddComponent<RectTransform>();
            var safe = Screen.safeArea;
            var width = Mathf.Max(1, Screen.width);
            var height = Mathf.Max(1, Screen.height);
            rect.anchorMin = new Vector2(safe.xMin / width, safe.yMin / height);
            rect.anchorMax = new Vector2(safe.xMax / width, safe.yMax / height);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            return rect;
        }

        void DrawHomeTop(RectTransform safe)
        {
            var bar = HomePanel(safe, "TopBar", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0f, -92f), new Vector2(0f, 0f), HomeChrome.NavyDeep, HomeChrome.Pill());
            bar.GetComponent<Image>().type = Image.Type.Sliced;
            var goldLine = HomePanel(bar, "GoldLine", new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(18f, 0f), new Vector2(-18f, 3f), HomeChrome.Gold, null);
            goldLine.GetComponent<Image>().raycastTarget = false;

            var crest = Raw("Crest", bar, Resources.Load<Texture2D>("Menu/Home/crest"));
            Pin(crest.rectTransform, new Vector2(0f, 0.5f), new Vector2(48f, 2f));
            crest.rectTransform.sizeDelta = new Vector2(62f, 78f);
            crest.raycastTarget = false;

            var title = HomeText(bar, "INÍCIO", 34, HomeChrome.GoldHot, TextAlignmentOptions.MidlineLeft, true);
            Pin(title, new Vector2(0f, 0.5f), new Vector2(168f, 4f));
            title.sizeDelta = new Vector2(160f, 46f);

            var eval = Squad.Evaluate(Squad.CurrentLineup);
            var card = HomeButton(bar, "CartaoJogador", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(250f, -32f), new Vector2(560f, 32f), new Color(0.04f, 0.1f, 0.2f, 0.92f), ShowTeam);
            card.GetComponent<Image>().sprite = HomeChrome.Pill();
            card.GetComponent<Image>().type = Image.Type.Sliced;
            var cardEdge = HomePanel(card, "CardEdge", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(0f, 6f), new Vector2(4f, -6f), HomeChrome.Gold, null);
            cardEdge.GetComponent<Image>().raycastTarget = false;

            var name = HomeText(card, "TÉCNICO", 20, Color.white, TextAlignmentOptions.MidlineLeft, true);
            Stretch(name);
            name.offsetMin = new Vector2(16f, 18f);
            name.offsetMax = new Vector2(-10f, -4f);
            var meta = HomeText(card, HomeClub().ToUpperInvariant() + "   LVL 1   OVR " + eval.ovr + "   DIV 5", 15, HomeChrome.Mute, TextAlignmentOptions.MidlineLeft, false);
            Stretch(meta);
            meta.offsetMin = new Vector2(16f, 4f);
            meta.offsetMax = new Vector2(-10f, -28f);

            HomeCurrency(bar, "energia", SaveGame.Current.energy + "/" + SaveGame.Current.energyMax, -628f, () => ShowSoon("Energia"));
            HomeCurrency(bar, "fut-coin", SaveGame.Current.coins.ToString("N0"), -478f, ShowShop);
            HomeCurrency(bar, "gema", SaveGame.Current.gems.ToString("N0"), -328f, () => ShowSoon("Gemas"));
            HomeCurrency(bar, "fut-points", SaveGame.Current.footPoints.ToString("N0"), -178f, () => ShowSoon("Foot Points"));

            var settings = HomeButton(bar, "AjustesTopo", new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-78f, -26f), new Vector2(-18f, 26f), new Color(0.08f, 0.16f, 0.3f, 0.95f), ShowSettings);
            settings.GetComponent<Image>().sprite = HomeChrome.Circle();
            HomeSprite(settings, HomeChrome.Icon("ajustes"), new Vector2(28f, 28f));
        }

        void DrawHomeSide(RectTransform safe)
        {
            var side = HomePanel(safe, "SideBar", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(12f, 14f), new Vector2(126f, -108f), HomeChrome.Navy, HomeChrome.Pill());
            side.GetComponent<Image>().type = Image.Type.Sliced;
            SideItem(side, "Início", "inicio", 0.86f, true, ShowHome);
            SideItem(side, "Mercado", "mercado", 0.67f, false, ShowMarket);
            SideItem(side, "Atividades", "atividades", 0.48f, false, () => ShowSoon("Atividades"));
            SideItem(side, "Treino 3D", "treino", 0.29f, false, StartTraining);
            SideItem(side, "Loja", "loja", 0.1f, false, ShowShop);
        }

        void DrawHomeTiles(RectTransform safe)
        {
            var area = HomePanel(safe, "Tiles", new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(134f, 14f), new Vector2(-14f, -108f), Color.clear, null);
            area.GetComponent<Image>().raycastTarget = false;

            HomeTile(area, "meu-time", "MEU TIME", "ELENCO", "FORMAÇÃO  ·  JOGADORES", 0, 1, false, false, ShowTeam, 0.02f);
            HomeTile(area, "onze", "COMPETITIVO", "11 CONTRA 11", "1 X 1  ·  PARTIDA COMPLETA", 1, 1, true, true, StartMatch, 0.06f);
            HomeTile(area, "eventos", "EVENTOS", "DESAFIOS DO CLUBE", "PARTICIPE E GANHE RECOMPENSAS", 2, 1, true, false, () => ShowSoon("Eventos"), 0.1f);
            HomeTile(area, "ataque", "COMPETITIVO", "ATAQUE CONTRA-ATAQUE", "ENTRE EM CAMPO E VENÇA OS DESAFIOS", 3, 1, false, false, () => ShowSoon("Ataque contra-ataque"), 0.14f);
            HomeTile(area, "jornada", "CAMPANHA", "JORNADA DO CLUBE", "AVANCE NA TEMPORADA", 0, 0, true, false, () => ShowSoon("Jornada do Clube"), 0.08f);
            HomeTile(area, "pacotes", "TEMPORADA", "PACOTES", "ABRA PACOTES E REFORCE O ELENCO", 1, 0, false, false, ShowShop, 0.12f);
            HomeTile(area, "loja", "CLUBE", "LOJA DO CLUBE", "OFERTAS E ITENS EXCLUSIVOS", 2, 0, true, false, ShowShop, 0.16f);
            HomeTile(area, "divisoes", "COMPETIÇÕES", "DIVISÕES RIVAIS", "SEU PROGRESSO  ·  RECOMPENSAS", 3, 0, false, false, () => ShowSoon("Divisões"), 0.2f);
        }

        void HomeTile(RectTransform area, string artName, string kicker, string title, string subtitle, int column, int row, bool gold, bool featured, UnityEngine.Events.UnityAction click, float delay)
        {
            var x0 = column / 4f;
            var x1 = (column + 1) / 4f;
            var y0 = row / 2f;
            var y1 = (row + 1) / 2f;

            var shadow = HomePanel(area, title + "Sombra", new Vector2(x0, y0), new Vector2(x1, y1), new Vector2(14f, 6f), new Vector2(-2f, -10f), new Color(0f, 0f, 0f, 0.45f), HomeChrome.Pill());
            shadow.GetComponent<Image>().raycastTarget = false;

            var tile = HomeButton(area, title, new Vector2(x0, y0), new Vector2(x1, y1), new Vector2(8f, 12f), new Vector2(-8f, -8f), Color.white, click);
            var frame = tile.GetComponent<Image>();
            frame.sprite = gold ? HomeChrome.GoldFrame() : HomeChrome.BlueFrame();
            frame.type = Image.Type.Sliced;
            frame.color = Color.white;
            tile.gameObject.AddComponent<HomeIntro>().delay = delay;

            var fill = HomePanel(tile, "Fill", Vector2.zero, Vector2.one, new Vector2(8f, 8f), new Vector2(-8f, -8f), new Color(0.02f, 0.05f, 0.1f, 1f), null);
            fill.GetComponent<Image>().raycastTarget = false;
            fill.gameObject.AddComponent<RectMask2D>();

            var art = Resources.Load<Texture2D>("Menu/Home/" + artName);
            if (art != null)
            {
                var image = Raw("Arte", fill, art);
                image.raycastTarget = false;
                var cover = image.gameObject.AddComponent<MenuArtCover>();
                cover.art = art;
                cover.cover = true;
            }

            var fade = HomePanel(fill, "Fade", new Vector2(0f, 0f), new Vector2(1f, 0.62f), Vector2.zero, Vector2.zero, Color.white, HomeChrome.Fade());
            fade.GetComponent<Image>().raycastTarget = false;
            fade.GetComponent<Image>().type = Image.Type.Sliced;

            var kickerLabel = HomeText(fill, kicker, 13, HomeChrome.Gold, TextAlignmentOptions.BottomLeft, true);
            Stretch(kickerLabel);
            kickerLabel.offsetMin = new Vector2(14f, 58f);
            kickerLabel.offsetMax = new Vector2(-12f, -8f);

            var titleLabel = HomeText(fill, title, featured ? 28 : 24, Color.white, TextAlignmentOptions.BottomLeft, true);
            Stretch(titleLabel);
            titleLabel.offsetMin = new Vector2(14f, 28f);
            titleLabel.offsetMax = new Vector2(-12f, -28f);

            var sub = HomeText(fill, subtitle, 13, HomeChrome.Ice, TextAlignmentOptions.BottomLeft, false);
            Stretch(sub);
            sub.offsetMin = new Vector2(14f, 8f);
            sub.offsetMax = new Vector2(featured ? -108f : -12f, -58f);

            if (featured)
            {
                var shine = HomePanel(fill, "Shine", new Vector2(0f, 0f), new Vector2(0.18f, 1f), Vector2.zero, Vector2.zero, new Color(1f, 0.92f, 0.6f, 0.12f), null);
                shine.GetComponent<Image>().raycastTarget = false;
                shine.gameObject.AddComponent<HomeShine>();

                var cta = HomePanel(fill, "Jogar", new Vector2(1f, 0f), new Vector2(1f, 0f), new Vector2(-100f, 12f), new Vector2(-12f, 42f), new Color(0.86f, 0.66f, 0.22f, 0.96f), HomeChrome.Pill());
                cta.GetComponent<Image>().type = Image.Type.Sliced;
                cta.GetComponent<Image>().raycastTarget = false;
                var ctaText = HomeText(cta, "JOGAR", 16, new Color(0.08f, 0.07f, 0.03f), TextAlignmentOptions.Center, true);
                Stretch(ctaText);
            }
        }

        void SideItem(RectTransform side, string title, string icon, float anchorY, bool active, UnityEngine.Events.UnityAction click)
        {
            var item = HomeButton(side, title, new Vector2(0.5f, anchorY), new Vector2(0.5f, anchorY), new Vector2(-50f, -36f), new Vector2(50f, 36f), active ? new Color(0.12f, 0.28f, 0.5f, 0.95f) : new Color(0.04f, 0.09f, 0.16f, 0.35f), click);
            item.GetComponent<Image>().sprite = HomeChrome.Pill();
            item.GetComponent<Image>().type = Image.Type.Sliced;
            if (active)
            {
                var mark = HomePanel(item, "Ativo", new Vector2(0f, 0.15f), new Vector2(0f, 0.85f), new Vector2(0f, 0f), new Vector2(4f, 0f), HomeChrome.Gold, null);
                mark.GetComponent<Image>().raycastTarget = false;
            }
            HomeSprite(item, HomeChrome.Icon(icon), new Vector2(26f, 26f), new Vector2(0f, 10f));
            var label = HomeText(item, title.ToUpperInvariant(), 12, active ? HomeChrome.GoldHot : Color.white, TextAlignmentOptions.Center, true);
            Pin(label, new Vector2(0.5f, 0.5f), new Vector2(0f, -16f));
            label.sizeDelta = new Vector2(96f, 18f);
        }

        void HomeCurrency(RectTransform bar, string icon, string value, float x, UnityEngine.Events.UnityAction plus)
        {
            var pill = HomePanel(bar, "Moeda" + icon, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(x - 70f, -20f), new Vector2(x + 62f, 20f), new Color(0.03f, 0.08f, 0.16f, 0.94f), HomeChrome.Pill());
            pill.GetComponent<Image>().type = Image.Type.Sliced;

            if (icon == "energia") HomeSprite(pill, HomeChrome.Icon("energia"), new Vector2(22f, 22f), new Vector2(-48f, 0f));
            else
            {
                var tex = Resources.Load<Texture2D>(icon);
                if (tex != null)
                {
                    var image = Raw(icon, pill, tex);
                    image.rectTransform.anchoredPosition = new Vector2(-48f, 0f);
                    image.rectTransform.sizeDelta = new Vector2(24f, 24f);
                    image.raycastTarget = false;
                }
            }

            var amount = HomeText(pill, value, 16, Color.white, TextAlignmentOptions.Center, true);
            amount.anchoredPosition = new Vector2(-4f, 0f);
            amount.sizeDelta = new Vector2(70f, 24f);

            var add = HomeButton(pill, "Mais" + icon, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-28f, -14f), new Vector2(-4f, 14f), new Color(0.86f, 0.66f, 0.2f, 1f), plus);
            add.GetComponent<Image>().sprite = HomeChrome.Circle();
            var plusLabel = HomeText(add, "+", 20, new Color(0.08f, 0.07f, 0.03f), TextAlignmentOptions.Center, true);
            Stretch(plusLabel);
        }

        void ShowSoon(string title)
        {
            screen = "breve";
            ClearWorld();
            ClearUi();
            Backdrop("Stadium");
            Panel(root, new Color(0.02f, 0.05f, 0.1f, 0.72f));
            Label(root, title.ToUpperInvariant(), 34, new Vector2(0f, 40f), new Vector2(800f, 48f), FontStyle.Bold, Color.white);
            Label(root, "Em breve", 26, new Vector2(0f, -10f), new Vector2(400f, 40f), FontStyle.Normal, new Color(0.95f, 0.82f, 0.35f));
            Button(root, "VOLTAR", new Vector2(0f, -90f), ShowHome, new Vector2(220f, 54f));
        }

        string HomeClub()
        {
            var lineup = Squad.CurrentLineup;
            if (lineup?.slots != null)
            {
                foreach (var uid in lineup.slots)
                {
                    var card = SaveGame.Card(uid);
                    var player = Catalog.ById(card?.playerId);
                    if (player != null && !string.IsNullOrWhiteSpace(player.clube)) return player.clube;
                }
            }
            if (SaveGame.Current.cards != null)
            {
                foreach (var card in SaveGame.Current.cards)
                {
                    var player = Catalog.ById(card?.playerId);
                    if (player != null && !string.IsNullOrWhiteSpace(player.clube)) return player.clube;
                }
            }
            return "Meu Clube";
        }

        static Texture2D LoadMenuArt(string name)
        {
            return Resources.Load<Texture2D>("Menu/" + name);
        }

        RectTransform HomePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Color color, Sprite sprite)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.sprite = sprite != null ? sprite : RoundedSprite();
            image.type = sprite == HomeChrome.Circle() ? Image.Type.Simple : Image.Type.Sliced;
            image.color = color;
            var rect = image.rectTransform;
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = offsetMin;
            rect.offsetMax = offsetMax;
            return rect;
        }

        RectTransform HomeButton(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Vector2 offsetMin, Vector2 offsetMax, Color color, UnityEngine.Events.UnityAction click)
        {
            var rect = HomePanel(parent, name, anchorMin, anchorMax, offsetMin, offsetMax, color, HomeChrome.Pill());
            var button = rect.gameObject.AddComponent<Button>();
            button.targetGraphic = rect.GetComponent<Image>();
            if (click != null) button.onClick.AddListener(click);
            rect.gameObject.AddComponent<HomePress>();
            return rect;
        }

        RectTransform HomeText(Transform parent, string text, int size, Color color, TextAlignmentOptions align, bool title)
        {
            var go = new GameObject("Texto");
            go.transform.SetParent(parent, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(200f, 40f);

            if (TMP_Settings.instance != null)
            {
                var label = go.AddComponent<TextMeshProUGUI>();
                var font = title ? HomeChrome.TitleFont() : HomeChrome.BodyFont();
                if (font != null) label.font = font;
                label.text = text;
                label.fontSize = Mathf.RoundToInt(size * uiScale);
                label.color = color;
                label.alignment = align;
                label.raycastTarget = false;
                label.textWrappingMode = TextWrappingModes.NoWrap;
                label.overflowMode = TextOverflowModes.Overflow;
                return rect;
            }

            var fallback = go.AddComponent<Text>();
            fallback.font = (title ? HomeChrome.TitleSource() : HomeChrome.BodySource())
                ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            fallback.text = text;
            fallback.fontSize = Mathf.RoundToInt(size * uiScale);
            fallback.fontStyle = FontStyle.Bold;
            fallback.alignment = align == TextAlignmentOptions.MidlineLeft || align == TextAlignmentOptions.BottomLeft
                ? TextAnchor.MiddleLeft
                : TextAnchor.MiddleCenter;
            fallback.color = color;
            fallback.horizontalOverflow = HorizontalWrapMode.Overflow;
            fallback.raycastTarget = false;
            return rect;
        }

        void HomeSprite(RectTransform parent, Sprite sprite, Vector2 size, Vector2? pos = null)
        {
            if (sprite == null) return;
            var go = new GameObject(sprite.name);
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            image.rectTransform.sizeDelta = size;
            image.rectTransform.anchoredPosition = pos ?? Vector2.zero;
        }

        static void Pin(RectTransform rect, Vector2 anchor, Vector2 pos)
        {
            rect.anchorMin = rect.anchorMax = anchor;
            rect.anchoredPosition = pos;
        }

        static Sprite RoundedSprite()
        {
            if (roundedSprite != null) return roundedSprite;
            const int size = 64;
            const int radius = 14;
            var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
            texture.wrapMode = TextureWrapMode.Clamp;
            for (var y = 0; y < size; y++)
            for (var x = 0; x < size; x++)
            {
                var dx = x < radius ? radius - x : x >= size - radius ? x - (size - radius - 1) : 0;
                var dy = y < radius ? radius - y : y >= size - radius ? y - (size - radius - 1) : 0;
                var inside = dx == 0 || dy == 0 || dx * dx + dy * dy <= radius * radius;
                texture.SetPixel(x, y, inside ? Color.white : Color.clear);
            }
            texture.Apply();
            roundedSprite = Sprite.Create(texture, new Rect(0f, 0f, size, size), new Vector2(0.5f, 0.5f), 64f, 0, SpriteMeshType.FullRect, new Vector4(radius, radius, radius, radius));
            return roundedSprite;
        }
    }

    public class MenuArtCover : MonoBehaviour
    {
        public Texture2D art;
        public bool cover = true;
        bool applying;

        void OnEnable() => Apply();
        void OnRectTransformDimensionsChange() => Apply();

        void Apply()
        {
            if (applying) return;
            applying = true;
            try
            {
                var image = GetComponent<RawImage>();
                var rect = transform as RectTransform;
                if (image == null || rect == null || art == null) return;
                var parent = rect.parent as RectTransform;
                var box = parent != null ? parent : rect;
                if (box.rect.height < 1f || box.rect.width < 1f) return;

                var tileAspect = box.rect.width / box.rect.height;
                var artAspect = art.width / (float)Mathf.Max(1, art.height);
                image.uvRect = new Rect(0f, 0f, 1f, 1f);

                if (cover)
                {
                    rect.anchorMin = Vector2.zero;
                    rect.anchorMax = Vector2.one;
                    rect.offsetMin = Vector2.zero;
                    rect.offsetMax = Vector2.zero;
                    if (artAspect > tileAspect)
                    {
                        var width = tileAspect / artAspect;
                        image.uvRect = new Rect((1f - width) * 0.5f, 0f, width, 1f);
                    }
                    else
                    {
                        var height = artAspect / tileAspect;
                        image.uvRect = new Rect(0f, (1f - height) * 0.5f, 1f, height);
                    }
                    return;
                }

                var widthFit = box.rect.width;
                var heightFit = widthFit / artAspect;
                if (heightFit > box.rect.height)
                {
                    heightFit = box.rect.height;
                    widthFit = heightFit * artAspect;
                }
                rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
                rect.pivot = new Vector2(0.5f, 0.5f);
                rect.sizeDelta = new Vector2(widthFit, heightFit);
                rect.anchoredPosition = Vector2.zero;
            }
            finally
            {
                applying = false;
            }
        }
    }

    public class HomePress : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler
    {
        public void OnPointerDown(PointerEventData eventData) => transform.localScale = Vector3.one * 0.97f;
        public void OnPointerUp(PointerEventData eventData) => transform.localScale = Vector3.one;
        public void OnPointerExit(PointerEventData eventData) => transform.localScale = Vector3.one;
    }
}
