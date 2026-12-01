using UnityEngine;
using TMPro;

public class MenuShop : MonoBehaviour
{
    [Header("References")]
    [SerializeField] TextMeshProUGUI currencyUI;
    [SerializeField] Animator anim;

    private bool menuStatus = true;

    private void OnGUI()
    {
        currencyUI.text = LevelManager.main.pengar.ToString();
    }

    public void TogelMenu()
    {
        menuStatus = !menuStatus;
        anim.SetBool("MenuOpen", menuStatus);
    }

    public void setSelected()
    {

    }
}
