using UnityEngine;

public class IKAuthority : Authority
{
	public enum ECopyType
	{
		ribcage,
		spine
	}

	public ECopyType Copy;

	public bool Exit = true;

	public float Speed = 4f;

	private bool _E000;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		base.OnStateEnter(animator, stateInfo, layerIndex);
		PlayerBones._E006(PlayerBones.ETransitionType.In, Copy, Speed);
		_E000 = false;
	}

	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (!_E000 && Exit)
		{
			int shortNameHash = animator.GetNextAnimatorStateInfo(0).shortNameHash;
			if (shortNameHash != 0 && shortNameHash != stateInfo.shortNameHash)
			{
				PlayerBones._E006(PlayerBones.ETransitionType.Out, Copy, Speed);
				_E000 = true;
			}
		}
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (!_E000 && Exit)
		{
			PlayerBones._E006(PlayerBones.ETransitionType.Out, Copy, Speed);
			_E000 = true;
		}
	}
}
