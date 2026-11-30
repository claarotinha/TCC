using UnityEngine;

public sealed class CurraisAudioSettings : ScriptableObject
{
    [SerializeField, Range(0f, 1f)]
    [Tooltip("Volume máximo do jogo para todos os jogadores.")]
    private float volumeGeralDoJogo = 0.7f;

    public float VolumeGeralDoJogo => volumeGeralDoJogo;
}
