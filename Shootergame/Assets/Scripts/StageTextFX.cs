using UnityEngine;
using TMPro;

[RequireComponent(typeof(TMP_Text))]
public class StageTextFX : MonoBehaviour
{
    public float popScale = 1.6f;
    public float popTime = 0.35f;
    public float holdTime = 2.2f;
    public float restScale = 0.7f;
    public float restAlpha = 0.85f;

    TMP_Text t;
    string last = "";
    float timer = 999f;
    Color baseColor;

    void Awake()
    {
        t = GetComponent<TMP_Text>();
        baseColor = t.color;
    }

    void Update()
    {
        if (t.text != last)
        {
            last = t.text;
            timer = 0f;
        }

        timer += Time.unscaledDeltaTime;

        float scale, alpha;

        if (timer < popTime)
        {
            float k = timer / popTime;
            float ease = 1f - Mathf.Pow(1f - k, 3f);
            scale = Mathf.Lerp(popScale, 1f, ease);
            alpha = ease;
        }
        else if (timer < popTime + holdTime)
        {
            scale = 1f;
            alpha = 1f;
        }
        else
        {
            float k = Mathf.Clamp01((timer - popTime - holdTime) / 0.6f);
            scale = Mathf.Lerp(1f, restScale, k);
            alpha = Mathf.Lerp(1f, restAlpha, k);
        }

        transform.localScale = Vector3.one * scale;
        Color c = baseColor;
        c.a = baseColor.a * alpha;
        t.color = c;
    }
}