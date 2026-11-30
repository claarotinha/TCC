using System;
using UnityEngine;

public sealed class CurraisAudioSettings : ScriptableObject
{
    [SerializeField, Range(0f, 1f)]
    [Tooltip("Volume máximo do jogo para todos os jogadores.")]
    private float volumeGeralDoJogo = 0.7f;

    [Serializable]
    public sealed class VolumePorSom
    {
        public string som;
        [Range(0f, 1f)] public float volume = 1f;
    }

    [Serializable]
    public sealed class VolumePorCena
    {
        public string cena;
        [Range(0f, 1f)] public float trilhaPrincipal = 1f;
        [Range(0f, 1f)] public float radio = 1f;
        [Range(0f, 1f)] public float volumeDosEfeitos = 1f;
        public VolumePorSom[] trilhasEspeciais;
        public VolumePorSom[] efeitos;

        public float VolumeTrilhaEspecial(string nome) => VolumeDoSom(trilhasEspeciais, nome);
        public float VolumeEfeito(string nome) => volumeDosEfeitos * VolumeDoSom(efeitos, nome);

        private static float VolumeDoSom(VolumePorSom[] sons, string nome)
        {
            if (sons != null)
                foreach (VolumePorSom som in sons)
                    if (som != null && som.som == nome) return som.volume;
            return 1f;
        }
    }

    [SerializeField] private VolumePorCena[] volumesPorCena;

    public VolumePorCena BuscarCena(string nome)
    {
        if (volumesPorCena != null)
            foreach (VolumePorCena perfil in volumesPorCena)
                if (perfil != null && perfil.cena == nome) return perfil;
        return null;
    }

    public float VolumeGeralDoJogo => volumeGeralDoJogo;
}
