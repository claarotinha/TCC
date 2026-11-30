using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Events;
using UnityEngine.UI;

public sealed partial class AudioManager
{
    private CurraisEffectsCatalog effectsCatalog;
    private AudioSource oneShots, sceneOneShots, ambience, footsteps, typing;
    private string ambienceName;
    private bool MuteCrowdDuringMoment =>
        ambienceName == "murmuro" && UsesSoftMomentTransition(activeMoment);
    private string footstepsName;
    private float lastItemSoundTime = -1f;
    private string lastItemSound;

    public static void PlayMenuButton() => PlayItem("botao", 0.55f);

    private bool quitting;

    public static void QuitWithMenuButton()
    {
        if (instance == null)
        {
            Application.Quit();
            return;
        }

        if (instance.quitting) return;
        instance.quitting = true;
        PlayMenuButton();
        instance.StartCoroutine(instance.QuitAfterMenuSound());
    }

    private IEnumerator QuitAfterMenuSound()
    {
        AudioClip clip = effectsCatalog != null ? effectsCatalog.botao : null;
        if (clip != null) yield return new WaitForSecondsRealtime(clip.length);
        Application.Quit();
        quitting = false;
    }


    public static void BindMenuButton(Button button, UnityAction action)
    {
        button.onClick.RemoveListener(PlayMenuButton);
        button.onClick.AddListener(PlayMenuButton);
        button.onClick.AddListener(action);
    }

    public static void UnbindMenuButton(Button button, UnityAction action)
    {
        button.onClick.RemoveListener(PlayMenuButton);
        button.onClick.RemoveListener(action);
    }

    private void InitializeEffects()
    {
        effectsCatalog = Resources.Load<CurraisEffectsCatalog>("CurraisEffectsCatalog");
        oneShots = gameObject.AddComponent<AudioSource>();
        sceneOneShots = gameObject.AddComponent<AudioSource>();
        sceneOneShots.playOnAwake = false;
        ambience = gameObject.AddComponent<AudioSource>();
        oneShots.playOnAwake = ambience.playOnAwake = false;
        oneShots.spatialBlend = ambience.spatialBlend = 0f;
        ambience.loop = true;
        footsteps = gameObject.AddComponent<AudioSource>();
        footsteps.playOnAwake = false;
        footsteps.loop = true;
        typing = gameObject.AddComponent<AudioSource>();
        typing.playOnAwake = false;
        typing.loop = true;
        if (effectsCatalog != null) typing.clip = effectsCatalog.giz;
        if (effectsCatalog == null)
            Debug.LogError("CURRAIS: catálogo de efeitos ausente em Assets/Resources.");
    }

    private void ChangeAmbience(Scene scene)
    {
        sceneOneShots.Stop();
        StopTyping();
        StopAmbience();
        SetFootsteps(false, false);
        if (scene.name == "Cutscene")
            PlayAmbience("vento");
        else if (scene.name == "CaminhoParaCasa") PlayAmbience("criancaCidade");
    }

    public static void SetFootsteps(bool moving, bool running)
    {
        if (instance == null || instance.effectsCatalog == null) return;
        AudioSource source = instance.footsteps;
        if (!moving)
        {
            if (source.isPlaying) source.Stop();
            return;
        }

        AudioClip clip = running ? instance.effectsCatalog.corrida : instance.effectsCatalog.passos;
        if (clip == null || (source.isPlaying && source.clip == clip)) return;
        source.clip = clip;
        instance.footstepsName = running ? "corrida" : "passos";
        source.volume = 0.28f * AudioVolumeChannel.EffectsVolume * instance.EffectVolume(instance.footstepsName);
        source.Play();
    }

    public static void Play(string name, float gain = 1f, AudioClip fallback = null, bool stopOnSceneChange = false)
    {
        if (instance == null) { Debug.LogWarning("CURRAIS AUDIO: controlador de efeitos nao inicializado: " + name); return; }
        if (instance.effectsCatalog == null) { Debug.LogWarning("CURRAIS AUDIO: catálogo ausente ao tocar: " + name); return; }
        AudioClip clip = instance.Resolve(name) ?? fallback;
        if (clip == null) { Debug.LogWarning("CURRAIS AUDIO: efeito sem AudioClip: " + name); return; }
        AudioSource source = stopOnSceneChange ? instance.sceneOneShots : instance.oneShots;
        source.volume = AudioVolumeChannel.EffectsVolume;
        source.PlayOneShot(clip, Mathf.Clamp01(gain * instance.EffectVolume(name)));
    }

    // Evita o mesmo som duplicado quando dois sistemas notificam a mesma interacao no mesmo frame.
    public static void PlayItem(string name, float gain = 0.65f)
    {
        if (instance == null || instance.effectsCatalog == null) return;
        if (instance.lastItemSound == name && Time.unscaledTime - instance.lastItemSoundTime < 0.08f) return;
        instance.lastItemSound = name;
        instance.lastItemSoundTime = Time.unscaledTime;
        Play(name, gain);
    }

    public static void PlayTyping()
    {
        if (instance == null || instance.typing.clip == null) return;
        instance.typing.volume = 0.65f * AudioVolumeChannel.EffectsVolume * instance.EffectVolume("giz");
        if (!instance.typing.isPlaying) instance.typing.Play();
    }

    public static void StopTyping()
    {
        if (instance != null) instance.typing.Stop();
    }

    public static void PlayAmbience(string name, AudioClip fallback = null)
    {
        if (instance == null || instance.effectsCatalog == null) return;
        AudioClip clip = instance.Resolve(name) ?? fallback;
        if (clip == null || (instance.ambienceName == name && instance.ambience.isPlaying)) return;
        instance.ambienceName = name;
        instance.ambience.Stop();
        instance.ambience.clip = clip;
        instance.ambience.volume = 0.24f * AudioVolumeChannel.EffectsVolume * instance.EffectVolume(name) * instance.BackgroundMix;
        instance.ambience.mute = instance.MuteCrowdDuringMoment;
        instance.ambience.Play();
    }

    public static void StopAmbience(string name = null)
    {
        if (instance == null || (name != null && instance.ambienceName != name)) return;
        instance.ambienceName = null;
        instance.ambience.Stop();
    }

    private void UpdateEffects()
    {
        sceneOneShots.volume = oneShots.volume = AudioVolumeChannel.EffectsVolume;
        if (typing.isPlaying)
            typing.volume = 0.65f * AudioVolumeChannel.EffectsVolume * EffectVolume("giz");
        if (footsteps.isPlaying)
            footsteps.volume = 0.28f * AudioVolumeChannel.EffectsVolume * EffectVolume(footstepsName);
        if (ambience != null && ambience.isPlaying)
        {
            ambience.mute = MuteCrowdDuringMoment;
            ambience.volume = 0.24f * AudioVolumeChannel.EffectsVolume * EffectVolume(ambienceName) * BackgroundMix;
        }
    }

    private AudioClip Resolve(string name)
    {
        switch (name)
        {
            case "arvore": return effectsCatalog.arvore;
            case "choro": return effectsCatalog.choroMenino;
            case "bola": return effectsCatalog.bola;
            case "fotografia": return effectsCatalog.fotografia;
            case "folhaVelha": return effectsCatalog.folhaVelha;
            case "caixa": return effectsCatalog.caixa;
            case "cadeado": return effectsCatalog.cliqueCadeado;
            case "senha": return effectsCatalog.erroSenha;
            case "bau": return effectsCatalog.bau;
            case "porta": return effectsCatalog.porta;
            case "galho": return effectsCatalog.galho;
            case "folhas": return effectsCatalog.folhas;
            case "passaro": return effectsCatalog.passaro;
            case "estilingue": return effectsCatalog.estilingue;
            case "faca": return effectsCatalog.faca;
            case "comer": return effectsCatalog.comer;
            case "espelho": return effectsCatalog.espelho;
            case "vento": return effectsCatalog.vento;
            case "agua": return effectsCatalog.agua;
            case "guardas": return effectsCatalog.passosGuardas;
            case "porco": return effectsCatalog.pig;
            case "porco2": return effectsCatalog.pig2;
            case "lavagem": return effectsCatalog.lavagem;
            case "tosse": return effectsCatalog.tosse;
            case "murmuro": return effectsCatalog.murmuro;
            case "bento": return effectsCatalog.bento;
            case "escrita": return effectsCatalog.escrita;
            case "clique": return effectsCatalog.clique;
            case "botao": return effectsCatalog.botao;
            case "inventarioErro": return effectsCatalog.inventarioErro;
            case "inventarioCombinar": return effectsCatalog.inventarioCombinar;
            case "voz": return effectsCatalog.voz;
            case "sino": return effectsCatalog.escolaSino;
            case "criancas": return effectsCatalog.escolaCriancas;
            case "giz": return effectsCatalog.giz;
            case "chave": return effectsCatalog.chave;
            case "abrirBau": return effectsCatalog.abrirBau;
            case "folhaNova": return effectsCatalog.folhaNova;
            case "tosseMulher": return effectsCatalog.tosseMulher;
            case "aveAmbiente": return effectsCatalog.aveAmbiente;
            case "criancaCidade": return effectsCatalog.criancaCidade;
            case "criancasBrincando": return effectsCatalog.criancasBrincando;
            case "blop": return effectsCatalog.blop;
            case "erroCombinacao": return effectsCatalog.erroCombinacao;
            case "aguaEstrada": return effectsCatalog.aguaEstrada;
            case "arvoreEstrada": return effectsCatalog.arvoreEstrada;
            default: return null;
        }
    }
}
