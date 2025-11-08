using UnityEngine;

public class DefaultAnimator 
{
    private Animator _animator;

    private readonly string _walkAnimTrigger, _idleAnimTrigger, _gatherAnimTrigger;

    public DefaultAnimator(Animator animator, string walkTriggerName, string idleTriggerName, string gatherTriggerName)
    {
        _animator = animator;

        _walkAnimTrigger = walkTriggerName;
        _idleAnimTrigger = idleTriggerName;
        _gatherAnimTrigger = gatherTriggerName;
    }

    public void PlayWalkAnim()
    {
        _animator.SetTrigger(_walkAnimTrigger); 
    }

    public void PlayIdleAnim()
    {
        _animator.SetTrigger(_idleAnimTrigger); 
    }

    public void PlayGatherAnim()
    {
        _animator.SetTrigger(_gatherAnimTrigger); 
    }
}
