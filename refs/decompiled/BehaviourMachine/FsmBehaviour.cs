using System;
using UnityEngine;

namespace BehaviourMachine;

[AddComponentMenu("")]
[Obsolete("Please use the StateMachine instead. Drag and drop the Plugins/BehaviourMachine/Wrapper/StateMachine.cs script in the Script property of the FsmBehaviour.")]
public class FsmBehaviour : StateMachine
{
	public override void OnValidate()
	{
		base.OnValidate();
		Print.LogWarning(_E914._E000(22084));
	}
}
