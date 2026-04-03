using UnityEngine;
using UnityEngine.Pool;

public class EnemyProjectile : MonoBehaviour
{
    public float speed = 8f;
    public float damage = 10f;
    public float lifetime = 3f;

    private Vector2 direction;
    private IObjectPool<EnemyProjectile> pool;

    public void SetPool(IObjectPool<EnemyProjectile> pool) => this.pool = pool;

    public void Launch(Vector2 dir)
    {
        direction = dir;
        // Rotate bullet to face movement direction
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        Invoke(nameof(Deactivate), lifetime);
    }

    void Update()
    {
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            if (collision.TryGetComponent<PlayerBehaviour>(out PlayerBehaviour player))
            {
                player.Damaged(damage);
                Deactivate();
            }
        }
        // Optional: hit walls
        if (collision.CompareTag("Obstacle")) Deactivate();
    }

    private void Deactivate()
    {
        CancelInvoke();
        pool.Release(this);
    }
}
