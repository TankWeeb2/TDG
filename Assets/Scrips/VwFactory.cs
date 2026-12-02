using System;
using UnityEngine.UI;
using UnityEngine;

public class VwFactory : MonoBehaviour
{
    [Header("References")]
    [SerializeField] public GameObject[] units;
    [SerializeField] private GameObject upgradeUI;
    [SerializeField] private Button upgradeButton;

    private int level = 1;
    [SerializeField] private float timeSinceLastSpawn = 0f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timeSinceLastSpawn += Time.deltaTime;
        if (timeSinceLastSpawn >= 10f)
        {
            SpawnUnit();
            timeSinceLastSpawn = 0f;
        }

    }

    private void SpawnUnit()
    {
        if(level == 1)
        {
            SpawnUnitlv1();
        }
        if(level == 2)
        {
            SpawnUnitlv2();
        }
        if(level == 3)
        {
            SpawnUnitlv3();
        }
        if (level == 4)
        {
            SpawnUnitlv4();
        }
    }

    private void SpawnUnitlv1()//spawnar enhet
    {
        GameObject prefabToSpawn = units[0];
        Instantiate(prefabToSpawn, LevelManager.main.unitStartPoint.position, Quaternion.identity);
    }
    private void SpawnUnitlv2()//spawnar enhet
    {
        GameObject prefabToSpawn = units[1];
        Instantiate(prefabToSpawn, LevelManager.main.unitStartPoint.position, Quaternion.identity);
    }
    private void SpawnUnitlv3()//spawnar enhet
    {
        GameObject prefabToSpawn = units[2];
        Instantiate(prefabToSpawn, LevelManager.main.unitStartPoint.position, Quaternion.identity);
    }
    private void SpawnUnitlv4()//spawnar enhet
    {
        GameObject prefabToSpawn = units[3];
        Instantiate(prefabToSpawn, LevelManager.main.unitStartPoint.position, Quaternion.identity);
    }

    public void OpenUpgradeUI()
    {
        upgradeUI.SetActive(true);
    }
    public void CloseUpgradeUI()
    {
        upgradeUI.SetActive(false);
    }

    public void OnButtonPress()
    {
        if (level < 4) level++;
        else Debug.Log("Max Level, congrats");
    }
}
