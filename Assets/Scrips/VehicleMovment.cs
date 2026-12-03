using UnityEngine;

public class VehicleMovment : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D rb;//en rigidbody :-D

    [Header("Attributes")]
    [SerializeField] private float MoveSpeed = 2f;//hastighet
    [SerializeField] private float rotationOffset = 270f;//fixes rotation

    private Transform target;
    private int pathIndex = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        target = LevelManager.main.unitpath[pathIndex];
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(target.position, transform.position) <= 0.1f)
        {
            pathIndex++;//tar den till nästa position i pathen

            if (pathIndex == LevelManager.main.unitpath.Length)
            {
                EnemySpawner.onEnemyDestroy.Invoke();
                Destroy(gameObject);
                return;//mördar enheten när den kommer till basen
            }
            else
            {
                target = LevelManager.main.unitpath[pathIndex];
            }
        }
    }

    private void FixedUpdate()
    {
        Vector2 direction = (target.position - transform.position).normalized;

        rb.linearVelocity = direction * MoveSpeed;

        if (direction.sqrMagnitude > 0f)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            rb.MoveRotation(angle + rotationOffset); ;
        }
    }
}
