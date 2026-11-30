using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class QuartoBaguncaDoor : MonoBehaviour
{
    private static int lastClickFrame = -1;
    private static bool unlocked;
    private static GameObject openedPanel;

    public static bool Unlocked => GameProgress.Instance != null
        ? GameProgress.Instance.Data.quartinhoUnlocked
        : unlocked;

    public static void ResetSession() => ResetState();
    public static bool IsPanelOpen => openedPanel != null && openedPanel.activeInHierarchy;

    [Header("Visual após destravar") ]
    [SerializeField] private GameObject openedVisual;

    [Header("Painel de confirmação")]
    public GameObject confirmPanel;
    public TMP_Text confirmText;
    public Button buttonSim;
    public Button buttonNao;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        unlocked = false;
        lastClickFrame = -1;
        openedPanel = null;
    }

    private void Start()
    {
        if (confirmPanel != null)
            confirmPanel.SetActive(false);
        AtualizarVisual();
    }

    private void Update() => AtualizarVisual();

    private void AtualizarVisual()
    {
        if (openedVisual != null && openedVisual.activeSelf != Unlocked)
            openedVisual.SetActive(Unlocked);
    }

    private void OnMouseEnter()
    {
        if (!PauseHelper.BlockInput() && CursorManager.Instance != null)
            CursorManager.Instance.SetLupa();
    }

    private void OnMouseExit()
    {
        if (CursorManager.Instance != null)
            CursorManager.Instance.SetNormal();
    }

    public bool TryHandleClick()
    {
        if (lastClickFrame == Time.frameCount)
            return false;

        lastClickFrame = Time.frameCount;
        return true;
    }

    public void AbrirConfirmacao()
    {
        if (!Unlocked)
        {
            ExamineObject examine = GetComponent<ExamineObject>();
            if (examine != null)
                examine.ShowMessage("Esse quarto está trancado.");
            return;
        }

        if (confirmPanel == null || confirmText == null ||
            buttonSim == null || buttonNao == null)
            return;

        AudioManager.PlayItem("blop", 0.4f);
        confirmPanel.SetActive(true);
        openedPanel = confirmPanel;

        buttonSim.onClick.RemoveAllListeners();
        buttonNao.onClick.RemoveAllListeners();

        TMP_Text noText = buttonNao.GetComponentInChildren<TMP_Text>();

        confirmText.text = "Quer entrar no quartinho?";
        buttonSim.gameObject.SetActive(true);
        buttonNao.gameObject.SetActive(true);

        if (noText != null)
            noText.text = "Não";

        AudioManager.BindMenuButton(buttonSim, EntrarNoQuartinho);

        AudioManager.BindMenuButton(buttonNao, FecharConfirmacao);
    }

    // Este método será chamado pelo Item Use Target ao receber a chave.
    public void Unlock()
    {
        unlocked = true;
        AudioManager.PlayItem("chave", 0.7f);
        AudioManager.PlayItem("porta", 0.65f);
        GameProgress.Instance?.UnlockQuartinho();
        AtualizarVisual();
        FecharConfirmacao();
    }

    private void EntrarNoQuartinho()
    {
        if (!Unlocked) return;
        // A confirmação da porta não pode continuar bloqueando a nova cena.
        FecharConfirmacao();
        ExamineObject.HideCurrentPanel();
        InventoryTabController.Instance?.Close();
        SceneManager.LoadScene("Quartinho");
    }

    private void OnDisable()
    {
        if (openedPanel != confirmPanel) return;
        if (confirmPanel != null) confirmPanel.SetActive(false);
        openedPanel = null;
    }

    private void FecharConfirmacao()
    {
        if (confirmPanel != null)
            confirmPanel.SetActive(false);

        if (openedPanel == confirmPanel)
            openedPanel = null;

        InvestigationGuard.BlockCurrentClick();
    }
}

