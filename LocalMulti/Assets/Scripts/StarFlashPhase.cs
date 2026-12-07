using UnityEngine;

public sealed class StarFlashPhase : StateMachineBehaviour
{
    private static readonly int CycleOffset = Animator.StringToHash("Cycle Offset");

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetFloat(CycleOffset, Random.value);
    }
}
