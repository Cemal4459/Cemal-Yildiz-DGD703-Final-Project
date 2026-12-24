using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MenuSettings : MonoBehaviour
{
    [SerializeField] private Slider volume;
    [SerializeField] private TMP_Text volumeLabel;
    [SerializeField] private Toggle music;
    [SerializeField] private TMP_Dropdown quality;
    [SerializeField] private AudioSource menuMusic;

    private float lastTick;

    private const string VolumeKey = "ShadowHop.Volume";
    private const string MusicKey = "ShadowHop.Music";
    private const string QualityKey = "ShadowHop.QualityLevel";

    private void Awake()
    {
        int level = Mathf.Clamp(PlayerPrefs.GetInt(QualityKey, QualitySettings.GetQualityLevel()),
            0, QualitySettings.names.Length - 1);
        quality.ClearOptions();
        quality.AddOptions(new List<string>(QualitySettings.names));
        quality.SetValueWithoutNotify(level);
        if (level != QualitySettings.GetQualityLevel())
            QualitySettings.SetQualityLevel(level);

        volume.SetValueWithoutNotify(Mathf.Clamp01(PlayerPrefs.GetFloat(VolumeKey, 0.7f)));
        music.SetIsOnWithoutNotify(PlayerPrefs.GetInt(MusicKey, 1) != 0);
        ApplyVolume(volume.value);
        menuMusic.mute = !music.isOn;
        menuMusic.Play();

        volume.onValueChanged.AddListener(value =>
        {
            ApplyVolume(value);
            PlayerPrefs.SetFloat(VolumeKey, value);
            if (Time.unscaledTime - lastTick > 0.07f)
            {
                lastTick = Time.unscaledTime;
                Sfx.Play("hover", 0.8f + value * 0.8f);
            }
        });
        music.onValueChanged.AddListener(enabledMusic =>
        {
            menuMusic.mute = !enabledMusic;
            PlayerPrefs.SetInt(MusicKey, enabledMusic ? 1 : 0);
            Sfx.Play(enabledMusic ? "pop" : "undo");
        });
        quality.onValueChanged.AddListener(index =>
        {
            QualitySettings.SetQualityLevel(index);
            PlayerPrefs.SetInt(QualityKey, index);
            Sfx.Play("click");
        });
    }

    private void ApplyVolume(float value)
    {
        AudioListener.volume = value;
        volumeLabel.text = Mathf.RoundToInt(value * 100f) + "%";
    }
}
