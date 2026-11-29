using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class ObjectHoverHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    private Renderer objRenderer;
    private Color originalColor;
    private Outline outline;
    public Scene scene;
    public UnityEvent OnClick;

    void Start()
    {
        objRenderer = GetComponent<Renderer>();
        if (objRenderer != null)
        {
            originalColor = objRenderer.material.color;
        }

        outline = GetComponent<Outline>();
        if (outline != null)
        {
            outline.enabled = false;
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (objRenderer != null)
        {
            objRenderer.material.color = Color.gray5; // Highlight color
            Debug.Log("Entered");
        }

        if (outline != null)
        {
            outline.enabled = true;
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (objRenderer != null)
        {
            objRenderer.material.color = originalColor; // Reset color
        }

        if (outline != null)
        {
            outline.enabled = false;
        }
    }

    void OnMouseDown()
    {
        OnClick?.Invoke();
    }
}
