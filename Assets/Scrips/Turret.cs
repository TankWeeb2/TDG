using UnityEngine;
using UnityEngine.UI;
using UnityEditor;

public class Turret : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform turretRotationPoint;
    [SerializeField] private LayerMask enemyMask;
    [SerializeField] private GameObject Bullet;
    [SerializeField] private Transform firePoint;
    [SerializeField] private GameObject upgradeUI;
    [SerializeField] private Button upgradeButton;
    
    [Header("Attribute")]
    [SerializeField] private float targetingRange = 3f;
    [SerializeField] private float roationSpeed = 5f;
    [SerializeField] private float bps = 1f;//hur ofta kanonen skjuter

    private Transform target;
    private float TimeUntilFire;

    private void Update()
    {
        if(target == null)
        {
            FindTarget();
            return;
        }

        RotateTowardsTower();

        if (! CheckTargetIfInRange())
        {
            target = null;
        }
        else
        {
            TimeUntilFire += Time.deltaTime;

            if( TimeUntilFire >= 1f/bps)
            {
                Shoot();
                TimeUntilFire = 0f;
            }
        }
    }

    private void Shoot()
    {
        GameObject bulletobj = Instantiate(Bullet, firePoint.position, Quaternion.identity);
        bullet bulletScript = bulletobj.GetComponent<bullet>();
        bulletScript.SetTarget(target); //it shooots
    }

    private void FindTarget()
    {
        RaycastHit2D[] hits = Physics2D.CircleCastAll(transform.position, targetingRange, (Vector2)transform.position, 0f, enemyMask);

        if (hits.Length > 0 )
        {
            target = hits[0].transform;
        }
    }

    private bool CheckTargetIfInRange()
    {
        return Vector2.Distance(target.position, transform.position) < targetingRange;
    }

    private void RotateTowardsTower()
    {
        float angle = Mathf.Atan2(target.position.y - transform.position.y, target.position.x - transform.position.x) * Mathf.Rad2Deg - 90f;
        Quaternion targetRotation = Quaternion.Euler(new Vector3(0f, 0f, angle));
        turretRotationPoint.rotation = Quaternion.RotateTowards(turretRotationPoint.rotation, targetRotation, roationSpeed * Time.deltaTime);
    }

    private void OnDrawGizmosSelected()
    {
        Handles.color = Color.blue;
        Handles.DrawWireDisc(transform.position, transform.forward, targetingRange);
    }

    public void OpenUpgradeUI()
    {
        upgradeUI.SetActive(true);
    }
    public void CloseUpgradeUI()
    {
        upgradeUI.SetActive(false);
    }

    public void UogradeTurret()
    {

    }
}
