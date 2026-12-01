using EFT;
using UnityEngine;

public class LActionState : StateMachineBehaviour
{
	public AnimationCurve LayerWeight;

	private int _E000 = -1;

	private bool _E001;

	public float StartTreshold = 0.9f;

	private bool _E002;

	private bool _E003;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		_E002 = false;
		_E003 = false;
		if (_E000 < 0)
		{
			_E000 = animator.GetLayerIndex(_E914._E000(41333));
		}
		if (_E000 < 0)
		{
			Debug.LogWarning(_E914._E000(41340));
		}
		_E001 = LayerWeight[0].value < LayerWeight.keys[LayerWeight.length - 1].value;
	}

	public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (_E002)
		{
			return;
		}
		int shortNameHash = animator.GetNextAnimatorStateInfo(0).shortNameHash;
		float num = 0f;
		if ((shortNameHash != 0 && shortNameHash != stateInfo.shortNameHash) || stateInfo.normalizedTime >= 1f)
		{
			_E002 = true;
			num = LayerWeight[LayerWeight.length - 1].value;
		}
		else
		{
			num = LayerWeight.Evaluate(stateInfo.normalizedTime);
		}
		animator.SetLayerWeight(_E000, num);
		if (!_E003)
		{
			if (_E001 && num >= StartTreshold)
			{
				_E003 = true;
				animator.SetTrigger(_E914._E000(13922));
			}
			else if (!_E001 && num <= StartTreshold)
			{
				_E003 = true;
				animator.SetBool(Player._E37F.USE_LEFT_HAND, value: false);
			}
		}
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (!_E001)
		{
			animator.SetLayerWeight(_E000, 0f);
			animator.SetBool(Player._E37F.USE_LEFT_HAND, value: false);
		}
	}
}
