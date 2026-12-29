using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace FutPro
{
    public partial class FutProApp
    {
        string marketView = "pesquisar";
        string marketQuery = "";
        string marketPos = "";
        int marketOvrMin;
        string marketPais = "";
        string marketLiga = "";
        int marketPriceMin;
        int marketPriceMax;
        bool marketHighPrice;
        string pendingBuyId;
        string pendingSellUid;
        int marketPage;
        bool marketBusy;

        void DrawMarketScreen()
        {
            screen = "market";
            Market.Ensure();
            ClearWorld();
            ClearUi();
            Backdrop("Stadium");
            Panel(root, new Color(0.01f, 0.03f, 0.07f, 0.62f));
            var safe = SafeArea();

            var top = HomePanel(safe, "MarketTop", new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(12f, -64f), new Vector2(-12f, -8f), HomeChrome.NavyDeep, HomeChrome.Pill());
            var back = HomeButton(top, "VoltarMercado", new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(8f, -20f), new Vector2(52f, 20f), HomeChrome.Navy, ShowHome);
            var backLabel = HomeText(back, "<", 22, Color.white, TextAlignmentOptions.Center, true);
            Stretch(backLabel);
            var title = HomeText(top, "MERCADO", 26, Color.white, TextAlignmentOptions.MidlineLeft, true);
            Stretch(title);
            title.offsetMin = new Vector2(64f, 6f);
            title.offsetMax = new Vector2(-420f, -6f);
            HomeHeroCurrency(safe, "fut-coin", SaveGame.Current.coins.ToString("N0"), -250f, ShowShop);
            HomeHeroCurrency(safe, "gema", SaveGame.Current.gems.ToString("N0"), -120f, () => ShowSoon("Gemas"));
            var home = HomeButton(safe, "CasaMercado", new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(-70f, -70f), new Vector2(-18f, -18f), HomeChrome.Navy, ShowHome);
            home.GetComponent<Image>().sprite = HomeChrome.Circle();
            HomeSprite(home, HomeChrome.Icon("elenco"), new Vector2(24f, 24f));

            MarketTab(safe, "PESQUISAR", "pesquisar", 0);
            MarketTab(safe, "VENDER", "vender", 1);
            MarketTab(safe, "MINHAS COMPRAS", "compras", 2);
            MarketTab(safe, "MINHAS VENDAS", "vendas", 3);
            MarketTab(safe, "HISTÓRICO", "historico", 4);

            if (!string.IsNullOrEmpty(marketNotice))
            {
                var notice = HomeText(safe, marketNotice, 15, HomeChrome.GoldHot, TextAlignmentOptions.Center, false);
                notice.anchorMin = notice.anchorMax = new Vector2(0.5f, 1f);
                notice.anchoredPosition = new Vector2(80f, -108f);
                notice.sizeDelta = new Vector2(760f, 22f);
            }

            if (marketView == "vender") DrawMarketSell(safe);
            else if (marketView == "compras") DrawMarketHistory(safe, "compra");
            else if (marketView == "vendas") DrawMarketSales(safe);
            else if (marketView == "historico") DrawMarketHistory(safe, null);
            else DrawMarketSearch(safe);

            if (!string.IsNullOrEmpty(pendingBuyId)) DrawBuyConfirm(safe);
            if (!string.IsNullOrEmpty(pendingSellUid)) DrawSellConfirm(safe);
        }

        void TickMarketScreen()
        {
            TextMeshProUGUI clock = null;
            foreach (var label in root.GetComponentsInChildren<TextMeshProUGUI>(true))
                if (label.gameObject.name == "MarketRefresh") clock = label;
            if (clock == null) return;
            var left = Market.State.nextRefresh - Market.Now;
            if (left < 0) left = 0;
            clock.text = "Atualizar em " + (left / 60).ToString("00") + ":" + (left % 60).ToString("00");
        }

        void MarketTab(RectTransform safe, string title, string tab, int index)
        {
            var active = marketView == tab;
            var x0 = 0.02f + index * 0.196f;
            var button = HomeButton(safe, title, new Vector2(x0, 1f), new Vector2(x0 + 0.19f, 1f), new Vector2(3f, -108f), new Vector2(-3f, -70f), active ? new Color(0.12f, 0.32f, 0.62f, 1f) : HomeChrome.Navy, () =>
            {
                marketView = tab;
                selectedListing = null;
                marketPage = 0;
                pendingBuyId = null;
                pendingSellUid = null;
                DrawMarketScreen();
            });
            button.GetComponent<Image>().sprite = active ? HomeChrome.GoldFrame() : HomeChrome.BlueFrame();
            button.GetComponent<Image>().type = Image.Type.Sliced;
            var label = HomeText(button, title, title.Length > 12 ? 12 : 14, active ? HomeChrome.GoldHot : Color.white, TextAlignmentOptions.Center, true);
            Stretch(label);
        }

        void DrawMarketSearch(RectTransform safe)
        {
            var filters = HomePanel(safe, "Filters", new Vector2(0f, 0f), new Vector2(0f, 1f), new Vector2(12f, 12f), new Vector2(210f, -118f), HomeChrome.Navy, HomeChrome.Pill());
            var filterTitle = HomeText(filters, "FILTROS", 16, HomeChrome.GoldHot, TextAlignmentOptions.Center, true);
            filterTitle.anchorMin = filterTitle.anchorMax = new Vector2(0.5f, 1f);
            filterTitle.anchoredPosition = new Vector2(0f, -18f);
            filterTitle.sizeDelta = new Vector2(160f, 22f);

            DrawSearchField(filters);
            FilterButton(filters, "POSIÇÃO  " + (string.IsNullOrEmpty(marketPos) ? "TODAS" : marketPos), -108f, () =>
            {
                marketPos = NextValue(marketPos, new[] { "", "GOL", "ZAG", "LAT", "VOL", "MEI", "ATA" });
                marketPage = 0;
                DrawMarketScreen();
            });
            FilterButton(filters, "OVERALL  " + (marketOvrMin <= 0 ? "TODOS" : marketOvrMin + "+"), -154f, () =>
            {
                marketOvrMin = marketOvrMin == 0 ? 70 : marketOvrMin == 70 ? 80 : marketOvrMin == 80 ? 85 : marketOvrMin == 85 ? 90 : 0;
                marketPage = 0;
                DrawMarketScreen();
            });
            FilterButton(filters, "PAÍS  " + (string.IsNullOrEmpty(marketPais) ? "TODOS" : marketPais), -200f, () =>
            {
                marketPais = NextValue(marketPais, CatalogValues(true));
                marketPage = 0;
                DrawMarketScreen();
            });
            FilterButton(filters, "LIGA  " + (string.IsNullOrEmpty(marketLiga) ? "TODAS" : marketLiga), -246f, () =>
            {
                marketLiga = NextValue(marketLiga, CatalogValues(false));
                marketPage = 0;
                DrawMarketScreen();
            });
            FilterButton(filters, PriceFilterLabel(), -292f, () =>
            {
                if (marketPriceMax == 0 && marketPriceMin == 0) { marketPriceMin = 0; marketPriceMax = 1500; }
                else if (marketPriceMax == 1500) { marketPriceMin = 1500; marketPriceMax = 4000; }
                else if (marketPriceMax == 4000) { marketPriceMin = 4000; marketPriceMax = 0; }
                else { marketPriceMin = 0; marketPriceMax = 0; }
                marketPage = 0;
                DrawMarketScreen();
            });
            FilterButton(filters, marketHighPrice ? "MAIOR PREÇO" : "MENOR PREÇO", -338f, () =>
            {
                marketHighPrice = !marketHighPrice;
                DrawMarketScreen();
            });
            FilterButton(filters, "LIMPAR", -384f, () =>
            {
                marketQuery = "";
                marketPos = "";
                marketOvrMin = 0;
                marketPais = "";
                marketLiga = "";
                marketPriceMin = 0;
                marketPriceMax = 0;
                marketHighPrice = false;
                marketPage = 0;
                DrawMarketScreen();
            });

            var refresh = HomeText(safe, "", 13, HomeChrome.Mute, TextAlignmentOptions.MidlineRight, false);
            refresh.gameObject.name = "MarketRefresh";
            refresh.anchorMin = refresh.anchorMax = new Vector2(1f, 1f);
            refresh.anchoredPosition = new Vector2(-150f, -128f);
            refresh.sizeDelta = new Vector2(220f, 20f);
            TickMarketScreen();

            var listings = Market.Query(marketQuery, marketPos, marketOvrMin, marketPais, marketLiga, marketPriceMin, marketPriceMax, marketHighPrice);
            var board = HomePanel(safe, "Board", new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(222f, 12f), new Vector2(-12f, -140f), new Color(0.02f, 0.05f, 0.1f, 0.35f), null);
            board.GetComponent<Image>().raycastTarget = false;

            if (listings.Count == 0)
            {
                var empty = HomeText(board, "Nenhum anúncio com esses filtros.", 18, Color.white, TextAlignmentOptions.Center, false);
                Stretch(empty);
            }

            var start = marketPage * 4;
            for (var i = 0; i < 4 && start + i < listings.Count; i++)
            {
                var listing = listings[start + i];
                var id = listing.id;
                var player = Catalog.ById(listing.playerId);
                var card = new OwnedCard { uid = listing.id, playerId = listing.playerId };
                var x = 0.14f + i * 0.24f;
                SquadCardButton(board, card, player?.posicao ?? "", new Vector2(x, 0.58f), new Vector2(120f, 164f), () =>
                {
                    selectedListing = id;
                    DrawMarketScreen();
                });
                var price = HomeText(board, listing.buyNow.ToString("N0"), 16, HomeChrome.GoldHot, TextAlignmentOptions.Center, true);
                price.anchorMin = price.anchorMax = new Vector2(x, 0.22f);
                price.sizeDelta = new Vector2(120f, 22f);
                var clock = HomeText(board, MarketClock(listing), 12, new Color(0.45f, 0.9f, 0.7f), TextAlignmentOptions.Center, false);
                clock.anchorMin = clock.anchorMax = new Vector2(x, 0.14f);
                clock.sizeDelta = new Vector2(120f, 18f);
            }

            if (listings.Count > 4)
            {
                var prev = HomeButton(board, "PaginaAnt", new Vector2(0.02f, 0.02f), new Vector2(0.16f, 0.1f), Vector2.zero, Vector2.zero, HomeChrome.Navy, () =>
                {
                    marketPage = Mathf.Max(0, marketPage - 1);
                    DrawMarketScreen();
                });
                var prevLabel = HomeText(prev, "ANTERIOR", 13, Color.white, TextAlignmentOptions.Center, true);
                Stretch(prevLabel);
                var next = HomeButton(board, "PaginaProx", new Vector2(0.84f, 0.02f), new Vector2(0.98f, 0.1f), Vector2.zero, Vector2.zero, HomeChrome.Navy, () =>
                {
                    if ((marketPage + 1) * 4 < listings.Count) marketPage++;
                    DrawMarketScreen();
                });
                var nextLabel = HomeText(next, "PRÓXIMA", 13, Color.white, TextAlignmentOptions.Center, true);
                Stretch(nextLabel);
            }

            if (!string.IsNullOrEmpty(selectedListing)) DrawMarketPlayer(safe, Market.ById(selectedListing));
        }

        void DrawMarketPlayer(RectTransform safe, MarketListing listing)
        {
            var player = Catalog.ById(listing?.playerId);
            if (listing == null || player == null) return;
            var panel = HomePanel(safe, "PlayerPage", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-280f, -200f), new Vector2(280f, 200f), HomeChrome.NavyDeep, HomeChrome.Pill());
            var card = new OwnedCard { uid = listing.id, playerId = listing.playerId };
            SquadCardButton(panel, card, player.posicao, new Vector2(0.22f, 0.58f), new Vector2(120f, 164f), null);
            var name = HomeText(panel, player.nome.ToUpperInvariant(), 22, Color.white, TextAlignmentOptions.MidlineLeft, true);
            name.anchorMin = name.anchorMax = new Vector2(0.42f, 0.84f);
            name.anchoredPosition = new Vector2(100f, 0f);
            name.sizeDelta = new Vector2(250f, 28f);
            var meta = HomeText(panel, player.overall + "  " + player.posicao + "  ·  " + player.raridade, 15, HomeChrome.Gold, TextAlignmentOptions.MidlineLeft, false);
            meta.anchorMin = meta.anchorMax = new Vector2(0.42f, 0.74f);
            meta.anchoredPosition = new Vector2(100f, 0f);
            meta.sizeDelta = new Vector2(250f, 22f);
            var club = HomeText(panel, player.clube + "  ·  " + player.pais + "  ·  " + player.liga, 13, HomeChrome.Mute, TextAlignmentOptions.MidlineLeft, false);
            club.anchorMin = club.anchorMax = new Vector2(0.42f, 0.66f);
            club.anchoredPosition = new Vector2(100f, 0f);
            club.sizeDelta = new Vector2(250f, 20f);
            PlaceAttr(panel, "RIT", player.ritmo, 0.42f, 0.54f);
            PlaceAttr(panel, "CHU", player.chute, 0.68f, 0.54f);
            PlaceAttr(panel, "PAS", player.passe, 0.42f, 0.44f);
            PlaceAttr(panel, "DRI", player.drible, 0.68f, 0.44f);
            PlaceAttr(panel, "DEF", player.defesa, 0.42f, 0.34f);
            PlaceAttr(panel, "FIS", player.fisico, 0.68f, 0.34f);
            var price = HomeText(panel, "Comprar agora  " + listing.buyNow.ToString("N0"), 16, HomeChrome.GoldHot, TextAlignmentOptions.Center, true);
            price.anchorMin = price.anchorMax = new Vector2(0.62f, 0.24f);
            price.sizeDelta = new Vector2(240f, 22f);

            var buy = HomeButton(panel, "Comprar", new Vector2(0.4f, 0.06f), new Vector2(0.68f, 0.18f), Vector2.zero, Vector2.zero, new Color(0.55f, 0.4f, 0.12f, 1f), () =>
            {
                pendingBuyId = listing.id;
                DrawMarketScreen();
            });
            var buyLabel = HomeText(buy, "COMPRAR", 15, Color.white, TextAlignmentOptions.Center, true);
            Stretch(buyLabel);
            var close = HomeButton(panel, "FecharAnuncio", new Vector2(0.72f, 0.06f), new Vector2(0.94f, 0.18f), Vector2.zero, Vector2.zero, HomeChrome.Navy, () =>
            {
                selectedListing = null;
                DrawMarketScreen();
            });
            var closeLabel = HomeText(close, "FECHAR", 15, Color.white, TextAlignmentOptions.Center, true);
            Stretch(closeLabel);
        }

        void DrawBuyConfirm(RectTransform safe)
        {
            var listing = Market.ById(pendingBuyId);
            var player = Catalog.ById(listing?.playerId);
            var dim = HomePanel(safe, "BuyDim", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0.6f), null);
            var panel = HomePanel(safe, "BuyConfirm", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-220f, -110f), new Vector2(220f, 110f), HomeChrome.NavyDeep, HomeChrome.Pill());
            var due = listing == null ? 0 : listing.buyNow - (listing.bidder == "jogador" ? listing.lockedBid : 0);
            var text = HomeText(panel, player == null ? "Anúncio indisponível." : "Comprar " + player.nome + " por " + due.ToString("N0") + "?\nSaldo atual: " + SaveGame.Current.coins.ToString("N0"), 16, Color.white, TextAlignmentOptions.Center, false);
            text.anchorMin = text.anchorMax = new Vector2(0.5f, 0.68f);
            text.sizeDelta = new Vector2(400f, 60f);
            var ok = HomeButton(panel, "ConfirmarCompra", new Vector2(0.08f, 0.1f), new Vector2(0.48f, 0.32f), Vector2.zero, Vector2.zero, new Color(0.55f, 0.4f, 0.12f, 1f), () =>
            {
                if (marketBusy) return;
                marketBusy = true;
                if (listing != null && SaveGame.Current.coins < due) marketNotice = "Moedas insuficientes para comprar agora.";
                else marketNotice = Market.BuyNow(pendingBuyId);
                marketBusy = false;
                pendingBuyId = null;
                selectedListing = null;
                DrawMarketScreen();
            });
            var okLabel = HomeText(ok, "CONFIRMAR", 14, Color.white, TextAlignmentOptions.Center, true);
            Stretch(okLabel);
            var cancel = HomeButton(panel, "CancelarCompra", new Vector2(0.52f, 0.1f), new Vector2(0.92f, 0.32f), Vector2.zero, Vector2.zero, HomeChrome.Navy, () =>
            {
                pendingBuyId = null;
                DrawMarketScreen();
            });
            var cancelLabel = HomeText(cancel, "CANCELAR", 14, Color.white, TextAlignmentOptions.Center, true);
            Stretch(cancelLabel);
        }

        void DrawMarketSell(RectTransform safe)
        {
            var panel = HomePanel(safe, "SellBoard", new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(16f, 12f), new Vector2(-16f, -118f), HomeChrome.Navy, HomeChrome.BlueFrame());
            var hint = HomeText(panel, "Toque numa carta do elenco para anunciar. Taxa de 10% na venda.", 15, Color.white, TextAlignmentOptions.Center, false);
            hint.anchorMin = hint.anchorMax = new Vector2(0.5f, 1f);
            hint.anchoredPosition = new Vector2(0f, -22f);
            hint.sizeDelta = new Vector2(800f, 22f);
            var cards = SaveGame.Current.cards;
            for (var i = 0; i < cards.Length && i < 16; i++)
            {
                var card = cards[i];
                var uid = card.uid;
                var col = i % 8;
                var row = i / 8;
                SquadCardButton(panel, card, Catalog.ById(card.playerId)?.posicao ?? "", new Vector2(0.08f + col * 0.12f, 0.68f - row * 0.4f), new Vector2(90f, 122f), () =>
                {
                    pendingSellUid = uid;
                    DrawMarketScreen();
                });
            }
        }

        void DrawSellConfirm(RectTransform safe)
        {
            var card = SaveGame.Card(pendingSellUid);
            var player = Catalog.ById(card?.playerId);
            var value = Market.ValueOf(player);
            HomePanel(safe, "SellDim", Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero, new Color(0f, 0f, 0f, 0.6f), null);
            var panel = HomePanel(safe, "SellConfirm", new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), new Vector2(-230f, -120f), new Vector2(230f, 120f), HomeChrome.NavyDeep, HomeChrome.Pill());
            var text = HomeText(panel, player == null ? "Carta indisponível." : "Anunciar " + player.nome + " por " + value.ToString("N0") + "?\nVocê recebe " + Market.NetOf(value).ToString("N0") + " após a taxa.", 16, Color.white, TextAlignmentOptions.Center, false);
            text.anchorMin = text.anchorMax = new Vector2(0.5f, 0.68f);
            text.sizeDelta = new Vector2(420f, 64f);
            var ok = HomeButton(panel, "ConfirmarVenda", new Vector2(0.08f, 0.1f), new Vector2(0.48f, 0.32f), Vector2.zero, Vector2.zero, new Color(0.55f, 0.4f, 0.12f, 1f), () =>
            {
                marketNotice = Market.ListCard(pendingSellUid, value);
                pendingSellUid = null;
                marketView = "vendas";
                DrawMarketScreen();
            });
            var okLabel = HomeText(ok, "ANUNCIAR", 14, Color.white, TextAlignmentOptions.Center, true);
            Stretch(okLabel);
            var cancel = HomeButton(panel, "CancelarVenda", new Vector2(0.52f, 0.1f), new Vector2(0.92f, 0.32f), Vector2.zero, Vector2.zero, HomeChrome.Navy, () =>
            {
                pendingSellUid = null;
                DrawMarketScreen();
            });
            var cancelLabel = HomeText(cancel, "CANCELAR", 14, Color.white, TextAlignmentOptions.Center, true);
            Stretch(cancelLabel);
        }

        void DrawMarketSales(RectTransform safe)
        {
            var panel = HomePanel(safe, "Sales", new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(16f, 12f), new Vector2(-16f, -118f), HomeChrome.Navy, HomeChrome.BlueFrame());
            var listings = Market.Mine();
            if (listings.Count == 0)
            {
                var empty = HomeText(panel, "Você não tem anúncios.", 18, Color.white, TextAlignmentOptions.Center, false);
                Stretch(empty);
                return;
            }
            for (var i = 0; i < listings.Count && i < 6; i++)
            {
                var listing = listings[i];
                var player = Catalog.ById(listing.playerId);
                var y = 0.82f - i * 0.13f;
                var line = HomeText(panel, (player?.nome ?? listing.playerId) + "   " + listing.status.ToUpperInvariant() + "   " + listing.buyNow.ToString("N0") + "   " + MarketClock(listing), 16, Color.white, TextAlignmentOptions.MidlineLeft, false);
                line.anchorMin = line.anchorMax = new Vector2(0.04f, y);
                line.anchoredPosition = new Vector2(280f, 0f);
                line.sizeDelta = new Vector2(620f, 24f);
                if (listing.status == "ativo")
                {
                    var id = listing.id;
                    var cancel = HomeButton(panel, "Cancelar" + id, new Vector2(0.78f, y), new Vector2(0.96f, y), new Vector2(0f, -16f), new Vector2(0f, 16f), new Color(0.32f, 0.12f, 0.12f, 1f), () =>
                    {
                        marketNotice = Market.Cancel(id);
                        DrawMarketScreen();
                    });
                    var cancelLabel = HomeText(cancel, "CANCELAR", 13, Color.white, TextAlignmentOptions.Center, true);
                    Stretch(cancelLabel);
                }
            }
        }

        void DrawMarketHistory(RectTransform safe, string kind)
        {
            var panel = HomePanel(safe, "History", new Vector2(0f, 0f), new Vector2(1f, 1f), new Vector2(16f, 12f), new Vector2(-16f, -118f), HomeChrome.Navy, HomeChrome.BlueFrame());
            var history = SaveGame.Current.history ?? System.Array.Empty<MarketDeal>();
            var shown = 0;
            foreach (var deal in history)
            {
                if (!string.IsNullOrEmpty(kind) && deal.kind != kind) continue;
                var y = 0.88f - shown * 0.1f;
                var line = HomeText(panel, deal.kind.ToUpperInvariant() + "   " + deal.playerName + "   " + deal.price.ToString("N0"), 16, Color.white, TextAlignmentOptions.MidlineLeft, false);
                line.anchorMin = line.anchorMax = new Vector2(0.08f, y);
                line.anchoredPosition = new Vector2(280f, 0f);
                line.sizeDelta = new Vector2(700f, 24f);
                shown++;
                if (shown >= 8) break;
            }
            if (shown == 0)
            {
                var empty = HomeText(panel, kind == "compra" ? "Nenhuma compra registrada." : "Nenhuma transação registrada.", 18, Color.white, TextAlignmentOptions.Center, false);
                Stretch(empty);
            }
        }

        void DrawSearchField(RectTransform filters)
        {
            var box = HomePanel(filters, "SearchBox", new Vector2(0.08f, 1f), new Vector2(0.92f, 1f), new Vector2(0f, -78f), new Vector2(0f, -42f), new Color(0.05f, 0.1f, 0.18f, 1f), HomeChrome.Pill());
            var textGo = new GameObject("SearchText");
            textGo.transform.SetParent(box, false);
            var textRect = textGo.AddComponent<RectTransform>();
            Stretch(textRect);
            textRect.offsetMin = new Vector2(10f, 2f);
            textRect.offsetMax = new Vector2(-10f, -2f);
            var text = textGo.AddComponent<TextMeshProUGUI>();
            text.font = HomeChrome.BodyFont();
            text.fontSize = 16;
            text.color = Color.white;
            text.alignment = TextAlignmentOptions.MidlineLeft;
            var placeholderGo = new GameObject("Placeholder");
            placeholderGo.transform.SetParent(box, false);
            var placeholderRect = placeholderGo.AddComponent<RectTransform>();
            Stretch(placeholderRect);
            placeholderRect.offsetMin = new Vector2(10f, 2f);
            placeholderRect.offsetMax = new Vector2(-10f, -2f);
            var placeholder = placeholderGo.AddComponent<TextMeshProUGUI>();
            placeholder.font = HomeChrome.BodyFont();
            placeholder.fontSize = 15;
            placeholder.color = HomeChrome.Mute;
            placeholder.text = "Nome do jogador";
            placeholder.alignment = TextAlignmentOptions.MidlineLeft;
            var input = box.gameObject.AddComponent<TMP_InputField>();
            input.textViewport = box;
            input.textComponent = text;
            input.placeholder = placeholder;
            input.text = marketQuery;
            input.onEndEdit.AddListener(value =>
            {
                marketQuery = value ?? "";
                marketPage = 0;
                DrawMarketScreen();
            });
        }

        void FilterButton(RectTransform filters, string title, float y, UnityEngine.Events.UnityAction click)
        {
            var button = HomeButton(filters, title, new Vector2(0.08f, 1f), new Vector2(0.92f, 1f), new Vector2(0f, y - 36f), new Vector2(0f, y), new Color(0.07f, 0.16f, 0.3f, 1f), click);
            var label = HomeText(button, title, 12, Color.white, TextAlignmentOptions.Center, true);
            Stretch(label);
        }

        string PriceFilterLabel()
        {
            if (marketPriceMax == 1500) return "PREÇO  ATÉ 1.500";
            if (marketPriceMin == 1500) return "PREÇO  1.500 A 4.000";
            if (marketPriceMin == 4000) return "PREÇO  4.000+";
            return "PREÇO  TODOS";
        }

        static string NextValue(string current, string[] values)
        {
            var index = 0;
            for (var i = 0; i < values.Length; i++) if (values[i] == current) index = i;
            return values[(index + 1) % values.Length];
        }

        static string[] CatalogValues(bool countries)
        {
            var set = new List<string> { "" };
            if (Catalog.Data?.players == null) return set.ToArray();
            foreach (var player in Catalog.Data.players)
            {
                var value = countries ? player.pais : player.liga;
                if (string.IsNullOrEmpty(value) || set.Contains(value)) continue;
                set.Add(value);
            }
            return set.ToArray();
        }
    }
}
