using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public void SaveSettings()
    {
        PlayerPrefs.SetFloat("MusicVolume", AudioManger.instance.musicSource.volume);
        PlayerPrefs.SetFloat("SFXVolume", AudioManger.instance.sfxSource.volume);

        PlayerPrefs.Save();
    }

    public void LoadSettings()
    {
        AudioManger.instance.musicSource.volume = PlayerPrefs.GetFloat("MusicVolume", 1.0f);
        AudioManger.instance.sfxSource.volume = PlayerPrefs.GetFloat("SFXVolume", 1.0f);
    }

}