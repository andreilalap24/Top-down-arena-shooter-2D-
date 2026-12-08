using UnityEngine;
using UnityEngine.UI;

public class AutoScrollCredits : MonoBehaviour
{
    public ScrollRect scroll;
    public float speed = 0.03f;   // bahagi ng haba kada segundo

    void OnEnable()
    {
        if (scroll != null) scroll.verticalNormalizedPosition = 1f;
    }

    void Update()
    {
        if (scroll == null) return;

        // kapag ginagalaw ng player, hayaan siya
        if (Mathf.Abs(Input.mouseScrollDelta.y) > 0.01f || Input.GetMouseButton(0)) return;

        scroll.verticalNormalizedPosition =
            Mathf.Max(0f, scroll.verticalNormalizedPosition - speed * Time.unscaledDeltaTime);
    }
}