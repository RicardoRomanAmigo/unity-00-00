using System.Collections;
using UnityEngine;


public class AudioManager : MonoBehaviour
{
    [SerializeField] AudioSource masterSource;
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource sfxSource;
    [SerializeField] AudioSource uISource;
    [SerializeField] float fadeDuration = 0.5f;
    [SerializeField] private bool useUnscaledTime = false;

    float masterVolume = 1.0f;
    float musicVolume = 1.0f;
    float sfxVolume = 1.0f;
    float uIVolume = 1.0f;
    float elevatorVolume = 1.0f;

    private Coroutine fadeRoutine;
    private float targetVolume = 1f;

    public float MasterVolume { get; set; }
    public float MusicVolume { get; set; }
    public float SfxVolume { get; set; }
    public float UIVolume { get; set; }
    
    public static AudioManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Cargar valores guardados
        NewMasterVolume(PlayerPrefs.GetFloat("MasterVolume", 1f));
        NewMusicVolume(PlayerPrefs.GetFloat("MusicVolume", 1f));
        NewSfxVolume(PlayerPrefs.GetFloat("SfxVolume", 1f));
        NewUIVolume(PlayerPrefs.GetFloat("UIVolume", 1f));
    }

    //Reproduccion musica y sonidos
    public void PlayMusic(AudioClip clip, bool loop = true)
    {

        if (!musicSource || !clip) return;

        if (musicSource.isPlaying) musicSource.Stop();

        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.volume = 0f;
        musicSource.Play();

        targetVolume = Mathf.Clamp01(MusicVolume);
        StartFadeTo(targetVolume, musicSource);
    }

    public void PlayMusic(AudioClip clip, float volume, bool loop = true)
    {

        if (!musicSource || !clip) return;

        if (musicSource.isPlaying) musicSource.Stop();

        musicSource.clip = clip;
        musicSource.loop = loop;
        musicSource.volume = 0f;
        musicSource.Play();

        targetVolume = Mathf.Clamp01(volume);
        StartFadeTo(targetVolume, musicSource);
    }

    public void SetMute(bool state, string volumeParameter )
    {
        switch (volumeParameter)
        {
            case "MasterVolume":
                if (masterSource) masterSource.mute = state;
                break;

            case "MusicVolume":
                if (musicSource) musicSource.mute = state;
                break;

            case "SfxVolume":
                if (sfxSource) sfxSource.mute = state;
                break;

            case "UIVolume":
                if (uISource) uISource.mute = state;
                break;
        }

    }

    public void StopMusic()
    {
        if (!musicSource) return;
        StartFadeTo(0f, musicSource, () => musicSource.Stop());   // 1 fade (out)
    }

    

    public void PauseMusic()
    {
        if (!musicSource || !musicSource.isPlaying) return;
        StartFadeTo(0f, musicSource, () => musicSource.Pause());
    }

    public void ResumeMusic()
    {
        if (!musicSource || musicSource.clip == null) return;
        if (!musicSource.isPlaying) musicSource.UnPause();
        musicSource.volume = 0f;
        StartFadeTo(targetVolume, musicSource);
    }

    public void PlaySfx(AudioClip clip)
    {
        sfxSource.PlayOneShot(clip, SfxVolume);
    }

    public void PlaySfx(AudioClip clip, float volume)
    {
        sfxSource.PlayOneShot(clip, volume);
    }

    public void PlaySfx(AudioClip clip, float volume, bool loop)
    {
        sfxSource.loop = loop;
        sfxSource.PlayOneShot(clip, volume);
    }

    public void StopSfx() { sfxSource.Stop(); }

    public void PlayUi(AudioClip clip, float volume)
    {
        uISource.PlayOneShot(clip, volume);
    }

    //Control volumen
    public void NewMasterVolume(float volume)
    {
        MasterVolume = volume;
        masterSource.volume = volume;
        PlayerPrefs.SetFloat("MasterVolume", volume);
    }

    public void NewMusicVolume(float volume)
    {
        MusicVolume = volume;
        musicSource.volume = volume;
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void NewSfxVolume(float volume)
    {
        SfxVolume = volume;
        sfxSource.volume = volume;
        PlayerPrefs.SetFloat("SfxVolume", volume);
    }

    public void NewUIVolume(float volume)
    {
        UIVolume = volume;
        uISource.volume = volume;
        PlayerPrefs.SetFloat("UIVolume", volume);
    }

    void StartFadeTo(float to, AudioSource source, System.Action onDone = null)
    {
        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeTo(to, source, onDone));
    }

    IEnumerator FadeTo(float to, AudioSource source, System.Action onDone)
    {
        float from = source.volume;
        float t = 0f, dur = Mathf.Max(0f, fadeDuration);

        if (Mathf.Approximately(from, to) || dur == 0f)
        {
            source.volume = to; onDone?.Invoke(); yield break;
        }

        while (t < dur)
        {
            t += Time.deltaTime;
            source.volume = Mathf.Lerp(from, to, t / dur);
            yield return null;
        }
        source.volume = to;
        onDone?.Invoke();
        fadeRoutine = null;
    }
}

