using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasGroup))]
public class DraggableUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    CanvasGroup cg;
    Transform originalParent;
    Vector3 originalPosition;
    Canvas rootCanvas;

    void Awake()
    {
        cg = GetComponent<CanvasGroup>();
        rootCanvas = GetComponentInParent<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        originalParent = transform.parent;
        originalPosition = transform.localPosition;
        cg.blocksRaycasts = false;
        transform.SetParent(rootCanvas.transform); // poner encima de todo mientras se arrastra
    }

    public void OnDrag(PointerEventData eventData)
    {
        Vector2 pos;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rootCanvas.transform as RectTransform, eventData.position, eventData.pressEventCamera, out pos);
        transform.localPosition = pos;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        cg.blocksRaycasts = true;
        // Si fue puesto en un drop zone, el DropZone se encargará de reubicarla
        // Si no, regresamos al parent original
        if (transform.parent == rootCanvas.transform)
        {
            transform.SetParent(originalParent);
            transform.localPosition = originalPosition;
        }
    }
}

