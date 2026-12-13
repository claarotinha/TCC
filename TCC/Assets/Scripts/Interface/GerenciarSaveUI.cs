using UnityEngine;

public class GerenciarSaveUI : MonoBehaviour
{
    [Header("Painel de confirmação")]
    [SerializeField] private GameObject painelConfirmacao;

    [Header("Sistema de Save")]
    [SerializeField] private ContinueGameController continueController;

    // Chamado pelo BtnContinuar.
    public void AbrirConfirmacao()
    {
        if (painelConfirmacao == null)
        {
            Debug.LogError("GerenciarSaveUI: PainelConfirmarExclusao não foi configurado!", this);
            return;
        }

        painelConfirmacao.SetActive(true);
    }

    public void CancelarExclusao()
    {
        if (painelConfirmacao != null)
            painelConfirmacao.SetActive(false);
    }

    public void ConfirmarExclusao()
    {
        if (continueController == null)
        {
            Debug.LogError("GerenciarSaveUI: ContinueGameController não foi configurado!", this);
            return;
        }

        continueController.ApagarSave();

        if (painelConfirmacao != null)
            painelConfirmacao.SetActive(false);
    }
}
