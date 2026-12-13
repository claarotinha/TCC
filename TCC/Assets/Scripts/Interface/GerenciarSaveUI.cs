
using UnityEngine;

public class GerenciarSaveUI : MonoBehaviour
{
    [Header("Painéis")]
    [SerializeField] private GameObject painelGerenciar;
    [SerializeField] private GameObject painelConfirmacao;

    [Header("Sistema de Save Existente")]
    [SerializeField] private ContinueGameController continueController;

    public void AbrirGerenciarProgresso()
    {
        painelGerenciar.SetActive(true);
        painelConfirmacao.SetActive(false);
    }

    public void FecharGerenciarProgresso()
    {
        painelGerenciar.SetActive(false);
        painelConfirmacao.SetActive(false);
    }

    public void AbrirConfirmacao()
    {
        painelConfirmacao.SetActive(true);
    }

    public void CancelarExclusao()
    {
        painelConfirmacao.SetActive(false);
    }

    public void ConfirmarExclusao()
    {
        if (continueController == null)
        {
            Debug.LogError("ContinueGameController não foi configurado!");
            return;
        }

        continueController.ApagarSave();

        painelConfirmacao.SetActive(false);
        painelGerenciar.SetActive(false);
    }
}

