using UnityEngine;
using UnityEngine.EventSystems;

public class CardHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float hoverScale = 1.08f;
    public float speed = 12f;

    Vector3 baseScale;
    float target = 1f;
    float current = 1f;

    void Awake()
    {
        baseScale = transform.localScale;
    }

    void OnEnable()
    {
        current = 1f;
        target = 1f;
        transform.localScale = baseScale;
    }

    public void OnPointerEnter(PointerEventData e) { target = hoverScale; AudioManager.UiHover(); }
    public void OnPointerExit(PointerEventData e) { target = 1f; }

    void Update()
    {
        current = Mathf.Lerp(current, target, 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime));
        transform.localScale = baseScale * current;
    }
}