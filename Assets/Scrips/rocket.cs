using UnityEngine;

public class rocket : MonoBehaviour
{
    private Transform target;

    [Header("References")]
    [SerializeField] private Rigidbody2D rb;

    [Header("Attributes")]
    [SerializeField] private float rocketSpeed = 3f;//speed
    [SerializeField] private float HeEfect = 3f;//exposion range
    [SerializeField] private int HeDamage = 2;//how much damage if you are inside the exposion range

    public LayerMask Enemy;

    public void SetTarget(Transform _target)
    {
        target = _target;//its target that the sell will follow
    }

    void FixedUpdate()
    {
        if (!target) return;

        Vector2 direction = (target.position - transform.position).normalized;

        rb.linearVelocity = direction * rocketSpeed;//brocket moves
    }

    private void OnCollisionEnter2D(Collision2D other)
    {
        Collider2D[] colliders = Physics2D.OverlapCircleAll(transform.position, HeEfect, Enemy);
        print(colliders.ToString());
        foreach (Collider2D collider in colliders)
        {
            collider.gameObject.GetComponent<Health>().TakeDamage(HeDamage);//hands over the damage to the health script
        }
        Destroy(gameObject);//rocket no more when it hits enemy
    }
}
