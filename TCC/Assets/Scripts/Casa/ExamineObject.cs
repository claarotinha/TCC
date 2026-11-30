using UnityEngine;
using TMPro;

public class ExamineObject : MonoBehaviour
{
    public event System.Action Opened;

    [Header("Painel")]
    public GameObject examinePanel;

    [Header("Texto")]
    public TMP_Text examineText;

    [TextArea]
    public string message;

    private bool isShowing = false;
    private bool showingTutorialLupa = false;
    private int lastClosedFrame = -1;
    private int lastOpenedFrame = -1;

    public bool PanelIsOpen => currentObject == this && isShowing && examinePanel != null && examinePanel.activeInHierarchy;

    public bool ClosedThisFrame => lastClosedFrame == Time.frameCount;

    private static ExamineObject currentObject = null;

    private Collider2D myCollider;
    private TutorialInvestigationTrigger investigationTrigger;

    private void Start()
    {
        myCollider = GetComponent<Collider2D>();
        investigationTrigger = GetComponent<TutorialInvestigationTrigger>();

        if (examinePanel != null)
        {
            examinePanel.SetActive(false);
            AddClickDetector();
        }

        if (myCollider == null)
        {
            Debug.LogWarning(
                "ExamineObject: " + gameObject.name +
                " não possui Collider2D.",
                this
            );
        }
    }

    private bool TutorialInvestigationBlocked()
    {
        TutorialManager tutorialManager = TutorialManager.Instance;

        return investigationTrigger != null &&
               !investigationTrigger.IsCryingBoy &&
               tutorialManager != null &&
               tutorialManager.CurrentStep !=
                   TutorialManager.TutorialStep.Investigate;
    }

    private void Update()
    {
        InvestigationGuard.TraceQuartinhoClick();
        // Se a etapa terminou enquanto o mouse estava sobre o objeto,
        // retira imediatamente a lupa.
        if (showingTutorialLupa && TutorialInvestigationBlocked())
        {
            showingTutorialLupa = false;

            if (CursorManager.Instance != null)
                CursorManager.Instance.SetNormal();
        }

        if (!Input.GetMouseButtonDown(0))
            return;

        // O garoto chorando controla o próprio painel.
        if (investigationTrigger != null &&
            investigationTrigger.IsCryingBoy)
            return;

        TutorialManager tutorialManager = TutorialManager.Instance;

        if (tutorialManager != null && tutorialManager.gameObject.scene == gameObject.scene &&
            tutorialManager.CurrentStep <= TutorialManager.TutorialStep.Pause)
        {
#if UNITY_EDITOR
            if (Camera.main != null &&
                myCollider != null &&
                myCollider.OverlapPoint(
                    Camera.main.ScreenToWorldPoint(Input.mousePosition)))
            {
                Debug.Log(
                    "Investigação bloqueada em " + name +
                    ": conclua A/D e Shift primeiro.",
                    this
                );
            }
#endif
            return;
        }

        // Permite fechar uma mensagem que já estava aberta,
        // inclusive quando a etapa de investigação acabou.
        if (currentObject == this &&
            isShowing &&
            examinePanel != null &&
            examinePanel.activeInHierarchy)
        {
            if (Time.frameCount > lastOpenedFrame && !PauseHelper.BlockInput() &&
                TryGetComponent(out SecaCabinetItem cabinet) &&
                InvestigationGuard.TryGetPointerPosition(out Vector2 cabinetPoint) &&
                cabinet.Contains(cabinetPoint) && cabinet.TryCollect())
                return;

            TryCloseCurrentPanelFromPointer();
            return;
        }

        // Os cinco objetos do tutorial só podem ser investigados
        // durante a etapa Investigate. Isso inclui casamari.
        if (TutorialInvestigationBlocked())
            return;

        if (InvestigationGuard.Blocked)
            return;

        if (Camera.main == null || myCollider == null)
            return;

        if (!InvestigationGuard.TryGetPointerPosition(out Vector2 mousePosition))
            return;

        bool isSeca = gameObject.scene.name == "Seca";
        if (!myCollider.OverlapPoint(mousePosition) &&
            !(isSeca && SecaTableVisual.IsTableAt(this, mousePosition)))
            return;

        if (isSeca)
        {
            if (SecaCabinetItem.CoversBackgroundExamine(this, mousePosition)) return;

            if (!TryGetComponent<SecaCabinetItem>(out _))
            {
                SecaMotherReturn mesa = GetComponent<SecaMotherReturn>();
                if (mesa != null && mesa.TryCollectCabaca()) return;

                // A mesa e os coletáveis da Seca recebem o clique antes do cenário.
                if (SecaPreparationItem.HasCollectableAt(mousePosition) ||
                    SecaTableVisual.CoversBackgroundExamine(this, mousePosition)) return;
            }
        }

        QuartoBaguncaDoor door = GetComponent<QuartoBaguncaDoor>();

        if (door != null && !door.TryHandleClick())
            return;

        if (door != null &&
            (MotherDialogue.FalouSobreTrabalho ||
             QuartoBaguncaDoor.Unlocked))
        {
            HidePanel();
            door.AbrirConfirmacao();
            return;
        }

        if (currentObject != null && currentObject != this)
            currentObject.HidePanel();

        ShowPanel();
    }

    private void OnMouseEnter()
    {
        if (TutorialInvestigationBlocked() ||
            InvestigationGuard.Blocked)
            return;

        if (CursorManager.Instance != null)
        {
            CursorManager.Instance.SetLupa();
            showingTutorialLupa = true;
        }
    }

    private void OnMouseExit()
    {
        showingTutorialLupa = false;

        if (CursorManager.Instance != null)
            CursorManager.Instance.SetNormal();
    }

    private void AddClickDetector()
    {
        if (examinePanel == null)
            return;

        PanelClickHandler detector =
            examinePanel.GetComponent<PanelClickHandler>();

        if (detector == null)
            detector = examinePanel.AddComponent<PanelClickHandler>();

        detector.SetExamineObject(this);
    }

    public void ShowPanel()
    {
        ShowMessage(message);
    }

    public void ShowMessage(string text)
    {
        lastOpenedFrame = Time.frameCount;
        // Currais also opens disabled Examine components through its controller.
        // Bind the shared panel when it opens, rather than relying on Start.
        AddClickDetector();
        if (currentObject != null && currentObject != this)
            currentObject.HidePanel();

        if (examinePanel != null)
        {
            examinePanel.SetActive(true);
            CanvasGroup grupo = examinePanel.GetComponent<CanvasGroup>();
            if (grupo != null)
            {
                grupo.alpha = 1f;
                grupo.interactable = true;
                grupo.blocksRaycasts = true;
            }
        }

        if (examineText != null)
            examineText.text = text;

        isShowing = true;
        currentObject = this;
        // Feedback discreto para examines de todas as cenas, sem substituir efeitos proprios.
        bool isDoor = name.StartsWith("porta", System.StringComparison.OrdinalIgnoreCase) ||
            GetComponent<QuartoBaguncaDoor>() != null || GetComponentInChildren<HouseEntrance>(true) != null;
        AudioManager.PlayItem(isDoor ? "blop" : "clique", isDoor ? 0.4f : 0.22f);
        Opened?.Invoke();
    }

    public void HidePanel()
    {
        lastClosedFrame = Time.frameCount;

        if (examinePanel != null)
            examinePanel.SetActive(false);

        isShowing = false;

        if (currentObject == this)
            currentObject = null;

        InvestigationGuard.BlockCurrentClick();
    }

    public static bool IsShowing()
    {
        if (currentObject != null &&
            currentObject.examinePanel != null)
        {
            return currentObject.examinePanel.activeInHierarchy;
        }

        return false;
    }

    public static bool TryCloseCurrentPanelFromPointer()
    {
        if (currentObject == null || !currentObject.PanelIsOpen || PauseHelper.BlockInput() ||
            Time.frameCount <= currentObject.lastOpenedFrame) return false;
        currentObject.HidePanel();
        return true;
    }

    public static void HideCurrentPanel()
    {
        if (currentObject != null)
            currentObject.HidePanel();
    }

    private void OnDestroy()
    {
        if (currentObject == this)
            currentObject = null;
    }
}
