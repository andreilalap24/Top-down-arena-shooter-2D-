using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerXP : MonoBehaviour
{
    public static PlayerXP I;

    public int level = 1;
    public int xp = 0;
    public int xpToNext = 5;
    public float xpGrowth = 1.4f;

    public UpgradeMenu upgradeMenu;
    public Slider xpBar;
    public TMP_Text levelText;

    [HideInInspector] public int pending;

    void Awake() { I = this; }
    void Start() { UpdateUI(); }

    public void AddXP(int amount)
    {
        xp += amount;
        bool leveledUp = false;

        while (xp >= xpToNext)
        {
            xp -= xpToNext;
            level++;
            xpToNext = Mathf.CeilToInt(xpToNext * xpGrowth);
            pending++;
            leveledUp = true;
        }

        Debug.Log($"+{amount} XP | xp {xp}/{xpToNext} | LV {level} | leveledUp {leveledUp} | pending {pending}");

        UpdateUI();

        // Lalabas lang ang menu kapag nag-level up ang pagkuha ng orb na ito
        if (leveledUp && !upgradeMenu.IsOpen)
            upgradeMenu.Show();
    }

    void UpdateUI()
    {
        if (xpBar != null)
        {
            xpBar.maxValue = xpToNext;
            xpBar.value = xp;
        }
        if (levelText != null)
            levelText.text = "LV " + level;
    }
}