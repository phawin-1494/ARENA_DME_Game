using UnityEngine;

public class EnemyIdle : StateMachineBehaviour
{
    private EnemyBehaviour enemy;
    private Transform player;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        enemy = animator.GetComponent<EnemyBehaviour>();
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) player = playerObj.transform;
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (player == null || enemy == null) return;

        float distance = Vector2.Distance(animator.transform.position, player.position);
        bool cooldownOver = Time.time >= enemy.nextAttackTime;

        // 1. Attack ONLY if in range AND cooldown is over
        if (distance <= enemy.attackRange && cooldownOver)
        {
            // IMPORTANT: Reset the nextAttackTime slightly forward IMMEDIATELY 
            // to prevent the trigger from firing again before the state machine transitions.
            enemy.nextAttackTime = Time.time + enemy.attackCooldown;

            animator.SetTrigger("attack");
            enemy.StartAttackFromState();
        }
        // 2. If player walks away, go back to Walk
        else if (distance > enemy.attackRange + 0.3f)
        {
            animator.SetBool("isWalking", true);
        }

        // Keep looking at the player
        Vector2 dir = (player.position - animator.transform.position).normalized;
        animator.SetFloat("facingX", dir.x);
    }
}
