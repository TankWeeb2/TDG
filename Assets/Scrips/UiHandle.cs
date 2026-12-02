using UnityEngine;
using UnityEngine.EventSystems;

public class UiHandle : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
 public bool mouseOver=false;

    private void Update()
    {
        if (mouseOver) Debug.Log("Over Hill, Over Dale: " + name);
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        mouseOver = true;
        UiManager.main.SetHoveringState(true);
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        mouseOver = false;
        UiManager.main.SetHoveringState(false);
        gameObject.SetActive(false);
    }
}
