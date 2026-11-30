using UnityEngine;
using TMPro;

public class CollectableExamine : MonoBehaviour
{
    public GameObject examinePanel;
    public TMP_Text examineText;

    [SerializeField] private ItemData itemData;
    [SerializeField] private bool isTutorialBall;
    [TextArea]
    public string message;

    private bool isShowing = false;
    private bool examined;
    private static CollectableExamine currentObject = null;
    private Collider2D myCollider;

    public bool CanInteract => !isTutorialBall || TutorialManager.Instance == null ||
        TutorialManager.Instance.CurrentStep == TutorialManager.TutorialStep.Investigate ||
        TutorialManager.Instance.CurrentStep == TutorialManager.TutorialStep.FindBall;

    private string progressId;
    private void Awake()
    {
        progressId = GameProgress.ObjectId(gameObject);
        if (isTutorialBall && itemData == null)
        {
            InventorySaveCatalog catalog = Resources.Load<InventorySaveCatalog>("InventorySaveCatalog");
            if (catalog != null) catalog.TryGetItem("6fc0f984454c60b48a915b9620fa24f2", out itemData);
        }
    }

    void Start()
    {
        if (GameProgress.Instance != null && GameProgress.Instance.WasObjectCollected(progressId))
        {
            gameObject.SetActive(false);
            return;
        }
        myCollider = GetComponent<Collider2D>();

        if (examinePanel != null)
        {
            examinePanel.SetActive(false);
            AddClickDetector();
        }
    }

    void Update()
    {
        TutorialManager tutorial = isTutorialBall ? TutorialManager.Instance : null;
        if (tutorial != null)
        {
            bool canFindBall = tutorial.CurrentStep == TutorialManager.TutorialStep.Investigate ||
                               tutorial.CurrentStep == TutorialManager.TutorialStep.FindBall;
            // A bola permanece no cenário até a confirmação da coleta.
            // Fora destas etapas ela apenas deixa de aceitar investigação.
            if (!canFindBall)
            {
                if (isShowing && currentObject == this)
                    HidePanel();
                return;
            }
        }

        if (Input.GetMouseButtonDown(0))
        {
            if (tutorial != null && tutorial.CurrentStep <= TutorialManager.TutorialStep.Pause)
            {
#if UNITY_EDITOR
                if (Camera.main != null && myCollider != null &&
                    myCollider.OverlapPoint(Camera.main.ScreenToWorldPoint(Input.mousePosition)))
                    Debug.Log("Bola: investigue após aprender A/D e Shift.", this);
#endif
                return;
            }

            // O segundo clique no próprio objeto ainda confirma a coleta;
            // outros objetos ficam bloqueados enquanto o painel está aberto.
            if (InvestigationGuard.Blocked && !(isShowing && currentObject == this))
                return;

            if (Camera.main == null) return;
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePos, Vector2.zero);
            // A bola pode estar na frente de um collider do cenário.
            bool clickedThis = isTutorialBall
                ? myCollider != null && myCollider.OverlapPoint(mousePos)
                : hit.collider != null && hit.collider.gameObject == gameObject;

            // Verifica se clicou em UM objeto
            if (hit.collider != null || clickedThis)
            {
                // Se clicou neste objeto
                if (clickedThis)
                {

                    // Depois da conversa com o grupo, vai direto à confirmação.
                    if (examined && (!isTutorialBall || (tutorial != null &&
                        tutorial.CurrentStep == TutorialManager.TutorialStep.FindBall)))
                    {
                        if (isShowing) HidePanel();
                        CollectItem();
                        return;
                    }

                    // Antes da pista dos garotos, a bola pode ser investigada,
                    // mas não pode entrar no inventário.
                    if (isShowing && currentObject == this)
                    {
                        HidePanel();
                        if (!isTutorialBall ||
                            (tutorial != null &&
                             tutorial.CurrentStep == TutorialManager.TutorialStep.FindBall))
                            CollectItem();
                    }
                    else
                    {
                        // Se outro objeto está mostrando, fecha ele
                        if (currentObject != null && currentObject != this)
                        {
                            currentObject.HidePanel();
                        }

                        ShowPanel();
                        currentObject = this;
                        if (tutorial != null)
                            tutorial.ReportInvestigation(gameObject);
                    }
                }
                // Se clicou em OUTRO objeto (não neste)
                else
                {
                    // Fecha o painel se estiver aberto
                    if (isShowing && currentObject == this)
                    {
                        HidePanel();
                        currentObject = null;
                    }
                }
            }
            // Se clicou no VAZIO (nenhum objeto)
            else
            {
                // Fecha o painel se estiver aberto
                if (isShowing && currentObject == this)
                {
                    HidePanel();
                    currentObject = null;
                }
            }
        }
    }

    void OnMouseEnter()
    {
        TutorialManager tutorial = isTutorialBall ? TutorialManager.Instance : null;
        if (tutorial != null &&
            tutorial.CurrentStep != TutorialManager.TutorialStep.Investigate &&
            tutorial.CurrentStep != TutorialManager.TutorialStep.FindBall)
            return;

        if (!InvestigationGuard.Blocked && CursorManager.Instance != null)
            CursorManager.Instance.SetLupa();
    }

    void OnMouseExit()
    {
        if (CursorManager.Instance != null)
            CursorManager.Instance.SetNormal();
    }

    void AddClickDetector()
    {
        if (examinePanel == null) return;

        PanelClickHandler detector = examinePanel.GetComponent<PanelClickHandler>();
        if (detector == null)
        {
            detector = examinePanel.AddComponent<PanelClickHandler>();
        }
        detector.SetExamineObject(this);
    }

    public void ShowPanel()
    {
        if (gameObject.scene.name == "Estrada") AudioManager.PlayItem("clique", 0.22f);
        examined = true;
        currentObject = this;
        if (examinePanel != null)
        {
            examinePanel.SetActive(true);
            Debug.Log("📖 Painel ABERTO: " + gameObject.name);
        }

        if (examineText != null)
        {
            examineText.text = message;
        }

        isShowing = true;
    }

    public void HidePanel()
    {
        if (examinePanel != null)
        {
            examinePanel.SetActive(false);
            Debug.Log("🔒 Painel FECHADO: " + gameObject.name);
        }

        isShowing = false;

        if (currentObject == this)
            currentObject = null;

        InvestigationGuard.BlockCurrentClick();
    }

    private void CollectItem()
    {
        // A mensagem inicial nunca concede o item, mesmo por outro caminho de clique.
        if (isTutorialBall &&
            (TutorialManager.Instance == null ||
             TutorialManager.Instance.CurrentStep != TutorialManager.TutorialStep.FindBall))
            return;
        if (itemData == null)
        {
            Debug.LogWarning("⚠ ItemData não atribuído em: " + gameObject.name);
            return;
        }

        // Todos os coletaveis precisam de confirmacao antes de entrar no inventario.
        InventoryTabController inventory = InventoryTabController.Instance;
        CollectPrompt prompt = inventory != null
            ? inventory.GetComponent<CollectPrompt>()
            : null;

        if (prompt == null)
        {
            Debug.LogError("Painel de confirmacao de coleta nao encontrado no InventoryCanvas.", this);
            return;
        }

        bool opened = prompt.Show(itemData, () =>
        {
            GameProgress.Instance?.MarkObjectCollected(progressId);
            if (isTutorialBall)
                TutorialManager.Instance?.ReportBallCollected();
            Destroy(gameObject);
        }, alreadyExamined: true);
        if (opened && isTutorialBall) AudioManager.PlayItem("clique", 0.55f);
    }

    public static bool IsShowing()
    {
        if (currentObject != null && currentObject.examinePanel != null)
        {
            return currentObject.examinePanel.activeInHierarchy;
        }
        return false;
    }

    public static void HandleCurrentPanelClick()
    {
        if (currentObject == null)
            return;

        CollectableExamine item = currentObject;
        bool canCollectBall = item.isTutorialBall &&
            TutorialManager.Instance != null &&
            TutorialManager.Instance.CurrentStep == TutorialManager.TutorialStep.FindBall;

        item.HidePanel();

        if (!item.isTutorialBall || canCollectBall)
            item.CollectItem();
    }

    public static void HideCurrentPanel()
    {
        if (currentObject != null)
            currentObject.HidePanel();
    }

    private void OnDestroy()
    {
        // O painel de mensagens é compartilhado entre os objetos da cena.
        if (currentObject == this)
        {
            currentObject = null;
        }
    }
}
