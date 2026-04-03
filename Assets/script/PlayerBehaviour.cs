using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Pool;
using System.Collections;

public class PlayerBehaviour : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHp = 100f;
    public float currentHp;
    public float iFrameDuration = 1f; // How long player is invincible after hit
    private bool isInvincible = false;
    private SpriteRenderer sprite;

    [Header("Movement")]
    [SerializeField]
    private float moveSpeed = 5f;
    public float maxDashDistance = 4f;
    public float dashDuration = 0.1f;

    [Header("Dash Charges")]
    public int maxDashes = 3;
    public int currentDashes;
    public float dashCooldown = 2f; // Time to regain one charge
    private float cooldownTimer;

    [Header("Attack Settings")]
    public float attackLungeDistance = 1.5f;
    public float attackLungeDuration = 0.1f;
    public float comboResetTime = 0.5f;
    public float attackRate = 0.4f;
    private float nextAttackTime = 0f;
    private int comboStep = 0;
    private bool isAttacking = false;
    private Coroutine comboResetCoroutine;

    [Header("Shooting Settings")]
    [SerializeField] private Projectile bulletPrefab;
    [SerializeField] private Transform firePoint; // A child object on the player where bullets spawn
    public float fireRate = 0.25f;
    private float nextFireTime = 0f;
    public int defaultPoolSize = 20;
    public int maxPoolSize = 50;
    private IObjectPool<Projectile> bulletPool;

    [Header("Components")]
    [SerializeField]
    private TrailRenderer dashTrail;
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Animator anim;
    private Vector2 mouseScreenPos;
    private Camera mainCam;
    private bool isDashing = false;
    [SerializeField] private GameObject dedUI;

    void Awake()
    {
        currentHp = maxHp;
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        mainCam = Camera.main;

        currentDashes = maxDashes; // Start with full charges

        if (dashTrail != null) dashTrail.emitting = false;

        // Initialize the Pool
        bulletPool = new ObjectPool<Projectile>(
            CreateBullet,       // How to create a new one
            OnGetFromPool,      // What happens when borrowed
            OnReleaseToPool,    // What happens when returned
            OnDestroyPooled,    // What happens if pool is too full
            true,               // Collection check
            defaultPoolSize,
            maxPoolSize
        );
    }

    private void Start()
    {
        Time.timeScale = 1f;
    }

    void Update()
    {
        HandleDashCooldown();
    }

    // --- HEALTH METHODS ---

    public void Damaged(float damageAmount)
    {
        if (isInvincible || currentHp <= 0) return;

        currentHp -= damageAmount;
        Debug.Log($"Player hit! HP: {currentHp}/{maxHp}");

        if (currentHp <= 0)
        {
            Die();
        }
    }

    public void Heal(float healAmount)
    {
        currentHp = Mathf.Min(currentHp + healAmount, maxHp);
        Debug.Log($"Player healed! HP: {currentHp}/{maxHp}");
    }



    private void Die()
    {
        dedUI.SetActive(true);
        Time.timeScale = 0f;
        Debug.Log("Player has died!");
        // Add death animation or reload scene logic here
        anim.SetTrigger("die");
        this.enabled = false; // Disable script so player can't move
        rb.linearVelocity = Vector2.zero;
    }


    private void HandleDashCooldown()
    {
        // If we are missing charges, start the cooldown timer
        if (currentDashes < maxDashes)
        {
            cooldownTimer += Time.deltaTime;

            if (cooldownTimer >= dashCooldown)
            {
                currentDashes++;
                cooldownTimer = 0f; // Reset for the next missing charge
                Debug.Log("Dash Charge Refilled! Current: " + currentDashes);
            }
        }
    }

    void OnMove(InputValue value)
    {
        if (isDashing) return;
        moveInput = value.Get<Vector2>();

        if (moveInput != Vector2.zero)
        {
            UpdateAnimation(moveInput);
        }
        anim.SetFloat("speed", moveInput.sqrMagnitude);
    }

    public void OnAttack()
    {
        // 1. Check if enough time has passed since the last click
        // 2. Check if we are already dashing or attacking
        if (Time.time >= nextAttackTime && !isDashing && !isAttacking)
        {
            nextAttackTime = Time.time + attackRate;
            StartCoroutine(ExecuteAttack());
        }
    }

    private IEnumerator ExecuteAttack()
    {
        isAttacking = true;

        // 1. Determine Direction (Snapshot for the lunge)
        Vector3 worldMousePos = mainCam.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, 10f));
        worldMousePos.z = 0;
        Vector2 attackDir = ((Vector2)worldMousePos - rb.position).normalized;

        // 2. Update Animation Parameters
        UpdateAnimation(attackDir);

        comboStep++;
        if (comboStep > 3) comboStep = 1;

        anim.SetFloat("dash_Horizontal", attackDir.x);
        anim.SetFloat("dash_Vertical", attackDir.y);
        anim.SetInteger("comboStep", comboStep);
        anim.SetTrigger("attack");

        // 3. Physical Lunge
        // Note: Hitbox activation is now handled by Animation Events
        Vector2 startPos = rb.position;
        Vector2 targetPos = startPos + (attackDir * attackLungeDistance);

        float elapsed = 0;
        while (elapsed < attackLungeDuration)
        {
            elapsed += Time.deltaTime;
            rb.MovePosition(Vector2.Lerp(startPos, targetPos, elapsed / attackLungeDuration));
            yield return null;
        }

        // 4. Combo Timing Management
        if (comboResetCoroutine != null) StopCoroutine(comboResetCoroutine);
        comboResetCoroutine = StartCoroutine(ResetComboTimer());

        isAttacking = false;
    }


    private IEnumerator ResetComboTimer()
    {
        yield return new WaitForSeconds(comboResetTime);
        comboStep = 0;
        anim.SetInteger("comboStep", 0);
    }

    private void UpdateAnimation(Vector2 dir)
    {
        anim.SetFloat("horizontal", dir.x);
        anim.SetFloat("vertical", dir.y);
    }

    public void OnMousePos(InputValue value) => mouseScreenPos = value.Get<Vector2>();

    public void OnDash()
    {
        // Only dash if we aren't already dashing AND we have charges
        if (!isDashing && currentDashes > 0)
        {
            currentDashes--;
            StartCoroutine(ExecuteDash());
        }
        else if (currentDashes <= 0)
        {
            Debug.Log("Out of Dash charges!");
        }
    }

    private IEnumerator ExecuteDash()
    {
        isDashing = true;
        if (dashTrail != null) dashTrail.emitting = true;

        Vector3 worldMousePos = mainCam.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, 10f));
        worldMousePos.z = 0;

        Vector2 startPos = rb.position;
        float distToMouse = Vector2.Distance(startPos, worldMousePos);
        Vector2 dashDirection = ((Vector2)worldMousePos - startPos).normalized;

        UpdateAnimation(dashDirection);
        anim.SetFloat("dash_Horizontal", dashDirection.x);
        anim.SetFloat("dash_Vertical", dashDirection.y);
        anim.CrossFade("Dash", 0, 0, 0f);

        float actualDashDist = Mathf.Min(distToMouse, maxDashDistance);
        Vector2 finalTarget = startPos + (dashDirection * actualDashDist);

        float elapsed = 0;
        while (elapsed < dashDuration)
        {
            elapsed += Time.deltaTime;
            float percent = elapsed / dashDuration;
            rb.MovePosition(Vector2.Lerp(startPos, finalTarget, percent));
            yield return null;
        }

        rb.MovePosition(finalTarget);

        yield return new WaitForSeconds(0.05f);
        if (dashTrail != null) dashTrail.emitting = false;

        isDashing = false;
    }

    // --- POOLING METHODS ---
    private Projectile CreateBullet()
    {
        Projectile bullet = Instantiate(bulletPrefab);
        bullet.SetPool(bulletPool);
        return bullet;
    }

    private void OnGetFromPool(Projectile bullet) => bullet.gameObject.SetActive(true);

    private void OnReleaseToPool(Projectile bullet) => bullet.gameObject.SetActive(false);

    private void OnDestroyPooled(Projectile bullet) => Destroy(bullet.gameObject);

    public void OnFire()
    {
        if (Time.time >= nextFireTime && !isDashing)
        {
            nextFireTime = Time.time + fireRate;
            StartCoroutine(StopWalking(fireRate));
            Shoot();
        }
    }

    private IEnumerator StopWalking(float t)
    {
        isAttacking = true;
        yield return new WaitForSeconds(t);
        isAttacking = false;
    }

    private void Shoot()
    {
        Vector3 worldMousePos = mainCam.ScreenToWorldPoint(new Vector3(mouseScreenPos.x, mouseScreenPos.y, 10f));
        worldMousePos.z = 0;
        Vector2 fireDir = ((Vector2)worldMousePos - (Vector2)firePoint.position).normalized;

        // "Borrow" a bullet from the pool instead of Instantiating
        Projectile bullet = bulletPool.Get();

        bullet.transform.position = firePoint.position;
        bullet.Launch(fireDir);
    }

    // Modify FixedUpdate to prevent walking during attack
    void FixedUpdate()
    {
        if (isDashing || isAttacking) return;
        rb.MovePosition(rb.position + moveInput * moveSpeed * Time.fixedDeltaTime);
    }


    public float GetCooldownProgress()
    {
        if (currentDashes >= maxDashes) return 1f;
        return cooldownTimer / dashCooldown;
    }


}