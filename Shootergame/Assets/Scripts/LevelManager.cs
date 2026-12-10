using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;

[System.Serializable]
public class Stage
{
    public int enemyCount = 5;
    public GameObject[] enemyPool;
    public float hpMult = 1f;
    public float dmgMult = 1f;
    public float speedMult = 1f;
}

public class LevelManager : MonoBehaviour
{
    [Header("References")]
    public WaveSpawner spawner;
    public GameObject portal;
    public Transform player;
    public Transform playerStart;

    [Header("Boss (appears after the last stage)")]
    public GameObject bossPrefab;
    public Transform bossSpawnPoint;
    public BossBarUI bossBar;
    public string bossName = "WARROK W KURNIAWAN";

    [Header("UI")]
    public TMP_Text levelText;
    public GameObject winPanel;
    public GameObject gameOverPanel;
    public TMP_Text gameOverStats;   // opsyonal
    public TMP_Text winStats;        // opsyonal

    [Header("Stages")]
    public Stage[] stages;

    int stageIndex = -1;
    bool stageActive;
    float playTime;

    void Start()
    {
        Time.timeScale = 1f;
        portal.SetActive(false);
        if (winPanel != null) winPanel.SetActive(false);
        if (gameOverPanel != null) gameOverPanel.SetActive(false);
        NextStage();
    }

    public void NextStage()
    {
        stageIndex++;
        ClearLeftovers();
        portal.SetActive(false);
        portal.SetActive(false);

        CharacterController cc = player.GetComponent<CharacterController>();
        if (cc != null) cc.enabled = false;
        player.position = playerStart.position;
        if (cc != null) cc.enabled = true;

        Stage s = stages[stageIndex];
        spawner.StartWave(s.enemyCount, s.enemyPool, s.hpMult, s.dmgMult, s.speedMult);
        stageActive = true;

        SetText("Stage " + (stageIndex + 1));
    }

    void Update()
    {
        playTime += Time.deltaTime;   // humihinto kapag naka-pause ang laro

        if (!stageActive) return;

        if (spawner.Remaining == 0 && spawner.Alive == 0)
        {
            stageActive = false;

            if (stageIndex >= stages.Length - 1)
            {
                SpawnBoss();
            }
            else
            {
                portal.SetActive(true);
                AudioManager.PortalOpen();
                SetText("Stage " + (stageIndex + 1) + " clear! Enter the portal");
            }
        }
    }

    void ClearLeftovers()
    {
        foreach (XPOrb o in FindObjectsByType<XPOrb>(FindObjectsSortMode.None))
            Destroy(o.gameObject);

        foreach (CrackDecal c in FindObjectsByType<CrackDecal>(FindObjectsSortMode.None))
            Destroy(c.gameObject);
    }
    
    void SpawnBoss()
    {
        SetText("BOSS FIGHT!");

        Transform point = bossSpawnPoint;
        if (point == null && spawner.spawnPoints != null && spawner.spawnPoints.Length > 0)
            point = spawner.spawnPoints[0];

        Vector3 pos = point != null ? point.position : playerStart.position;
        Quaternion rot = point != null ? point.rotation : Quaternion.identity;

        AudioManager.StartBossMusic();
        GameObject boss = Instantiate(bossPrefab, pos, rot);

        Health bh = boss.GetComponent<Health>();
        bh.onDeath.AddListener(() => StartCoroutine(WinRoutine()));

        if (bossBar != null) bossBar.Bind(bh, bossName);
    }

    IEnumerator WinRoutine()
    {
        SetText("BOSS DEFEATED!");
        yield return new WaitForSeconds(2f);
        Win();
    }

    void Win()
    {
        AudioManager.Win();
        SetText("");
        if (winStats != null)
            winStats.text = "Cleared in " + FormatTime(playTime);

        if (winPanel != null) winPanel.SetActive(true);
        FreezeGame();
    }

    public void GameOver()
    {
        AudioManager.GameOver();
        SetText("");
        if (gameOverStats != null)
            gameOverStats.text = "You reached Stage " + (stageIndex + 1) + " of " + stages.Length +
                                 "   |   Time " + FormatTime(playTime);

        if (gameOverPanel != null) gameOverPanel.SetActive(true);
        FreezeGame();
    }

    public void Restart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    void FreezeGame()
    {
        Time.timeScale = 0f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }

    string FormatTime(float t)
    {
        int m = (int)(t / 60f);
        int s = (int)(t % 60f);
        return m.ToString("00") + ":" + s.ToString("00");
    }

    void SetText(string t)
    {
        if (levelText != null) levelText.text = t;
    }
}