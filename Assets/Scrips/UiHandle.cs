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
    }
    public void OnPointerExit(PointerEventData eventData)
    {
        mouseOver = false;
    }
}
