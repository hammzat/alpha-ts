using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using Systems.Effects;
using Comfort.Common;
using EFT.Animations;
using EFT.AssetsManager;
using EFT.Ballistics;
using EFT.InventoryLogic;
using EFT.Quests;
using EFT.UGUI;
using RootMotion.FinalIK;
using UnityEngine;
using UnityEngine.Networking;

namespace EFT;

public class Player : NetworkBehaviour, _E44B, _E495
{
	protected internal class SinglePlayerInventoryController : PlayerInventoryController
	{
		internal SinglePlayerInventoryController(Player _E000, Profile _E001)
			: base(_E000, _E001)
		{
		}

		internal override void Execute(_E400 operation, _E8D5 callback)
		{
			StaticManager._E003(_E000(operation, callback));
		}

		private new IEnumerator _E000(_E400 _E000, _E8D5 _E001)
		{
			yield return null;
			base.Execute(_E000, _E001);
		}
	}

	public static class _E37F
	{
		public enum ELeftActions
		{
			None,
			Start,
			Process
		}

		public const float SPEED_MIN = 0f;

		public const float SPEED_MAX = 1f;

		public const float MIN_WALKING_SPEED = 0f;

		public const float PRONE_THRESHOLD = 0.3f;

		public const float MAX_WEIGHT = 40f;

		public const float MAX_OVERWEIGHT = 70f;

		public static readonly int POSE_LEVEL_PARAM_HASH = Animator.StringToHash(_E914._E000(12614));

		public static readonly int DIRECTION_X_PARAM_HASH = Animator.StringToHash(_E914._E000(12616));

		public static readonly int DIRECTION_Y_PARAM_HASH = Animator.StringToHash(_E914._E000(12599));

		public static readonly int DIRECTION_PARAM_HASH = Animator.StringToHash(_E914._E000(12606));

		public static readonly int SPEED_PARAM_HASH = Animator.StringToHash(_E914._E000(12583));

		public static readonly int DELTA_ROTATION_PARAM_HASH = Animator.StringToHash(_E914._E000(12585));

		public static readonly int ROTATE_SPEED_PARAM_HASH = Animator.StringToHash(_E914._E000(12571));

		public static readonly int SPRINT_PARAM_HASH = Animator.StringToHash(_E914._E000(12551));

		public static readonly int JUMP_PARAM_HASH = Animator.StringToHash(_E914._E000(12552));

		public static readonly int LANDING_PARAM_HASH = Animator.StringToHash(_E914._E000(12790));

		public static readonly int FALLING_DOWN_PARAM_HASH = Animator.StringToHash(_E914._E000(12798));

		public static readonly int AIM_ANGLE_PARAM_HASH = Animator.StringToHash(_E914._E000(12778));

		public static readonly int INERT_PARAM_HASH = Animator.StringToHash(_E914._E000(12752));

		public static readonly int PRONE_PARAM_HASH = Animator.StringToHash(_E914._E000(12762));

		public static readonly int PRONE_RELOAD_PARAM_HASH = Animator.StringToHash(_E914._E000(12764));

		public static readonly int KICK_PARAM_HASH = Animator.StringToHash(_E914._E000(12744));

		public static readonly int KICK_DOOR_PARAM_HASH = Animator.StringToHash(_E914._E000(12723));

		public static readonly int PLAYER_IN_DOOR_KICKPOSE_PARAM_HASH = Animator.StringToHash(_E914._E000(12730));

		public static readonly int LOOT_PARAM_HASH = Animator.StringToHash(_E914._E000(3662));

		public static readonly int TILT = Animator.StringToHash(_E914._E000(12717));

		public static readonly int HIDE_WEAPON = Animator.StringToHash(_E914._E000(12688));

		public static readonly int DRAW_WEAPON = Animator.StringToHash(_E914._E000(12701));

		public static readonly int FIRST_PERSON_ACTION = Animator.StringToHash(_E914._E000(12682));

		public static readonly int USE_LEFT_HAND = Animator.StringToHash(_E914._E000(13942));

		public static readonly int HAND_READY_TRIGGER = Animator.StringToHash(_E914._E000(13922));

		public static readonly int LEFT_ACTION_INDEX = Animator.StringToHash(_E914._E000(13928));

		public static readonly Vector2 STAND_POSE_ROTATION_PITCH_RANGE = new Vector2(-90f, 90f);

		public static readonly Vector2 SPRINT_POSE_ROTATION_PITCH_RANGE = new Vector2(-70f, 60f);

		public static readonly Vector2 PRONE_POSE_ROTATION_PITCH_RANGE = new Vector2(-16f, 25f);

		public static readonly Vector2 POSE_RANGE = new Vector2(0f, 1f);

		public static readonly Vector2 TILT_RANGE = new Vector2(-5f, 5f);
	}

	public enum EMouseSensitivityModifier
	{
		Armor
	}

	public enum ESpeedLimit
	{
		BarbedWire,
		HealthCondition,
		Aiming,
		Armor,
		SurfaceNormal
	}

	public interface _E380
	{
		EPlayerState ExitState { get; set; }

		int[] AnimatorStates { get; set; }
	}

	public class _E381
	{
		public string[] AnimatorStates = new string[0];

		public EPlayerState ExitState;

		public bool _E000(Player _E000)
		{
			string[] animatorStates = AnimatorStates;
			foreach (string name in animatorStates)
			{
				if (_E000.Animator.GetCurrentAnimatorStateInfo(0).IsName(name))
				{
					return true;
				}
			}
			return false;
		}
	}

	[Serializable]
	public class ValueBlender
	{
		protected float _target;

		protected float _startTime;

		protected float _startValue;

		public float Speed = 1f;

		public float Target
		{
			get
			{
				return _target;
			}
			set
			{
				if (Target != value)
				{
					_startValue = Value;
					_startTime = Time.time;
					_target = value;
				}
			}
		}

		public virtual float Value
		{
			get
			{
				return Mathf.Clamp01(_startValue + (Time.time - _startTime) * Speed * Mathf.Sign(_target - 0.5f));
			}
			set
			{
			}
		}
	}

	[Serializable]
	public class BetterValueBlender : ValueBlender
	{
		public override float Value
		{
			get
			{
				return (!(_startValue > base.Target)) ? Mathf.Clamp(_startValue + (Time.time - _startTime) * Speed * Mathf.Sign(base.Target - _startValue), _startValue, base.Target) : Mathf.Clamp(_startValue + (Time.time - _startTime) * Speed * Mathf.Sign(base.Target - _startValue), base.Target, _startValue);
			}
			set
			{
				_startValue = value;
				_target = value;
				_startTime = Time.time;
			}
		}
	}

	public class _E382 : ValueBlender
	{
		public override float Value => EFTHardSettings.Instance.CURVA.Evaluate(base.Value);
	}

	internal class EmptyHandsController : ItemHandsController, _E49D, _E49E
	{
		public abstract class _E383 : _E3C1
		{
			protected new readonly EmptyHandsController _E000;

			public _E383(EmptyHandsController _E000)
			{
				this._E000 = _E000;
			}

			public new void Start()
			{
				base.Start();
			}

			public virtual void _E135()
			{
				_E000();
			}

			public virtual void _E136()
			{
				_E000();
			}

			public virtual void _E137(Action _E000)
			{
				base._E000();
			}

			public virtual void _E138()
			{
				_E000();
			}
		}

		public class _E384 : _E383
		{
			private new Action _E000;

			private new Action _E001;

			private bool _E002;

			public _E384(EmptyHandsController _E000)
				: base(_E000)
			{
			}

			public void Start(Action callback)
			{
				_E000 = callback;
				_E002 = false;
				Start();
				base._E000.m__E001.SetActiveParam(active: true);
			}

			public override void Reset()
			{
				base.Reset();
				_E000 = null;
				_E001 = null;
				_E002 = false;
			}

			public override void _E136()
			{
				State = EOperationState.Finished;
				if (!_E002)
				{
					base._E000.InitiateOperation<_E385>().Start();
				}
				else
				{
					base._E000.InitiateOperation<_E386>().Start(_E001);
				}
				_E000();
			}

			public override void _E137(Action _E000)
			{
				_E001 = _E000;
				_E002 = true;
				this._E000();
				_E000();
			}
		}

		public class _E385 : _E383
		{
			private new const float _E000 = 300f;

			private new float _E001;

			public _E385(EmptyHandsController _E000)
				: base(_E000)
			{
			}

			public new void Start()
			{
				base.Start();
				_E001 = 0f;
			}

			public override void Reset()
			{
				_E001 = 0f;
				base.Reset();
			}

			public override void _E137(Action _E000)
			{
				UnityEngine.Debug.Log(_E914._E000(13897));
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E386>().Start(_E000);
			}

			public override void Update(float deltaTime)
			{
				_E001 += deltaTime;
				if (_E001 > 300f)
				{
					base._E000.m__E001.Idle();
					_E001 = 0f;
				}
			}

			public override void _E138()
			{
				base._E000.m__E001.LookTrigger();
			}
		}

		private class _E386 : _E383
		{
			private new Action _E000;

			public _E386(EmptyHandsController _E000)
				: base(_E000)
			{
			}

			public void Start(Action onHidden)
			{
				UnityEngine.Debug.Log(_E914._E000(13884));
				_E000 = onHidden;
				Start();
				_E135();
			}

			public override void Reset()
			{
				_E000 = null;
				base.Reset();
			}

			public override void _E135()
			{
				State = EOperationState.Finished;
				_E000();
			}

			public override void _E137(Action _E000)
			{
				this._E000 = (Action)Delegate.Combine(this._E000, _E000);
			}
		}

		[CompilerGenerated]
		private sealed class _E388
		{
			internal Action _E000;

			internal EmptyHandsController _E001;

			internal void _E000()
			{
				_E001._player.StartCoroutine(_E001._E004(this._E000));
			}
		}

		[CompilerGenerated]
		private sealed class _E389
		{
			internal Action _E000;

			internal void _E000()
			{
				this._E000();
			}
		}

		private new ObjectInHands m__E000;

		private new FirearmsAnimator m__E001;

		public new _E34B Item => base.Item as _E34B;

		protected new _E383 _E000 => base.CurrentHandsOperation as _E383;

		protected new virtual bool _E001 => true;

		public override float _E127(int _E000)
		{
			return this.m__E001.GetAnimatorParameter(_E000);
		}

		public override void _E128(bool _E000)
		{
			this.m__E001.SetPickup(_E000);
		}

		public override void _E129(bool _E000, int _E001)
		{
			this.m__E001.SetInteract(_E000, _E001);
		}

		public override void _E12A(bool _E000)
		{
			this.m__E001.SetLooting(_E000);
		}

		public override bool _E12B()
		{
			return this.m__E001.IsInInteraction;
		}

		protected override Dictionary<Type, OperationFactoryDelegate> GetOperationFactoryDelegates()
		{
			Dictionary<Type, OperationFactoryDelegate> dictionary = new Dictionary<Type, OperationFactoryDelegate>();
			dictionary.Add(typeof(_E384), () => new _E384(this));
			dictionary.Add(typeof(_E385), () => new _E385(this));
			dictionary.Add(typeof(_E386), () => new _E386(this));
			return dictionary;
		}

		internal static _E000 _E000<_E000>(Player _E000) where _E000 : EmptyHandsController
		{
			_E34B obj = new _E34B(Guid.NewGuid().ToString(), new _E34A());
			_E000 val = ItemHandsController._E000<_E000>(_E000, obj);
			((EmptyHandsController)val).m__E000 = val._controllerObject.GetComponent<ObjectInHands>();
			((EmptyHandsController)val).m__E000.transform.SetParent(_E000.WeaponRoot.parent);
			((EmptyHandsController)val).m__E000._E1F2(val._player.ProceduralWeaponAnimation, null, _E000._E073());
			_E000.ProceduralWeaponAnimation._E004(_E000.WeaponRoot);
			((EmptyHandsController)val).m__E001 = ((EmptyHandsController)val).m__E000.GetComponentInChildren<FirearmsAnimator>();
			val._E001();
			val._player.HandsAnimator = ((EmptyHandsController)val).m__E001;
			val._player._animators[1] = ((EmptyHandsController)val).m__E001.Animator;
			val._player._E033();
			return val;
		}

		private void _E001()
		{
			this.m__E001.DrawCompleteAction += _E003;
			this.m__E001.HideCompleteAction += _E002;
			this.m__E001.OnThirdAction += base._E001;
		}

		private void _E002()
		{
			this._E000._E135();
		}

		private void _E003()
		{
			this._E000._E136();
		}

		public override void _E12C(float _E000, Action _E001)
		{
			UnityEngine.Debug.Log(_E914._E000(13915));
			this.m__E001.SetAnimationSpeed(_E000);
			Action callback = delegate
			{
				_player.StartCoroutine(_E004(_E001));
			};
			InitiateOperation<_E384>().Start(callback);
		}

		public override void _E12D(float _E000, Action _E001, bool _E002)
		{
			UnityEngine.Debug.Log(_E914._E000(13917));
			if (Destroyed)
			{
				this._E000._E137(_E001);
				return;
			}
			base.Destroyed = true;
			UnityEngine.Debug.Log(_E914._E000(13888));
			Action action = delegate
			{
				_E001();
			};
			this._E000._E137(action);
		}

		public override void _E12E()
		{
			for (int i = 0; i < base.WeaponRoot.childCount; i++)
			{
				GameObject obj = base.WeaponRoot.GetChild(i).gameObject;
				UnityEngine.Object.DestroyImmediate(obj);
			}
			UnityEngine.Object.DestroyImmediate(_controllerObject.gameObject);
			UnityEngine.Object.DestroyImmediate(this.m__E001);
		}

		public override bool _E12F(Item _E000, IContainer _E001)
		{
			return false;
		}

		public override void _E130(Item _E000, IContainer _E001, _E8D5 _E002)
		{
			throw new NotImplementedException();
		}

		public override bool _E131(Item _E000, IContainer _E001)
		{
			return false;
		}

		public override void _E132(Item _E000, IContainer _E001, _E8D5 _E002)
		{
			throw new NotImplementedException();
		}

		public virtual void _E133()
		{
			this._E000._E138();
		}

		private IEnumerator _E004(Action _E000)
		{
			while (!this._E001)
			{
				yield return null;
			}
			_E000();
		}

		public override bool _E134()
		{
			return true;
		}

		[CompilerGenerated]
		private _E3C1 _E005()
		{
			return new _E384(this);
		}

		[CompilerGenerated]
		private _E3C1 _E006()
		{
			return new _E385(this);
		}

		[CompilerGenerated]
		private _E3C1 _E007()
		{
			return new _E386(this);
		}
	}

	internal class FirearmController : ItemHandsController, _E49D, _E49F
	{
		public abstract class _E38A : _E3C1
		{
			protected new readonly FirearmController _E000;

			[CompilerGenerated]
			private new static Func<Slot, Item> m__E001;

			[CompilerGenerated]
			private static Func<Slot, Item> m__E002;

			[CompilerGenerated]
			private static Func<Slot, Item> m__E003;

			protected _E38A(FirearmController _E000)
			{
				this._E000 = _E000;
			}

			public virtual void _E152()
			{
				base._E000();
			}

			public virtual void _E153()
			{
				base._E000();
			}

			public virtual void _E154()
			{
				base._E000();
			}

			public virtual void _E155()
			{
				base._E000();
			}

			public virtual void _E156()
			{
				base._E000();
			}

			public virtual void _E157()
			{
				base._E000();
			}

			public virtual void _E158()
			{
				base._E000();
			}

			public virtual void _E159(bool _E000)
			{
				base._E000();
			}

			public virtual void _E15A(Weapon.EFireMode _E000)
			{
				base._E000();
			}

			public virtual void _E15B()
			{
				base._E000();
			}

			public virtual void _E15C()
			{
				base._E000();
			}

			public virtual void _E15D(bool _E000)
			{
				base._E000();
			}

			public virtual void _E15E(bool _E000)
			{
				base._E000();
			}

			public virtual void _E15F(bool _E000)
			{
				base._E000();
			}

			public virtual void _E160()
			{
				base._E000();
			}

			public virtual void _E161()
			{
				base._E000();
			}

			public virtual void _E162()
			{
				base._E000();
			}

			public virtual void _E163()
			{
				base._E000();
			}

			public virtual void _E164()
			{
				base._E000();
			}

			public virtual void _E138()
			{
				base._E000();
			}

			public virtual void _E165(Item _E000, Slot _E001, _E8D5 _E002)
			{
				base._E000();
				_E002?.Invoke(_E914._E000(13986));
			}

			public virtual void _E166(Item _E000, Slot _E001, _E8D5 _E002)
			{
				base._E000();
				_E002?.Invoke(_E914._E000(13965));
			}

			public virtual void _E167(_E2B6 _E000, _E362 _E001, _E8D5 _E002)
			{
				base._E000();
				_E002?.Invoke(_E914._E000(14168));
			}

			public virtual void _E168(_E2B6 _E000, _E362 _E001, _E8D5 _E002)
			{
				base._E000();
				_E002?.Invoke(_E914._E000(14168));
			}

			public virtual void _E169(_E23A _E000, _E8D5 _E001)
			{
				base._E000();
				_E001?.Invoke(_E914._E000(14168));
			}

			public virtual bool _E16A()
			{
				return false;
			}

			public virtual void _E16B()
			{
				base._E000();
			}

			public virtual void _E16C()
			{
				base._E000();
			}

			public override void Update(float deltaTime)
			{
			}

			public virtual void _E16D()
			{
				base._E000();
			}

			public virtual void _E136()
			{
				base._E000();
			}

			public virtual void _E137(Action _E000, bool _E001)
			{
				base._E000();
			}

			public virtual void _E135()
			{
				base._E000();
			}

			public virtual void _E16E()
			{
				base._E000();
			}

			public virtual void _E16F()
			{
				base._E000();
			}

			public virtual void _E170()
			{
				base._E000();
			}

			public virtual void _E171()
			{
				base._E000();
			}

			public virtual void _E172(bool _E000)
			{
				this._E000._E00A.SetPickup(_E000);
			}

			public virtual void _E173(bool _E000, int _E001)
			{
				this._E000._E00A.SetInteract(_E000, _E001);
			}

			public virtual void _E174(bool _E000)
			{
				this._E000._E00A.SetLooting(_E000);
			}

			public virtual void _E175()
			{
				base._E000();
			}

			public virtual void _E176()
			{
				base._E000();
			}

			public virtual void _E177()
			{
				base._E000();
			}

			public virtual void _E178()
			{
				base._E000();
			}

			public virtual void _E179()
			{
				if (this._E000._player.OnTimeBeingWatched != null)
				{
					this._E000._player.OnTimeBeingWatched();
				}
			}

			public virtual void _E17A()
			{
				base._E000();
			}

			public virtual void _E17B()
			{
				base._E000();
			}

			public new void _E000()
			{
				IEnumerable<_E28B> enumerable = this._E000.Item.AllSlots.Select((Slot _E000) => _E000.ContainedItem).OfType<_E28B>();
				foreach (_E28B item in enumerable)
				{
					item._E0CB();
				}
				this._E000._E000._E01B();
			}

			public new void _E001()
			{
				List<_E28B> list = this._E000.Item.AllSlots.Select((Slot _E000) => _E000.ContainedItem).OfType<_E28B>().ToList();
				if (list.Count <= 0)
				{
					return;
				}
				foreach (_E28B item in list)
				{
					item.IsActive = !item.IsActive;
				}
				this._E000._E00A.ModToggleTrigger();
				this._E000._E000._E01B();
			}

			public virtual void _E17C()
			{
				List<_E313> list = this._E000.Item.AllSlots.Select((Slot _E000) => _E000.ContainedItem).OfType<_E313>().ToList();
				if (list.Count <= 0)
				{
					return;
				}
				bool flag = false;
				foreach (_E313 item in list)
				{
					if (item.SightModesCount > 0)
					{
						flag = true;
					}
					item._E000();
				}
				if (flag)
				{
					this._E000._E00A.ModToggleTrigger();
					this._E000._E000._E01C();
				}
			}

			public virtual bool _E17D()
			{
				return false;
			}

			[CompilerGenerated]
			private static Item _E002(Slot _E000)
			{
				return _E000.ContainedItem;
			}

			[CompilerGenerated]
			private static Item _E003(Slot _E000)
			{
				return _E000.ContainedItem;
			}

			[CompilerGenerated]
			private static Item _E004(Slot _E000)
			{
				return _E000.ContainedItem;
			}
		}

		public class _E38B : _E38A
		{
			private new Action _E000;

			private new Action _E001;

			private bool _E002;

			public _E38B(FirearmController _E000)
				: base(_E000)
			{
			}

			public void Start(Action onWeaponAppear)
			{
				_E000 = onWeaponAppear;
				base.Start();
				base._E000._E00A.SetActiveParam(active: true);
				base._E000._player.Skills._E009(base._E000.Item);
			}

			public override void Reset()
			{
				base.Reset();
				_E000 = null;
				_E001 = null;
			}

			public override void _E157()
			{
				_E2B6 obj = base._E000.Item._E007();
				_E260 obj2 = obj.Cartridges._E008(base._E000._player._E003);
				base._E000._E00A.SetAmmoOnMag(obj.Count);
				bool flag = false;
				Slot[] chambers = base._E000.Item.Chambers;
				for (int i = 0; i < chambers.Length; i++)
				{
					if (flag)
					{
						break;
					}
					flag |= chambers[i].Add(obj2);
				}
				base._E000._E00A.SetAmmoInChamber(base._E000.Item.ChamberAmmoCount);
				base._E000._E000._E003(obj2);
			}

			public override void _E136()
			{
				_E000();
				State = EOperationState.Finished;
				_E38D obj = base._E000.InitiateOperation<_E38D>();
				obj.Start();
				if (_E001 != null)
				{
					obj._E137(_E001, _E002);
				}
				_E001 = null;
			}

			public override void _E137(Action _E000, bool _E001)
			{
				_E002 = _E001;
				this._E001 = _E000;
			}

			public override void _E15E(bool _E000)
			{
				base._E000.m__E00E = _E000;
				base._E000._E00A.SetInventory(_E000);
			}
		}

		public class _E38C : _E38A
		{
			private new Action _E000;

			public _E38C(FirearmController _E000)
				: base(_E000)
			{
			}

			public void Start(Action onHidden, bool fastDrop = false)
			{
				_E000 = onHidden;
				base.Start();
				base._E000._E00A.SetActiveParam(active: false);
				base._E000._E00A.SetFastHide(fastDrop);
			}

			public override void Reset()
			{
				_E000 = null;
				base.Reset();
			}

			public override void _E135()
			{
				State = EOperationState.Finished;
				_E000();
			}

			public override void _E137(Action _E000, bool _E001)
			{
				this._E000 = (Action)Delegate.Combine(this._E000, _E000);
			}
		}

		public class _E38D : _E38A
		{
			private new float _E000;

			private new bool _E001;

			public _E38D(FirearmController _E000)
				: base(_E000)
			{
			}

			public new void Start()
			{
				base.Start();
				_E000 = 0f;
			}

			public override void Update(float deltaTime)
			{
				if (!base._E000.IsAiming && !base._E000.m__E00E && base._E000._E00A.IsIdling())
				{
					_E000 += deltaTime;
				}
				else
				{
					_E000 = 0f;
				}
				if ((double)_E000 > EFTHardSettings.Instance.IDLING_MAX_TIME && (double)base._E000._player.MovementIdlingTime > EFTHardSettings.Instance.IDLING_MAX_TIME)
				{
					base._E000._E00A.Idle();
					_E000 = 0f;
				}
			}

			public override void _E162()
			{
				_E15F(_E000: false);
			}

			public override void _E161()
			{
			}

			public override void _E164()
			{
				_E15F(_E000: false);
			}

			public override void _E163()
			{
				_E15F(_E000: false);
			}

			public override void _E15F(bool _E000)
			{
				if (!_E000 || !EFTHardSettings.Instance.NO_AIM_STATES.Contains(base._E000._player.CurrentState.Name))
				{
					if (base._E000.m__E00C > EFTHardSettings.Instance.STOP_AIMING_AT && _E000)
					{
						base._E000.m__E010 = false;
						return;
					}
					base._E000.IsAiming = _E000;
					this._E000 = 0f;
				}
			}

			public override void _E15E(bool _E000)
			{
				_E15F(_E000: false);
				_E15D(_E000: false);
				base._E000.m__E00E = _E000;
				base._E000._E00A.SetInventory(_E000);
			}

			public override void _E15D(bool _E000)
			{
				if (_E000 && base._E000._player.CurrentState.Name == EPlayerState.Sprint)
				{
					return;
				}
				base._E000._E003 = _E000;
				if (base._E000._E003 && base._E000.Item.ChamberAmmoCount > 0)
				{
					State = EOperationState.Finished;
					base._E000.InitiateOperation<_E3A3>().Start();
					return;
				}
				base._E000._E00A.SetFire(_E000);
				if (_E000)
				{
					base._E000._E14D();
				}
			}

			public override void _E160()
			{
				int selectedFiremodIndex = base._E000.Item.selectedFiremodIndex;
				int selectedFiremodIndex2 = (selectedFiremodIndex + 1) % base._E000.Item.WeapFireType.Length;
				base._E000.Item.selectedFiremodIndex = selectedFiremodIndex2;
				base._E000._E00A.SetFireMode(base._E000.Item.SelectedFireMod);
			}

			public override void _E138()
			{
				base._E000._E00A.LookTrigger();
			}

			public override void _E137(Action _E000, bool _E001)
			{
				_E15F(_E000: false);
				_E15D(_E000: false);
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E38C>().Start(_E000, _E001);
			}

			public override bool _E17D()
			{
				return true;
			}

			public override void _E167(_E2B6 _E000, _E362 _E001, _E8D5 _E002)
			{
				_E15F(_E000: false);
				_E15D(_E000: false);
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E395>().Start(_E000, _E001, _E002, fastReload: false);
			}

			public override void _E168(_E2B6 _E000, _E362 _E001, _E8D5 _E002)
			{
				_E15F(_E000: false);
				_E15D(_E000: false);
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E395>().Start(_E000, _E001, _E002, fastReload: true);
			}

			public override void _E169(_E23A _E000, _E8D5 _E001)
			{
				_E15F(_E000: false);
				_E15D(_E000: false);
				State = EOperationState.Finished;
				if (base._E000.Item.ReloadMode == Weapon.EReloadMode.OnlyBarrel)
				{
					if (base._E000.Item.ChamberAmmoCount < base._E000.Item.Chambers.Length)
					{
						base._E000.InitiateOperation<_E397>().Start(_E000, _E001);
					}
				}
				else if (base._E000.Item._E007().Count < base._E000.Item._E007().MaxCount)
				{
					base._E000.InitiateOperation<_E396>().Start(_E000, _E001);
				}
			}

			public override void _E16E()
			{
				if (base._E000.Item._E007() != null)
				{
					if (base._E000 != null && base._E000.Item != null && base._E000._player.PointOfView == EPointOfView.FirstPerson)
					{
						_E049<GameUI>.Instance.BattleUiScreen._ammoCountPanel._E000(base._E000.Item._E007().Count, base._E000.Item._E007().MaxCount, base._E000.CurrentMasteringLevel);
					}
					_E15F(_E000: false);
					base._E000._E00A.CheckAmmo();
				}
			}

			public override void _E16F()
			{
				_E15F(_E000: false);
				base._E000._E00A.CheckChamber();
			}

			public override bool _E16A()
			{
				return true;
			}

			public override void _E166(Item _E000, Slot _E001, _E8D5 _E002)
			{
				State = EOperationState.Finished;
				if (_E000 is _E260)
				{
					base._E000.InitiateOperation<_E39C>().Start((_E260)_E000, _E001, _E002);
				}
				else if (_E000 is _E2B6 && base._E000.Item.ReloadMode == Weapon.EReloadMode.ExternalMagazine)
				{
					base._E000.InitiateOperation<_E39B>().Start((_E2B6)_E000, _E001, _E002);
				}
				else
				{
					base._E000.InitiateOperation<_E399>().Start(_E000, _E001, _E002);
				}
			}

			public override void _E165(Item _E000, Slot _E001, _E8D5 _E002)
			{
				State = EOperationState.Finished;
				if (_E000 is _E2B6 && base._E000.Item.ReloadMode == Weapon.EReloadMode.ExternalMagazine)
				{
					base._E000.InitiateOperation<_E39A>().Start((_E2B6)_E000, _E001, _E002);
				}
				else if (_E000 is _E260 && base._E000.Item.ReloadMode != Weapon.EReloadMode.OnlyBarrel)
				{
					if (base._E000.Item.ReloadMode == Weapon.EReloadMode.ExternalMagazine && base._E000.Item._E007() != null)
					{
						_E002(_E914._E000(14141));
					}
					else if (base._E000.Item.ReloadMode == Weapon.EReloadMode.InternalMagazine && base._E000.Item._E008() > 0)
					{
						_E002(_E914._E000(14331));
					}
					else
					{
						base._E000.InitiateOperation<_E39D>().Start((_E260)_E000, _E001, _E002);
					}
				}
				else
				{
					base._E000.InitiateOperation<_E398>().Start(_E000, _E001, _E002);
				}
			}

			public override void _E178()
			{
				_E2AE obj = base._E000.Item._E00A();
				if (obj != null)
				{
					State = EOperationState.Finished;
					base._E000.InitiateOperation<_E391>().Start(isLauncherEnabled: true);
				}
			}
		}

		public class _E38E : _E38A
		{
			public _E38E(FirearmController _E000)
				: base(_E000)
			{
			}

			public new void Start()
			{
				base.Start();
			}

			public override void _E178()
			{
				_E000();
			}

			private new void _E000()
			{
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E391>().Start(isLauncherEnabled: false);
			}

			public override void _E15D(bool _E000)
			{
				_E2AE obj = base._E000.Item._E00A();
				if (_E000 && obj.Slots[0].ContainedItem != null)
				{
					base._E000._E00A.SetFire(fire: true);
					State = EOperationState.Finished;
					base._E000.InitiateOperation<_E390>().Start();
				}
			}

			public override void _E169(_E23A _E000, _E8D5 _E001)
			{
				_E2AE obj = base._E000.Item._E00A();
				if (obj.Slots[0].ContainedItem == null)
				{
					State = EOperationState.Finished;
					base._E000.InitiateOperation<_E38F>().Start(_E000, _E001);
				}
			}

			public override void _E15E(bool _E000)
			{
				base._E000._E00A.SetInventory(_E000);
				this._E000();
			}

			public override bool _E16A()
			{
				return true;
			}
		}

		public class _E38F : _E38A
		{
			private new _E8D5 _E000;

			private new _E23A _E001;

			private bool _E002;

			private _E260 _E003;

			private GameObject _E004;

			public _E38F(FirearmController _E000)
				: base(_E000)
			{
			}

			public void Start(_E23A ammoPack, _E8D5 callback)
			{
				base.Start();
				_E001 = ammoPack;
				_E000 = callback;
				base._E000._E00A.Reload(b: true);
			}

			public override void Reset()
			{
				_E001 = null;
				_E000 = null;
				_E003 = null;
				_E004 = null;
				base.Reset();
			}

			public override void _E157()
			{
				_E2AE obj = base._E000.Item._E00A();
				bool flag = obj.Slots[0].Add(_E003);
				base._E000._E00A.Reload(b: false);
				State = EOperationState.Finished;
				if (_E002)
				{
					base._E000._E00A.SetInventory(_E002);
					base._E000.InitiateOperation<_E391>().Start(isLauncherEnabled: false);
				}
				else
				{
					base._E000.InitiateOperation<_E38E>().Start();
				}
				if (_E000 != null)
				{
					_E000();
				}
			}

			public override void _E15E(bool _E000)
			{
				_E002 = _E000;
			}

			public override void _E154()
			{
				_E003 = _E001._E001(base._E000._player._E003, base._E000._player._E003);
				_E004 = _E049<_E4E2>.Instance._E00A(_E003);
				Transform parent = _E5BB._E012(base._E000.WeaponRoot, _E914._E000(14258));
				_E004.transform.SetParent(parent);
				_E004.transform.localPosition = Vector3.zero;
				_E004.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
			}
		}

		public class _E390 : _E38A
		{
			private new const string m__E000 = "launcher_";

			private new Transform m__E001;

			private bool _E002;

			[CompilerGenerated]
			private static Func<Slot, bool> _E003;

			public _E390(FirearmController _E000)
				: base(_E000)
			{
			}

			public new void Start()
			{
				base.Start();
				Transform transform = _E5BB._E012(base._E000.WeaponRoot.transform, _E914._E000(14265));
				this.m__E001 = _E5BB._E012(transform, _E914._E000(14247));
			}

			public override void _E15C()
			{
				base._E000._E00A.SetFire(fire: false);
				State = EOperationState.Finished;
				if (_E002)
				{
					base._E000._E00A.SetInventory(_E002);
					base._E000.InitiateOperation<_E391>().Start(isLauncherEnabled: false);
				}
				else
				{
					base._E000.InitiateOperation<_E38E>().Start();
				}
			}

			public override void _E15E(bool _E000)
			{
				_E002 = _E000;
			}

			public override void _E15B()
			{
				_E000();
				_E2AE obj = base._E000.Item._E00A();
				obj.Slots[0]._E004(obj.Slots[0].ContainedItem);
				Transform transform = _E5BB._E012(base._E000.WeaponRoot, _E914._E000(14258));
				AssetPoolObject._E001(transform.GetChild(0).gameObject);
				base._E000._E02C();
			}

			protected new void _E000()
			{
				Weapon item = base._E000.Item;
				Slot slot = item.AllSlots.FirstOrDefault((Slot _E000) => _E000.ContainedItem is _E2AE);
				_E2AE obj = slot.ContainedItem as _E2AE;
				_E260 obj2 = obj.Slots[0].ContainedItem as _E260;
				GameObject gameObject = _E049<_E4E2>.Instance._E00A(obj2);
				gameObject.transform.position = this.m__E001.position;
				gameObject.transform.rotation = this.m__E001.rotation * Quaternion.Euler(90f, 0f, 0f);
				GrenadeCartridge grenadeCartridge = gameObject.AddComponent<GrenadeCartridge>();
				grenadeCartridge._E000(base._E000._player, obj2, item);
				grenadeCartridge._E001();
				_E049<global::_E141>.Instance._E05A(grenadeCartridge);
			}

			[CompilerGenerated]
			private static bool _E001(Slot _E000)
			{
				return _E000.ContainedItem is _E2AE;
			}
		}

		public class _E391 : _E38A
		{
			public _E391(FirearmController _E000)
				: base(_E000)
			{
			}

			public void Start(bool isLauncherEnabled)
			{
				base._E000._E00A.SetLauncher(isLauncherEnabled);
				base.Start();
			}

			public override void _E17A()
			{
				State = EOperationState.Finished;
				base._E000._player._E032();
				base._E000.InitiateOperation<_E38E>().Start();
				base._E000._player.ProceduralWeaponAnimation.HandsContainer.HandsRotation.Zero.x = -5f;
				base._E000._player.ProceduralWeaponAnimation.HandsContainer.HandsPosition.Zero.z = -0.02f;
			}

			public override void _E17B()
			{
				State = EOperationState.Finished;
				base._E000._player._E032();
				base._E000.InitiateOperation<_E38D>().Start();
				base._E000._player.ProceduralWeaponAnimation.HandsContainer.HandsRotation.Zero.x = 0f;
				base._E000._player.ProceduralWeaponAnimation.HandsContainer.HandsPosition.Zero.z = -0f;
			}

			public override void _E15E(bool _E000)
			{
				base._E000._E00A.SetInventory(_E000);
			}
		}

		public abstract class _E392 : _E38A
		{
			protected new bool _E000;

			protected new Action _E001;

			public override EOperationState State
			{
				get
				{
					return base.State;
				}
				protected set
				{
					base.State = value;
					switch (value)
					{
					case EOperationState.Finished:
						base._E000._player.CurrentState._E20B(_E000: false);
						break;
					case EOperationState.Executing:
						base._E000._player.CurrentState._E20B(_E000: true);
						break;
					}
				}
			}

			protected _E392(FirearmController _E000)
				: base(_E000)
			{
			}

			protected override void Start()
			{
				base.Start();
			}

			public override void _E137(Action _E000, bool _E001)
			{
				this._E000 = _E001;
				this._E001 = _E000;
			}

			public override void Reset()
			{
				_E001 = null;
				_E000 = false;
				base.Reset();
			}
		}

		public class _E393 : _E395
		{
			[CompilerGenerated]
			private sealed class _E394
			{
				internal LocationInGrid _E000;

				internal _E393 _E001;

				internal bool _E000(_E23C _E000)
				{
					return _E000._E001(((_E395)this._E001)._E000, out this._E000);
				}

				internal bool _E001(_E23C _E000)
				{
					return _E000._E001(((_E395)this._E001)._E000, out this._E000);
				}
			}

			private new GameObject _E000;

			private new bool _E001;

			public _E393(FirearmController _E000)
				: base(_E000)
			{
			}

			public void Start(_E2B6 nextMagazine, _E8D5 callback)
			{
				_E002 = nextMagazine;
				_E004 = callback;
				_E001 = false;
				base._E001 = ((_E38A)this)._E000.Item._E006();
				base._E000 = base._E001.ContainedItem as _E2B6;
				Start();
			}

			public override void _E177()
			{
				_E001 = true;
			}

			public override void _E154()
			{
				_E000 = _E049<_E4E2>.Instance._E00A(_E002);
				Transform parent = _E5BB._E011(((_E38A)this)._E000.WeaponRoot, string.Concat(EWeaponModType.mod_magazine, _E914._E000(14253)));
				_E000.transform.parent = parent;
				_E000.transform.localPosition = Vector3.zero;
				_E000.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
				_E5BB._E01A(_E000, LayerMask.NameToLayer(_E914._E000(3604)));
			}

			public override void _E152()
			{
				((_E38A)this)._E000._E00A.SetMagInWeapon(ok: false);
				if (!_E001)
				{
					((_E38A)this)._E000._E000._E01A(base._E000, EWeaponModType.mod_magazine);
				}
			}

			public override void _E155()
			{
				((_E38A)this)._E000._E00A.SetMagInWeapon(ok: true);
				((_E38A)this)._E000._E00A.SetAmmoOnMag(_E002.Count);
				((_E38A)this)._E000._E00A.SetMagTypeCurrent(_E002.magAnimationIndex);
			}

			public override void _E153()
			{
				Player player = ((_E38A)this)._E000._player;
				LocationInGrid locationInGrid = null;
				_E23C obj = null;
				if (player._inventoryController.Inventory.Equipment._E000(EquipmentSlot.TacticalVest).ContainedItem is _E31F obj2)
				{
					obj = obj2.Grids.FirstOrDefault((_E23C _E000) => _E000._E001(base._E000, out locationInGrid));
				}
				if (locationInGrid == null && player._inventoryController.Inventory.Equipment._E000(EquipmentSlot.Pockets).ContainedItem is _E2CD obj3)
				{
					obj = obj3.Grids.FirstOrDefault((_E23C _E000) => _E000._E001(base._E000, out locationInGrid));
				}
				if (locationInGrid == null || !_E001)
				{
					UnityEngine.Debug.LogWarningFormat(_E914._E000(14224), base._E000);
					_E006 = player._E05E(base._E000);
				}
				else
				{
					_E006 = player._E05F(base._E000, new _E362(obj, locationInGrid));
				}
				_E006._E001();
				_E006 = null;
				_E006 = player._E05F(_E002, new _E360(base._E001));
				_E006._E001();
				_E006 = null;
				if (_E001)
				{
					((_E38A)this)._E000._E000._E016(base._E001);
				}
				else
				{
					_E176();
				}
			}

			public override void _E176()
			{
				((_E38A)this)._E000._E000._E015(base._E001, _E000);
				if (((_E38A)this)._E000.Item.ChamberAmmoCount > 0)
				{
					_E000();
				}
			}
		}

		public class _E395 : _E392
		{
			protected new _E2B6 _E000;

			protected new Slot _E001;

			protected _E2B6 _E002;

			private bool _E003;

			protected _E8D5 _E004;

			protected _E362 _E005;

			protected _E3D3 _E006;

			public _E395(FirearmController _E000)
				: base(_E000)
			{
			}

			public virtual void Start(_E2B6 nextMagazine, _E362 gridInOwner, _E8D5 callback, bool fastReload)
			{
				if (fastReload)
				{
					UnityEngine.Debug.Log(_E914._E000(13399));
				}
				_E002 = nextMagazine;
				_E005 = gridInOwner;
				_E004 = callback;
				this._E001 = ((_E38A)this)._E000.Item._E006();
				this._E000 = this._E001.ContainedItem as _E2B6;
				_E003 = fastReload;
				Start();
				((_E38A)this)._E000._E00A.SetCanReload(canReload: true);
				((_E38A)this)._E000._E00A.Reload((this._E000 == null) ? (-1) : this._E000.magAnimationIndex, _E002.magAnimationIndex, fastReload);
				((_E38A)this)._E000._player._E11E(EPhraseTrigger.OnWeaponReload, 0f);
			}

			public override void Reset()
			{
				this._E000 = null;
				this._E001 = null;
				_E002 = null;
				_E004 = null;
				base.Reset();
			}

			public override void _E175()
			{
				_E001();
			}

			public override void _E152()
			{
				Player player = ((_E38A)this)._E000._player;
				((_E38A)this)._E000._E00A.SetMagInWeapon(ok: false);
				if (_E003)
				{
					_E006 = player._E05E(this._E000);
				}
				else if (_E005 == null)
				{
					_E006 = player._E05E(this._E000);
					_E003 = true;
				}
				else
				{
					_E006 = player._E05F(this._E000, _E005);
				}
			}

			public override void _E153()
			{
				_E006._E001();
				_E006 = null;
				if (_E003)
				{
					((_E38A)this)._E000._E000._E01A(this._E000, EWeaponModType.mod_magazine);
				}
				else
				{
					((_E38A)this)._E000._E000._E016(this._E001);
				}
			}

			public override void _E154()
			{
				((_E38A)this)._E000._E000._E015(this._E001, _E049<_E4E2>.Instance._E00A(_E002));
				Player player = ((_E38A)this)._E000._player;
				_E006 = player._E05F(_E002, new _E360(this._E001));
			}

			public override void _E155()
			{
				_E006._E001();
				_E006 = null;
				((_E38A)this)._E000._E00A.SetMagInWeapon(ok: true);
				((_E38A)this)._E000._E00A.SetAmmoOnMag(((_E38A)this)._E000.Item._E007().Count);
				if (((_E38A)this)._E000.Item.ChamberAmmoCount > 0)
				{
					_E000();
				}
				((_E38A)this)._E000._E00A.SetMagTypeCurrent(_E002.magAnimationIndex);
			}

			public override void _E159(bool _E000)
			{
				((_E38A)this)._E000._E00A.SetBoltCatch(_E000);
			}

			public override void _E157()
			{
				_E2B6 obj = ((_E38A)this)._E000.Item._E007();
				_E260 obj2 = obj.Cartridges._E008(((_E38A)this)._E000._player._E003);
				((_E38A)this)._E000._E00A.SetAmmoOnMag(obj.Count);
				bool flag = false;
				Slot[] chambers = ((_E38A)this)._E000.Item.Chambers;
				for (int i = 0; i < chambers.Length; i++)
				{
					if (flag)
					{
						break;
					}
					flag |= chambers[i].Add(obj2);
				}
				((_E38A)this)._E000._E000._E003(obj2);
				obj2 = null;
				((_E38A)this)._E000._E00A.SetAmmoInChamber(((_E38A)this)._E000.Item.ChamberAmmoCount);
				_E000();
			}

			public override void _E15E(bool _E000)
			{
				((_E38A)this)._E000.m__E00E = _E000;
				((_E38A)this)._E000._E00A.SetInventory(_E000);
			}

			protected new void _E000()
			{
				State = EOperationState.Finished;
				Action action = base._E001;
				bool flag = base._E000;
				_E38D obj = ((_E38A)this)._E000.InitiateOperation<_E38D>();
				obj.Start();
				if (_E004 != null)
				{
					_E004();
				}
				if (action != null)
				{
					obj._E137(action, flag);
				}
			}

			private new void _E001()
			{
				State = EOperationState.Finished;
				Action action = base._E001;
				bool flag = base._E000;
				_E393 obj = ((_E38A)this)._E000.InitiateOperation<_E393>();
				obj.Start(_E002, _E004);
				if (action != null)
				{
					obj._E137(action, flag);
				}
			}
		}

		public class _E396 : _E392
		{
			private new _E23A m__E000;

			private new _E8D5 _E001;

			private _E260 _E002;

			protected bool _E003;

			public _E396(FirearmController _E000)
				: base(_E000)
			{
			}

			public virtual void Start(_E23A ammoPack, _E8D5 callback)
			{
				_E001 = callback;
				this.m__E000 = ammoPack;
				Start();
				((_E38A)this)._E000._E00A.SetCanReload(canReload: true);
				((_E38A)this)._E000._E00A.Reload(b: true);
			}

			public override void Reset()
			{
				this.m__E000 = null;
				_E003 = false;
				_E001 = null;
				base.Reset();
			}

			public override void _E154()
			{
				_E002 = this.m__E000._E001(((_E38A)this)._E000._player._E003, ((_E38A)this)._E000._player._E003);
				((_E38A)this)._E000._E000._E003(_E002);
			}

			public override void _E157()
			{
				_E260 obj = _E002;
				bool flag = false;
				Slot[] chambers = ((_E38A)this)._E000.Item.Chambers;
				for (int i = 0; i < chambers.Length; i++)
				{
					if (flag)
					{
						break;
					}
					flag |= chambers[i].Add(obj);
				}
				((_E38A)this)._E000._E000._E003(obj);
				((_E38A)this)._E000._E00A.SetAmmoInChamber(((_E38A)this)._E000.Item.ChamberAmmoCount);
				((_E38A)this)._E000._E00A.SetCanReload(_E000());
				if (!_E000())
				{
					_E17E();
				}
			}

			public override void _E159(bool _E000)
			{
				((_E38A)this)._E000._E00A.SetBoltCatch(_E000);
			}

			public override void _E16D()
			{
				_E260 obj = this.m__E000._E001(((_E38A)this)._E000._player._E003, ((_E38A)this)._E000._player._E003);
				_E2B6 obj2 = ((_E38A)this)._E000.Item._E007();
				obj2.Cartridges._E004(obj);
				((_E38A)this)._E000._E00A.SetAmmoOnMag(obj2.Count);
				((_E38A)this)._E000._E00A.SetCanReload(_E000() && !_E003);
				if (!_E000() || _E003)
				{
					_E17E();
				}
			}

			public override void _E15D(bool _E000)
			{
				_E003 |= _E000;
			}

			private new bool _E000()
			{
				_E2B6 obj = ((_E38A)this)._E000.Item._E007();
				return this.m__E000.HasAmmo && obj.Count != obj.MaxCount;
			}

			protected virtual void _E17E()
			{
				Action action = base._E001;
				bool flag = base._E000;
				State = EOperationState.Finished;
				_E38D obj = ((_E38A)this)._E000.InitiateOperation<_E38D>();
				obj.Start();
				if (_E001 != null)
				{
					_E001();
				}
				if (action != null)
				{
					obj._E137(action, flag);
				}
			}
		}

		public class _E397 : _E392
		{
			private new _E23A _E000;

			private new _E260[] _E001;

			private _E8D5 _E002;

			public _E397(FirearmController _E000)
				: base(_E000)
			{
			}

			public void Start(_E23A ammoPack, _E8D5 callback)
			{
				_E002 = callback;
				_E000 = ammoPack;
				_E001 = new _E260[((_E38A)this)._E000.Item.Chambers.Length];
				Start();
				((_E38A)this)._E000._E00A.SetCanReload(canReload: true);
				((_E38A)this)._E000._E00A.Reload(b: true);
			}

			public override void Reset()
			{
				_E000 = null;
				base.Reset();
			}

			public override void _E158()
			{
				bool flag = false;
				Slot[] chambers = ((_E38A)this)._E000.Item.Chambers;
				Slot slot = null;
				_E260 obj = null;
				for (int i = 0; i < chambers.Length; i++)
				{
					if (flag)
					{
						break;
					}
					slot = chambers[i];
					obj = (_E260)slot.ContainedItem;
					flag |= !obj.IsUsed && slot._E004(obj);
				}
				((_E38A)this)._E000._E00A.SetAmmoInChamber(((_E38A)this)._E000.Item.ChamberAmmoCount);
			}

			public override void _E16B()
			{
				bool flag = false;
				Slot[] chambers = ((_E38A)this)._E000.Item.Chambers;
				Slot slot = null;
				_E260 obj = null;
				for (int i = 0; i < chambers.Length; i++)
				{
					if (flag)
					{
						break;
					}
					slot = chambers[i];
					if (slot.ContainedItem != null)
					{
						obj = (_E260)slot.ContainedItem;
						flag |= obj.IsUsed && slot._E004(obj);
					}
				}
				((_E38A)this)._E000._E00A.SetCanReload(_E000.HasAmmo);
			}

			public override void _E157()
			{
				if (_E000.HasAmmo)
				{
					_E260 item = null;
					for (int i = 0; i < _E001.Length; i++)
					{
						_E260 obj = _E001[i];
						if (obj != null)
						{
							item = obj;
							_E001[i] = null;
							break;
						}
					}
					bool flag = false;
					Slot[] chambers = ((_E38A)this)._E000.Item.Chambers;
					for (int j = 0; j < chambers.Length; j++)
					{
						if (flag)
						{
							break;
						}
						flag |= chambers[j].Add(item);
					}
					((_E38A)this)._E000._E00A.SetAmmoInChamber(((_E38A)this)._E000.Item.ChamberAmmoCount);
				}
				if (((_E38A)this)._E000.Item.ChamberAmmoCount == ((_E38A)this)._E000.Item.Chambers.Length || !_E000.HasAmmo)
				{
					((_E38A)this)._E000._E00A.SetShellsInWeapon(((_E38A)this)._E000.Item.shellsInChamberCount);
					State = EOperationState.Finished;
					((_E38A)this)._E000._E00A.SetCanReload(canReload: false);
					((_E38A)this)._E000.InitiateOperation<_E38D>().Start();
					if (_E002 != null)
					{
						_E002();
					}
				}
			}

			public override void _E154()
			{
				for (int i = 0; i + ((_E38A)this)._E000.Item.ChamberAmmoCount < _E001.Length; i++)
				{
					_E001[i] = _E000._E001(((_E38A)this)._E000._player._E003, ((_E38A)this)._E000._player._E003);
				}
				for (int j = 0; j < _E001.Length; j++)
				{
					_E260 obj = _E001[j];
					if (obj != null)
					{
						((_E38A)this)._E000._E000._E003(obj, j);
					}
				}
			}
		}

		public class _E398 : _E38A
		{
			private new Slot _E000;

			private new _E8D5 _E001;

			public _E398(FirearmController _E000)
				: base(_E000)
			{
			}

			public void Start(Item item, Slot slot, _E8D5 callback)
			{
				_E000 = slot;
				_E001 = callback;
				base.Start();
				base._E000._E00A.SetupMod();
			}

			public override void Reset()
			{
				_E000 = null;
				_E001 = null;
				base.Reset();
			}

			public override void _E156()
			{
				base._E000._E000._E016(_E000);
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E38D>().Start();
				_E001();
				base._E000._player._E032();
				base._E000._E002();
			}

			public override void _E15E(bool _E000)
			{
				base._E000.m__E00E = _E000;
				base._E000._E00A.SetInventory(_E000);
			}
		}

		public class _E399 : _E38A
		{
			private new Item _E000;

			private new Slot _E001;

			private _E8D5 _E002;

			public _E399(FirearmController _E000)
				: base(_E000)
			{
			}

			public void Start(Item item, Slot slot, _E8D5 callback)
			{
				_E000 = item;
				_E001 = slot;
				_E002 = callback;
				base.Start();
				base._E000._E00A.SetupMod();
			}

			public override void Reset()
			{
				_E000 = null;
				_E001 = null;
				_E002 = null;
				base.Reset();
			}

			public override void _E156()
			{
				base._E000._E000._E015(_E001, _E049<_E4E2>.Instance._E00A(_E000));
				State = EOperationState.Finished;
				_E002();
				base._E000._player._E032();
				base._E000._E002();
				base._E000.InitiateOperation<_E38D>().Start();
			}

			public override void _E15E(bool _E000)
			{
				base._E000.m__E00E = _E000;
				base._E000._E00A.SetInventory(_E000);
			}
		}

		public class _E39A : _E38A
		{
			private new Slot _E000;

			private new _E8D5 _E001;

			public _E39A(FirearmController _E000)
				: base(_E000)
			{
			}

			public void Start(_E2B6 magazine, Slot from, _E8D5 callback)
			{
				_E000 = from;
				_E001 = callback;
				base.Start();
				base._E000._E00A.PullOutMagInInventoryMode();
				base._E000._E00A.SetCanReload(canReload: false);
			}

			public override void Reset()
			{
				_E000 = null;
				_E001 = null;
				base.Reset();
			}

			public override void _E152()
			{
				base._E000._E00A.SetAmmoOnMag(0);
				base._E000._E00A.SetMagInWeapon(ok: false);
			}

			public override void _E153()
			{
				base._E000._E000._E016(_E000);
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E38D>().Start();
				_E001();
			}

			public override void _E15E(bool _E000)
			{
				base._E000.m__E00E = _E000;
				base._E000._E00A.SetInventory(_E000);
			}
		}

		public class _E39B : _E38A
		{
			private new _E2B6 m__E000;

			private new Slot _E001;

			private _E8D5 _E002;

			public _E39B(FirearmController _E000)
				: base(_E000)
			{
			}

			public void Start(_E2B6 nextMagazine, Slot to, _E8D5 callback)
			{
				this.m__E000 = nextMagazine;
				_E001 = to;
				_E002 = callback;
				base.Start();
				base._E000._E00A.SetCanReload(canReload: true);
				base._E000._E00A.InsertMagInInventoryMode();
			}

			public override void Reset()
			{
				_E002 = null;
				this.m__E000 = null;
				_E001 = null;
				base.Reset();
			}

			public override void _E154()
			{
				base._E000._E000._E015(_E001, _E049<_E4E2>.Instance._E00A(this.m__E000));
			}

			public override void _E155()
			{
				base._E000._E00A.SetAmmoOnMag(this.m__E000.Count);
				base._E000._E00A.SetMagInWeapon(ok: true);
				if (base._E000.Item.ChamberAmmoCount > 0 || this.m__E000.Count == 0)
				{
					_E000();
				}
			}

			public override void _E159(bool _E000)
			{
				base._E000._E00A.SetBoltCatch(_E000);
			}

			public override void _E157()
			{
				_E2B6 obj = base._E000.Item._E007();
				_E260 obj2 = obj.Cartridges._E008(base._E000._player._E003);
				base._E000._E00A.SetAmmoOnMag(obj.Count);
				if (obj2 != null)
				{
					bool flag = false;
					Slot[] chambers = base._E000.Item.Chambers;
					for (int i = 0; i < chambers.Length; i++)
					{
						if (flag)
						{
							break;
						}
						flag |= chambers[i].Add(obj2);
					}
					base._E000._E000._E003(obj2);
					obj2 = null;
				}
				base._E000._E00A.SetAmmoInChamber(base._E000.Item.ChamberAmmoCount);
				_E000();
			}

			public override void _E15E(bool _E000)
			{
				base._E000.m__E00E = _E000;
				base._E000._E00A.SetInventory(_E000);
			}

			private new void _E000()
			{
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E38D>().Start();
				_E002();
			}
		}

		public class _E39C : _E38A
		{
			private new _E260 m__E000;

			private new readonly Weapon _E001;

			private _E8D5 _E002;

			public _E39C(FirearmController _E000)
				: base(_E000)
			{
				_E001 = base._E000.Item;
			}

			public void Start(_E260 ammo, Slot chamberSlot, _E8D5 callback)
			{
				this.m__E000 = ammo;
				_E002 = callback;
				base.Start();
				base._E000._E00A.SetCanReload(canReload: true);
				base._E000._E00A.LoadOneTrigger();
			}

			public override void Reset()
			{
				this.m__E000 = null;
				_E002 = null;
				base.Reset();
			}

			public override void _E154()
			{
				base._E000._E000._E003(this.m__E000);
			}

			public override void _E157()
			{
				base._E000._E00A.SetAmmoInChamber(_E001.ChamberAmmoCount);
				base._E000._E00A.SetCanReload(canReload: false);
				base._E000._E000._E003(this.m__E000);
				_E000();
			}

			public override void _E159(bool _E000)
			{
				base._E000._E00A.SetBoltCatch(_E000);
			}

			public override void _E15E(bool _E000)
			{
				base._E000.m__E00E = _E000;
				base._E000._E00A.SetInventory(_E000);
			}

			private new void _E000()
			{
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E38D>().Start();
				_E002();
			}
		}

		private class _E39D : _E38A
		{
			private new _E8D5 _E000;

			public _E39D(FirearmController _E000)
				: base(_E000)
			{
			}

			internal void Start(_E260 item, Slot from, _E8D5 callback)
			{
				_E000 = callback;
				base.Start();
				base._E000._E00A.Discharge();
			}

			public override void _E153()
			{
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E38D>().Start();
				_E000();
				base._E000._E00A.SetAmmoInChamber(base._E000.Item.ChamberAmmoCount);
				base._E000._E00A.SetCanReload(canReload: false);
				base._E000._E000._E005();
			}

			public override void _E15E(bool _E000)
			{
				base._E000.m__E00E = _E000;
				base._E000._E00A.SetInventory(_E000);
			}
		}

		public class _E39E : _E38A
		{
			[CompilerGenerated]
			private sealed class _E39F
			{
				internal _E2B6 _E000;

				internal _E362 _E001;

				internal _E8D5 _E002;

				internal _E39E _E003;

				internal void _E000()
				{
					((_E38A)_E003)._E000.InitiateOperation<_E395>().Start(this._E000, _E001, _E002, fastReload: false);
				}
			}

			[CompilerGenerated]
			private sealed class _E3A0
			{
				internal _E23A _E000;

				internal _E8D5 _E001;

				internal _E39E _E002;

				internal void _E000()
				{
					((_E38A)_E002)._E000.InitiateOperation<_E396>().Start(this._E000, _E001);
				}
			}

			[CompilerGenerated]
			private sealed class _E3A1
			{
				internal _E2B6 _E000;

				internal _E362 _E001;

				internal _E8D5 _E002;

				internal _E39E _E003;

				internal void _E000()
				{
					((_E38A)_E003)._E000.InitiateOperation<_E395>().Start(this._E000, _E001, _E002, fastReload: true);
				}
			}

			protected new readonly Weapon _E000;

			protected new _E260 _E001;

			protected _E260 _E002;

			protected Action _E003;

			public _E39E(FirearmController _E000)
				: base(_E000)
			{
				this._E000 = base._E000.Item;
			}

			public virtual void Start(_E260 ammoToFire, _E260 ammoWillBeLoadedToChamber)
			{
				base.Start();
				this._E001 = ammoToFire;
				_E002 = ammoWillBeLoadedToChamber;
				base._E000._player.Skills.WeaponFixAction._E000(base._E000.Item, 1f);
				base._E000.IsAiming = false;
				base._E000._player._E11E(EPhraseTrigger.OnWeaponJammed, 0f);
			}

			public override void Reset()
			{
				this._E001 = null;
				_E002 = null;
				_E003 = null;
				base.Reset();
			}

			public override void _E158()
			{
				base._E000._E00A.SetAmmoInChamber(this._E000.ChamberAmmoCount - ((this._E001 != null) ? 1 : 0));
				base._E000._E000._E006();
			}

			public override void _E157()
			{
				base._E000._E00A.SetAmmoInChamber(this._E000.ChamberAmmoCount);
				base._E000._E00A.SetAmmoOnMag(this._E000._E008());
				if (_E002 != null)
				{
					base._E000._E000._E003(_E002);
				}
				base._E000._E00A.SetFire(base._E000._E003);
				base._E000._E00A.SetAmmoInChamber(base._E000.Item.ChamberAmmoCount);
			}

			public override void _E170()
			{
				this._E000.MalfunctionState = Weapon.EMalfunctionState.None;
				base._E000._E00A.Jam(this._E000.MalfunctionState == Weapon.EMalfunctionState.Jam);
				if (_E003 != null)
				{
					_E001();
				}
				else
				{
					_E000();
				}
				UnityEngine.Debug.Log(_E914._E000(13381) + this._E001.Id);
				base._E000._E000._E00D(this._E001);
			}

			protected new void _E000()
			{
				base._E000._E003 = false;
				base._E000._E00A.SetFire(base._E000._E003);
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E38D>().Start();
			}

			protected new void _E001()
			{
				base._E000._E003 = false;
				base._E000._E00A.SetFire(base._E000._E003);
				_E15F(_E000: false);
				State = EOperationState.Finished;
				_E003();
			}

			public override void _E15D(bool _E000)
			{
			}

			public override void _E15F(bool _E000)
			{
			}

			public override void _E167(_E2B6 _E000, _E362 _E001, _E8D5 _E002)
			{
				base._E000._E003 = false;
				_E003 = delegate
				{
					base._E000.InitiateOperation<_E395>().Start(_E000, _E001, _E002, fastReload: false);
				};
			}

			public override void _E169(_E23A _E000, _E8D5 _E001)
			{
				base._E000._E003 = false;
				_E003 = delegate
				{
					base._E000.InitiateOperation<_E396>().Start(_E000, _E001);
				};
			}

			public override void _E168(_E2B6 _E000, _E362 _E001, _E8D5 _E002)
			{
				base._E000._E003 = false;
				_E003 = delegate
				{
					base._E000.InitiateOperation<_E395>().Start(_E000, _E001, _E002, fastReload: true);
				};
			}

			public override bool _E16A()
			{
				return _E003 == null;
			}
		}

		public class _E3A2 : _E39E
		{
			public _E3A2(FirearmController _E000)
				: base(_E000)
			{
			}

			public override void Start(_E260 ammoToFire, _E260 ammoWillBeLoadedToChamber)
			{
				base.Start(ammoToFire, ammoWillBeLoadedToChamber);
				base._E001.IsUsed = false;
				((_E38A)this)._E000._E14E(ammoToFire);
			}

			public override void _E159(bool _E000)
			{
				((_E38A)this)._E000._E00A.SetBoltCatch(_E000);
			}

			public override void _E171()
			{
				base._E000.MalfunctionState = Weapon.EMalfunctionState.None;
				((_E38A)this)._E000._E00A.Misfire(base._E000.MalfunctionState == Weapon.EMalfunctionState.Misfire);
				if (_E003 != null)
				{
					_E001();
				}
				else
				{
					_E000();
				}
			}

			public override void _E158()
			{
				((_E38A)this)._E000._E00A.SetAmmoInChamber(base._E000.ChamberAmmoCount - ((base._E001 != null) ? 1 : 0));
				((_E38A)this)._E000._E000._E004(base._E001);
			}

			public override void _E16C()
			{
				((_E38A)this)._E000._E000._E00B(base._E001, ((_E38A)this)._E000._player.Velocity);
			}
		}

		public class _E3A3 : _E38A
		{
			[CompilerGenerated]
			private sealed class _E3A4
			{
				internal _E2B6 _E000;

				internal _E362 _E001;

				internal _E8D5 _E002;

				internal _E3A3 _E003;

				internal void _E000()
				{
					((_E38A)_E003)._E000.InitiateOperation<_E395>().Start(this._E000, _E001, _E002, fastReload: false);
				}
			}

			[CompilerGenerated]
			private sealed class _E3A5
			{
				internal _E23A _E000;

				internal _E8D5 _E001;

				internal _E3A3 _E002;

				internal void _E000()
				{
					((_E38A)_E002)._E000.InitiateOperation<_E396>().Start(this._E000, _E001);
				}
			}

			[CompilerGenerated]
			private sealed class _E3A6
			{
				internal _E2B6 _E000;

				internal _E362 _E001;

				internal _E8D5 _E002;

				internal _E3A3 _E003;

				internal void _E000()
				{
					((_E38A)_E003)._E000.InitiateOperation<_E395>().Start(this._E000, _E001, _E002, fastReload: true);
				}
			}

			protected new readonly Weapon _E000;

			protected new bool _E001;

			private bool m__E002;

			private Action m__E003;

			protected _E260 _E004;

			protected _E260 _E005;

			private int _E006;

			private int _E007;

			private int _E008;

			private bool _E009;

			public _E3A3(FirearmController _E000)
				: base(_E000)
			{
				this._E000 = base._E000.Item;
			}

			protected virtual void _E17F()
			{
				_E009 = true;
				_E006 = this._E000.ChamberAmmoCount;
				_E004 = null;
				_E005 = null;
				Slot slot = null;
				for (int i = 0; i < this._E000.Chambers.Length; i++)
				{
					Slot slot2 = base._E000.Item.Chambers[i];
					_E004 = (_E260)slot2.ContainedItem;
					if (_E004 != null && !_E004.IsUsed)
					{
						slot = slot2;
						break;
					}
				}
				bool flag = slot._E004(_E004);
				_E004.IsUsed = true;
				this._E000._E009(_E004.Deterioration);
				_E2B6 obj = this._E000._E007();
				if (obj != null && obj.Count > 0)
				{
					_E260 obj2 = obj.Cartridges._E008(base._E000._player._E003);
					bool flag2 = slot.Add(obj2);
					_E005 = obj2;
				}
				if (this._E000.ChamberAmmoCount == 0)
				{
				}
				_E007 = this._E000.ChamberAmmoCount;
				_E008 = this._E000._E008();
			}

			public new virtual void Start()
			{
				base.Start();
				base._E000.m__E00F = false;
				_E181();
				base._E000._E00A.SetFire(base._E000._E003);
			}

			public override void Reset()
			{
				this._E001 = false;
				this.m__E002 = false;
				this.m__E003 = null;
				_E004 = null;
				_E005 = null;
				_E006 = 0;
				_E007 = 0;
				_E008 = 0;
				base.Reset();
			}

			public override void _E15B()
			{
				if (!_E009)
				{
					_E17F();
				}
				_E009 = false;
				_E180(_E004);
				base._E000._E000._E004(_E004);
				if (_E005 == null)
				{
					base._E000._E000._E005();
				}
				if (this._E000.SelectedFireMod == Weapon.EFireMode.single || this._E000.SelectedFireMod == Weapon.EFireMode.doublet || _E005 == null)
				{
					_E15D(_E000: false);
				}
				if (this._E000.MalfunctionState == Weapon.EMalfunctionState.Jam)
				{
					_E001();
				}
			}

			protected virtual void _E180(_E260 _E000)
			{
				base._E000._E02B(_E000);
			}

			protected virtual void _E181()
			{
				_E17F();
				_E2B6 obj = this._E000._E007();
				_E260 obj2 = _E004;
				bool flag = obj2 != null && _E008 > 1 && base._E000._E02D(obj2);
				bool flag2 = !flag && (!this._E000.IsBoltCatch || obj == null || obj.Count > 0) && base._E000._E02E();
				this._E000.MalfunctionState = (flag ? Weapon.EMalfunctionState.Misfire : Weapon.EMalfunctionState.None);
				this._E000.MalfunctionState = ((!flag2) ? this._E000.MalfunctionState : Weapon.EMalfunctionState.Jam);
				base._E000._E00A.Jam(this._E000.MalfunctionState == Weapon.EMalfunctionState.Jam);
				base._E000._E00A.Misfire(this._E000.MalfunctionState == Weapon.EMalfunctionState.Misfire);
				base._E000.Malfunction = this._E000.MalfunctionState != Weapon.EMalfunctionState.None;
				if (this._E000.MalfunctionState == Weapon.EMalfunctionState.Misfire)
				{
					_E002();
				}
			}

			public override void _E15F(bool _E000)
			{
				base._E000.IsAiming = _E000;
			}

			public override void _E158()
			{
				base._E000._E00A.SetAmmoInChamber(_E006 - 1);
				if (_E005 == null || this._E000.MalfunctionState != Weapon.EMalfunctionState.None)
				{
					base._E000.m__E00F = true;
				}
			}

			public override void _E157()
			{
				base._E000._E00A.SetAmmoInChamber(_E007);
				base._E000._E00A.SetAmmoOnMag(_E008);
				if (_E005 != null)
				{
					base._E000._E000._E003(_E005);
				}
				this._E001 = !base._E000._E003;
				base._E000._E00A.SetFire(base._E000._E003);
			}

			public override void _E16C()
			{
				base._E000._E000._E00A(_E004, base._E000._player.Velocity * 0.66f);
			}

			public override void _E15D(bool _E000)
			{
				base._E000._E003 &= _E000;
			}

			public override void _E15C()
			{
				if (this.m__E003 != null)
				{
					_E003();
				}
				else if (this._E001 || _E007 == 0)
				{
					_E000();
				}
				else if (base._E000._E003)
				{
					_E181();
				}
			}

			public override void _E159(bool _E000)
			{
				if (this._E000.IsBoltCatch)
				{
					base._E000._E00A.SetBoltCatch(_E000);
				}
			}

			public override void _E15E(bool _E000)
			{
				this.m__E002 = _E000;
				base._E000._E003 = false;
				base._E000._E00A.SetInventory(this.m__E002);
			}

			protected new void _E000()
			{
				base._E000._E00A.SetFire(base._E000._E003);
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E38D>().Start();
			}

			protected new void _E001()
			{
				base._E000._E00A.SetFire(base._E000._E003);
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E39E>().Start(_E004, _E005);
				_E15F(_E000: false);
			}

			protected void _E002()
			{
				base._E000._E00A.SetFire(base._E000._E003);
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E3A2>().Start(_E004, _E005);
				_E15F(_E000: false);
			}

			private void _E003()
			{
				base._E000._E00A.SetFire(base._E000._E003);
				_E15F(_E000: false);
				State = EOperationState.Finished;
				this.m__E003();
			}

			public override void _E167(_E2B6 _E000, _E362 _E001, _E8D5 _E002)
			{
				base._E000._E003 = false;
				this.m__E003 = delegate
				{
					base._E000.InitiateOperation<_E395>().Start(_E000, _E001, _E002, fastReload: false);
				};
			}

			public override void _E169(_E23A _E000, _E8D5 _E001)
			{
				base._E000._E003 = false;
				this.m__E003 = delegate
				{
					base._E000.InitiateOperation<_E396>().Start(_E000, _E001);
				};
			}

			public override void _E168(_E2B6 _E000, _E362 _E001, _E8D5 _E002)
			{
				base._E000._E003 = false;
				this.m__E003 = delegate
				{
					base._E000.InitiateOperation<_E395>().Start(_E000, _E001, _E002, fastReload: true);
				};
			}

			public override bool _E16A()
			{
				return this.m__E003 == null;
			}
		}

		public class _E3A7 : _E3A3
		{
			public _E3A7(FirearmController _E000)
				: base(_E000)
			{
			}

			public override void _E158()
			{
				_E000();
			}

			public override void _E157()
			{
				_E000();
			}

			public override void _E15B()
			{
				int num = -1;
				_E260 obj = null;
				for (int i = 0; i < ((_E38A)this)._E000.Item.Chambers.Length; i++)
				{
					obj = (_E260)((_E38A)this)._E000.Item.Chambers[i].ContainedItem;
					if (obj != null && !obj.IsUsed)
					{
						num = i;
						break;
					}
				}
				((_E38A)this)._E000._E02B(obj);
				obj.IsUsed = true;
				base._E000._E009(_E004.Deterioration);
				((_E38A)this)._E000._E000._E003(obj, num);
				base._E001 = true;
				_E15D(_E000: false);
				((_E38A)this)._E000._E00A.SetAmmoInChamber(((_E38A)this)._E000.Item.ChamberAmmoCount);
				((_E38A)this)._E000._E00A.SetShellsInWeapon(((_E38A)this)._E000.Item.shellsInChamberCount);
			}
		}

		[CompilerGenerated]
		private sealed class _E3A8
		{
			internal EPlayerState _E000;

			internal bool _E000(EPlayerState _E000)
			{
				return _E000 == this._E000;
			}
		}

		[CompilerGenerated]
		private sealed class _E3A9
		{
			internal IContainer _E000;

			internal bool _E000(Slot _E000)
			{
				return _E000 == this._E000;
			}
		}

		[CompilerGenerated]
		private sealed class _E3AA
		{
			internal IContainer _E000;

			internal bool _E000(Slot _E000)
			{
				return _E000 == this._E000;
			}
		}

		[CompilerGenerated]
		private sealed class _E3AB
		{
			internal Action _E000;

			internal FirearmController _E001;

			internal void _E000()
			{
				this._E000();
				_E001._player.MovementContext._E000 += _E001._E00A;
			}
		}

		[CompilerGenerated]
		private sealed class _E3AC
		{
			internal _E3D5 _E000;

			internal Action _E001;

			internal void _E000()
			{
				this._E000._E001();
				_E001();
			}
		}

		internal new Firearms _E000;

		private new _E51A._E51B m__E001;

		private bool m__E002;

		private bool m__E003;

		private bool m__E004;

		private bool m__E005;

		private float m__E006;

		private WeaponSoundPlayer m__E007;

		protected bool _E008;

		protected float _E009 = -1f;

		internal FirearmsAnimator _E00A;

		private BallisticCalculator m__E00B;

		public Transform Fireport;

		private float m__E00C;

		private float m__E00D;

		private bool m__E00E;

		private bool m__E00F;

		private bool m__E010;

		private float m__E011 = 0.001f;

		private _E1C9 m__E012;

		private _E1C9 m__E013;

		private ContainerCollectionView m__E014;

		private Action m__E015;

		[CompilerGenerated]
		private static Func<Slot, bool> m__E016;

		[CompilerGenerated]
		private static Func<Slot, bool> m__E017;

		[CompilerGenerated]
		private static Func<Slot, bool> m__E018;

		[CompilerGenerated]
		private static Func<IContainer, bool> m__E019;

		[CompilerGenerated]
		private static Func<Transform, bool> m__E01A;

		public int CurrentMasteringLevel => _player.Skills._E00D(Item.TemplateId);

		public bool IsOverlap => this.m__E00C > 0f;

		public new Weapon Item => base.Item as Weapon;

		protected new _E38A _E000 => base.CurrentHandsOperation as _E38A;

		protected internal virtual bool _E003
		{
			get
			{
				return this.m__E002;
			}
			set
			{
				if (!value && this.m__E015 != null)
				{
					this.m__E015();
				}
				this.m__E002 = value;
			}
		}

		public override bool IsAiming
		{
			get
			{
				return this._E008;
			}
			protected set
			{
				this._E008 = value;
				_player.MovementContext._E00A(IsAiming);
				this._E000._E017(this._E008);
				if (this._E008)
				{
					Slot slot = Item.AllSlots.FirstOrDefault((Slot _E000) => _E000.ContainedItem is _E313);
					if (slot == null)
					{
						this._E009 = GameSettings.Instance.Shared.StatedMouseSensitivityAimingValue;
						return;
					}
					_E313 obj = slot.ContainedItem as _E313;
					this._E009 = obj.AimingSensitivity * GameSettings.Instance.Shared.StatedMouseSensitivityAimingValue;
				}
			}
		}

		public override float AimingSensitivity
		{
			get
			{
				if (IsAiming)
				{
					return this._E009;
				}
				return GameSettings.Instance.Shared.StatedMouseSensitivityAimingValue;
			}
		}

		public bool Malfunction
		{
			get
			{
				return this.m__E00F;
			}
			set
			{
				if (value && this.m__E015 != null)
				{
					this.m__E015();
				}
				this.m__E00F = value;
			}
		}

		protected new _E1C9 _E001 => this.m__E012;

		protected _E1C9 _E002 => this.m__E013;

		public new event Action _E000
		{
			[MethodImpl(MethodImplOptions.Synchronized)]
			add
			{
				this.m__E015 = (Action)Delegate.Combine(this.m__E015, value);
			}
			[MethodImpl(MethodImplOptions.Synchronized)]
			remove
			{
				this.m__E015 = (Action)Delegate.Remove(this.m__E015, value);
			}
		}

		protected override Dictionary<Type, OperationFactoryDelegate> GetOperationFactoryDelegates()
		{
			Dictionary<Type, OperationFactoryDelegate> dictionary = new Dictionary<Type, OperationFactoryDelegate>();
			dictionary.Add(typeof(_E38B), () => new _E38B(this));
			dictionary.Add(typeof(_E38C), () => new _E38C(this));
			dictionary.Add(typeof(_E38D), () => new _E38D(this));
			dictionary.Add(typeof(_E395), () => new _E395(this));
			dictionary.Add(typeof(_E393), () => new _E393(this));
			dictionary.Add(typeof(_E396), () => new _E396(this));
			dictionary.Add(typeof(_E397), () => new _E397(this));
			dictionary.Add(typeof(_E39A), () => new _E39A(this));
			dictionary.Add(typeof(_E39B), () => new _E39B(this));
			dictionary.Add(typeof(_E39C), () => new _E39C(this));
			dictionary.Add(typeof(_E398), () => new _E398(this));
			dictionary.Add(typeof(_E399), () => new _E399(this));
			dictionary.Add(typeof(_E3A3), () => (Item.ReloadMode != Weapon.EReloadMode.OnlyBarrel) ? new _E3A3(this) : new _E3A7(this));
			dictionary.Add(typeof(_E39E), () => new _E39E(this));
			dictionary.Add(typeof(_E3A2), () => new _E3A2(this));
			dictionary.Add(typeof(_E391), () => new _E391(this));
			dictionary.Add(typeof(_E38E), () => new _E38E(this));
			dictionary.Add(typeof(_E390), () => new _E390(this));
			dictionary.Add(typeof(_E38F), () => new _E38F(this));
			dictionary.Add(typeof(_E39D), () => new _E39D(this));
			return dictionary;
		}

		internal static _E000 _E000<_E000>(Player _E000, Weapon _E001) where _E000 : FirearmController
		{
			_E000 val = ItemHandsController._E000<_E000>(_E000, _E001);
			WeaponPrefab component = val._controllerObject.GetComponent<WeaponPrefab>();
			WeaponPrefab.EWeaponLength weaponLength = component.WeaponLength;
			_E000._E039(weaponLength);
			((FirearmController)val)._E000 = val._controllerObject.GetComponent<Firearms>();
			val._controllerObject.transform.SetParent(_E000.transform, worldPositionStays: false);
			val.Fireport = _E5BB._E011(_E000.WeaponRoot, _E914._E000(13871));
			((FirearmController)val).m__E012 = new _E1C9(10, 0);
			((FirearmController)val).m__E013 = new _E1C9(101, 217);
			((FirearmController)val).m__E014 = _E000.WeaponRoot.GetComponent<ContainerCollectionView>();
			_E000.ProceduralWeaponAnimation._E002(_E001, component, _E000.Skills);
			_E000.ProceduralWeaponAnimation._E004(_E000.WeaponRoot);
			((FirearmController)val)._E000._E1F2(_E000.ProceduralWeaponAnimation, ((FirearmController)val).m__E014, _E000._E073(), _E000.WeaponRoot);
			((FirearmController)val)._E000._E1F3(_E000.PointOfView);
			((FirearmController)val)._E00A = ((FirearmController)val)._E000.GetComponentInChildren<FirearmsAnimator>();
			val._E00D();
			val._player.Skills._E002 += val._E001;
			((FirearmController)val).m__E011 = _E001.GetCenterOfImpactBase;
			((FirearmController)val).m__E001 = val._player.Skills._E000(_E001);
			val._E00C();
			((FirearmController)val).m__E00B = _E049<global::_E141>.Instance._E059(_E001, 1, _E000);
			val._player._animators[1] = ((FirearmController)val)._E00A.Animator;
			val._player.HandsAnimator = ((FirearmController)val)._E00A;
			((FirearmController)val)._E00A.SkipTime(Time.fixedDeltaTime);
			Firearms firearms = ((FirearmController)val)._E000;
			val._E008(firearms);
			_E000._E033();
			val._E006();
			for (int i = 0; i < _E001.Chambers.Length; i++)
			{
				Slot slot = _E001.Chambers[i];
				if (slot.ContainedItem != null)
				{
					((FirearmController)val)._E000._E003((_E260)slot.ContainedItem, i);
				}
			}
			return val;
		}

		public void _E001(_E528 _E000)
		{
			if (_E000.TemplateId == Item.TemplateId)
			{
				this._E00A.SetWeaponLevel(CurrentMasteringLevel);
			}
		}

		public void _E002()
		{
			WeaponSoundPlayer component = this._E000.GetComponent<WeaponSoundPlayer>();
			component.IsSilenced = Item.AllSlots.Any((Slot _E000) => _E000.ContainedItem is _E315);
			_player.ProceduralWeaponAnimation._E003();
			this.m__E011 = Item.GetCenterOfImpactBase;
		}

		public override float _E127(int _E000)
		{
			return this._E00A.GetAnimatorParameter(_E000);
		}

		public _E1C5 _E003()
		{
			_E1C5 obj = new _E1C5();
			obj.Count = this._E001.ValuesCount;
			obj.Index = this._E001.NextValueId;
			obj.Seed = this._E001.Seed;
			return obj;
		}

		public _E1C5 _E004()
		{
			_E1C5 obj = new _E1C5();
			obj.Count = this._E002.ValuesCount;
			obj.Index = this._E002.NextValueId;
			obj.Seed = this._E002.Seed;
			return obj;
		}

		protected void _E005(_E1C5 _E000, _E1C5 _E001)
		{
			this.m__E012 = new _E1C9(_E000);
			this.m__E013 = new _E1C9(_E001);
		}

		private void _E006()
		{
			this.m__E007 = this._E000.GetComponent<WeaponSoundPlayer>();
			this.m__E007.Init(this, Fireport, _player.Id);
			this.m__E007.IsSilenced = Item.AllSlots.Any((Slot _E000) => _E000.ContainedItem is _E315);
			this.m__E007.Player = _player;
		}

		public WeaponSoundPlayer _E007()
		{
			return this._E000.GetComponent<WeaponSoundPlayer>();
		}

		private void _E008(ObjectInHands _E000)
		{
			if (base.WeaponRoot == null || Fireport == null)
			{
				UnityEngine.Debug.LogError(_E914._E000(13846));
				return;
			}
			Transform transform = this.m__E014._E005((IContainer container) => (container as Slot).ContainedItem is _E30B).FirstOrDefault();
			Transform transform2 = ((!(transform == null)) ? transform._E014((Transform transform3) => transform3.name.Contains(_E914._E000(14006))) : null);
			this.m__E00D = ((!(transform2 == null)) ? Vector3.Distance(base.WeaponRoot.position, transform2.position) : Vector3.Distance(base.WeaponRoot.position, Fireport.position));
			this.m__E00D *= 1.1f;
		}

		private void _E009()
		{
			if (!(this._E000 is _E38C))
			{
				Vector3 zero = _player.ProceduralWeaponAnimation.HandsContainer.HandsPosition.Zero;
				zero = _player.ProceduralWeaponAnimation.HandsContainer.Hands.parent.TransformPoint(zero);
				Ray ray = new Ray(zero, -base.WeaponRoot.up);
				if (Physics.SphereCast(ray, EFTHardSettings.Instance.OVERLAP_CAST_RADIUS, out var hitInfo, this.m__E00D, EFTHardSettings.Instance.WEAPON_OCCLUSION_LAYERS))
				{
					this.m__E00C = (this.m__E00D - hitInfo.distance) / this.m__E00D;
				}
				else
				{
					this.m__E00C = 0f;
				}
				_player.ProceduralWeaponAnimation.TurnAway.Overlap = this.m__E00C;
				_player.ProceduralWeaponAnimation.TurnAway.Direction = ray.direction;
				_player.ProceduralWeaponAnimation.TurnAway.Cross = Vector3.Cross(ray.direction, hitInfo.normal);
				if (this.m__E00C > EFTHardSettings.Instance.STOP_AIMING_AT && IsAiming)
				{
					this._E000._E15F(_E000: false);
					this.m__E010 = true;
				}
				else if (this.m__E00C < EFTHardSettings.Instance.STOP_AIMING_AT && this.m__E010)
				{
					this._E000._E15F(_E000: true);
					this.m__E010 = false;
				}
			}
		}

		private void _E00A(EPlayerState _E000, EPlayerState _E001)
		{
			if (Array.FindIndex(EFTHardSettings.Instance.NO_AIM_STATES, (EPlayerState ePlayerState) => ePlayerState == _E001) >= 0)
			{
				_E016();
			}
		}

		public bool _E00B()
		{
			return this._E003 && !Malfunction;
		}

		private void _E00C()
		{
			if (Item.WeapFireType.Length > 1)
			{
				this._E00A.SetFireMode(Item.SelectedFireMod);
			}
			this._E00A.SetAmmoInChamber(Item.ChamberAmmoCount);
			_E2B6 obj = Item._E007();
			this._E00A.SetMagInWeapon(obj != null);
			this._E00A.SetAmmoOnMag(obj?.Count ?? 0);
			this._E00A.SetMagTypeCurrent(obj?.magAnimationIndex ?? (-1));
			this._E00A.SetFireMode(Item.SelectedFireMod);
			this._E00A.SetWeaponLevel(CurrentMasteringLevel);
			if (Item._E00A() != null)
			{
				this._E00A.SetLauncher(isLauncherenabled: false);
			}
		}

		private void _E00D()
		{
			this._E00A.DrawCompleteAction += _E018;
			this._E00A.HideCompleteAction += _E017;
			this._E00A.OnThirdAction += base._E001;
			this._E00A.AddAmmoInChamberEvent += _E01A;
			this._E00A.RemoveShellEvent += _E01B;
			this._E00A.ShellEjectEvent += _E01C;
			this._E00A.AddAmmoToMagEvent += _E01E;
			this._E00A.DellAmmoFromMagEvent += _E01D;
			this._E00A.DelAmmoChamberEvent += _E019;
			this._E00A.OnMagInsertedToWeapon += _E029;
			this._E00A.OnMagPulledOutFromWeapon += _E026;
			this._E00A.OnMagAppeared += _E028;
			this._E00A.OnMagDisappeared += _E027;
			this._E00A.OnOffBoltCatchEvent += _E01F;
			this._E00A.ChangeFireModeEvent += _E020;
			this._E00A.FixMisfireEvent += _E022;
			this._E00A.FixJamEvent += _E021;
			this._E00A.FireEvent += _E023;
			this._E00A.FireEndEvent += _E024;
			this._E00A.OnUseSecondMagForReload += _E010;
			this._E00A.OnReplaceSecondMag += _E011;
			this._E00A.OnPutMagToRig += _E012;
			this._E00A.OnModChanged += _E025;
			this._E00A.OnLauncherAppeared += _E00F;
			this._E00A.OnLauncherDisappeared += _E00E;
			this._E00A.SetPatronInWeaponVisibleEvent += delegate(bool _E000)
			{
				this._E000._E007(_E000);
			};
		}

		public override bool _E12F(Item _E000, IContainer _E001)
		{
			return Item.AllSlots.Any((Slot slot) => slot == _E001);
		}

		public override void _E130(Item _E000, IContainer _E001, _E8D5 _E002)
		{
			Slot slot = _E001 as Slot;
			this._E000._E166(_E000, slot, _E002);
		}

		public override bool _E131(Item _E000, IContainer _E001)
		{
			return Item.AllSlots.Any((Slot slot) => slot == _E001);
		}

		public override void _E132(Item _E000, IContainer _E001, _E8D5 _E002)
		{
			Slot slot = _E001 as Slot;
			this._E000._E165(_E000, slot, _E002);
		}

		private void _E00E()
		{
			this._E000._E17B();
		}

		private void _E00F()
		{
			this._E000._E17A();
		}

		private void _E010()
		{
			this._E000._E175();
		}

		private void _E011()
		{
			this._E000._E176();
		}

		private void _E012()
		{
			this._E000._E177();
		}

		private void _E013()
		{
			this._E000._E163();
		}

		private void _E014()
		{
			this._E000._E161();
		}

		private void _E015()
		{
			this._E000._E162();
		}

		private void _E016()
		{
			this._E000._E164();
		}

		private void _E017()
		{
			this._E000._E135();
		}

		private void _E018()
		{
			this._E000._E136();
		}

		private void _E019()
		{
			this._E000._E158();
		}

		private void _E01A()
		{
			this._E000._E157();
		}

		private void _E01B()
		{
			this._E000._E16B();
		}

		private void _E01C()
		{
			this._E000._E16C();
		}

		private void _E01D()
		{
			UnityEngine.Debug.LogError(_E914._E000(14055));
		}

		private void _E01E()
		{
			this._E000._E16D();
		}

		private void _E01F(bool _E000)
		{
			this._E000._E159(_E000);
		}

		private void _E020(Weapon.EFireMode _E000)
		{
			this._E000._E15A(_E000);
		}

		private void _E021()
		{
			this._E000._E170();
		}

		private void _E022()
		{
			this._E000._E171();
		}

		private void _E023()
		{
			this._E000._E15B();
		}

		private void _E024()
		{
			this._E000._E15C();
		}

		private void _E025()
		{
			this._E000._E156();
		}

		private void _E026()
		{
			this._E000._E152();
		}

		private void _E027()
		{
			this._E000._E153();
		}

		private void _E028()
		{
			this._E000._E154();
		}

		private void _E029()
		{
			this._E000._E155();
		}

		public override void _E12C(float _E000, Action _E001)
		{
			this._E00A.SetAnimationSpeed(_E000);
			Action onWeaponAppear = delegate
			{
				_E001();
				_player.MovementContext._E000 += _E00A;
			};
			InitiateOperation<_E38B>().Start(onWeaponAppear);
			_player._E028(_E000: true);
		}

		public override void _E12D(float _E000, Action _E001, bool _E002)
		{
			if (Destroyed)
			{
				this._E000._E137(_E001, _E002);
				return;
			}
			base.Destroyed = true;
			_player.MovementContext._E000 -= _E00A;
			_E049<global::_E141>.Instance._E05B(Item);
			_E3D5 obj = _player._E05D(Item);
			this._E00A.SetAnimationSpeed(_E000);
			_player._E028(_E000: false);
			Action action = delegate
			{
				obj._E001();
				_E001();
			};
			this._E000._E137(action, _E002);
		}

		public override void _E12E()
		{
			_player.Skills._E002 -= _E001;
			ContainerCollectionView component = base.WeaponRoot.GetComponent<ContainerCollectionView>();
			if ((bool)component)
			{
				UnityEngine.Object.DestroyImmediate(component);
			}
			UnityEngine.Object.DestroyImmediate(this._E00A);
			AssetPoolObject._E001(_controllerObject.gameObject);
		}

		public override void _E128(bool _E000)
		{
			this._E000._E172(_E000);
		}

		public override void _E129(bool _E000, int _E001)
		{
			this._E000._E173(_E000, _E001);
		}

		public override void _E12A(bool _E000)
		{
			this._E000._E174(_E000);
		}

		public override bool _E12B()
		{
			return this._E00A.IsInInteraction;
		}

		public virtual bool _E139()
		{
			return this._E000 is _E38E || this._E000 is _E390 || this._E000 is _E38F;
		}

		public virtual void _E13A()
		{
			this._E000._E179();
		}

		public virtual void _E13B()
		{
			this._E000._E178();
		}

		public virtual void _E13C(bool _E000)
		{
			this._E000._E15D(_E000);
		}

		public virtual void _E13D()
		{
			_E13E(!IsAiming);
		}

		public void _E13E(bool _E000)
		{
			_player._E043(1f);
			this._E000._E15F(_E000);
		}

		public virtual void _E13F(bool _E000)
		{
			this._E000._E15E(_E000);
			_player.CurrentState._E20C(_E000);
		}

		public virtual void _E140()
		{
			this._E000._E018();
		}

		public virtual void _E141()
		{
			this._E000._E160();
		}

		public virtual void _E133()
		{
			if (!IsAiming)
			{
				this._E000._E138();
			}
		}

		public virtual void _E142()
		{
			this._E000._E16E();
		}

		public virtual void _E143()
		{
			this._E000._E16F();
		}

		public virtual void _E144(_E2B6 _E000, _E362 _E001, _E8D5 _E002)
		{
			if (this._E000._E16A())
			{
				this._E000._E167(_E000, _E001, _E002);
			}
			else
			{
				_E002?.Invoke(_E914._E000(14023));
			}
		}

		public virtual void _E145(_E2B6 _E000, _E362 _E001, _E8D5 _E002)
		{
			if (this._E000._E16A())
			{
				if (Item._E007() != null)
				{
					this._E000._E168(_E000, _E001, _E002);
				}
				else
				{
					this._E000._E167(_E000, _E001, _E002);
				}
			}
			else
			{
				_E002?.Invoke(_E914._E000(14023));
			}
		}

		public virtual void _E146(_E23A _E000, _E8D5 _E001)
		{
			if (this._E000._E16A())
			{
				this._E000._E169(_E000, _E001);
			}
			else
			{
				_E001?.Invoke(_E914._E000(14023));
			}
		}

		public virtual bool _E147()
		{
			return this._E000._E16A();
		}

		public override void _E148(float _E000)
		{
			base._E148(_E000);
			this.m__E004 = true;
		}

		public virtual void _E149()
		{
			this._E000._E000();
		}

		public virtual void _E14A()
		{
			this._E000._E001();
		}

		public override bool _E134()
		{
			return this._E000._E17D();
		}

		public void _E14B()
		{
			this._E000._E17C();
		}

		public override bool _E14C()
		{
			return this._E00A.IsHandsProcessing();
		}

		private float _E02A()
		{
			int deviationCurve = Item.DeviationCurve;
			int num = deviationCurve;
			int num2 = ((Item.DeviationMax != 0) ? Item.DeviationMax : 100);
			float durability = Item.Durability;
			float num3 = ((100 - 2 * deviationCurve != 0) ? (((float)(-deviationCurve) + Mathf.Sqrt((float)(-2 * deviationCurve + 100) * durability + (float)(deviationCurve * deviationCurve))) / (float)(-2 * deviationCurve + 100)) : (durability / (float)(2 * deviationCurve)));
			return (1f - num3) * (1f - num3) * (float)num2 + 2f * num3 * (1f - num3) * (float)num + num3 * num3;
		}

		private void _E02B(_E260 _E000)
		{
			Vector3 vector = Fireport.position + _player.m__E016;
			float num = _E02A();
			_E150(_E000, vector, (-Fireport.up * 100f + this.m__E011 * UnityEngine.Random.insideUnitSphere * num / this.m__E001.Acc).normalized);
			this.m__E007.FireBullet(Malfunction);
		}

		private void _E02C()
		{
			this.m__E005 = true;
			this.m__E003 = true;
		}

		protected virtual void _E14D()
		{
		}

		protected virtual void _E14E(_E260 _E000)
		{
		}

		protected virtual void _E14F(_E4DD _E000)
		{
		}

		protected virtual void _E150(_E260 _E000, Vector3 _E001, Vector3 _E002)
		{
			_player._E02C(Item, _player.WeaponRoot.position - _E001);
			if (_E000.ProjectileCount == 1)
			{
				_E4DD obj = this.m__E00B._E001(_E000, _E001, _E002);
				this.m__E00B._E006(obj);
				_E14F(obj);
			}
			else
			{
				_E4DD[] array = this.m__E00B._E003(_E000, _E001, _E002);
				for (int i = 0; i < array.Length; i++)
				{
					this.m__E00B._E006(array[i]);
					_E14F(array[i]);
				}
			}
			this.m__E005 = true;
			this.m__E003 = false;
		}

		public override void _E151(float _E000)
		{
			if (this.m__E004)
			{
				_E009();
				this.m__E004 = false;
			}
			if (this.m__E005)
			{
				this.m__E005 = false;
				_player.ProceduralWeaponAnimation._E00E();
				if (this.m__E003)
				{
					this._E000._E013();
					_player.ProceduralWeaponAnimation._E00E();
				}
				else
				{
					this._E000._E012();
				}
			}
		}

		protected bool _E02D(_E260 _E000)
		{
			return false;
		}

		protected bool _E02E()
		{
			float num = this.m__E012._E001();
			float t = Item.Durability / Item.MaxDurability;
			return num > Mathf.Lerp(0.7f, 0.995f, t);
		}

		[CompilerGenerated]
		private static bool _E02F(Slot _E000)
		{
			return _E000.ContainedItem is _E313;
		}

		[CompilerGenerated]
		private _E3C1 _E030()
		{
			return new _E38B(this);
		}

		[CompilerGenerated]
		private _E3C1 _E031()
		{
			return new _E38C(this);
		}

		[CompilerGenerated]
		private _E3C1 _E032()
		{
			return new _E38D(this);
		}

		[CompilerGenerated]
		private _E3C1 _E033()
		{
			return new _E395(this);
		}

		[CompilerGenerated]
		private _E3C1 _E034()
		{
			return new _E393(this);
		}

		[CompilerGenerated]
		private _E3C1 _E035()
		{
			return new _E396(this);
		}

		[CompilerGenerated]
		private _E3C1 _E036()
		{
			return new _E397(this);
		}

		[CompilerGenerated]
		private _E3C1 _E037()
		{
			return new _E39A(this);
		}

		[CompilerGenerated]
		private _E3C1 _E038()
		{
			return new _E39B(this);
		}

		[CompilerGenerated]
		private _E3C1 _E039()
		{
			return new _E39C(this);
		}

		[CompilerGenerated]
		private _E3C1 _E03A()
		{
			return new _E398(this);
		}

		[CompilerGenerated]
		private _E3C1 _E03B()
		{
			return new _E399(this);
		}

		[CompilerGenerated]
		private _E3C1 _E03C()
		{
			return (Item.ReloadMode != Weapon.EReloadMode.OnlyBarrel) ? new _E3A3(this) : new _E3A7(this);
		}

		[CompilerGenerated]
		private _E3C1 _E03D()
		{
			return new _E39E(this);
		}

		[CompilerGenerated]
		private _E3C1 _E03E()
		{
			return new _E3A2(this);
		}

		[CompilerGenerated]
		private _E3C1 _E03F()
		{
			return new _E391(this);
		}

		[CompilerGenerated]
		private _E3C1 _E040()
		{
			return new _E38E(this);
		}

		[CompilerGenerated]
		private _E3C1 _E041()
		{
			return new _E390(this);
		}

		[CompilerGenerated]
		private _E3C1 _E042()
		{
			return new _E38F(this);
		}

		[CompilerGenerated]
		private _E3C1 _E043()
		{
			return new _E39D(this);
		}

		[CompilerGenerated]
		private static bool _E044(Slot _E000)
		{
			return _E000.ContainedItem is _E315;
		}

		[CompilerGenerated]
		private static bool _E045(Slot _E000)
		{
			return _E000.ContainedItem is _E315;
		}

		[CompilerGenerated]
		private static bool _E046(IContainer _E000)
		{
			return (_E000 as Slot).ContainedItem is _E30B;
		}

		[CompilerGenerated]
		private static bool _E047(Transform _E000)
		{
			return _E000.name.Contains(_E914._E000(14006));
		}

		[CompilerGenerated]
		private void _E048(bool _E000)
		{
			this._E000._E007(_E000);
		}
	}

	internal class FoodDrinkController : ItemHandsController, _E49D, _E4A3
	{
		public abstract class _E3AD : _E3C1
		{
			protected new readonly FoodDrinkController _E000;

			protected new _E494 _E000 => this._E000._player._healthController;

			protected _E3AD(FoodDrinkController _E000)
			{
				this._E000 = _E000;
			}

			public virtual void _E183(_E8D5 _E000)
			{
				base._E000();
			}

			public virtual void _E135()
			{
				_E000();
			}

			public virtual void _E136()
			{
				_E000();
			}

			public virtual void _E137(Action _E000)
			{
				base._E000();
			}

			public virtual void _E138()
			{
				_E000();
			}

			public virtual bool _E17D()
			{
				return false;
			}
		}

		private sealed class _E3AE : _E3AD
		{
			private new Action _E000;

			public _E3AE(FoodDrinkController _E000)
				: base(_E000)
			{
			}

			public void Start(Action callback)
			{
				_E000 = callback;
				Start();
				base._E000.m__E001.SetActiveParam(active: true);
			}

			public override void Reset()
			{
				base.Reset();
				_E000 = null;
			}

			public override void _E136()
			{
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E3AF>().Start(applyed: false);
				_E000();
			}
		}

		private sealed class _E3AF : _E3AD
		{
			private new const float _E000 = 300f;

			private new float _E001;

			private bool _E002;

			public _E3AF(FoodDrinkController _E000)
				: base(_E000)
			{
			}

			public void Start(bool applyed)
			{
				Start();
				_E002 = applyed;
				_E001 = 0f;
			}

			public override void Reset()
			{
				_E001 = 0f;
				base.Reset();
			}

			public override void _E137(Action _E000)
			{
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E3B1>().Start(_E000);
			}

			public override bool _E17D()
			{
				return true;
			}

			public override void Update(float deltaTime)
			{
				_E001 += deltaTime;
				if (_E001 > 300f)
				{
					base._E000.m__E001.Idle();
					_E001 = 0f;
				}
			}

			public override void _E138()
			{
				base._E000.m__E001.LookTrigger();
			}

			public override void _E183(_E8D5 _E000)
			{
				if (_E002)
				{
					_E000(_E914._E000(13541));
					return;
				}
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E3B0>().Start(_E000);
			}
		}

		private sealed class _E3B0 : _E3AD
		{
			private new _E8D5 m__E000;

			private new _E474 _E001;

			public _E3B0(FoodDrinkController _E000)
				: base(_E000)
			{
			}

			public void Start(_E8D5 onAppliedCallback)
			{
				Start();
				this.m__E000 = onAppliedCallback;
				base._E000.m__E001.SetFire(fire: true);
				base._E000._E01D += _E000;
				_E001 = base._E000._player._healthController._E1C8(base._E000.Item, base._E000.Item.hpPercent);
				if (_E001 == null)
				{
					UnityEngine.Debug.LogError(_E914._E000(13548));
					base._E000._E01D -= _E000;
					base._E000.InitiateOperation<_E3AF>().Start(applyed: true);
					this.m__E000(_E914._E000(13548));
				}
			}

			public override void Reset()
			{
				this.m__E000 = null;
				_E001 = null;
				base.Reset();
			}

			public override void _E137(Action _E000)
			{
				State = EOperationState.Finished;
				base._E000.m__E001.SetFire(fire: false);
				if (_E001 != null)
				{
					base._E000._E01D -= this._E000;
					_E001 = null;
				}
				base._E000.InitiateOperation<_E3B1>().Start(_E000);
				this.m__E000(_E914._E000(13532));
			}

			public override bool _E17D()
			{
				return true;
			}

			private new void _E000(_E474 _E000)
			{
				if (object.ReferenceEquals(_E000, _E001))
				{
					_E001 = null;
					base._E000._E01D -= this._E000;
					base._E000._player._E05B(base._E000.Item);
					State = EOperationState.Finished;
					base._E000.m__E001.SetFire(fire: false);
					base._E000.InitiateOperation<_E3AF>().Start(applyed: true);
					this.m__E000();
				}
			}
		}

		private sealed class _E3B1 : _E3AD
		{
			private new Action _E000;

			public _E3B1(FoodDrinkController _E000)
				: base(_E000)
			{
			}

			public void Start(Action onHidden)
			{
				Start();
				_E000 = onHidden;
				base._E000.m__E001.SetActiveParam(active: false);
			}

			public override void Reset()
			{
				_E000 = null;
				base.Reset();
			}

			public override void _E135()
			{
				State = EOperationState.Finished;
				_E000();
			}
		}

		[CompilerGenerated]
		private sealed class _E3B3
		{
			internal Action _E000;

			internal FoodDrinkController _E001;

			internal void _E000()
			{
				_E001._player.StartCoroutine(_E001._E005(this._E000));
			}
		}

		[CompilerGenerated]
		private sealed class _E3B4
		{
			internal Action _E000;

			internal FoodDrinkController _E001;

			internal void _E000()
			{
				_E001._E000._E137(this._E000);
			}
		}

		private new ObjectInHands m__E000;

		private new FirearmsAnimator m__E001;

		public new _E28D Item => base.Item as _E28D;

		protected new _E3AD _E000 => base.CurrentHandsOperation as _E3AD;

		protected new virtual bool _E001 => true;

		protected override Dictionary<Type, OperationFactoryDelegate> GetOperationFactoryDelegates()
		{
			Dictionary<Type, OperationFactoryDelegate> dictionary = new Dictionary<Type, OperationFactoryDelegate>();
			dictionary.Add(typeof(_E3AE), () => new _E3AE(this));
			dictionary.Add(typeof(_E3AF), () => new _E3AF(this));
			dictionary.Add(typeof(_E3B1), () => new _E3B1(this));
			dictionary.Add(typeof(_E3B0), () => new _E3B0(this));
			return dictionary;
		}

		internal static _E000 _E000<_E000>(Player _E000, _E28D _E001) where _E000 : FoodDrinkController
		{
			_E000 val = ItemHandsController._E000<_E000>(_E000, _E001);
			GameObject gameObject = (val._controllerObject = _E049<global::_E024>.Instance._E000<GameObject>(_E914._E000(2787)));
			gameObject.GetComponent<WeaponPrefab>()._E000(null);
			gameObject.transform.SetParent(_E000.WeaponRoot.parent);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			Transform weaponRoot = _E5BB._E011(gameObject.transform, _E914._E000(13360));
			val.WeaponRoot = weaponRoot;
			if (val.WeaponRoot == null)
			{
				UnityEngine.Debug.LogError(_E914._E000(13372));
			}
			GameObject gameObject2 = _E049<_E4E2>.Instance._E00A(_E001);
			Transform parent = _E5BB._E011(gameObject.transform, _E914._E000(13334));
			gameObject2.transform.SetParent(parent);
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localRotation = Quaternion.identity;
			gameObject2.transform.localScale = Vector3.one;
			UnityEngine.Object.DestroyImmediate(gameObject2.GetComponentInChildren<Collider>());
			((FoodDrinkController)val).m__E000 = gameObject.AddComponent<ObjectInHands>();
			((FoodDrinkController)val).m__E000.transform.SetParent(_E000.WeaponRoot.parent);
			((FoodDrinkController)val).m__E000._E1F2(_E000.ProceduralWeaponAnimation, null, _E000._E073());
			((FoodDrinkController)val).m__E001 = ((FoodDrinkController)val).m__E000.GetComponentInChildren<FirearmsAnimator>();
			val._E001();
			val._player._E033();
			return val;
		}

		private void _E001()
		{
			this.m__E001.DrawCompleteAction += _E004;
			this.m__E001.HideCompleteAction += _E003;
			this.m__E001.OnThirdAction += base._E001;
			this.m__E001.FireEndEvent += _E002;
		}

		private void _E002()
		{
			this._E000._E135();
		}

		private void _E003()
		{
			this._E000._E135();
		}

		private void _E004()
		{
			this._E000._E136();
		}

		public override void _E12C(float _E000, Action _E001)
		{
			this.m__E001.SetAnimationSpeed(_E000);
			Action callback = delegate
			{
				_player.StartCoroutine(_E005(_E001));
			};
			InitiateOperation<_E3AE>().Start(callback);
		}

		public override void _E12D(float _E000, Action _E001, bool _E002 = false)
		{
			if (Destroyed)
			{
				throw new NotImplementedException(_E914._E000(13319));
			}
			base.Destroyed = true;
			_player.StartCoroutine(_E005(delegate
			{
				this._E000._E137(_E001);
			}));
		}

		public override void _E12E()
		{
			for (int i = 0; i < base.WeaponRoot.childCount; i++)
			{
				GameObject obj = base.WeaponRoot.GetChild(i).gameObject;
				UnityEngine.Object.DestroyImmediate(obj);
			}
			UnityEngine.Object.DestroyImmediate(_controllerObject.gameObject);
			UnityEngine.Object.DestroyImmediate(this.m__E001);
		}

		public virtual void _E133()
		{
			this._E000._E138();
		}

		public void _E182(_E8D5 _E000)
		{
			this._E000._E183(_E000);
		}

		public override bool _E134()
		{
			return this._E000._E17D();
		}

		public override bool _E12F(Item _E000, IContainer _E001)
		{
			return false;
		}

		public override void _E130(Item _E000, IContainer _E001, _E8D5 _E002)
		{
			throw new NotImplementedException();
		}

		public override bool _E131(Item _E000, IContainer _E001)
		{
			return false;
		}

		public override void _E132(Item _E000, IContainer _E001, _E8D5 _E002)
		{
			throw new NotImplementedException();
		}

		private IEnumerator _E005(Action _E000)
		{
			while (!this._E001)
			{
				yield return null;
			}
			_E000();
		}

		[CompilerGenerated]
		private _E3C1 _E006()
		{
			return new _E3AE(this);
		}

		[CompilerGenerated]
		private _E3C1 _E007()
		{
			return new _E3AF(this);
		}

		[CompilerGenerated]
		private _E3C1 _E008()
		{
			return new _E3B1(this);
		}

		[CompilerGenerated]
		private _E3C1 _E009()
		{
			return new _E3B0(this);
		}
	}

	public interface _E3B5
	{
		void _E184();

		void _E185();

		void _E186();

		void _E187();

		void _E188();

		void _E189(Action _E000, bool _E001);

		void _E18A();
	}

	public abstract class _E3B6<_E015> : _E3C1, _E3B5 where _E015 : _E49D
	{
		protected new readonly _E015 _E000;

		protected _E3B6(_E015 controller)
		{
			_E000 = controller;
		}

		public virtual void _E184()
		{
			_E000();
		}

		public virtual void _E185()
		{
			_E000();
		}

		public virtual void _E186()
		{
			_E000();
		}

		public virtual void _E187()
		{
			_E000();
		}

		public virtual void _E188()
		{
			_E000();
		}

		public virtual void _E189(Action _E000, bool _E001)
		{
			base._E000();
		}

		public virtual void _E18A()
		{
			_E000();
		}
	}

	internal abstract class BaseGrenadeController : ItemHandsController
	{
		[CompilerGenerated]
		private sealed class _E3B7
		{
			internal _E3D5 _E000;

			internal Action _E001;

			internal void _E000()
			{
				this._E000._E001();
				_E001();
			}
		}

		private new const string m__E000 = "fireport";

		private new const string m__E001 = "weapon_rgd5";

		protected FirearmsAnimator _E002;

		protected Transform _E003;

		protected Transform _E004;

		protected bool _E005;

		public new _E31D Item => base.Item as _E31D;

		public bool GrenadeIsGoneForGood => this._E005;

		protected new _E3B5 _E000 => base.CurrentHandsOperation as _E3B5;

		internal static _E000 _E000<_E000>(Player _E000, _E31D _E001, bool _E002 = false) where _E000 : BaseGrenadeController
		{
			_E000 val = ItemHandsController._E000<_E000>(_E000, _E001);
			((BaseGrenadeController)val)._E002 = val.GetComponentInChildren<FirearmsAnimator>();
			((BaseGrenadeController)val)._E002.DrawCompleteAction += val._E005;
			((BaseGrenadeController)val)._E002.HideCompleteAction += val._E004;
			((BaseGrenadeController)val)._E002.FireEvent += val._E003;
			((BaseGrenadeController)val)._E002.FireEndEvent += val._E002;
			((BaseGrenadeController)val)._E002.AddAmmoInChamberEvent += val._E001;
			((BaseGrenadeController)val)._E002.DelAmmoChamberEvent += val._E006;
			((BaseGrenadeController)val)._E002.OnThirdAction += ((ItemHandsController)val)._E001;
			((BaseGrenadeController)val)._E003 = _E5BB._E011(_E000.WeaponRoot, _E914._E000(13871));
			if (_E002)
			{
				((BaseGrenadeController)val)._E002.SetQuickFire(quickFire: true);
				((BaseGrenadeController)val)._E002.SetActiveParam(active: false);
			}
			((BaseGrenadeController)val)._E002.SkipTime(1f / 60f);
			GrenadePrefab component = val._controllerObject.GetComponent<GrenadePrefab>();
			((BaseGrenadeController)val)._E004 = _E5BB._E011(_E000.WeaponRoot, component.GrenadeTransformName);
			((BaseGrenadeController)val)._E004.gameObject.SetActive(value: true);
			val._player._animators[1] = ((BaseGrenadeController)val)._E002.Animator;
			val._player.HandsAnimator = ((BaseGrenadeController)val)._E002;
			bool flag = val._player.UpdateGrenadeAnimatorDuePoV();
			((BaseGrenadeController)val)._E002.Animator.SetFloat(_E914._E000(13508), flag ? 1 : 0);
			_E000.ProceduralWeaponAnimation._E004(_E000.WeaponRoot);
			ObjectInHands component2 = val._controllerObject.GetComponent<ObjectInHands>();
			component2._E1F2(_E000.ProceduralWeaponAnimation, null, _E000._E073());
			_E000._E033();
			BaseSoundPlayer component3 = val._controllerObject.GetComponent<BaseSoundPlayer>();
			component3.Init(null, _E000.WeaponRoot, _E000.Id);
			component3.Player = _E000;
			return val;
		}

		public override void _E128(bool _E000)
		{
			this._E002.SetPickup(_E000);
		}

		public override void _E129(bool _E000, int _E001)
		{
			this._E002.SetInteract(_E000, _E001);
		}

		public override void _E12A(bool _E000)
		{
			this._E002.SetLooting(_E000);
		}

		public override float _E127(int _E000)
		{
			return this._E002.GetAnimatorParameter(_E000);
		}

		public override bool _E12B()
		{
			return this._E002.IsInInteraction;
		}

		public override void _E12C(float _E000, Action _E001)
		{
			this._E002.SetAnimationSpeed(_E000);
			_player._E028(_E000: true);
		}

		public override void _E12D(float _E000, Action _E001, bool _E002)
		{
			if (Destroyed)
			{
				this._E000._E189(_E001, _E002);
				return;
			}
			base.Destroyed = true;
			this._E002.SetAnimationSpeed(_E000);
			_E3D5 obj = _player._E05D(Item);
			_player._E028(_E000: false);
			Action action = delegate
			{
				obj._E001();
				_E001();
			};
			this._E000._E189(action, _E002);
		}

		public override void _E12E()
		{
			AssetPoolObject._E001(_controllerObject.gameObject);
			UnityEngine.Object.DestroyImmediate(this._E002);
		}

		protected void _E001()
		{
			this._E000._E188();
		}

		protected void _E002()
		{
			this._E000._E187();
		}

		protected void _E003()
		{
			this._E000._E186();
		}

		protected void _E004()
		{
			this._E000._E185();
		}

		protected void _E005()
		{
			this._E000._E184();
		}

		public override bool _E12F(Item _E000, IContainer _E001)
		{
			return false;
		}

		public override void _E130(Item _E000, IContainer _E001, _E8D5 _E002)
		{
			throw new NotImplementedException();
		}

		public override bool _E131(Item _E000, IContainer _E001)
		{
			return false;
		}

		public override void _E132(Item _E000, IContainer _E001, _E8D5 _E002)
		{
			throw new NotImplementedException();
		}

		private void _E006()
		{
			this._E000._E18A();
		}

		protected void _E007(float _E000)
		{
			Grenade grenade = _E008();
			grenade._E001(_player, Item, _E000);
			Vector3 vector = Quaternion.Euler(_player.Pitch, _player.Yaw, 0f) * Vector3.forward * EFTHardSettings.Instance.GrenadeForce + _player.Velocity;
			grenade._E000(vector);
			_E049<_E141>.Instance._E05A(grenade);
		}

		private Grenade _E008()
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(this._E004.gameObject);
			gameObject.transform.position = this._E004.position;
			gameObject.transform.rotation = this._E004.rotation;
			this._E004.gameObject.SetActive(value: false);
			Grenade grenade = gameObject.AddComponent<Grenade>();
			grenade.gameObject.layer = _E5B4.DefaultLayer;
			return grenade;
		}
	}

	internal class GrenadeController : BaseGrenadeController, _E49D, _E4A0
	{
		public abstract class _E3B8 : _E3B6<GrenadeController>
		{
			protected _E3B8(GrenadeController _E000)
				: base(_E000)
			{
			}

			public virtual void _E138()
			{
				_E000();
			}

			public virtual void _E190()
			{
				_E000();
			}

			public virtual void _E191()
			{
				_E000();
			}

			public virtual void _E192()
			{
				_E000();
			}

			public virtual void _E193()
			{
				_E000();
			}

			public virtual bool _E17D()
			{
				return false;
			}

			public virtual void _E15E(bool _E000)
			{
				base._E000();
			}
		}

		private class _E3B9 : _E3B8
		{
			private new Action _E000;

			private new Action _E001;

			public _E3B9(GrenadeController _E000)
				: base(_E000)
			{
			}

			public void Start(Action callback)
			{
				_E000 = callback;
				base.Start();
				((BaseGrenadeController)base._E000)._E002.SetActiveParam(active: true);
			}

			public override void Reset()
			{
				_E000 = null;
				_E001 = null;
				base.Reset();
			}

			public override void _E184()
			{
				State = EOperationState.Finished;
				_E3BB obj = base._E000.InitiateOperation<_E3BB>();
				obj.Start();
				_E000();
				if (_E001 != null)
				{
					obj._E189(_E001, _E001: false);
				}
			}

			public override void _E15E(bool _E000)
			{
				((BaseGrenadeController)base._E000)._E002.SetInventory(_E000);
			}

			public override void _E189(Action _E000, bool _E001)
			{
				this._E001 = _E000;
			}
		}

		private class _E3BA : _E3B8
		{
			private new Action _E000;

			public _E3BA(GrenadeController _E000)
				: base(_E000)
			{
			}

			public void Start(Action callback)
			{
				_E000 = callback;
				base.Start();
				((BaseGrenadeController)base._E000)._E002.SetActiveParam(active: false);
			}

			public override void Reset()
			{
				_E000 = null;
				base.Reset();
			}

			public override void _E185()
			{
				State = EOperationState.Finished;
				_E000();
			}

			public override void _E189(Action _E000, bool _E001)
			{
				this._E000 = (Action)Delegate.Combine(this._E000, _E000);
			}
		}

		protected class _E3BB : _E3B8
		{
			public _E3BB(GrenadeController _E000)
				: base(_E000)
			{
			}

			public new void Start()
			{
				base.Start();
			}

			public override void _E189(Action _E000, bool _E001)
			{
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E3BA>().Start(_E000);
			}

			public override bool _E17D()
			{
				return true;
			}

			public override void _E138()
			{
				((BaseGrenadeController)_E000)._E002.LookTrigger();
			}

			public override void _E190()
			{
				State = EOperationState.Finished;
				_E000.InitiateOperation<_E3BC>().Start();
			}

			public override void _E192()
			{
				State = EOperationState.Finished;
				_E000.InitiateOperation<_E3BD>().Start();
			}

			public override void _E193()
			{
			}

			public override void _E191()
			{
			}

			public override void _E15E(bool _E000)
			{
				((BaseGrenadeController)base._E000)._E002.SetInventory(_E000);
			}
		}

		protected class _E3BC : _E3B8
		{
			private new bool m__E000;

			private new Action m__E001;

			public _E3BC(GrenadeController _E000)
				: base(_E000)
			{
			}

			public new void Start()
			{
				base._E000._player._E11E(EPhraseTrigger.OnGrenade, 0f);
				base.Start();
				_E194();
			}

			public override void Reset()
			{
				base.Reset();
				this.m__E000 = false;
				this.m__E001 = null;
			}

			protected virtual void _E194()
			{
				((BaseGrenadeController)base._E000)._E002.SetFire(fire: true);
			}

			public override void _E191()
			{
				((BaseGrenadeController)base._E000)._E002.SetFire(fire: false);
			}

			public override void _E186()
			{
				((BaseGrenadeController)base._E000)._E002.SetFire(fire: false);
				_E000();
				if (base._E000._player._E05B(base._E000.Item))
				{
					((BaseGrenadeController)base._E000)._E005 = true;
				}
			}

			protected new void _E000()
			{
				base._E000._E007(0f);
			}

			public override void _E187()
			{
				this.m__E000 = true;
				if (base._E000.Destroyed)
				{
					this.m__E001();
				}
				else if (base._E000.m__E000 != null)
				{
					base._E000.m__E000(base._E000);
				}
			}

			public override void _E189(Action _E000, bool _E001)
			{
				if (this.m__E000)
				{
					_E000();
					return;
				}
				this.m__E001 = _E000;
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E3BA>().Start(_E000);
			}

			public override void _E15E(bool _E000)
			{
				((BaseGrenadeController)base._E000)._E002.SetInventory(_E000);
			}

			protected new void _E001()
			{
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E3BB>().Start();
			}

			public override bool _E17D()
			{
				return true;
			}

			public override void _E18A()
			{
				base._E001();
				((BaseGrenadeController)base._E000)._E002.SetAlternativeFire(fire: false);
				((BaseGrenadeController)base._E000)._E002.SetFire(fire: false);
				_E001();
			}
		}

		protected class _E3BD : _E3BC
		{
			public _E3BD(GrenadeController _E000)
				: base(_E000)
			{
			}

			protected override void _E194()
			{
				((BaseGrenadeController)((_E3B6<GrenadeController>)this)._E000)._E002.SetAlternativeFire(fire: true);
			}

			public override void _E191()
			{
				_E000();
			}

			public override void _E193()
			{
				((BaseGrenadeController)((_E3B6<GrenadeController>)this)._E000)._E002.SetAlternativeFire(fire: false);
			}

			public override void _E186()
			{
				((BaseGrenadeController)((_E3B6<GrenadeController>)this)._E000)._E002.SetAlternativeFire(fire: false);
				_E000();
				if (((_E3B6<GrenadeController>)this)._E000._player._E05B(((_E3B6<GrenadeController>)this)._E000.Item))
				{
					((BaseGrenadeController)((_E3B6<GrenadeController>)this)._E000)._E005 = true;
				}
			}
		}

		[CompilerGenerated]
		private sealed class _E3BE
		{
			internal Action _E000;

			internal void _E000()
			{
				UnityEngine.Debug.LogWarning(_E914._E000(13503));
				this._E000();
			}
		}

		private new _E8D6<_E4A0> m__E000;

		public new _E31D Item => base.Item;

		protected new _E3B8 _E000 => base.CurrentHandsOperation as _E3B8;

		internal new static _E000 _E000<_E000>(Player _E000, _E31D _E001) where _E000 : GrenadeController
		{
			return BaseGrenadeController._E000<_E000>(_E000, _E001);
		}

		protected override Dictionary<Type, OperationFactoryDelegate> GetOperationFactoryDelegates()
		{
			Dictionary<Type, OperationFactoryDelegate> dictionary = new Dictionary<Type, OperationFactoryDelegate>();
			dictionary.Add(typeof(_E3B9), () => new _E3B9(this));
			dictionary.Add(typeof(_E3BB), () => new _E3BB(this));
			dictionary.Add(typeof(_E3BA), () => new _E3BA(this));
			dictionary.Add(typeof(_E3BC), () => new _E3BC(this));
			dictionary.Add(typeof(_E3BD), () => new _E3BD(this));
			return dictionary;
		}

		public override void _E12C(float _E000, Action _E001)
		{
			Action callback = delegate
			{
				UnityEngine.Debug.LogWarning(_E914._E000(13503));
				_E001();
			};
			InitiateOperation<_E3B9>().Start(callback);
			base._E12C(_E000, _E001);
		}

		public virtual void _E133()
		{
			this._E000._E138();
		}

		public void _E13A()
		{
			if (_player.OnTimeBeingWatched != null)
			{
				_player.OnTimeBeingWatched();
			}
		}

		public virtual void _E18B()
		{
			this._E000._E190();
		}

		public virtual void _E18C()
		{
			this._E000._E191();
		}

		public virtual void _E18D()
		{
			this._E000._E192();
		}

		public virtual void _E18E()
		{
			this._E000._E193();
		}

		public virtual void _E18F(_E8D6<_E4A0> _E000)
		{
			this.m__E000 = _E000;
		}

		public void _E13F(bool _E000)
		{
			this._E000._E15E(_E000);
		}

		public override bool _E134()
		{
			return this._E000._E17D();
		}

		[CompilerGenerated]
		private new _E3C1 _E001()
		{
			return new _E3B9(this);
		}

		[CompilerGenerated]
		private new _E3C1 _E002()
		{
			return new _E3BB(this);
		}

		[CompilerGenerated]
		private new _E3C1 _E003()
		{
			return new _E3BA(this);
		}

		[CompilerGenerated]
		private new _E3C1 _E004()
		{
			return new _E3BC(this);
		}

		[CompilerGenerated]
		private new _E3C1 _E005()
		{
			return new _E3BD(this);
		}
	}

	internal class QuickGrenadeThrowController : BaseGrenadeController, _E4A4<_E31D>, _E49D, _E4A5
	{
		public class _E3BF(QuickGrenadeThrowController _E000) : _E3B6<QuickGrenadeThrowController>(_E000)
		{
			private new Action m__E000;

			private new Action _E001;

			private _E8D6<_E4A4<_E31D>> _E002;

			private bool _E003;

			private float _E004 = -1f;

			public void Start(Action callback)
			{
				base._E000._player._E11E(EPhraseTrigger.OnGrenade, 0f);
				this.m__E000 = callback;
				base.Start();
				_E003 = false;
			}

			public new void _E000(_E8D6<_E4A4<_E31D>> _E000)
			{
				_E002 = _E000;
			}

			public override void _E186()
			{
				base._E000._E007(_E004);
				if (base._E000._player._E05B(base._E000.Item))
				{
					((BaseGrenadeController)base._E000)._E005 = true;
				}
			}

			public override void _E187()
			{
				_E003 = true;
				((BaseGrenadeController)base._E000)._E002.SetQuickFire(quickFire: false);
				if (base._E000.Destroyed)
				{
					_E001();
				}
				else if (_E002 != null)
				{
					_E002(base._E000);
				}
			}

			public override void _E184()
			{
				this.m__E000();
			}

			public override void _E189(Action _E000, bool _E001 = false)
			{
				if (_E003)
				{
					_E000();
				}
				else if (this._E001 == null)
				{
					this._E001 = _E000;
				}
				else
				{
					this._E001 = (Action)Delegate.Combine(this._E001, _E000);
				}
			}

			public override void _E188()
			{
				_E004 = 0f;
			}

			public override void Update(float deltaTime)
			{
				base.Update(deltaTime);
				if (_E004 >= 0f)
				{
					_E004 += deltaTime;
				}
			}

			public override void Reset()
			{
				base.Reset();
				_E004 = -1f;
				_E003 = false;
				_E001 = null;
				this.m__E000 = null;
				_E002 = null;
			}
		}

		[CompilerGenerated]
		private sealed class _E3C0
		{
			internal Action _E000;

			internal void _E000()
			{
				this._E000();
			}
		}

		protected new _E3BF _E000 => base.CurrentHandsOperation as _E3BF;

		internal new static _E000 _E000<_E000>(Player _E000, _E31D _E001) where _E000 : QuickGrenadeThrowController
		{
			return BaseGrenadeController._E000<_E000>(_E000, _E001, _E002: true);
		}

		protected override Dictionary<Type, OperationFactoryDelegate> GetOperationFactoryDelegates()
		{
			Dictionary<Type, OperationFactoryDelegate> dictionary = new Dictionary<Type, OperationFactoryDelegate>();
			dictionary.Add(typeof(_E3BF), () => new _E3BF(this));
			return dictionary;
		}

		public void _E18F(_E8D6<_E4A4<_E31D>> _E000)
		{
			this._E000._E000(_E000);
		}

		public override void _E12C(float _E000, Action _E001)
		{
			Action callback = delegate
			{
				_E001();
			};
			InitiateOperation<_E3BF>().Start(callback);
			base._E12C(_E000, _E001);
		}

		public override bool _E134()
		{
			return true;
		}

		[CompilerGenerated]
		private new _E3C1 _E001()
		{
			return new _E3BF(this);
		}

		virtual _E31D _E4A4<_E31D>._E195()
		{
			return base.Item;
		}
	}

	public enum EOperationState
	{
		Ready,
		Executing,
		Finished
	}

	public abstract class _E3C1
	{
		[CompilerGenerated]
		private EOperationState m__E000;

		public virtual EOperationState State
		{
			[CompilerGenerated]
			get
			{
				return this.m__E000;
			}
			[CompilerGenerated]
			protected set
			{
				this.m__E000 = value;
			}
		}

		protected virtual void Start()
		{
			State = EOperationState.Executing;
		}

		public virtual void Reset()
		{
			State = EOperationState.Ready;
		}

		public virtual void Update(float deltaTime)
		{
		}

		protected void _E000()
		{
		}

		protected void _E001()
		{
		}
	}

	public abstract class AbstractHandsController : MonoBehaviour, _E49D
	{
		[CompilerGenerated]
		private bool _E000;

		[CompilerGenerated]
		private Transform _E001;

		public bool Destroyed
		{
			[CompilerGenerated]
			get
			{
				return _E000;
			}
			[CompilerGenerated]
			protected set
			{
				_E000 = value;
			}
		}

		public Transform WeaponRoot
		{
			[CompilerGenerated]
			get
			{
				return _E001;
			}
			[CompilerGenerated]
			set
			{
				_E001 = value;
			}
		}

		public abstract GameObject ControllerGameObject { get; }

		public virtual bool IsAiming
		{
			get
			{
				return false;
			}
			protected set
			{
			}
		}

		public virtual float AimingSensitivity => GameSettings.Instance.Shared.StatedMouseSensitivityAimingValue;

		public Item Item => GetItem();

		public virtual void _E151(float _E000)
		{
		}

		protected abstract Item GetItem();

		public abstract void _E148(float _E000);

		public abstract void _E196();

		public abstract void _E12C(float _E000, Action _E001);

		public abstract void _E12D(float _E000, Action _E001, bool _E002);

		public abstract void _E12E();

		public abstract bool _E12F(Item _E000, IContainer _E001);

		public abstract void _E130(Item _E000, IContainer _E001, _E8D5 _E002);

		public abstract bool _E131(Item _E000, IContainer _E001);

		public abstract void _E132(Item _E000, IContainer _E001, _E8D5 _E002);

		public abstract bool _E134();

		public virtual bool _E14C()
		{
			return false;
		}

		public virtual bool _E12B()
		{
			return false;
		}

		public virtual float _E127(int _E000)
		{
			throw new NotImplementedException();
		}

		public virtual void _E128(bool _E000)
		{
			throw new NotImplementedException();
		}

		public virtual void _E129(bool _E000, int _E001)
		{
			throw new NotImplementedException();
		}

		public virtual void _E12A(bool _E000)
		{
			throw new NotImplementedException();
		}
	}

	public abstract class ItemHandsController : AbstractHandsController, _E49D
	{
		protected delegate _E3C1 OperationFactoryDelegate();

		private Item m__E000;

		protected GameObject _controllerObject;

		protected Player _player;

		public MecanimEventEmitter _meEmittEer;

		private readonly Dictionary<Type, _E3C1> m__E001 = new Dictionary<Type, _E3C1>();

		private Dictionary<Type, OperationFactoryDelegate> _E002;

		[CompilerGenerated]
		private _E3C1 _E003;

		Item _E49D.Item => this.m__E000;

		public override GameObject ControllerGameObject => _controllerObject;

		protected _E3C1 CurrentHandsOperation
		{
			[CompilerGenerated]
			get
			{
				return _E003;
			}
			[CompilerGenerated]
			private set
			{
				_E003 = value;
			}
		}

		protected override Item GetItem()
		{
			return this.m__E000;
		}

		internal static _E000 _E000<_E000>(Player _E000, Item _E001) where _E000 : ItemHandsController
		{
			_E000 val = _E000.gameObject.AddComponent<_E000>();
			val._controllerObject = _E049<_E4E2>.Instance._E00B(_E001, _E000.WeaponRoot);
			val._meEmittEer = val._controllerObject.GetComponent<MecanimEventEmitter>();
			val._player = _E000;
			((ItemHandsController)val).m__E000 = _E001;
			val.WeaponRoot = _E000.WeaponRoot;
			val._controllerObject.transform.SetParent(_E000.transform, worldPositionStays: false);
			val._controllerObject.transform.localPosition = Vector3.zero;
			return val;
		}

		public void _E001(int _E000)
		{
			_player._animators[0].SetInteger(_E37F.FIRST_PERSON_ACTION, _E000);
		}

		public override void _E148(float _E000)
		{
			CurrentHandsOperation.Update(_E000);
		}

		public override void _E196()
		{
			_meEmittEer._E001();
		}

		protected abstract Dictionary<Type, OperationFactoryDelegate> GetOperationFactoryDelegates();

		protected TCreateOperation InitiateOperation<TCreateOperation>() where TCreateOperation : _E3C1
		{
			if (_E002 == null)
			{
				_E002 = GetOperationFactoryDelegates();
			}
			Type typeFromHandle = typeof(TCreateOperation);
			if (!this.m__E001.ContainsKey(typeFromHandle))
			{
				this.m__E001[typeFromHandle] = _E002[typeFromHandle]();
			}
			CurrentHandsOperation = this.m__E001[typeFromHandle];
			CurrentHandsOperation.Reset();
			return (TCreateOperation)CurrentHandsOperation;
		}
	}

	internal interface _E3C2
	{
		void _E135();

		void _E136();

		void _E137(Action _E000, bool _E001);

		void _E197();

		void _E198();
	}

	internal abstract class _E3C3<_E016> : _E3C1, _E3C2
	{
		protected new readonly _E016 _E000;

		protected _E3C3(_E016 _E000)
		{
			this._E000 = _E000;
		}

		public virtual void _E135()
		{
			_E000();
		}

		public virtual void _E136()
		{
			_E000();
		}

		public virtual void _E137(Action _E000, bool _E001)
		{
			base._E000();
		}

		public virtual void _E197()
		{
			_E000();
		}

		public virtual void _E198()
		{
			_E000();
		}
	}

	internal abstract class BaseKnifeController : ItemHandsController
	{
		[CompilerGenerated]
		private sealed class _E3C4
		{
			internal _E3D5 _E000;

			internal Action _E001;

			internal BaseKnifeController _E002;

			internal void _E000()
			{
				_E002._player.ProceduralWeaponAnimation.enabled = true;
				this._E000._E001();
				_E001();
			}
		}

		protected new ObjectInHands _E000;

		protected new FirearmsAnimator _E001;

		protected Transform _E002;

		public new _E2AC Item => base.Item as _E2AC;

		protected new _E3C2 _E000 => base.CurrentHandsOperation as _E3C2;

		public override float _E127(int _E000)
		{
			return this._E001.GetAnimatorParameter(_E000);
		}

		public override void _E128(bool _E000)
		{
			this._E001.SetPickup(_E000);
		}

		public override void _E129(bool _E000, int _E001)
		{
			this._E001.SetInteract(_E000, _E001);
		}

		public override void _E12A(bool _E000)
		{
			this._E001.SetLooting(_E000);
		}

		public override bool _E12B()
		{
			return this._E001.IsInInteraction;
		}

		internal static _E000 _E000<_E000>(Player _E000, _E2AC _E001) where _E000 : BaseKnifeController
		{
			_E000 val = ItemHandsController._E000<_E000>(_E000, _E001);
			((BaseKnifeController)val)._E000 = val._controllerObject.GetComponent<ObjectInHands>();
			((BaseKnifeController)val)._E001 = ((BaseKnifeController)val)._E000.GetComponentInChildren<FirearmsAnimator>();
			val._E001();
			((BaseKnifeController)val)._E002 = _E5BB._E011(_E000.WeaponRoot, _E914._E000(13442));
			val._player._animators[1] = ((BaseKnifeController)val)._E001.Animator;
			val._player.HandsAnimator = ((BaseKnifeController)val)._E001;
			_E000.ProceduralWeaponAnimation._E004(_E000.WeaponRoot);
			((BaseKnifeController)val)._E000._E1F2(_E000.ProceduralWeaponAnimation, null, _E000._E073());
			_E000._E033();
			BaseSoundPlayer component = val._controllerObject.GetComponent<BaseSoundPlayer>();
			if (component != null)
			{
				component.Init(null, _E000.WeaponRoot, _E000.Id);
				component.Player = _E000;
			}
			return val;
		}

		private void _E001()
		{
			this._E001.DrawCompleteAction += _E005;
			this._E001.HideCompleteAction += _E004;
			this._E001.OnThirdAction += base._E001;
			this._E001.FireEndEvent += _E003;
			this._E001.FireEvent += _E002;
		}

		public override void _E12D(float _E000, Action _E001, bool _E002)
		{
			if (Destroyed)
			{
				this._E000._E137(_E001, _E002);
				return;
			}
			base.Destroyed = true;
			_E3D5 obj = _player._E05D(Item);
			Action action = delegate
			{
				_player.ProceduralWeaponAnimation.enabled = true;
				obj._E001();
				_E001();
			};
			this._E000._E137(action, _E002);
		}

		public override void _E12E()
		{
			for (int i = 0; i < base.WeaponRoot.childCount; i++)
			{
				GameObject obj = base.WeaponRoot.GetChild(i).gameObject;
				UnityEngine.Object.DestroyImmediate(obj);
			}
			UnityEngine.Object.DestroyImmediate(_controllerObject.gameObject);
			UnityEngine.Object.DestroyImmediate(this._E001);
		}

		private void _E002()
		{
			this._E000._E198();
		}

		private void _E003()
		{
			this._E000._E197();
		}

		private void _E004()
		{
			this._E000._E135();
		}

		private void _E005()
		{
			this._E000._E136();
		}

		public override bool _E12F(Item _E000, IContainer _E001)
		{
			return false;
		}

		public override void _E130(Item _E000, IContainer _E001, _E8D5 _E002)
		{
			throw new NotImplementedException();
		}

		public override bool _E131(Item _E000, IContainer _E001)
		{
			return false;
		}

		public override void _E132(Item _E000, IContainer _E001, _E8D5 _E002)
		{
			throw new NotImplementedException();
		}

		protected void _E006()
		{
			RaycastHit hitInfo = default(RaycastHit);
			float maxDistance = 0.5f;
			if (Physics.SphereCast(this._E002.position, 0.15f, _player.PlayerBones.Ribcage.forward, out hitInfo, maxDistance, LayerMask.GetMask(_E914._E000(4800), _E914._E000(4788))))
			{
				BallisticCollider component = hitInfo.collider.GetComponent<BallisticCollider>();
				_E199(hitInfo, component);
			}
		}

		protected virtual void _E199(RaycastHit _E000, BallisticCollider _E001)
		{
			_E4DC obj = new _E4DC
			{
				Damage = 10000f,
				Direction = _E000.point - this._E002.position,
				HitCollider = _E000.collider,
				HitPoint = _E000.point,
				HittedBallisticCollider = _E001,
				HitNormal = _E000.normal
			};
			_E049<GameWorld>.Instance._E064(obj);
			BodyPartCollider bodyPartCollider = _E001 as BodyPartCollider;
			if (!(bodyPartCollider != null))
			{
			}
		}
	}

	internal class KnifeController : BaseKnifeController, _E49D, _E4A2
	{
		protected enum EKickType
		{
			Regular,
			Alternative
		}

		public abstract class _E3C5 : _E3C3<KnifeController>
		{
			public _E3C5(KnifeController _E000)
				: base(_E000)
			{
			}

			public virtual void _E138()
			{
				_E000();
			}

			public virtual void _E15E(bool _E000)
			{
				base._E000();
			}

			public virtual void _E19E()
			{
				_E000();
			}

			public virtual void _E19F()
			{
				_E000();
			}

			public virtual bool _E17D()
			{
				return false;
			}

			public virtual void _E1A0()
			{
				_E000();
			}

			public virtual void _E1A1()
			{
				_E000();
			}
		}

		public class _E3C6 : _E3C5
		{
			private new Action _E000;

			private new Action _E001;

			private bool _E002;

			public _E3C6(KnifeController _E000)
				: base(_E000)
			{
			}

			public void Start(Action callback)
			{
				_E001 = callback;
				base.Start();
				((BaseKnifeController)base._E000)._E001.SetActiveParam(active: true);
			}

			public override void Reset()
			{
				base.Reset();
				_E001 = null;
				_E000 = null;
			}

			public override void _E136()
			{
				State = EOperationState.Finished;
				_E3C7 obj = base._E000.InitiateOperation<_E3C7>();
				obj.Start();
				_E001();
				if (_E000 != null)
				{
					obj._E137(_E000, _E002);
				}
			}

			public override void _E137(Action _E000, bool _E001)
			{
				this._E000 = _E000;
				_E002 = _E001;
			}
		}

		public class _E3C7 : _E3C5
		{
			private new const float _E000 = 300f;

			private new float _E001;

			public _E3C7(KnifeController _E000)
				: base(_E000)
			{
			}

			public new void Start()
			{
				base.Start();
				_E001 = 0f;
			}

			public override void Reset()
			{
				_E001 = 0f;
				base.Reset();
			}

			public override void _E137(Action _E000, bool _E001)
			{
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E3C8>().Start(_E000, _E001);
			}

			public override bool _E17D()
			{
				return true;
			}

			public override void Update(float deltaTime)
			{
				_E001 += deltaTime;
				if (_E001 > 300f)
				{
					((BaseKnifeController)base._E000)._E001.Idle();
					_E001 = 0f;
				}
			}

			public override void _E138()
			{
				((BaseKnifeController)base._E000)._E001.LookTrigger();
			}

			public override void _E15E(bool _E000)
			{
				((BaseKnifeController)base._E000)._E001.SetInventory(_E000);
			}

			public override void _E19E()
			{
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E3C9>().Start(EKickType.Regular);
			}

			public override void _E1A0()
			{
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E3C9>().Start(EKickType.Alternative);
			}

			public override void _E19F()
			{
			}

			public override void _E1A1()
			{
			}
		}

		private class _E3C8 : _E3C5
		{
			private new Action _E000;

			public _E3C8(KnifeController _E000)
				: base(_E000)
			{
			}

			public void Start(Action onHidden, bool fastDrop)
			{
				_E000 = onHidden;
				base.Start();
				((BaseKnifeController)base._E000)._E001.SetActiveParam(active: false);
				((BaseKnifeController)base._E000)._E001.SetFastHide(fastDrop);
			}

			public override void Reset()
			{
				_E000 = null;
				base.Reset();
			}

			public override void _E135()
			{
				State = EOperationState.Finished;
				_E000();
			}

			public override void _E137(Action _E000, bool _E001)
			{
				this._E000 = (Action)Delegate.Combine(this._E000, _E000);
			}
		}

		private class _E3C9 : _E3C5
		{
			public _E3C9(KnifeController _E000)
				: base(_E000)
			{
			}

			public void Start(EKickType eKickType)
			{
				base.Start();
				if (eKickType == EKickType.Regular)
				{
					((BaseKnifeController)_E000)._E001.SetFire(fire: true);
				}
				else
				{
					((BaseKnifeController)_E000)._E001.SetAlternativeFire(fire: true);
				}
			}

			public override void _E19F()
			{
			}

			public override void _E1A1()
			{
			}

			public override void _E197()
			{
				((BaseKnifeController)_E000)._E001.SetFire(fire: false);
				((BaseKnifeController)_E000)._E001.SetAlternativeFire(fire: false);
				State = EOperationState.Finished;
				_E000.InitiateOperation<_E3C7>().Start();
			}

			public override void _E198()
			{
				((BaseKnifeController)_E000)._E001.SetFire(fire: false);
				_E000._E006();
			}
		}

		public new _E2AC Item => base.Item;

		protected new _E3C5 _E000 => base.CurrentHandsOperation as _E3C5;

		internal new static _E000 _E000<_E000>(Player _E000, _E2AC _E001) where _E000 : KnifeController
		{
			return BaseKnifeController._E000<_E000>(_E000, _E001);
		}

		public virtual void _E133()
		{
			this._E000._E138();
		}

		public void _E13A()
		{
			if (_player.OnTimeBeingWatched != null)
			{
				_player.OnTimeBeingWatched();
			}
		}

		public virtual void _E19A()
		{
			this._E000._E19E();
		}

		public virtual void _E19B()
		{
			this._E000._E19F();
		}

		public void _E19C()
		{
			this._E000._E1A0();
		}

		public void _E19D()
		{
			this._E000._E1A1();
		}

		public override bool _E134()
		{
			return this._E000._E17D();
		}

		public override void _E12C(float _E000, Action _E001)
		{
			base._E001.SetAnimationSpeed(_E000);
			InitiateOperation<_E3C6>().Start(_E001);
			base._E001.SkipTime(Time.fixedDeltaTime);
		}

		protected override Dictionary<Type, OperationFactoryDelegate> GetOperationFactoryDelegates()
		{
			Dictionary<Type, OperationFactoryDelegate> dictionary = new Dictionary<Type, OperationFactoryDelegate>();
			dictionary.Add(typeof(_E3C6), () => new _E3C6(this));
			dictionary.Add(typeof(_E3C7), () => new _E3C7(this));
			dictionary.Add(typeof(_E3C8), () => new _E3C8(this));
			dictionary.Add(typeof(_E3C9), () => new _E3C9(this));
			return dictionary;
		}

		public virtual void _E13F(bool _E000)
		{
			this._E000._E15E(_E000);
			_player.CurrentState._E20C(_E000);
		}

		[CompilerGenerated]
		private new _E3C1 _E001()
		{
			return new _E3C6(this);
		}

		[CompilerGenerated]
		private new _E3C1 _E002()
		{
			return new _E3C7(this);
		}

		[CompilerGenerated]
		private _E3C1 _E003()
		{
			return new _E3C8(this);
		}

		[CompilerGenerated]
		private _E3C1 _E004()
		{
			return new _E3C9(this);
		}
	}

	internal class QuickKnifeKickController : BaseKnifeController, _E49D, _E4A6, _E4A4<_E2AC>
	{
		public class _E3CA : _E3C3<QuickKnifeKickController>
		{
			private new Action m__E000;

			private new Action _E001;

			private _E8D6<_E4A4<_E2AC>> _E002;

			private bool _E003;

			public _E3CA(QuickKnifeKickController _E000)
				: base(_E000)
			{
			}

			public void Start(Action callback)
			{
				base._E001();
				this.m__E000 = callback;
				((BaseKnifeController)base._E000)._E001.SetQuickFire(quickFire: true);
				((BaseKnifeController)base._E000)._E001.SetActiveParam(active: false);
			}

			public override void _E136()
			{
				this.m__E000();
			}

			public override void _E137(Action _E000, bool _E001)
			{
				_E000();
				if (!_E5BD.DisabledForNow)
				{
					if (_E003)
					{
						_E000();
					}
					else
					{
						this._E001 = _E000;
					}
				}
			}

			public new void _E000(_E8D6<_E4A4<_E2AC>> _E000)
			{
				_E002 = _E000;
			}

			public override void _E197()
			{
				_E003 = true;
				((BaseKnifeController)base._E000)._E001.SetQuickFire(quickFire: false);
				if (base._E000.Destroyed)
				{
					_E001();
				}
				else
				{
					_E002(base._E000);
				}
			}

			public override void _E198()
			{
				base._E000._E006();
			}
		}

		public new _E2AC Item => base.Item;

		protected new _E3CA _E000 => base.CurrentHandsOperation as _E3CA;

		internal new static _E000 _E000<_E000>(Player _E000, _E2AC _E001) where _E000 : QuickKnifeKickController
		{
			return BaseKnifeController._E000<_E000>(_E000, _E001);
		}

		protected override Dictionary<Type, OperationFactoryDelegate> GetOperationFactoryDelegates()
		{
			Dictionary<Type, OperationFactoryDelegate> dictionary = new Dictionary<Type, OperationFactoryDelegate>();
			dictionary.Add(typeof(_E3CA), () => new _E3CA(this));
			return dictionary;
		}

		public void _E18F(_E8D6<_E4A4<_E2AC>> _E000)
		{
			this._E000._E000(_E000);
		}

		public override void _E12C(float _E000, Action _E001)
		{
			base._E001.SetAnimationSpeed(_E000);
			InitiateOperation<_E3CA>().Start(_E001);
			base._E001.SkipTime(Time.fixedDeltaTime);
		}

		public override bool _E134()
		{
			return true;
		}

		[CompilerGenerated]
		private new _E3C1 _E001()
		{
			return new _E3CA(this);
		}
	}

	internal class MedsController : ItemHandsController, _E49D, _E4A1
	{
		public abstract class _E3CB : _E3C1
		{
			protected new readonly MedsController _E000;

			protected new _E494 _E000 => this._E000._player._healthController;

			protected _E3CB(MedsController _E000)
			{
				this._E000 = _E000;
			}

			public virtual void _E183(EBodyPart _E000, _E8D5 _E001)
			{
				base._E000();
			}

			public virtual void _E135()
			{
				_E000();
			}

			public virtual void _E136()
			{
				_E000();
			}

			public virtual void _E137(Action _E000)
			{
				base._E000();
			}

			public virtual void _E138()
			{
				_E000();
			}

			public virtual bool _E17D()
			{
				return false;
			}
		}

		private sealed class _E3CC : _E3CB
		{
			private new Action _E000;

			public _E3CC(MedsController _E000)
				: base(_E000)
			{
			}

			public void Start(Action callback)
			{
				_E000 = callback;
				Start();
				base._E000.m__E000.SetActiveParam(active: true);
			}

			public override void Reset()
			{
				base.Reset();
				_E000 = null;
			}

			public override void _E136()
			{
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E3CD>().Start(applyed: false);
				_E000();
			}
		}

		private sealed class _E3CD : _E3CB
		{
			private new const float _E000 = 300f;

			private new float _E001;

			private bool _E002;

			public _E3CD(MedsController _E000)
				: base(_E000)
			{
			}

			public void Start(bool applyed)
			{
				Start();
				_E002 = applyed;
				_E001 = 0f;
			}

			public override void Reset()
			{
				_E001 = 0f;
				base.Reset();
			}

			public override void _E137(Action _E000)
			{
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E3CF>().Start(_E000);
			}

			public override bool _E17D()
			{
				return true;
			}

			public override void Update(float deltaTime)
			{
				_E001 += deltaTime;
				if (_E001 > 300f)
				{
					base._E000.m__E000.Idle();
					_E001 = 0f;
				}
			}

			public override void _E138()
			{
				base._E000.m__E000.LookTrigger();
			}

			public override void _E183(EBodyPart _E000, _E8D5 _E001)
			{
				if (_E002)
				{
					_E001(_E914._E000(13541));
					return;
				}
				State = EOperationState.Finished;
				base._E000.InitiateOperation<_E3CE>().Start(_E000, _E001);
			}
		}

		private sealed class _E3CE : _E3CB
		{
			private new _E8D5 m__E000;

			private new _E474 _E001;

			public _E3CE(MedsController _E000)
				: base(_E000)
			{
			}

			public void Start(EBodyPart bodyPart, _E8D5 onAppliedCallback)
			{
				Start();
				this.m__E000 = onAppliedCallback;
				base._E000.m__E000.SetFire(fire: true);
				base._E000._E01D += _E000;
				_E001 = base._E000._player._healthController._E1C7(base._E000.Item, bodyPart);
				if (_E001 == null)
				{
					UnityEngine.Debug.LogError(_E914._E000(13548));
					base._E000._E01D -= _E000;
					base._E000.InitiateOperation<_E3CD>().Start(applyed: true);
					this.m__E000(_E914._E000(13548));
				}
			}

			public override void Reset()
			{
				this.m__E000 = null;
				_E001 = null;
				base.Reset();
			}

			public override bool _E17D()
			{
				return true;
			}

			public override void _E137(Action _E000)
			{
				State = EOperationState.Finished;
				base._E000.m__E000.SetFire(fire: false);
				if (_E001 != null)
				{
					base._E000._E01D -= this._E000;
					_E001 = null;
				}
				base._E000.InitiateOperation<_E3CF>().Start(_E000);
				this.m__E000(_E914._E000(13532));
			}

			private new void _E000(_E474 _E000)
			{
				if (object.ReferenceEquals(_E000, _E001))
				{
					UnityEngine.Debug.Log(_E914._E000(13682));
					_E001 = null;
					base._E000._E01D -= this._E000;
					base._E000._player._E05B(base._E000.Item);
					State = EOperationState.Finished;
					base._E000.m__E000.SetFire(fire: false);
					base._E000.InitiateOperation<_E3CD>().Start(applyed: true);
					this.m__E000();
				}
			}
		}

		private sealed class _E3CF : _E3CB
		{
			private new Action _E000;

			public _E3CF(MedsController _E000)
				: base(_E000)
			{
			}

			public void Start(Action onHidden)
			{
				Start();
				_E000 = onHidden;
				base._E000.m__E000.SetActiveParam(active: false);
			}

			public override void Reset()
			{
				_E000 = null;
				base.Reset();
			}

			public override void _E135()
			{
				State = EOperationState.Finished;
				_E000();
			}
		}

		[CompilerGenerated]
		private sealed class _E3D1
		{
			internal Action _E000;

			internal MedsController _E001;

			internal void _E000()
			{
				_E001._player.StartCoroutine(_E001._E005(this._E000));
			}
		}

		[CompilerGenerated]
		private sealed class _E3D2
		{
			internal Action _E000;

			internal MedsController _E001;

			internal void _E000()
			{
				_E001._E000._E137(this._E000);
			}
		}

		private new FirearmsAnimator m__E000;

		public new _E2BF Item => base.Item as _E2BF;

		protected new _E3CB _E000 => base.CurrentHandsOperation as _E3CB;

		protected new virtual bool _E001 => true;

		protected override Dictionary<Type, OperationFactoryDelegate> GetOperationFactoryDelegates()
		{
			Dictionary<Type, OperationFactoryDelegate> dictionary = new Dictionary<Type, OperationFactoryDelegate>();
			dictionary.Add(typeof(_E3CC), () => new _E3CC(this));
			dictionary.Add(typeof(_E3CD), () => new _E3CD(this));
			dictionary.Add(typeof(_E3CF), () => new _E3CF(this));
			dictionary.Add(typeof(_E3CE), () => new _E3CE(this));
			return dictionary;
		}

		internal static _E000 _E000<_E000>(Player _E000, _E2BF _E001) where _E000 : MedsController
		{
			_E000 val = ItemHandsController._E000<_E000>(_E000, _E001);
			GameObject gameObject = (val._controllerObject = _E049<global::_E024>.Instance._E000<GameObject>(_E914._E000(2787)));
			gameObject.GetComponent<WeaponPrefab>()._E000(null);
			gameObject.transform.SetParent(_E000.WeaponRoot.parent);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.identity;
			Transform weaponRoot = _E5BB._E011(gameObject.transform, _E914._E000(13360));
			val.WeaponRoot = weaponRoot;
			if (val.WeaponRoot == null)
			{
				UnityEngine.Debug.LogError(_E914._E000(13372));
			}
			GameObject gameObject2 = _E049<_E4E2>.Instance._E00A(_E001);
			Transform parent = _E5BB._E011(gameObject.transform, _E914._E000(13334));
			gameObject2.transform.SetParent(parent);
			gameObject2.transform.localPosition = Vector3.zero;
			gameObject2.transform.localRotation = Quaternion.identity;
			gameObject2.transform.localScale = Vector3.one;
			UnityEngine.Object.DestroyImmediate(gameObject2.GetComponentInChildren<Collider>());
			ObjectInHands objectInHands = gameObject.AddComponent<ObjectInHands>();
			objectInHands.transform.SetParent(_E000.WeaponRoot.parent);
			objectInHands._E1F2(_E000.ProceduralWeaponAnimation, null, _E000._E073());
			((MedsController)val).m__E000 = objectInHands.GetComponentInChildren<FirearmsAnimator>();
			val._E001();
			_E000._E033();
			return val;
		}

		private void _E001()
		{
			this.m__E000.DrawCompleteAction += _E004;
			this.m__E000.HideCompleteAction += _E003;
			this.m__E000.OnThirdAction += base._E001;
			this.m__E000.FireEndEvent += _E002;
		}

		private void _E002()
		{
			this._E000._E135();
		}

		private void _E003()
		{
			this._E000._E135();
		}

		private void _E004()
		{
			this._E000._E136();
		}

		public override void _E12C(float _E000, Action _E001)
		{
			this.m__E000.SetAnimationSpeed(_E000);
			Action callback = delegate
			{
				_player.StartCoroutine(_E005(_E001));
			};
			InitiateOperation<_E3CC>().Start(callback);
		}

		public override void _E12D(float _E000, Action _E001, bool _E002 = false)
		{
			if (Destroyed)
			{
				throw new NotImplementedException(_E914._E000(13319));
			}
			base.Destroyed = true;
			_player.StartCoroutine(_E005(delegate
			{
				this._E000._E137(_E001);
			}));
		}

		public override void _E12E()
		{
			for (int i = 0; i < base.WeaponRoot.childCount; i++)
			{
				GameObject obj = base.WeaponRoot.GetChild(i).gameObject;
				UnityEngine.Object.DestroyImmediate(obj);
			}
			UnityEngine.Object.DestroyImmediate(_controllerObject.gameObject);
			UnityEngine.Object.DestroyImmediate(this.m__E000);
		}

		public virtual void _E133()
		{
			this._E000._E138();
		}

		public virtual void _E182(EBodyPart _E000, _E8D5 _E001)
		{
			this._E000._E183(_E000, _E001);
		}

		public override bool _E12F(Item _E000, IContainer _E001)
		{
			return false;
		}

		public override void _E130(Item _E000, IContainer _E001, _E8D5 _E002)
		{
			throw new NotImplementedException();
		}

		public override bool _E131(Item _E000, IContainer _E001)
		{
			return false;
		}

		public override void _E132(Item _E000, IContainer _E001, _E8D5 _E002)
		{
			throw new NotImplementedException();
		}

		private IEnumerator _E005(Action _E000)
		{
			while (!this._E001)
			{
				yield return null;
			}
			_E000();
		}

		public override bool _E134()
		{
			return this._E000._E17D();
		}

		[CompilerGenerated]
		private _E3C1 _E006()
		{
			return new _E3CC(this);
		}

		[CompilerGenerated]
		private _E3C1 _E007()
		{
			return new _E3CD(this);
		}

		[CompilerGenerated]
		private _E3C1 _E008()
		{
			return new _E3CF(this);
		}

		[CompilerGenerated]
		private _E3C1 _E009()
		{
			return new _E3CE(this);
		}
	}

	protected enum EProcessStatus
	{
		None,
		Scheduled,
		Internal
	}

	internal abstract class _E3D3 : IDisposable
	{
		protected enum InternalState
		{
			Creating,
			Executed,
			Confirmed,
			Disposed
		}

		[CompilerGenerated]
		private Player m__E000;

		[CompilerGenerated]
		private InternalState m__E001;

		[CompilerGenerated]
		private CommandStatus m__E002;

		[CompilerGenerated]
		private Item _E003;

		protected Player _E000
		{
			[CompilerGenerated]
			get
			{
				return this.m__E000;
			}
			[CompilerGenerated]
			private set
			{
				this.m__E000 = value;
			}
		}

		protected InternalState _E001
		{
			[CompilerGenerated]
			get
			{
				return this.m__E001;
			}
			[CompilerGenerated]
			set
			{
				this.m__E001 = value;
			}
		}

		public CommandStatus Status
		{
			[CompilerGenerated]
			get
			{
				return this.m__E002;
			}
			[CompilerGenerated]
			protected set
			{
				this.m__E002 = value;
			}
		}

		internal Item _E002
		{
			[CompilerGenerated]
			get
			{
				return _E003;
			}
			[CompilerGenerated]
			private set
			{
				_E003 = value;
			}
		}

		public bool Disposed => this._E001 == InternalState.Disposed;

		protected _E3D3(Player _E000, Item _E001)
		{
			this._E000 = _E000;
			_E002 = _E001;
		}

		~_E3D3()
		{
			Dispose(disposing: false);
		}

		public void _E000()
		{
			if (this._E001 == InternalState.Creating)
			{
				this._E001 = InternalState.Executed;
				_E1A2();
			}
		}

		public void _E001(bool _E000 = true)
		{
			if (!Disposed && this._E001 == InternalState.Executed)
			{
				this._E001 = InternalState.Confirmed;
				_E1A3(_E000);
			}
		}

		protected abstract void _E1A2();

		protected abstract void _E1A3(bool _E000);

		public void Dispose()
		{
			if (!Disposed)
			{
				this._E001 = InternalState.Disposed;
				if (Status == CommandStatus.Begin)
				{
					Status = CommandStatus.Failed;
				}
				Dispose(disposing: true);
				GC.SuppressFinalize(this);
			}
		}

		protected virtual void Dispose(bool disposing)
		{
			this._E000 = null;
			_E002 = null;
		}
	}

	internal sealed class _E3D4 : _E3D3
	{
		public _E3D4(Player _E000, Item _E001)
			: base(_E000, _E001)
		{
		}

		protected override void _E1A2()
		{
			base._E000._E003._E002(new _E337(base._E002, base.Status));
		}

		protected override void _E1A3(bool _E000)
		{
			base.Status = (_E000 ? CommandStatus.Succeed : CommandStatus.Failed);
			base._E000._E003._E002(new _E337(base._E002, base.Status));
		}
	}

	private sealed class _E3D5 : _E3D3
	{
		public _E3D5(Player _E000, Item _E001)
			: base(_E000, _E001)
		{
		}

		protected override void _E1A2()
		{
			base._E000._E003._E003(new _E338(base._E002, base.Status));
		}

		protected override void _E1A3(bool _E000)
		{
			base.Status = (_E000 ? CommandStatus.Succeed : CommandStatus.Failed);
			base._E000._E003._E003(new _E338(base._E002, base.Status));
		}
	}

	private abstract class _E3D6 : _E3D3
	{
		public readonly _E35E RealFrom;

		protected _E3D6(Player _E000, Item _E001)
			: base(_E000, _E001)
		{
			RealFrom = _E001.Parent;
		}
	}

	private sealed class _E3D7 : _E3D6
	{
		public _E3D7(Player _E000, Item _E001)
			: base(_E000, _E001)
		{
		}

		protected override void _E1A2()
		{
			RealFrom._E109(base._E002, base.Status);
		}

		protected override void _E1A3(bool _E000)
		{
			if (_E000)
			{
				bool flag = RealFrom._E105(base._E002, ((_E3D3)this)._E000._E003.ProfileId);
				base.Status = (flag ? CommandStatus.Succeed : CommandStatus.Failed);
			}
			else
			{
				base.Status = CommandStatus.Failed;
			}
			RealFrom._E109(base._E002, base.Status);
		}
	}

	private class _E3D8 : _E3D3
	{
		public readonly _E363 From;

		public readonly _E35E To;

		public _E3D8(Player _E000, Item _E001, _E35E _E002)
			: base(_E000, _E001)
		{
			From = new _E363(_E001.Parent._E000(), _E001.Parent);
			To = _E002;
		}

		protected override void _E1A2()
		{
			From.Owner._E0FA(new _E335(base._E002, From.LocationInOwner, base.Status));
			To._E108(base._E002, base.Status);
		}

		protected override void _E1A3(bool _E000)
		{
			if (_E000)
			{
				bool flag = _E42D._E000(base._E002, To, base._E000.VisitorId);
				base.Status = (flag ? CommandStatus.Succeed : CommandStatus.Failed);
			}
			else
			{
				base.Status = CommandStatus.Failed;
			}
			From.Owner._E0FA(new _E335(base._E002, From.LocationInOwner, base.Status));
			To._E108(base._E002, base.Status);
		}
	}

	protected abstract class AbstractProcess
	{
		internal enum Completion
		{
			Sync,
			Async
		}

		internal enum Confirmation
		{
			Unknown,
			Succeed,
			Failed
		}

		protected static void Execute(AbstractProcess process)
		{
			process.Execute();
		}

		protected abstract void Execute();

		protected static bool TrySkip(AbstractProcess process)
		{
			return process.TrySkip();
		}

		protected abstract bool TrySkip();

		protected abstract void CreateController();

		protected abstract void Skip(string error);

		protected abstract void SkipToNext(string error);

		protected abstract void Begin(string error = null);

		protected abstract void Complete();

		protected abstract void Complete(string error);

		protected abstract void Abort();

		protected abstract void AbortAfterCompletion();

		protected abstract void ExecuteNext();
	}

	protected sealed class Process<TController, TResult> : AbstractProcess where TController : AbstractHandsController, TResult
	{
		[CompilerGenerated]
		private sealed class _E3D9
		{
			internal Action _E000;

			internal Process<TController, TResult> _E001;

			internal void _E000()
			{
				this._E001._E005 = false;
				this._E001._E000._E059(this._E001._E002);
				this._E001.Begin();
				if (this._E001._E004 == Confirmation.Failed)
				{
					this._E001.SkipToNext(_E914._E000(13588));
				}
				else
				{
					this._E001.CreateController();
				}
			}

			internal void _E001()
			{
				this._E001._E000.DestroyController();
				if (this._E001._E000._E001 == null || !this._E001._E005)
				{
					this._E000();
				}
				else
				{
					this._E001.SkipToNext(_E914._E000(13660));
				}
			}
		}

		[CompilerGenerated]
		private sealed class _E3DA
		{
			internal _E3D4 _E000;

			internal Process<TController, TResult> _E001;

			internal void _E000()
			{
				UnityEngine.Debug.LogFormat(_E914._E000(13574), (_E001._E002 == null) ? _E914._E000(13754) : _E001._E002.ShortName, _E001._E004);
				_E001._E00B = true;
				if (this._E000 != null)
				{
					this._E000._E001();
				}
				switch (_E001._E004)
				{
				case Confirmation.Failed:
					_E001.Abort();
					break;
				case Confirmation.Succeed:
					_E001.Complete();
					_E001.ExecuteNext();
					break;
				case Confirmation.Unknown:
					if (_E001._E003 == Completion.Async)
					{
						_E001.Complete();
					}
					break;
				default:
					throw new ArgumentException(_E914._E000(13649));
				}
			}
		}

		private readonly Player m__E000;

		private readonly Func<TController> m__E001;

		private readonly Item m__E002;

		private readonly Completion m__E003;

		private Confirmation _E004;

		private bool _E005;

		private bool _E006;

		private _E8D5 _E007;

		private _E8D6<TResult> _E008;

		private TController _E009;

		private bool _E00A;

		private bool _E00B = true;

		[CompilerGenerated]
		private static _E8D5 _E00C;

		[CompilerGenerated]
		private static _E8D6<TResult> _E00D;

		internal Process(Player _E000, Func<TController> _E001, Item _E002, bool _E003 = false, Completion _E004 = Completion.Sync, Confirmation _E005 = Confirmation.Succeed, bool _E006 = true)
		{
			this._E000 = _E000;
			this._E001 = _E001;
			this._E002 = _E002;
			this._E003 = _E004;
			this._E004 = _E005;
			this._E005 = _E006;
			_E00A = _E003;
		}

		internal void _E000(_E8D5 _E000, _E8D6<TResult> _E001, bool _E002)
		{
			_E007 = _E000 ?? ((_E8D5)delegate
			{
			});
			_E008 = _E001 ?? ((_E8D6<TResult>)delegate
			{
			});
			if (this._E000._handsController != null && object.ReferenceEquals(this._E000._handsController.Item, this._E002))
			{
				Skip(_E914._E000(13671));
				return;
			}
			switch (this._E000._E000)
			{
			case EProcessStatus.None:
				this._E000._E000 = EProcessStatus.Scheduled;
				Execute();
				break;
			case EProcessStatus.Scheduled:
				if (this._E000._E001 == null || AbstractProcess.TrySkip(this._E000._E001))
				{
					this._E000._E001 = this;
				}
				else
				{
					Skip(_E914._E000(13671));
				}
				break;
			case EProcessStatus.Internal:
				if (_E002)
				{
					Skip(_E914._E000(13671));
				}
				else
				{
					Execute();
				}
				break;
			default:
				throw new ArgumentException(_E914._E000(13649));
			}
		}

		protected override void Execute()
		{
			Action action = delegate
			{
				_E005 = false;
				this._E000._E059(this._E002);
				Begin();
				if (_E004 == Confirmation.Failed)
				{
					SkipToNext(_E914._E000(13588));
				}
				else
				{
					CreateController();
				}
			};
			if (this._E000.HandsController == null)
			{
				action();
				return;
			}
			if (object.ReferenceEquals(this._E000.HandsController.Item, this._E002) && !this._E000.HandsController.Destroyed)
			{
				SkipToNext(_E914._E000(13660));
				return;
			}
			this._E000.DropCurrentController(delegate
			{
				this._E000.DestroyController();
				if (this._E000._E001 == null || !_E005)
				{
					action();
				}
				else
				{
					SkipToNext(_E914._E000(13660));
				}
			}, _E00A);
		}

		protected override void CreateController()
		{
			_E3D4 obj = ((this._E002 == null) ? null : this._E000._E05C(this._E002));
			_E009 = this._E001();
			_E00B = false;
			this._E000.SpawnController(_E009, delegate
			{
				UnityEngine.Debug.LogFormat(_E914._E000(13574), (this._E002 == null) ? _E914._E000(13754) : this._E002.ShortName, _E004);
				_E00B = true;
				if (obj != null)
				{
					obj._E001();
				}
				switch (_E004)
				{
				case Confirmation.Failed:
					Abort();
					break;
				case Confirmation.Succeed:
					Complete();
					ExecuteNext();
					break;
				case Confirmation.Unknown:
					if (this._E003 == Completion.Async)
					{
						Complete();
					}
					break;
				default:
					throw new ArgumentException(_E914._E000(13649));
				}
			});
		}

		internal void _E001(bool _E000)
		{
			if (_E004 != Confirmation.Unknown)
			{
				UnityEngine.Debug.LogWarning(_E914._E000(13636));
				return;
			}
			_E004 = (_E000 ? Confirmation.Succeed : Confirmation.Failed);
			if (_E009 == null || !_E00B)
			{
				return;
			}
			if (_E000)
			{
				if (this._E003 == Completion.Sync)
				{
					Complete();
				}
				ExecuteNext();
			}
			else if (this._E003 == Completion.Sync)
			{
				Abort();
			}
			else
			{
				AbortAfterCompletion();
			}
		}

		protected override bool TrySkip()
		{
			if (_E006 || !_E005)
			{
				return false;
			}
			Skip(_E914._E000(13660));
			return true;
		}

		protected override void Skip(string error)
		{
			Begin(error);
			Complete(error);
		}

		protected override void SkipToNext(string error)
		{
			Skip(error);
			if (_E004 == Confirmation.Unknown)
			{
				_E004 = Confirmation.Failed;
			}
			ExecuteNext();
		}

		protected override void Begin(string error = null)
		{
			_E005 = false;
			_E007(error);
		}

		protected override void Complete()
		{
			_E006 = true;
			_E008((TResult)_E009);
		}

		protected override void Complete(string error)
		{
			_E006 = true;
			_E008(new Result<TResult>
			{
				Error = error
			});
		}

		protected override void Abort()
		{
			this._E000.DestroyController();
			Complete(_E914._E000(13604));
			ExecuteNext();
		}

		protected override void AbortAfterCompletion()
		{
			this._E000.DestroyController();
			ExecuteNext();
		}

		protected override void ExecuteNext()
		{
			if (this._E000._E000 == EProcessStatus.Scheduled)
			{
				AbstractProcess abstractProcess = this._E000._E001;
				if (abstractProcess != null)
				{
					this._E000._E001 = null;
					AbstractProcess.Execute(abstractProcess);
				}
				else
				{
					this._E000._E000 = EProcessStatus.None;
				}
			}
		}

		[CompilerGenerated]
		private static void _E002(string _E000)
		{
		}

		[CompilerGenerated]
		private static void _E003(Result<TResult> _E000)
		{
		}
	}

	public enum EUpdateQueue
	{
		Update,
		FixedUpdate
	}

	[Flags]
	public enum EAnimatorMask
	{
		Thirdperson = 1,
		Arms = 2,
		Procedural = 4,
		FBBIK = 8,
		IK = 0x10
	}

	public class _E3DB<_E014> : _E45F where _E014 : Player
	{
		[CompilerGenerated]
		private sealed class _E3DC
		{
			internal _E8D5 _E000;

			internal void _E000(Result<_E4A3> _E000)
			{
				if (_E000.Succeed)
				{
					_E000.Value._E182(this._E000);
				}
				else
				{
					this._E000(_E914._E000(13729));
				}
			}
		}

		[CompilerGenerated]
		private sealed class _E3DD
		{
			internal EBodyPart _E000;

			internal _E8D5 _E001;

			internal void _E000(Result<_E4A1> _E000)
			{
				if (_E000.Succeed)
				{
					_E000.Value._E182(this._E000, _E001);
				}
				else
				{
					_E001(_E914._E000(13729));
				}
			}
		}

		protected new readonly _E014 _E000;

		public _E3DB(_E014 _E000, _E48D _E001)
			: base(_E001, ((Player)_E000)._E003, _E000.Skills)
		{
			this._E000 = _E000;
		}

		public override void _E1A4(_E28D _E000, _E8D5 _E001)
		{
			_E014 val = this._E000;
			val._E04F(_E000, delegate(Result<_E4A3> result)
			{
				if (result.Succeed)
				{
					result.Value._E182(_E001);
				}
				else
				{
					_E001(_E914._E000(13729));
				}
			});
		}

		public override void _E1A4(_E2BF _E000, EBodyPart _E001, _E8D5 _E002)
		{
			_E014 val = this._E000;
			val._E04E(_E000, delegate(Result<_E4A1> result)
			{
				if (result.Succeed)
				{
					result.Value._E182(_E001, _E002);
				}
				else
				{
					_E002(_E914._E000(13729));
				}
			});
		}
	}

	protected internal class PlayerInventoryController : _E32E
	{
		[CompilerGenerated]
		private sealed class _E3DE
		{
			internal _E8D5 _E000;

			internal PlayerInventoryController _E001;

			internal void _E000(string _E000)
			{
				_E001.Locked = false;
				this._E000(_E000);
			}
		}

		[CompilerGenerated]
		private sealed class _E3DF
		{
			internal _E8D5 _E000;

			internal void _E000(string _E000)
			{
				if (_E000 != null)
				{
					UnityEngine.Debug.LogError(_E000);
				}
				this._E000(_E000);
			}
		}

		[CompilerGenerated]
		private sealed class _E3E0
		{
			internal _E8D5 _E000;

			internal void _E000(string _E000)
			{
				if (_E000 != null)
				{
					UnityEngine.Debug.LogError(_E000);
				}
				this._E000(_E000);
			}
		}

		protected readonly Player _player;

		private new string m__E000;

		private new string m__E001;

		protected Player Player => _player;

		public override Item ItemInHands => _player.HandsController.Item;

		public override bool Locked
		{
			get
			{
				return _player._E000 != EProcessStatus.None;
			}
			protected set
			{
				_player._E000 = (value ? EProcessStatus.Internal : EProcessStatus.None);
			}
		}

		internal PlayerInventoryController(Player _E000, Profile _E001)
			: base(_E001)
		{
			_player = _E000;
		}

		protected override void SetLock(_E8D5 callback, Action<_E8D5> action)
		{
			Locked = true;
			action(delegate(string _E000)
			{
				Locked = false;
				callback(_E000);
			});
		}

		public override void _E0F4()
		{
			if (Locked)
			{
				UnityEngine.Debug.LogError(_E914._E000(13726) + this.m__E000);
			}
			this.m__E000 = Environment.StackTrace;
			Locked = true;
		}

		public override void _E0F5()
		{
			if (!Locked)
			{
				UnityEngine.Debug.LogError(_E914._E000(51825) + this.m__E001);
			}
			this.m__E001 = Environment.StackTrace;
			Locked = false;
		}

		public override void _E0F7(Item _E000, bool _E001, _E8D5 _E002)
		{
			if (_E001)
			{
				this._E001(_E000, _E002);
			}
			else
			{
				_E002();
			}
		}

		public override void _E0F6(Item _E000, _E35E _E001, bool _E002, _E8D5 _E003)
		{
			if (_E002)
			{
				this._E002(_E000, _E001, _E003);
				_player.StatisticsManager._E219(_E000);
			}
			else
			{
				_E003();
			}
		}

		public override void _E104(Item _E000, _E8D5 _E001)
		{
			Execute(new _E427(this, _E000, Player), _E001);
		}

		public new void _E000(LootItem _E000, _E35E _E001, bool _E002, _E8D5 _E003)
		{
			if (_E002)
			{
				throw new NotImplementedException();
			}
			Execute(new _E423(this, _E000, _E001), _E003);
		}

		public override void _E0D3(_E2D3 _E000)
		{
		}

		public override void _E0D4(_E2D3 _E000)
		{
		}

		private new void _E001(Item _E000, _E8D5 _E001)
		{
			_player.TryRemoveFromHands(_E000, delegate(string text)
			{
				if (text != null)
				{
					UnityEngine.Debug.LogError(text);
				}
				_E001(text);
			});
		}

		private new void _E002(Item _E000, _E35E _E001, _E8D5 _E002)
		{
			_player.TrySetInHands(_E000, _E001, delegate(string text)
			{
				if (text != null)
				{
					UnityEngine.Debug.LogError(text);
				}
				_E002(text);
			});
		}
	}

	[CompilerGenerated]
	private sealed class _E3E7 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal int _E000;

		internal object _E001;

		internal Player _E002;

		private static Func<Renderer, bool> _E003;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _E001;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _E001;
			}
		}

		public bool MoveNext()
		{
			uint num = (uint)this._E000;
			this._E000 = -1;
			switch (num)
			{
			case 0u:
				_E001 = new WaitForSeconds(2f);
				this._E000 = 1;
				return true;
			case 1u:
				_E002.m__E037 = _E002.GetComponentsInChildren<Renderer>(includeInactive: true).Where(_E000).ToArray();
				this._E000 = -1;
				break;
			}
			return false;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			this._E000 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		private static bool _E000(Renderer _E000)
		{
			return _E000.enabled;
		}
	}

	[CompilerGenerated]
	private sealed class _E3E8
	{
		internal _E4DC _E000;
	}

	[CompilerGenerated]
	private sealed class _E3E9
	{
		internal Rigidbody _E000;
	}

	[CompilerGenerated]
	private sealed class _E3EA
	{
		internal float _E000;

		internal _E3E8 _E001;

		internal _E3E9 _E002;

		internal void _E000()
		{
			_E002._E000.AddForceAtPosition(_E001._E000.Direction.normalized * this._E000 * Mathf.Sqrt(_E002._E000.mass), _E001._E000.HitPoint, ForceMode.Impulse);
			Joint component = _E002._E000.gameObject.GetComponent<Joint>();
			if (component != null && component.connectedBody != null)
			{
				component.connectedBody.AddForceAtPosition(_E001._E000.Direction.normalized * this._E000 / 3f, _E001._E000.HitPoint, ForceMode.Impulse);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _E3EB
	{
		internal GripPose.EGripType _E000;

		internal Player _E001;

		internal bool _E000(GripPose _E000)
		{
			return _E000.GripType == this._E000;
		}

		internal int _E001(GripPose _E000)
		{
			return HandPoser._E003(_E000.transform, this._E001.WeaponRoot);
		}
	}

	[CompilerGenerated]
	private sealed class _E3EC
	{
		internal string _E000;

		internal bool _E000(Item _E000)
		{
			return _E000.TemplateId == this._E000;
		}
	}

	[CompilerGenerated]
	private sealed class _E3ED
	{
		internal AbstractHandsController _E000;

		internal Action _E001;

		internal Player _E002;

		internal void _E000()
		{
			_E002._E04A(this._E000);
			if (_E001 != null)
			{
				_E001();
			}
		}
	}

	[CompilerGenerated]
	private sealed class _E3EE
	{
		internal Weapon _E000;

		internal Player _E001;

		internal FirearmController _E000()
		{
			return FirearmController._E000<FirearmController>(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E3EF
	{
		internal _E31D _E000;

		internal Player _E001;

		internal GrenadeController _E000()
		{
			return GrenadeController._E000<GrenadeController>(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E3F0
	{
		internal _E2BF _E000;

		internal Player _E001;

		internal MedsController _E000()
		{
			return MedsController._E000<MedsController>(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E3F1
	{
		internal _E28D _E000;

		internal Player _E001;

		internal FoodDrinkController _E000()
		{
			return FoodDrinkController._E000<FoodDrinkController>(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E3F2
	{
		internal _E2AC _E000;

		internal Player _E001;

		internal KnifeController _E000()
		{
			return KnifeController._E000<KnifeController>(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E3F3
	{
		internal _E31D _E000;

		internal Player _E001;

		internal QuickGrenadeThrowController _E000()
		{
			return QuickGrenadeThrowController._E000<QuickGrenadeThrowController>(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E3F4
	{
		internal _E2AC _E000;

		internal Player _E001;

		internal QuickKnifeKickController _E000()
		{
			return QuickKnifeKickController._E000<QuickKnifeKickController>(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E3F5
	{
		internal _E8D6<_E49D> _E000;

		internal void _E000()
		{
			if (this._E000 != null)
			{
				this._E000(new Result<_E49D>
				{
					Error = _E914._E000(51816)
				});
			}
		}

		internal void _E001(Result<_E49F> _E000)
		{
			_E058(_E000, this._E000);
		}

		internal void _E002(Result<_E4A0> _E000)
		{
			_E058(_E000, this._E000);
		}

		internal void _E003(Result<_E4A2> _E000)
		{
			_E058(_E000, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E3F6
	{
		internal _E8D5 _E000;

		internal Player _E001;

		internal void _E000(string _E000)
		{
			if (object.ReferenceEquals(_E001._removeFromHandsCallback, this._E000))
			{
				_E001._removeFromHandsCallback = null;
			}
			this._E000(_E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E3F7
	{
		internal _E8D5 _E000;

		internal Player _E001;

		internal void _E000(Result<_E4A2> _E000)
		{
			this._E000(_E000.Error);
		}

		internal void _E001(Result<_E49E> _E000)
		{
			if (object.ReferenceEquals(this._E001._removeFromHandsCallback, this._E000))
			{
				this._E001._removeFromHandsCallback = null;
			}
			this._E000(_E000.Error);
		}
	}

	[CompilerGenerated]
	private sealed class _E3F8
	{
		internal _E8D5 _E000;

		internal Player _E001;

		internal void _E000(string _E000)
		{
			if (object.ReferenceEquals(this._E001.m__E036, this._E000))
			{
				this._E001.m__E036 = null;
			}
			this._E000(_E000);
		}

		internal void _E001(Result<_E49D> _E000)
		{
			if (object.ReferenceEquals(this._E001.m__E036, this._E000))
			{
				this._E001.m__E036 = null;
			}
			this._E000(_E000.Error);
		}
	}

	[CompilerGenerated]
	private sealed class _E3F9
	{
		internal Player _E000;

		internal Profile _E001;

		internal PlayerInventoryController _E000()
		{
			return new SinglePlayerInventoryController(this._E000, this._E001);
		}

		internal _E494 _E001()
		{
			return _E493._E000(this._E000, this._E001.Health);
		}
	}

	[CompilerGenerated]
	private sealed class _E3FA
	{
		internal BaseSpeaker _E000;

		internal Player _E001;

		internal void _E000(EPlayerState _E000, EPlayerState _E001)
		{
			if (_E000 == EPlayerState.Run)
			{
				this._E001.ProceduralWeaponAnimation.Mask &= ~EProceduralAnimationMask.Walking;
			}
			else if (_E001 == EPlayerState.Run)
			{
				this._E001.ProceduralWeaponAnimation.Mask |= EProceduralAnimationMask.Walking;
			}
			if (_E001 == EPlayerState.ProneMove)
			{
				this._E001.ProceduralWeaponAnimation.Mask &= ~EProceduralAnimationMask.DrawDown;
			}
			else if (_E000 == EPlayerState.ProneMove)
			{
				this._E001.ProceduralWeaponAnimation.Mask |= EProceduralAnimationMask.DrawDown;
			}
		}

		internal void _E001(EBodyPart _E000, float _E001, float _E002)
		{
			ETagStatus healthStatus = this._E001.HealthStatus;
			if (this._E001.HealthController.IsAlive)
			{
				this._E000._E001(healthStatus, healthStatus == ETagStatus.BadlyInjured || healthStatus == ETagStatus.Dying);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _E3FB
	{
		internal Collider[] _E000;

		internal int _E001;

		internal Player _E002;

		internal void _E000()
		{
			Collider[] array = this._E000;
			foreach (Collider collider in array)
			{
				if (!collider.isTrigger)
				{
					collider.enabled = false;
					collider.gameObject.layer = _E001;
				}
			}
			AssetPoolObject._E000(_E002._handsController.ControllerGameObject);
			_E002.HandPosers[1]._E002(EFTHardSettings.Instance.RIGHT_HAND_QTS, 5f);
		}
	}

	[CompilerGenerated]
	private sealed class _E3FC
	{
		internal LootableContainer _E000;

		internal Player _E001;

		internal void _E000()
		{
			this._E000._E0BF(EInteractionType.Close);
			if (_E001.MovementContext.LevelOnApproachStart > 0f)
			{
				_E001.MovementContext._E013(_E001.MovementContext.LevelOnApproachStart, _E001: false, 1f);
				_E001.MovementContext.LevelOnApproachStart = -1f;
			}
		}
	}

	public const string LAYER_NAME_PLAYER = "Player";

	public Action<float> OnPoseChangedEvent;

	public Action<float> OnSpeedChangedEvent;

	protected _E4EB CharacterController;

	private bool m__E000;

	private WorldInteractiveObject m__E001;

	private float m__E002;

	private float m__E003;

	private bool m__E004;

	public _E4BB Pedometer;

	protected float _mouseSensitivityModifier;

	protected Dictionary<EMouseSensitivityModifier, float> _mouseSensitivityModifiers = new Dictionary<EMouseSensitivityModifier, float>();

	private Vector2 m__E005 = _E37F.STAND_POSE_ROTATION_PITCH_RANGE;

	private Vector2 m__E006 = _E37F.STAND_POSE_ROTATION_PITCH_RANGE;

	public float TrunkRotationLimit = EFTHardSettings.Instance.HANDS_TO_BODY_MAX_ANGLE;

	public Vector2 RotationYawLimit = new Vector2(-360f, 360f);

	public Action OnTimeBeingWatched;

	private float m__E007 = 0.5f;

	private float m__E008 = 1f;

	private bool m__E009;

	public float LeanLock;

	private float m__E00A;

	private bool m__E00B;

	private float m__E00C;

	protected float _prevHeight;

	public float HeightSmoothTime = 0.066f;

	private float m__E00D;

	private float m__E00E;

	private float m__E00F;

	private WeaponPrefab.EWeaponLength m__E010;

	private float m__E011;

	private float m__E012 = 0.6f;

	protected float RibcageScaleCurrent = 1f;

	public float RibcageScaleCurrentTarget = 1f;

	private float m__E013 = 1f;

	private Quaternion m__E014 = Quaternion.identity;

	private PlayerBody m__E015;

	public Transform[] _elbowBends;

	private Vector3 m__E016;

	private FirearmsEffects m__E017;

	private FirearmsEffects m__E018;

	protected FullBodyBipedIK _fbbik;

	public GrounderFBBIK Grounder;

	protected HitReaction HitReaction;

	private TrigonometricIK[] m__E019;

	private TwistRelax[] m__E01A;

	public HandPoser[] HandPosers;

	private Transform m__E01B;

	private readonly float m__E01C = 0.1f;

	public Vector3 _lMarkerRawPosition;

	public Vector3 _lElbowRawPosition;

	public Vector3 _rElbowRawPosition;

	private Quaternion m__E01D;

	public Transform _lMarker;

	public Transform _rMarker;

	public Transform _defaultlMarker;

	public Transform GripPoseTransform;

	public SkinnedMeshRenderer FpHandsMesh;

	private Quaternion m__E01E;

	private Vector3 m__E01F;

	protected float CurrentAuthorityWeight;

	public ValueBlender LayerWeight = new ValueBlender
	{
		Speed = 4f
	};

	public readonly BetterValueBlender ThirdIkWeight = new BetterValueBlender
	{
		Speed = 3f
	};

	public bool GripAutoAdjust;

	private Transform m__E020;

	public readonly ValueBlender AuthorityBlender = new ValueBlender
	{
		Speed = 4f,
		Target = 0f
	};

	public readonly ValueBlender GrounderBlender = new ValueBlender
	{
		Speed = 4f,
		Target = 0f
	};

	private bool m__E021;

	private ObjectInHandsAnimator m__E022;

	private GameObject m__E023;

	protected bool _isDeadAlready;

	private float m__E024;

	public static int GripCullDistance = 20;

	public static int IkCullDistance = 40;

	private SurfaceSet m__E025;

	private SoundBank m__E026;

	private SoundBank m__E027;

	private AudioClip m__E028;

	private Dictionary<BaseBallistic.ESurfaceSound, SurfaceSet> m__E029;

	private BaseSpeaker m__E02A;

	private Coroutine m__E02B;

	private Coroutine m__E02C;

	private Coroutine m__E02D;

	private LayerMask m__E02E;

	private Coroutine m__E02F;

	private float m__E030;

	private float m__E031;

	private float m__E032;

	private float m__E033 = 0.6f;

	private RaycastHit m__E034;

	private float m__E035;

	protected _E8D5 _removeFromHandsCallback;

	private _E8D5 m__E036;

	public PlayerOverlapManager POM;

	public readonly _E5C5 GlassesChangedEvent = new _E5C5();

	private Renderer[] m__E037 = new Renderer[0];

	private Camera m__E038;

	private GUIStyle m__E039 = new GUIStyle();

	public _E45F.EDamageType LastDamageType;

	protected Profile _profile;

	protected _E53A _statisticsManager;

	public _E4E6 Physical;

	public EUpdateQueue UpdateQueue = EUpdateQueue.FixedUpdate;

	protected _E494 _healthController;

	protected BodyPartCollider[] _hitColliders;

	protected PlayerInventoryController _inventoryController;

	protected AbstractHandsController _handsController;

	protected _E549 _questController;

	public Transform Tracking;

	private float m__E03A;

	protected bool _manuallyUpdated;

	protected Transform _playerLookRaycastTransform;

	private bool m__E03B;

	public Animator[] _animators;

	public Transform _animatedTransform;

	[_E5AD(typeof(EAnimatorMask))]
	public EAnimatorMask EnabledAnimators = EAnimatorMask.Thirdperson | EAnimatorMask.Arms | EAnimatorMask.Procedural | EAnimatorMask.FBBIK | EAnimatorMask.IK;

	public PlayerBones PlayerBones;

	protected Action<LootableContainer, Action> _openAction;

	private Action<_E4DC, EBodyPart> m__E03C;

	private Action m__E03D;

	private Action<_E49D> m__E03E;

	private Action<InteractableObject> m__E03F;

	private Action<Player> m__E040;

	private Action<string, int> m__E041;

	private Action<Vector3, float> m__E042;

	[CompilerGenerated]
	private _E4FB m__E043;

	[CompilerGenerated]
	private ProceduralWeaponAnimation m__E044;

	[CompilerGenerated]
	private GameObject m__E045;

	[CompilerGenerated]
	private Transform m__E046;

	[CompilerGenerated]
	private EProcessStatus m__E047;

	[CompilerGenerated]
	private AbstractProcess m__E048;

	[CompilerGenerated]
	private Slot m__E049;

	[CompilerGenerated]
	private InteractableObject m__E04A;

	[CompilerGenerated]
	private GenericEventTranslator m__E04B;

	[CompilerGenerated]
	private int m__E04C;

	[CompilerGenerated]
	private _E100[] m__E04D;

	[CompilerGenerated]
	private _E103 m__E04E;

	[CompilerGenerated]
	private static Action m__E04F;

	int _E495.OwnerId => PlayerId;

	protected Animator Animator => _animators[0];

	public _E4FB MovementContext
	{
		[CompilerGenerated]
		get
		{
			return this.m__E043;
		}
		[CompilerGenerated]
		protected set
		{
			this.m__E043 = value;
		}
	}

	public EPlayerPose Pose => (!IsInPronePose) ? ((MovementContext.SmoothedPoseLevel < 0.11f) ? EPlayerPose.Duck : EPlayerPose.Stand) : EPlayerPose.Prone;

	public float PoseLevel => MovementContext.PoseLevel;

	public float Speed => MovementContext.CharacterMovementSpeed;

	public Vector2 Rotation
	{
		get
		{
			return MovementContext.Rotation;
		}
		protected set
		{
			MovementContext.Rotation = value;
		}
	}

	public float Yaw => MovementContext.Yaw;

	public bool IsInPronePose => MovementContext.IsInPronePose;

	public float Pitch => MovementContext.Pitch;

	public Vector3 Velocity => MovementContext.Velocity;

	public Vector2 RotationPitchLimit
	{
		get
		{
			return this.m__E005;
		}
		set
		{
			this.m__E006 = value;
		}
	}

	public MovementState CurrentState => MovementContext.CurrentState;

	public Vector3 Position
	{
		get
		{
			return base.transform.position;
		}
		private set
		{
			base.transform.position = value;
		}
	}

	public bool IsSprintEnabled => MovementContext.IsSprintEnabled;

	public float MovementIdlingTime => Time.time - this.m__E00C;

	public bool OnScreen => this.m__E015.BodySkins[EBodyModelPart.Feet].SkinnedMeshRenderer.isVisible || this.m__E015.BodySkins[EBodyModelPart.Body].SkinnedMeshRenderer.isVisible;

	public bool CloseEnough => _E6C3._E00A(base.transform.position) < 15f;

	protected float HandsToBodyAngle => MovementContext.HandsToBodyAngle;

	public ProceduralWeaponAnimation ProceduralWeaponAnimation
	{
		[CompilerGenerated]
		get
		{
			return this.m__E044;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E044 = value;
		}
	}

	public GameObject CameraContainer
	{
		[CompilerGenerated]
		get
		{
			return this.m__E045;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E045 = value;
		}
	}

	public ObjectInHandsAnimator HandsAnimator
	{
		get
		{
			return this.m__E022;
		}
		set
		{
			this.m__E022 = value;
		}
	}

	public virtual EPointOfView PointOfView
	{
		get
		{
			return this.m__E015.PointOfView;
		}
		set
		{
			if (this.m__E015.PointOfView != value)
			{
				this.m__E015.PointOfView = value;
				_E029((int)GameSettings.Instance.Shared.StatedFieldOfView);
				_E02B();
				if (value == EPointOfView.ThirdPerson)
				{
					PlayerBones.Ribcage.localScale = new Vector3(1f, 1f, 1f);
				}
				PlayerCameraController component = GetComponent<PlayerCameraController>();
				if (component != null)
				{
					component._E005();
				}
				this.m__E015._E002(this.m__E015.PointOfView);
				ProceduralWeaponAnimation.PointOfView = value;
				Animator.SetBool(_E914._E000(12834), value == EPointOfView.ThirdPerson);
				Animator.SetLayerWeight(1, (value == EPointOfView.ThirdPerson) ? 1 : 0);
				BaseSpeaker componentInChildren = GetComponentInChildren<BaseSpeaker>();
				if ((bool)componentInChildren)
				{
					componentInChildren.Pov = value;
				}
			}
		}
	}

	public Transform WeaponRoot
	{
		[CompilerGenerated]
		get
		{
			return this.m__E046;
		}
		[CompilerGenerated]
		set
		{
			this.m__E046 = value;
		}
	}

	public Quaternion HandsRotation => this.m__E014 * Quaternion.Euler(MovementContext.Pitch, MovementContext.Yaw, 0f);

	public ETagStatus HealthStatus
	{
		get
		{
			float num = HealthController.SummaryHealth._E000();
			HealthController._E1B1(out var num2, out var num3, 0.15f);
			if (num3 > 0 || num2 > 2 || num < 0.166f)
			{
				return ETagStatus.Dying;
			}
			if (num2 > 1 || num < 0.5f)
			{
				return ETagStatus.BadlyInjured;
			}
			if (num < 0.9f)
			{
				return ETagStatus.Injured;
			}
			return ETagStatus.Healthy;
		}
	}

	public ETagStatus Fraction => (Profile.Info.Side == EPlayerSide.Bear) ? ETagStatus.Bear : ((Profile.Info.Side != EPlayerSide.Usec) ? ETagStatus.Scav : ETagStatus.Usec);

	private EProcessStatus _E000
	{
		[CompilerGenerated]
		get
		{
			return this.m__E047;
		}
		[CompilerGenerated]
		set
		{
			this.m__E047 = value;
		}
	}

	private AbstractProcess _E001
	{
		[CompilerGenerated]
		get
		{
			return this.m__E048;
		}
		[CompilerGenerated]
		set
		{
			this.m__E048 = value;
		}
	}

	private Slot _E002
	{
		[CompilerGenerated]
		get
		{
			return this.m__E049;
		}
		[CompilerGenerated]
		set
		{
			this.m__E049 = value;
		}
	}

	protected string VisitorId => this._E003.ProfileId;

	public static NetworkHash128 NetworkTypeId => NetworkHash128.Parse(_E914._E000(12429));

	public InteractableObject InteractableObject
	{
		[CompilerGenerated]
		get
		{
			return this.m__E04A;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E04A = value;
		}
	}

	public GenericEventTranslator EventTranslator
	{
		[CompilerGenerated]
		get
		{
			return this.m__E04B;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E04B = value;
		}
	}

	public bool HasGlasses => this._E003.Inventory.Equipment._E000(EquipmentSlot.HeadGear).ContainedItem is _E321;

	public int PlayerId
	{
		[CompilerGenerated]
		get
		{
			return this.m__E04C;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E04C = value;
		}
	}

	public string ProfileId => _profile.Id;

	public Profile Profile => _profile;

	public _E53A StatisticsManager => _statisticsManager;

	public _E51A Skills => _profile.Skills;

	public Weapon Weapon => ((_E49F)_handsController).Item;

	public Player GetPlayer => this;

	public _E100[] MainParts
	{
		[CompilerGenerated]
		get
		{
			return this.m__E04D;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E04D = value;
		}
	}

	public _E49D HandsController => _handsController;

	protected virtual AbstractHandsController Controller
	{
		get
		{
			return _handsController;
		}
		set
		{
			_handsController = value;
			bool flag = _handsController is BaseGrenadeController;
			bool flag2 = _handsController is BaseKnifeController;
			MovementContext.PlayerAnimator._E018(flag ? 1 : (flag2 ? 2 : 0));
			this.m__E021 = flag || flag2;
			if (this.m__E021)
			{
				_E02F(MovementContext.CurrentState.Name, MovementContext.CurrentState.Name);
			}
		}
	}

	public float WeightRelative => (float)this._E003.Inventory.TotalWeight / Physical.MaxWeight;

	public EPlayerState CurrentStateName => MovementContext.CurrentState.Name;

	internal PlayerInventoryController _E003 => _inventoryController;

	public int Id => PlayerId;

	public bool IsAI => false;

	public EPlayerSide Side => _profile.Info.Side;

	public Transform Transform => base.transform;

	public _E494 HealthController => _healthController;

	public virtual float Fighting
	{
		get
		{
			return this.m__E03A;
		}
		set
		{
			this.m__E03A = value;
		}
	}

	public _E103 BotsGroup
	{
		[CompilerGenerated]
		get
		{
			return this.m__E04E;
		}
		[CompilerGenerated]
		set
		{
			this.m__E04E = value;
		}
	}

	public event Action<_E4DC, EBodyPart> _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E03C = (Action<_E4DC, EBodyPart>)Delegate.Combine(this.m__E03C, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E03C = (Action<_E4DC, EBodyPart>)Delegate.Remove(this.m__E03C, value);
		}
	}

	public event Action _E001
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E03D = (Action)Delegate.Combine(this.m__E03D, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E03D = (Action)Delegate.Remove(this.m__E03D, value);
		}
	}

	public event Action<_E49D> _E002
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E03E = (Action<_E49D>)Delegate.Combine(this.m__E03E, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E03E = (Action<_E49D>)Delegate.Remove(this.m__E03E, value);
		}
	}

	public event Action<InteractableObject> _E003
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E03F = (Action<InteractableObject>)Delegate.Combine(this.m__E03F, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E03F = (Action<InteractableObject>)Delegate.Remove(this.m__E03F, value);
		}
	}

	public event Action<Player> _E004
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E040 = (Action<Player>)Delegate.Combine(this.m__E040, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E040 = (Action<Player>)Delegate.Remove(this.m__E040, value);
		}
	}

	public event Action<string, int> _E005
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E041 = (Action<string, int>)Delegate.Combine(this.m__E041, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E041 = (Action<string, int>)Delegate.Remove(this.m__E041, value);
		}
	}

	public event Action<Vector3, float> _E013
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E042 = (Action<Vector3, float>)Delegate.Combine(this.m__E042, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E042 = (Action<Vector3, float>)Delegate.Remove(this.m__E042, value);
		}
	}

	public _E35E _E000(_E364 _E000)
	{
		return _E049<GameWorld>.Instance._E016(_E000);
	}

	public _E359 _E001(string _E000)
	{
		return _E049<GameWorld>.Instance._E019(_E000);
	}

	public Item _E002(string _E000)
	{
		return _E049<GameWorld>.Instance._E017(_E000);
	}

	public static LootItem _E003(string _E000, Vector3 _E001)
	{
		LootItem lootItem = GameWorld._E010(_E000, _E001);
		if (lootItem == null)
		{
			UnityEngine.Debug.LogError(_E914._E000(15622) + _E000);
		}
		return lootItem;
	}

	public _E401 _E004(_E36A _E000)
	{
		_E35E obj = this._E000(_E000.To);
		Item item = _E002(_E000.ItemId);
		if (item == null)
		{
			return null;
		}
		return new _E401(_E001(_E000.VisitorId), item, obj);
	}

	public _E415 _E005(_E36B _E000)
	{
		_E359 obj = _E001(_E000.VisitorId);
		Item item = _E002(_E000.ItemId);
		if (item == null)
		{
			return null;
		}
		return new _E415(obj, item);
	}

	public _E40F _E006(_E36D _E000)
	{
		_E35E obj = this._E000(_E000.From);
		_E35E obj2 = this._E000(_E000.To);
		Item item = _E002(_E000.ItemId);
		_E359 obj3 = _E001(_E000.VisitorId);
		if (item == null || !item.Parent.Equals(obj))
		{
			return null;
		}
		return new _E40F(obj3, item, obj2);
	}

	public _E40D _E007(_E36E _E000)
	{
		_E2D3 obj = (_E2D3)_E002(_E000.ItemId);
		_E359 obj2 = _E001(_E000.VisitorId);
		if (obj == null)
		{
			return null;
		}
		return new _E40D(obj2, obj, this._E003.Inventory.Equipment, this._E003);
	}

	public _E41B _E008(_E36F _E000)
	{
		_E35E obj = this._E000(_E000.From);
		_E35E obj2 = this._E000(_E000.To);
		Item item = _E002(_E000.ItemId);
		_E359 obj3 = _E001(_E000.VisitorId);
		if (item == null || !item.Parent.Equals(obj))
		{
			return null;
		}
		return new _E41B(obj3, item, obj2, _E000.Count, this._E003);
	}

	public _E40A _E009(_E370 _E000)
	{
		Item item = _E002(_E000.ItemId);
		Item item2 = _E002(_E000.Item1Id);
		_E359 obj = _E001(_E000.VisitorId);
		if (item == null || item2 == null)
		{
			return null;
		}
		return new _E40A(obj, item, item2);
	}

	public _E428 _E00A(_E371 _E000)
	{
		Item item = _E002(_E000.ItemId);
		if (item == null)
		{
			return null;
		}
		Item item2 = _E002(_E000.Item1Id);
		if (item2 == null)
		{
			return null;
		}
		return new _E428(_E001(_E000.VisitorId), item, item2, _E000.Count);
	}

	public _E420 _E00B(_E372 _E000)
	{
		_E35E obj = this._E000(_E000.To);
		Item item = _E002(_E000.ItemId);
		_E35E obj2 = this._E000(_E000.To1);
		Item item2 = _E002(_E000.Item1Id);
		if (item == null || item2 == null)
		{
			return null;
		}
		return new _E420(_E001(_E000.VisitorId), item, obj, item2, obj2);
	}

	public _E423 _E00C(_E373 _E000)
	{
		_E35E obj = this._E000(_E000.To);
		LootItem lootItem = _E003(_E000.ItemId, PlayerBones.Ribcage.transform.position);
		if (lootItem == null)
		{
			return null;
		}
		return new _E423(_E001(_E000.VisitorId), lootItem, obj);
	}

	public _E425 _E00D(_E374 _E000)
	{
		Item item = _E002(_E000.ItemId);
		_E359 obj = _E001(_E000.VisitorId);
		if (item == null)
		{
			return null;
		}
		return new _E427(obj, item, this);
	}

	public _E403 _E00E(_E375 _E000)
	{
		Item item = _E002(_E000.ItemId);
		Item item2 = _E002(_E000.TargetItemId);
		_E359 obj = _E001(_E000.VisitorId);
		if (item == null || item2 == null)
		{
			return null;
		}
		return new _E403(obj, item, item2);
	}

	public _E405 _E00F(_E377 _E000)
	{
		return new _E405(_E001(_E000.VisitorId), (_E2B9)_E002(_E000.MapItemId), _E000.MapMarker);
	}

	public _E407 _E010(_E378 _E000)
	{
		return new _E407(_E001(_E000.VisitorId), (_E2B9)_E002(_E000.MapItemId), _E000.X, _E000.Y, _E000.MapMarker);
	}

	public _E406 _E011(_E379 _E000)
	{
		return new _E406(_E001(_E000.VisitorId), (_E2B9)_E002(_E000.MapItemId), _E000.X, _E000.Y);
	}

	public _E412 _E012(_E37A _E000)
	{
		return new _E412(_E001(_E000.VisitorId), Profile.Notes, _E000.Note);
	}

	public _E413 _E013(_E37B _E000)
	{
		return new _E413(_E001(_E000.VisitorId), Profile.Notes, _E000.index, _E000.Note);
	}

	public _E414 _E014(_E37C _E000)
	{
		return new _E414(_E001(_E000.VisitorId), Profile.Notes, _E000.index);
	}

	public _E408 _E015(_E36C _E000)
	{
		Item item = _E002(_E000.ItemId);
		if (item == null)
		{
			LootItem lootItem = GameWorld._E010(_E000.ItemId, PlayerBones.Ribcage.transform.position);
			if (lootItem != null && lootItem.ItemOwner != null)
			{
				item = lootItem.ItemOwner.RootItem;
			}
		}
		if (item == null)
		{
			return null;
		}
		return new _E408(_E001(_E000.VisitorId), _E000.Type, _E000.Id, Profile, item);
	}

	public _E400 _E016(_E369 _E000)
	{
		if (_E000 is _E36A)
		{
			return _E004((_E36A)_E000);
		}
		if (_E000 is _E36B)
		{
			return _E005((_E36B)_E000);
		}
		if (_E000 is _E36D)
		{
			return _E006((_E36D)_E000);
		}
		if (_E000 is _E36E)
		{
			return _E007((_E36E)_E000);
		}
		if (_E000 is _E36F)
		{
			return _E008((_E36F)_E000);
		}
		if (_E000 is _E370)
		{
			return _E009((_E370)_E000);
		}
		if (_E000 is _E371)
		{
			return _E00A((_E371)_E000);
		}
		if (_E000 is _E372)
		{
			return _E00B((_E372)_E000);
		}
		if (_E000 is _E373)
		{
			return _E00C((_E373)_E000);
		}
		if (_E000 is _E374)
		{
			return _E00D((_E374)_E000);
		}
		if (_E000 is _E375)
		{
			return _E00E((_E375)_E000);
		}
		if (_E000 is _E377)
		{
			return _E00F((_E377)_E000);
		}
		if (_E000 is _E378)
		{
			return _E010((_E378)_E000);
		}
		if (_E000 is _E379)
		{
			return _E011((_E379)_E000);
		}
		if (_E000 is _E37A)
		{
			return _E012((_E37A)_E000);
		}
		if (_E000 is _E37B)
		{
			return _E013((_E37B)_E000);
		}
		if (_E000 is _E37C)
		{
			return _E014((_E37C)_E000);
		}
		if (_E000 is _E36C)
		{
			return _E015((_E36C)_E000);
		}
		throw new _E37D(_E914._E000(15825) + _E000.GetType());
	}

	public void _E017(EMouseSensitivityModifier _E000, float _E001)
	{
		_mouseSensitivityModifiers[_E000] = _E001;
		_E019();
	}

	public void _E018(EMouseSensitivityModifier _E000)
	{
		_mouseSensitivityModifiers.Remove(_E000);
		_E019();
	}

	private void _E019()
	{
		_mouseSensitivityModifier = 0f;
		foreach (float value in _mouseSensitivityModifiers.Values)
		{
			float num = value;
			_mouseSensitivityModifier += num;
		}
	}

	public float _E01A()
	{
		if (HandsController != null && HandsController.IsAiming)
		{
			return (!(HandsController.AimingSensitivity > float.Epsilon)) ? GameSettings.Instance.Shared.StatedMouseSensitivityAimingValue : HandsController.AimingSensitivity;
		}
		return GameSettings.Instance.Shared.StatedMouseSensitivityValue * (1f + _mouseSensitivityModifier);
	}

	public float _E01B()
	{
		return 1f;
	}

	private void _E01C()
	{
		CreateMovementContext();
		this.m__E008 = MovementContext.PoseLevel;
		this.m__E007 = MovementContext.CharacterMovementSpeed;
	}

	protected virtual void CreateMovementContext()
	{
		LayerMask mOVEMENT_MASK = EFTHardSettings.Instance.MOVEMENT_MASK;
		MovementContext = _E4FB._E00C(this, Animator, CharacterController, mOVEMENT_MASK);
	}

	internal void _E01D(float _E000)
	{
		LeanLock = _E000;
		CurrentState._E200(LeanLock);
	}

	public void _E01E(Vector2 _E000, float _E001)
	{
		float num = Mathf.Abs(_E000.x);
		if (num <= 1f && num > 0f)
		{
			_E000.x *= 0.1f;
			CurrentState._E200(MovementContext.Tilt + _E000.x);
			LeanLock = MovementContext.Tilt;
		}
		else
		{
			float num2 = (float)Math.Sign(_E000.x) * 5f;
			CurrentState._E200((!(Math.Abs(num2) < float.Epsilon)) ? num2 : LeanLock);
		}
		if (Mathf.Abs(_E000.y) > float.Epsilon)
		{
			this.m__E00A += _E000.y * 0.033f;
			if (Math.Abs(this.m__E00A) > EFTHardSettings.Instance.DELTA_LEVEL)
			{
				_E10D((float)Math.Sign(this.m__E00A) * EFTHardSettings.Instance.DELTA_LEVEL);
				this.m__E00A = 0f;
			}
		}
		_E01F((int)_E001);
	}

	public void _E01F(int _E000)
	{
		CurrentState._E1FE(_E000);
	}

	internal void _E020()
	{
		UnityEngine.Debug.Log(_E914._E000(15803) + !this.m__E00B);
		this.m__E00B = !this.m__E00B;
	}

	internal void _E021()
	{
	}

	public virtual void _E10C(Vector2 _E000)
	{
		CurrentState._E1FA(_E000);
		if (_E000.sqrMagnitude > float.Epsilon)
		{
			this.m__E00C = Time.time;
		}
	}

	public virtual void _E10D(float _E000)
	{
		CurrentState._E20D(_E000);
		this.m__E008 = PoseLevel;
		if (OnPoseChangedEvent != null)
		{
			OnPoseChangedEvent(MovementContext.PoseLevel);
		}
		if (_E000 != 0f)
		{
			this.m__E00C = Time.time;
		}
	}

	internal virtual void _E10E()
	{
		float num2;
		if (Math.Abs(this.m__E008 - PoseLevel) < float.Epsilon)
		{
			float num;
			if (PoseLevel >= 0.5f)
			{
				Vector2 pOSE_RANGE = _E37F.POSE_RANGE;
				num = pOSE_RANGE.x;
			}
			else
			{
				Vector2 pOSE_RANGE2 = _E37F.POSE_RANGE;
				num = pOSE_RANGE2.y;
			}
			num2 = num;
		}
		else
		{
			num2 = this.m__E008;
		}
		if (IsInPronePose)
		{
			num2 = PoseLevel;
		}
		if (OnPoseChangedEvent != null && MovementContext._E206(num2 - PoseLevel))
		{
			OnPoseChangedEvent(num2);
		}
		CurrentState._E20D(num2 - PoseLevel);
	}

	public virtual void _E10F(float _E000)
	{
		CurrentState._E003(_E000);
		if (OnSpeedChangedEvent != null)
		{
			OnSpeedChangedEvent(MovementContext.ClampedSpeed);
		}
	}

	public virtual void _E110(float _E000, ESpeedLimit _E001)
	{
		if (MovementContext != null)
		{
			MovementContext._E006(_E000, _E001);
		}
	}

	public virtual void _E111(ESpeedLimit _E000)
	{
		MovementContext._E008(_E000);
	}

	internal void _E022(bool _E000, bool _E001 = false)
	{
		if (this.m__E009)
		{
			this.m__E009 = false;
		}
		else if (MovementContext.ClampedSpeed > 0f && _E000)
		{
			this.m__E007 = MovementContext.CharacterMovementSpeed;
			_E10F(0f - MovementContext.CharacterMovementSpeed);
		}
		else if (!_E001 || !_E000)
		{
			_E10F(this.m__E007 - MovementContext.CharacterMovementSpeed);
		}
	}

	public virtual void _E112(Vector2 _E000)
	{
		if (_E000._E005() || _E000._E003())
		{
			UnityEngine.Debug.LogErrorFormat(_E914._E000(15805), _E000);
			return;
		}
		CurrentState._E209(_E000);
		if (_E000.sqrMagnitude > float.Epsilon)
		{
			this.m__E00C = Time.time;
		}
	}

	public virtual void _E113(float _E000, float _E001)
	{
		this.m__E002 = Mathf.Clamp(this.m__E002 - _E000, -20f, 15f);
		this.m__E003 = Mathf.Clamp(this.m__E003 + _E001, -20f, 5f);
		if (Math.Abs(_E000) > float.Epsilon && Math.Abs(_E001) > float.Epsilon)
		{
			this.m__E004 = true;
		}
		if (!this.m__E004)
		{
			if (Mathf.Abs(this.m__E002) > 0.01f)
			{
				this.m__E002 = Mathf.Lerp(this.m__E002, 0f, Time.deltaTime * 10f);
			}
			else
			{
				this.m__E002 = 0f;
			}
			if (Mathf.Abs(this.m__E003) > 0.01f)
			{
				this.m__E003 = Mathf.Lerp(this.m__E003, 0f, Time.deltaTime * 10f);
			}
			else
			{
				this.m__E003 = 0f;
			}
		}
		ProceduralWeaponAnimation.HandsContainer.CameraRotation.Zero.y = this.m__E002;
		ProceduralWeaponAnimation.HandsContainer.CameraRotation.Zero.x = this.m__E003;
	}

	public void _E023()
	{
		this.m__E004 = false;
	}

	public virtual void _E114()
	{
		CurrentState._E1FB();
		if (OnPoseChangedEvent != null)
		{
			OnPoseChangedEvent(PoseLevel);
		}
	}

	public virtual void _E115(bool _E000)
	{
		CurrentState._E1FC(_E000);
		if (OnPoseChangedEvent != null && !IsInPronePose)
		{
			OnPoseChangedEvent(PoseLevel);
		}
	}

	public void _E024()
	{
		bool flag = !Physical.Sprinting.On && !Physical.O2.On;
		CurrentState._E1FC(flag, _E001: true);
		if (OnPoseChangedEvent != null && !IsInPronePose)
		{
			OnPoseChangedEvent(PoseLevel);
		}
	}

	protected void MovementUpdate(float deltaTime)
	{
		MovementContext._E205(deltaTime);
	}

	public void _E025(float _E000)
	{
		float num = ((!IsInPronePose) ? (base.transform.position.y - _prevHeight) : 0f);
		float num2 = Mathf.SmoothDamp(_animatedTransform.localPosition.y - num, 0f, ref this.m__E00D, this.m__E00E, 1000000f, _E000);
		_animatedTransform.localPosition = new Vector3(_animatedTransform.localPosition.x, num2, _animatedTransform.localPosition.z);
		this.m__E00E = Mathf.Lerp(this.m__E00E, (!(Mathf.Abs(num2) > this.m__E00F)) ? HeightSmoothTime : (HeightSmoothTime * 0.3f), _E000);
		this.m__E00F = Mathf.Abs(num2);
	}

	private void _E026(EPlayerState _E000)
	{
		if (_E000 != EPlayerState.None && _E000 == CurrentState.Name)
		{
		}
	}

	public void Reset(_E4BF playerFrame)
	{
		Position = playerFrame.Position;
		MovementContext.Rotation = playerFrame.Rotation;
		_E026(playerFrame.StateInfo.StateName);
		CurrentState.Reset(playerFrame.StateInfo);
	}

	public _E4BF _E027()
	{
		_E4BF obj = new _E4BF();
		obj.LocalVelocity = MovementContext.Velocity;
		obj.Position = Position;
		obj.Rotation = MovementContext.Rotation;
		obj.PoseLevel = PoseLevel;
		obj.Speed = MovementContext.CharacterMovementSpeed;
		obj.StateInfo = CurrentState._E20F();
		return obj;
	}

	public virtual void _E116()
	{
		CurrentState._E20E();
		if (OnPoseChangedEvent != null)
		{
			OnPoseChangedEvent((!IsInPronePose) ? PoseLevel : (-0.322f));
		}
	}

	internal virtual void _E117(bool _E000 = false)
	{
		NightVisionDevice nightVisionDevice = this.m__E015.Dresses[EquipmentSlot.HeadGear] as NightVisionDevice;
		if (nightVisionDevice != null && !nightVisionDevice.Busy)
		{
			nightVisionDevice._E001(_E000);
			MovementContext._E034(_E000: true, nightVisionDevice._E000());
		}
	}

	internal virtual void _E118(WorldInteractiveObject _E000, EInteractionType _E001)
	{
		if (_E001 == EInteractionType.None)
		{
			if (_E000.DoorState == WorldInteractiveObject.EDoorState.Shut)
			{
				_E001 = EInteractionType.Open;
			}
			else if (_E000.DoorState == WorldInteractiveObject.EDoorState.Open)
			{
				_E001 = EInteractionType.Close;
			}
			else if (_E000.DoorState == WorldInteractiveObject.EDoorState.Locked)
			{
				_E001 = EInteractionType.Unlock;
			}
			else
			{
				UnityEngine.Debug.LogErrorFormat(_E914._E000(15754), _E000.DoorState);
			}
		}
		UnityEngine.Debug.LogFormat(_E914._E000(12899), _E001);
		CurrentState._E1F9(_E000, _E001);
		_E069();
	}

	public void _E028(bool _E000)
	{
	}

	public virtual void _E119(float _E000)
	{
		if (PointOfView == EPointOfView.FirstPerson && PlayerBones.Ribcage.localScale.z != 1f)
		{
			PlayerBones.Ribcage.localScale = new Vector3(1f, 1f, 1f);
		}
		float num = _E6C3._E00A(base.transform.position);
		if ((OnScreen && num <= EFTHardSettings.Instance.CULL_GROUNDER) || PointOfView == EPointOfView.FirstPerson)
		{
			_E025(_E000);
			_E034(num);
			this.m__E016 = Grounder.solver.pelvis.IKOffset;
			MouseLook();
			float b = ((PointOfView != EPointOfView.FirstPerson) ? _animators[0].GetFloat(_E4FF.WEAPON_ROOT_3RD) : 0f);
			CurrentAuthorityWeight = Mathf.Max(AuthorityBlender.Value, b);
			if (PointOfView == EPointOfView.ThirdPerson)
			{
				float t = _animators[0].GetFloat(_E4FF.RIGHT_HAND_WEIGHT);
				float t2 = _animators[0].GetFloat(_E4FF.LEFT_HAND_WEIGHT);
				if (_rMarker != null && PlayerBones.IK_Target_Right_Hand != null)
				{
					_rMarker.position = Vector3.Lerp(_rMarker.position, PlayerBones.IK_Target_Right_Hand.position, t);
					_rMarker.rotation = Quaternion.Lerp(_rMarker.rotation, PlayerBones.IK_Target_Right_Hand.rotation, t);
				}
				if (_lMarker != null && PlayerBones.IK_Target_Spine != null)
				{
					_lMarker.position = Vector3.Lerp(_lMarker.position, PlayerBones.IK_Target_Spine.position, t2);
					_lMarker.rotation = Quaternion.Lerp(_lMarker.rotation, PlayerBones.IK_Target_Spine.rotation, t2);
				}
			}
			if ((EnabledAnimators & EAnimatorMask.IK) != 0)
			{
				_E038(num);
				_E035(num);
				_E03A(CurrentAuthorityWeight);
			}
		}
		_prevHeight = base.transform.position.y;
		if (HandsController != null)
		{
			HandsController._E151(_E000);
		}
	}

	protected virtual void LateUpdate()
	{
		if (!_manuallyUpdated)
		{
			return;
		}
		_manuallyUpdated = false;
		if (HealthController == null || !HealthController.IsAlive)
		{
			return;
		}
		_E119(Time.deltaTime);
		PlayerBones._E000(ProceduralWeaponAnimation.CustomEffector._poseTime.Value);
		if (PointOfView != EPointOfView.ThirdPerson)
		{
			RibcageScaleCurrent = ((!(Mathf.Abs(RibcageScaleCurrent - RibcageScaleCurrentTarget) > 0.0033f)) ? RibcageScaleCurrentTarget : Mathf.Lerp(RibcageScaleCurrent, RibcageScaleCurrentTarget, Time.deltaTime));
			if (RibcageScaleCurrent != PlayerBones.Ribcage.localScale.z)
			{
				PlayerBones.Ribcage.localScale = new Vector3(1f, 1f, RibcageScaleCurrent);
			}
		}
	}

	public void _E029(int _E000)
	{
		float num = Mathf.InverseLerp(50f, 75f, _E000);
		this.m__E013 = Mathf.Lerp(1f, 0.65f, num);
		ProceduralWeaponAnimation._E010(this.m__E013, num);
	}

	public void _E02A()
	{
		RibcageScaleCurrentTarget = 1f;
	}

	public void _E02B()
	{
		RibcageScaleCurrentTarget = this.m__E013;
	}

	public void _E02C(Weapon _E000, Vector3 _E001)
	{
		Fighting = 10f;
		if (_E049<_E209>.Instantiated && _E049<_E209>.Instance != null)
		{
			_E049<_E209>.Instance._E000(GetPlayer, Position, 280f, SoundType.danger);
		}
		if (PointOfView != EPointOfView.FirstPerson)
		{
			this.m__E011 = Time.time + this.m__E012;
			_fbbik.solver.Quick = false;
			float num = Mathf.Sqrt(_E000.Weight) * _E000.RecoilForceBack / 700f;
			_E001 *= num;
			HitReaction.HitPoint[] recoil = HitReaction.Recoil;
			foreach (HitReaction.HitPoint hitPoint in recoil)
			{
				hitPoint.Hit(_E001, WeaponRoot.transform.position);
			}
		}
	}

	public IEnumerator _E02D(Action _E000)
	{
		yield return new WaitForEndOfFrame();
		_E000();
	}

	public virtual void _E11A(_E4DC _E000, EBodyPart _E001)
	{
		Fighting = 35f;
		if (PointOfView == EPointOfView.ThirdPerson)
		{
			this.m__E011 = Time.time + this.m__E012;
			_fbbik.solver.Quick = false;
			HitReaction.Hit(_E000.HitCollider, _E000.Direction.normalized, _E000.HitPoint);
		}
		this.m__E015._E00E(_E049<Effects>.Instance.gameObject.GetComponent<EffectsCommutator>(), _E000);
		if (!HealthController.IsAlive && _E000.HittedBallisticCollider != null)
		{
			Rigidbody component = _E000.HittedBallisticCollider.GetComponent<Rigidbody>();
			if ((bool)component)
			{
				float num = ((!(this.m__E024 + 0.1f > Time.time)) ? EFTHardSettings.Instance.HIT_FORCE : (EFTHardSettings.Instance.HIT_FORCE / 3f));
				this.m__E024 = Time.time;
				Action action = delegate
				{
					component.AddForceAtPosition(_E000.Direction.normalized * num * Mathf.Sqrt(component.mass), _E000.HitPoint, ForceMode.Impulse);
					Joint component2 = component.gameObject.GetComponent<Joint>();
					if (component2 != null && component2.connectedBody != null)
					{
						component2.connectedBody.AddForceAtPosition(_E000.Direction.normalized * num / 3f, _E000.HitPoint, ForceMode.Impulse);
					}
				};
				StartCoroutine(_E02D(action));
			}
		}
		if (_isDeadAlready)
		{
			return;
		}
		Player player = _E000.Player;
		if (!(player == null))
		{
			UnityEngine.Debug.Log(_E914._E000(12846) + player.Profile.Info.Nickname);
			List<_E476> list = HealthController._E1B7();
			float num2 = Vector3.Distance(player.transform.position, base.transform.position);
			if (_E000.Weapon != null)
			{
				player.Skills.WeaponShotAction._E000(_E000.Weapon, 1f);
			}
			player.StatisticsManager._E21C(_E000, HealthController.SummaryHealth.MaxValue, list, num2);
			if (!HealthController.IsAlive)
			{
				player.StatisticsManager._E21B(Profile.Info.Side, Profile.Info.Level, _E001, _E000);
				_isDeadAlready = true;
			}
		}
	}

	private void _E02E(EPointOfView _E000)
	{
		MovementContext._E000 += _E02F;
		this.m__E015._E005(this._E003);
		this.m__E015._E004(null);
		this.m__E019 = WeaponRoot.parent.GetComponentsInChildren<TrigonometricIK>();
		this.m__E019[0].enabled = false;
		this.m__E019[1].enabled = false;
		this.m__E01A = WeaponRoot.parent.GetComponentsInChildren<TwistRelax>();
		HandPosers = WeaponRoot.parent.GetComponentsInChildren<HandPoser>();
		if (PlayerBones.IK_Target_Spine != null)
		{
			HandPosers[0]._E006(PlayerBones.IK_Target_Spine);
		}
		base.transform.parent = base.transform;
		base.transform.localRotation = Quaternion.identity;
		_E031();
		this.m__E014 = WeaponRoot.parent.rotation;
		PointOfView = _E000;
		ProceduralWeaponAnimation.PointOfView = _E000;
		_fbbik.enabled = false;
		_fbbik.solver.Quick = true;
		_E6C3.FoVUpdateAction = (Action<int>)Delegate.Combine(_E6C3.FoVUpdateAction, new Action<int>(OnFovUpdatedEvent));
		OnFovUpdatedEvent((int)GameSettings.Instance.Shared.StatedFieldOfView);
	}

	private void _E02F(EPlayerState _E000, EPlayerState _E001)
	{
		if (!this.m__E021 || HandsAnimator == null)
		{
			return;
		}
		if (PointOfView == EPointOfView.FirstPerson)
		{
			HandsAnimator.SetPlayerState(ObjectInHandsAnimator.PlayerState.None);
			return;
		}
		switch (_E001)
		{
		case EPlayerState.Jump:
			HandsAnimator.SetPlayerState(ObjectInHandsAnimator.PlayerState.Jump);
			break;
		case EPlayerState.ProneIdle:
		case EPlayerState.ProneMove:
		case EPlayerState.Transit2Prone:
			HandsAnimator.SetPlayerState(ObjectInHandsAnimator.PlayerState.Prone);
			break;
		case EPlayerState.Sprint:
			HandsAnimator.SetPlayerState(ObjectInHandsAnimator.PlayerState.Sprint);
			break;
		default:
			HandsAnimator.SetPlayerState(ObjectInHandsAnimator.PlayerState.Idle);
			break;
		}
	}

	protected virtual void OnFovUpdatedEvent(int fov)
	{
		if (HealthController.IsAlive)
		{
			_E029(fov);
			_E02B();
		}
	}

	public void _E030()
	{
		HandPosers[0]._E002(EFTHardSettings.Instance.LEFT_HAND_QTS, 2f);
	}

	protected void MouseLook()
	{
		Quaternion handsRotation = HandsRotation;
		WeaponRoot.parent.rotation = handsRotation;
	}

	private void _E031()
	{
		CameraContainer = base.transform._E013(_E914._E000(12815)).gameObject;
		ProceduralWeaponAnimation = WeaponRoot.parent.GetComponent<ProceduralWeaponAnimation>();
		ProceduralWeaponAnimation.HealthController = HealthController;
		ProceduralWeaponAnimation.CameraContainer = CameraContainer;
		ProceduralWeaponAnimation.Walk.Speed = MovementContext.CharacterMovementSpeed;
		ProceduralWeaponAnimation.Breath.Physical = Physical;
		_E11C(null);
	}

	public void _E032(GripPose.EGripType _E000 = GripPose.EGripType.Common)
	{
		HandPosers[0].weight = 0f;
		GripPose gripPose = (from gripPose2 in WeaponRoot.GetComponentsInChildren<GripPose>()
			where gripPose2.GripType == _E000
			orderby HandPoser._E003(gripPose2.transform, WeaponRoot) descending
			select gripPose2).FirstOrDefault();
		if (gripPose == null)
		{
			GripPoseTransform = null;
			HandPosers[0]._E00B();
		}
		else
		{
			GripPoseTransform = gripPose.transform;
			HandPosers[0]._E004(gripPose.transform);
		}
	}

	private void _E033()
	{
		_E5BB._E01B<MeshRenderer>(WeaponRoot.gameObject, LayerMask.NameToLayer(_E914._E000(3604)));
		PlayerBones._E002();
		_E032();
		_defaultlMarker = (_lMarker = WeaponRoot.Find(_E914._E000(13055)));
		this.m__E01B = WeaponRoot._E013(_E914._E000(12996));
		_elbowBends = new Transform[2];
		_elbowBends[0] = WeaponRoot.Find(_E914._E000(12991));
		_elbowBends[1] = WeaponRoot.Find(_E914._E000(12928));
		_rMarker = WeaponRoot._E013(_E914._E000(13160));
		this.m__E019[1].solver.target = _rMarker;
	}

	public void _E034(float _E000)
	{
		if ((EnabledAnimators & EAnimatorMask.FBBIK) == 0)
		{
			return;
		}
		Grounder.solver.lowerPelvisWeight = GrounderBlender.Value;
		if (PointOfView == EPointOfView.ThirdPerson)
		{
			_fbbik.solver.iterations = (int)Mathf.Clamp(15f / _E000, 0f, 2f);
			if (!_fbbik.solver.Quick && Time.time > this.m__E011)
			{
				_fbbik.solver.Quick = true;
			}
		}
		else
		{
			_fbbik.solver.iterations = 1;
		}
		_fbbik.solver.Update();
	}

	private void _E035(float _E000)
	{
		this.m__E019[0].solver.Update();
		if (_E000 > (float)IkCullDistance)
		{
			return;
		}
		this.m__E019[1].solver.Update();
		if (!(_E000 > (float)GripCullDistance))
		{
			TwistRelax[] array = this.m__E01A;
			foreach (TwistRelax twistRelax in array)
			{
				twistRelax._E000();
			}
			HandPosers[0]._E008(0f);
		}
	}

	protected void IkPreProcess()
	{
		if (!(_lMarker == null))
		{
			_lMarkerRawPosition = _lMarker.position;
			this.m__E01D = _lMarker.rotation;
			if (_elbowBends != null && _elbowBends.Length > 0)
			{
				_lElbowRawPosition = _elbowBends[0].position;
				_rElbowRawPosition = _elbowBends[1].position;
			}
		}
	}

	public void _E036(string _E000, string _E001)
	{
		Item item = this._E003.Inventory._E004().FirstOrDefault((Item item2) => item2.TemplateId == _E000);
		if (item == null)
		{
			UnityEngine.Debug.LogFormat(_E914._E000(13149), _E000);
			return;
		}
		this.m__E023 = _E049<_E4E2>.Instance._E00E(item);
		Transform transform = this.m__E023.transform._E013(_E914._E000(13105));
		Transform transform2 = this.m__E019[0].solver.bone3.transform._E013(_E001);
		this.m__E023.transform.parent = transform2;
		this.m__E023.transform.localRotation = Quaternion.identity;
		this.m__E023.transform.localPosition = Vector3.zero;
		if (transform != null)
		{
			Quaternion quaternion = Quaternion.Inverse(transform.rotation) * transform2.rotation;
			this.m__E023.transform.localRotation *= quaternion;
			Vector3 vector = transform2.position - transform.position;
			this.m__E023.transform.position += vector;
		}
		else
		{
			UnityEngine.Debug.LogError(string.Concat(_E914._E000(13115), this.m__E023, _E914._E000(13103), _E000));
		}
		AudioClip audioClip = GUISounds._E004(item.ItemSound, EInventorySoundType.pickup);
		if (audioClip != null)
		{
			_E049<BetterAudio>.Instance._E00B(base.transform.position, audioClip, 0f, BetterAudio.AudioSourceGroupType.Collisions, 30);
		}
	}

	public void _E037()
	{
		if (!(this.m__E023 == null))
		{
			AssetPoolObject._E001(this.m__E023);
			this.m__E023 = null;
		}
	}

	private void _E038(float _E000)
	{
		if (_lMarker == null)
		{
			return;
		}
		if (_elbowBends != null && _elbowBends.Length > 0)
		{
			_elbowBends[0].position = _lElbowRawPosition;
			_elbowBends[1].position = _rElbowRawPosition;
		}
		if (HandsAnimator != null)
		{
			float layerWeight = HandsAnimator.GetLayerWeight(HandsAnimator.LACTIONS_LAYER_INDEX);
			if (layerWeight > 0f)
			{
				_lMarker.position = Vector3.Lerp(_lMarker.position, _lMarkerRawPosition, layerWeight);
				_lMarker.rotation = Quaternion.Slerp(_lMarker.rotation, this.m__E01D, layerWeight);
			}
		}
		if (GripPoseTransform != null && _E000 < (float)GripCullDistance)
		{
			float value = Vector3.Distance(_defaultlMarker.position, this.m__E01B.position);
			float num = Mathf.InverseLerp(this.m__E01C, 0f, value);
			HandPosers[0].weight = num;
			this.m__E01F = Vector3.Lerp(_lMarker.position, GripPoseTransform.position, num);
			this.m__E01E = Quaternion.Lerp(_lMarker.rotation, GripPoseTransform.rotation, num);
		}
		else
		{
			this.m__E01F = _lMarker.position;
			this.m__E01E = _lMarker.rotation;
			HandPosers[0].weight = 0f;
		}
		if (ThirdIkWeight.Value > 0f && PlayerBones.Current_IK_Target != null)
		{
			this.m__E01F = Vector3.Lerp(this.m__E01F, PlayerBones.Current_IK_Target.transform.position, ThirdIkWeight.Value);
			this.m__E01E = Quaternion.Slerp(this.m__E01E, PlayerBones.Current_IK_Target.transform.rotation, ThirdIkWeight.Value);
			if (_E000 < (float)GripCullDistance)
			{
				if (GripAutoAdjust)
				{
					float value2 = Vector3.Distance(PlayerBones.Current_IK_Target.transform.position, this.m__E01F);
					HandPosers[0].weight = Mathf.InverseLerp(this.m__E01C, 0f, value2);
				}
				else
				{
					HandPosers[0].weight = Mathf.Max(ThirdIkWeight.Value, HandPosers[0].weight);
				}
			}
		}
		this.m__E019[0].solver.SetIKPosition(this.m__E01F);
		this.m__E019[0].solver.SetIKRotation(this.m__E01E);
	}

	protected RuntimeAnimatorController CreateAnimatorController(WeaponPrefab.EWeaponLength weaponLength)
	{
		ResourceKey resourceKey = null;
		switch (weaponLength)
		{
		case WeaponPrefab.EWeaponLength.None:
			resourceKey = _E12F.PLAYER_DEFAULT_ANIMATOR_CONTROLLER;
			break;
		case WeaponPrefab.EWeaponLength.Default:
			resourceKey = _E12F.PLAYER_DEFAULT_ANIMATOR_CONTROLLER_OVERRIDED;
			break;
		case WeaponPrefab.EWeaponLength.Long:
			resourceKey = _E12F.PLAYER_LONG_WEAPON_ANIMATOR_CONTROLLER_OVERRIDED;
			break;
		}
		return _E049<global::_E024>.Instance._E002<RuntimeAnimatorController>(resourceKey);
	}

	private void _E039(WeaponPrefab.EWeaponLength _E000)
	{
		if (_animators[0].runtimeAnimatorController == null)
		{
			RuntimeAnimatorController runtimeAnimatorController = CreateAnimatorController(WeaponPrefab.EWeaponLength.None);
			_animators[0].runtimeAnimatorController = runtimeAnimatorController;
		}
		if (this.m__E010 != _E000)
		{
			this.m__E010 = _E000;
			RuntimeAnimatorController runtimeAnimatorController2 = CreateAnimatorController(this.m__E010);
			_animators[0].runtimeAnimatorController = runtimeAnimatorController2;
		}
	}

	protected virtual bool UpdateGrenadeAnimatorDuePoV()
	{
		return PointOfView == EPointOfView.ThirdPerson;
	}

	private void _E03A(float _E000)
	{
		if (_elbowBends != null && _elbowBends.Length >= 2 && !(_elbowBends[0] == null) && PlayerBones.BendGoals.Length >= 2)
		{
			Vector3 vector = Vector3.Lerp(_elbowBends[0].position, PlayerBones.BendGoals[0].position, Mathf.Max(_animators[0].GetFloat(_E4FF.ELBOW_LEFT_WEIGHT), _E000));
			this.m__E019[0].solver.SetBendGoalPosition(vector + this.m__E016, 1f);
			vector = Vector3.Lerp(_elbowBends[1].position, PlayerBones.BendGoals[1].position, Mathf.Max(_animators[0].GetFloat(_E4FF.ELBOW_RIGHT_WEIGHT), _E000));
			this.m__E019[1].solver.SetBendGoalPosition(vector + this.m__E016, 1f);
		}
	}

	public void _E03B()
	{
		if (ProceduralWeaponAnimation != null)
		{
			ProceduralWeaponAnimation.Pose = ((!MovementContext.IsInPronePose) ? ((MovementContext.PoseLevel < 0.11f) ? 1 : 2) : 0);
		}
	}

	private void _E03C()
	{
		this.m__E02E = LayerMask.GetMask(_E914._E000(4812), _E914._E000(4788));
		this.m__E029 = new Dictionary<BaseBallistic.ESurfaceSound, SurfaceSet>();
		Sounds sounds = _E049<global::_E024>.Instance._E003<Sounds>(_E914._E000(2861));
		this.m__E026 = sounds.Gear;
		this.m__E027 = sounds.GearFast;
		this.m__E028 = sounds.TinnitusSound;
		SurfaceSet[] sets = sounds.Sets;
		foreach (SurfaceSet surfaceSet in sets)
		{
			if (!this.m__E029.ContainsKey(surfaceSet.Surface))
			{
				this.m__E029.Add(surfaceSet.Surface, surfaceSet);
			}
			else
			{
				UnityEngine.Debug.LogError(string.Concat(surfaceSet.Surface, _E914._E000(13081)));
			}
		}
		this.m__E025 = this.m__E029[BaseBallistic.ESurfaceSound.Concrete];
		this.m__E02B = StartCoroutine(_E03E());
		MovementContext._E000 += _E03D;
		_healthController._E014 += _E047;
		_healthController._E019 += delegate
		{
			_E65E.Instance._E003(PlayerId, (_healthController.LastDamageType != _E45F.EDamageType.Shoot) ? EPhraseTrigger.OnAgony : EPhraseTrigger.OnDeath, HealthStatus, 0f);
			Coroutine[] array = new Coroutine[3] { this.m__E02D, this.m__E02C, this.m__E02B };
			foreach (Coroutine coroutine in array)
			{
				if (coroutine != null)
				{
					StopCoroutine(coroutine);
				}
			}
		};
		this.m__E03C = (Action<_E4DC, EBodyPart>)Delegate.Combine(this.m__E03C, (Action<_E4DC, EBodyPart>)delegate(_E4DC _E000, EBodyPart _E001)
		{
			_E11E(EPhraseTrigger.OnBeingHurt, 0f);
			if (!(_E000.Player == null) && UnityEngine.Random.Range(0, 100) <= 70)
			{
				if (!HealthController.IsAlive)
				{
					_E65E.Instance._E003(_E000.Player.PlayerId, EPhraseTrigger.OnEnemyDown, HealthStatus | Fraction, 0f);
				}
				if (UnityEngine.Random.Range(0, 100) > 30)
				{
					BaseSpeaker baseSpeaker = _E65E.Instance._E002(_E000.Player.PlayerId);
					if (Vector3.Distance(baseSpeaker.transform.position, base.transform.position) > 10f)
					{
						_E65E.Instance._E003(_E000.Player.PlayerId, EPhraseTrigger.OnEnemyShot, HealthStatus | Fraction, 0f);
					}
				}
			}
		});
	}

	private void _E03D(EPlayerState _E000, EPlayerState _E001)
	{
		switch (_E000)
		{
		case EPlayerState.Idle:
			if (this.m__E02B != null)
			{
				StopCoroutine(this.m__E02B);
			}
			break;
		case EPlayerState.Run:
			if (this.m__E02C != null)
			{
				StopCoroutine(this.m__E02C);
			}
			break;
		case EPlayerState.Sprint:
			if (this.m__E02D != null)
			{
				StopCoroutine(this.m__E02D);
			}
			if (_E001 == EPlayerState.Transition || _E001 == EPlayerState.Idle)
			{
				_E049<BetterAudio>.Instance._E00C(base.transform.position, this.m__E025.StopSoundBank, _E6C3._E00A(base.transform.position), 1f, -1f, EnvironmentManager.EnvironmentType.Outdoor, _E006: true);
			}
			break;
		case EPlayerState.Jump:
			_E049<BetterAudio>.Instance._E00C(base.transform.position, this.m__E025.LandingSoundBank, _E6C3._E00A(base.transform.position), 1f, -1f, EnvironmentManager.EnvironmentType.Outdoor, _E006: true);
			break;
		case EPlayerState.FallDown:
			_E049<BetterAudio>.Instance._E00C(base.transform.position, this.m__E025.LandingSoundBank, _E6C3._E00A(base.transform.position), 1f, -1f, EnvironmentManager.EnvironmentType.Outdoor, _E006: true);
			break;
		}
		switch (_E001)
		{
		case EPlayerState.Idle:
			this.m__E02B = StartCoroutine(_E03E());
			break;
		case EPlayerState.Run:
			this.m__E02C = StartCoroutine(_E03F());
			break;
		case EPlayerState.Sprint:
			this.m__E02D = StartCoroutine(_E046());
			break;
		case EPlayerState.Jump:
			_E049<BetterAudio>.Instance._E00C(base.transform.position, this.m__E025.JumpSoundBank, 1f, 1f, -1f, EnvironmentManager.EnvironmentType.Outdoor, _E006: true);
			_E045();
			break;
		case EPlayerState.ProneIdle:
		case EPlayerState.ProneMove:
			switch (_E000)
			{
			case EPlayerState.Idle:
				_E045();
				break;
			case EPlayerState.Run:
			case EPlayerState.Sprint:
				_E049<BetterAudio>.Instance._E00C(base.transform.position, this.m__E025.ProneDropSoundBank, 1f, 1f, -1f, EnvironmentManager.EnvironmentType.Outdoor, _E006: true);
				_E045();
				break;
			}
			break;
		}
	}

	private IEnumerator _E03E()
	{
		while (CurrentState.Name == EPlayerState.Idle && HealthController.IsAlive)
		{
			float num = Math.Abs(HandsToBodyAngle);
			if (num > EFTHardSettings.Instance.TURN_ANGLE)
			{
				_E044(num);
				yield return new WaitForSeconds(EFTHardSettings.Instance.TURN_SOUND_DELAY);
			}
			yield return null;
		}
	}

	private IEnumerator _E03F()
	{
		while (CurrentState.Name == EPlayerState.Run)
		{
			float num = Mathf.Sign(Animator.GetFloat(_E914._E000(51809)));
			if (this.m__E030 != num)
			{
				this.m__E030 = num;
				float num2 = Time.time - this.m__E031;
				if (num2 > 0.2f && MovementContext.IsGrounded)
				{
					_E048();
					if (num2 < 1.2f)
					{
						ProceduralWeaponAnimation.Walk.StepFrequency = 0.5f / Mathf.Clamp(num2, 0.9f - MovementContext.ClampedSpeed / 2f, 1.2f);
					}
					_E040();
					this.m__E031 = Time.time;
				}
			}
			yield return null;
		}
	}

	public void _E040()
	{
		SoundBank soundBank = ((Pose != EPlayerPose.Duck) ? this.m__E025.RunSoundBank : this.m__E025.DuckSoundBank);
		Vector3 position = base.transform.position;
		float clampedSpeed = MovementContext.ClampedSpeed;
		_E049<BetterAudio>.Instance._E00C(position, soundBank, _E6C3._E00A(position), 1f, clampedSpeed, EnvironmentManager.EnvironmentType.Outdoor, _E006: true);
		float num = ((Pose != EPlayerPose.Duck) ? Mathf.Clamp(MovementContext.ClampedSpeed * 0.75f * Mathf.Sqrt(MovementContext.PoseLevel), 0.1f, 0.5f) : Mathf.Clamp(MovementContext.ClampedSpeed, 0f, 0.3f));
		if (num > 0f && PointOfView == EPointOfView.FirstPerson)
		{
			StartCoroutine(_E042(num));
		}
	}

	public void _E041(SoundBank _E000)
	{
		if (_E000 != null)
		{
			_E049<BetterAudio>.Instance._E00C(base.transform.position, _E000, _E6C3._E00A(base.transform.position), 1f, -1f, EnvironmentManager.EnvironmentType.Outdoor, _E006: true);
		}
	}

	private IEnumerator _E042(float _E000 = 1f)
	{
		yield return new WaitForSeconds(EFTHardSettings.Instance.GEAR_SOUND_DELAY);
		_E043(_E000);
	}

	private void _E043(float _E000 = 1f)
	{
		_E049<BetterAudio>.Instance._E00C(base.transform.position, this.m__E026, _E6C3._E00A(base.transform.position), _E000, -1f);
	}

	private void _E044(float _E000 = 55f)
	{
		if (Time.time - this.m__E032 >= this.m__E033)
		{
			float num = (Mathf.InverseLerp(55f, 90f, _E000) + 1f) / 2f;
			_E049<BetterAudio>.Instance._E00C(base.transform.position, this.m__E025.TurnSoundBank, _E6C3._E00A(base.transform.position), num, -1f, EnvironmentManager.EnvironmentType.Outdoor, _E006: true);
			this.m__E032 = Time.time;
			_E043(Mathf.Clamp(MovementContext.PoseLevel, 0.1f, num));
		}
	}

	private void _E045()
	{
		_E049<BetterAudio>.Instance._E00C(base.transform.position, this.m__E027, _E6C3._E00A(base.transform.position), 1f, -1f);
	}

	private IEnumerator _E046()
	{
		while (CurrentState.Name == EPlayerState.Sprint)
		{
			float num = Mathf.Sign(Animator.GetFloat(_E914._E000(51809)));
			if (this.m__E030 != num)
			{
				this.m__E030 = num;
				float num2 = Time.time - this.m__E031;
				if (num2 > 0.2f && MovementContext.IsGrounded)
				{
					_E048();
					Vector3 position = base.transform.position;
					ProceduralWeaponAnimation.Walk.StepFrequency = 0.5f / Mathf.Clamp(num2, 0.83f - MovementContext.ClampedSpeed / 2f, 1.2f);
					_E049<BetterAudio>.Instance._E00C(position, this.m__E025.SprintSoundBank, _E6C3._E00A(position), 1f, -1f, EnvironmentManager.EnvironmentType.Outdoor, _E006: true);
					_E045();
					this.m__E031 = Time.time;
					if (!Physical.Sprinting._E000())
					{
						_E11E(EPhraseTrigger.OnBreath, 0f);
					}
				}
			}
			yield return null;
		}
	}

	private void _E047(EBodyPart _E000, float _E001, _E45F.EDamageType _E002, List<_E476> _E003)
	{
	}

	private void _E048()
	{
		if (PointOfView == EPointOfView.ThirdPerson)
		{
			if (_E6C3._E00A(base.transform.position) > 30f || !(Time.time > this.m__E035))
			{
				return;
			}
			this.m__E035 = Time.time + 2f;
		}
		Ray ray = new Ray(base.transform.position + Vector3.up / 2f, -base.transform.up);
		if (!Physics.Raycast(ray, out this.m__E034, 1f, this.m__E02E))
		{
			return;
		}
		BaseBallistic component = this.m__E034.collider.GetComponent<BaseBallistic>();
		if (component != null)
		{
			BaseBallistic.ESurfaceSound key = component._E086(this.m__E034.point);
			this.m__E025 = this.m__E029[key];
			return;
		}
		MeshCollider component2 = this.m__E034.collider.GetComponent<MeshCollider>();
		if (!(component2 == null) && !(component2.material == null))
		{
			if (component2.material.name.Contains(_E914._E000(13306)))
			{
				this.m__E025 = this.m__E029[BaseBallistic.ESurfaceSound.Concrete];
			}
			if (component2.material.name.Contains(_E914._E000(13281)))
			{
				this.m__E025 = this.m__E029[BaseBallistic.ESurfaceSound.Metal];
			}
			if (component2.material.name.Contains(_E914._E000(13291)))
			{
				this.m__E025 = this.m__E029[BaseBallistic.ESurfaceSound.Wood];
			}
			if (component2.material.name.Contains(_E914._E000(13294)))
			{
				this.m__E025 = this.m__E029[BaseBallistic.ESurfaceSound.Soil];
			}
			if (component2.material.name.Contains(_E914._E000(13265)))
			{
				this.m__E025 = this.m__E029[BaseBallistic.ESurfaceSound.Grass];
			}
		}
	}

	internal void _E049()
	{
		if (this.m__E03D != null)
		{
			this.m__E03D();
		}
	}

	private void _E04A(_E49D _E000)
	{
		if (this.m__E03E != null)
		{
			this.m__E03E(_E000);
		}
	}

	protected void SpawnController(AbstractHandsController controller, Action callback = null)
	{
		Controller = controller;
		controller._E12C(1f, delegate
		{
			_E04A(controller);
			if (callback != null)
			{
				callback();
			}
		});
	}

	protected void DestroyController()
	{
		AbstractHandsController controller = Controller;
		Controller = null;
		controller._E12E();
		UnityEngine.Object.DestroyImmediate(controller);
	}

	protected virtual void DropCurrentController(Action callback, bool fastDrop)
	{
		Controller._E12D(1f, callback, fastDrop);
	}

	public void _E04B(_E8D6<_E49E> _E000)
	{
		Proceed(withNetwork: true, _E000);
	}

	public void _E04C(Weapon _E000, _E8D6<_E49F> _E001)
	{
		Proceed(_E000, _E001);
	}

	public void _E04D(_E31D _E000, _E8D6<_E4A0> _E001)
	{
		Proceed(_E000, _E001);
	}

	public void _E04E(_E2BF _E000, _E8D6<_E4A1> _E001)
	{
		Proceed(_E000, _E001);
	}

	public void _E04F(_E28D _E000, _E8D6<_E4A3> _E001)
	{
		Proceed(_E000, _E001);
	}

	public void _E050(_E2AC _E000, _E8D6<_E4A2> _E001)
	{
		Proceed(_E000, _E001);
	}

	public void _E051(_E31D _E000, _E8D6<_E4A5> _E001)
	{
		Proceed(_E000, _E001);
	}

	public void _E052(_E2AC _E000, _E8D6<_E4A6> _E001)
	{
		Proceed(_E000, _E001);
	}

	public void _E053(Item _E000, _E8D6<_E49D> _E001)
	{
		TryProceed(_E000, _E001);
	}

	public void _E054(EBoundItem _E000, _E8D6<_E49D> _E001)
	{
		TryProceed(this._E003.Inventory.FastAccess._E000(_E000), _E001);
	}

	public void _E055(EquipmentSlot _E000, _E8D6<_E49D> _E001)
	{
		TryProceed(this._E003.Inventory.Equipment._E000(_E000).ContainedItem, _E001);
	}

	internal bool _E056(EquipmentSlot _E000)
	{
		return this._E003.Inventory.Equipment._E000(_E000).ContainedItem != null;
	}

	internal bool _E057(EBoundItem _E000)
	{
		return this._E003.Inventory.FastAccess._E000(_E000) != null;
	}

	public virtual void _E11B(_E355 _E000, _E8D5 _E001)
	{
		_E001();
	}

	protected virtual void Proceed(bool withNetwork, _E8D6<_E49E> callback, bool scheduled = true)
	{
		Func<EmptyHandsController> func = () => EmptyHandsController._E000<EmptyHandsController>(this);
		Process<EmptyHandsController, _E49E> process = new Process<EmptyHandsController, _E49E>(this, func, null);
		process._E000(null, callback, scheduled);
	}

	protected virtual void Proceed(Weapon weapon, _E8D6<_E49F> callback, bool scheduled = true)
	{
		Func<FirearmController> func = () => FirearmController._E000<FirearmController>(this, weapon);
		Process<FirearmController, _E49F> process = new Process<FirearmController, _E49F>(this, func, weapon);
		process._E000(null, callback, scheduled);
	}

	protected virtual void Proceed(_E31D throwWeap, _E8D6<_E4A0> callback, bool scheduled = true)
	{
		Func<GrenadeController> func = () => GrenadeController._E000<GrenadeController>(this, throwWeap);
		Process<GrenadeController, _E4A0> process = new Process<GrenadeController, _E4A0>(this, func, throwWeap);
		process._E000(null, callback, scheduled);
	}

	protected virtual void Proceed(_E2BF meds, _E8D6<_E4A1> callback, bool scheduled = true)
	{
		Func<MedsController> func = () => MedsController._E000<MedsController>(this, meds);
		Process<MedsController, _E4A1> process = new Process<MedsController, _E4A1>(this, func, meds);
		process._E000(null, callback, scheduled);
	}

	protected virtual void Proceed(_E28D foodDrink, _E8D6<_E4A3> callback, bool scheduled = true)
	{
		Func<FoodDrinkController> func = () => FoodDrinkController._E000<FoodDrinkController>(this, foodDrink);
		Process<FoodDrinkController, _E4A3> process = new Process<FoodDrinkController, _E4A3>(this, func, foodDrink);
		process._E000(null, callback, scheduled);
	}

	protected virtual void Proceed(_E2AC knife, _E8D6<_E4A2> callback, bool scheduled = true)
	{
		Func<KnifeController> func = () => KnifeController._E000<KnifeController>(this, knife);
		Process<KnifeController, _E4A2> process = new Process<KnifeController, _E4A2>(this, func, knife, _E003: true);
		process._E000(null, callback, scheduled);
	}

	protected virtual void Proceed(_E31D throwWeap, _E8D6<_E4A5> callback, bool scheduled = true)
	{
		Func<QuickGrenadeThrowController> func = () => QuickGrenadeThrowController._E000<QuickGrenadeThrowController>(this, throwWeap);
		Process<QuickGrenadeThrowController, _E4A5> process = new Process<QuickGrenadeThrowController, _E4A5>(this, func, throwWeap, _E003: true, AbstractProcess.Completion.Sync, AbstractProcess.Confirmation.Succeed, _E006: false);
		process._E000(null, callback, scheduled);
	}

	protected virtual void Proceed(_E2AC knife, _E8D6<_E4A6> callback, bool scheduled = true)
	{
		Func<QuickKnifeKickController> func = () => QuickKnifeKickController._E000<QuickKnifeKickController>(this, knife);
		Process<QuickKnifeKickController, _E4A6> process = new Process<QuickKnifeKickController, _E4A6>(this, func, knife, _E003: true, AbstractProcess.Completion.Sync, AbstractProcess.Confirmation.Succeed, _E006: false);
		process._E000(null, callback, scheduled);
	}

	protected void TryProceed(Item item, _E8D6<_E49D> completeCallback, bool scheduled = true)
	{
		Action action = delegate
		{
			if (completeCallback != null)
			{
				completeCallback(new Result<_E49D>
				{
					Error = _E914._E000(51816)
				});
			}
		};
		_E049();
		if (item == null)
		{
			action();
		}
		else if (item is Weapon)
		{
			Proceed((Weapon)item, delegate(Result<_E49F> _E000)
			{
				_E058(_E000, completeCallback);
			}, scheduled);
		}
		else if (item is _E31D)
		{
			Proceed((_E31D)item, delegate(Result<_E4A0> _E000)
			{
				_E058(_E000, completeCallback);
			}, scheduled);
		}
		else if (item is _E2BF)
		{
			_healthController._E1C7((_E2BF)item, ((_E2BF)item)._E001(_healthController).FirstOrDefault());
		}
		else if (item is _E2AC)
		{
			Proceed((_E2AC)item, delegate(Result<_E4A2> _E000)
			{
				_E058(_E000, completeCallback);
			}, scheduled);
		}
		else if (item is _E28D)
		{
			_healthController._E1C8((_E28D)item, (float)((_E28D)item).hpPercent / (float)((_E28D)item).MaxResource);
		}
		else
		{
			action();
		}
	}

	private static void _E058<_E000>(Result<_E000> _E000, _E8D6<_E49D> _E001) where _E000 : _E49D
	{
		_E001?.Invoke(new Result<_E49D>(_E000.Value, _E000.Error));
	}

	private void _E059(Item _E000)
	{
		if (_E000 == null)
		{
			return;
		}
		EquipmentSlot[] array = new EquipmentSlot[3]
		{
			EquipmentSlot.FirstPrimaryWeapon,
			EquipmentSlot.SecondPrimaryWeapon,
			EquipmentSlot.Holster
		};
		_E343 equipment = this._E003.Inventory.Equipment;
		foreach (EquipmentSlot equipmentSlot in array)
		{
			if (object.ReferenceEquals(_E000, equipment._E000(equipmentSlot).ContainedItem))
			{
				this._E002 = equipment._E000(equipmentSlot);
				break;
			}
		}
	}

	protected void TryRemoveFromHands(Item item, _E8D5 callback)
	{
		if (HandsController == null)
		{
			UnityEngine.Debug.LogFormat(_E914._E000(13275), item);
			callback();
		}
		else if (HandsController._E131(item, item.Parent.Container) && HealthController.IsAlive)
		{
			_removeFromHandsCallback = callback;
			HandsController._E132(item, item.Parent.Container, delegate(string _E000)
			{
				if (object.ReferenceEquals(_removeFromHandsCallback, callback))
				{
					_removeFromHandsCallback = null;
				}
				callback(_E000);
			});
		}
		else if (object.ReferenceEquals(HandsController.Item, item) && HealthController.IsAlive)
		{
			SetControllerInsteadRemovedOne(item, callback);
		}
		else
		{
			callback();
		}
	}

	protected virtual void SetControllerInsteadRemovedOne(Item removingItem, _E8D5 callback)
	{
		_removeFromHandsCallback = callback;
		if (this._E003.Inventory.Equipment._E000(EquipmentSlot.Scabbard).ContainedItem is _E2AC obj && removingItem != obj)
		{
			Proceed(obj, delegate(Result<_E4A2> _E000)
			{
				callback(_E000.Error);
			}, scheduled: false);
			return;
		}
		Proceed(withNetwork: false, delegate(Result<_E49E> _E000)
		{
			if (object.ReferenceEquals(_removeFromHandsCallback, callback))
			{
				_removeFromHandsCallback = null;
			}
			callback(_E000.Error);
		}, scheduled: false);
	}

	protected void TrySetInHands(Item item, _E35E to, _E8D5 callback)
	{
		if (HandsController._E12F(item, to.Container) && HealthController.IsAlive)
		{
			this.m__E036 = callback;
			HandsController._E130(item, to.Container, delegate(string _E000)
			{
				if (object.ReferenceEquals(this.m__E036, callback))
				{
					this.m__E036 = null;
				}
				callback(_E000);
			});
		}
		else if (object.ReferenceEquals(this._E002, to.Container) && HealthController.IsAlive)
		{
			this.m__E036 = callback;
			TryProceed(item, delegate(Result<_E49D> _E000)
			{
				if (object.ReferenceEquals(this.m__E036, callback))
				{
					this.m__E036 = null;
				}
				callback(_E000.Error);
			}, scheduled: false);
		}
		else
		{
			callback();
		}
	}

	public IEnumerator _E05A()
	{
		while (HealthController.IsAlive)
		{
			yield return null;
		}
		if (_removeFromHandsCallback != null)
		{
			_removeFromHandsCallback();
			_removeFromHandsCallback = null;
		}
		if (this.m__E036 != null)
		{
			this.m__E036();
			this.m__E036 = null;
		}
	}

	protected IContainer FindContainer(_E247 containerId, _E355 owner = null)
	{
		if (!(_E002(containerId.ParentId) is IContainerCollection containerCollection))
		{
			return null;
		}
		return containerCollection._E0C4(containerId.Id);
	}

	internal bool _E05B(Item _E000)
	{
		if (_E000 == null)
		{
			return false;
		}
		IContainer container = this._E003.Inventory.Equipment._E0C4(_E000);
		if (container == null)
		{
			UnityEngine.Debug.LogError(_E914._E000(13185) + _E000.Id);
			return false;
		}
		_E35E parent = _E000.Parent;
		parent._E109(_E000, CommandStatus.Begin);
		bool flag = parent._E105(_E000, this._E003.ProfileId);
		if (flag)
		{
			this._E003._E0D0(_E000);
		}
		parent._E109(_E000, flag ? CommandStatus.Succeed : CommandStatus.Failed);
		return flag;
	}

	internal _E3D4 _E05C(Item _E000)
	{
		if (_E000 != null)
		{
			_E3D4 obj = new _E3D4(this, _E000);
			obj._E000();
			return obj;
		}
		UnityEngine.Debug.LogWarning(_E914._E000(12387));
		return null;
	}

	private _E3D5 _E05D(Item _E000)
	{
		if (_E000 != null)
		{
			_E3D5 obj = new _E3D5(this, _E000);
			obj._E000();
			return obj;
		}
		UnityEngine.Debug.LogWarning(_E914._E000(12345));
		return null;
	}

	private _E3D3 _E05E(Item _E000)
	{
		if (((_E359)this._E003)._E002(_E000, VisitorId))
		{
			_E3D7 obj = new _E3D7(this, _E000);
			obj._E000();
			return obj;
		}
		UnityEngine.Debug.LogWarning(_E914._E000(12538));
		return null;
	}

	private _E3D3 _E05F(Item _E000, _E35E _E001)
	{
		UnityEngine.Debug.Log(string.Concat(_E914._E000(12494), _E000, _E914._E000(12464), _E001));
		if (this._E003._E003(_E000, _E001))
		{
			_E3D8 obj = new _E3D8(this, _E000, _E001);
			obj._E000();
			return obj;
		}
		UnityEngine.Debug.LogWarning(_E914._E000(12474) + (_E000 != null));
		return null;
	}

	public static Player _E060(int _E000, Vector3 _E001, Quaternion _E002, string _E003, string _E004, EPointOfView _E005, Profile _E006, Func<CharacterController, _E4EB> _E007, bool _E008, bool _E009 = false)
	{
		Player player = Create<Player>(_E12F.PLAYER_BUNDLE_NAME, _E001, _E007, _E004);
		_E53A statisticsManager = ((!_E009) ? ((_E53A)new _E539(player)) : ((_E53A)new _E53B(player)));
		_E549 questController = null;
		if (!_E008)
		{
			questController = new _E755();
		}
		player.Init(_E000, _E002, _E003, _E005, _E006, () => new SinglePlayerInventoryController(player, _E006), () => _E493._E000(player, _E006.Health), statisticsManager, questController);
		player._handsController = EmptyHandsController._E000<EmptyHandsController>(player);
		player._handsController._E12C(1f, delegate
		{
		});
		NetworkIdentity component = player.GetComponent<NetworkIdentity>();
		component.UpdateClientServer();
		if (_E008)
		{
			player.UpdateQueue = EUpdateQueue.Update;
		}
		return player;
	}

	protected static TPlayer Create<TPlayer>(string assetName, Vector3 position, Func<CharacterController, _E4EB> characterFabrik, string prefix = "") where TPlayer : Player
	{
		GameObject gameObject = null;
		gameObject = ((typeof(TPlayer) != typeof(ObservedPlayer)) ? _E049<_E4E2>.Instance._E002(assetName) : _E049<_E4E2>.Instance._E003(assetName));
		gameObject.transform.position = position;
		gameObject.name = prefix + gameObject.name;
		return _E061<TPlayer>(gameObject, characterFabrik);
	}

	private static _E014 _E061<_E014>(GameObject _E000, Func<CharacterController, _E4EB> _E001) where _E014 : Player
	{
		PlayerPoolObject component = _E000.GetComponent<PlayerPoolObject>();
		_E014 val = _E000.AddComponent<_E014>();
		Transform weaponRoot = component.WeaponRoot;
		val.WeaponRoot = weaponRoot;
		val._animators = val.gameObject.GetComponentsInChildren<Animator>(includeInactive: true);
		_E014 val2 = val;
		_E4EB characterController;
		if (_E001 == null)
		{
			_E4EB obj = new _E4EA(component.CharacterController);
			characterController = obj;
		}
		else
		{
			characterController = _E001(component.CharacterController);
		}
		val2.CharacterController = characterController;
		val._animatedTransform = component.transform.GetChild(0);
		val.POM = component.PlayerOverlapManager;
		val.PlayerBones = component.PlayerBones;
		val.PlayerBones.Player = val;
		IKAuthority[] behaviours = val._animators[0].GetBehaviours<IKAuthority>();
		foreach (IKAuthority iKAuthority in behaviours)
		{
			iKAuthority.PlayerBones = val.PlayerBones;
		}
		val.Grounder = component.GrounderFbbik;
		val._fbbik = component.FullBodyBipedIk;
		val.HitReaction = component.HitReaction;
		((Player)val).m__E019 = component.LimbIks;
		val._E039(WeaponPrefab.EWeaponLength.Default);
		_E049<GameWorld>.Instance._E014(val);
		return val;
	}

	protected void Init(int playerId, Quaternion rotation, string layerName, EPointOfView pointOfView, Profile profile, Func<PlayerInventoryController> inventoryControllerFactory, Func<_E494> healthControllerFactory, _E53A statisticsManager, _E549 questController)
	{
		PlayerId = playerId;
		_profile = profile;
		_statisticsManager = statisticsManager;
		profile._E004();
		MainParts = _E100._E000(GetPlayer, PlayerBones);
		_inventoryController = inventoryControllerFactory();
		((_E359)_inventoryController)._E008 += _E066;
		((_E359)_inventoryController)._E009 += _E065;
		((_E32E)_inventoryController)._E001 += _E067;
		((_E32E)_inventoryController)._E002 += _E068;
		_questController = questController;
		if (_questController != null)
		{
			_questController._E001(this, _inventoryController);
		}
		this.m__E015 = _animatedTransform.gameObject.GetComponent<PlayerBody>();
		this.m__E015._E000(profile.Customization, _inventoryController.Inventory.Equipment, LayerMask.NameToLayer(_E914._E000(3604)));
		this.m__E03C = (Action<_E4DC, EBodyPart>)Delegate.Combine(this.m__E03C, new Action<_E4DC, EBodyPart>(_E11A));
		FpHandsMesh = this.m__E015.BodySkins[EBodyModelPart.Hands].SkinnedMeshRenderer;
		FpHandsMesh.gameObject.AddComponent<WeaponCubeMapper>();
		_healthController = healthControllerFactory();
		_healthController._E019 += OnDead;
		Physical = new _E4E6(this);
		_E01C();
		_E02E(pointOfView);
		_E5BB._E01A(base.gameObject, LayerMask.NameToLayer(layerName));
		SetupHitColliders();
		EventTranslator = base.transform.GetChild(0).gameObject.AddComponent<GenericEventTranslator>();
		GenericEventTranslator eventTranslator = EventTranslator;
		eventTranslator.OnSoundBankPlay = (Action<SoundBank>)Delegate.Combine(eventTranslator.OnSoundBankPlay, new Action<SoundBank>(_E041));
		MovementContext._E000 += delegate(EPlayerState _E000, EPlayerState _E001)
		{
			if (_E000 == EPlayerState.Run)
			{
				ProceduralWeaponAnimation.Mask &= ~EProceduralAnimationMask.Walking;
			}
			else if (_E001 == EPlayerState.Run)
			{
				ProceduralWeaponAnimation.Mask |= EProceduralAnimationMask.Walking;
			}
			if (_E001 == EPlayerState.ProneMove)
			{
				ProceduralWeaponAnimation.Mask &= ~EProceduralAnimationMask.DrawDown;
			}
			else if (_E000 == EPlayerState.ProneMove)
			{
				ProceduralWeaponAnimation.Mask |= EProceduralAnimationMask.DrawDown;
			}
		};
		HealthController._E01C += _E11D;
		HealthController._E01D += _E11C;
		HealthController._E015 += _E063;
		HealthController._E014 += _E062;
		_E03C();
		_E65E.Instance._E006(profile.Info.Side, this);
		BaseSpeaker baseSpeaker = PlayerBones.HeadBones[0].gameObject.AddComponent<BaseSpeaker>();
		baseSpeaker._E250(profile.Info.Side, playerId);
		baseSpeaker.Pov = pointOfView;
		HealthController._E015 += delegate
		{
			ETagStatus healthStatus = HealthStatus;
			if (HealthController.IsAlive)
			{
				baseSpeaker._E001(healthStatus, healthStatus == ETagStatus.BadlyInjured || healthStatus == ETagStatus.Dying);
			}
		};
		_E112(new Vector2(rotation.eulerAngles.y, 0f));
		_playerLookRaycastTransform = PlayerBones.LootRaycastOrigin;
		StartCoroutine(_E05A());
		Pedometer = new _E4BB(this);
		ConnectSkillManager();
		IEnumerable<_E263> enumerable = _inventoryController.Inventory._E009();
		foreach (_E263 item in enumerable)
		{
			item._E000 += OnArmorPointsChanged;
		}
		RecalculateArmorPenalty();
		_E06F();
		StartCoroutine(_E074());
	}

	protected virtual void OnDestroy()
	{
		_E6C3.FoVUpdateAction = (Action<int>)Delegate.Remove(_E6C3.FoVUpdateAction, new Action<int>(OnFovUpdatedEvent));
		if (_questController != null)
		{
			_questController.Dispose();
		}
	}

	private void _E062(EBodyPart _E000, float _E001, _E45F.EDamageType _E002, List<_E476> _E003)
	{
		if (_E000 != EBodyPart.LeftArm && _E000 != EBodyPart.RightArm && _E002 == _E45F.EDamageType.Shoot)
		{
			float smoothedCharacterMovementSpeed = Mathf.InverseLerp(50f, 10f, _E001);
			MovementContext.SmoothedCharacterMovementSpeed = smoothedCharacterMovementSpeed;
		}
	}

	private void _E063(EBodyPart _E000, float _E001, float _E002)
	{
		_E064();
	}

	public virtual void _E11C(_E474 _E000)
	{
		_E064();
	}

	public virtual void _E11D(_E474 _E000)
	{
		_E064();
		if (_E000 is _E45F.Contusion { EffectTime: not null } contusion)
		{
			_E049<BetterAudio>.Instance._E004(contusion.EffectTime.Value, this.m__E028);
		}
	}

	private void _E064()
	{
		bool flag = HealthController._E1D5(EBodyPart.LeftLeg);
		bool flag2 = HealthController._E1D5(EBodyPart.RightLeg);
		_E111(ESpeedLimit.HealthCondition);
		if (flag && flag2)
		{
			_E110(0.1f, ESpeedLimit.HealthCondition);
		}
		else if (flag || flag2)
		{
			_E110(0.3f, ESpeedLimit.HealthCondition);
		}
		if (flag || flag2)
		{
			ProceduralWeaponAnimation.Walk.CurrentWalkPreset = WalkEffector.EWalkPreset.lame;
		}
		else
		{
			ProceduralWeaponAnimation.Walk.CurrentWalkPreset = WalkEffector.EWalkPreset.normal;
		}
	}

	private void _E065(_E335 _E000)
	{
		if (_E000.Status == CommandStatus.Succeed)
		{
			if (_E000.From.Container == _inventoryController.Inventory.Equipment._E000(EquipmentSlot.HeadGear))
			{
				GlassesChangedEvent._E005();
			}
			if (_E000.Item is _E263 obj)
			{
				obj._E000 -= OnArmorPointsChanged;
				RecalculateArmorPenalty();
			}
		}
	}

	private void _E066(_E334 _E000)
	{
		if (_E000.Status == CommandStatus.Succeed)
		{
			if (_E000.To.Container == _inventoryController.Inventory.Equipment._E000(EquipmentSlot.HeadGear))
			{
				GlassesChangedEvent._E005();
			}
			if (_E000.Item is _E263 obj)
			{
				obj._E000 += OnArmorPointsChanged;
				RecalculateArmorPenalty();
			}
		}
	}

	private void _E067(_E337 _E000)
	{
		if (_E000.Status == CommandStatus.Succeed && _E000.Item is Weapon)
		{
			RecalculateArmorPenalty();
		}
	}

	private void _E068(_E338 _E000)
	{
		if (_E000.Status == CommandStatus.Succeed && _E000.Item is Weapon)
		{
			RecalculateArmorPenalty();
		}
	}

	public virtual void _E11E(EPhraseTrigger _E000, float _E001 = 0f)
	{
		if (HealthController.IsAlive || _E000 == EPhraseTrigger.OnDeath || _E000 == EPhraseTrigger.OnAgony)
		{
			_E65E.Instance._E003(PlayerId, _E000, HealthStatus, _E001);
		}
	}

	protected virtual void FixedUpdate()
	{
		if (UpdateQueue == EUpdateQueue.FixedUpdate)
		{
			_E11F(Time.deltaTime);
		}
	}

	protected virtual void Update()
	{
		if (UpdateQueue == EUpdateQueue.Update)
		{
			_E11F(Time.deltaTime);
		}
	}

	public virtual void _E11F(float _E000, int _E001 = 1)
	{
		if (Mathf.Approximately(_E000, 0f))
		{
			UnityEngine.Debug.LogErrorFormat(_E914._E000(12659), _E000);
			return;
		}
		if (HealthController == null || !HealthController.IsAlive)
		{
			_E030();
			return;
		}
		Fighting -= _E000;
		Physical.Update(_E000);
		for (int i = 0; i < _E001; i++)
		{
			MovementUpdate(_E000 / (float)_E001);
		}
		_healthController._E1B2(_E000);
		for (int j = 0; j < _E001; j++)
		{
			float num = _E000 / (float)_E001;
			if (_handsController != null)
			{
				_handsController._E148(num);
			}
			if ((EnabledAnimators & EAnimatorMask.Thirdperson) != 0)
			{
				_animators[0].Update(num);
			}
			if ((EnabledAnimators & EAnimatorMask.Arms) != 0)
			{
				_animators[1].Update(num);
			}
		}
		if (Vector2.Distance(this.m__E006, this.m__E005) < 0.1f)
		{
			this.m__E005 = this.m__E006;
		}
		else
		{
			this.m__E005 = Vector2.Lerp(this.m__E005, this.m__E006, 0.2f);
		}
		MouseLook();
		PlayerBones._E003(Time.fixedDeltaTime, PointOfView, CurrentAuthorityWeight);
		IkPreProcess();
		if ((EnabledAnimators & EAnimatorMask.Procedural) != 0 && (PointOfView == EPointOfView.FirstPerson || OnScreen))
		{
			ProceduralWeaponAnimation._E00C(_E000);
			ProceduralWeaponAnimation._E007(_E000);
		}
		_manuallyUpdated = true;
		if (_handsController != null)
		{
			_handsController._E196();
		}
	}

	public virtual void _E120()
	{
		if (_playerLookRaycastTransform == null)
		{
			return;
		}
		Ray ray = new Ray(_playerLookRaycastTransform.position, _playerLookRaycastTransform.forward);
		InteractableObject interactableObject = GameWorld._E00E(ray, out var _);
		if (interactableObject != InteractableObject || this.m__E03B)
		{
			this.m__E03B = false;
			InteractableObject = interactableObject;
			if (this.m__E03F != null)
			{
				this.m__E03F(interactableObject);
			}
		}
	}

	public void _E069()
	{
		this.m__E03B = true;
	}

	protected virtual void SetupHitColliders()
	{
		_hitColliders = GetComponentsInChildren<BodyPartCollider>();
		BodyPartCollider[] hitColliders = _hitColliders;
		foreach (BodyPartCollider bodyPartCollider in hitColliders)
		{
			bodyPartCollider.Health = this;
			bodyPartCollider.gameObject.layer = LayerMask.NameToLayer(_E914._E000(4800));
		}
	}

	public void _E06A(bool _E000)
	{
		if (_handsController is _E49F obj)
		{
			obj._E13F(_E000);
		}
		else if (_handsController is _E4A0 obj2)
		{
			obj2._E13F(_E000);
		}
	}

	protected float ProceedDamageThroughArmor(_E4DC damageInfo, EBodyPart bodyPartType, _E45F.EDamageType damageType)
	{
		IEnumerable<_E263> enumerable = _inventoryController.Inventory._E00A();
		foreach (_E263 item in enumerable)
		{
			damageInfo.Damage = item._E000(damageInfo, bodyPartType, damageType);
		}
		return damageInfo.Damage;
	}

	protected virtual void OnArmorPointsChanged(_E263 armor, float diff)
	{
	}

	protected void RecalculateArmorPenalty()
	{
		float num = 0f;
		float num2 = 0f;
		float num3 = 0f;
		IEnumerable<_E263> enumerable = _inventoryController.Inventory._E00A();
		foreach (_E263 item in enumerable)
		{
			num += (float)item.SpeedPenalty;
			num2 += (float)item.MousePenalty;
			num3 += (float)item.WeaponErgonomicPenalty;
		}
		_E111(ESpeedLimit.Armor);
		if (num != 0f)
		{
			_E110((100f + num) / 100f, ESpeedLimit.Armor);
		}
		_E018(EMouseSensitivityModifier.Armor);
		if (num2 != 0f)
		{
			_E017(EMouseSensitivityModifier.Armor, num2 / 100f);
		}
		Weapon weapon = ((HandsController == null) ? null : (HandsController.Item as Weapon));
		if (weapon != null)
		{
			weapon._E001(Weapon.EErgonomicModifier.Armor);
			if (num3 != 0f)
			{
				weapon._E000(Weapon.EErgonomicModifier.Armor, num3);
			}
			ProceduralWeaponAnimation._E003();
		}
	}

	public virtual void _E121(_E4DC _E000, EBodyPart _E001, _E45F.EDamageType _E002)
	{
		_E000.Damage = ProceedDamageThroughArmor(_E000, _E001, _E002);
		HealthController._E1B6(_E001, (int)_E000.Damage, _E002);
		if (this.m__E03C != null)
		{
			this.m__E03C(_E000, _E001);
		}
	}

	public void _E122(_E4DC _E000, EBodyPart _E001)
	{
		_E121(_E000, _E001, _E45F.EDamageType.Shoot);
	}

	public void _E123(_E4DC _E000, EBodyPart _E001)
	{
		_E121(_E000, _E001, _E45F.EDamageType.Barbed);
	}

	protected virtual void OnDead(_E494 healthController)
	{
		LastDamageType = HealthController.LastDamageType;
		if (HealthController.LastDamageType != _E45F.EDamageType.Shoot)
		{
			_E11E(EPhraseTrigger.OnAgony, 0f);
		}
		MovementContext._E000 -= _E02F;
		_E65E.Instance._E004(Profile.Info.Side, this);
		((_E359)_inventoryController)._E008 -= _E066;
		((_E359)_inventoryController)._E009 -= _E065;
		((_E32E)_inventoryController)._E001 -= _E067;
		((_E32E)_inventoryController)._E002 -= _E068;
		EnabledAnimators = (EAnimatorMask)0;
		CharacterController.isEnabled = false;
		if (POM != null)
		{
			POM._E003();
		}
		_healthController._E019 -= OnDead;
		Type type = GetType();
		BaseGrenadeController baseGrenadeController = _handsController as BaseGrenadeController;
		bool flag = baseGrenadeController != null && baseGrenadeController.GrenadeIsGoneForGood;
		if (_handsController.Item != null && !(_handsController.Item is _E34B) && !(_handsController.Item is _E2AC) && !flag)
		{
			if ((type == typeof(Player) || type == typeof(ClientPlayer)) && this.m__E040 != null)
			{
				this.m__E040(this);
			}
		}
		else if (this.m__E040 != null)
		{
			this.m__E040(this);
		}
		int layer = LayerMask.NameToLayer(_E914._E000(3645));
		Transform child = WeaponRoot.GetChild(0);
		Collider[] componentsInChildren = child.GetComponentsInChildren<Collider>(includeInactive: true);
		int layer2 = 0;
		if ((bool)child)
		{
			WeaponRoot.GetChild(0).parent = this.m__E019[1].solver.bone3.transform;
		}
		Collider[] array = componentsInChildren;
		foreach (Collider collider in array)
		{
			if (!collider.isTrigger)
			{
				collider.enabled = true;
				layer2 = collider.gameObject.layer;
				collider.gameObject.layer = layer;
			}
		}
		Action action = delegate
		{
			Collider[] array2 = componentsInChildren;
			foreach (Collider collider2 in array2)
			{
				if (!collider2.isTrigger)
				{
					collider2.enabled = false;
					collider2.gameObject.layer = layer2;
				}
			}
			AssetPoolObject._E000(_handsController.ControllerGameObject);
			HandPosers[1]._E002(EFTHardSettings.Instance.RIGHT_HAND_QTS, 5f);
		};
		this.m__E015._E010(this._E003.ItemInHands, action);
		this.m__E015._E006();
		Corpse._E000(base.gameObject, this._E003.Inventory.Equipment, Profile.Customization, _E003: false, _E049<GameWorld>.Instance);
		if (_E049<GameWorld>.Instantiated)
		{
			_E049<GameWorld>.Instance._E015(this);
		}
	}

	public void _E06B()
	{
		_E11E((!(Fighting > 0f)) ? EPhraseTrigger.OnMutter : EPhraseTrigger.OnFight, 0f);
	}

	public void _E124(_E44B _E000, Vector3? _E001 = null)
	{
	}

	public void _E06C(_E44B _E000)
	{
	}

	public void _E06D(_E103 _E000)
	{
	}

	public virtual void _E125(EBodyPart _E000, float _E001)
	{
		if (HealthController.IsAlive)
		{
			if (base.gameObject != null)
			{
				MonoBehaviourSingleton<BetterAudio>.Instance._E00C(base.transform.position + Vector3.forward * 20f, EFTHardSettings.Instance.KillSoundBank, 20f, 1f, -1f, EnvironmentManager.Environment);
			}
			_E4DC obj = new _E4DC
			{
				Damage = _E001,
				Direction = base.transform.forward
			};
			_E122(obj, _E000);
		}
	}

	public void _E06E(Action<LootableContainer, Action> _E000)
	{
		_openAction = _E000;
	}

	public virtual void _E126(LootableContainer _E000)
	{
		if (_E000 != null && _openAction != null)
		{
			_openAction(_E000, delegate
			{
				_E000._E0BF(EInteractionType.Close);
				if (MovementContext.LevelOnApproachStart > 0f)
				{
					MovementContext._E013(MovementContext.LevelOnApproachStart, _E001: false, 1f);
					MovementContext.LevelOnApproachStart = -1f;
				}
			});
		}
		_openAction = null;
	}

	public void _E06F()
	{
		Pedometer.Start();
		_statisticsManager._E217();
	}

	public void _E070(ExitStatus _E000, float _E001, float _E002, string _E003)
	{
		Pedometer._E001();
		_statisticsManager._E218(_E000, _E001, _E002);
		CheckConditionCounters(_E000, _E001, _E002, _E003);
	}

	protected void CheckConditionCounters(ExitStatus exitStatus, float pastTime, float sessionTime, string locationId)
	{
		int num = Profile.Stats.SessionCounters._E00B(_E534.AmmoUsed);
		float num2 = _healthController.SummaryHealth.CurrentValue / _healthController.SummaryHealth.MaxValue;
		CheckKillConditionCounter(_E534.KilledSavage, _E914._E000(11209), locationId, num2, pastTime);
		CheckKillConditionCounter(_E534.KilledBear, _E914._E000(12639), locationId, num2, pastTime);
		CheckKillConditionCounter(_E534.KilledUsec, _E914._E000(11230), locationId, num2, pastTime);
		CheckKillConditionCounter(_E534.Killed, _E914._E000(12610), locationId, num2, pastTime);
		_E542 conditionCounters = Profile.ConditionCounters;
		_E544[] array = new _E544[5];
		ref _E544 reference = ref array[0];
		_E544 obj = new _E544(typeof(ConditionExitStatus));
		reference = obj._E000(exitStatus);
		ref _E544 reference2 = ref array[1];
		_E544 obj2 = new _E544(typeof(ConditionLocation));
		reference2 = obj2._E000(locationId);
		ref _E544 reference3 = ref array[2];
		_E544 obj3 = new _E544(typeof(ConditionShots));
		reference3 = obj3._E000(num);
		ref _E544 reference4 = ref array[3];
		_E544 obj4 = new _E544(typeof(ConditionHealth));
		reference4 = obj4._E000(num2);
		ref _E544 reference5 = ref array[4];
		_E544 obj5 = new _E544(typeof(ConditionTime));
		reference5 = obj5._E000(pastTime);
		conditionCounters._E003(1, array);
	}

	protected void CheckKillConditionCounter(_E535._E536 counter, string target, string locationId, float healthPercent, float pastTime)
	{
		int num = Profile.Stats.SessionCounters._E00B(counter);
		_E542 conditionCounters = Profile.ConditionCounters;
		_E544[] array = new _E544[4];
		ref _E544 reference = ref array[0];
		_E544 obj = new _E544(typeof(ConditionKills), target);
		reference = obj._E000(1);
		ref _E544 reference2 = ref array[1];
		_E544 obj2 = new _E544(typeof(ConditionLocation));
		reference2 = obj2._E000(locationId);
		ref _E544 reference3 = ref array[2];
		_E544 obj3 = new _E544(typeof(ConditionHealth));
		reference3 = obj3._E000(healthPercent);
		ref _E544 reference4 = ref array[3];
		_E544 obj4 = new _E544(typeof(ConditionTime));
		reference4 = obj4._E000(pastTime);
		conditionCounters._E003(num, array);
	}

	protected void ConnectSkillManager()
	{
		Skills._E001 += OnSkillLevelChanged;
		Skills._E002 += OnWeaponMastered;
		MovementContext._E000 += _E071;
	}

	private void _E071(EPlayerState _E000, EPlayerState _E001)
	{
		switch (_E001)
		{
		case EPlayerState.Sprint:
			Pedometer._E003(EPlayerState.Sprint);
			break;
		case EPlayerState.Run:
			Pedometer._E003(EPlayerState.Run);
			break;
		case EPlayerState.ProneMove:
			Pedometer._E003(EPlayerState.ProneMove);
			break;
		}
		switch (_E000)
		{
		case EPlayerState.Sprint:
			break;
		case EPlayerState.Run:
			break;
		case EPlayerState.ProneMove:
			break;
		}
	}

	protected virtual void OnSkillLevelChanged(_E527 skill)
	{
	}

	public void _E072(string _E000, int _E001)
	{
		if (this.m__E041 != null)
		{
			this.m__E041(_E000, _E001);
		}
	}

	protected virtual void OnWeaponMastered(_E528 masterSkill)
	{
	}

	public bool _E073()
	{
		return GetComponent<PlayerOwner>() != null;
	}

	private IEnumerator _E074()
	{
		yield return new WaitForSeconds(2f);
		this.m__E037 = ((IEnumerable<Renderer>)GetComponentsInChildren<Renderer>(includeInactive: true)).Where((Func<Renderer, bool>)_E3E7._E000).ToArray();
	}

	public void _E075(bool _E000)
	{
		Renderer[] array = this.m__E037;
		foreach (Renderer renderer in array)
		{
			renderer.enabled = _E000;
		}
	}

	public void _E076()
	{
		if (_handsController is _E49F obj)
		{
			obj._E14A();
		}
	}

	[CompilerGenerated]
	private void _E077(_E494 _E000)
	{
		_E65E.Instance._E003(PlayerId, (_healthController.LastDamageType != _E45F.EDamageType.Shoot) ? EPhraseTrigger.OnAgony : EPhraseTrigger.OnDeath, HealthStatus, 0f);
		Coroutine[] array = new Coroutine[3] { this.m__E02D, this.m__E02C, this.m__E02B };
		foreach (Coroutine coroutine in array)
		{
			if (coroutine != null)
			{
				StopCoroutine(coroutine);
			}
		}
	}

	[CompilerGenerated]
	private void _E078(_E4DC _E000, EBodyPart _E001)
	{
		_E11E(EPhraseTrigger.OnBeingHurt, 0f);
		if (_E000.Player == null || UnityEngine.Random.Range(0, 100) > 70)
		{
			return;
		}
		if (!HealthController.IsAlive)
		{
			_E65E.Instance._E003(_E000.Player.PlayerId, EPhraseTrigger.OnEnemyDown, HealthStatus | Fraction, 0f);
		}
		if (UnityEngine.Random.Range(0, 100) > 30)
		{
			BaseSpeaker baseSpeaker = _E65E.Instance._E002(_E000.Player.PlayerId);
			if (Vector3.Distance(baseSpeaker.transform.position, base.transform.position) > 10f)
			{
				_E65E.Instance._E003(_E000.Player.PlayerId, EPhraseTrigger.OnEnemyShot, HealthStatus | Fraction, 0f);
			}
		}
	}

	[CompilerGenerated]
	private EmptyHandsController _E079()
	{
		return EmptyHandsController._E000<EmptyHandsController>(this);
	}

	[CompilerGenerated]
	private static void _E07A()
	{
	}

	private void _E07B()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool result = default(bool);
		return result;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
	}
}
