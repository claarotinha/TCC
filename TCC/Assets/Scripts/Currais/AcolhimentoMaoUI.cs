using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Painel e ilustração em blocos editáveis no Canvas da cena.
public sealed class AcolhimentoMaoUI : MonoBehaviour
{
    [SerializeField] private RectTransform painel, maoMae, maoMenina;
    [SerializeField] private Image preenchimento;
    [SerializeField] private Image ilustracaoMao;
    [SerializeField] private TMP_Text porcentagem, mensagem;
    private float tempo, esperaFinal;
    public bool Concluido { get; private set; }
    public bool Aberto => gameObject.activeInHierarchy;

    public void Abrir()
    {
        tempo = 0f; esperaFinal = 0f; Concluido = false;
        gameObject.SetActive(true);
        Canvas.ForceUpdateCanvases();
        AtualizarVisual();
    }

    private void Update()
    {
        AjustarPainel();
        if (PauseHelper.BlockInput() || Time.timeScale <= 0f) return;
        if (Concluido)
        {
            esperaFinal += Time.deltaTime;
            if (esperaFinal >= 1.4f) Fechar();
            return;
        }
        if (Input.GetKey(KeyCode.E) || Input.GetMouseButton(0))
            tempo = Mathf.Min(3f, tempo + Time.deltaTime);
        else
            tempo = Mathf.Max(0f, tempo - Time.deltaTime * 0.75f);

        if (tempo >= 3f) { Concluido = true; }
        AtualizarVisual();
    }

    private void AtualizarVisual()
    {
        float progresso = Mathf.Clamp01(tempo / 3f);
        preenchimento.fillAmount = progresso;
        porcentagem.text = Mathf.RoundToInt(progresso * 100f) + "%";
        mensagem.text = Concluido ? "Ainda dói. Mas você não está sozinha." :
            "Segure E ou o botão esquerdo do mouse.\nPode soltar e continuar quando quiser.";
        // Ilustração fixa: o gesto já está acontecendo ao abrir o painel.
        AjustarPainel();
    }

    private void AjustarPainel()
    {
        Rect area = ((RectTransform)transform).rect;
        if (area.width <= 0f || area.height <= 0f) return;
        // O painel de fundo ocupa toda a área disponível da tela.
        painel.anchorMin = Vector2.zero;
        painel.anchorMax = Vector2.one;
        painel.offsetMin = Vector2.zero;
        painel.offsetMax = Vector2.zero;
        painel.localScale = Vector3.one;
    }

    public void Fechar() => gameObject.SetActive(false);
}
