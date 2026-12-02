using UnityEngine;

public class Plot : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private Color hoverColor;
    
    private GameObject towerobj;
    private Color startColor;
    public Turret turret;
    public VwFactory factory;

    private void Start()
    {
        startColor = sr.color;
    }

    private void OnMouseEnter()
    {
        sr.color = hoverColor;
    }

    private void OnMouseExit()
    {
        sr.color = startColor;
    }

    private void OnMouseDown()
    {
        if(UiManager.main.IsHoveringUI())
        {
            return;
        }

        if (towerobj != null)
        {
            turret.OpenUpgradeUI();
            return;
        }
            

        Tower towerToBuild = BuildManager.main.getSelectedTower();

        if(towerToBuild.cost > LevelManager.main.pengar)
        {
            Debug.Log("Pank");
            return;
        }

        LevelManager.main.Spending(towerToBuild.cost);
        towerobj = Instantiate(towerToBuild.towerPrefab, transform.position, Quaternion.identity);
        turret = towerobj.GetComponent<Turret>();
    }
    
}
