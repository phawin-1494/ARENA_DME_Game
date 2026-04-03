using UnityEngine;
using UnityEngine.Pool;

public sealed class Projectile : MonoBehaviour
{
    public float speed = 15f;
    public float lifetime = 2f;
    private Rigidbody2D rb;
    private IObjectPool<Projectile> pool; // Reference to the pool it belongs to

    [SerializeField] private float damage = 15f;
    [SerializeField] private float poiseDamage = 5f;
    [SerializeField] private string targetTag = "Enemy";

    private bool hasHit = false;


    void Awake() => rb = GetComponent<Rigidbody2D>();

    // We use a custom Init instead of Start to set the pool reference
    public void SetPool(IObjectPool<Projectile> bulletPool) => pool = bulletPool;

    public void Launch(Vector2 direction)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
        rb.linearVelocity = direction * speed;

        // Return to pool after lifetime
        Invoke(nameof(ReturnToPool), lifetime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (hasHit) return;

        if (collision.CompareTag(targetTag))
        {
            if (collision.TryGetComponent<EnemyBehaviour>(out EnemyBehaviour enemy))
            {
                enemy.Damaged(damage, poiseDamage);
                hasHit = true;
                Debug.Log("Player hit: " + collision.name);
            }
        }
        ReturnToPool();
    }

    private void ReturnToPool()
    {
        CancelInvoke(); // Stop the lifetime timer if we hit something early
        pool.Release(this);
    }
}
