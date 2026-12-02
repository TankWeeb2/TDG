using UnityEngine;

public class UiHandler : MonoBehaviour
{
    public static UiHandler main;

    private bool isHoveringUI;
    private void Awake()
    {
        main = this;
    }

    public void SetHoveringState(bool state)
    {

    }
}
