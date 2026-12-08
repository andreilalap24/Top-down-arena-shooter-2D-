using UnityEngine;

public class FloatIcon : MonoBehaviour
{
    public float amplitude = 4f;
    public float speed = 2f;

    RectTransform rt;
    Vector2 basePos;
    float offset;

    void Awake()
    {
        rt = (RectTransform)transform;
        basePos = rt.anchoredPosition;
        offset = Random.value * 6f;
    }

    void OnEnable()
    {
        if (rt != null) rt.anchoredPosition = basePos;
    }

    void Update()
    {
        rt.anchoredPosition = basePos + Vector2.up * Mathf.Sin(Time.unscaledTime * speed + offset) * amplitude;
    }
}