using UnityEngine;
using System.Collections;

public class PlayerSkills : MonoBehaviour
{
    [Header("References")]
    public PlayerStats playerStats;

    [Header("Skill 1")]
    public float skillDuration = 10f;
    public float cooldown = 15f;
    public int damageMultiplier = 2;

    private bool skillActive = false;
    private bool skillOnCooldown = false;

    private int originalDamage;

    private void Start()
    {
        if (playerStats == null)
            playerStats = GetComponent<PlayerStats>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            ActivateSkill1();
        }
    }

    private void ActivateSkill1()
    {
        if (skillActive)
        {
            Debug.Log("Skill masih aktif!");
            return;
        }

        if (skillOnCooldown)
        {
            Debug.Log("Skill masih cooldown!");
            return;
        }

        // Gunakan 1 SP
        if (!playerStats.UseSP(1))
        {
            return;
        }

        StartCoroutine(Skill1());
    }

    
    IEnumerator Skill1()
    {
        skillActive = true;
        skillOnCooldown = true;

        originalDamage = playerStats.damage;
        playerStats.damage *= damageMultiplier;

        Debug.Log("Skill 1 Aktif! Damage = " + playerStats.damage);

        yield return new WaitForSeconds(skillDuration);

        playerStats.damage = originalDamage;

        Debug.Log("Skill 1 Selesai. Damage = " + playerStats.damage);

        skillActive = false;

        yield return new WaitForSeconds(cooldown);

        skillOnCooldown = false;

        Debug.Log("Skill 1 Ready");
    }
}