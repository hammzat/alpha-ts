using RootMotion.FinalIK;
using UnityEngine;

public class IKPreference : StateMachineBehaviour
{
	public LimbIK[] footIKs = new LimbIK[0];

	public bool IKEnabledEnter;

	public bool IKEnabledExit;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (footIKs.Length == 0)
		{
			_E000(animator);
		}
		LimbIK[] array = footIKs;
		foreach (LimbIK limbIK in array)
		{
			limbIK.enabled = IKEnabledEnter;
		}
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		if (footIKs.Length == 0)
		{
			_E000(animator);
		}
		LimbIK[] array = footIKs;
		foreach (LimbIK limbIK in array)
		{
			limbIK.enabled = IKEnabledExit;
		}
	}

	private void _E000(Animator _E000)
	{
		footIKs = _E000.gameObject.GetComponentsInChildren<LimbIK>();
	}
}
