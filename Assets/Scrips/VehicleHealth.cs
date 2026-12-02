using UnityEngine;

public class VehicleHealth : MonoBehaviour
{
    [Header("Attributes")]
    [SerializeField] private int health = 20;

    private bool isDestroyed = false;

    public void TakeDamage(int dmg)
    {
        health -= dmg;

        if (health <= 0 && !isDestroyed)
        {
            isDestroyed = true;
            Destroy(gameObject);
        }
    }
}
