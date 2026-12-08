using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class PanelPopIn : MonoBehaviour
{
    public float duration = 0.25f;
    public float startScale = 0.9f;

    CanvasGroup group;
    Vector3 baseScale;
    float t;

    void Awake()
    {
        group = GetComponent<CanvasGroup>();
        baseScale = transform.localScale;
    }

    void OnEnable()
    {
        t = 0f;
        Apply(0f);
    }

    void Update()
    {
        if (t >= 1f) return;
        t = Mathf.Min(1f, t + Time.unscaledDeltaTime / duration);
        Apply(1f - Mathf.Pow(1f - t, 3f)); // ease out
    }

    void Apply(float k)
    {
        group.alpha = k;
        transform.localScale = baseScale * Mathf.Lerp(startScale, 1f, k);
    }
}