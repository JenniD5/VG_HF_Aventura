using UnityEngine;
using UnityEngine.EventSystems;

public class DropZone : MonoBehaviour, IDropHandler
{
    public string zoneName;

    public void OnDrop(PointerEventData eventData)
    {
        BenefitCard droppedCard = eventData.pointerDrag.GetComponent<BenefitCard>();
        if (droppedCard != null)
        {
            droppedCard.currentDropZone = this;
        }
    }
}



