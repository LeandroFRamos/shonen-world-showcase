using System;
using System.Collections.Generic;
using UnityEngine;

namespace ShonenWorld
{
    /// <summary>
    /// Lista de upgrades, nível de cada um e a escolha "1 de 3" a cada level up (pausa o jogo).
    /// Os nomes são autorais (GDD §11).
    /// </summary>
    public class UpgradeSystem : MonoBehaviour
    {
        public class Upgrade
        {
            public string id;
            public string nameEn, namePt;
            public Func<int, string> descEn, descPt; // recebe o próximo nível
            public int maxLevel;
            public Action<UpgradeSystem, int> apply;   // recebe o novo nível
            public string Name => Loc.T(nameEn, namePt);
            public string Description(int nextLevel) => Loc.Portuguese ? descPt(nextLevel) : descEn(nextLevel);
        }

        public bool IsChoosing { get; private set; }
        public IReadOnlyList<Upgrade> All => all;

        readonly List<Upgrade> all = new List<Upgrade>();
        readonly Dictionary<string, int> levels = new Dictionary<string, int>();

        PlayerStats stats;
        PlayerHealth health;
        ShurikenThrower shuriken;
        CloneSummoner clones;

        void Awake()
        {
            stats = GetComponent<PlayerStats>();
            health = GetComponent<PlayerHealth>();
            shuriken = GetComponent<ShurikenThrower>();
            clones = GetComponent<CloneSummoner>();
            Define();
        }

        public int LevelOf(string id) => levels.TryGetValue(id, out int l) ? l : 0;

        void Define()
        {
            all.Add(new Upgrade
            {
                id = "shuriken", maxLevel = 3,
                nameEn = "Giant Shuriken", namePt = "Shuriken Gigante",
                descEn = l => l == 1 ? "Throws a spinning shuriken that pierces enemies." : l == 2 ? "+1 shuriken per throw." : "Bigger, stronger, faster throws.",
                descPt = l => l == 1 ? "Lança uma shuriken giratória que atravessa inimigos." : l == 2 ? "+1 shuriken por lançamento." : "Maior, mais forte e mais rápida.",
                apply = (u, l) => { if (u.shuriken) u.shuriken.SetLevel(l); }
            });
            all.Add(new Upgrade
            {
                id = "echo_clones", maxLevel = 3,
                nameEn = "Echo Clones", namePt = "Clones Eco",
                descEn = l => l == 1 ? "A clone fights by your side." : "+1 clone.",
                descPt = l => l == 1 ? "Um clone luta ao seu lado." : "+1 clone.",
                apply = (u, l) => { if (u.clones) u.clones.SetLevel(l); }
            });
            all.Add(new Upgrade
            {
                id = "iron_fist", maxLevel = 3,
                nameEn = "Iron Fist", namePt = "Punho de Ferro",
                descEn = l => "Punch damage +1.", descPt = l => "Dano do soco +1.",
                apply = (u, l) => u.stats.bonusDamage++
            });
            all.Add(new Upgrade
            {
                id = "quick_strike", maxLevel = 4,
                nameEn = "Quick Strike", namePt = "Golpe Ligeiro",
                descEn = l => "Attacks 15% faster.", descPt = l => "Ataques 15% mais rápidos.",
                apply = (u, l) => u.stats.attackCooldownMultiplier *= 0.85f
            });
            all.Add(new Upgrade
            {
                id = "long_reach", maxLevel = 2,
                nameEn = "Long Reach", namePt = "Braço Longo",
                descEn = l => "Punch range +25%.", descPt = l => "Alcance do soco +25%.",
                apply = (u, l) => u.stats.attackRangeMultiplier += 0.25f
            });
            all.Add(new Upgrade
            {
                id = "light_step", maxLevel = 3,
                nameEn = "Light Step", namePt = "Passo Leve",
                descEn = l => "Move speed +10%.", descPt = l => "Velocidade +10%.",
                apply = (u, l) => u.stats.moveSpeedMultiplier += 0.10f
            });
            all.Add(new Upgrade
            {
                id = "vigor", maxLevel = 3,
                nameEn = "Vigor", namePt = "Vigor",
                descEn = l => "Max health +20 and heal 20.", descPt = l => "Vida máxima +20 e cura 20.",
                apply = (u, l) => { if (u.health) u.health.AddMaxHealth(20f, 20f); }
            });
            all.Add(new Upgrade
            {
                id = "magnet", maxLevel = 2,
                nameEn = "Chi Pull", namePt = "Atração de Chi",
                descEn = l => "Pick up XP orbs from farther away.", descPt = l => "Pega orbes de XP de mais longe.",
                apply = (u, l) => u.stats.pickupRadius *= 1.5f
            });
        }

        /// <summary>Sorteia até 3 upgrades disponíveis e abre o menu (pausa o jogo).</summary>
        public void OfferChoice()
        {
            var pool = new List<Upgrade>();
            foreach (var u in all) if (LevelOf(u.id) < u.maxLevel) pool.Add(u);
            if (pool.Count == 0) return;

            // A Shuriken aparece garantida no primeiro level up (é o upgrade-assinatura do protótipo).
            var choices = new List<Upgrade>();
            var sh = pool.Find(u => u.id == "shuriken");
            if (sh != null && LevelOf("shuriken") == 0) { choices.Add(sh); pool.Remove(sh); }
            while (choices.Count < 3 && pool.Count > 0)
            {
                int i = UnityEngine.Random.Range(0, pool.Count);
                choices.Add(pool[i]);
                pool.RemoveAt(i);
            }

            var menu = UpgradeMenu.Instance;
            if (!menu) { Apply(choices[0]); return; } // sem UI (ex.: teste): aplica o primeiro
            IsChoosing = true;
            Time.timeScale = 0f;
            Sfx.Play(Sfx.Kind.LevelUp);
            menu.Show(choices, this);
        }

        public void Apply(Upgrade u)
        {
            int next = LevelOf(u.id) + 1;
            levels[u.id] = next;
            u.apply(this, next);
        }

        /// <summary>Chamado pelo menu quando o jogador escolhe.</summary>
        public void Choose(Upgrade u)
        {
            Apply(u);
            IsChoosing = false;
            Time.timeScale = 1f;
        }
    }
}
