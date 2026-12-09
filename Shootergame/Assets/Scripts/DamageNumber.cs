using UnityEngine;
using TMPro;

public class DamageNumber : MonoBehaviour
{
    public TMP_Text text;
    public float lifetime = 0.8f;
    public float riseSpeed = 2.2f;
    public float popScale = 1.5f;

    [Header("Polish")]
    [Range(0.01f, 0.3f)] public float popDuration = 0.18f;
    [Range(0f, 0.4f)] public float fadeInPortion = 0.08f;
    [Range(0.2f, 0.95f)] public float fadeOutStart = 0.6f;

    public static int Active;

    Vector3 drift;
    Vector3 baseScale = Vector3.one;
    Color color = Color.white;
    float elapsed;
    Transform cam;

    void Awake()
    {
        Active++;
        if (Camera.main != null) cam = Camera.main.transform;

        drift = new Vector3(
            Random.Range(-0.6f, 0.6f),
            0f,
            Random.Range(-0.3f, 0.3f)
        );
    }

    void OnDestroy()
    {
        Active = Mathf.Max(0, Active - 1);
    }

    public void Setup(int amount, Color c, float size)
    {
        color = c;
        baseScale = Vector3.one * Mathf.Max(0.01f, size);
        transform.localScale = baseScale * 0.72f;

        if (text != null)
        {
            text.text = amount.ToString();
            text.color = c;
        }
    }

    void Update()
    {
        float safeLifetime = Mathf.Max(0.01f, lifetime);
        elapsed += Time.deltaTime;
        float progress = Mathf.Clamp01(elapsed / safeLifetime);

        // Rise smoothly while the sideways drift settles over time.
        float riseMultiplier = 1f - 0.35f * progress;
        transform.position +=
            Vector3.up * riseSpeed * riseMultiplier * Time.deltaTime +
            drift * (1f - progress) * Time.deltaTime;

        // A short ease-out pop gives each hit a clearer visual response.
        float popProgress = Mathf.Clamp01(elapsed / Mathf.Max(0.01f, popDuration));
        float pop = EaseOutBack(popProgress);
        float peakScale = 1f + Mathf.Clamp(popScale - 1f, 0f, 1f) * 0.2f;
        float scale = Mathf.LerpUnclamped(0.72f, peakScale, pop);
        transform.localScale = baseScale * scale;

        if (text != null)
        {
            float fadeIn = fadeInPortion <= 0f
                ? 1f
                : Mathf.Clamp01(progress / fadeInPortion);

            float fadeOut = progress <= fadeOutStart
                ? 1f
                : 1f - Mathf.InverseLerp(fadeOutStart, 1f, progress);

            Color displayedColor = color;
            displayedColor.a = color.a * fadeIn * fadeOut;
            text.color = displayedColor;
        }

        if (elapsed >= safeLifetime)
            Destroy(gameObject);
    }

    void LateUpdate()
    {
        if (cam != null)
            transform.rotation = cam.rotation;
    }

    static float EaseOutBack(float value)
    {
        const float overshoot = 1.35f;
        float t = value - 1f;
        return 1f + (overshoot + 1f) * t * t * t + overshoot * t * t;
    }
}
