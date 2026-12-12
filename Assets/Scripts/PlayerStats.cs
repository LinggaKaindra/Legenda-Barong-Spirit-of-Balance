using System;
using UnityEngine;

public class PlayerStats : MonoBehaviour
{
    public static PlayerStats Instance;

    [Header("Player Stats")]
    public int spiritEnergy = 0;

    [Header("Combat Stats")]
    public int damage = 20;

    [Header("Skill Point")]
    [Min(0)] public int currentSP = 0;
    [Min(1)] public int maxSP = 3;

    [Header("Health")]
    [Min(1)] public int maxHealth = 100;

    private int currentHealth;
    private bool isDead;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;
    public int CurrentSP => currentSP;
    public int MaxSP => maxSP;
    public bool IsDead => isDead;

    public event Action<int, int> OnHealthChanged;
    public event Action<int, int> OnSPChanged;
    public event Action OnPlayerDied;

    private void Awake()
    {
        Instance = this;
        maxHealth = Mathf.Max(1, maxHealth);
        maxSP = Mathf.Max(1, maxSP);
        currentSP = Mathf.Clamp(currentSP, 0, maxSP);
        currentHealth = maxHealth;
    }

    private void Start()
    {
        NotifyHealthChanged();
        NotifySPChanged();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void CollectSpiritEnergy(int amount, int bonusDamage)
    {
        spiritEnergy += Mathf.Max(0, amount);
        damage += Mathf.Max(0, bonusDamage);
        Debug.Log("Spirit Energy : " + spiritEnergy);
        Debug.Log("Damage : " + damage);
    }

    public void AddSP(int amount)
    {
        if (amount <= 0 || isDead) return;

        int previousSP = currentSP;
        currentSP = Mathf.Clamp(currentSP + amount, 0, maxSP);

        if (currentSP != previousSP)
        {
            NotifySPChanged();
            Debug.Log("SP : " + currentSP + "/" + maxSP);
        }
    }

    public bool UseSP(int amount)
    {
        if (amount <= 0)
        {
            Debug.LogWarning("Jumlah SP yang digunakan harus lebih dari 0.");
            return false;
        }

        if (isDead || currentSP < amount)
        {
            Debug.Log("Skill Point tidak cukup!");
            return false;
        }

        currentSP -= amount;
        NotifySPChanged();
        AnalyticsManager.Instance?.AddSkillUse();
        Debug.Log("SP : " + currentSP + "/" + maxSP);
        return true;
    }

    public void TakeDamage(int damageAmount)
    {
        if (isDead || damageAmount <= 0) return;

        int actualDamage = Mathf.Min(damageAmount, currentHealth);
        currentHealth = Mathf.Max(0, currentHealth - damageAmount);
        NotifyHealthChanged();

        Debug.Log("HP Player : " + currentHealth + "/" + maxHealth);
        AnalyticsManager.Instance?.AddDamageTaken(actualDamage);

        if (currentHealth <= 0) Die();
    }

    public void Heal(int healAmount)
    {
        if (isDead || healAmount <= 0) return;

        int previousHealth = currentHealth;
        currentHealth = Mathf.Clamp(currentHealth + healAmount, 0, maxHealth);

        if (currentHealth != previousHealth)
        {
            NotifyHealthChanged();
            Debug.Log("HP Player : " + currentHealth + "/" + maxHealth);
        }
    }

    private void NotifyHealthChanged() => OnHealthChanged?.Invoke(currentHealth, maxHealth);
    private void NotifySPChanged() => OnSPChanged?.Invoke(currentSP, maxSP);

    private void Die()
    {
        if (isDead) return;

        isDead = true;
        Debug.Log("Player Mati!");
        OnPlayerDied?.Invoke();
        gameObject.SetActive(false);
    }
}