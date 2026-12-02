using UnityEngine;

public class LevelManager : MonoBehaviour
{
    public static LevelManager main;
    public Transform StartPoint;
    public Transform[] path;//dessa publics är för enemy path finding
     public Transform unitStartPoint;
    public Transform[] unitpath;//dessa publics är för unit path finding

    public int pengar;
    private void Awake()
    {
        main = this;
    }

    private void Start()
    {
        pengar = 100;
    }

    public void ÖkaPengar(int amount)
    {
        pengar += amount;
    }

    public bool Spending(int amount)
    {
        if(amount <= pengar)
        {
            //köpa torn yay
            pengar -= amount;
            return true;
        }

        else
        {
            Debug.Log("Jag är fattig bonddräng" +
                "men jag lever ändå." +
                "Dagar går och kommer," +
                "medan jag knogar på," +
                "harvar, sår och plöjer," +
                "mockar, gräver och bär," +
                "går bak mina oxar," +
                "hojtar, visslar och svär.");
            return false;
        }
    }
}
