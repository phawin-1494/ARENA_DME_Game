using UnityEngine;

public class PlayerHurtBox : MonoBehaviour
{
    [SerializeField] private float damage = 15f;
    [SerializeField] private float poiseDamage = 5f;
    [SerializeField] private string targetTag = "Enemy";

    private bool hasHit = false;

    private void OnEnable()
    {
        hasHit = false; // Reset for the new swing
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
    }
}
