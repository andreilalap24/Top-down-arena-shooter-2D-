using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UpgradeMenu : MonoBehaviour
{
    [Header("The panel with the 3 cards (on the Canvas)")]
    public UpgradePanelUI panelUI;

    [Header("Icons")]
    public Sprite iconDamage;
    public Sprite iconHeal;
    public Sprite iconFireRate;
    public Sprite iconBullet;
    public Sprite iconHealth;
    public Sprite iconSpeed;

    [Header("Limits")]
    public int maxDamage = 40;
    public float maxFireRate = 9f;
    public int maxBullets = 3;
    public int maxHealthCap = 300;
    public float maxMoveSpeed = 7.5f;
    public float maxWalkSpeed = 4f;

    int pending;
    bool open;

    // Used by PlayerXP to check if the panel is open
    public bool IsOpen => open;

    // Called by PlayerXP on level up
    public void Show()
    {
        pending++;
        if (!open) OpenNext();
    }

    void OpenNext()
    {
        open = true;
        UpgradeData[] options = Pick3();

        panelUI.Show(options, i =>
        {
            options[i].apply();
            pending--;
            open = false;
            if (pending > 0) OpenNext();
        });
    }

    // ---------- UPGRADE DEFINITIONS ----------
    class Def
    {
        public Rarity[] allowed;
        public System.Func<bool> available;
        public System.Func<Rarity, UpgradeData> make;
    }

    UpgradeData[] Pick3()
    {
        PlayerStats stats = PlayerStats.I;
        Health hp = stats.GetComponent<Health>();
        PlayerController pc = stats.GetComponent<PlayerController>();

        var all = new[] { Rarity.Common, Rarity.Rare, Rarity.Epic };
        var defs = new List<Def>();

        // DAMAGE: +2 / +4 / +6
        defs.Add(new Def
        {
            allowed = all,
            available = () => stats.damage < maxDamage,
            make = r =>
            {
                int v = By(r, 2, 4, 6);
                return new UpgradeData
                {
                    title = "DAMAGE", value = "+" + v,
                    description = "Increases bullet damage",
                    icon = iconDamage, rarity = r,
                    apply = () => stats.damage = Mathf.Min(stats.damage + v, maxDamage)
                };
            }
        });

        // FIRE RATE: +8% / +15% / +25%
        defs.Add(new Def
        {
            allowed = all,
            available = () => stats.fireRate < maxFireRate - 0.01f,
            make = r =>
            {
                int pct = By(r, 8, 15, 25);
                return new UpgradeData
                {
                    title = "FIRE RATE", value = "+" + pct + "%",
                    description = "Shoot faster",
                    icon = iconFireRate, rarity = r,
                    apply = () => stats.fireRate =
                        Mathf.Min(stats.fireRate * (1f + pct / 100f), maxFireRate)
                };
            }
        });

        // MULTI SHOT: Epic only, +1 bullet
        defs.Add(new Def
        {
            allowed = new[] { Rarity.Epic },
            available = () => stats.bulletCount < maxBullets,
            make = r => new UpgradeData
            {
                title = "MULTI SHOT", value = "+1",
                description = "Fire one extra bullet per shot",
                icon = iconBullet, rarity = r,
                apply = () => stats.bulletCount = Mathf.Min(stats.bulletCount + 1, maxBullets)
            }
        });

        // HEAL: +30 / +60 / FULL
        defs.Add(new Def
        {
            allowed = all,
            available = () => hp.current < hp.maxHealth,
            make = r =>
            {
                if (r == Rarity.Epic)
                {
                    return new UpgradeData
                    {
                        title = "HEAL", value = "FULL",
                        description = "Restore all health",
                        icon = iconHeal, rarity = r,
                        apply = () => hp.current = hp.maxHealth
                    };
                }

                int v = By(r, 30, 60, 60);
                return new UpgradeData
                {
                    title = "HEAL", value = "+" + v,
                    description = "Restore " + v + " health",
                    icon = iconHeal, rarity = r,
                    apply = () => hp.current = Mathf.Min(hp.maxHealth, hp.current + v)
                };
            }
        });

        // MAX HEALTH: Rare +20 / Epic +40
        defs.Add(new Def
        {
            allowed = new[] { Rarity.Rare, Rarity.Epic },
            available = () => hp.maxHealth < maxHealthCap,
            make = r =>
            {
                int v = By(r, 0, 20, 40);
                return new UpgradeData
                {
                    title = "MAX HEALTH", value = "+" + v,
                    description = "Increases max health and heals the same amount",
                    icon = iconHealth, rarity = r,
                    apply = () => { hp.maxHealth += v; hp.current += v; }
                };
            }
        });

        // MOVE SPEED: Common +5% / Rare +10%
        defs.Add(new Def
        {
            allowed = new[] { Rarity.Common, Rarity.Rare },
            available = () => pc != null && pc.moveSpeed < maxMoveSpeed - 0.01f,
            make = r =>
            {
                int pct = By(r, 5, 10, 10);
                return new UpgradeData
                {
                    title = "MOVE SPEED", value = "+" + pct + "%",
                    description = "Move faster",
                    icon = iconSpeed, rarity = r,
                    apply = () =>
                    {
                        float m = 1f + pct / 100f;
                        pc.moveSpeed = Mathf.Min(pc.moveSpeed * m, maxMoveSpeed);
                        pc.walkSpeed = Mathf.Min(pc.walkSpeed * m, maxWalkSpeed);
                    }
                };
            }
        });

        // ---------- PICK 3 DIFFERENT UPGRADES ----------
        var result = new List<UpgradeData>();
        var used = new List<Def>();

        for (int slot = 0; slot < 3; slot++)
        {
            Rarity r = RollRarity();
            List<Def> pool = Candidates(defs, used, r);

            // if nothing fits this rarity, try lower ones
            if (pool.Count == 0) { r = Rarity.Rare; pool = Candidates(defs, used, r); }
            if (pool.Count == 0) { r = Rarity.Common; pool = Candidates(defs, used, r); }
            if (pool.Count == 0) break;

            Def d = pool[UnityEngine.Random.Range(0, pool.Count)];
            used.Add(d);
            result.Add(d.make(r));
        }

        return result.ToArray();
    }

    List<Def> Candidates(List<Def> defs, List<Def> used, Rarity r)
    {
        return defs
            .Where(d => !used.Contains(d) && d.available() && d.allowed.Contains(r))
            .ToList();
    }

    // 60% Common, 30% Rare, 10% Epic
    Rarity RollRarity()
    {
        int roll = UnityEngine.Random.Range(0, 100);
        if (roll < 60) return Rarity.Common;
        if (roll < 90) return Rarity.Rare;
        return Rarity.Epic;
    }

    int By(Rarity r, int common, int rare, int epic)
    {
        if (r == Rarity.Common) return common;
        if (r == Rarity.Rare) return rare;
        return epic;
    }
}