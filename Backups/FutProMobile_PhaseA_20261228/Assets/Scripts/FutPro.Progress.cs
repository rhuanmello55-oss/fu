using System;
using UnityEngine;

namespace FutPro
{
    [Serializable]
    public class MarketDeal
    {
        public string kind;
        public string playerId;
        public string playerName;
        public int price;
        public long at;
    }

    public static class Progress
    {
        public static int XpToNext(int level) => 80 + Mathf.Max(1, level) * 40;

        public static void EnsureDay()
        {
            var today = DateTime.UtcNow.ToString("yyyy-MM-dd");
            if (SaveGame.Current.eventDay == today) return;
            SaveGame.Current.eventDay = today;
            SaveGame.Current.eventWins = 0;
            SaveGame.Current.eventClaimed = false;
            SaveGame.Current.eventPlays = 0;
            SaveGame.Current.eventPlayClaimed = false;
        }

        public static void AddXp(int amount)
        {
            if (amount <= 0) return;
            SaveGame.Current.xp += amount;
            while (SaveGame.Current.xp >= XpToNext(SaveGame.Current.level))
            {
                SaveGame.Current.xp -= XpToNext(SaveGame.Current.level);
                SaveGame.Current.level++;
            }
        }

        public static void RecordMatch(int home, int away)
        {
            EnsureDay();
            SaveGame.Current.eventPlays++;
            if (home > away)
            {
                SaveGame.Current.wins++;
                SaveGame.Current.eventWins++;
                AddXp(40);
            }
            else if (home == away)
            {
                SaveGame.Current.draws++;
                AddXp(20);
            }
            else
            {
                SaveGame.Current.losses++;
                AddXp(10);
            }
        }

        public static string DivisionName()
        {
            var points = SaveGame.Current.wins * 3 + SaveGame.Current.draws;
            if (points >= 30) return "Elite";
            if (points >= 18) return "Ouro";
            if (points >= 9) return "Prata";
            return "Bronze";
        }

        public static int DivisionPoints() => SaveGame.Current.wins * 3 + SaveGame.Current.draws;

        public static string ClaimEvent()
        {
            EnsureDay();
            if (SaveGame.Current.eventClaimed) return "A recompensa de hoje já foi resgatada.";
            if (SaveGame.Current.eventWins < 1) return "Vença 1 partida para liberar a recompensa.";
            SaveGame.Current.eventClaimed = true;
            SaveGame.Current.coins += 250;
            AddXp(25);
            SaveGame.Write();
            return "Recompensa resgatada: 250 Fut Coins.";
        }

        public static string ClaimPlayEvent()
        {
            EnsureDay();
            if (SaveGame.Current.eventPlayClaimed) return "A recompensa da noite já foi resgatada.";
            if (SaveGame.Current.eventPlays < 1) return "Jogue 1 partida para liberar a recompensa.";
            SaveGame.Current.eventPlayClaimed = true;
            SaveGame.Current.coins += 100;
            AddXp(15);
            SaveGame.Write();
            return "Recompensa resgatada: 100 Fut Coins.";
        }

        public static void RecordDeal(string kind, string playerId, int price)
        {
            var player = Catalog.ById(playerId);
            var deal = new MarketDeal
            {
                kind = kind,
                playerId = playerId,
                playerName = player != null ? player.nome : playerId,
                price = price,
                at = Market.Now
            };
            var current = SaveGame.Current.history ?? Array.Empty<MarketDeal>();
            var next = new MarketDeal[Mathf.Min(40, current.Length + 1)];
            next[0] = deal;
            var copy = Mathf.Min(current.Length, next.Length - 1);
            if (copy > 0) Array.Copy(current, 0, next, 1, copy);
            SaveGame.Current.history = next;
        }
    }
}
