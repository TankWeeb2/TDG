using System;
using UnityEngine.UI;
using UnityEngine;

public class VwFactory : MonoBehaviour
{
    [Header("References")]
    [SerializeField] public GameObject[] units;

    private int level = 1;
    [SerializeField] private float timeSinceLastSpawn = 0f;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        timeSinceLastSpawn += Time.deltaTime;
        if (timeSinceLastSpawn >= 1f)
        {
            SpawnUnit();
            timeSinceLastSpawn = 0f;
        }

    }

    private void SpawnUnit()
    {
        if(level == 2)
        {
            SpawnUnitlv1();
        }
        if(level == 1)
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

    
}
