using System.Collections;
using UnityEngine;

public class RangdaAI : MonoBehaviour
{
    [Header("References")]
    public Transform player;
    public float detectionRange = 6f;

    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;

    [Header("Charge Attack")]
    public float attackCooldown = 4f;
    public float chargeSpeed = 8f;
    public float chargeDuration = 0.8f;
    public float animationDelay = 0.4f;

    private bool isAttacking = false;

[Header("Damage")]
public int contactDamage = 20;
public float damageInterval = 3f;

private float nextDamageTime = 0f;
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        StartCoroutine(AttackLoop());
    }

    private IEnumerator AttackLoop()
    {
        while (true)
        {
            // Tunggu sampai player masuk radius
            while (!PlayerDetected())
            {
                animator.SetBool("IsCharge", false);
                rb.linearVelocity = Vector2.zero;
                yield return null;
            }

            isAttacking = true;

            FacePlayer();

            animator.SetBool("IsCharge", true);

            yield return new WaitForSeconds(animationDelay);

            Vector2 direction =
                (player.position.x > transform.position.x)
                ? Vector2.right
                : Vector2.left;

            float timer = 0f;

            while (timer < chargeDuration)
            {
                rb.linearVelocity =
                    new Vector2(direction.x * chargeSpeed, rb.linearVelocity.y);

                timer += Time.deltaTime;

                yield return null;
            }

            rb.linearVelocity = Vector2.zero;

            animator.SetBool("IsCharge", false);

            isAttacking = false;

            yield return new WaitForSeconds(attackCooldown);
        }
    }

    private void FacePlayer()
    {
        if (player.position.x > transform.position.x)
        {
            spriteRenderer.flipX = false;
        }
        else
        {
            spriteRenderer.flipX = true;
        }
    }

    private bool PlayerDetected()
    {
        if (player == null)
            return false;

        return Vector2.Distance(transform.position, player.position) <= detectionRange;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isAttacking)
            return;

        if (collision.gameObject.CompareTag("Player"))
        {
            PlayerStats player = collision.gameObject.GetComponent<PlayerStats>();

            if (player != null)
            {
                player.TakeDamage(contactDamage);
            }
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!isAttacking)
            return;

        if (!collision.gameObject.CompareTag("Player"))
            return;

        if (Time.time >= nextDamageTime)
        {
            PlayerStats player = collision.gameObject.GetComponent<PlayerStats>();

            if (player != null)
            {
                player.TakeDamage(contactDamage);
                nextDamageTime = Time.time + damageInterval;
            }
        }
    }
}