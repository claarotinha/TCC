using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public GameObject painelCreditos;
    public GameObject painelConfiguracoes;

    public void AbrirCreditos()
    {
        AudioManager.PlayMenuButton();
        painelCreditos.SetActive(true);
    }

    public void FecharCreditos()
    {
        AudioManager.PlayMenuButton();
        painelCreditos.SetActive(false);
    }

    public void AbrirConfiguracoes()
    {
        AudioManager.PlayMenuButton();
        painelConfiguracoes.SetActive(true);
    }

    public void FecharConfiguracoes()
    {
        AudioManager.PlayMenuButton();
        painelConfiguracoes.SetActive(false);
    }

    public void SairJogo()
    {
        AudioManager.QuitWithMenuButton();
    }
}