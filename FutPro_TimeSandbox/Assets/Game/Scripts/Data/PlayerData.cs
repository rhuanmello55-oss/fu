using System;

namespace FootballLegends.Data
{
    public enum CardRarity
    {
        Bronze,
        Prata,
        OuroComum,
        OuroRaro,
        Elite,
        Lendario,
        IdoloComum,
        IdoloRaro
    }

    [Serializable]
    public class PlayerAttributes
    {
        public int ritmo;
        public int chute;
        public int passe;
        public int drible;
        public int defesa;
        public int fisico;
    }

    [Serializable]
    public class PlayerData
    {
        public string id;
        public string nome;
        public string posicao;
        public string clubeId;
        public int overall;
        public CardRarity raridade;
        public PlayerAttributes atributos = new PlayerAttributes();
        public int valorBase;
    }

    [Serializable]
    public class PlayerProfileData
    {
        public string playerName = "Lenda";
        public string clubName = "Football Legends FC";
        public int level = 1;
        public int xp = 0;
        public int teamOvr = 75;
        public int coins = 1000;
        public int footPoints = 250;
        public int energy = 30;
        public int maxEnergy = 30;
    }
}
