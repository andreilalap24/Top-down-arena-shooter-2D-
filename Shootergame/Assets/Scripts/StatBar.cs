using UnityEngine;
using TMPro;

public class StatBar : MonoBehaviour
{
    public RectTransform fill;
    public RectTransform trail;     // opsyonal (damage trail)
    public TMP_Text label;          // opsyonal

    public float fillSpeed = 12f;
    public float trailDelay = 0.4f;
    public float trailSpeed = 0.9f;
    public bool resetOnBigDrop = false;   // i-check para sa XP bar

    float target, shown, trailShown, hold;

    void Awake()
    {
        Prepare(fill);
        Prepare(trail);
        Apply();
    }

    void Prepare(RectTransform r)
    {
        if (r == null) return;
        r.anchorMin = Vector2.zero;
        r.anchorMax = Vector2.one;
        r.offsetMin = Vector2.zero;
        r.offsetMax = Vector2.zero;
    }

    public void Set(float current, float max, string text)
    {
        float f = max <= 0f ? 0f : Mathf.Clamp01(current / max);

        if (resetOnBigDrop && f < target - 0.4f)
        {
            shown = 0f;          // nag-level up, magsimula ulit sa zero
            trailShown = 0f;
        }
        else if (f < target - 0.0001f)
        {
            hold = trailDelay;   // nasaktan, maghintay bago bumaba ang trail
        }

        target = f;
        if (label != null && text != null) label.text = text;
    }

    void Update()
    {
        float dt = Time.unscaledDeltaTime;
        shown = Mathf.Lerp(shown, target, 1f - Mathf.Exp(-fillSpeed * dt));

        if (shown > trailShown) trailShown = shown;
        else if (hold > 0f) hold -= dt;
        else trailShown = Mathf.MoveTowards(trailShown, shown, trailSpeed * dt);

        Apply();
    }

    void Apply()
    {
        if (fill != null) fill.anchorMax = new Vector2(shown, 1f);
        if (trail != null) trail.anchorMax = new Vector2(Mathf.Max(trailShown, shown), 1f);
    }
}