using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UpgradeCardUI : MonoBehaviour
{
    public Image frame;
    public Image icon;
    public TMP_Text rarityText;
    public TMP_Text titleText;
    public TMP_Text descText;
    public Button button;

    [Header("Kulay ng rarity (para sa tint)")]
    public Color commonColor = new Color(0.60f, 0.64f, 0.68f);
    public Color rareColor = new Color(0.25f, 0.65f, 1f);
    public Color epicColor = new Color(0.69f, 0.36f, 1f);

    [Header("Opsyonal: hiwalay na frame bawat rarity")]
    public Sprite commonFrame;
    public Sprite rareFrame;
    public Sprite epicFrame;

    public void Setup(UpgradeData d, System.Action onClick)
    {
        Color c = commonColor;
        Sprite s = commonFrame;
        if (d.rarity == Rarity.Rare) { c = rareColor; s = rareFrame; }
        if (d.rarity == Rarity.Epic) { c = epicColor; s = epicFrame; }

        if (frame != null)
        {
            if (s != null) { frame.sprite = s; frame.color = Color.white; }
            else frame.color = c;
        }

        icon.sprite = d.icon;
        rarityText.text = d.rarity.ToString().ToUpper();
        rarityText.color = c;
        titleText.text = d.title + "\n" + d.value;
        titleText.color = c;
        descText.text = d.description;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() => onClick());
    }
}