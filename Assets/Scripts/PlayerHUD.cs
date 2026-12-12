using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHUD : MonoBehaviour
{
    [Header("Player Reference")]
    [SerializeField] private PlayerStats playerStats;

    [Header("Health Bar")]
    [SerializeField] private Image healthFill;
    [SerializeField] private TMP_Text healthValueText;

    [Header("Skill Point Bar")]
    [SerializeField] private Image skillPointFill;
    [SerializeField] private TMP_Text skillPointValueText;

    private void Awake()
    {
        if (playerStats == null)
            playerStats = PlayerStats.Instance;
    }

    private void OnEnable()
    {
        SubscribeToPlayerStats();
    }

    private void Start()
    {
        // Refresh ulang untuk memastikan HUD menampilkan nilai awal.
        if (playerStats == null)
            playerStats = PlayerStats.Instance;

        SubscribeToPlayerStats();
        RefreshAll();
    }

    private void OnDisable()
    {
        UnsubscribeFromPlayerStats();
    }

    private void SubscribeToPlayerStats()
    {
        if (playerStats == null)
            return;

        playerStats.OnHealthChanged -= UpdateHealth;
        playerStats.OnSPChanged -= UpdateSkillPoint;

        playerStats.OnHealthChanged += UpdateHealth;
        playerStats.OnSPChanged += UpdateSkillPoint;
    }

    private void UnsubscribeFromPlayerStats()
    {
        if (playerStats == null)
            return;

        playerStats.OnHealthChanged -= UpdateHealth;
        playerStats.OnSPChanged -= UpdateSkillPoint;
    }

    private void RefreshAll()
    {
        if (playerStats == null)
        {
            Debug.LogWarning("PlayerHUD: PlayerStats belum ditemukan. Isi Player Stats pada Inspector.");
            return;
        }

        UpdateHealth(playerStats.CurrentHealth, playerStats.MaxHealth);
        UpdateSkillPoint(playerStats.CurrentSP, playerStats.MaxSP);
    }

    private void UpdateHealth(int current, int maximum)
    {
        float fillAmount = maximum > 0 ? (float)current / maximum : 0f;

        if (healthFill != null)
            healthFill.fillAmount = Mathf.Clamp01(fillAmount);

        if (healthValueText != null)
            healthValueText.text = current + " / " + maximum;
    }

    private void UpdateSkillPoint(int current, int maximum)
    {
        float fillAmount = maximum > 0 ? (float)current / maximum : 0f;

        if (skillPointFill != null)
            skillPointFill.fillAmount = Mathf.Clamp01(fillAmount);

        if (skillPointValueText != null)
            skillPointValueText.text = current + " / " + maximum;
    }
}
