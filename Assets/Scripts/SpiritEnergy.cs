using UnityEngine;

public class SpiritEnergy : MonoBehaviour
{
    public int spiritValue = 1;
    public int damageBonus = 10;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            PlayerStats playerStats = collision.GetComponent<PlayerStats>();

            if (playerStats != null)
            {
                playerStats.CollectSpiritEnergy(spiritValue, damageBonus);
            }

            Destroy(gameObject);
        }
    }
}