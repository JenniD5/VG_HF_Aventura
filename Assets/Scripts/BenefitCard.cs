using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class BenefitCard : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    public Image cardImage;
    [HideInInspector] public Transform originalParent;
    [HideInInspector] public DropZone currentDropZone;

    private CanvasGroup canvasGroup;
    private Vector3 startPosition;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Setup(Sprite image)
    {
        cardImage.sprite = image;
        originalParent = transform.parent;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        startPosition = transform.position;
        canvasGroup.blocksRaycasts = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;

        if (currentDropZone != null)
        {
            transform.SetParent(currentDropZone.transform);

            // Calcula un offset basado en cuántas cartas hay en la zona
            int siblings = currentDropZone.transform.childCount;
            transform.localPosition = new Vector3(0, -30 * (siblings - 1), 0); // separa verticalmente 30px
        }
        else
        {
            transform.position = startPosition;
            transform.SetParent(originalParent);
        }
    }

}

