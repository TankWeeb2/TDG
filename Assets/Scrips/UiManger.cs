using UnityEngine;

public class UiManager : MonoBehaviour
{
    public static UiManager main;

    private bool isHoveringUI;
    private void Awake()
    {
        main = this;
    }

    public void SetHoveringState(bool state)
    {
        isHoveringUI = state;
    }

    public bool IsHoveringUI()
    {
        return isHoveringUI;
    }
}
