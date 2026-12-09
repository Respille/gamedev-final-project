using UnityEngine;

public class SwordSwingScript : StateMachineBehaviour
{
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Debug.Log("Enabled");
        PlayerSword.collider.enabled = true;
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Debug.Log("Disabled");
        PlayerSword.collider.enabled = false;
    }
}
