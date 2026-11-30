using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Trilhas persistentes e momentos narrativos, sem duplicar AudioSources entre cenas.</summary>
public sealed partial class AudioManager : MonoBehaviour
{
    private static AudioManager instance;
    private const string MasterVolumeKey = "MasterVolume";
    private CurraisAudioSettings audioSettings;
    private CurraisAudioSettings.VolumePorCena sceneVolume;

    private float BackgroundVolume => backgroundGain * AudioVolumeChannel.MusicVolume * (sceneVolume?.trilhaPrincipal ?? 1f);
    private float RadioVolume => 0.65f * AudioVolumeChannel.MusicVolume * (sceneVolume?.radio ?? 1f);
    private float MomentVolume => momentGain * AudioVolumeChannel.MusicVolume * (sceneVolume?.VolumeTrilhaEspecial(activeMoment) ?? 1f);
    private float EffectVolume(string name) => sceneVolume?.VolumeEfeito(name) ?? 1f;

    public static float MasterVolume => Mathf.Clamp01(PlayerPrefs.GetFloat(MasterVolumeKey, 1f));

    public static void SetMasterVolume(float value)
    {
        PlayerPrefs.SetFloat(MasterVolumeKey, Mathf.Clamp01(value));
        if (instance != null) instance.ApplyMasterVolume();
    }

    private void ApplyMasterVolume()
    {
        float projectVolume = audioSettings != null ? audioSettings.VolumeGeralDoJogo : 1f;
        float volume = Mathf.Clamp01(projectVolume) * MasterVolume;
        if (!Mathf.Approximately(AudioListener.volume, volume))
            AudioListener.volume = volume;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (instance == null)
            new GameObject(nameof(AudioManager)).AddComponent<AudioManager>();
    }

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
        audioSettings = Resources.Load<CurraisAudioSettings>("CurraisAudioSettings");
        ApplyMasterVolume();
        InitializeMusic();
        InitializeEffects();
        radio = gameObject.AddComponent<AudioSource>();
        radio.playOnAwake = false;
        radio.loop = true;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (instance != this) return;
        SceneManager.sceneLoaded -= OnSceneLoaded;
        instance = null;
    }

    private void Update()
    {
        ApplyMasterVolume();
        UpdateMusic();
        UpdateEffects();
    }

    private CurraisMusicCatalog musicCatalog;
    private AudioSource background, moment, radio;

    public static bool RadioPlaying => instance != null && instance.radio.isPlaying;

    public static void SetRadio(bool enabled, AudioClip clip = null)
    {
        if (instance == null) return;
        AudioSource source = instance.radio;
        if (!enabled)
        {
            source.Stop();
            source.clip = null;
        }
        else if (clip != null && (!source.isPlaying || source.clip != clip))
        {
            source.clip = clip;
            source.volume = instance.RadioVolume;
            source.Play();
        }
    }
    private Coroutine transition;
    private AudioClip nextTrack;
    private string activeScene;
    private Coroutine sleepFade;
    private float sleepGain = 1f;
    private string activeMoment;
    private float backgroundGain = 0.65f, momentGain = 0.8f;

    private void InitializeMusic()
    {
        musicCatalog = Resources.Load<CurraisMusicCatalog>("CurraisMusicCatalog");
        background = gameObject.AddComponent<AudioSource>();
        moment = gameObject.AddComponent<AudioSource>();
        foreach (var source in new[] { background, moment })
        {
            source.playOnAwake = false;
            source.loop = true;
            source.spatialBlend = 0f;
            source.ignoreListenerPause = false;
        }
        if (musicCatalog == null)
            Debug.LogWarning("CURRAIS: catálogo de músicas ausente em Assets/Resources.");
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Additive) return;
        if (sleepFade != null) StopCoroutine(sleepFade);
        sleepFade = null;
        sleepGain = 1f;
        activeScene = scene.name;
        sceneVolume = audioSettings?.BuscarCena(activeScene);
        ChangeAmbience(scene);
        radio.Stop();
        radio.clip = null;
        activeMoment = null;
        moment.Stop();
        moment.clip = null;
        if (musicCatalog == null) return;
        AudioClip desired = SceneTrack(scene.name);
        if (activeScene == "MenuPrincipal" || activeScene == "AvisoInicial" || activeScene == "Seca")
        {
            SetBackgroundImmediately(desired);
            return;
        }
        if (transition != null && desired == nextTrack) return;
        if (transition == null && desired == background.clip) return;
        if (transition != null) StopCoroutine(transition);
        nextTrack = desired;
        transition = StartCoroutine(ChangeBackground(desired, activeScene == "Estrada" ? 1.8f : 0.7f));
    }

    public static void FadeForSeca()
    {
        if (instance == null || instance.sleepFade != null) return;
        instance.sleepFade = instance.StartCoroutine(instance.FadeSleepingAudio());
    }

    private IEnumerator FadeSleepingAudio()
    {
        const float duration = 2f;
        float elapsed = 0f;
        while (elapsed < duration)
        {
            if (!UniversalPauseManager.IsPaused)
                elapsed += Time.unscaledDeltaTime;
            sleepGain = 1f - Mathf.Clamp01(elapsed / duration);
            yield return null;
        }
        SetBackgroundImmediately(null);
        radio.Stop();
        radio.clip = null;
        sleepFade = null;
    }

    public static void PlaySecaArrival()
    {
        if (instance == null || instance.activeScene != "Seca" || instance.musicCatalog == null) return;
        AudioClip clip = instance.musicCatalog.seca;
        if (clip == null || instance.nextTrack == clip) return;
        if (instance.transition != null) instance.StopCoroutine(instance.transition);
        instance.nextTrack = clip;
        instance.transition = instance.StartCoroutine(instance.ChangeBackground(clip, 1.8f));
    }

    public static void PlayIntroOutro()
    {
        if (instance != null && instance.musicCatalog != null && instance.activeScene == "Intro")
            instance.SetBackgroundImmediately(instance.musicCatalog.introducao, loop: false);
    }

    public static double IntroSecondsRemaining
    {
        get
        {
            if (instance == null || instance.musicCatalog == null) return 0d;
            AudioSource source = instance.background;
            AudioClip clip = instance.musicCatalog.introducao;
            if (clip == null || source.clip != clip || source.loop || !source.isPlaying) return 0d;
            return (clip.samples - source.timeSamples) / (double)clip.frequency;
        }
    }

    private void SetBackgroundImmediately(AudioClip clip, bool loop = true)
    {
        if (transition != null) StopCoroutine(transition);
        transition = null;
        nextTrack = clip;
        background.Stop();
        background.loop = loop;
        background.clip = clip;
        background.volume = BackgroundVolume;
        if (clip != null) background.Play();
    }

    private AudioClip SceneTrack(string scene)
    {
        switch (scene)
        {
            case "Splash": return background.clip == musicCatalog.introducao ? background.clip : null;
            case "Cutscene": return musicCatalog.introducao;
            case "Escola": return null; // O sinal e as vozes da escola sao a paisagem sonora desta cena.
            case "MenuPrincipal": return musicCatalog.menu;
            case "CaminhoParaCasa": case "Casa_Manha": case "Quartinho": return musicCatalog.antesB;
            case "Estrada": return musicCatalog.estrada;
            case "Currais": return musicCatalog.currais;
            case "epilogo": return null; // O final é decidido pelo EpilogoSceneController.
            default: return null;
        }
    }

    private IEnumerator ChangeBackground(AudioClip next, float fadeInSeconds = 0.7f)
    {
        float initial = background.volume;
        for (float t = 0; background.isPlaying && t < 0.5f; t += Time.unscaledDeltaTime)
        {
            background.volume = Mathf.Lerp(initial, 0f, t / 0.5f);
            yield return null;
        }
        background.Stop();
        background.loop = true;
        background.clip = next;
        background.volume = 0f;
        if (next != null) background.Play();
        for (float t = 0; t < fadeInSeconds; t += Time.unscaledDeltaTime)
        {
            background.volume = Mathf.Lerp(0f, BackgroundVolume * sleepGain, t / fadeInSeconds);
            yield return null;
        }
        background.volume = BackgroundVolume;
        transition = null;
    }

    public static void SetSecaDepartureGain(float gain)
    {
        if (instance != null && instance.activeScene == "Seca")
            instance.sleepGain = Mathf.Clamp01(gain);
    }

    private void UpdateMusic()
    {
        radio.volume = RadioVolume * sleepGain;
        if (background != null && transition == null)
            background.volume = BackgroundVolume * sleepGain * (moment.isPlaying || RadioPlaying ? 0.22f : 1f);
        if (moment != null && moment.isPlaying)
            moment.volume = MomentVolume;
    }

    public static void PlayMoment(string name)
    {
        if (instance == null || instance.musicCatalog == null) return;
        instance.BeginMoment(name);
    }

    public static void StopMoment(string name)
    {
        if (instance == null || instance.activeMoment != name) return;
        instance.activeMoment = null;
        instance.moment.Stop();
        instance.moment.clip = null;
    }

    public static void PlayEnding(bool carta)
    {
        if (instance == null || instance.musicCatalog == null || instance.activeScene != "epilogo") return;
        instance.BeginMoment(carta ? "finalCarta" : "finalRuim");
    }

    private void BeginMoment(string name)
    {
        AudioClip clip = null;
        switch (name)
        {
            case "fogueira": clip = musicCatalog.fogueira; break;
            case "captura": clip = musicCatalog.captura; break;
            case "funeral": clip = musicCatalog.funeral; break;
            case "negacao": clip = musicCatalog.negacao; break;
            case "finalCarta": clip = musicCatalog.finalCarta; break;
            case "finalRuim": clip = musicCatalog.finalRuim; break;
        }
        if (clip == null) { Debug.LogWarning("CURRAIS: musica nao configurada: " + name); return; }
        if (activeMoment == name && moment.isPlaying) return;
        activeMoment = name;
        moment.Stop();
        moment.clip = clip;
        moment.volume = MomentVolume;
        moment.Play();
    }
}
