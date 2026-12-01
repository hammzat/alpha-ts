using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

public class PlayerStateContainer : StateMachineBehaviour
{
	public EPlayerState Name;

	public float RotationSpeedClamp = 99f;

	public float StateSensitivity = 1f;

	public float AnimationAuthority;

	public float AuthoritySpeed = 4f;

	[CompilerGenerated]
	private MovementState _E000;

	public MovementState EncapsulatedState
	{
		[CompilerGenerated]
		get
		{
			return _E000;
		}
		[CompilerGenerated]
		set
		{
			_E000 = value;
		}
	}

	public virtual void _E210(_E4FB _E000, Func<EPlayerState, _E4FB, MovementState> _E001)
	{
		EncapsulatedState = _E001(Name, _E000);
		if (EncapsulatedState == null)
		{
			Debug.LogWarning(string.Concat(Name, _E914._E000(60030)));
			return;
		}
		EncapsulatedState._E1FF(_E000);
		EncapsulatedState.RotationSpeedClamp = RotationSpeedClamp;
		EncapsulatedState.StateSensitivity = StateSensitivity;
		EncapsulatedState.AnimationAuthority = AnimationAuthority;
		EncapsulatedState.AuthoritySpeed = AuthoritySpeed;
		EncapsulatedState.Name = Name;
	}

	public sealed override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		EncapsulatedState._E000(animator, stateInfo, layerIndex);
	}

	public sealed override void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		EncapsulatedState._E001(animator, stateInfo, layerIndex);
	}

	public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
	{
		EncapsulatedState._E002(animator, stateInfo, layerIndex);
	}
}
