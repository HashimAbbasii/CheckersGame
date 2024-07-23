using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class DropdownHoverHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Image hoverImage;

    public void OnPointerEnter(PointerEventData eventData)
    {
        hoverImage.color = new Color(hoverImage.color.r, hoverImage.color.g, hoverImage.color.b, 1f); // Make the image fully opaque
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hoverImage.color = new Color(hoverImage.color.r, hoverImage.color.g, hoverImage.color.b, 0f); // Make the image fully transparent
    }
}

