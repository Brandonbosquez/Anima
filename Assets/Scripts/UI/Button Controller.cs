using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ButtonController : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
    public GameObject activeFrame;
    public GameObject unselectedFrame;
    public GameObject pointerImage;

    private bool isSelected = false;

    void Start()
    {
        // Initially, disable the active frame and pointer image
        if (activeFrame != null)
            activeFrame.SetActive(false);
        if (pointerImage != null)
            pointerImage.SetActive(false);
    }

    // When pointer enters the button
    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!isSelected)
        {
            if (unselectedFrame != null)
                unselectedFrame.SetActive(false);
            if (activeFrame != null)
                activeFrame.SetActive(true);
            if (pointerImage != null)
                pointerImage.SetActive(true);
        }
    }

    // When pointer exits the button
    public void OnPointerExit(PointerEventData eventData)
    {
        if (!isSelected)
        {
            if (unselectedFrame != null)
                unselectedFrame.SetActive(true);
            if (activeFrame != null)
                activeFrame.SetActive(false);
            if (pointerImage != null)
                pointerImage.SetActive(false);
        }
    }

    // When button is selected
    public void OnSelect(BaseEventData eventData)
    {
        isSelected = true;
        if (unselectedFrame != null)
            unselectedFrame.SetActive(false);
        if (activeFrame != null)
            activeFrame.SetActive(true);
        if (pointerImage != null)
            pointerImage.SetActive(true);
    }

    // When button is deselected
    public void OnDeselect(BaseEventData eventData)
    {
        isSelected = false;
        if (unselectedFrame != null)
            unselectedFrame.SetActive(true);
        if (activeFrame != null)
            activeFrame.SetActive(false);
        if (pointerImage != null)
            pointerImage.SetActive(false);
    }
}

