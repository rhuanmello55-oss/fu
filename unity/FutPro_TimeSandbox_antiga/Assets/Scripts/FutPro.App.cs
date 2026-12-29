using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem.UI;
#endif

namespace FutPro
{
    public partial class FutProApp : MonoBehaviour
    {
        Canvas canvas;
        RectTransform root;
        GameObject world;
        Camera cam;
        MatchState match;
        Transform[] bodies = new Transform[22];
        Renderer[] shirts = new Renderer[22];
        FutProActor[] actors = new FutProActor[22];
        Transform ball;
        Transform ballRing;
        Transform marker;
        Vector2 joy;
        bool sprintHeld;
        float splashUntil;
        string screen = "splash";
        int selectedSlot = -1;
        AudioSource audioSource;
        float uiScale = 1f;
        List<OwnedCard> lastPull;
        string marketTab = "buscar";
        string selectedListing;
        string marketNotice = "";
        bool selling;
        bool trading;
        float marketTick;
        TrainingMatch training;
        Camera[] hiddenCameras;
        GameObject hiddenVolume;
        bool matchPaused;
        bool matchOnline;
        bool matchAttackHud = true;
        int cameraMode;
        Vector3 cameraVelocity;
        Vector3 cameraLookVelocity;
        Vector3 cameraLookPoint;
        bool cameraInitialized;
        int mentality;
        float matchStamina = 1f;
        RectTransform matchNamePanel;
        RectTransform matchStaminaFill;
        RectTransform[] radarDots;
        RectTransform radarBall;
        GameObject pauseLayer;
        GameObject defendLayer;
        string teamTab = "starting";
        int teamSlot = -1;
        bool teamPicker;
        string teamNotice = "";
        TeamStage teamStage;
        int shownOvr;
        int targetOvr;
        float ovrTick;
        Text ovrLabel;
        string selectedSkill;
        string assignSkillUid;
        string homeTag = "MEU";
        string awayTag = "RIV";

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        static void Boot()
        {
            if (FindFirstObjectByType<FutProApp>() != null) return;
            var go = new GameObject("FutProApp");
            DontDestroyOnLoad(go);
            go.AddComponent<FutProApp>();
        }

        void Awake()
        {
            Catalog.Load();
            SaveGame.Load();
            uiScale = Mathf.Clamp(SaveGame.Current.uiScale, 0.8f, 1.4f);
            ApplyQuality();
            Application.targetFrameRate = SaveGame.Current.fps <= 0 ? 60 : SaveGame.Current.fps;
            Screen.sleepTimeout = SleepTimeout.NeverSleep;
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            BuildUi();
            audioSource = gameObject.AddComponent<AudioSource>();
            audioSource.volume = SaveGame.Current.volume;
            splashUntil = Time.unscaledTime + 2.2f;
            ShowSplash();
        }

        void Update()
        {
            if (screen == "splash" && Time.unscaledTime >= splashUntil) ShowHome();
            if (screen == "home" && Input.GetKeyDown(KeyCode.Return)) StartMatch();
            if (screen == "match" && match != null) TickMatch();
            if (screen == "treino" && training != null) training.Tick(Time.deltaTime);
            if (screen == "team") TickTeam();
            if (screen == "market")
            {
                marketTick += Time.unscaledDeltaTime;
                if (marketTick >= 1f)
                {
                    marketTick = 0f;
                    var before = Market.State.nextRefresh;
                    Market.Ensure();
                    if (Market.State.nextRefresh != before) DrawMarketScreen();
                    else TickMarketScreen();
                }
            }
        }

        void ApplyQuality()
        {
            var quality = SaveGame.Current.quality;
            if (quality == "Baixa")
            {
                QualitySettings.shadows = ShadowQuality.Disable;
                QualitySettings.antiAliasing = 0;
                QualitySettings.lodBias = 0.6f;
            }
            else if (quality == "Alta")
            {
                QualitySettings.shadows = ShadowQuality.All;
                QualitySettings.shadowDistance = 60f;
                QualitySettings.antiAliasing = 2;
                QualitySettings.lodBias = 1.2f;
            }
            else
            {
                QualitySettings.shadows = ShadowQuality.HardOnly;
                QualitySettings.shadowDistance = 35f;
                QualitySettings.antiAliasing = 0;
                QualitySettings.lodBias = 0.9f;
            }
        }

        void BuildUi()
        {
            if (FindFirstObjectByType<EventSystem>() == null)
            {
                var events = new GameObject("EventSystem");
                events.AddComponent<EventSystem>();
#if ENABLE_INPUT_SYSTEM
                events.AddComponent<InputSystemUIInputModule>();
#else
                events.AddComponent<StandaloneInputModule>();
#endif
            }
            var canvasGo = new GameObject("UI");
            canvas = canvasGo.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280, 720);
            scaler.matchWidthOrHeight = 0.5f;
            canvasGo.AddComponent<GraphicRaycaster>();
            root = canvas.GetComponent<RectTransform>();
            DontDestroyOnLoad(canvasGo);
        }

        void ClearUi()
        {
            for (var i = root.childCount - 1; i >= 0; i--) Destroy(root.GetChild(i).gameObject);
        }

        void ShowSplash()
        {
            screen = "splash";
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            ClearUi();
            var image = Raw("splash", root, Resources.Load<Texture2D>("Splash"));
            Stretch(image.rectTransform);
            image.color = Color.white;
        }

        void ShowHome()
        {
            screen = "home";
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            marketNotice = "";
            ClearWorld();
            ClearUi();
            DrawHomeMenu();
        }

        void ShowTeam()
        {
            screen = "team";
            Squad.Ensure();
            if (Squad.Evaluate(Squad.CurrentLineup).filled < 11) Squad.FillEmptySlots();
            teamPicker = false;
            teamTab = "starting";
            DrawTeam();
        }

        void DrawTeam()
        {
            DrawSquadScreen();
        }

        void DrawTeamTabs()
        {
            DrawTeamTab("ESCALAÇÃO", -280f, "starting");
            DrawTeamTab("JOGADORES (" + SaveGame.Current.cards.Length + ")", -20f, "players");
            DrawTeamTab("MELHORIAS", 240f, "skills");
        }

        void DrawTeamTab(string title, float x, string tab)
        {
            var active = teamTab == tab;
            Button(root, title, new Vector2(x, 268f), () => { teamTab = tab; teamPicker = false; DrawTeam(); }, new Vector2(220f, 34f));
            if (active) Panel(root, new Color(0.35f, 0.75f, 1f, 1f), new Vector2(x, 248f), new Vector2(120f, 3f));
        }

        void EnsureTeamWorld()
        {
            if (teamStage != null && teamStage.world != null)
            {
                teamStage.Rebuild();
                return;
            }
            ClearWorld();
            hiddenCameras = Camera.allCameras;
            foreach (var hidden in hiddenCameras) if (hidden != null) hidden.enabled = false;
            hiddenVolume = GameObject.Find("Global Volume");
            if (hiddenVolume != null) hiddenVolume.SetActive(false);
            teamStage = new TeamStage();
            teamStage.Build();
            world = teamStage.world;
            cam = teamStage.cam;
        }

        void TickTeam()
        {
            if (ovrLabel == null || shownOvr == targetOvr) return;
            ovrTick += Time.unscaledDeltaTime;
            if (ovrTick < 0.04f) return;
            ovrTick = 0f;
            shownOvr += shownOvr < targetOvr ? 1 : -1;
            ovrLabel.text = shownOvr.ToString();
        }

        static bool Tapped(out Vector2 point)
        {
            point = Vector2.zero;
            if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
            {
                point = Input.GetTouch(0).position;
                return true;
            }
            if (Input.GetMouseButtonDown(0))
            {
                point = Input.mousePosition;
                return true;
            }
            return false;
        }

        void DrawBench()
        {
            Label(root, "Toque numa carta para a vaga " + Catalog.Formations[SaveGame.Current.formation].positions[selectedSlot], 16, new Vector2(0, -195), new Vector2(900, 26), FontStyle.Normal, Color.white);
            var x = -520f;
            var shown = 0;
            foreach (var card in SaveGame.Current.cards)
            {
                var uid = card.uid;
                CardButton(root, card, Catalog.ById(card.playerId)?.posicao ?? "", new Vector2(x, -250), new Vector2(78, 108), () => Assign(uid));
                x += 86f;
                shown++;
                if (shown >= 12) break;
            }
        }

        void SelectSlot(int slot)
        {
            selectedSlot = slot;
            ShowTeam();
        }

        void Assign(string uid)
        {
            if (selectedSlot < 0) return;
            for (var i = 0; i < 11; i++) if (SaveGame.Current.lineup[i] == uid) SaveGame.Current.lineup[i] = null;
            SaveGame.Current.lineup[selectedSlot] = uid;
            selectedSlot = -1;
            SaveGame.Write();
            ShowTeam();
        }

        void CycleFormation()
        {
            var names = new List<string>(Catalog.Formations.Keys);
            var index = names.IndexOf(SaveGame.Current.formation);
            SaveGame.Current.formation = names[(index + 1) % names.Count];
            SaveGame.Write();
            ShowTeam();
        }

        void HighestOvr()
        {
            var formation = Catalog.Formations[SaveGame.Current.formation];
            var used = new HashSet<string>();
            for (var i = 0; i < 11; i++)
            {
                OwnedCard best = null;
                var bestScore = -1;
                foreach (var card in SaveGame.Current.cards)
                {
                    if (used.Contains(card.uid)) continue;
                    var player = Catalog.ById(card.playerId);
                    var score = TeamRules.EffectiveOverall(player, card, formation.positions[i]);
                    if (score > bestScore) { bestScore = score; best = card; }
                }
                SaveGame.Current.lineup[i] = best?.uid;
                if (best != null) used.Add(best.uid);
            }
            SaveGame.Write();
            ShowTeam();
        }

        void ShowMarket()
        {
            screen = "market";
            selling = false;
            trading = false;
            marketView = "pesquisar";
            pendingBuyId = null;
            pendingSellUid = null;
            Market.Ensure();
            DrawMarket();
        }

        void DrawMarket()
        {
            DrawMarketScreen();
        }

        void DrawMarketList()
        {
            var listings = marketTab == "anuncios" ? Market.Mine() : marketTab == "lances" ? Market.MyBids() : Market.Browse();
            if (listings.Count == 0)
                Label(root, marketTab == "buscar" ? "Nenhuma carta à venda agora." : "Nada nesta aba.", 20, new Vector2(-80, 40), new Vector2(520, 36), FontStyle.Normal, Color.white);
            var shown = 0;
            foreach (var listing in listings)
            {
                if (shown >= 5) break;
                var id = listing.id;
                var player = Catalog.ById(listing.playerId);
                var card = new OwnedCard { uid = listing.id, playerId = listing.playerId };
                var x = -470 + shown * 145;
                CardButton(root, card, player?.posicao ?? "", new Vector2(x, 55), new Vector2(120, 164), () => { selectedListing = id; selling = false; trading = false; DrawMarket(); });
                Label(root, MarketClock(listing), 13, new Vector2(x, -45), new Vector2(130, 20), FontStyle.Bold, new Color(0.45f, 0.9f, 0.7f));
                Label(root, listing.currentBid > 0 ? "Lance " + listing.currentBid : "Início " + listing.startPrice, 13, new Vector2(x, -66), new Vector2(130, 20), FontStyle.Normal, Color.white);
                shown++;
            }
            DrawMarketDetail();
        }

        void DrawMarketDetail()
        {
            var listing = Market.ById(selectedListing);
            Panel(root, new Color(0.05f, 0.12f, 0.22f, 0.94f), new Vector2(430, 10), new Vector2(280, 360));
            if (listing == null)
            {
                Label(root, "Toque numa carta\npara ver o leilão.", 18, new Vector2(430, 10), new Vector2(240, 70), FontStyle.Normal, Color.white);
                return;
            }
            var player = Catalog.ById(listing.playerId);
            Label(root, player == null ? listing.playerId : player.nome, 18, new Vector2(430, 155), new Vector2(250, 28), FontStyle.Bold, Color.white);
            Label(root, (player?.posicao ?? "") + "  ·  OVR " + (player?.overall ?? 0), 15, new Vector2(430, 128), new Vector2(250, 22), FontStyle.Normal, new Color(0.8f, 0.86f, 0.92f));
            var timer = Label(root, MarketClock(listing), 16, new Vector2(430, 100), new Vector2(250, 22), FontStyle.Bold, new Color(0.45f, 0.9f, 0.7f));
            timer.name = "MarketTimer";
            Label(root, "Início  " + listing.startPrice, 15, new Vector2(430, 72), new Vector2(250, 20), FontStyle.Normal, Color.white);
            Label(root, "Lance atual  " + (listing.currentBid > 0 ? listing.currentBid.ToString() : "—"), 15, new Vector2(430, 50), new Vector2(250, 20), FontStyle.Normal, Color.white);
            Label(root, "Comprar  " + listing.buyNow, 15, new Vector2(430, 28), new Vector2(250, 20), FontStyle.Normal, new Color(0.95f, 0.82f, 0.4f));
            if (listing.seller == "jogador")
            {
                Label(root, listing.status == "vendido" ? "Vendido  +" + listing.earnings : listing.status, 15, new Vector2(430, 4), new Vector2(250, 20), FontStyle.Normal, Color.white);
                if (listing.status == "ativo")
                    Button(root, "CANCELAR", new Vector2(430, -50), () => { marketNotice = Market.Cancel(listing.id); DrawMarket(); }, new Vector2(180, 40));
                return;
            }
            if (listing.status != "ativo")
            {
                Label(root, listing.status == "vendido" && listing.bidder == "jogador" ? "Você levou esta carta." : "Leilão encerrado.", 15, new Vector2(430, 0), new Vector2(250, 36), FontStyle.Normal, Color.white);
                return;
            }
            Button(root, "LANCE  " + Market.NextBid(listing), new Vector2(430, -20), () => { marketNotice = Market.Bid(listing.id); DrawMarket(); }, new Vector2(200, 38));
            Button(root, "COMPRAR  " + listing.buyNow, new Vector2(430, -68), () => { marketNotice = Market.BuyNow(listing.id); DrawMarket(); }, new Vector2(200, 38));
            Button(root, "TROCAR CARTA", new Vector2(430, -116), () => { trading = true; DrawMarket(); }, new Vector2(200, 38));
        }

        void DrawSellPicker()
        {
            Label(root, "Toque numa carta do elenco para anunciar. Taxa de 10% na venda.", 16, new Vector2(0, 175), new Vector2(900, 26), FontStyle.Normal, Color.white);
            var i = 0;
            foreach (var card in SaveGame.Current.cards)
            {
                var uid = card.uid;
                var col = i % 8;
                var row = i / 8;
                CardButton(root, card, Catalog.ById(card.playerId)?.posicao ?? "", new Vector2(-490 + col * 130, 70 - row * 150), new Vector2(110, 148), () => { marketNotice = Market.ListCard(uid); selling = false; marketTab = "anuncios"; DrawMarket(); });
                i++;
                if (i >= 16) break;
            }
        }

        void DrawTradePicker()
        {
            var listing = Market.ById(selectedListing);
            var wanted = Catalog.ById(listing?.playerId);
            Label(root, "Ofereça uma carta sua por " + (wanted?.nome ?? "esta carta") + ". O clube aceita a partir de 85% do valor.", 16, new Vector2(0, 175), new Vector2(980, 26), FontStyle.Normal, Color.white);
            var i = 0;
            foreach (var card in SaveGame.Current.cards)
            {
                var uid = card.uid;
                var col = i % 8;
                var row = i / 8;
                CardButton(root, card, Catalog.ById(card.playerId)?.posicao ?? "", new Vector2(-490 + col * 130, 70 - row * 150), new Vector2(110, 148), () => { marketNotice = Market.Trade(listing.id, uid); trading = false; DrawMarket(); });
                i++;
                if (i >= 16) break;
            }
            Button(root, "VOLTAR", new Vector2(0, -230), () => { trading = false; DrawMarket(); }, new Vector2(160, 40));
        }

        static string MarketClock(MarketListing listing)
        {
            if (listing == null) return "";
            if (listing.status != "ativo") return listing.status.ToUpperInvariant();
            var left = listing.expiresAt - Market.Now;
            if (left < 0) left = 0;
            var h = left / 3600;
            var m = left % 3600 / 60;
            var s = left % 60;
            return h.ToString("00") + ":" + m.ToString("00") + ":" + s.ToString("00");
        }

        void ShowShop()
        {
            screen = "shop";
            ClearWorld();
            ClearUi();
            Backdrop("Stadium");
            Panel(root, new Color(0.02f, 0.05f, 0.1f, 0.7f));
            TopBar();
            Label(root, "LOJA", 36, new Vector2(0, 230), new Vector2(400, 50), FontStyle.Bold, Color.white);
            Label(root, "Moedas fictícias. Nada é cobrado em dinheiro real.", 18, new Vector2(0, 185), new Vector2(800, 30), FontStyle.Normal, new Color(0.8f, 0.85f, 0.9f));
            DrawPack("bronze", new Vector2(-320, 20));
            DrawPack("prata", new Vector2(0, 20));
            DrawPack("ouro", new Vector2(320, 20));
            if (lastPull != null && lastPull.Count > 0)
            {
                Label(root, "Você tirou", 18, new Vector2(0, -150), new Vector2(300, 28), FontStyle.Bold, Color.white);
                var x = -((lastPull.Count - 1) * 50f);
                foreach (var card in lastPull)
                {
                    CardButton(root, card, Catalog.ById(card.playerId)?.posicao ?? "", new Vector2(x, -220), new Vector2(84, 116), null);
                    x += 100f;
                }
            }
            NavBar("loja");
        }

        void DrawPack(string id, Vector2 pos)
        {
            var def = Packs.ById(id);
            var owned = Packs.Count(id);
            Panel(root, new Color(0.08f, 0.14f, 0.24f, 0.92f), pos, new Vector2(260, 250));
            Label(root, def.nome, 24, pos + new Vector2(0, 80), new Vector2(230, 36), FontStyle.Bold, Color.white);
            Label(root, def.qtd + " cartas  ·  " + def.custo + " coins", 16, pos + new Vector2(0, 40), new Vector2(230, 28), FontStyle.Normal, new Color(0.9f, 0.82f, 0.45f));
            Label(root, owned > 0 ? owned + " no inventário" : "Comprar e abrir", 16, pos + new Vector2(0, 8), new Vector2(230, 26), FontStyle.Normal, Color.white);
            Button(root, owned > 0 ? "ABRIR" : "ABRIR  " + def.custo, pos + new Vector2(0, -70), () => OpenPack(id), new Vector2(180, 50));
        }

        void OpenPack(string id)
        {
            lastPull = Packs.Open(id);
            if (lastPull == null) lastPull = new List<OwnedCard>();
            Beep(lastPull.Count > 0 ? 520 : 160, 0.1f);
            ShowShop();
        }

        void ShowCollection()
        {
            screen = "collection";
            ClearWorld();
            ClearUi();
            Panel(root, new Color(0.03f, 0.07f, 0.12f, 0.96f));
            TopBar();
            Label(root, "ELENCO  ·  " + SaveGame.Current.cards.Length + " cartas", 30, new Vector2(0, 240), new Vector2(700, 44), FontStyle.Bold, Color.white);
            var i = 0;
            foreach (var card in SaveGame.Current.cards)
            {
                var col = i % 8;
                var row = i / 8;
                CardButton(root, card, Catalog.ById(card.playerId)?.posicao ?? "", new Vector2(-490 + col * 140, 120 - row * 150), new Vector2(110, 150), null);
                i++;
                if (i >= 16) break;
            }
            NavBar("elenco");
        }

        void ShowSettings()
        {
            screen = "settings";
            ClearUi();
            Panel(root, new Color(0.04f, 0.08f, 0.14f, 0.96f));
            TopBar();
            Label(root, "CONFIGURAÇÕES", 36, new Vector2(0, 210), new Vector2(700, 50), FontStyle.Bold, Color.white);
            Button(root, "QUALIDADE: " + SaveGame.Current.quality, new Vector2(0, 110), CycleQuality);
            Button(root, "FPS: " + SaveGame.Current.fps, new Vector2(0, 35), CycleFps);
            Button(root, "ESCALA DA INTERFACE: " + SaveGame.Current.uiScale.ToString("0.0"), new Vector2(0, -40), CycleScale);
            Button(root, "VOLUME: " + Mathf.RoundToInt(SaveGame.Current.volume * 100), new Vector2(0, -115), CycleVolume);
            NavBar("config");
        }

        void CycleQuality()
        {
            SaveGame.Current.quality = SaveGame.Current.quality == "Baixa" ? "Media" : SaveGame.Current.quality == "Media" ? "Alta" : "Baixa";
            ApplyQuality();
            SaveGame.Write();
            ShowSettings();
        }

        void CycleFps()
        {
            SaveGame.Current.fps = SaveGame.Current.fps == 30 ? 45 : SaveGame.Current.fps == 45 ? 60 : 30;
            Application.targetFrameRate = SaveGame.Current.fps;
            SaveGame.Write();
            ShowSettings();
        }

        void CycleScale()
        {
            SaveGame.Current.uiScale = SaveGame.Current.uiScale >= 1.3f ? 0.9f : SaveGame.Current.uiScale + 0.1f;
            uiScale = SaveGame.Current.uiScale;
            SaveGame.Write();
            ShowSettings();
        }

        void CycleVolume()
        {
            SaveGame.Current.volume = SaveGame.Current.volume >= 0.99f ? 0f : SaveGame.Current.volume + 0.25f;
            audioSource.volume = SaveGame.Current.volume;
            SaveGame.Write();
            ShowSettings();
        }

        void StartTraining()
        {
            screen = "treino";
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            ClearUi();
            ClearWorld();
            hiddenCameras = Camera.allCameras;
            foreach (var hidden in hiddenCameras) if (hidden != null) hidden.enabled = false;
            hiddenVolume = GameObject.Find("Global Volume");
            if (hiddenVolume != null) hiddenVolume.SetActive(false);
            var card = SaveGame.Card(SaveGame.Current.lineup[9]) ?? (SaveGame.Current.cards.Length > 0 ? SaveGame.Current.cards[0] : null);
            var info = Catalog.ById(card?.playerId) ?? BasePlayer(9, "ATA", true);
            training = new TrainingMatch(root, uiScale, info, EndTraining);
            training.Start();
        }

        void EndTraining()
        {
            if (training != null) training.Dispose();
            training = null;
            if (hiddenCameras != null)
            {
                foreach (var hidden in hiddenCameras) if (hidden != null) hidden.enabled = true;
                hiddenCameras = null;
            }
            if (hiddenVolume != null) hiddenVolume.SetActive(true);
            hiddenVolume = null;
            ShowHome();
        }

        void StartMatch()
        {
            screen = "match";
            Screen.orientation = ScreenOrientation.LandscapeLeft;
            Screen.autorotateToPortrait = false;
            ClearWorld();
            ClearUi();
            hiddenCameras = Camera.allCameras;
            foreach (var hidden in hiddenCameras) if (hidden != null) hidden.enabled = false;
            hiddenVolume = GameObject.Find("Global Volume");
            if (hiddenVolume != null) hiddenVolume.SetActive(false);
            matchPaused = false;
            matchOnline = false;
            matchStamina = 1f;
            matchAttackHud = true;
            cameraMode = 0;
            mentality = 0;
            BuildWorld();
            homeTag = TeamTag(true);
            awayTag = TeamTag(false);
            match = MatchSim.Create(LineupPlayers(true), LineupPlayers(false));
            match.mentality = mentality;
            for (var i = 0; i < 22; i++)
            {
                if (actors[i] != null && match.players[i]?.info != null)
                    actors[i].Tint(Catalog.ColorOf(match.players[i].info.cor));
            }
            BuildMatchHud();
            Beep(440, 0.12f);
        }

        PlayerDto[] LineupPlayers(bool home)
        {
            var list = new PlayerDto[11];
            var formation = Catalog.Formations[SaveGame.Current.formation];
            var mine = home ? null : LineupPlayers(true);
            for (var i = 0; i < 11; i++)
            {
                if (home)
                {
                    var card = SaveGame.Card(SaveGame.Current.lineup[i]);
                    var player = Catalog.ById(card?.playerId);
                    list[i] = player ?? BasePlayer(i, formation.positions[i], true);
                }
                else list[i] = OpponentPlayer(i, mine);
            }
            return list;
        }

        PlayerDto BasePlayer(int index, string pos, bool home)
        {
            return new PlayerDto
            {
                id = "base-" + index,
                nome = "Base " + (index + 1),
                posicao = pos,
                clube = home ? "Meu Clube" : "Rival",
                cor = home ? "#2477ce" : "#d74b46",
                overall = 52,
                ritmo = 52,
                chute = 52,
                passe = 52,
                drible = 52,
                defesa = 52,
                fisico = 52
            };
        }

        void BuildWorld()
        {
            ClearWorld();
            world = Stadium.Build(out cam);
            for (var i = 0; i < 22; i++) MakePlayer(i);
            var sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            sphere.name = "Ball";
            sphere.transform.SetParent(world.transform);
            sphere.transform.localScale = Vector3.one * 0.72f;
            var ballRenderer = sphere.GetComponent<Renderer>();
            if (ballRenderer != null) ballRenderer.sharedMaterial = Stadium.Unlit(Color.white);
            AddBallPatch(sphere.transform, new Vector3(0f, 0.42f, 0f));
            AddBallPatch(sphere.transform, new Vector3(0.38f, -0.12f, 0.22f));
            AddBallPatch(sphere.transform, new Vector3(-0.34f, -0.08f, -0.28f));
            ball = sphere.transform;
            ballRing = GameObject.CreatePrimitive(PrimitiveType.Cylinder).transform;
            ballRing.name = "BallMarker";
            ballRing.SetParent(world.transform, false);
            ballRing.localScale = new Vector3(1.85f, 0.03f, 1.85f);
            var ballRingRenderer = ballRing.GetComponent<Renderer>();
            if (ballRingRenderer != null) ballRingRenderer.sharedMaterial = Stadium.Material(new Color(1f, 0.92f, 0.25f));
            var ballRingCollider = ballRing.GetComponent<Collider>();
            if (ballRingCollider != null) Destroy(ballRingCollider);
            var ring = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            ring.name = "Marker";
            ring.transform.SetParent(world.transform);
            ring.transform.localScale = new Vector3(1.4f, 0.03f, 1.4f);
            var markerRenderer = ring.GetComponent<Renderer>();
            if (markerRenderer != null) markerRenderer.sharedMaterial = Stadium.Material(new Color(0.20f, 0.90f, 0.96f));
            marker = ring.transform;
        }

        void MakePlayer(int i)
        {
            var keeper = i % 11 == 0;
            var prefab = Resources.Load<GameObject>(keeper ? "Goalkeeper" : "Player");
            if (prefab != null)
            {
                var animated = Object.Instantiate(prefab, world.transform);
                animated.name = "P" + i;
                bodies[i] = animated.transform;
                actors[i] = animated.GetComponent<FutProActor>() ?? animated.AddComponent<FutProActor>();
                actors[i].goalkeeper = keeper;
                actors[i].Tint(Catalog.ColorOf(keeper ? "#d6a21d" : (i < 11 ? "#2477ce" : "#d74b46")));
                foreach (var skin in animated.GetComponentsInChildren<Renderer>())
                {
                    skin.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.On;
                    skin.receiveShadows = true;
                }
                shirts[i] = null;
                return;
            }
            var rootGo = new GameObject("P" + i);
            rootGo.transform.SetParent(world.transform);
            var torso = GameObject.CreatePrimitive(PrimitiveType.Cube);
            torso.transform.SetParent(rootGo.transform, false);
            torso.transform.localPosition = new Vector3(0f, 1.05f, 0f);
            torso.transform.localScale = new Vector3(0.55f, 0.7f, 0.32f);
            shirts[i] = torso.GetComponent<Renderer>();
            var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            head.transform.SetParent(rootGo.transform, false);
            head.transform.localPosition = new Vector3(0f, 1.58f, 0f);
            head.transform.localScale = Vector3.one * 0.32f;
            Paint(head, new Color(0.86f, 0.68f, 0.52f));
            var shorts = GameObject.CreatePrimitive(PrimitiveType.Cube);
            shorts.transform.SetParent(rootGo.transform, false);
            shorts.transform.localPosition = new Vector3(0f, 0.62f, 0f);
            shorts.transform.localScale = new Vector3(0.52f, 0.28f, 0.3f);
            Paint(shorts, new Color(0.08f, 0.1f, 0.16f));
            Leg(rootGo.transform, -0.14f);
            Leg(rootGo.transform, 0.14f);
            bodies[i] = rootGo.transform;
            actors[i] = null;
        }

        void Leg(Transform parent, float x)
        {
            var leg = GameObject.CreatePrimitive(PrimitiveType.Cube);
            leg.transform.SetParent(parent, false);
            leg.transform.localPosition = new Vector3(x, 0.28f, 0f);
            leg.transform.localScale = new Vector3(0.16f, 0.5f, 0.16f);
            Paint(leg, new Color(0.12f, 0.14f, 0.2f));
        }

        void Line(Vector3 pos, Vector3 scale)
        {
            var line = GameObject.CreatePrimitive(PrimitiveType.Cube);
            line.transform.SetParent(world.transform);
            line.transform.position = pos;
            line.transform.localScale = scale;
            Paint(line, Color.white);
        }

        void Goal(float x)
        {
            var postL = GameObject.CreatePrimitive(PrimitiveType.Cube);
            postL.transform.SetParent(world.transform);
            postL.transform.position = new Vector3(x, 1.22f, -3.66f);
            postL.transform.localScale = new Vector3(0.12f, 2.44f, 0.12f);
            Paint(postL, Color.white);
            var postR = GameObject.CreatePrimitive(PrimitiveType.Cube);
            postR.transform.SetParent(world.transform);
            postR.transform.position = new Vector3(x, 1.22f, 3.66f);
            postR.transform.localScale = new Vector3(0.12f, 2.44f, 0.12f);
            Paint(postR, Color.white);
            var bar = GameObject.CreatePrimitive(PrimitiveType.Cube);
            bar.transform.SetParent(world.transform);
            bar.transform.position = new Vector3(x, 2.44f, 0f);
            bar.transform.localScale = new Vector3(0.12f, 0.12f, 7.44f);
            Paint(bar, Color.white);
        }

        void Stand(float x, float z, Vector3 scale)
        {
            var stand = GameObject.CreatePrimitive(PrimitiveType.Cube);
            stand.transform.SetParent(world.transform);
            stand.transform.position = new Vector3(x, 3.2f, z);
            stand.transform.localScale = scale;
            Paint(stand, new Color(0.18f, 0.22f, 0.3f));
        }

        void BuildMatchHud()
        {
            joy = Vector2.zero;
            sprintHeld = false;
            pauseLayer = null;
            var bar = Panel(root, new Color(0.02f, 0.05f, 0.09f, 0.78f), new Vector2(-250, 323), new Vector2(520, 46));
            bar.name = "MatchTopBar";
            var score = Label(root, ScoreText(), 20, new Vector2(-250, 323), new Vector2(500, 40), FontStyle.Bold, Color.white);
            score.name = "Score";
            var banner = Label(root, "", 42, new Vector2(0, 120), new Vector2(700, 70), FontStyle.Bold, new Color(1f, 0.9f, 0.28f));
            banner.name = "MatchBanner";

            MentalityButton("DEF", new Vector2(-150, 268), -1);
            MentalityButton("EQU", new Vector2(0, 268), 0);
            MentalityButton("ATA", new Vector2(150, 268), 1);

            var cameraButton = MatchSprite("CameraMode", new Vector2(500, 323), new Vector2(58, 50), null, root);
            cameraButton.color = new Color(0.04f, 0.15f, 0.23f, 0.95f);
            cameraButton.gameObject.AddComponent<Button>().onClick.AddListener(CycleCamera);
            Label(root, "CAM", 16, new Vector2(500, 323), new Vector2(54, 40), FontStyle.Bold, Color.white);
            if (!matchOnline)
            {
                var pause = MatchSprite("Pause", new Vector2(575, 323), new Vector2(58, 50), null, root);
                pause.color = new Color(0.04f, 0.15f, 0.23f, 0.95f);
                pause.gameObject.AddComponent<Button>().onClick.AddListener(ToggleMatchPause);
                Label(root, "II", 24, new Vector2(575, 323), new Vector2(50, 40), FontStyle.Bold, Color.white);
            }

            var radar = Panel(root, new Color(0.02f, 0.08f, 0.06f, 0.72f), new Vector2(0, -268), new Vector2(148, 148));
            radar.name = "Radar";
            Panel(radar, new Color(0.12f, 0.38f, 0.20f, 0.92f), Vector2.zero, new Vector2(132, 132));
            Panel(radar, new Color(0.85f, 0.92f, 0.86f, 0.55f), Vector2.zero, new Vector2(2, 124));
            radarDots = new RectTransform[22];
            for (var i = 0; i < 22; i++)
            {
                var dot = Panel(radar, i < 11 ? new Color(0.25f, 0.72f, 1f) : new Color(0.95f, 0.95f, 0.95f), Vector2.zero, new Vector2(8, 8));
                radarDots[i] = dot;
            }
            radarBall = Panel(radar, new Color(1f, 0.86f, 0.2f), Vector2.zero, new Vector2(8, 8));

            matchNamePanel = Panel(root, new Color(0.015f, 0.05f, 0.09f, 0.82f), new Vector2(0, 80), new Vector2(280, 46));
            matchNamePanel.name = "PlayerNamePanel";
            var controlled = match != null ? match.players[match.control] : null;
            var playerName = controlled?.info?.nome;
            Label(matchNamePanel, string.IsNullOrWhiteSpace(playerName) ? "JOGADOR" : playerName.ToUpperInvariant(), 16, new Vector2(-42, 8), new Vector2(180, 28), FontStyle.Bold, Color.white).name = "ControlledName";
            var staminaBar = Panel(matchNamePanel, new Color(0.05f, 0.10f, 0.13f), new Vector2(0, -12), new Vector2(150, 12));
            matchStaminaFill = Panel(staminaBar, new Color(0.17f, 0.91f, 0.61f), Vector2.zero, new Vector2(146, 8));
            matchStaminaFill.anchorMin = matchStaminaFill.anchorMax = new Vector2(0f, 0.5f);
            matchStaminaFill.pivot = new Vector2(0f, 0.5f);
            matchStaminaFill.anchoredPosition = Vector2.zero;

            var joystickBase = MatchSprite("JoystickBase", new Vector2(-500f, -220f), new Vector2(192f, 192f) * uiScale, "Controls/joystick_base", root);
            joystickBase.raycastTarget = true;
            var knob = MatchSprite("JoystickKnob", Vector2.zero, new Vector2(74f, 74f) * uiScale, "Controls/joystick_pino", joystickBase.rectTransform);
            knob.raycastTarget = false;
            var joystick = joystickBase.gameObject.AddComponent<TrainingJoystick>();
            joystick.knob = knob.rectTransform;
            joystick.onMove = value => joy = value;

            MatchActionButton("PassButton", "Controls/botao_passe", new Vector2(380f, -245f), TipoBotao.Passe);
            MatchActionButton("ShootButton", "Controls/botao_chute", new Vector2(535f, -245f), TipoBotao.Chute);
            MatchActionButton("ThroughButton", "Controls/botao_enfiado", new Vector2(535f, -95f), TipoBotao.Enfiado);
            MatchActionButton("DribbleButton", "Controls/botao_drible", new Vector2(380f, -95f), TipoBotao.Drible);

            defendLayer = new GameObject("DefendButtons");
            defendLayer.transform.SetParent(root, false);
            var defendRect = defendLayer.AddComponent<RectTransform>();
            defendRect.anchorMin = defendRect.anchorMax = new Vector2(0.5f, 0.5f);
            defendRect.sizeDelta = Vector2.zero;
            ActionButton("CARRINHO", new Vector2(230, -250), () => MatchSim.Slide(match));
            ActionButton("TROCAR", new Vector2(230, -160), () => MatchSim.Switch(match));
            var pique = ActionButton("PIQUE", new Vector2(230, -70), null);
            var hold = pique.gameObject.AddComponent<HoldButton>();
            hold.onHold = value => sprintHeld = value;
            root.Find("CARRINHO")?.SetParent(defendLayer.transform, true);
            defendLayer.SetActive(false);
            StyleMatchHud();
        }

        void StyleMatchHud()
        {
            var bar = root.Find("MatchTopBar")?.GetComponent<Image>();
            if (bar != null)
            {
                bar.sprite = HomeChrome.BlueFrame();
                bar.type = Image.Type.Sliced;
                bar.color = new Color(0.04f, 0.1f, 0.22f, 0.94f);
            }
            var radar = root.Find("Radar")?.GetComponent<Image>();
            if (radar != null)
            {
                radar.sprite = HomeChrome.BlueFrame();
                radar.type = Image.Type.Sliced;
                radar.color = new Color(0.03f, 0.12f, 0.1f, 0.9f);
            }
        }

        Image MatchSprite(string name, Vector2 position, Vector2 size, string spritePath, Transform parent)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.sprite = Resources.Load<Sprite>(spritePath);
            image.preserveAspect = image.sprite != null;
            image.raycastTarget = true;
            var rect = image.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = position;
            rect.sizeDelta = size;
            return image;
        }

        void MatchActionButton(string name, string spritePath, Vector2 position, TipoBotao type)
        {
            var image = MatchSprite(name, position, new Vector2(132f, 132f) * uiScale, spritePath, root);
            var actionButton = image.gameObject.AddComponent<BotaoAcao>();
            actionButton.tipo = type;
            actionButton.AoComando += OnMatchCommand;
            if (type == TipoBotao.Drible) actionButton.AoCorrer += value => sprintHeld = value;
        }

        void OnMatchCommand(Comando command)
        {
            switch (command)
            {
                case Comando.PasseCurto:
                    Kick("passe_curto");
                    break;
                case Comando.PasseRasteiroForte:
                    Kick("passe_rasteiro");
                    break;
                case Comando.PassePorCima:
                    // Fase 7B: por cima a partir de area larga no terco final = cruzamento.
                    if (match != null && match.control >= 0 && match.control < 22)
                    {
                        var cp = match.players[match.control];
                        var wideFinal = Mathf.Abs(cp.z) > 11f &&
                            ((cp.team == 0 && cp.x > 24f) || (cp.team == 1 && cp.x < -24f));
                        Kick(wideFinal ? "cruzamento" : "passe_elevado");
                    }
                    else Kick("passe_elevado");
                    break;
                case Comando.PasseFatiado:
                    Kick("passe_longo");
                    break;
                case Comando.EnfiadoPorCima:
                case Comando.EnfiadoMeiaAlturaEsquerda:
                case Comando.EnfiadoMeiaAlturaDireita:
                    Kick("enfiada_alta");
                    break;
                case Comando.Enfiado:
                case Comando.EnfiadoRasteiroLongo:
                    Kick("enfiada");
                    break;
                case Comando.ChuteColocado:
                    Kick("chute_colocado");
                    break;
                case Comando.SuperChute:
                    Kick("super_chute");
                    break;
                case Comando.ChuteFolhaSeca:
                    Kick("chute_folha");
                    break;
                case Comando.Cavadinha:
                    Kick("cavadinha");
                    break;
                case Comando.ChuteNormal:
                    Kick("chute");
                    break;
                case Comando.DribleEsquerda:
                    Dribble("esquerda");
                    break;
                case Comando.DribleDireita:
                    Dribble("direita");
                    break;
                case Comando.DribleCima:
                    Dribble("frente");
                    break;
                case Comando.DribleBaixo:
                    Dribble("tras");
                    break;
                case Comando.DribleDuploToque:
                    Dribble("duplo");
                    break;
            }
        }

        void TickMatch()
        {
            if (match.phase == "intervalo")
            {
                if (root.Find("IntervalLabel") == null)
                {
                    ClearUi();
                    var interval = Label(root, "INTERVALO  " + match.homeGoals + " x " + match.awayGoals, 40, Vector2.zero, new Vector2(700, 60), FontStyle.Bold, Color.white);
                    interval.name = "IntervalLabel";
                    Button(root, "SEGUNDO TEMPO", new Vector2(0, -80), () => { MatchSim.StartSecondHalf(match); matchPaused = false; ClearUi(); BuildMatchHud(); });
                }
                return;
            }
            if (match.phase == "fim")
            {
                var result = match.homeGoals > match.awayGoals ? 300 : match.homeGoals == match.awayGoals ? 150 : 50;
                SaveGame.Current.coins += result;
                Progress.RecordMatch(match.homeGoals, match.awayGoals);
                SaveGame.Write();
                ClearUi();
                Label(root, "FIM  " + match.homeGoals + " x " + match.awayGoals + "   +" + result + " Fut Coins", 34, Vector2.zero, new Vector2(900, 60), FontStyle.Bold, Color.white);
                Button(root, "VOLTAR", new Vector2(0, -90), EndMatch);
                match.phase = "premiado";
                return;
            }
            if (match.phase == "premiado" || matchPaused) return;
            // Convert the stick from screen/UI axes into the camera's horizontal
            // world plane. This keeps up/down/left/right consistent as the
            // broadcast camera follows the controlled player.
            var stick = Vector2.ClampMagnitude(joy, 1f);
            var keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
            if (keyboard.sqrMagnitude > stick.sqrMagnitude)
                stick = Vector2.ClampMagnitude(keyboard, 1f);
            if (cam != null)
            {
                var forward = Vector3.ProjectOnPlane(cam.transform.forward, Vector3.up).normalized;
                var right = Vector3.ProjectOnPlane(cam.transform.right, Vector3.up).normalized;
                var worldInput = right * stick.x + forward * stick.y;
                match.inputX = worldInput.x;
                match.inputZ = worldInput.z;
            }
            else
            {
                match.inputX = stick.x;
                match.inputZ = stick.y;
            }
            match.sprint = sprintHeld && matchStamina > 0f;
            if (match.sprint) matchStamina = Mathf.Max(0f, matchStamina - Time.deltaTime * 0.075f);
            else matchStamina = Mathf.Min(1f, matchStamina + Time.deltaTime * 0.035f);
            MatchSim.Step(match, Time.deltaTime);
            for (var i = 0; i < 22; i++)
            {
                if (bodies[i] == null || match.players[i] == null) continue;
                var player = match.players[i];
                bodies[i].position = new Vector3(player.x, 0f, player.z);
                var lean = actors[i] == null && player.action == "carrinho" ? 70f : 0f;
                var facing = Quaternion.Euler(0f, player.dir * Mathf.Rad2Deg, lean);
                bodies[i].rotation = Quaternion.Slerp(bodies[i].rotation, facing, 1f - Mathf.Exp(-12f * Time.deltaTime));
                if (actors[i] != null) { actors[i].Match = match; actors[i].Apply(player, match.owner == i); }
                else if (shirts[i] != null) shirts[i].material.color = Catalog.ColorOf(player.info.cor);
            }
            if (ball != null) ball.position = new Vector3(match.ballX, Mathf.Max(0.36f, match.ballY), match.ballZ);
            if (ballRing != null) ballRing.position = new Vector3(match.ballX, 0.08f, match.ballZ);
            var controlled = match.players[match.control];
            marker.position = new Vector3(controlled.x, 0.17f, controlled.z);
            UpdateBroadcastCamera(controlled, Time.deltaTime);
            var score = root.Find("Score")?.GetComponent<Text>();
            if (score != null) score.text = ScoreText();
            var banner = root.Find("MatchBanner")?.GetComponent<Text>();
            if (banner != null)
            {
                var show = !string.IsNullOrEmpty(match.banner) && match.time <= match.bannerUntil;
                banner.gameObject.SetActive(show);
                if (show) banner.text = match.banner;
            }
            UpdateMatchHud(controlled);
        }

        string ScoreText()
        {
            var home = homeTag;
            var away = awayTag;
            var half = match != null && match.phase == "segundo" ? "2ºT" : "1ºT";
            var goalsHome = match == null ? 0 : match.homeGoals;
            var goalsAway = match == null ? 0 : match.awayGoals;
            var clock = match == null ? "00:00" : MatchClock(match.time);
            return home + "   " + goalsHome + " - " + goalsAway + "   " + away + "    " + clock + "   " + half;
        }

        string TeamTag(bool home)
        {
            var players = LineupPlayers(home);
            var club = players[0]?.clube;
            if (string.IsNullOrWhiteSpace(club)) return home ? "MEU" : "RIV";
            if (Catalog.Data?.clubs != null)
            {
                foreach (var item in Catalog.Data.clubs)
                    if (item != null && item.nome == club && !string.IsNullOrWhiteSpace(item.sigla)) return item.sigla.ToUpperInvariant();
            }
            var clean = club.Replace(" ", "");
            return clean.Length <= 3 ? clean.ToUpperInvariant() : clean.Substring(0, 3).ToUpperInvariant();
        }

        PlayerDto OpponentPlayer(int index, PlayerDto[] home)
        {
            var homeClub = home != null && home.Length > 0 ? home[0]?.clube : null;
            string club = null;
            if (Catalog.Data?.clubs != null)
            {
                foreach (var item in Catalog.Data.clubs)
                {
                    if (item == null || item.nome == homeClub) continue;
                    club = item.nome;
                    break;
                }
            }
            var picked = new List<PlayerDto>();
            if (Catalog.Data?.players != null)
            {
                foreach (var player in Catalog.Data.players)
                    if (player != null && (club == null ? player.clube != homeClub : player.clube == club)) picked.Add(player);
            }
            if (picked.Count == 0) return BasePlayer(index, "MEI", false);
            return picked[index % picked.Count];
        }

        void MentalityButton(string label, Vector2 position, int value)
        {
            var button = Button(root, label, position, () => SetMentality(value), new Vector2(110, 40));
            button.gameObject.name = "Mentality" + label;
        }

        void SetMentality(int value)
        {
            mentality = value;
            if (match != null) match.mentality = value;
        }

        void CycleCamera()
        {
            cameraMode = (cameraMode + 1) % 3;
        }

        Vector3 CameraOffset()
        {
            // Stable elevated sideline view; the button still offers two useful
            // broadcast framings without changing the input coordinate contract.
            if (cameraMode == 1) return new Vector3(-4f, 22f, 27f);
            if (cameraMode == 2) return new Vector3(-15f, 18f, 23f);
            return new Vector3(-10f, 20f, 26f);
        }

        void UpdateBroadcastCamera(MatchPlayer controlled, float deltaTime)
        {
            if (cam == null || match == null || deltaTime <= 0f) return;

            var playerPoint = new Vector3(controlled.x, 0.75f, controlled.z);
            var ballPoint = new Vector3(match.ballX, Mathf.Clamp(match.ballY, 0.35f, 5f), match.ballZ);
            var velocity = new Vector3(match.ballVx, match.ballVy, match.ballVz);
            var leadTime = Mathf.Clamp(velocity.magnitude * 0.045f, 0.15f, 0.65f);
            var predictedBall = ballPoint + velocity * leadTime;
            predictedBall.y = Mathf.Clamp(predictedBall.y, 0.45f, 3.5f);

            // Broadcast focus is the play corridor between controlled player and
            // ball, with a restrained look-ahead in the ball's travel direction.
            var focus = Vector3.Lerp(playerPoint, predictedBall, 0.62f);
            var horizontalTravel = new Vector3(velocity.x, 0f, velocity.z);
            if (horizontalTravel.sqrMagnitude > 0.4f)
                focus += horizontalTravel.normalized * Mathf.Clamp(horizontalTravel.magnitude * 0.28f, 0f, 5.5f);
            focus.x = Mathf.Clamp(focus.x, -43f, 43f);
            // Fase 5: Antecipação pela velocidade da bola + enquadramento esportivo dinâmico
            focus.x = Mathf.Clamp(focus.x + match.ballVx * 0.22f, -44f, 44f);
            focus.z = Mathf.Clamp(focus.z + match.ballVz * 0.16f, -27f, 27f);

            var desiredPosition = focus + CameraOffset();
            desiredPosition.x = Mathf.Clamp(desiredPosition.x, -55f, 55f);
            desiredPosition.z = Mathf.Clamp(desiredPosition.z, -42f, 42f);
            var lookPoint = focus + new Vector3(2.5f, 0.1f, -1.5f);

            if (!cameraInitialized)
            {
                cam.transform.position = desiredPosition;
                cameraLookPoint = lookPoint;
                cameraInitialized = true;
            }
            else
            {
                cam.transform.position = Vector3.SmoothDamp(cam.transform.position, desiredPosition, ref cameraVelocity, 0.32f, 95f, deltaTime);
                cameraLookPoint = Vector3.SmoothDamp(cameraLookPoint, lookPoint, ref cameraLookVelocity, 0.26f, 105f, deltaTime);
            }
            cam.transform.rotation = Quaternion.Slerp(cam.transform.rotation,
                Quaternion.LookRotation(cameraLookPoint - cam.transform.position, Vector3.up),
                1f - Mathf.Exp(-7.5f * deltaTime));
        }

        static string MatchClock(float time)
        {
            var total = Mathf.Clamp(Mathf.FloorToInt(time), 0, 180);
            return (total / 60).ToString("00") + ":" + (total % 60).ToString("00");
        }

        void UpdateMatchHud(MatchPlayer controlled)
        {
            if (matchNamePanel != null && cam != null && bodies[match.control] != null)
            {
                var viewport = cam.WorldToViewportPoint(bodies[match.control].position + Vector3.up * 2.2f);
                matchNamePanel.gameObject.SetActive(viewport.z > 0f);
                var canvas = root.rect;
                matchNamePanel.anchoredPosition = new Vector2((viewport.x - 0.5f) * canvas.width, (viewport.y - 0.5f) * canvas.height + 36f * uiScale);
                var nameLabel = matchNamePanel.Find("ControlledName")?.GetComponent<Text>();
                if (nameLabel != null && controlled.info != null) nameLabel.text = controlled.info.nome.ToUpperInvariant();
            }
            if (matchStaminaFill != null) matchStaminaFill.sizeDelta = new Vector2(146f * uiScale * matchStamina, 8f * uiScale);
            if (radarDots != null)
            {
                for (var i = 0; i < radarDots.Length; i++)
                {
                    if (radarDots[i] == null) continue;
                    var player = match.players[i];
                    radarDots[i].anchoredPosition = new Vector2(Mathf.Clamp(player.x / 52f, -1f, 1f) * 56f, Mathf.Clamp(player.z / 35f, -1f, 1f) * 56f);
                    radarDots[i].sizeDelta = i == match.control ? new Vector2(11f, 11f) : new Vector2(7f, 7f);
                }
            }
            if (radarBall != null) radarBall.anchoredPosition = new Vector2(Mathf.Clamp(match.ballX / 52f, -1f, 1f) * 56f, Mathf.Clamp(match.ballZ / 35f, -1f, 1f) * 56f);
            var attacking = match.owner < 0 || match.players[match.owner].team == 0;
            if (defendLayer != null && attacking == matchAttackHud)
            {
                matchAttackHud = attacking;
                defendLayer.SetActive(!attacking);
            }
        }

        void ToggleMatchPause()
        {
            if (matchOnline || match == null || match.phase == "intervalo" || match.phase == "fim" || match.phase == "premiado") return;
            matchPaused = !matchPaused;
            joy = Vector2.zero;
            sprintHeld = false;
            if (pauseLayer != null) Destroy(pauseLayer);
            pauseLayer = null;
            if (!matchPaused) return;
            pauseLayer = new GameObject("PauseOverlay");
            pauseLayer.transform.SetParent(root, false);
            var background = pauseLayer.AddComponent<Image>();
            background.color = new Color(0.01f, 0.03f, 0.07f, 0.78f);
            Stretch(background.rectTransform);
            Label(pauseLayer.transform, "PARTIDA PAUSADA", 34, new Vector2(0, 80), new Vector2(600, 60), FontStyle.Bold, Color.white);
            Button(pauseLayer.transform, "CONTINUAR", new Vector2(0, 5), ToggleMatchPause, new Vector2(260, 60));
            Button(pauseLayer.transform, "SAIR", new Vector2(0, -75), EndMatch, new Vector2(260, 54));
        }

        void Kick(string kind)
        {
            if (MatchSim.Kick(match, kind)) Beep(kind == "chute" ? 180 : 320, 0.08f);
        }

        void Dribble(string kind)
        {
            if (MatchSim.Dribble(match, kind)) Beep(260, 0.06f);
        }

        void EndMatch()
        {
            match = null;
            matchPaused = false;
            pauseLayer = null;
            ClearWorld();
            if (hiddenCameras != null)
            {
                foreach (var hidden in hiddenCameras) if (hidden != null) hidden.enabled = true;
                hiddenCameras = null;
            }
            if (hiddenVolume != null) hiddenVolume.SetActive(true);
            hiddenVolume = null;
            Resources.UnloadUnusedAssets();
            ShowHome();
        }

        void ClearWorld()
        {
            if (teamStage != null)
            {
                teamStage.Dispose();
                teamStage = null;
            }
            if (world != null) Destroy(world);
            world = null;
            cam = null;
            cameraInitialized = false;
            cameraVelocity = Vector3.zero;
            cameraLookVelocity = Vector3.zero;
            if (hiddenCameras != null)
            {
                foreach (var hidden in hiddenCameras) if (hidden != null) hidden.enabled = true;
                hiddenCameras = null;
            }
            if (hiddenVolume != null) hiddenVolume.SetActive(true);
            hiddenVolume = null;
        }

        void Beep(float freq, float duration)
        {
            if (SaveGame.Current.volume <= 0.01f) return;
            var samples = Mathf.CeilToInt(44100 * duration);
            var clip = AudioClip.Create("beep", samples, 1, 44100, false);
            var data = new float[samples];
            for (var i = 0; i < samples; i++) data[i] = Mathf.Sin(2f * Mathf.PI * freq * i / 44100f) * 0.2f * (1f - i / (float)samples);
            clip.SetData(data, 0);
            audioSource.PlayOneShot(clip, SaveGame.Current.volume);
        }

        void TopBar()
        {
            DrawCurrency(root, "fut-coin", SaveGame.Current.coins.ToString("N0"), new Vector2(-40, 320));
            DrawCurrency(root, "gema", SaveGame.Current.gems.ToString("N0"), new Vector2(120, 320));
            DrawCurrency(root, "fut-points", SaveGame.Current.footPoints.ToString("N0"), new Vector2(260, 320));
            Label(root, SaveGame.Current.cards.Length + " cartas", 16, new Vector2(430, 320), new Vector2(140, 28), FontStyle.Bold, Color.white);
        }

        void DrawTeamHeader()
        {
            Button(root, "<", new Vector2(-590, 320), ShowHome, new Vector2(52, 44));
            Label(root, "MEU TIME", 28, new Vector2(-470, 320), new Vector2(180, 40), FontStyle.Bold, Color.white);
            Label(root, SaveGame.Current.energy + "/" + SaveGame.Current.energyMax, 16, new Vector2(-300, 320), new Vector2(80, 28), FontStyle.Bold, new Color(1f, 0.86f, 0.25f));
            DrawCurrency(root, "fut-coin", SaveGame.Current.coins.ToString("N0"), new Vector2(-180, 320));
            DrawCurrency(root, "gema", SaveGame.Current.gems.ToString("N0"), new Vector2(-40, 320));
            DrawCurrency(root, "fut-points", SaveGame.Current.footPoints.ToString("N0"), new Vector2(90, 320));
            Button(root, "LOJA", new Vector2(230, 320), ShowShop, new Vector2(80, 40));
            Button(root, "MISSÕES", new Vector2(330, 320), () => { teamNotice = "As missões entram na próxima etapa."; DrawTeam(); }, new Vector2(110, 40));
            IconButton(root, "Menu/icon-inicio", new Vector2(450, 320), ShowHome, new Vector2(52, 40));
        }

        void DrawCurrency(Transform parent, string icon, string value, Vector2 pos)
        {
            var tex = Resources.Load<Texture2D>(icon);
            if (tex != null)
            {
                var image = Raw(icon, parent, tex);
                image.rectTransform.anchoredPosition = pos + new Vector2(-42, 0);
                image.rectTransform.sizeDelta = new Vector2(28, 28);
            }
            Label(parent, value, 16, pos + new Vector2(16, 0), new Vector2(80, 28), FontStyle.Bold, Color.white);
        }

        void DrawStartingTab()
        {
            var lineup = Squad.CurrentLineup;
            var formation = Squad.Formations[lineup.formation];
            var eval = Squad.Evaluate(lineup);
            DrawPitch();
            if (Squad.State.chemistryView) DrawChemistryLines(lineup, formation);
            var cardSize = new Vector2(56f, 82f);
            for (var i = 0; i < 11; i++)
            {
                var slot = i;
                var pos = PitchPos(formation, i);
                SquadCard(SaveGame.Card(lineup.slots[i]), formation.labels[i], formation.roles[i], pos, cardSize, () => TapSlot(slot));
            }
            for (var i = 0; i < 11; i++)
            {
                var pos = PitchPos(formation, i);
                Label(root, formation.labels[i] + " +0", 11, pos + new Vector2(0f, cardSize.y * uiScale * 0.5f + 12f), new Vector2(70f, 16f), FontStyle.Bold, new Color(0.62f, 1f, 0.48f));
            }
            if (teamPicker) DrawTeamPicker();
            else if (teamSlot >= 0 && !string.IsNullOrEmpty(lineup.slots[teamSlot]))
            {
                Button(root, "TROCAR", new Vector2(-200, -300), () => { teamPicker = true; DrawTeam(); }, new Vector2(140, 40));
                Button(root, "REMOVER", new Vector2(-40, -300), () => { Squad.ClearSlot(teamSlot); teamSlot = -1; DrawTeam(); }, new Vector2(140, 40));
            }
            DrawLineupPanel(eval, lineup);
        }

        void DrawPitch()
        {
            var tex = Resources.Load<Texture2D>("campo-meu-time");
            if (tex != null)
            {
                var image = Raw("pitch", root, tex);
                image.rectTransform.anchoredPosition = new Vector2(-90f, -36f);
                image.rectTransform.sizeDelta = new Vector2(780f, 450f);
                image.raycastTarget = false;
                return;
            }
            var pitch = Panel(root, new Color(0.16f, 0.48f, 0.22f, 0.96f), new Vector2(-90f, -30f), new Vector2(760f, 430f));
            pitch.GetComponent<Image>().raycastTarget = false;
        }

        void DrawChemistryLines(LineupSave lineup, SquadFormation formation)
        {
            for (var i = 0; i + 1 < formation.links.Length; i += 2)
            {
                var a = formation.links[i];
                var b = formation.links[i + 1];
                var score = Squad.LinkScore(lineup, a, b);
                var color = score >= 3 ? new Color(0.35f, 0.95f, 0.4f, 0.95f) : score == 2 ? new Color(0.95f, 0.82f, 0.25f, 0.9f) : score == 1 ? new Color(0.9f, 0.55f, 0.2f, 0.85f) : new Color(0.75f, 0.8f, 0.85f, 0.45f);
                DrawLine(PitchPos(formation, a), PitchPos(formation, b), color);
            }
        }

        void DrawLine(Vector2 a, Vector2 b, Color color)
        {
            var go = new GameObject("Link");
            go.transform.SetParent(root, false);
            var image = go.AddComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
            var rect = go.GetComponent<RectTransform>();
            var delta = b - a;
            rect.sizeDelta = new Vector2(delta.magnitude, 5f);
            rect.anchoredPosition = (a + b) * 0.5f;
            rect.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg);
        }

        static Vector2 PitchPos(SquadFormation formation, int i)
        {
            var fx = 0.1f + formation.xy[i * 2] / 100f * 0.8f;
            var t = 0.08f + formation.xy[i * 2 + 1] / 100f * 0.84f;
            const float pitchCx = -90f;
            const float pitchCy = -36f;
            const float pitchW = 780f;
            const float pitchH = 450f;
            var yN = 18f / 620f + (602f / 620f - 18f / 620f) * t;
            var left = 210f / 980f + (28f / 980f - 210f / 980f) * t;
            var right = 770f / 980f + (952f / 980f - 770f / 980f) * t;
            var xN = left + (right - left) * fx;
            return new Vector2(pitchCx + (xN - 0.5f) * pitchW, pitchCy + (0.5f - yN) * pitchH);
        }

        void TapSlot(int slot)
        {
            teamSlot = slot;
            if (string.IsNullOrEmpty(Squad.CurrentLineup.slots[slot])) teamPicker = true;
            DrawTeam();
        }

        int FindSlot(string uid)
        {
            var slots = Squad.CurrentLineup.slots;
            for (var i = 0; i < 11; i++) if (slots[i] == uid) return i;
            return -1;
        }

        void DrawTeamPicker()
        {
            Panel(root, new Color(0.03f, 0.07f, 0.12f, 0.94f), new Vector2(-80, -40), new Vector2(760, 280));
            Label(root, "Escolha a carta para " + Squad.Formations[Squad.CurrentLineup.formation].labels[teamSlot], 16, new Vector2(-80, 70), new Vector2(700, 24), FontStyle.Bold, Color.white);
            var i = 0;
            foreach (var card in SaveGame.Current.cards)
            {
                if (Squad.IsStarter(card.uid) && Squad.CurrentLineup.slots[teamSlot] != card.uid) continue;
                var uid = card.uid;
                SquadCard(card, Catalog.ById(card.playerId)?.posicao ?? "", null, new Vector2(-400 + (i % 7) * 100, 10 - (i / 7) * 110), new Vector2(84, 100), () => { Squad.AssignSlot(teamSlot, uid); teamPicker = false; teamSlot = -1; DrawTeam(); });
                i++;
                if (i >= 14) break;
            }
            Button(root, "FECHAR", new Vector2(-80, -160), () => { teamPicker = false; DrawTeam(); }, new Vector2(140, 36));
        }

        void DrawLineupPanel((int ovr, int chemistry, int filled) eval, LineupSave lineup)
        {
            Panel(root, new Color(0.04f, 0.1f, 0.2f, 0.94f), new Vector2(478, -18), new Vector2(236, 478));
            Label(root, "ESCALAÇÃO " + (Squad.State.atual + 1), 16, new Vector2(458, 188), new Vector2(160, 22), FontStyle.Bold, Color.white);
            Label(root, Squad.State.atual == Squad.State.ativo ? "ATIVA" : "RESERVA", 13, new Vector2(458, 166), new Vector2(160, 18), FontStyle.Bold, new Color(0.4f, 0.85f, 1f));
            BuildBadges(eval.ovr, eval.chemistry);
            Label(root, lineup.formation, 16, new Vector2(478, 30), new Vector2(210, 22), FontStyle.Bold, Color.white);
            Button(root, Squad.State.chemistryView ? "QUÍMICA: LIGADA" : "QUÍMICA: DESLIGADA", new Vector2(478, -10), () => { Squad.State.chemistryView = !Squad.State.chemistryView; SaveGame.Write(); DrawTeam(); }, new Vector2(206, 32));
            Button(root, "FORMAÇÕES", new Vector2(478, -48), () => { Squad.CycleFormation(); DrawTeam(); }, new Vector2(206, 32));
            Button(root, "MELHOR OVR", new Vector2(478, -86), () => { Squad.HighestOvr(); DrawTeam(); }, new Vector2(206, 32));
            Button(root, "DEFINIR ATIVA", new Vector2(478, -124), () => { Squad.SetActive(); teamNotice = "Escalação ativa salva."; DrawTeam(); }, new Vector2(206, 32));
            Button(root, "ESCALAÇÕES", new Vector2(478, -162), () => { Squad.State.atual = (Squad.State.atual + 1) % 3; SaveGame.Write(); DrawTeam(); }, new Vector2(206, 32));
            Button(root, Squad.State.fundo == "campo" ? "FUNDO: CAMPO" : "FUNDO: ESTÁDIO", new Vector2(478, -200), () => { Squad.State.fundo = Squad.State.fundo == "campo" ? "estadio" : "campo"; SaveGame.Write(); DrawTeam(); }, new Vector2(206, 32));
            Button(root, "<", new Vector2(408, -240), () => { Squad.State.atual = (Squad.State.atual + 2) % 3; SaveGame.Write(); DrawTeam(); }, new Vector2(50, 32));
            Button(root, ">", new Vector2(548, -240), () => { Squad.State.atual = (Squad.State.atual + 1) % 3; SaveGame.Write(); DrawTeam(); }, new Vector2(50, 32));
        }

        void BuildBadges(int ovr, int chemistry)
        {
            BadgeArt("ui/ovr-shield", new Vector2(434f, 96f), new Vector2(92f, 108f));
            BadgeArt("ui/chem-badge", new Vector2(528f, 96f), new Vector2(84f, 78f));
            Label(root, "OVR", 11, new Vector2(434, 122), new Vector2(70, 16), FontStyle.Bold, new Color(1f, 0.92f, 0.62f));
            targetOvr = ovr;
            if (shownOvr <= 0) shownOvr = ovr;
            ovrLabel = Label(root, shownOvr.ToString(), 26, new Vector2(434, 90), new Vector2(70, 34), FontStyle.Bold, Color.white);
            Label(root, chemistry.ToString(), 24, new Vector2(528, 96), new Vector2(64, 32), FontStyle.Bold, new Color(0.22f, 0.12f, 0.04f));
        }

        void BadgeArt(string resource, Vector2 pos, Vector2 size)
        {
            var tex = Resources.Load<Texture2D>(resource);
            if (tex == null) return;
            var image = Raw(resource, root, tex);
            image.rectTransform.anchoredPosition = pos;
            image.rectTransform.sizeDelta = size * uiScale;
            image.raycastTarget = false;
        }

        void MakeBadge(Vector3 pos, Color color)
        {
            var badge = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            badge.transform.SetParent(world.transform);
            badge.transform.position = pos;
            badge.transform.localScale = new Vector3(0.7f, 0.06f, 0.7f);
            badge.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            var renderer = badge.GetComponent<Renderer>();
            renderer.material.color = color;
        }

        void DrawPlayersTab()
        {
            Label(root, "CARTAS: " + SaveGame.Current.cards.Length, 18, new Vector2(-280, 200), new Vector2(200, 26), FontStyle.Bold, Color.white);
            Button(root, "ORDEM: " + Squad.State.sort.ToUpperInvariant(), new Vector2(-40, 200), CycleSort, new Vector2(180, 34));
            Button(root, "SETOR: " + Squad.State.filterSetor.ToUpperInvariant(), new Vector2(160, 200), CycleSetor, new Vector2(180, 34));
            Button(root, "CLUBE", new Vector2(340, 200), CycleClube, new Vector2(140, 34));
            var players = Squad.VisiblePlayers();
            for (var i = 0; i < players.Count && i < 15; i++)
            {
                var card = players[i];
                var uid = card.uid;
                SquadCard(card, Catalog.ById(card.playerId)?.posicao ?? "", null, new Vector2(-430 + (i % 5) * 130, 90 - (i / 5) * 130), new Vector2(100, 120), () => { Squad.ToggleLock(uid); teamNotice = Squad.IsLocked(uid) ? "Carta travada." : "Carta destravada."; DrawTeam(); });
            }
            Button(root, "FILTRAR", new Vector2(-430, -250), () => { teamNotice = "Use SETOR e CLUBE para filtrar."; DrawTeam(); }, new Vector2(160, 40));
            Button(root, "LIXEIRA", new Vector2(300, -250), () => { teamNotice = Squad.DiscardUnlocked(); DrawTeam(); }, new Vector2(140, 40));
            Button(root, "RESTAURAR", new Vector2(460, -250), () => { teamNotice = Squad.RestoreDiscarded(); DrawTeam(); }, new Vector2(150, 40));
            Label(root, "Toque numa carta para travar ou destravar. Titulares ficam travados.", 14, new Vector2(-40, -250), new Vector2(520, 24), FontStyle.Normal, Color.white);
        }

        void CycleSort()
        {
            Squad.State.sort = Squad.State.sort == "ovr" ? "nome" : Squad.State.sort == "nome" ? "posicao" : "ovr";
            SaveGame.Write();
            DrawTeam();
        }

        void CycleSetor()
        {
            Squad.State.filterSetor = Squad.State.filterSetor == "todos" ? "defesa" : Squad.State.filterSetor == "defesa" ? "meio" : Squad.State.filterSetor == "meio" ? "ataque" : "todos";
            SaveGame.Write();
            DrawTeam();
        }

        void CycleClube()
        {
            var clubs = Catalog.Data.clubs;
            if (Squad.State.filterClube == "todos") Squad.State.filterClube = clubs[0].id;
            else
            {
                var index = 0;
                for (var i = 0; i < clubs.Length; i++) if (clubs[i].id == Squad.State.filterClube) index = i;
                Squad.State.filterClube = index + 1 >= clubs.Length ? "todos" : clubs[index + 1].id;
            }
            SaveGame.Write();
            DrawTeam();
        }

        void DrawSkillsTab()
        {
            Label(root, "SKILL BOOSTS: " + Skills.All.Length, 18, new Vector2(-260, 200), new Vector2(260, 26), FontStyle.Bold, Color.white);
            Button(root, "FILTRO: " + Squad.State.filterSkill.ToUpperInvariant(), new Vector2(40, 200), CycleSkillFilter, new Vector2(200, 34));
            var shown = 0;
            foreach (var skill in Skills.All)
            {
                if (Squad.State.filterSkill != "todas" && skill.raridade != Squad.State.filterSkill) continue;
                if (shown >= 12) break;
                var id = skill.id;
                var progress = Skills.Progress(id);
                var pos = new Vector2(-430 + (shown % 6) * 120, 90 - (shown / 6) * 130);
                Button(root, skill.nome + "\nNv " + progress.nivel, pos, () => { selectedSkill = id; DrawTeam(); }, new Vector2(110, 70));
                shown++;
            }
            if (!string.IsNullOrEmpty(selectedSkill)) DrawSkillDetail();
        }

        void CycleSkillFilter()
        {
            Squad.State.filterSkill = Squad.State.filterSkill == "todas" ? "Comum" : Squad.State.filterSkill == "Comum" ? "Rara" : Squad.State.filterSkill == "Rara" ? "Épica" : Squad.State.filterSkill == "Épica" ? "Lendária" : Squad.State.filterSkill == "Lendária" ? "Domínio" : "todas";
            SaveGame.Write();
            DrawTeam();
        }

        void DrawSkillDetail()
        {
            var def = Skills.ById(selectedSkill);
            var progress = Skills.Progress(selectedSkill);
            Panel(root, new Color(0.04f, 0.1f, 0.18f, 0.95f), new Vector2(470, -20), new Vector2(250, 280));
            Label(root, def.nome, 16, new Vector2(470, 80), new Vector2(220, 24), FontStyle.Bold, Color.white);
            Label(root, def.raridade + "  ·  Nv " + progress.nivel + "  ·  XP " + progress.xp + "/" + Skills.XpNeed(progress.nivel), 13, new Vector2(470, 52), new Vector2(230, 22), FontStyle.Normal, Color.white);
            Label(root, "Treino: " + Skills.Cost(def.raridade) + " Foot Coins", 13, new Vector2(470, 28), new Vector2(220, 20), FontStyle.Normal, new Color(0.95f, 0.82f, 0.4f));
            Button(root, "TREINAR", new Vector2(470, -10), () => { teamNotice = Skills.Train(def.id); DrawTeam(); }, new Vector2(180, 34));
            Button(root, "COLOCAR NO JOGADOR", new Vector2(470, -52), () => { assignSkillUid = "pick"; DrawTeam(); }, new Vector2(200, 34));
            if (assignSkillUid == "pick")
            {
                var i = 0;
                foreach (var card in SaveGame.Current.cards)
                {
                    var uid = card.uid;
                    SquadCard(card, Catalog.ById(card.playerId)?.posicao ?? "", null, new Vector2(-400 + i * 90, -180), new Vector2(76, 96), () => { teamNotice = Skills.Assign(uid, def.id); assignSkillUid = null; DrawTeam(); });
                    i++;
                    if (i >= 8) break;
                }
            }
        }

        void SquadCard(OwnedCard card, string label, string role, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction click)
        {
            var player = Catalog.ById(card?.playerId);
            var ovr = player == null ? 0 : Squad.CardOvr(card, role, label);
            var go = new GameObject(player == null ? label : player.nome);
            go.transform.SetParent(root, false);
            var rect = go.AddComponent<RectTransform>();
            rect.anchoredPosition = pos;
            rect.sizeDelta = size * uiScale;
            var button = go.AddComponent<Button>();
            if (click != null) button.onClick.AddListener(click);
            if (player == null)
            {
                var empty = go.AddComponent<Image>();
                empty.color = new Color(0.08f, 0.14f, 0.22f, 0.92f);
                button.targetGraphic = empty;
                Label(go.transform, label, 14, Vector2.zero, size, FontStyle.Bold, Color.white);
                return;
            }
            var frame = CardArt.Frame(player.raridade);
            var image = go.AddComponent<RawImage>();
            image.texture = frame != null ? frame : Texture2D.whiteTexture;
            image.color = frame != null ? Color.white : Squad.CardColor(ovr);
            button.targetGraphic = image;
            PaintLiveCard(go.transform, card, player, string.IsNullOrEmpty(label) ? player.posicao : label);
        }

        void NavBar(string current)
        {
            Button(root, "INÍCIO", new Vector2(-480, -320), ShowHome, new Vector2(130, 44));
            Button(root, "TIME", new Vector2(-340, -320), ShowTeam, new Vector2(130, 44));
            Button(root, "ELENCO", new Vector2(-200, -320), ShowCollection, new Vector2(130, 44));
            Button(root, "MERCADO", new Vector2(-50, -320), ShowMarket, new Vector2(140, 44));
            Button(root, "LOJA", new Vector2(100, -320), ShowShop, new Vector2(130, 44));
            Button(root, "AJUSTES", new Vector2(240, -320), ShowSettings, new Vector2(130, 44));
            Button(root, "JOGAR", new Vector2(390, -320), StartMatch, new Vector2(130, 44));
        }

        void Backdrop(string resource)
        {
            var tex = Resources.Load<Texture2D>(resource) ?? Resources.Load<Texture2D>("Splash");
            var image = Raw("bg", root, tex);
            Stretch(image.rectTransform);
            image.color = Color.white;
        }

        void CardButton(Transform parent, OwnedCard card, string slot, Vector2 pos, Vector2 size, UnityEngine.Events.UnityAction click)
        {
            var player = Catalog.ById(card?.playerId);
            var go = new GameObject(player == null ? slot : player.nome);
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<RawImage>();
            image.texture = player == null ? Texture2D.whiteTexture : CardArt.Frame(player.raridade);
            image.color = player == null ? new Color(0.12f, 0.18f, 0.28f, 0.9f) : Color.white;
            var button = go.AddComponent<Button>();
            if (click != null) button.onClick.AddListener(click);
            var rect = go.GetComponent<RectTransform>();
            rect.anchoredPosition = pos;
            rect.sizeDelta = size * uiScale;
            if (player == null)
            {
                Label(go.transform, slot, 16, Vector2.zero, size, FontStyle.Bold, Color.white);
                return;
            }
            PaintLiveCard(go.transform, card, player, player.posicao);
        }

        void CardText(Transform parent, string text, int size, Vector2 pos, Vector2 dim, Color color)
        {
            var label = Label(parent, text, size, pos, dim, FontStyle.Bold, color);
            var outline = label.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(0.05f, 0.04f, 0.02f, 0.92f);
            outline.effectDistance = new Vector2(1.1f, -1.1f);
        }

        void IconButton(Transform parent, string resource, Vector2 pos, UnityEngine.Events.UnityAction click, Vector2 size)
        {
            var button = Button(parent, "", pos, click, size);
            var tex = Resources.Load<Texture2D>(resource);
            if (tex == null) return;
            var image = Raw(resource, button.transform, tex);
            image.rectTransform.sizeDelta = new Vector2(26f, 26f) * uiScale;
            image.raycastTarget = false;
        }

        RectTransform Panel(Transform parent, Color color, Vector2? pos = null, Vector2? size = null)
        {
            var go = new GameObject("Panel");
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.color = color;
            var rect = go.GetComponent<RectTransform>();
            if (pos == null) Stretch(rect);
            else { rect.anchoredPosition = pos.Value; rect.sizeDelta = size ?? new Vector2(200, 80); }
            return rect;
        }

        RawImage Raw(string name, Transform parent, Texture texture)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<RawImage>();
            image.texture = texture;
            return image;
        }

        Text Label(Transform parent, string text, int size, Vector2 pos, Vector2 dim, FontStyle style, Color color)
        {
            var go = new GameObject("Label");
            go.transform.SetParent(parent, false);
            var label = go.AddComponent<Text>();
            label.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf") ?? Resources.GetBuiltinResource<Font>("Arial.ttf");
            label.text = text;
            label.fontSize = Mathf.RoundToInt(size * uiScale);
            label.fontStyle = style;
            label.alignment = TextAnchor.MiddleCenter;
            label.color = color;
            label.horizontalOverflow = HorizontalWrapMode.Wrap;
            label.raycastTarget = false;
            var rect = label.rectTransform;
            rect.anchoredPosition = pos;
            rect.sizeDelta = dim * uiScale;
            return label;
        }

        Button Button(Transform parent, string text, Vector2 pos, UnityEngine.Events.UnityAction click, Vector2? size = null)
        {
            var go = new GameObject(text);
            go.transform.SetParent(parent, false);
            var image = go.AddComponent<Image>();
            image.color = new Color(0.1f, 0.22f, 0.38f, 0.95f);
            var button = go.AddComponent<Button>();
            if (click != null) button.onClick.AddListener(click);
            var rect = go.GetComponent<RectTransform>();
            rect.anchoredPosition = pos;
            rect.sizeDelta = (size ?? new Vector2(280, 64)) * uiScale;
            Label(go.transform, text, 20, Vector2.zero, rect.sizeDelta, FontStyle.Bold, Color.white);
            return button;
        }

        Button ActionButton(string text, Vector2 pos, UnityEngine.Events.UnityAction click)
        {
            return Button(root, text, pos, click, new Vector2(110, 70));
        }

        static void AddBallPatch(Transform ballTransform, Vector3 localPosition)
        {
            var patch = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            patch.name = "BallPatch";
            patch.transform.SetParent(ballTransform, false);
            patch.transform.localPosition = localPosition;
            patch.transform.localScale = Vector3.one * 0.38f;
            var renderer = patch.GetComponent<Renderer>();
            if (renderer != null) renderer.sharedMaterial = Stadium.Material(new Color(0.05f, 0.05f, 0.06f));
            var collider = patch.GetComponent<Collider>();
            if (collider != null) Destroy(collider);
        }

        static Material BallMaterial()
        {
            var texture = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            for (var y = 0; y < 64; y++)
            for (var x = 0; x < 64; x++)
            {
                var dx = (x - 32) / 32f;
                var dy = (y - 32) / 32f;
                var patch = dx * dx + dy * dy < 0.18f || (x > 8 && x < 20 && y > 40 && y < 54) || (x > 44 && x < 58 && y > 12 && y < 26);
                texture.SetPixel(x, y, patch ? new Color(0.08f, 0.08f, 0.1f) : Color.white);
            }
            texture.Apply();
            var material = Stadium.Material(Color.white);
            material = new Material(material);
            if (material.HasProperty("_BaseMap")) material.SetTexture("_BaseMap", texture);
            if (material.HasProperty("_MainTex")) material.SetTexture("_MainTex", texture);
            return material;
        }

        static void Paint(GameObject go, Color color)
        {
            var renderer = go.GetComponent<Renderer>();
            if (renderer != null) renderer.material.color = color;
        }

        static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }
    }

    public class JoystickPad : MonoBehaviour, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        public RectTransform stick;
        public System.Action<Vector2> onMove;
        [Range(0f, 0.2f)] public float deadZone = 0.08f;
        int activePointerId = int.MinValue;
        public void OnPointerDown(PointerEventData eventData) => OnDrag(eventData);
        public void OnDrag(PointerEventData eventData)
        {
            if (activePointerId == int.MinValue) activePointerId = eventData.pointerId;
            if (eventData.pointerId != activePointerId) return;
            RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)transform, eventData.position, eventData.pressEventCamera, out var local);
            var radius = ((RectTransform)transform).sizeDelta.x * 0.35f;
            var value = Vector2.ClampMagnitude(local / radius, 1f);
            if (value.magnitude < deadZone) value = Vector2.zero;
            if (stick != null) stick.anchoredPosition = value * radius;
            onMove?.Invoke(value);
        }
        public void OnPointerUp(PointerEventData eventData)
        {
            if (eventData.pointerId != activePointerId) return;
            activePointerId = int.MinValue;
            if (stick != null) stick.anchoredPosition = Vector2.zero;
            onMove?.Invoke(Vector2.zero);
        }
        void OnDisable()
        {
            activePointerId = int.MinValue;
            if (stick != null) stick.anchoredPosition = Vector2.zero;
            onMove?.Invoke(Vector2.zero);
        }
    }

    public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        public System.Action<bool> onHold;
        public void OnPointerDown(PointerEventData eventData) => onHold?.Invoke(true);
        public void OnPointerUp(PointerEventData eventData) => onHold?.Invoke(false);
    }
}
