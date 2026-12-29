using System;
using System.Collections.Generic;
using UnityEngine;

namespace FutPro
{
    [Serializable]
    public class LineupSave
    {
        public string formation = "3-4-1-2";
        public string[] slots = new string[11];
    }

    [Serializable]
    public class SquadSave
    {
        public int atual;
        public int ativo;
        public bool chemistryView = true;
        public string fundo = "estadio";
        public LineupSave[] lineups;
        public string[] locked = Array.Empty<string>();
        public OwnedCard[] discarded = Array.Empty<OwnedCard>();
        public SkillProgress[] skills;
        public PlayerSkill[] assigned = Array.Empty<PlayerSkill>();
        public string sort = "ovr";
        public string filterSetor = "todos";
        public string filterClube = "todos";
        public string filterSkill = "todas";
    }

    public class SquadFormation
    {
        public string name;
        public string[] labels;
        public string[] roles;
        public float[] xy;
        public int[] links;
    }

    public static class Squad
    {
        public static readonly string[] FormationNames = { "3-4-1-2", "4-4-2", "4-3-3" };

        public static readonly Dictionary<string, SquadFormation> Formations = new()
        {
            ["3-4-1-2"] = new SquadFormation
            {
                name = "3-4-1-2",
                labels = new[] { "GK", "CB", "CB", "CB", "LM", "CM", "CM", "RM", "CAM", "ST", "ST" },
                roles = new[] { "GOL", "ZAG", "ZAG", "ZAG", "LAT", "VOL", "VOL", "LAT", "MEI", "ATA", "ATA" },
                xy = new float[] { 50, 89, 25, 67, 50, 64, 75, 68, 11, 44, 36, 49, 64, 49, 89, 44, 50, 31, 30, 13, 70, 13 },
                links = new[] { 0, 1, 0, 2, 0, 3, 1, 2, 2, 3, 1, 4, 1, 5, 2, 5, 2, 6, 3, 6, 3, 7, 4, 5, 5, 8, 6, 8, 6, 7, 4, 9, 7, 10, 8, 9, 8, 10, 9, 10 }
            },
            ["4-4-2"] = new SquadFormation
            {
                name = "4-4-2",
                labels = new[] { "GK", "LB", "CB", "CB", "RB", "LM", "CM", "CM", "RM", "ST", "ST" },
                roles = new[] { "GOL", "LAT", "ZAG", "ZAG", "LAT", "MEI", "VOL", "MEI", "MEI", "ATA", "ATA" },
                xy = new float[] { 50, 88, 13, 66, 36, 69, 64, 69, 87, 66, 15, 41, 38, 45, 62, 45, 85, 41, 37, 15, 63, 15 },
                links = new[] { 0, 2, 0, 3, 1, 2, 2, 3, 3, 4, 1, 5, 2, 6, 3, 7, 4, 8, 5, 6, 6, 7, 7, 8, 5, 9, 6, 9, 7, 10, 8, 10, 9, 10 }
            },
            ["4-3-3"] = new SquadFormation
            {
                name = "4-3-3",
                labels = new[] { "GK", "LB", "CB", "CB", "RB", "CM", "CDM", "CM", "LW", "ST", "RW" },
                roles = new[] { "GOL", "LAT", "ZAG", "ZAG", "LAT", "MEI", "VOL", "MEI", "ATA", "ATA", "ATA" },
                xy = new float[] { 50, 88, 13, 66, 36, 69, 64, 69, 87, 66, 27, 43, 50, 47, 73, 43, 17, 18, 50, 13, 83, 18 },
                links = new[] { 0, 2, 0, 3, 1, 2, 2, 3, 3, 4, 1, 5, 2, 6, 3, 6, 4, 7, 5, 6, 6, 7, 5, 8, 7, 10, 5, 9, 7, 9, 8, 9, 9, 10 }
            }
        };

        public static SquadSave State
        {
            get
            {
                Ensure();
                return SaveGame.Current.squad;
            }
        }

        public static LineupSave CurrentLineup => State.lineups[State.atual];

        public static void Ensure()
        {
            var save = SaveGame.Current;
            if (save.squad == null) save.squad = new SquadSave();
            var squad = save.squad;
            if (squad.lineups == null || squad.lineups.Length != 3)
            {
                squad.lineups = new[] { NewLineup("3-4-1-2"), NewLineup("4-4-2"), NewLineup("4-3-3") };
                if (save.lineup != null)
                {
                    squad.lineups[0].formation = FormationNamesContains(save.formation) ? save.formation : "3-4-1-2";
                    for (var i = 0; i < 11; i++) squad.lineups[0].slots[i] = save.lineup[i];
                }
            }
            for (var i = 0; i < 3; i++)
            {
                if (squad.lineups[i] == null) squad.lineups[i] = NewLineup(FormationNames[i]);
                if (squad.lineups[i].slots == null || squad.lineups[i].slots.Length != 11) squad.lineups[i].slots = new string[11];
                if (!Formations.ContainsKey(squad.lineups[i].formation)) squad.lineups[i].formation = FormationNames[i];
            }
            if (squad.locked == null) squad.locked = Array.Empty<string>();
            if (squad.discarded == null) squad.discarded = Array.Empty<OwnedCard>();
            if (squad.assigned == null) squad.assigned = Array.Empty<PlayerSkill>();
            if (squad.skills == null || squad.skills.Length != Skills.All.Length)
            {
                var skills = new SkillProgress[Skills.All.Length];
                for (var i = 0; i < Skills.All.Length; i++)
                {
                    SkillProgress old = null;
                    if (squad.skills != null)
                        foreach (var item in squad.skills) if (item.id == Skills.All[i].id) old = item;
                    skills[i] = old ?? new SkillProgress { id = Skills.All[i].id, nivel = 1 };
                }
                squad.skills = skills;
            }
            squad.atual = Mathf.Clamp(squad.atual, 0, 2);
            squad.ativo = Mathf.Clamp(squad.ativo, 0, 2);
            if (string.IsNullOrEmpty(squad.fundo)) squad.fundo = "estadio";
            SyncActive();
        }

        public static bool Fits(PlayerDto player, string role, string label)
        {
            if (player == null) return false;
            if (player.posicao == role) return true;
            if ((label == "LM" || label == "RM") && (player.posicao == "LAT" || player.posicao == "MEI")) return true;
            if ((label == "CM" || label == "CDM") && (player.posicao == "VOL" || player.posicao == "MEI")) return true;
            if (label == "CAM" && player.posicao == "MEI") return true;
            return false;
        }

        public static int CardOvr(OwnedCard card, string role = null, string label = null)
        {
            var player = Catalog.ById(card?.playerId);
            if (player == null) return 0;
            var ovr = player.overall + TeamRules.RankBonus(card.rank) + Skills.Bonus(card);
            if (!string.IsNullOrEmpty(role) && !Fits(player, role, label)) ovr -= 8;
            return Math.Max(1, ovr);
        }

        public static (int ovr, int chemistry, int filled) Evaluate(LineupSave lineup)
        {
            var formation = Formations[lineup.formation];
            var sum = 0;
            var filled = 0;
            for (var i = 0; i < 11; i++)
            {
                var card = SaveGame.Card(lineup.slots[i]);
                if (card == null) continue;
                filled++;
                sum += CardOvr(card, formation.roles[i], formation.labels[i]);
            }
            var points = 0;
            var pairs = formation.links.Length / 2;
            for (var i = 0; i + 1 < formation.links.Length; i += 2)
                points += LinkScore(lineup, formation.links[i], formation.links[i + 1]);
            var chemistry = pairs == 0 ? 0 : Mathf.Clamp(Mathf.RoundToInt(points / (pairs * 3f) * 120f), 0, 120);
            var ovr = filled == 0 ? 0 : Mathf.CeilToInt(sum / (float)filled);
            return (ovr, chemistry, filled);
        }

        public static int LinkScore(LineupSave lineup, int a, int b)
        {
            var pa = Catalog.ById(SaveGame.Card(lineup.slots[a])?.playerId);
            var pb = Catalog.ById(SaveGame.Card(lineup.slots[b])?.playerId);
            if (pa == null || pb == null) return 0;
            var score = 0;
            if (pa.clubeId == pb.clubeId) score += 2;
            if (pa.liga == pb.liga) score += 1;
            if (pa.pais == pb.pais) score += 1;
            return Math.Min(3, score);
        }

        public static Color CardColor(int ovr)
        {
            if (ovr >= 90) return new Color(0.42f, 0.16f, 0.62f);
            if (ovr >= 85) return new Color(0.62f, 0.12f, 0.14f);
            if (ovr == 84) return new Color(0.08f, 0.08f, 0.1f);
            if (ovr == 83) return new Color(0.1f, 0.42f, 0.22f);
            return new Color(0.62f, 0.46f, 0.12f);
        }

        public static bool IsLocked(string uid)
        {
            if (string.IsNullOrEmpty(uid)) return false;
            if (IsStarter(uid)) return true;
            foreach (var id in State.locked) if (id == uid) return true;
            return false;
        }

        public static bool IsStarter(string uid)
        {
            foreach (var lineup in State.lineups)
                foreach (var slot in lineup.slots)
                    if (slot == uid) return true;
            return false;
        }

        public static void ToggleLock(string uid)
        {
            if (IsStarter(uid)) return;
            var list = new List<string>(State.locked);
            if (list.Contains(uid)) list.Remove(uid);
            else list.Add(uid);
            State.locked = list.ToArray();
            SaveGame.Write();
        }

        public static void AssignSlot(int slot, string uid)
        {
            var lineup = CurrentLineup;
            for (var i = 0; i < 11; i++) if (lineup.slots[i] == uid) lineup.slots[i] = null;
            lineup.slots[slot] = uid;
            SyncActive();
            SaveGame.Write();
        }

        public static void ClearSlot(int slot)
        {
            CurrentLineup.slots[slot] = null;
            SyncActive();
            SaveGame.Write();
        }

        public static void FillEmptySlots()
        {
            var lineup = CurrentLineup;
            var formation = Formations[lineup.formation];
            var used = new HashSet<string>();
            for (var i = 0; i < 11; i++)
                if (!string.IsNullOrEmpty(lineup.slots[i])) used.Add(lineup.slots[i]);
            for (var i = 0; i < 11; i++)
            {
                if (!string.IsNullOrEmpty(lineup.slots[i])) continue;
                OwnedCard best = null;
                var bestScore = -1;
                foreach (var card in SaveGame.Current.cards)
                {
                    if (used.Contains(card.uid)) continue;
                    var score = CardOvr(card, formation.roles[i], formation.labels[i]);
                    if (score > bestScore) { bestScore = score; best = card; }
                }
                if (best == null) break;
                lineup.slots[i] = best.uid;
                used.Add(best.uid);
            }
            SyncActive();
            SaveGame.Write();
        }

        public static void HighestOvr()
        {
            var lineup = CurrentLineup;
            var formation = Formations[lineup.formation];
            var used = new HashSet<string>();
            for (var i = 0; i < 11; i++)
            {
                OwnedCard best = null;
                var bestScore = -1;
                foreach (var card in SaveGame.Current.cards)
                {
                    if (used.Contains(card.uid)) continue;
                    var score = CardOvr(card, formation.roles[i], formation.labels[i]);
                    if (score > bestScore) { bestScore = score; best = card; }
                }
                lineup.slots[i] = best?.uid;
                if (best != null) used.Add(best.uid);
            }
            SyncActive();
            SaveGame.Write();
        }

        public static void SetActive()
        {
            State.ativo = State.atual;
            SyncActive();
            SaveGame.Write();
        }

        public static void CycleFormation()
        {
            var lineup = CurrentLineup;
            var index = Array.IndexOf(FormationNames, lineup.formation);
            lineup.formation = FormationNames[(index + 1) % FormationNames.Length];
            SyncActive();
            SaveGame.Write();
        }

        public static string DiscardUnlocked()
        {
            var keep = new List<OwnedCard>();
            var discarded = new List<OwnedCard>(State.discarded);
            var count = 0;
            foreach (var card in SaveGame.Current.cards)
            {
                if (IsLocked(card.uid)) keep.Add(card);
                else { discarded.Add(card); count++; }
            }
            SaveGame.Current.cards = keep.ToArray();
            State.discarded = discarded.ToArray();
            SaveGame.Write();
            return count == 0 ? "Nenhuma carta destravada para descartar." : count + " carta(s) foram para a lixeira.";
        }

        public static string RestoreDiscarded()
        {
            if (State.discarded.Length == 0) return "A lixeira está vazia.";
            var cards = new List<OwnedCard>(SaveGame.Current.cards);
            cards.AddRange(State.discarded);
            var restored = State.discarded.Length;
            SaveGame.Current.cards = cards.ToArray();
            State.discarded = Array.Empty<OwnedCard>();
            SaveGame.Write();
            return restored + " carta(s) voltaram ao elenco.";
        }

        public static List<OwnedCard> VisiblePlayers()
        {
            var list = new List<OwnedCard>(SaveGame.Current.cards);
            list.RemoveAll(card =>
            {
                var player = Catalog.ById(card.playerId);
                if (player == null) return true;
                if (State.filterSetor != "todos" && Sector(player.posicao) != State.filterSetor) return true;
                if (State.filterClube != "todos" && player.clubeId != State.filterClube) return true;
                return false;
            });
            list.Sort((a, b) =>
            {
                var pa = Catalog.ById(a.playerId);
                var pb = Catalog.ById(b.playerId);
                if (State.sort == "nome") return string.Compare(pa.nome, pb.nome, StringComparison.OrdinalIgnoreCase);
                if (State.sort == "posicao") return string.Compare(pa.posicao, pb.posicao, StringComparison.OrdinalIgnoreCase);
                return CardOvr(b).CompareTo(CardOvr(a));
            });
            return list;
        }

        public static string Sector(string pos) => pos switch
        {
            "GOL" or "ZAG" or "LAT" => "defesa",
            "VOL" or "MEI" => "meio",
            "ATA" => "ataque",
            _ => "outra"
        };

        static void SyncActive()
        {
            var active = SaveGame.Current.squad.lineups[SaveGame.Current.squad.ativo];
            SaveGame.Current.formation = active.formation;
            SaveGame.Current.lineup = (string[])active.slots.Clone();
        }

        static LineupSave NewLineup(string formation) => new LineupSave { formation = formation, slots = new string[11] };

        static bool FormationNamesContains(string name)
        {
            foreach (var item in FormationNames) if (item == name) return true;
            return false;
        }
    }
}
