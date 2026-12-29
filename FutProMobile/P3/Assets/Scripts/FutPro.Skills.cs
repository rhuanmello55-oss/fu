using System;
using UnityEngine;

namespace FutPro
{
    [Serializable]
    public class SkillProgress
    {
        public string id;
        public int nivel = 1;
        public int xp;
    }

    [Serializable]
    public class PlayerSkill
    {
        public string uid;
        public string skillId;
    }

    public class SkillDef
    {
        public string id;
        public string nome;
        public string raridade;
        public string setor;
        public bool goleiro;
    }

    public static class Skills
    {
        public static readonly SkillDef[] All =
        {
            S("dominio", "Domínio", "Domínio", "ataque"),
            S("ataque", "Ataque", "Lendária", "ataque"),
            S("capitao", "Capitão", "Lendária", "meio"),
            S("contra", "Contra-ataque", "Épica", "ataque"),
            S("segurar", "Segurar", "Épica", "meio"),
            S("numero1", "Número 1", "Lendária", "goleiro", true),
            S("segundo", "Segundo atacante", "Rara", "ataque"),
            S("controle", "Controle de bola", "Rara", "meio"),
            S("finalizar", "Finalização", "Épica", "ataque"),
            S("interceptar", "Interceptação", "Rara", "defesa"),
            S("marcar", "Marcação", "Rara", "defesa"),
            S("reflexo", "Reflexo", "Épica", "goleiro", true),
            S("lancar", "Lançamento", "Comum", "meio"),
            S("cruzar", "Cruzamento", "Comum", "ataque"),
            S("cabecear", "Cabeceio", "Comum", "ataque"),
            S("driblar", "Drible curto", "Rara", "ataque"),
            S("passe", "Passe firme", "Comum", "meio"),
            S("visao", "Visão de jogo", "Rara", "meio"),
            S("pressao", "Pressão alta", "Rara", "meio"),
            S("cobertura", "Cobertura", "Comum", "defesa"),
            S("desarme", "Desarme limpo", "Rara", "defesa"),
            S("saida", "Saída de bola", "Comum", "goleiro", true),
            S("umcontra", "Um contra um", "Rara", "goleiro", true),
            S("penalti", "Pênalti", "Épica", "goleiro", true),
            S("lider", "Liderança", "Épica", "meio"),
            S("ritmo", "Arranque", "Comum", "ataque"),
            S("folego", "Fôlego", "Comum", "meio"),
            S("forca", "Força no corpo", "Comum", "defesa"),
            S("chute", "Chute colocado", "Rara", "ataque"),
            S("voleio", "Voleio", "Épica", "ataque"),
            S("falta", "Falta ensaiada", "Rara", "meio"),
            S("escanteio", "Escanteio", "Comum", "meio"),
            S("linha", "Linha alta", "Rara", "defesa"),
            S("zaga", "Zaga firme", "Épica", "defesa"),
            S("lateral", "Apoio pelas laterais", "Comum", "defesa"),
            S("volante", "Primeiro volante", "Rara", "meio"),
            S("meia", "Meia armador", "Épica", "meio"),
            S("ponta", "Ponta veloz", "Rara", "ataque"),
            S("paredao", "Paredão", "Lendária", "goleiro", true)
        };

        public static SkillDef ById(string id)
        {
            foreach (var skill in All) if (skill.id == id) return skill;
            return null;
        }

        public static int Cost(string raridade) => raridade switch
        {
            "Rara" => 200,
            "Épica" => 400,
            "Lendária" => 800,
            "Domínio" => 1200,
            _ => 100
        };

        public static int XpNeed(int nivel) => 5 + nivel * 10;

        public static SkillProgress Progress(string id)
        {
            Squad.Ensure();
            foreach (var item in SaveGame.Current.squad.skills)
                if (item.id == id) return item;
            return null;
        }

        public static int Bonus(OwnedCard card)
        {
            if (card == null || SaveGame.Current?.squad?.assigned == null) return 0;
            foreach (var link in SaveGame.Current.squad.assigned)
            {
                if (link.uid != card.uid) continue;
                var progress = Progress(link.skillId);
                return progress == null ? 0 : progress.nivel;
            }
            return 0;
        }

        public static string Assigned(string uid)
        {
            Squad.Ensure();
            foreach (var link in SaveGame.Current.squad.assigned)
                if (link.uid == uid) return link.skillId;
            return null;
        }

        public static string Train(string id)
        {
            Squad.Ensure();
            var def = ById(id);
            var progress = Progress(id);
            if (def == null || progress == null) return "Skill não encontrada.";
            if (progress.nivel >= 10) return "Esta skill já está no nível 10.";
            var cost = Cost(def.raridade);
            if (SaveGame.Current.coins < cost) return "Foot Coins insuficientes.";
            SaveGame.Current.coins -= cost;
            progress.xp += 5;
            var need = XpNeed(progress.nivel);
            if (progress.xp >= need)
            {
                progress.xp -= need;
                progress.nivel = Math.Min(10, progress.nivel + 1);
            }
            SaveGame.Write();
            return def.nome + " treinou. Nível " + progress.nivel + ".";
        }

        public static string Assign(string uid, string skillId)
        {
            Squad.Ensure();
            var card = SaveGame.Card(uid);
            var player = Catalog.ById(card?.playerId);
            var def = ById(skillId);
            if (card == null || player == null || def == null) return "Escolha a carta e a skill.";
            if (def.goleiro && player.posicao != "GOL") return "Skill de goleiro só entra no goleiro.";
            if (!def.goleiro && player.posicao == "GOL" && def.setor != "goleiro") return "O goleiro só recebe skills de goleiro.";
            var list = new System.Collections.Generic.List<PlayerSkill>();
            foreach (var link in SaveGame.Current.squad.assigned)
            {
                if (link.uid == uid || link.skillId == skillId) continue;
                list.Add(link);
            }
            list.Add(new PlayerSkill { uid = uid, skillId = skillId });
            SaveGame.Current.squad.assigned = list.ToArray();
            SaveGame.Write();
            return def.nome + " foi para " + player.nome + ".";
        }

        static SkillDef S(string id, string nome, string raridade, string setor, bool goleiro = false)
        {
            return new SkillDef { id = id, nome = nome, raridade = raridade, setor = setor, goleiro = goleiro };
        }
    }
}
