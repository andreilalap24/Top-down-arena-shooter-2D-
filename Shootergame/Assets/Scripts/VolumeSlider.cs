using UnityEngine;
using UnityEngine.UI;

public class VolumeSliders : MonoBehaviour
{
    public Slider music;
    public Slider sfx;

    void Awake()
    {
        if (music != null)
            music.onValueChanged.AddListener(v => { if (AudioManager.I != null) AudioManager.I.SetMusicVolume(v); });

        if (sfx != null)
            sfx.onValueChanged.AddListener(v =>
            {
                if (AudioManager.I != null) AudioManager.I.SetSfxVolume(v);
                AudioManager.UiHover();   // pang-test ng lakas
            });
    }

    void OnEnable()
    {
        if (AudioManager.I == null) return;
        if (music != null) music.SetValueWithoutNotify(AudioManager.I.musicVolume);
        if (sfx != null) sfx.SetValueWithoutNotify(AudioManager.I.sfxVolume);
    }
}