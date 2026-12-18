// https://www.youtube.com/watch?v=QuXqyHpquLg&t=23s
using UnityEngine;

public class AudioManger : MonoBehaviour
{
    public static AudioManger instance;

    [Header("Sources")]
    [SerializeField] public AudioSource sfxSource;
    [SerializeField] public AudioSource musicSource;

    [Header("SFX")]
    public float sfxVolume = 1.0f;
    [SerializeField] private AudioClip[] bonk;
    [SerializeField] private AudioClip pickup;
    [SerializeField] private AudioClip takeTemp;

    [Header("Music")]
    public float musicVolume = 1.0f;
    [SerializeField] private AudioClip mainMenu;
    [SerializeField] private AudioClip level;


    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void Start()
    {
        float musicVolume = PlayerPrefs.GetFloat("MusicVolume", 1.0f);
        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1.0f);
        AudioManger.instance.SetMusicVolume(musicVolume);
        AudioManger.instance.setSFXVolume(sfxVolume);
    }

    public void Bonk()
    {
        if (bonk.Length == 0)
        {
            Debug.LogWarning("No bonk audio clips assigned.");
            return;
        }

        int randomIndex = Random.Range(0, bonk.Length);
        PlaySFX(bonk[randomIndex]);
    }

    public void Pickup()
    {
        PlaySFX(pickup);
    }

    public void TakeTemp()
    {
        PlaySFX(takeTemp);
    }

    public void setSFXVolume(float volume)
    {
        sfxSource.volume = volume;
    }

    void PlaySFX(AudioClip audio)
    {
        sfxSource.clip = audio;
        sfxSource.Play();
    }

    public void PlayMainMenuMusic()
    {
        PlayMusic(mainMenu);
    }

    public void SetMusicVolume(float volume)
    {
        musicSource.volume = volume;
    }

    void PlayMusic(AudioClip audio)
    {
        musicSource.clip = audio;
        musicSource.Play();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
