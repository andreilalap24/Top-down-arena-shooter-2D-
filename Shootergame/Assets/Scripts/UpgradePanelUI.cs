using UnityEngine;

public class UpgradePanelUI : MonoBehaviour
{
    public GameObject panel;           // ang UpgradePanel
    public UpgradeCardUI[] cards;      // Card1, Card2, Card3

    System.Action<int> onPick;
    int count;

    void Awake() { panel.SetActive(false); }

    public void Show(UpgradeData[] options, System.Action<int> pick)
    {
        onPick = pick;
        count = Mathf.Min(options.Length, cards.Length);

        for (int i = 0; i < cards.Length; i++)
        {
            bool active = i < count;
            cards[i].gameObject.SetActive(active);
            if (!active) continue;

            int index = i;
            cards[i].Setup(options[i], () => Choose(index));
        }

        Time.timeScale = 0f;
        panel.SetActive(true);
        AudioManager.LevelUp();
    }

    void Update()
    {
        if (!panel.activeSelf) return;

        if (Input.GetKeyDown(KeyCode.Alpha1) && count > 0) Choose(0);
        if (Input.GetKeyDown(KeyCode.Alpha2) && count > 1) Choose(1);
        if (Input.GetKeyDown(KeyCode.Alpha3) && count > 2) Choose(2);
    }

    void Choose(int i)
    {
        AudioManager.UpgradePick();
        panel.SetActive(false);
        Time.timeScale = 1f;
        onPick?.Invoke(i);
    }
}