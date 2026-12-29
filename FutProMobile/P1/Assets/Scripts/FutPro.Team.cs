using System;

namespace FutPro
{
    public static class TeamRules
    {
        public const int ChemistryCap = 120;
        public const int PlayerChemistryCap = 11;

        static string Family(string pos) => pos switch
        {
            "GOL" => "gol",
            "ZAG" or "LAT" => "defesa",
            "VOL" or "MEI" => "meio",
            "ATA" => "ataque",
            _ => "outra"
        };

        public static int Penalty(PlayerDto player, string slot)
        {
            if (player == null || player.posicao == slot) return 0;
            return Family(player.posicao) == Family(slot) ? 2 : 5;
        }

        public static int EffectiveOverall(PlayerDto player, OwnedCard card, string slot)
        {
            if (player == null) return 0;
            var rank = card == null ? 0 : RankBonus(card.rank);
            return Math.Max(1, player.overall + rank + Skills.Bonus(card) - Penalty(player, slot));
        }

        public static int RankBonus(int rank) => rank switch { 1 => 1, 2 => 2, 3 => 3, 4 => 5, >= 5 => 7, _ => 0 };

        public static (int teamOvr, int chemistry, int filled) Evaluate(string formationName, string[] lineup)
        {
            var formation = Catalog.Formations[formationName];
            var bases = 0;
            var filled = 0;
            for (var i = 0; i < 11; i++)
            {
                var card = SaveGame.Card(lineup[i]);
                var player = Catalog.ById(card?.playerId);
                if (player == null) continue;
                filled++;
                bases += (int)Math.Ceiling(EffectiveOverall(player, card, formation.positions[i]) - 1e-9);
            }
            var chemistry = 0;
            for (var i = 0; i + 1 < formation.links.Length; i += 2)
            {
                var a = LinkScore(lineup, formation.links[i], formation.links[i + 1]);
                chemistry += Math.Min(PlayerChemistryCap, a);
            }
            chemistry = Math.Min(ChemistryCap, chemistry);
            var teamOvr = filled == 0 ? 0 : (int)Math.Ceiling(bases / (double)filled - 1e-9);
            return (teamOvr, chemistry, filled);
        }

        static int LinkScore(string[] lineup, int a, int b)
        {
            var ca = SaveGame.Card(lineup[a]);
            var cb = SaveGame.Card(lineup[b]);
            var pa = Catalog.ById(ca?.playerId);
            var pb = Catalog.ById(cb?.playerId);
            if (pa == null || pb == null) return 0;
            var score = 0;
            if (pa.pais == pb.pais) score += 2;
            if (pa.clubeId == pb.clubeId) score += 4;
            if (pa.liga == pb.liga) score += 2;
            return score;
        }
    }
}
