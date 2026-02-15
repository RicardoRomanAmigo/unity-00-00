using System;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class POptionsController : MonoBehaviour
{
    [SerializeField] private AudioClip buttonClickSound;
    [SerializeField] private GameManager gameManager;
    

    [Header("Sliders")]
    [SerializeField] private Slider masterVolumeSlider;
    [SerializeField] private Slider musicVolumeSlider;
    [SerializeField] private Slider sfxVolumeSlider;
    [SerializeField] private Slider uIVolumeSlider;

    [Header("Toggles")]
    [SerializeField] private Toggle masterToggle;
    [SerializeField] private Toggle musicToggle;
    [SerializeField] private Toggle sfxToggle;
    [SerializeField] private Toggle uiToggle;

    [Header("References")]
    [SerializeField] private string masterVolumeParameter = "MasterVolume";
    [SerializeField] private string musicVolumeParameter = "MusicVolume";
    [SerializeField] private string sfxVolumeParameter = "SfxVolume";
    [SerializeField] private string uiVolumeParameter = "UIVolume";

    [SerializeField] private AudioMixer audioMixer;

    public event Action OnFinishControlsToMenu;

    private void Start()
    {
        var audio = AudioManager.Instance;
 
        musicVolumeSlider.value = audio.MusicVolume;
        sfxVolumeSlider.value = audio.SfxVolume;
        uIVolumeSlider.value = audio.UIVolume;

        musicVolumeSlider.onValueChanged.AddListener(audio.NewMusicVolume);
        sfxVolumeSlider.onValueChanged.AddListener(audio.NewSfxVolume);
        uIVolumeSlider.onValueChanged.AddListener(audio.NewUIVolume);

        musicToggle.isOn = true;
        audio.SetMute(false, musicVolumeParameter);
        sfxToggle.isOn = true;
        audio.SetMute(false, sfxVolumeParameter);
        uiToggle.isOn = true;
        audio.SetMute(false, uiVolumeParameter);

        musicToggle.onValueChanged.AddListener(isOn => audio.SetMute(!isOn, musicVolumeParameter));
        sfxToggle.onValueChanged.AddListener(isOn => audio.SetMute(!isOn, sfxVolumeParameter));
        uiToggle.onValueChanged.AddListener(isOn => audio.SetMute(!isOn, uiVolumeParameter));
    }


    public void OnBackButtonPressed()
    {
        AudioManager.Instance.PlaySfx(buttonClickSound);
        OnFinishControlsToMenu?.Invoke();
    }
}
