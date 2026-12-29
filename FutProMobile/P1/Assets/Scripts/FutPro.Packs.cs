using System;
using System.Collections.Generic;
using UnityEngine;

namespace FutPro
{
    public class PackDef
    {
        public string id;
        public string nome;
        public int custo;
        public int qtd;
        public string[] raridades;
        public float[] chances;
    }

    public static class Packs
    {
        public static readonly PackDef[] All =
        {
            new PackDef
            {
                id = "bronze", nome = "Pacote Bronze", custo = 500, qtd = 3,
                raridades = new[] { "bronze", "prata", "ouro-comum", "ouro-raro", "elite", "lendario", "idolo-comum", "idolo-raro" },
                chances = new[] { 58f, 25f, 10f, 5f, 1.3f, 0.4f, 0.2f, 0.1f }
            },
            new PackDef
            {
                id = "prata", nome = "Pacote Prata", custo = 1500, qtd = 4,
                raridades = new[] { "bronze", "prata", "ouro-comum", "ouro-raro", "elite", "lendario", "idolo-comum", "idolo-raro" },
                chances = new[] { 22f, 38f, 20f, 12f, 5f, 1.8f, 0.9f, 0.3f }
            },
            new PackDef
            {
                id = "ouro", nome = "Pacote Ouro", custo = 4000, qtd = 5,
                raridades = new[] { "bronze", "prata", "ouro-comum", "ouro-raro", "elite", "lendario", "idolo-comum", "idolo-raro" },
                chances = new[] { 0f, 14f, 30f, 28f, 16f, 6.5f, 4f, 1.5f }
            }
        };

        public static PackDef ById(string id)
        {
            foreach (var pack in All) if (pack.id == id) return pack;
            return null;
        }

        public static int Count(string id)
        {
            if (id == "bronze") return SaveGame.Current.packsBronze;
            if (id == "prata") return SaveGame.Current.packsPrata;
            return SaveGame.Current.packsOuro;
        }

        public static List<OwnedCard> Open(string id)
        {
            var def = ById(id);
            if (def == null) return null;
            if (Count(id) > 0) Add(id, -1);
            else if (SaveGame.Current.coins >= def.custo) SaveGame.Current.coins -= def.custo;
            else return null;

            var pulled = new List<OwnedCard>();
            for (var i = 0; i < def.qtd; i++)
            {
                var player = Draw(def);
                if (player == null) continue;
                pulled.Add(SaveGame.AddCard(player.id));
            }
            SaveGame.Write();
            return pulled;
        }

        static void Add(string id, int delta)
        {
            if (id == "bronze") SaveGame.Current.packsBronze = Math.Max(0, SaveGame.Current.packsBronze + delta);
            else if (id == "prata") SaveGame.Current.packsPrata = Math.Max(0, SaveGame.Current.packsPrata + delta);
            else SaveGame.Current.packsOuro = Math.Max(0, SaveGame.Current.packsOuro + delta);
        }

        static PlayerDto Draw(PackDef def)
        {
            var rarity = Roll(def);
            var pool = new List<PlayerDto>();
            foreach (var player in Catalog.Data.players)
            {
                if (player.exclusivo) continue;
                if (player.raridade == rarity) pool.Add(player);
            }
            if (pool.Count == 0)
            {
                foreach (var player in Catalog.Data.players)
                    if (!player.exclusivo) pool.Add(player);
            }
            return pool.Count == 0 ? null : pool[UnityEngine.Random.Range(0, pool.Count)];
        }

        static string Roll(PackDef def)
        {
            var rest = UnityEngine.Random.value * 100f;
            var last = def.raridades[0];
            for (var i = 0; i < def.raridades.Length; i++)
            {
                if (def.chances[i] <= 0f) continue;
                last = def.raridades[i];
                rest -= def.chances[i];
                if (rest < 0f) return last;
            }
            return last;
        }
    }
}
