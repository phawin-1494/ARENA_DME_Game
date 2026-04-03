using UnityEngine;

public class EnemyWalk : StateMachineBehaviour
{
    private EnemyBehaviour enemy;
    private Transform player;
    private Rigidbody2D rb;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        enemy = animator.GetComponent<EnemyBehaviour>();
        rb = animator.GetComponent<Rigidbody2D>();

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (player == null || enemy == null) return;

        float distance = Vector2.Distance(animator.transform.position, player.position);

        // If we are close enough, switch to Idle. 
        // Idle will then decide if it's time to attack or wait.
        if (distance <= enemy.attackRange)
        {
            animator.SetBool("isWalking", false);
        }
        else
        {
            Vector2 direction = (player.position - animator.transform.position).normalized;
            rb.linearVelocity = direction * enemy.moveSpeed;
            animator.SetFloat("facingX", direction.x);
        }
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }
}