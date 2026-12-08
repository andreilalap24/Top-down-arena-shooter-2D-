using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    public Health target;          // iwan na walang laman, hahanapin ang Player
    public StatBar bar;
    public Image fillImage;        // ang Fill (para sa kulay)
    public Image damageFlash;      // opsyonal: pulang kislap sa buong screen

    public Color normalColor = new Color(0.90f, 0.22f, 0.25f);
    public Color lowColor = new Color(1f, 0.60f, 0.15f);
    [Range(0.05f, 0.6f)] public float lowThreshold = 0.3f;
    public float flashStrength = 0.3f;

    int lastHealth = -1;

    void Start()
    {
        if (target == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null) target = p.GetComponent<Health>();
        }
    }

    void Update()
    {
        if (target == null)
        {
            bar.Set(0, 1, "0");
            return;
        }

        int cur = target.current;
        bar.Set(cur, target.maxHealth, cur + " / " + target.maxHealth);

        if (damageFlash != null)
        {
            Color c = damageFlash.color;
            if (lastHealth >= 0 && cur < lastHealth) c.a = flashStrength;
            c.a = Mathf.MoveTowards(c.a, 0f, Time.unscaledDeltaTime * 1.5f);
            damageFlash.color = c;
        }
        lastHealth = cur;

        float f = target.maxHealth > 0 ? (float)cur / target.maxHealth : 0f;
        if (fillImage != null)
        {
            if (f <= lowThreshold)
            {
                float k = (Mathf.Sin(Time.unscaledTime * 7f) + 1f) / 2f;
                fillImage.color = Color.Lerp(normalColor, lowColor, k);   // kumikislap kapag mababa ang HP
            }
            else fillImage.color = normalColor;
        }
    }
}