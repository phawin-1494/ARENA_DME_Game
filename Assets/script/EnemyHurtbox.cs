using UnityEngine;

public class EnemyHurtbox : MonoBehaviour
{
    [SerializeField] private float damage = 10f;
    [SerializeField] private string targetTag = "Player"; // Easily set in Inspector

    // To prevent hitting the player multiple times in one swing
    private bool hasHit = false;

    private void OnEnable()
    {
        hasHit = false; // Reset whenever the hitbox is turned on
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // 1. Return if we already hit something in this swing
        if (hasHit) return;

        // 2. Check the Tag
        if (collision.CompareTag(targetTag))
        {
            // 3. Try to get the Player component
            if (collision.TryGetComponent<PlayerBehaviour>(out PlayerBehaviour player))
            {
                player.Damaged(damage);
                hasHit = true; // One hit per active cycle
                Debug.Log($"Enemy hit object with tag: {targetTag}");
            }
        }
    }
}
