using UnityEngine;

public class ResetPoiseOnExit : StateMachineBehaviour
{
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // We look for the EnemyBehaviour on the parent object
        if (animator.TryGetComponent<EnemyBehaviour>(out EnemyBehaviour enemy))
        {
            enemy.SetStaggerState(true);
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (animator.TryGetComponent<EnemyBehaviour>(out EnemyBehaviour enemy))
        {
            enemy.ResetPoise();
            enemy.SetStaggerState(false);
        }
    }
}
