using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 50;

    private int currentHealth;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        Debug.Log(gameObject.name + " HP : " + currentHealth);

        if(currentHealth <= 0)
        {
            Die();
        }
    }

    public void KillInstantly()
    {
        currentHealth = 0;
        Die();
    }

    private void Die()
    {
        Debug.Log(gameObject.name + " Mati");

        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.AddSP(1);
        }

        Destroy(gameObject);
    }
}