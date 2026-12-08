using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public string gameScene = "Game";

    [Header("Mga panel")]
    public GameObject settingsPanel;
    public GameObject creditsPanel;

    void Start()
    {
        Time.timeScale = 1f;
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;

        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(false);
    }

    public void Play()
    {
        AudioManager.UpgradePick();
        SceneManager.LoadScene(gameScene);
    }

    public void OpenSettings() { Show(settingsPanel); }
    public void OpenCredits() { Show(creditsPanel); }

    public void ClosePanels()
    {
        AudioManager.UpgradePick();
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(false);
    }

    public void Quit()
    {
        AudioManager.UpgradePick();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    void Show(GameObject panel)
    {
        AudioManager.UpgradePick();
        if (settingsPanel != null) settingsPanel.SetActive(false);
        if (creditsPanel != null) creditsPanel.SetActive(false);
        if (panel != null) panel.SetActive(true);
    }
}