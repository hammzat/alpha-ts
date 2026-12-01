using UnityEngine;

public class AnimatorStateDebugger : StateMachineBehaviour
{
	public string Name;

	public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		base.OnStateEnter(animator, stateInfo, layerIndex);
		Debug.Log(Name + _E914._E000(54327) + Time.frameCount);
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		base.OnStateExit(animator, stateInfo, layerIndex);
		Debug.Log(Name + _E914._E000(54304) + Time.frameCount);
	}

	public override void OnStateMachineEnter(Animator animator, int stateMachinePathHash)
	{
		base.OnStateMachineEnter(animator, stateMachinePathHash);
		Debug.Log(Name + _E914._E000(54290) + Time.frameCount);
	}

	public override void OnStateMachineExit(Animator animator, int stateMachinePathHash)
	{
		base.OnStateMachineExit(animator, stateMachinePathHash);
		Debug.Log(Name + _E914._E000(54276) + Time.frameCount);
	}
}
