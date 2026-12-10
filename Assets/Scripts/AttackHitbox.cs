using UnityEngine;

public class AttackHitbox : MonoBehaviour
{
    [Header("Attack Area")]
    public Vector2 attackSize = new Vector2(2f, 2f);

    [Header("Enemy Layer")]
    public LayerMask enemyLayer;

    private PlayerStats playerStats;

    private void Awake()
    {
        playerStats = GetComponentInParent<PlayerStats>();
    }

    private void OnEnable()
    {
        Attack();
    }

    private void Attack()
    {
        Collider2D[] enemies = Physics2D.OverlapBoxAll(
            transform.position,
            attackSize,
            0f,
            enemyLayer);

        foreach (Collider2D enemy in enemies)
        {
            EnemyHealth enemyHealth = enemy.GetComponent<EnemyHealth>();

            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(playerStats.damage);

                Debug.Log("Hit : " + enemy.name);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;

        Gizmos.DrawWireCube(
            transform.position,
            attackSize);
    }
}