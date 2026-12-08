using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public GameObject panel;
    public string menuScene = "MainMenu";

    bool paused;

    void Start()
    {
        if (panel != null) panel.SetActive(false);
    }

    void Update()
    {
        if (!Input.GetKeyDown(KeyCode.Escape)) return;

        if (paused) Resume();
        else if (Time.timeScale > 0f) Pause();   // hindi magpa-pause kung may ibang panel na nakahinto
    }

    public void Pause()
    {
        paused = true;
        panel.SetActive(true);
        Time.timeScale = 0f;
        AudioManager.UpgradePick();
    }

    public void Resume()
    {
        paused = false;
        panel.SetActive(false);
        Time.timeScale = 1f;
        AudioManager.UpgradePick();
    }

    public void Restart()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void MainMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuScene);
    }
}