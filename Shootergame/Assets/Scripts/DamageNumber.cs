using UnityEngine;
using TMPro;

public class DamageNumber : MonoBehaviour
{
    public TMP_Text text;
    public float lifetime = 0.8f;
    public float riseSpeed = 2.2f;
    public float popScale = 1.5f;

    public static int Active;

    Vector3 drift;
    Vector3 baseScale = Vector3.one;
    Color color = Color.white;
    float t;
    Transform cam;

    void Awake()
    {
        Active++;
        if (Camera.main != null) cam = Camera.main.transform;
        drift = new Vector3(Random.Range(-0.6f, 0.6f), 0f, Random.Range(-0.3f, 0.3f));
    }

    void OnDestroy()
    {
        Active--;
    }

    public void Setup(int amount, Color c, float size)
    {
        color = c;
        baseScale = Vector3.one * size;
        transform.localScale = baseScale;
        text.text = amount.ToString();
        text.color = c;
    }

    void Update()
    {
        t += Time.deltaTime;
        float k = t / lifetime;

        transform.position += (Vector3.up * riseSpeed + drift) * Time.deltaTime;

        float s = k < 0.15f ? Mathf.Lerp(popScale, 1f, k / 0.15f) : 1f;
        transform.localScale = baseScale * s;

        Color c = color;
        c.a = k < 0.6f ? 1f : Mathf.Clamp01(1f - (k - 0.6f) / 0.4f);
        text.color = c;

        if (t >= lifetime) Destroy(gameObject);
    }

    void LateUpdate()
    {
        if (cam != null) transform.rotation = cam.rotation;   // laging nakaharap sa kamera
    }
}