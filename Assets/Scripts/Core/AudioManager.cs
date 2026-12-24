using System.Collections.Generic;
using UnityEngine;

public enum SFX {
    Click,
    GameOver, Door, Pickup,
    Sprint, Slash, Start
}

public class AudioManager : MonoBehaviour {

    public static AudioManager Instance { get; private set; }

    [Header("Sources")]
    [SerializeField] private AudioSource sfxSource;
    [SerializeField] private AudioSource musicSource;

    [Header("Clips")]
    [SerializeField] private AudioClip click;
    [SerializeField] private AudioClip gameOver;
    [SerializeField] private AudioClip door;
    [SerializeField] private AudioClip start;
    [SerializeField] private AudioClip pickup;
    [SerializeField] private AudioClip sprint;
    [SerializeField] private AudioClip slash;

    private Dictionary<SFX, AudioClip> sfxDict;

    private float musicVolume;
    private float sfxVolume;

    private void Awake() {
        if (Instance != null) {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        LoadVolumes();
        BuildSFXDict();
    }

    private void LoadVolumes() {
        sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 1f);
        musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.25f);

        sfxSource.volume = sfxVolume;
        musicSource.volume = musicVolume;
    }

    private void BuildSFXDict() {
        sfxDict = new Dictionary<SFX, AudioClip> {
            { SFX.Click, click },
            { SFX.GameOver, gameOver },
            { SFX.Door, door },
            { SFX.Pickup, pickup },
            { SFX.Sprint, sprint },
            { SFX.Slash, slash },
            { SFX.Start, start }
        };
    }

    public void PlaySFX(SFX sound) {
        if (sfxDict.TryGetValue(sound, out var clip)) sfxSource.PlayOneShot(clip);
    }

    public void StopSFX() => sfxSource.Stop();

    public void PlayMusic(AudioClip clip, bool loop = true) {
        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.Play();
    }

    public void StopMusic() => musicSource.Stop();

    public void PauseMusic() => musicSource.Pause();

    public void ResumeMusic() => musicSource.UnPause();

    public void SetMusicVolume(float value) {
        musicVolume = value;
        musicSource.volume = value;
        PlayerPrefs.SetFloat("MusicVolume", value);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float value) {
        sfxVolume = value;
        sfxSource.volume = value;
        PlayerPrefs.SetFloat("SFXVolume", value);
        PlayerPrefs.Save();
    }

    public float GetSFXVolume() => sfxVolume;

    public float GetMusicVolume() => musicVolume;
}
