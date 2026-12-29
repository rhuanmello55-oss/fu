using System;
using System.Collections.Generic;
using UnityEngine;

namespace FutPro
{
    [Serializable]
    public class PlayerDto
    {
        public string id;
        public string nome;
        public string posicao;
        public string clubeId;
        public string clube;
        public string cor;
        public string pais;
        public string liga;
        public int overall;
        public string raridade;
        public int ritmo;
        public int chute;
        public int passe;
        public int drible;
        public int defesa;
        public int fisico;
        public bool exclusivo;
    }

    [Serializable]
    public class ClubDto
    {
        public string id;
        public string nome;
        public string sigla;
        public string cor;
        public string liga;
    }

    [Serializable]
    public class FormationDto
    {
        public string name;
        public string[] positions;
        public float[] xy;
        public int[] links;
    }

    [Serializable]
    public class GamePack
    {
        public string exclusivo;
        public PlayerDto[] players;
        public ClubDto[] clubs;
        public FormationDto[] formations;
    }

    public static class Catalog
    {
        public static GamePack Data { get; private set; }
        public static readonly Dictionary<string, PlayerDto> Players = new();
        public static readonly Dictionary<string, FormationDto> Formations = new();

        public static void Load()
        {
            if (Data != null) return;
            var asset = Resources.Load<TextAsset>("game-data");
            var json = asset != null
                ? asset.text
                : System.IO.File.ReadAllText(System.IO.Path.Combine(Application.streamingAssetsPath, "game-data.json"));
            Data = JsonUtility.FromJson<GamePack>(json);
            Players.Clear();
            Formations.Clear();
            foreach (var player in Data.players) Players[player.id] = player;
            foreach (var formation in Data.formations) Formations[formation.name] = formation;
            if (!Formations.ContainsKey("3-4-1-2"))
            {
                Formations["3-4-1-2"] = new FormationDto
                {
                    name = "3-4-1-2",
                    positions = new[] { "GOL", "ZAG", "ZAG", "ZAG", "LAT", "VOL", "VOL", "LAT", "MEI", "ATA", "ATA" },
                    xy = new float[] { 50, 89, 25, 67, 50, 64, 75, 68, 11, 44, 36, 49, 64, 49, 89, 44, 50, 31, 30, 13, 70, 13 },
                    links = new[] { 0, 1, 0, 2, 0, 3, 1, 2, 2, 3, 1, 4, 1, 5, 2, 5, 2, 6, 3, 6, 3, 7, 4, 5, 5, 8, 6, 8, 6, 7, 4, 9, 7, 10, 8, 9, 8, 10, 9, 10 }
                };
            }
        }

        public static PlayerDto ById(string id) => id != null && Players.TryGetValue(id, out var player) ? player : null;

        public static Color ColorOf(string html)
        {
            return ColorUtility.TryParseHtmlString(html, out var color) ? color : new Color(0.14f, 0.27f, 0.55f);
        }

        public static string FrameOf(string raridade)
        {
            return raridade switch
            {
                "prata" => "cartas/prata",
                "ouro-comum" => "cartas/ouro",
                "ouro-raro" => "cartas/ouro-raro",
                "elite" => "cartas/elite",
                "lendario" => "cartas/lendario",
                "idolo-comum" => "cartas/idolo-comum",
                "idolo-raro" => "cartas/idolo-lendario",
                _ => "cartas/bronze"
            };
        }
    }
}
