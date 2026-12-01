using UnityEngine;

public class VwFactory : MonoBehaviour
{
    [Header("References")]
    [SerializeField] public Unit[] units;

    private int level = 1;
    [SerializeField] private float timeSinceLastSpawn = 0;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(timeSinceLastSpawn == 0)
        {
            timeSinceLastSpawn += Time.deltaTime;
        }
        if (timeSinceLastSpawn == 20) ;
        {
            if(level == 1)
            {
                Debug.Log("Build lv1");
            }
            if (level == 2)
            {
                Debug.Log("Build lv2");
            }
            if(level == 3)
            {
                Debug.Log("Build lv3");
            }
            if(level == 4)
            {
                Debug.Log("Build lv4");
            }
            timeSinceLastSpawn = 0;
        }
    }
}
