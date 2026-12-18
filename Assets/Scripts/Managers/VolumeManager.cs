using UnityEngine;
using UnityEngine.UI;

public class VolumeManager : MonoBehaviour
{

    [SerializeField] private Slider musicSlider;
    [SerializeField] private Slider sfxSlider;
    private void Awake()
    {
        if (AudioManger.instance == null)
        {
            Debug.LogError("AudioManager instance is null. Make sure the AudioManager script is attached to a GameObject in the scene.");
            return;
        }
    }

    private void Start()
    {
        float musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1.0f);
        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1.0f);

        musicSlider.value = musicVolume;
        sfxSlider.value = sfxVolume;
        AudioManger.instance.SetMusicVolume(musicVolume);
        AudioManger.instance.setSFXVolume(sfxVolume);

        musicSlider.onValueChanged.AddListener(OnMusicVolumeChanged);
        sfxSlider.onValueChanged.AddListener(OnSFXVolumeChanged);
    }

    public void OnMusicVolumeChanged(float volume)
    {
        AudioManger.instance.SetMusicVolume(volume);
        PlayerPrefs.SetFloat("MusicVolume", volume);
        PlayerPrefs.Save();
    }

    public void OnSFXVolumeChanged(float volume)
    {
        AudioManger.instance.setSFXVolume(volume);
        PlayerPrefs.SetFloat("SFXVolume", volume);
        PlayerPrefs.Save();
    }


}
