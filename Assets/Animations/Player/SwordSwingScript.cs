using UnityEngine;

public class SwordSwingScript : StateMachineBehaviour
{
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        PlayerSword.collider.enabled = true;
        PlayerSword.trail.emitting = true;
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        PlayerSword.collider.enabled = false;
        PlayerSword.trail.emitting = false;
    }
}
