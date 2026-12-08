using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager I;

    [Header("Volume")]
    [Range(0f, 1f)] public float sfxVolume = 0.8f;
    [Range(0f, 1f)] public float musicVolume = 0.45f;

    [Header("Music")]
    public AudioClip gameplayMusic;
    public AudioClip bossMusic;

    [Header("Player")]
    public AudioClip[] shoot;
    public AudioClip[] jump;
    public AudioClip[] playerHurt;
    public AudioClip[] playerDie;

    [Header("Enemies")]
    public AudioClip[] enemyHit;
    public AudioClip[] enemyDie;

    [Header("Progress")]
    public AudioClip[] xpPickup;
    public AudioClip[] levelUp;
    public AudioClip[] upgradePick;
    public AudioClip[] portalOpen;
    public AudioClip[] portalEnter;

    [Header("Boss")]
    public AudioClip[] bossHit;
    public AudioClip[] bossRoar;
    public AudioClip[] bossSlam;
    public AudioClip[] bossCharge;
    public AudioClip[] bossDie;

    [Header("Result & UI")]
    public AudioClip[] win;
    public AudioClip[] gameOver;
    public AudioClip[] uiHover;

    const int PoolSize = 12;

    AudioSource[] pool;
    AudioSource music;
    int next;
    float musicLevel = 1f;
    Coroutine musicRoutine;
    readonly Dictionary<AudioClip, float> lastPlayed = new Dictionary<AudioClip, float>();

    void Awake()
    {
        I = this;

        if (PlayerPrefs.HasKey("sfxVol")) sfxVolume = PlayerPrefs.GetFloat("sfxVol");
        if (PlayerPrefs.HasKey("musicVol")) musicVolume = PlayerPrefs.GetFloat("musicVol");

        pool = new AudioSource[PoolSize];
        for (int i = 0; i < PoolSize; i++)
        {
            pool[i] = gameObject.AddComponent<AudioSource>();
            pool[i].playOnAwake = false;
            pool[i].spatialBlend = 0f;
        }

        music = gameObject.AddComponent<AudioSource>();
        music.playOnAwake = false;
        music.loop = true;
        music.spatialBlend = 0f;
    }

    void Start()
    {
        PlayMusic(gameplayMusic, 1f);
    }

    void Update()
    {
        music.volume = musicVolume * musicLevel;
    }

    // ---------- VOLUME (gagamitin sa Pause at Main Menu) ----------
    public void SetSfxVolume(float v)
    {
        sfxVolume = Mathf.Clamp01(v);
        PlayerPrefs.SetFloat("sfxVol", sfxVolume);
    }

    public void SetMusicVolume(float v)
    {
        musicVolume = Mathf.Clamp01(v);
        PlayerPrefs.SetFloat("musicVol", musicVolume);
    }

    // ---------- MUSIC ----------
    public void PlayMusic(AudioClip clip, float fade)
    {
        if (clip == null) return;
        if (musicRoutine != null) StopCoroutine(musicRoutine);
        musicRoutine = StartCoroutine(SwitchMusic(clip, fade));
    }

    public void StopMusic(float fade)
    {
        if (musicRoutine != null) StopCoroutine(musicRoutine);
        musicRoutine = StartCoroutine(FadeOut(fade));
    }

    IEnumerator SwitchMusic(AudioClip clip, float fade)
    {
        if (music.isPlaying) yield return FadeOut(fade * 0.5f);

        music.clip = clip;
        music.Play();

        float t = 0f;
        while (t < fade)
        {
            t += Time.unscaledDeltaTime;
            musicLevel = Mathf.Clamp01(t / fade);
            yield return null;
        }
        musicLevel = 1f;
    }

    IEnumerator FadeOut(float fade)
    {
        float start = musicLevel;
        float t = 0f;
        while (t < fade)
        {
            t += Time.unscaledDeltaTime;
            musicLevel = Mathf.Lerp(start, 0f, t / fade);
            yield return null;
        }
        musicLevel = 0f;
        music.Stop();
    }

    // ---------- SFX ----------
    void Play(AudioClip[] clips, float volume, float pitchVar = 0.06f, float cooldown = 0.05f)
    {
        if (clips == null || clips.Length == 0) return;

        AudioClip c = clips[Random.Range(0, clips.Length)];
        if (c == null) return;

        float now = Time.unscaledTime;
        if (lastPlayed.TryGetValue(c, out float last) && now - last < cooldown) return;
        lastPlayed[c] = now;

        AudioSource s = pool[next];
        next = (next + 1) % PoolSize;

        s.pitch = 1f + Random.Range(-pitchVar, pitchVar);
        s.volume = Mathf.Clamp01(volume * sfxVolume);
        s.clip = c;
        s.Play();
    }

    // ---------- Mga tawag mula sa ibang script ----------
    public static void Shoot() { if (I) I.Play(I.shoot, 0.45f, 0.08f, 0.03f); }
    public static void Jump() { if (I) I.Play(I.jump, 0.6f); }
    public static void PlayerHurt() { if (I) I.Play(I.playerHurt, 0.8f, 0.04f, 0.15f); }

    public static void EnemyHit(bool boss)
    {
        if (!I) return;
        if (boss && I.bossHit != null && I.bossHit.Length > 0) I.Play(I.bossHit, 0.7f, 0.05f, 0.1f);
        else I.Play(I.enemyHit, 0.4f, 0.1f, 0.04f);
    }

    public static void OnDeath(Health h)
    {
        if (!I) return;
        if (h.CompareTag("Player")) I.Play(I.playerDie, 1f, 0f, 0f);
        else if (h.GetComponent<BossSkills>() != null) I.Play(I.bossDie, 1f, 0f, 0f);
        else I.Play(I.enemyDie, 0.6f, 0.1f, 0.05f);
    }

    public static void XpPickup() { if (I) I.Play(I.xpPickup, 0.5f, 0.12f, 0.05f); }
    public static void LevelUp() { if (I) I.Play(I.levelUp, 0.9f, 0f, 0.2f); }
    public static void UpgradePick() { if (I) I.Play(I.upgradePick, 0.8f, 0f, 0.1f); }
    public static void PortalOpen() { if (I) I.Play(I.portalOpen, 0.9f, 0f, 0.5f); }
    public static void PortalEnter() { if (I) I.Play(I.portalEnter, 1f, 0f, 0.5f); }
    public static void BossRoar() { if (I) I.Play(I.bossRoar, 1f, 0.03f, 0.5f); }
    public static void BossSlam() { if (I) I.Play(I.bossSlam, 1f, 0.03f, 0.3f); }
    public static void BossCharge() { if (I) I.Play(I.bossCharge, 0.9f, 0.03f, 0.3f); }
    public static void UiHover() { if (I) I.Play(I.uiHover, 0.5f, 0.03f, 0.05f); }

    public static void StartBossMusic()
    {
        if (I) I.PlayMusic(I.bossMusic, 1f);
    }

    public static void Win()
    {
        if (!I) return;
        I.StopMusic(0.4f);
        I.Play(I.win, 1f, 0f, 0f);
    }

    public static void GameOver()
    {
        if (!I) return;
        I.StopMusic(0.4f);
        I.Play(I.gameOver, 1f, 0f, 0f);
    }
}