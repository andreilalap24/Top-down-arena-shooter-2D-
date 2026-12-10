using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BossBarUI : MonoBehaviour
{
    public GameObject root;     // ang BossBar object
    public Slider slider;       // ang Slider component ng BossBar
    public TMP_Text label;      // ang BossLabel
    public TMP_Text hpText;     // opsyonal: "320 / 1200"

    Health target;
    float shown = 1f;

    void Awake()
    {
        if (root != null) root.SetActive(false);
    }

    public void Bind(Health h, string bossName)
    {
        target = h;
        shown = 1f;
        if (label != null) label.text = bossName;

        slider.minValue = 0f;
        slider.maxValue = 1f;
        slider.value = 1f;
        root.SetActive(true);
    }

    void Update()
    {
        if (target == null)
        {
            if (root != null && root.activeSelf) root.SetActive(false);
            return;
        }

        // patay na: itago agad
        if (target.current <= 0)
        {
            root.SetActive(false);
            target = null;
            return;
        }

        float f = Mathf.Clamp01((float)target.current / target.maxHealth);
        f = Mathf.Max(f, 0.02f);   // may kaunting kita hangga't buhay

        shown = Mathf.Lerp(shown, f, 1f - Mathf.Exp(-10f * Time.unscaledDeltaTime));
        slider.value = shown;

        if (hpText != null)
            hpText.text = target.current + " / " + target.maxHealth;
    }
}