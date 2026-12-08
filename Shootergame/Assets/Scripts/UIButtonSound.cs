using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UIButtonSound : MonoBehaviour, IPointerEnterHandler
{
    void Awake()
    {
        GetComponent<Button>().onClick.AddListener(() => AudioManager.UpgradePick());
    }

    public void OnPointerEnter(PointerEventData e)
    {
        AudioManager.UiHover();
    }
}