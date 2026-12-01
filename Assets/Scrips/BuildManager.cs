using Unity.VisualScripting;
using UnityEngine;

public class BuildManager : MonoBehaviour
{

    public static BuildManager main;

    [Header("References")]
    [SerializeField] private Tower[] towers;

    private int selectedTower = 0;

    private void Awake()
    {
        main = this;
    }

    public Tower getSelectedTower()
    {
        return towers[selectedTower]; // gonna add a grenadier/canon tower that does splashdamamge/aoe damage if time is not of esance
    }

    public void SetSelectedTower(int _selectedTower)
    {
        selectedTower = _selectedTower;
    }
}

