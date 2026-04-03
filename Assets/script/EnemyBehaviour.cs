using UnityEngine;
using System.Collections;
using UnityEngine.Pool;

public class EnemyBehaviour : MonoBehaviour
{
    [Header("Health & Poise")]
    public float maxHp = 50f;
    private float hp;
    public float maxPoise = 20f;
    private float poise;
    public float poiseRecoveryRate = 4f;

    [Header("Movement & Combat")]
    public float moveSpeed = 3f;
    public float attackRange = 1.8f;
    public float attackCooldown = 1.5f;
    [HideInInspector] public float nextAttackTime;
    [SerializeField] private float lungeForce = 5;

    [Header("Attack Object")]
    [SerializeField]
    private GameObject attackHitbox; // Assign your new trigger object here

    [Header("Ranged Attack")]
    [SerializeField]
    private EnemyProjectile bulletPrefab;
    [SerializeField] private Transform firePoint;
    public float fireRate = 2f;
    private IObjectPool<EnemyProjectile> bulletPool;

    [Header("State Control")]
    private bool isDead = false;
    private bool isStaggered = false;
    private bool isAttacking = false;
    private bool hasLunged = false;
    private Vector2 lockedDirection;

    private Rigidbody2D rb;
    private Animator anim;
    private Transform player;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        hp = maxHp;
        poise = maxPoise;
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (attackHitbox != null) attackHitbox.SetActive(false);

        bulletPool = new ObjectPool<EnemyProjectile>(
            () => {
                EnemyProjectile bp = Instantiate(bulletPrefab);
                bp.SetPool(bulletPool);
                return bp;
            },
            bullet => bullet.gameObject.SetActive(true),
            bullet => bullet.gameObject.SetActive(false),
            bullet => Destroy(bullet.gameObject),
            false, 20, 50
        );
    }

    void Update()
    {
        if (isDead || isStaggered) return;
        RecoverPoise();

        if (isAttacking && !hasLunged && player != null)
        {
            Vector2 trackDir = (player.position - transform.position).normalized;
            anim.SetFloat("facingX", trackDir.x);
        }
    }

    private IEnumerator AttackSequence()
    {
        isAttacking = true;
        hasLunged = false;
        anim.SetBool("isWalking", false);
        rb.linearVelocity = Vector2.zero;

        anim.SetTrigger("attack");

        // Wait for the duration of the attack animation
        yield return new WaitForSeconds(2.0f);

        isAttacking = false;
        hasLunged = false;
        if (attackHitbox != null) attackHitbox.SetActive(false); // Safety check
        nextAttackTime = Time.time + attackCooldown;
    }

    public void LungeAtLastKnownPosition()
    {
        if (isDead || isStaggered || player == null) return;

        lockedDirection = (player.position - transform.position).normalized;
        hasLunged = true;

        rb.AddForce(lockedDirection * lungeForce, ForceMode2D.Impulse);
        anim.SetFloat("facingX", lockedDirection.x);
    }

    public void StartAttackFromState() => StartCoroutine(AttackSequence());

    public void Damaged(float damage, float poiseDamage)
    {
        if (isDead) return;
        hp -= damage;
        poise -= poiseDamage;
        if (hp <= 0) Die();
        else if (poise <= 0)
        {
            // Stop all current combat actions and enter stagger
            isAttacking = false;
            hasLunged = false;
            if (attackHitbox != null) attackHitbox.SetActive(false);

            rb.linearVelocity = Vector2.zero;
            anim.CrossFade("Stagger", 0, 0); // Plays stagger immediately
        }
    }

    // Called by ResetPoiseOnExit script
    public void ResetPoise()
    {
        poise = maxPoise;
    }

    // Called by ResetPoiseOnExit script
    public void SetStaggerState(bool state)
    {
        isStaggered = state;
    }

    private void RecoverPoise()
    {
        if (!isStaggered && poise < maxPoise)
            poise += poiseRecoveryRate * Time.deltaTime;
    }

    private IEnumerator StaggerSequence()
    {
        isStaggered = true;
        isAttacking = false;
        hasLunged = false;
        if (attackHitbox != null) attackHitbox.SetActive(false);
        anim.ResetTrigger("attack");
        rb.linearVelocity = Vector2.zero;
        anim.SetTrigger("stagger");
        yield return new WaitForSeconds(0.8f);
        poise = maxPoise;
        isStaggered = false;
    }

    private void Die()
    {
        isDead = true;
        if (attackHitbox != null) attackHitbox.SetActive(false);
        rb.simulated = false;
        anim.CrossFade("Dead", 0, 0);
    }

    public void Dead()
    {
        Destroy(this.gameObject);
    }

    public void ShootProjectile()
    {
        if (player == null || isDead || isStaggered) return;

        // Calculate direction towards player
        Vector2 fireDir = (player.position - firePoint.position).normalized;

        // Get from pool and launch
        EnemyProjectile bullet = bulletPool.Get();
        bullet.transform.position = firePoint.position;
        bullet.Launch(fireDir);
    }
}
