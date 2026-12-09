using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.Audio;

public class SettingsMenu : MonoBehaviour
{
    public static SettingsMenu instance; //the one n only

    public SettingsJuice sliderMusic, sliderSFX, sliderUI, sliderVoice, sliderMaster;
    public Image Juicehead;
    public Sprite happy, bruh;

    public TMP_Text gameVer;

    public TMP_Dropdown qualityDropdown;
    public TMP_Dropdown resolutionDropdown;

    public Toggle FullscreenToggle;
    public Toggle ScreenShakeToggle;

    public Resolution[] resolutions;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }

        resolutions = Screen.resolutions;

        resolutionDropdown.ClearOptions();
        List<string> options = new List<string>();
        int currentResolutionIndex = 0;

        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + "x" + resolutions[i].height;
            options.Add(option);

            if (resolutions[i].width == Screen.currentResolution.width && resolutions[i].height == Screen.currentResolution.height)
            {
                currentResolutionIndex = i;
            }
        }

        resolutionDropdown.AddOptions(options);
        resolutionDropdown.value = PlayerPrefs.GetInt("Resolution", currentResolutionIndex);
        resolutionDropdown.RefreshShownValue();

        string[] names = QualitySettings.names;
        List<string> options2 = new List<string>();
        for (int i = 0; i < names.Length; i++)
        {
            options2.Add(names[i]);
        }
        qualityDropdown.AddOptions(options2);
        qualityDropdown.value = PlayerPrefs.GetInt("Quality", qualityDropdown.options.Count - 1);
        SetQuality(qualityDropdown.value);

        FullscreenToggle.isOn = PlayerPrefs.GetInt("Fullscreen", Screen.fullScreen ? 1 : 0) == 1;
        ScreenShakeToggle.isOn = PlayerPrefs.GetInt("ScreenShake", 1) == 1;

        gameVer.text = "Version: " + Application.version;

        UpdateJuicehead(0);
    }

    void Start()
    {
        sliderMaster.realFill = MusicManager.GetPref(MusicManager.mainVolumeParam);
        sliderMusic.realFill = MusicManager.GetPref(MusicManager.musicVolumeParam);
        sliderSFX.realFill = MusicManager.GetPref(MusicManager.sfxVolumeParam);
        sliderUI.realFill = MusicManager.GetPref(MusicManager.uiVolumeParam);
        sliderVoice.realFill = MusicManager.GetPref(MusicManager.voiceVolumeParam);

        sliderMaster.valChanged.AddListener((woahDude) => { SetMasterVolume(woahDude); });
        sliderMusic.valChanged.AddListener((woahDude) => { SetMusicVolume(woahDude); });
        sliderSFX.valChanged.AddListener((woahDude) => { SetSFXVolume(woahDude); });
        sliderUI.valChanged.AddListener((woahDude) => { SetUIVolume(woahDude); });
        sliderVoice.valChanged.AddListener((woahDude) => { SetVoiceVolume(woahDude); });
    }

    private void SetVolume(AudioMixer mixer, string param, float volume)
    {
        mixer.SetFloat(param, Mathf.Log10(volume) * 20);
    }

    void UpdateJuicehead(float volume)
    {
        float all = MusicManager.GetPref(MusicManager.mainVolumeParam)
            + MusicManager.GetPref(MusicManager.musicVolumeParam)
            + MusicManager.GetPref(MusicManager.sfxVolumeParam)
            + MusicManager.GetPref(MusicManager.uiVolumeParam)
            + MusicManager.GetPref(MusicManager.voiceVolumeParam);

        Juicehead.sprite = (all <= 1f) ? bruh : happy;

        if (volume == 0 || volume == 1) { return; }
        RectTransform trans = Juicehead.GetComponent<RectTransform>();
        trans.anchoredPosition = new Vector3(Random.Range(-95, -97), Random.Range(6, 8), 0);
    }

    void FixedUpdate()
    {
        RectTransform trans = Juicehead.GetComponent<RectTransform>();
        trans.anchoredPosition = Vector3.Lerp(trans.anchoredPosition, new Vector3(-96.3f, 7, 0), 5 * Time.unscaledDeltaTime);
    }

    public void SetMasterVolume(float volume) { MusicManager.SetVolumeMaster(volume); UpdateJuicehead(volume); }
    public void SetMusicVolume(float volume) { MusicManager.SetVolumeMusic(volume); UpdateJuicehead(volume); }
    public void SetSFXVolume(float volume) { MusicManager.SetVolumeSFX(volume); UpdateJuicehead(volume); }
    public void SetUIVolume(float volume) { MusicManager.SetVolumeUI(volume); UpdateJuicehead(volume); }
    public void SetVoiceVolume(float volume) { MusicManager.SetVolumeVoice(volume); UpdateJuicehead(volume); }

    public void SetQuality(int qualityIndex)
    {
        QualitySettings.SetQualityLevel(qualityIndex);
        PlayerPrefs.SetInt("Quality", qualityIndex);
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
    }

    public void SetResolution(int resolutionIndex)
    {
        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
        PlayerPrefs.SetInt("Resolution", resolutionIndex);
    }

    public void SetScreenShake(bool shakeIndex) { PlayerPrefs.SetInt("ScreenShake", shakeIndex ? 1 : 0); }
}
