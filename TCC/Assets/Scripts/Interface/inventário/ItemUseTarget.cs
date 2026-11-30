using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Collider2D))]
public class ItemUseTarget : MonoBehaviour
{
    [SerializeField] private ItemData requiredItem;
    [SerializeField] private bool consumeOnUse = true;
    [SerializeField] private UnityEvent onUsed;

    public bool CanInteract
    {
        get
        {
            if (!isActiveAndEnabled || requiredItem == null ||
                (consumeOnUse && GameProgress.Instance != null && GameProgress.Instance.WasTargetUsed(progressId))) return false;
            QuartoBaguncaDoor porta = GetComponent<QuartoBaguncaDoor>();
            if (porta != null && QuartoBaguncaDoor.Unlocked) return false;
            TutorialBoysDialogue garotos = GetComponent<TutorialBoysDialogue>();
            return garotos == null || garotos.CanReceiveBall;
        }
    }

    private string progressId;
    private void Awake() => progressId = GameProgress.ObjectId(gameObject);

    public bool TryUse(ItemData item)
    {
        if (item == null || item != requiredItem ||
            InventoryManager.Instance == null)
            return false;

        QuartoBaguncaDoor roomDoor = GetComponent<QuartoBaguncaDoor>();
        if ((roomDoor != null && QuartoBaguncaDoor.Unlocked) ||
            (consumeOnUse && GameProgress.Instance != null &&
             GameProgress.Instance.WasTargetUsed(progressId)))
            return false;

        TutorialBoysDialogue boys = GetComponent<TutorialBoysDialogue>();
        if (boys != null && !boys.CanReceiveBall)
            return false;

        bool owned = false;
        foreach (ItemData inventoryItem in InventoryManager.Instance.Items)
        {
            if (inventoryItem == item)
            {
                owned = true;
                break;
            }
        }

        if (!owned)
            return false;

        if (consumeOnUse)
            InventoryManager.Instance.RemoveItem(item);

        if (consumeOnUse)
            GameProgress.Instance?.MarkTargetUsed(progressId);
        onUsed?.Invoke();
        // Feedback compartilhado por todos os alvos de uso de itens em qualquer cena.
        if (roomDoor == null) AudioManager.PlayItem("botao", 0.35f);
        if (boys != null)
            boys.OnBallReturned();
        Debug.Log("Item usado: " + item.itemName);
        return true;
    }
}

