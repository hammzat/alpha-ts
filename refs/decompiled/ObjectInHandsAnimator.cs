using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

public class ObjectInHandsAnimator : MonoBehaviour
{
	public enum PlayerState
	{
		None,
		Idle,
		Jump,
		Sprint,
		Prone
	}

	private class AnimatorParamData
	{
		[CompilerGenerated]
		private sealed class _E45A
		{
			internal int _E000;

			internal void _E000(Animator _E000)
			{
				_E000.SetTrigger(this._E000);
			}
		}

		[CompilerGenerated]
		private sealed class _E45B
		{
			internal bool _E000;

			internal _E45A _E001;

			internal void _E000(Animator _E000)
			{
				_E000.SetBool(_E001._E000, this._E000);
			}
		}

		[CompilerGenerated]
		private sealed class _E45C
		{
			internal float _E000;

			internal _E45A _E001;

			internal void _E000(Animator _E000)
			{
				_E000.SetFloat(_E001._E000, this._E000);
			}
		}

		[CompilerGenerated]
		private sealed class _E45D
		{
			internal int _E000;

			internal _E45A _E001;

			internal void _E000(Animator _E000)
			{
				_E000.SetInteger(_E001._E000, this._E000);
			}
		}

		private Action<Animator> m__E000;

		[CompilerGenerated]
		private static Action<Animator> m__E001;

		[CompilerGenerated]
		private static Action<Animator> m__E002;

		public AnimatorParamData(Animator _E000, AnimatorControllerParameter _E001)
		{
			if (_E000.IsParameterControlledByCurve(_E001.nameHash))
			{
				this.m__E000 = delegate
				{
				};
				return;
			}
			int nameHash = _E001.nameHash;
			if (_E001.type == AnimatorControllerParameterType.Bool)
			{
				bool value = _E000.GetBool(nameHash);
				this.m__E000 = delegate(Animator animator)
				{
					animator.SetBool(nameHash, value);
				};
			}
			else if (_E001.type == AnimatorControllerParameterType.Float)
			{
				float value2 = _E000.GetFloat(nameHash);
				this.m__E000 = delegate(Animator animator)
				{
					animator.SetFloat(nameHash, value2);
				};
			}
			else if (_E001.type == AnimatorControllerParameterType.Int)
			{
				int integer = _E000.GetInteger(nameHash);
				this.m__E000 = delegate(Animator animator)
				{
					animator.SetInteger(nameHash, integer);
				};
			}
			else
			{
				if (_E001.type != AnimatorControllerParameterType.Trigger)
				{
					return;
				}
				if (_E000.GetBool(nameHash))
				{
					this.m__E000 = delegate(Animator animator)
					{
						animator.SetTrigger(nameHash);
					};
				}
				else
				{
					this.m__E000 = delegate
					{
					};
				}
			}
		}

		public void _E000(Animator _E000)
		{
			this.m__E000(_E000);
		}

		[CompilerGenerated]
		private static void _E001(Animator _E000)
		{
		}

		[CompilerGenerated]
		private static void _E002(Animator _E000)
		{
		}
	}

	public const string LACTIONS_LAYER_NAME = "LActions";

	public static readonly int BOOL_IS_INVENTORY_OPENNED = Animator.StringToHash("Inventory");

	public static readonly int BOOL_IS_ACTIVE = Animator.StringToHash("Active");

	public static readonly int BOOL_FAST_HIDE = Animator.StringToHash("FastHide");

	public static readonly int BOOL_QUICK_FIRE = Animator.StringToHash("QuickFire");

	public static readonly int FLOAT_LEFT_HAND_PROGRESS = Animator.StringToHash("LeftHandProgress");

	public static readonly int PLAYER_STATE = Animator.StringToHash("PlayerState");

	public static readonly int IS_PATROL = Animator.StringToHash("Patrol");

	public static readonly int GESTURE_TRIGGER = Animator.StringToHash("Gesture");

	public static readonly int GESTURE_INDEX = Animator.StringToHash("GestureIndex");

	public int LACTIONS_LAYER_INDEX = -1;

	public Animator Animator { get; private set; }

	public bool IsInInteraction => Animator.GetBool(Player._E37F.USE_LEFT_HAND);

	public virtual Action FireEventAction => null;

	public event Action HideCompleteAction;

	public event Action DrawCompleteAction;

	public event Action<int> OnThirdAction;

	public void Gesture(int index)
	{
		Animator.SetTrigger(GESTURE_TRIGGER);
		Animator.SetFloat(GESTURE_INDEX, index);
	}

	public virtual void SetAnimator(Animator animator)
	{
		Animator = animator;
	}

	public void SetPlayerState(PlayerState state)
	{
		Animator.SetFloat(PLAYER_STATE, (float)state);
	}

	public void RebindAnimator()
	{
		AnimatorStateInfo[] array = new AnimatorStateInfo[Animator.layerCount];
		for (int i = 0; i < Animator.layerCount; i++)
		{
			ref AnimatorStateInfo reference = ref array[i];
			reference = Animator.GetCurrentAnimatorStateInfo(i);
		}
		List<AnimatorParamData> list = new List<AnimatorParamData>();
		AnimatorControllerParameter[] parameters = Animator.parameters;
		foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
		{
			list.Add(new AnimatorParamData(Animator, animatorControllerParameter));
		}
		Animator.Rebind();
		foreach (AnimatorParamData item in list)
		{
			item._E000(Animator);
		}
		for (int k = 0; k < array.Length; k++)
		{
			Animator.Play(array[k].shortNameHash, k, array[k].normalizedTime);
		}
	}

	public void SetPatrol(bool b)
	{
		Animator.SetBool(IS_PATROL, b);
	}

	public void SkipTime(float t)
	{
		Animator.Update(t);
	}

	public bool CurrentStateNameIs(int layer, string sname)
	{
		return Animator.GetCurrentAnimatorStateInfo(layer).IsName(sname);
	}

	public bool CurrentStateNameIs(int layer, string[] hash)
	{
		AnimatorStateInfo currentAnimatorStateInfo = Animator.GetCurrentAnimatorStateInfo(layer);
		return hash.Any(((AnimatorStateInfo)currentAnimatorStateInfo).IsName);
	}

	public bool GetBool(string boolParameterName)
	{
		return Animator.GetBool(boolParameterName);
	}

	public int GetInteger(string intParameterName)
	{
		return Animator.GetInteger(intParameterName);
	}

	public float GetFloat(string floatParameterName)
	{
		return Animator.GetFloat(floatParameterName);
	}

	public bool GetBool(int boolParameterHash)
	{
		return Animator.GetBool(boolParameterHash);
	}

	public int GetInteger(int intParameterHash)
	{
		return Animator.GetInteger(intParameterHash);
	}

	public float GetFloat(int floatParameterHash)
	{
		return Animator.GetFloat(floatParameterHash);
	}

	public void SetLayerWeight(int layerid, int p2)
	{
		Animator.SetLayerWeight(layerid, p2);
	}

	public void SetInventory(bool open)
	{
		Animator.SetBool(BOOL_IS_INVENTORY_OPENNED, open);
	}

	public void SetActiveParam(bool active)
	{
		Animator.SetBool(BOOL_IS_ACTIVE, active);
	}

	public void SetFastHide(bool fastHide)
	{
		Animator.SetBool(BOOL_FAST_HIDE, fastHide);
	}

	public void SetQuickFire(bool quickFire)
	{
		Animator.SetBool(BOOL_QUICK_FIRE, quickFire);
	}

	public void SetAnimationSpeed(float speed)
	{
		Animator.speed = speed;
	}

	public void SetLActionIndex(int actionIndex)
	{
		Animator.SetInteger(Player._E37F.LEFT_ACTION_INDEX, actionIndex);
	}

	public void ThirdAction(int actionIndex)
	{
		if (OnThirdAction != null)
		{
			OnThirdAction(actionIndex);
		}
	}

	public void WeapIn()
	{
		if (DrawCompleteAction != null)
		{
			DrawCompleteAction();
		}
	}

	public void WeapOut()
	{
		if (HideCompleteAction != null)
		{
			HideCompleteAction();
		}
	}

	public float GetAnimatorParameter(int hash)
	{
		return Animator.GetFloat(hash);
	}

	public float GetLeftHandProgress()
	{
		return Animator.GetFloat(FLOAT_LEFT_HAND_PROGRESS);
	}

	public float GetLayerWeight(int layerIndex)
	{
		if (layerIndex < 0)
		{
			return 0f;
		}
		return Animator.GetLayerWeight(layerIndex);
	}
}
