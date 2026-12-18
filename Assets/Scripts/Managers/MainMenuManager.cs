using UnityEngine;

public class MainMenuManager : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (AudioManger.instance == null)
        {
            Debug.LogError("AudioManager instance is null. Make sure the AudioManager script is attached to a GameObject in the scene.");
            return;
        }
        if (AudioManger.instance != null && !AudioManger.instance.musicSource.isPlaying)
        {
            AudioManger.instance.PlayMainMenuMusic();
        }
    }
}
