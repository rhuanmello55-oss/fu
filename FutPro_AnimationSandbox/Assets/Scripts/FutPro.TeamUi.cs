using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FutPro
{
    public partial class FutProApp
    {
        string squadTab = "titulares";
        string squadDetailUid;
        int squadSwapSlot = -1;

        void DrawSquadScreen()
        {
            screen = "team";
            Squad.Ensure();
            ClearWorld();
            ClearUi();
            Backdrop("Stadium");
            Panel(root, new Color(0.01f, 0.03f, 0.07f, 0.55f));
            var safe = SafeArea();

            var top = HomePanel(safe, "TeamTop", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(12f, -64f), new Vector2(-12f, -8f), HomeChrome.NavyDeep, HomeChrome.Pill());
            var back = HomeButton(top, "VoltarTime", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(8f, -20f), new Vector2(52f, 20f), HomeChrome.Navy, ShowHome);
            var backLabel = HomeText(back, "<", 22, Color.white, TextAlignmentOptions.Center, true);
            Stretch(backLabel);
            var title = HomeText(top, "MEU TIME", 26, Color.white, TextAlignmentOptions.MidlineLeft, true);
            Stretch(title);
            title.offsetMin = new Vector2(64f, 6f);
            title.offsetMax = new Vector2(-420f, -6f);
            HomeHeroCurrency(safe, "fut-coin", SaveGame.Current.coins.ToString("N0"), -250f, ShowShop);
            HomeHeroCurrency(safe, "gema", SaveGame.Current.gems.ToString("N0"), -120f, () => ShowSoon("Gemas"));
            var home = HomeButton(safe, "CasaTime", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-70f, -70f), new Vector2(-18f, -18f), HomeChrome.Navy, ShowHome);
            home.GetComponent<Image>().sprite = HomeChrome.Circle();
            HomeSprite(home, HomeChrome.Icon("elenco"), new Vector2(24f, 24f));

            SquadTab(safe, "TITULARES", "titulares", 0);
            SquadTab(safe, "RESERVAS", "reservas", 1);
            SquadTab(safe, "FORMAÇÕES", "formacoes", 2);

            if (!string.IsNullOrEmpty(teamNotice))
            {
                var notice = HomeText(safe, teamNotice, 15, HomeChrome.GoldHot, TextAlignmentOptions.Center, false);
                notice.anchorMin = notice.anchorMax = new Vector2(0.5f, 1f);
                notice.anchoredPosition = new Vector2(0f, -108f);
                notice.sizeDelta = new Vector2(700f, 22f);
            }

            if (squadTab == "reservas") DrawSquadReserves(safe);
            else if (squadTab == "formacoes") DrawSquadFormations(safe);
            else DrawSquadStarters(safe);

            if (!string.IsNullOrEmpty(squadDetailUid)) DrawSquadDetail(safe);
        }

        void SquadTab(RectTransform safe, string title, string tab, int index)
        {
            var active = squadTab == tab;
            var x0 = 0.28f + index * 0.16f;
            var button = HomeButton(safe, title, new Vector2(x0, 1f), new Vector2(x0 + 0.15f, 1f), new Vector2(4f, -108f), new Vector2(-4f, -70f), active ? new Color(0.12f, 0.32f, 0.62f, 1f) : HomeChrome.Navy, () =>
            {
                squadTab = tab;
                squadDetailUid = null;
                DrawSquadScreen();
            });
            button.GetComponent<Image>().sprite = active ? HomeChrome.GoldFrame() : HomeChrome.BlueFrame();
            button.GetComponent<Image>().type = Image.Type.Sliced;
            var label = HomeText(button, title, 15, active ? HomeChrome.GoldHot : Color.white, TextAlignmentOptions.Center, true);
            Stretch(label);
        }

        void DrawSquadStarters(RectTransform safe)
        {
            var lineup = Squad.CurrentLineup;
            var formation = Squad.Formations[lineup.formation];
            var eval = Squad.Evaluate(lineup);

            var side = HomePanel(safe, "TeamSide", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(12f, 12f), new Vector2(168f, -118f), HomeChrome.Navy, HomeChrome.Pill());
            var crest = Raw("TeamCrest", side, Resources.Load<Texture2D>("Menu/Home/crest"));
            crest.rectTransform.anchorMin = crest.rectTransform.anchorMax = new Vector2(0.5f, 1f);
            crest.rectTransform.anchoredPosition = new Vector2(0f, -42f);
            crest.rectTransform.sizeDelta = new Vector2(54f, 64f);
            crest.raycastTarget = false;
            PlaceSideStat(side, "OVERALL", eval.ovr.ToString(), -120f);
            PlaceSideStat(side, "QUÍMICA", eval.chemistry.ToString(), -210f);
            var chemBack = HomePanel(side, "ChemBack", new Vector2(0.12f, 1f), new Vector2(0.88f, 1f), new Vector2(0f, -292f), new Vector2(0f, -280f), new Color(0.08f, 0.14f, 0.24f, 1f), HomeChrome.Pill());
            var chemFill = HomePanel(chemBack, "ChemFill", new Vector2(0f, 0f), new Vector2(Mathf.Clamp01(eval.chemistry / 120f), 1f), Vector2.zero, Vector2.zero, new Color(0.25f, 0.85f, 0.4f, 1f), HomeChrome.Pill());
            chemFill.GetComponent<Image>().raycastTarget = false;
            PlaceSideStat(side, "TÁTICA", lineup.formation, -320f);
            var cycle = HomeButton(side, "TrocarTatica", new Vector2(0.1f, 0f), new Vector2(0.9f, 0f), new Vector2(0f, 16f), new Vector2(0f, 52f), new Color(0.12f, 0.28f, 0.52f, 1f), () =>
            {
                Squad.CycleFormation();
                Squad.FillEmptySlots();
                teamNotice = "Formação " + Squad.CurrentLineup.formation + ".";
                DrawSquadScreen();
            });
            var cycleLabel = HomeText(cycle, "MUDAR", 14, Color.white, TextAlignmentOptions.Center, true);
            Stretch(cycleLabel);

            var pitch = HomePanel(safe, "Pitch", new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(180f, 12f), new Vector2(-168f, -118f), new Color(0.12f, 0.42f, 0.2f, 0.96f), null);
            pitch.GetComponent<Image>().raycastTarget = false;
            DrawPitchMarks(pitch);

            for (var i = 0; i < 11; i++)
            {
                var slot = i;
                var card = SaveGame.Card(lineup.slots[i]);
                var pos = PitchAnchor(formation, i);
                var button = SquadCardButton(pitch, card, formation.labels[i], pos, new Vector2(72f, 98f), () =>
                {
                    squadSwapSlot = slot;
                    squadDetailUid = card?.uid;
                    if (card == null) teamNotice = "Toque num reserva para ocupar " + formation.labels[slot] + ".";
                    DrawSquadScreen();
                });
                if (squadSwapSlot == slot)
                {
                    var raw = button.GetComponent<RawImage>();
                    if (raw != null) raw.color = new Color(1f, 0.92f, 0.45f, 1f);
                }
            }

            var bench = HomePanel(safe, "Bench", new Vector2(1f, 0f), new Vector2(1f, 1f), new Vector2(-156f, 12f), new Vector2(-12f, -118f), HomeChrome.Navy, HomeChrome.Pill());
            var benchTitle = HomeText(bench, "BANCO", 16, HomeChrome.GoldHot, TextAlignmentOptions.Center, true);
            benchTitle.anchorMin = benchTitle.anchorMax = new Vector2(0.5f, 1f);
            benchTitle.anchoredPosition = new Vector2(0f, -18f);
            benchTitle.sizeDelta = new Vector2(120f, 24f);

            var reserves = BenchCards();
            for (var i = 0; i < reserves.Count && i < 8; i++)
            {
                var card = reserves[i];
                var uid = card.uid;
                var y = -56f - i * 62f;
                SquadCardButton(bench, card, Catalog.ById(card.playerId)?.posicao ?? "", new Vector2(0.5f, 1f), new Vector2(64f, 56f), () => UseBenchCard(uid), new Vector2(0f, y));
            }
        }

        void DrawSquadReserves(RectTransform safe)
        {
            var panel = HomePanel(safe, "Reserves", new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(16f, 12f), new Vector2(-16f, -118f), HomeChrome.Navy, HomeChrome.BlueFrame());
            var reserves = BenchCards();
            if (reserves.Count == 0)
            {
                var empty = HomeText(panel, "Não há reservas fora dos titulares.", 18, Color.white, TextAlignmentOptions.Center, false);
                Stretch(empty);
                return;
            }
            for (var i = 0; i < reserves.Count && i < 18; i++)
            {
                var card = reserves[i];
                var uid = card.uid;
                var col = i % 9;
                var row = i / 9;
                SquadCardButton(panel, card, Catalog.ById(card.playerId)?.posicao ?? "", new Vector2(0.08f + col * 0.105f, 0.72f - row * 0.42f), new Vector2(86f, 116f), () =>
                {
                    squadDetailUid = uid;
                    DrawSquadScreen();
                });
            }
        }

        void DrawSquadFormations(RectTransform safe)
        {
            var panel = HomePanel(safe, "Formations", new Vector2(0.15f, 0.18f), new Vector2(0.85f, 0.78f), Vector2.zero, Vector2.zero, HomeChrome.Navy, HomeChrome.BlueFrame());
            var title = HomeText(panel, "ESCOLHA A FORMAÇÃO", 22, HomeChrome.GoldHot, TextAlignmentOptions.Center, true);
            title.anchorMin = title.anchorMax = new Vector2(0.5f, 1f);
            title.anchoredPosition = new Vector2(0f, -36f);
            title.sizeDelta = new Vector2(420f, 32f);
            for (var i = 0; i < Squad.FormationNames.Length; i++)
            {
                var name = Squad.FormationNames[i];
                var active = Squad.CurrentLineup.formation == name;
                var button = HomeButton(panel, name, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(-160f, -110f - i * 70f), new Vector2(160f, -58f - i * 70f), active ? new Color(0.55f, 0.4f, 0.12f, 1f) : new Color(0.08f, 0.18f, 0.34f, 1f), () =>
                {
                    Squad.CurrentLineup.formation = name;
                    Squad.FillEmptySlots();
                    squadTab = "titulares";
                    teamNotice = "Formação " + name + " aplicada.";
                    DrawSquadScreen();
                });
                button.GetComponent<Image>().sprite = active ? HomeChrome.GoldFrame() : HomeChrome.BlueFrame();
                var label = HomeText(button, name, 22, Color.white, TextAlignmentOptions.Center, true);
                Stretch(label);
            }
        }

        void DrawSquadDetail(RectTransform safe)
        {
            var card = SaveGame.Card(squadDetailUid);
            var player = Catalog.ById(card?.playerId);
            if (player == null) return;
            var dim = HomeButton(safe, "DetailDim", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0.55f), () =>
            {
                squadDetailUid = null;
                DrawSquadScreen();
            });
            dim.GetComponent<Image>().sprite = null;
            var panel = HomePanel(safe, "Detail", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-250f, -190f), new Vector2(250f, 190f), HomeChrome.NavyDeep, HomeChrome.Pill());
            SquadCardButton(panel, card, player.posicao, new Vector2(0.22f, 0.58f), new Vector2(110f, 150f), null);
            var name = HomeText(panel, player.nome.ToUpperInvariant(), 22, Color.white, TextAlignmentOptions.MidlineLeft, true);
            name.anchorMin = name.anchorMax = new Vector2(0.42f, 0.82f);
            name.anchoredPosition = new Vector2(90f, 0f);
            name.sizeDelta = new Vector2(220f, 30f);
            var meta = HomeText(panel, player.posicao + "  ·  OVR " + Squad.CardOvr(card) + "  ·  " + player.raridade, 14, HomeChrome.Gold, TextAlignmentOptions.MidlineLeft, false);
            meta.anchorMin = meta.anchorMax = new Vector2(0.42f, 0.72f);
            meta.anchoredPosition = new Vector2(90f, 0f);
            meta.sizeDelta = new Vector2(230f, 22f);
            var club = HomeText(panel, player.clube + "  ·  " + player.pais + "  ·  " + player.liga, 13, HomeChrome.Mute, TextAlignmentOptions.MidlineLeft, false);
            club.anchorMin = club.anchorMax = new Vector2(0.42f, 0.64f);
            club.anchoredPosition = new Vector2(90f, 0f);
            club.sizeDelta = new Vector2(230f, 22f);
            PlaceAttr(panel, "RIT", player.ritmo, 0.42f, 0.52f);
            PlaceAttr(panel, "CHU", player.chute, 0.68f, 0.52f);
            PlaceAttr(panel, "PAS", player.passe, 0.42f, 0.42f);
            PlaceAttr(panel, "DRI", player.drible, 0.68f, 0.42f);
            PlaceAttr(panel, "DEF", player.defesa, 0.42f, 0.32f);
            PlaceAttr(panel, "FIS", player.fisico, 0.68f, 0.32f);

            var swap = HomeButton(panel, "TrocarCarta", new Vector2(0.08f, 0.06f), new Vector2(0.48f, 0.2f), Vector2.zero, Vector2.zero, new Color(0.12f, 0.32f, 0.58f, 1f), () =>
            {
                if (squadSwapSlot < 0)
                {
                    for (var i = 0; i < 11; i++)
                        if (Squad.CurrentLineup.slots[i] == card.uid) squadSwapSlot = i;
                }
                if (squadSwapSlot < 0)
                {
                    teamNotice = "Escolha uma vaga no campo para colocar este reserva.";
                    squadTab = "titulares";
                }
                else if (!Squad.IsStarter(card.uid) || Squad.CurrentLineup.slots[squadSwapSlot] != card.uid)
                {
                    Squad.AssignSlot(squadSwapSlot, card.uid);
                    teamNotice = player.nome + " entrou no time.";
                    squadSwapSlot = -1;
                }
                else teamNotice = "Toque num reserva do banco para trocar.";
                squadDetailUid = null;
                DrawSquadScreen();
            });
            var swapLabel = HomeText(swap, "TROCAR", 16, Color.white, TextAlignmentOptions.Center, true);
            Stretch(swapLabel);
            var close = HomeButton(panel, "FecharCarta", new Vector2(0.52f, 0.06f), new Vector2(0.92f, 0.2f), Vector2.zero, Vector2.zero, new Color(0.28f, 0.12f, 0.12f, 1f), () =>
            {
                squadDetailUid = null;
                DrawSquadScreen();
            });
            var closeLabel = HomeText(close, "FECHAR", 16, Color.white, TextAlignmentOptions.Center, true);
            Stretch(closeLabel);
        }

        void UseBenchCard(string uid)
        {
            if (squadSwapSlot >= 0)
            {
                Squad.AssignSlot(squadSwapSlot, uid);
                var player = Catalog.ById(SaveGame.Card(uid)?.playerId);
                teamNotice = (player?.nome ?? "Carta") + " entrou no time.";
                squadSwapSlot = -1;
                squadDetailUid = null;
                DrawSquadScreen();
                return;
            }
            squadDetailUid = uid;
            DrawSquadScreen();
        }

        List<OwnedCard> BenchCards()
        {
            var list = new List<OwnedCard>();
            foreach (var card in SaveGame.Current.cards)
                if (!Squad.IsStarter(card.uid)) list.Add(card);
            list.Sort((a, b) => Squad.CardOvr(b).CompareTo(Squad.CardOvr(a)));
            return list;
        }

        RectTransform SquadCardButton(Transform parent, OwnedCard card, string slot, Vector2 anchor, Vector2 size, UnityEngine.Events.UnityAction click, Vector2? pos = null)
        {
            var player = Catalog.ById(card?.playerId);
            var go = new GameObject(player == null ? slot : player.nome);
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<RawImage>();
            image.texture = player == null ? Texture2D.whiteTexture : CardArt.Frame(player.raridade);
            image.color = player == null ? new Color(0.08f, 0.16f, 0.28f, 0.92f) : Color.white;
            var button = go.AddComponent<Button>();
            if (click != null) button.onClick.AddListener(click);
            var rect = go.GetComponent<RectTransform>();
            rect.anchorMin = rect.anchorMax = anchor;
            rect.anchoredPosition = pos ?? Vector2.zero;
            rect.sizeDelta = size;
            if (player == null)
            {
                var empty = HomeText(rect, slot, 14, Color.white, TextAlignmentOptions.Center, true);
                Stretch(empty);
                return rect;
            }
            PaintLiveCard(rect, card, player, string.IsNullOrEmpty(slot) ? player.posicao : slot, size.x < 56f);
            return rect;
        }

        void PlaceSideStat(RectTransform side, string title, string value, float y)
        {
            var caption = HomeText(side, title, 13, HomeChrome.Mute, TextAlignmentOptions.Center, true);
            Stretch(caption);
            caption.offsetMin = new Vector2(8f, 0f);
            caption.offsetMax = new Vector2(-8f, y);
            caption.anchorMin = new Vector2(0f, 1f);
            caption.anchorMax = new Vector2(1f, 1f);
            caption.pivot = new Vector2(0.5f, 1f);
            caption.anchoredPosition = new Vector2(0f, y);
            caption.sizeDelta = new Vector2(-16f, 20f);
            var number = HomeText(side, value, 28, Color.white, TextAlignmentOptions.Center, true);
            number.anchorMin = new Vector2(0f, 1f);
            number.anchorMax = new Vector2(1f, 1f);
            number.pivot = new Vector2(0.5f, 1f);
            number.anchoredPosition = new Vector2(0f, y - 22f);
            number.sizeDelta = new Vector2(-16f, 36f);
        }

        void PlaceAttr(RectTransform panel, string title, int value, float x, float y)
        {
            var label = HomeText(panel, title + "  " + value, 15, Color.white, TextAlignmentOptions.MidlineLeft, true);
            label.anchorMin = label.anchorMax = new Vector2(x, y);
            label.anchoredPosition = new Vector2(40f, 0f);
            label.sizeDelta = new Vector2(110f, 22f);
        }

        static Vector2 PitchAnchor(SquadFormation formation, int i)
        {
            var x = 0.12f + formation.xy[i * 2] / 100f * 0.76f;
            var y = 0.10f + (100f - formation.xy[i * 2 + 1]) / 100f * 0.78f;
            return new Vector2(x, y);
        }

        void DrawPitchMarks(RectTransform pitch)
        {
            var mid = HomePanel(pitch, "Mid", new Vector2(0f, 0.5f), new Vector2(1f, 0.5f), new Vector2(16f, -1f), new Vector2(-16f, 1f), new Color(1f, 1f, 1f, 0.35f), null);
            mid.GetComponent<Image>().raycastTarget = false;
            var circle = HomePanel(pitch, "Circle", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-36f, -36f), new Vector2(36f, 36f), new Color(1f, 1f, 1f, 0.08f), HomeChrome.Circle());
            circle.GetComponent<Image>().raycastTarget = false;
            var boxTop = HomePanel(pitch, "BoxTop", new Vector2(0.32f, 0.78f), new Vector2(0.68f, 0.96f), Vector2.zero, Vector2.zero, new Color(1f, 1f, 1f, 0.06f), null);
            boxTop.GetComponent<Image>().raycastTarget = false;
            var boxBot = HomePanel(pitch, "BoxBot", new Vector2(0.32f, 0.04f), new Vector2(0.68f, 0.22f), Vector2.zero, Vector2.zero, new Color(1f, 1f, 1f, 0.06f), null);
            boxBot.GetComponent<Image>().raycastTarget = false;
        }
    }
}
