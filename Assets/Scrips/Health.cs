using UnityEngine;

public class Health : MonoBehaviour
{
  [Header("Attributes")]
    [SerializeField] private int health = 3;
    [SerializeField] private int worth = 50;

    private bool isDestroyed = false;

    public void TakeDamage(int dmg)
    {
        health -= dmg;

        if(health <= 0 && !isDestroyed)
        {
            EnemySpawner.onEnemyDestroy.Invoke();
            LevelManager.main.ÖkaPengar(worth);
            isDestroyed = true;
            Destroy(gameObject);
        }
    }
}
