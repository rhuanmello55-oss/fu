using System;
using System.Collections.Generic;
using UnityEngine;

namespace FutPro
{
    [Serializable]
    public class MarketListing
    {
        public string id;
        public string playerId;
        public string seller;
        public string sellerName;
        public string cardUid;
        public int startPrice;
        public int currentBid;
        public int buyNow;
        public int minPrice;
        public string bidder;
        public long expiresAt;
        public string status;
        public int earnings;
        public int lockedBid;
    }

    [Serializable]
    public class MarketSave
    {
        public MarketListing[] listings = Array.Empty<MarketListing>();
        public long nextRefresh;
        public int seq;
    }

    public static class Market
    {
        public const float Tax = 0.10f;
        public const int ListingSeconds = 3600;
        public const int RefreshSeconds = 300;
        public const int BrowseCount = 12;
        static bool buying;

        public static MarketSave State
        {
            get
            {
                if (SaveGame.Current.market == null) SaveGame.Current.market = new MarketSave();
                if (SaveGame.Current.market.listings == null) SaveGame.Current.market.listings = Array.Empty<MarketListing>();
                return SaveGame.Current.market;
            }
        }

        public static long Now => DateTimeOffset.UtcNow.ToUnixTimeSeconds();

        public static void Ensure()
        {
            Catalog.Load();
            Settle();
            if (State.nextRefresh <= Now || CountActiveBots() < 4) RefreshBots();
        }

        public static int ValueOf(PlayerDto player)
        {
            if (player == null) return 0;
            return Mathf.Max(50, Mathf.RoundToInt(player.overall * player.overall * 1.6f * Multiplier(player.raridade)));
        }

        public static int TaxOf(int price) => Mathf.RoundToInt(price * Tax);
        public static int NetOf(int price) => price - TaxOf(price);

        public static int NextBid(MarketListing listing)
        {
            if (listing == null) return 0;
            if (listing.currentBid <= 0) return listing.startPrice;
            var step = Mathf.Max(50, Mathf.RoundToInt(listing.currentBid * 0.05f));
            return listing.currentBid + step;
        }

        public static List<MarketListing> Browse()
        {
            Ensure();
            var list = new List<MarketListing>();
            foreach (var listing in State.listings)
                if (listing.status == "ativo" && listing.seller == "bot") list.Add(listing);
            return list;
        }

        public static List<MarketListing> Mine()
        {
            Ensure();
            var list = new List<MarketListing>();
            foreach (var listing in State.listings)
                if (listing.seller == "jogador") list.Add(listing);
            return list;
        }

        public static List<MarketListing> MyBids()
        {
            Ensure();
            var list = new List<MarketListing>();
            foreach (var listing in State.listings)
                if (listing.bidder == "jogador" && listing.status == "ativo") list.Add(listing);
            return list;
        }

        public static MarketListing ById(string id)
        {
            if (string.IsNullOrEmpty(id)) return null;
            foreach (var listing in State.listings) if (listing.id == id) return listing;
            return null;
        }

        public static string Bid(string listingId)
        {
            Ensure();
            var listing = ById(listingId);
            if (listing == null || listing.status != "ativo") return "Este anúncio já encerrou.";
            if (listing.seller == "jogador") return "Você não pode dar lance na própria carta.";
            var amount = NextBid(listing);
            if (amount >= listing.buyNow) return "O próximo lance já alcança a compra imediata.";
            var due = listing.bidder == "jogador" ? amount - listing.lockedBid : amount;
            if (SaveGame.Current.coins < due) return "Moedas insuficientes para este lance.";
            SaveGame.Current.coins -= due;
            listing.currentBid = amount;
            listing.bidder = "jogador";
            listing.lockedBid = amount;
            SaveGame.Write();
            return "Lance de " + amount + " registrado.";
        }

        public static string BuyNow(string listingId)
        {
            if (buying) return "Compra em andamento.";
            buying = true;
            try
            {
                Ensure();
                var listing = ById(listingId);
                if (listing == null || listing.status != "ativo") return "Este anúncio já encerrou.";
                if (listing.seller == "jogador") return "Você não pode comprar a própria carta.";
                if (listing.bidder == "jogador" && listing.status == "vendido") return "Esta carta já foi comprada.";
                var refund = listing.bidder == "jogador" ? listing.lockedBid : 0;
                var due = listing.buyNow - refund;
                if (SaveGame.Current.coins < due) return "Moedas insuficientes para comprar agora.";
                SaveGame.Current.coins -= due;
                listing.lockedBid = 0;
                listing.currentBid = listing.buyNow;
                listing.bidder = "jogador";
                CompleteSale(listing, "jogador");
                Progress.RecordDeal("compra", listing.playerId, listing.buyNow);
                SaveGame.Write();
                return "Carta comprada por " + listing.buyNow + ".";
            }
            finally
            {
                buying = false;
            }
        }

        public static string ListCard(string uid) => ListCard(uid, 0);

        public static string ListCard(string uid, int price)
        {
            Ensure();
            var card = SaveGame.Card(uid);
            var player = Catalog.ById(card?.playerId);
            if (card == null || player == null) return "Carta não encontrada.";
            if (player.exclusivo) return "A carta exclusiva da campanha não entra no mercado.";
            foreach (var listing in State.listings)
                if (listing.status == "ativo" && listing.cardUid == uid) return "Esta carta já está anunciada.";
            var value = ValueOf(player);
            var listingNew = NewListing(player, "jogador", "Você", card.uid, value);
            if (price > 0)
            {
                var min = Mathf.Max(50, Mathf.RoundToInt(value * 0.5f));
                var max = Mathf.Max(min + 50, Mathf.RoundToInt(value * 2.5f));
                if (price < min || price > max) return "Preço fora da faixa " + min + " a " + max + ".";
                listingNew.startPrice = price;
                listingNew.buyNow = price;
                listingNew.minPrice = min;
            }
            SaveGame.RemoveCard(uid);
            AddListing(listingNew);
            SaveGame.Write();
            return player.nome + " foi anunciado.";
        }

        public static List<MarketListing> Query(string nome, string posicao, int ovrMin, string pais, string liga, int precoMin, int precoMax, bool maiorPreco)
        {
            Ensure();
            var list = new List<MarketListing>();
            foreach (var listing in State.listings)
            {
                if (listing.status != "ativo" || listing.seller != "bot") continue;
                var player = Catalog.ById(listing.playerId);
                if (player == null) continue;
                if (!string.IsNullOrEmpty(nome) && (player.nome == null || player.nome.IndexOf(nome, StringComparison.OrdinalIgnoreCase) < 0)) continue;
                if (!string.IsNullOrEmpty(posicao) && player.posicao != posicao) continue;
                if (ovrMin > 0 && player.overall < ovrMin) continue;
                if (!string.IsNullOrEmpty(pais) && player.pais != pais) continue;
                if (!string.IsNullOrEmpty(liga) && player.liga != liga) continue;
                if (precoMin > 0 && listing.buyNow < precoMin) continue;
                if (precoMax > 0 && listing.buyNow > precoMax) continue;
                list.Add(listing);
            }
            list.Sort((a, b) => maiorPreco ? b.buyNow.CompareTo(a.buyNow) : a.buyNow.CompareTo(b.buyNow));
            return list;
        }

        public static string Cancel(string listingId)
        {
            Ensure();
            var listing = ById(listingId);
            if (listing == null || listing.seller != "jogador" || listing.status != "ativo") return "Anúncio indisponível.";
            if (!string.IsNullOrEmpty(listing.bidder)) return "Há um lance neste anúncio. Espere o fim do tempo.";
            listing.status = "cancelado";
            SaveGame.AddCard(listing.playerId);
            SaveGame.Write();
            return "Anúncio cancelado. A carta voltou ao elenco.";
        }

        public static string Trade(string listingId, string offerUid)
        {
            Ensure();
            var listing = ById(listingId);
            var offer = SaveGame.Card(offerUid);
            var offered = Catalog.ById(offer?.playerId);
            var wanted = Catalog.ById(listing?.playerId);
            if (listing == null || listing.status != "ativo" || listing.seller != "bot") return "Troca indisponível.";
            if (offer == null || offered == null) return "Escolha uma carta sua para oferecer.";
            if (offered.exclusivo) return "A carta exclusiva não pode ser trocada.";
            if (ValueOf(offered) < Mathf.RoundToInt(ValueOf(wanted) * 0.85f))
                return "O clube recusou: a carta oferecida vale menos de 85% do alvo.";
            if (listing.bidder == "jogador" && listing.lockedBid > 0)
            {
                SaveGame.Current.coins += listing.lockedBid;
                listing.lockedBid = 0;
            }
            SaveGame.RemoveCard(offerUid);
            listing.bidder = "jogador";
            listing.currentBid = listing.buyNow;
            CompleteSale(listing, "jogador");
            SaveGame.Write();
            return "Troca aceita: " + offered.nome + " por " + wanted.nome + ".";
        }

        public static void RefreshBots()
        {
            var keep = new List<MarketListing>();
            foreach (var listing in State.listings)
            {
                if (listing.seller == "jogador" || listing.status == "ativo" && listing.bidder == "jogador")
                    keep.Add(listing);
            }
            var used = new HashSet<string>();
            foreach (var listing in keep) used.Add(listing.playerId);
            var pool = new List<PlayerDto>();
            foreach (var player in Catalog.Data.players)
                if (!player.exclusivo && !used.Contains(player.id)) pool.Add(player);
            for (var i = 0; i < BrowseCount && pool.Count > 0; i++)
            {
                var index = UnityEngine.Random.Range(0, pool.Count);
                var player = pool[index];
                pool.RemoveAt(index);
                keep.Add(NewListing(player, "bot", player.clube, null, ValueOf(player)));
            }
            State.listings = keep.ToArray();
            State.nextRefresh = Now + RefreshSeconds;
            SaveGame.Write();
        }

        public static void Settle()
        {
            var changed = false;
            foreach (var listing in State.listings)
            {
                if (listing.status != "ativo") continue;
                if (listing.seller == "jogador" && string.IsNullOrEmpty(listing.bidder) && listing.expiresAt - Now < ListingSeconds / 2)
                {
                    if (UnityEngine.Random.value < 0.35f)
                    {
                        var bid = NextBid(listing);
                        if (bid < listing.buyNow)
                        {
                            listing.currentBid = bid;
                            listing.bidder = "bot";
                            changed = true;
                        }
                    }
                }
                if (listing.expiresAt > Now) continue;
                if (listing.bidder == "jogador") CompleteSale(listing, "jogador");
                else if (listing.seller == "jogador" && listing.bidder == "bot")
                {
                    listing.status = "vendido";
                    listing.earnings = NetOf(listing.currentBid);
                    SaveGame.Current.coins += listing.earnings;
                    Progress.RecordDeal("venda", listing.playerId, listing.earnings);
                }
                else if (listing.seller == "jogador")
                {
                    listing.status = "expirado";
                    SaveGame.AddCard(listing.playerId);
                }
                else listing.status = "expirado";
                changed = true;
            }
            if (changed) SaveGame.Write();
        }

        static void CompleteSale(MarketListing listing, string buyer)
        {
            listing.status = "vendido";
            if (buyer == "jogador")
            {
                SaveGame.AddCard(listing.playerId);
                listing.lockedBid = 0;
            }
        }

        static MarketListing NewListing(PlayerDto player, string seller, string sellerName, string cardUid, int value)
        {
            State.seq++;
            var start = Mathf.Max(50, Mathf.RoundToInt(value * 0.8f));
            var buy = Mathf.Max(start + 50, Mathf.RoundToInt(value * 1.25f));
            return new MarketListing
            {
                id = "anuncio-" + State.seq,
                playerId = player.id,
                seller = seller,
                sellerName = sellerName,
                cardUid = cardUid,
                startPrice = start,
                currentBid = 0,
                buyNow = buy,
                minPrice = start,
                bidder = "",
                expiresAt = Now + ListingSeconds,
                status = "ativo"
            };
        }

        static void AddListing(MarketListing listing)
        {
            var next = new MarketListing[State.listings.Length + 1];
            Array.Copy(State.listings, next, State.listings.Length);
            next[State.listings.Length] = listing;
            State.listings = next;
        }

        static int CountActiveBots()
        {
            var n = 0;
            foreach (var listing in State.listings)
                if (listing.status == "ativo" && listing.seller == "bot") n++;
            return n;
        }

        static float Multiplier(string raridade) => raridade switch
        {
            "prata" => 1.25f,
            "ouro-comum" => 1.6f,
            "ouro-raro" => 2.2f,
            "elite" => 3.4f,
            "lendario" => 5f,
            "idolo-comum" => 4.5f,
            "idolo-raro" => 7f,
            _ => 1f
        };
    }
}
