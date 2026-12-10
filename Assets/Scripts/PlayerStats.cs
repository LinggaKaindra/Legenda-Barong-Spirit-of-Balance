using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance;
    [Header("Player Stats")]
    public int spiritEnergy = 0;

    [Header("Combat Stats")]
    public int damage = 20;

    [Header("Skill Point")]
    public int currentSP = 0;
    public int maxSP = 3;

    [Header("Health")]
    public int maxHealth = 100;

    private int currentHealth;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        currentHealth = maxHealth;
    }

    // Fungsi saat mengambil Spirit Energy
    public void CollectSpiritEnergy(int amount, int bonusDamage)
    {
        spiritEnergy += amount;
        damage += bonusDamage;

        Debug.Log("Spirit Energy : " + spiritEnergy);
        Debug.Log("Damage : " + damage);
    }

    public void AddSP(int amount)
    {
        currentSP += amount;

        if (currentSP > maxSP)
            currentSP = maxSP;

        Debug.Log("SP : " + currentSP + "/" + maxSP);
    }

    public bool UseSP(int amount)
    {
        if (currentSP >= amount)
        {
            currentSP -= amount;

            Debug.Log("SP : " + currentSP + "/" + maxSP);

            return true;
        }
        AnalyticsManager.Instance?.AddSkillUse();
        Debug.Log("Skill Point tidak cukup!");

        return false;
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;

        Debug.Log("HP Player : " + currentHealth);
        AnalyticsManager.Instance?.AddDamageTaken(damage);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log("Player Mati!");

        // Untuk sementara, matikan player
        gameObject.SetActive(false);

        // Nanti kita ganti dengan:
        // - Animasi mati
        // - Game Over UI
        // - Tombol Restart
    }
}