using System;
using System.Collections.Generic;
using UnityEngine;

namespace FutPro
{
    [Serializable]
    public class OwnedCard
    {
        public string uid;
        public string playerId;
        public int rank;
        public int treino;
    }

    [Serializable]
    public class SaveFile
    {
        public int coins = 1000;
        public string formation = "4-3-3";
        public string quality = "Media";
        public int fps = 60;
        public float uiScale = 1f;
        public float volume = 0.75f;
        public int packsBronze = 2;
        public int packsPrata;
        public int packsOuro;
        public int seq = 3;
        public OwnedCard[] cards = Array.Empty<OwnedCard>();
        public string[] lineup = new string[11];
        public MarketSave market;
        public int gems;
        public int footPoints;
        public int energy = 10;
        public int energyMax = 10;
        public int level = 1;
        public int xp;
        public int wins;
        public int draws;
        public int losses;
        public int eventWins;
        public bool eventClaimed;
        public int eventPlays;
        public bool eventPlayClaimed;
        public string eventDay = "";
        public MarketDeal[] history = System.Array.Empty<MarketDeal>();
        public SquadSave squad;
    }

    public static class SaveGame
    {
        public static SaveFile Current { get; private set; }
        static string Path => System.IO.Path.Combine(Application.persistentDataPath, "fut-pro-mobile-save.json");

        public static void Load()
        {
            Catalog.Load();
            if (System.IO.File.Exists(Path))
            {
                try { Current = JsonUtility.FromJson<SaveFile>(System.IO.File.ReadAllText(Path)); }
                catch { Current = null; }
            }
            if (Current == null || Current.cards == null || Current.cards.Length == 0) Current = Starter();
            if (Current.lineup == null || Current.lineup.Length != 11) Current.lineup = new string[11];
            if (string.IsNullOrEmpty(Current.formation) || !Catalog.Formations.ContainsKey(Current.formation)) Current.formation = "4-3-3";
            if (Current.seq < Current.cards.Length) Current.seq = Current.cards.Length;
            if (Current.market == null) Current.market = new MarketSave();
            if (Current.energyMax <= 0) { Current.energyMax = 10; Current.energy = 10; }
            if (Current.level <= 0) Current.level = 1;
            if (Current.history == null) Current.history = System.Array.Empty<MarketDeal>();
            Squad.Ensure();
            Progress.EnsureDay();
        }

        static SaveFile Starter()
        {
            var save = new SaveFile();
            var ids = new[] { "rafael-tavares", "caio-monteiro", "joao-pedro" };
            var cards = new List<OwnedCard>();
            for (var i = 0; i < ids.Length; i++)
            {
                if (!Catalog.Players.ContainsKey(ids[i])) continue;
                cards.Add(new OwnedCard { uid = "carta-" + (i + 1), playerId = ids[i] });
            }
            save.cards = cards.ToArray();
            save.seq = cards.Count;
            save.market = new MarketSave();
            return save;
        }

        public static void Write()
        {
            System.IO.File.WriteAllText(Path, JsonUtility.ToJson(Current));
        }

        public static OwnedCard Card(string uid)
        {
            if (string.IsNullOrEmpty(uid) || Current?.cards == null) return null;
            foreach (var card in Current.cards) if (card.uid == uid) return card;
            return null;
        }

        public static OwnedCard AddCard(string playerId)
        {
            Current.seq++;
            var card = new OwnedCard
            {
                uid = playerId + "-" + Current.seq + "-" + UnityEngine.Random.Range(1000, 9999),
                playerId = playerId
            };
            var next = new OwnedCard[Current.cards.Length + 1];
            Array.Copy(Current.cards, next, Current.cards.Length);
            next[Current.cards.Length] = card;
            Current.cards = next;
            return card;
        }

        public static bool RemoveCard(string uid)
        {
            if (string.IsNullOrEmpty(uid) || Current?.cards == null) return false;
            var keep = new List<OwnedCard>();
            var found = false;
            foreach (var card in Current.cards)
            {
                if (card.uid == uid) { found = true; continue; }
                keep.Add(card);
            }
            if (!found) return false;
            Current.cards = keep.ToArray();
            if (Current.lineup != null)
            {
                for (var i = 0; i < Current.lineup.Length; i++)
                    if (Current.lineup[i] == uid) Current.lineup[i] = null;
            }
            return true;
        }
    }
}
