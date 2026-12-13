using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Feedback sutil de escala para botões da interface.
/// Não altera sprites, cores, navegação ou eventos do Button.
/// </summary>
[RequireComponent(typeof(RectTransform))]
[RequireComponent(typeof(Selectable))]
public class ButtonFeel : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{
    [SerializeField, Range(1f, 1.12f)] private float hoverScale = 1.045f;
    [SerializeField, Range(0.8f, 1f)] private float pressedScaleX = 0.94f;
    [SerializeField, Range(0.8f, 1f)] private float pressedScaleY = 0.90f;
    [SerializeField, Min(1f)] private float animationSpeed = 18f;

    private RectTransform rectTransform;
    private Selectable selectable;
    private Vector3 originalScale;
    private Vector3 targetScale;
    private bool pointerInside;
    private bool pointerPressed;
    private Graphic[] childGraphics;
    private Color[] childOriginalColors;
    private bool lastInteractable;

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        selectable = GetComponent<Selectable>();
        originalScale = rectTransform.localScale;
        targetScale = originalScale;
        childGraphics = GetComponentsInChildren<Graphic>(true);
        var filtered = new System.Collections.Generic.List<Graphic>();
        var colors = new System.Collections.Generic.List<Color>();
        foreach (Graphic graphic in childGraphics)
        {
            if (graphic == null || graphic == selectable.targetGraphic) continue;
            filtered.Add(graphic);
            colors.Add(graphic.color);
        }
        childGraphics = filtered.ToArray();
        childOriginalColors = colors.ToArray();
        lastInteractable = selectable != null && selectable.IsInteractable();
        AtualizarCorTexto();
    }

    private void Update()
    {
        if (rectTransform == null) return;

        bool interactable = selectable != null && selectable.IsInteractable();
        if (interactable != lastInteractable)
        {
            lastInteractable = interactable;
            AtualizarCorTexto();
        }

        rectTransform.localScale = Vector3.Lerp(
            rectTransform.localScale,
            targetScale,
            1f - Mathf.Exp(-animationSpeed * Time.unscaledDeltaTime)
        );
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!PodeInteragir()) return;
        pointerInside = true;
        AtualizarEscala();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        pointerInside = false;
        pointerPressed = false;
        AtualizarEscala();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        if (!PodeInteragir()) return;
        pointerPressed = true;
        AtualizarEscala();
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        pointerPressed = false;
        AtualizarEscala();
    }

    private void AtualizarCorTexto()
    {
        if (childGraphics == null || childOriginalColors == null) return;

        for (int i = 0; i < childGraphics.Length; i++)
        {
            if (childGraphics[i] == null) continue;
            Color original = childOriginalColors[i];

            if (lastInteractable)
            {
                childGraphics[i].color = original;
            }
            else
            {
                float luminance = original.r * 0.299f + original.g * 0.587f + original.b * 0.114f;
                Color gray = new Color(luminance * 0.62f, luminance * 0.62f, luminance * 0.62f, original.a);
                childGraphics[i].color = gray;
            }
        }
    }

    private bool PodeInteragir()
    {
        return selectable != null && selectable.IsInteractable();
    }

    private void AtualizarEscala()
    {
        if (pointerPressed && PodeInteragir())
        {
            targetScale = new Vector3(
                originalScale.x * pressedScaleX,
                originalScale.y * pressedScaleY,
                originalScale.z
            );
        }
        else if (pointerInside && PodeInteragir())
        {
            targetScale = originalScale * hoverScale;
        }
        else
        {
            targetScale = originalScale;
        }
    }

    private void OnDisable()
    {
        pointerInside = false;
        pointerPressed = false;
        targetScale = originalScale;
        if (rectTransform != null)
            rectTransform.localScale = originalScale;
    }
}
