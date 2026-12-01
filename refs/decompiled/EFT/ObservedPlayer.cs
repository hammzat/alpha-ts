using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using Comfort.Common;
using ComponentAce.Compression.Libs.zlib;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.Networking;

namespace EFT;

internal sealed class ObservedPlayer : NetworkPlayer
{
	private sealed class _E725 : PlayerInventoryController
	{
		internal _E725(ObservedPlayer _E000, Profile _E001)
			: base(_E000, _E001)
		{
		}
	}

	private class _E726
	{
		private readonly _E21A m__E000;

		private readonly ObservedPlayer _E001;

		private _E519 _E002;

		internal _E726(_E21A _E000, ObservedPlayer _E001)
		{
			this.m__E000 = _E000;
			this._E001 = _E001;
		}

		public void _E000(_E1DE _E000, _E5B5<_E519> _E001)
		{
			if (_E000._E0A1())
			{
				ulong num = _E000._E09B();
				if (_E002.FrameIndex != num)
				{
					UnityEngine.Debug.LogErrorFormat(_E914._E000(47854), num, _E002.FrameIndex, this._E001.ProfileId);
				}
				_E519 obj = default(_E519);
				_E519._E001(_E000, ref obj, _E002);
				_E001._E000(obj);
				return;
			}
			ulong frameIndex = _E000._E09B();
			_E519 obj2 = new _E519
			{
				FrameIndex = frameIndex
			};
			_E519._E001(_E000, ref obj2, _E519.INITIAL_FRAME_INFO);
			_E001._E000(obj2);
			if (_E002.FrameIndex > obj2.FrameIndex)
			{
				UnityEngine.Debug.LogErrorFormat(_E914._E000(47804), _E002.FrameIndex, obj2.FrameIndex, this._E001.ProfileId);
			}
			_E002 = obj2;
		}
	}

	public interface _E727
	{
		void _E2B1(_E519 _E000);
	}

	[CompilerGenerated]
	private sealed class _E728
	{
		internal Weapon _E000;

		internal ObservedPlayer _E001;

		internal FirearmController _E000()
		{
			return ObservedFirearmController._E001(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E729
	{
		internal _E31D _E000;

		internal ObservedPlayer _E001;

		internal GrenadeController _E000()
		{
			return ObservedGrenadeController._E000(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E72A
	{
		internal _E2BF _E000;

		internal ObservedPlayer _E001;

		internal MedsController _E000()
		{
			return ObservedMedsController._E000(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E72B
	{
		internal _E28D _E000;

		internal ObservedPlayer _E001;

		internal FoodDrinkController _E000()
		{
			return ObservedFoodDrinkController._E000(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E72C
	{
		internal _E2AC _E000;

		internal ObservedPlayer _E001;

		internal KnifeController _E000()
		{
			return ObservedKnifeController._E000(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E72D
	{
		internal _E31D _E000;

		internal ObservedPlayer _E001;

		internal QuickGrenadeThrowController _E000()
		{
			return ObservedQuickGrenadeThrowController._E000(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E72E
	{
		internal _E2AC _E000;

		internal ObservedPlayer _E001;

		internal QuickKnifeKickController _E000()
		{
			return ObservedQuickKnifeKickController._E000(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E72F
	{
		internal _E3D4 _E000;

		internal void _E000()
		{
			if (this._E000 != null)
			{
				this._E000.Dispose();
			}
		}
	}

	[CompilerGenerated]
	private sealed class _E730
	{
		internal Weapon _E000;

		internal ObservedPlayer _E001;

		internal AbstractHandsController _E000()
		{
			return ObservedFirearmController._E001(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E731
	{
		internal _E31D _E000;

		internal ObservedPlayer _E001;

		internal AbstractHandsController _E000()
		{
			return ObservedGrenadeController._E000(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E732
	{
		internal _E2BF _E000;

		internal ObservedPlayer _E001;

		internal AbstractHandsController _E000()
		{
			return ObservedMedsController._E000(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E733
	{
		internal _E2AC _E000;

		internal ObservedPlayer _E001;

		internal AbstractHandsController _E000()
		{
			return ObservedKnifeController._E000(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E734
	{
		internal _E28D _E000;

		internal ObservedPlayer _E001;

		internal AbstractHandsController _E000()
		{
			return ObservedFoodDrinkController._E000(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E735
	{
		internal _E31D _E000;

		internal ObservedPlayer _E001;

		internal AbstractHandsController _E000()
		{
			return ObservedQuickGrenadeThrowController._E000(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E736
	{
		internal _E2AC _E000;

		internal ObservedPlayer _E001;

		internal AbstractHandsController _E000()
		{
			return ObservedQuickKnifeKickController._E000(_E001, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E737
	{
		internal _E8D5 _E000;

		internal ObservedPlayer _E001;

		internal void _E000(Result<_E49E> _E000)
		{
			if (object.ReferenceEquals(_E001._removeFromHandsCallback, this._E000))
			{
				_E001._removeFromHandsCallback = null;
			}
			this._E000(_E000.Error);
		}
	}

	[CompilerGenerated]
	private sealed class _E738
	{
		internal _E725 _E000;

		internal Profile _E001;

		internal ObservedPlayer _E002;

		internal PlayerInventoryController _E000()
		{
			return this._E000;
		}

		internal _E494 _E001()
		{
			return _E493._E001(_E002, this._E001.Health, this._E000);
		}
	}

	public static bool UseFixedUpdate;

	private new _E741 m__E000;

	private new _E726 m__E001;

	private new readonly _E5B5<_E519> m__E002 = new _E5B5<_E519>(6000);

	private new float m__E003;

	private new int m__E004;

	[CompilerGenerated]
	private new ulong m__E005;

	[CompilerGenerated]
	private new static Action m__E006;

	public ulong LastServerFrameId
	{
		[CompilerGenerated]
		get
		{
			return this.m__E005;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E005 = value;
		}
	}

	protected override void Proceed(bool withNetwork, _E8D6<_E49E> callback, bool scheduled = true)
	{
		Func<EmptyHandsController> func = () => ObservedEmptyHandsController._E000(this);
		Process<EmptyHandsController, _E49E> process = new Process<EmptyHandsController, _E49E>(this, func, null);
		process._E000(null, callback, scheduled);
	}

	protected override void Proceed(Weapon weapon, _E8D6<_E49F> callback, bool scheduled = true)
	{
		Func<FirearmController> func = () => ObservedFirearmController._E001(this, weapon);
		Process<FirearmController, _E49F> process = new Process<FirearmController, _E49F>(this, func, weapon);
		process._E000(null, callback, scheduled);
	}

	protected override void Proceed(_E31D throwWeap, _E8D6<_E4A0> callback, bool scheduled = true)
	{
		Func<GrenadeController> func = () => ObservedGrenadeController._E000(this, throwWeap);
		Process<GrenadeController, _E4A0> process = new Process<GrenadeController, _E4A0>(this, func, throwWeap);
		process._E000(null, callback, scheduled);
	}

	protected override void Proceed(_E2BF meds, _E8D6<_E4A1> callback, bool scheduled = true)
	{
		Func<MedsController> func = () => ObservedMedsController._E000(this, meds);
		Process<MedsController, _E4A1> process = new Process<MedsController, _E4A1>(this, func, meds);
		process._E000(null, callback, scheduled);
	}

	protected override void Proceed(_E28D foodDrink, _E8D6<_E4A3> callback, bool scheduled = true)
	{
		Func<FoodDrinkController> func = () => ObservedFoodDrinkController._E000(this, foodDrink);
		Process<FoodDrinkController, _E4A3> process = new Process<FoodDrinkController, _E4A3>(this, func, foodDrink);
		process._E000(null, callback, scheduled);
	}

	protected override void Proceed(_E2AC knife, _E8D6<_E4A2> callback, bool scheduled = true)
	{
		Func<KnifeController> func = () => ObservedKnifeController._E000(this, knife);
		Process<KnifeController, _E4A2> process = new Process<KnifeController, _E4A2>(this, func, knife);
		process._E000(null, callback, scheduled);
	}

	protected override void Proceed(_E31D throwWeap, _E8D6<_E4A5> callback, bool scheduled = true)
	{
		Func<QuickGrenadeThrowController> func = () => ObservedQuickGrenadeThrowController._E000(this, throwWeap);
		Process<QuickGrenadeThrowController, _E4A5> process = new Process<QuickGrenadeThrowController, _E4A5>(this, func, throwWeap, _E003: false, AbstractProcess.Completion.Sync, AbstractProcess.Confirmation.Succeed, _E006: false);
		process._E000(null, callback, scheduled);
	}

	protected override void Proceed(_E2AC knife, _E8D6<_E4A6> callback, bool scheduled = true)
	{
		Func<QuickKnifeKickController> func = () => ObservedQuickKnifeKickController._E000(this, knife);
		Process<QuickKnifeKickController, _E4A6> process = new Process<QuickKnifeKickController, _E4A6>(this, func, knife, _E003: false, AbstractProcess.Completion.Sync, AbstractProcess.Confirmation.Succeed, _E006: false);
		process._E000(null, callback, scheduled);
	}

	private new void _E000(Func<AbstractHandsController> _E000, Item _E001)
	{
		_E3D4 obj = ((_E001 == null) ? null : _E05C(_E001));
		if (obj != null)
		{
			obj._E001();
		}
		if (Controller != null)
		{
			Controller._E12E();
			Controller = null;
		}
		SpawnController(_E000(), delegate
		{
			if (obj != null)
			{
				obj.Dispose();
			}
		});
	}

	private new void _E001(bool _E000)
	{
		DropCurrentController(delegate
		{
		}, _E000);
	}

	private new void _E002()
	{
		_E000(() => ObservedEmptyHandsController._E000(this), null);
	}

	private new void _E003(string _E000)
	{
		Weapon weapon = _inventoryController.Inventory.Equipment._E000(_E000) as Weapon;
		if (weapon != null)
		{
			this._E000(() => ObservedFirearmController._E001(this, weapon), weapon);
		}
		else
		{
			UnityEngine.Debug.LogError(_E914._E000(47695) + _E000);
		}
	}

	private new void _E004(string _E000)
	{
		_E31D obj = _inventoryController.Inventory.Equipment._E000(_E000) as _E31D;
		if (obj != null)
		{
			this._E000(() => ObservedGrenadeController._E000(this, obj), obj);
		}
		else
		{
			UnityEngine.Debug.LogError(_E914._E000(47695) + _E000);
		}
	}

	private new void _E005(string _E000)
	{
		_E2BF obj = _inventoryController.Inventory.Equipment._E000(_E000) as _E2BF;
		if (obj != null)
		{
			this._E000(() => ObservedMedsController._E000(this, obj), obj);
		}
		else
		{
			UnityEngine.Debug.LogError(_E914._E000(47695) + _E000);
		}
	}

	private void _E006(string _E000)
	{
		_E2AC obj = _inventoryController.Inventory.Equipment._E000(_E000) as _E2AC;
		if (obj != null)
		{
			this._E000(() => ObservedKnifeController._E000(this, obj), obj);
		}
		else
		{
			UnityEngine.Debug.LogError(_E914._E000(47695) + _E000);
		}
	}

	private void _E007(string _E000)
	{
		_E28D obj = _inventoryController.Inventory.Equipment._E000(_E000) as _E28D;
		if (obj != null)
		{
			this._E000(() => ObservedFoodDrinkController._E000(this, obj), obj);
		}
		else
		{
			UnityEngine.Debug.LogError(_E914._E000(47695) + _E000);
		}
	}

	private void _E008(string _E000)
	{
		_E31D obj = _inventoryController.Inventory.Equipment._E000(_E000) as _E31D;
		if (obj != null)
		{
			this._E000(() => ObservedQuickGrenadeThrowController._E000(this, obj), obj);
		}
		else
		{
			UnityEngine.Debug.LogError(_E914._E000(47695) + _E000);
		}
	}

	private void _E009(string _E000)
	{
		_E2AC obj = _inventoryController.Inventory.Equipment._E000(_E000) as _E2AC;
		if (obj != null)
		{
			this._E000(() => ObservedQuickKnifeKickController._E000(this, obj), obj);
		}
		else
		{
			UnityEngine.Debug.LogError(_E914._E000(47695) + _E000);
		}
	}

	protected override void SetControllerInsteadRemovedOne(Item removingItem, _E8D5 callback)
	{
		_removeFromHandsCallback = callback;
		Proceed(withNetwork: false, delegate(Result<_E49E> _E000)
		{
			if (object.ReferenceEquals(_removeFromHandsCallback, callback))
			{
				_removeFromHandsCallback = null;
			}
			callback(_E000.Error);
		}, scheduled: false);
	}

	private static void _E00A(string _E000)
	{
		if (!string.IsNullOrEmpty(_E000))
		{
			UnityEngine.Debug.LogError(_E000);
		}
	}

	protected void _E00B(byte[] _E000)
	{
		using MemoryStream input = new MemoryStream(_E000);
		using BinaryReader binaryReader = new BinaryReader(input);
		try
		{
			_E400 obj = _E016(binaryReader._E001<_E369>());
			obj._E1A6(_E00A);
		}
		catch (_E37D exception)
		{
			UnityEngine.Debug.LogException(exception);
		}
	}

	protected override void RpcSetDamageCoeff(float damageCoefficient)
	{
		HealthController.DamageCoeff = damageCoefficient;
	}

	internal static ObservedPlayer _E00C(Vector3 _E000, _E21A _E001)
	{
		ObservedPlayer observedPlayer = NetworkPlayer._E000<ObservedPlayer>(_E12F.PLAYER_BUNDLE_NAME, _E000, string.Empty, _E001, null);
		observedPlayer._handsBehaviour = observedPlayer.gameObject.AddComponent<NetworkBehaviour>();
		observedPlayer.m__E001 = new _E726(_E001, observedPlayer);
		return observedPlayer;
	}

	protected override void CreateMovementContext()
	{
		LayerMask mOVEMENT_MASK = EFTHardSettings.Instance.MOVEMENT_MASK;
		this.m__E000 = _E741._E000(this, base.Animator, CharacterController, mOVEMENT_MASK);
		base.MovementContext = this.m__E000;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		if (initialState)
		{
			_E00F(reader);
		}
		else
		{
			_E010(reader);
		}
	}

	protected override void FixedUpdate()
	{
		this.m__E004++;
		this.m__E003 += Time.fixedDeltaTime;
	}

	protected override void Update()
	{
		_E11F(this.m__E003, this.m__E004);
	}

	protected override void LateUpdate()
	{
		if (HealthController == null || !HealthController.IsAlive)
		{
			_E030();
		}
		this.m__E003 = 0f;
		this.m__E004 = 0;
	}

	public override void _E11F(float _E000, int _E001 = 1)
	{
		if (Mathf.Approximately(this.m__E003, 0f) || _E001 == 0)
		{
			_E000 = Time.fixedDeltaTime;
			_E001 = 1;
		}
		GUILabelDebuger._E000(Id + _E914._E000(47673), this.m__E002.Size);
		if (HealthController == null || !HealthController.IsAlive)
		{
			if (this.m__E002.Size <= 0)
			{
				return;
			}
			_E519 obj = this.m__E002._E002();
		}
		Fighting -= _E000;
		Physical.Update(_E000);
		float num = _E000 / (float)_E001;
		int num2 = 0;
		bool flag = false;
		float num3 = 0f;
		if (this.m__E002.Size > 20)
		{
			num2 = 3;
		}
		else if (this.m__E002.Size > 15)
		{
			num2 = 2;
			_E001 = Mathf.Min(_E001, 3);
		}
		else if (this.m__E002.Size > 7)
		{
			num2 = 1;
			_E001 = Mathf.Min(_E001, 2);
		}
		else
		{
			_E001 = Mathf.Min(_E001, 2);
		}
		bool flag2 = false;
		_E519 obj2 = _E519.INITIAL_FRAME_INFO;
		for (int i = 0; i < _E001 + num2; i++)
		{
			if (this.m__E002.Size > 0)
			{
				num3 += num;
				obj2 = this.m__E002._E001();
				flag = obj2._E022() != PacketPriority.Low || obj2.MovementInfo._E000() || i >= _E001 + num2 - 1;
				if (obj2.FrameIndex != 0)
				{
					LastServerFrameId = obj2.FrameIndex;
				}
				_E00E(obj2.HandsChangePacket);
				if (obj2.HandsTypePacket != EHandsTypePacket.None)
				{
					_E727 obj3 = base.HandsController as _E727;
					obj3._E2B1(obj2);
				}
				if (obj2.InventoryCommandPackets != null)
				{
					for (int j = 0; j < obj2.InventoryCommandPackets.Count; j++)
					{
						_E00B(obj2.InventoryCommandPackets[j].CommandBytes);
					}
				}
				if (HealthController.IsAlive && !obj2.IsAlive)
				{
					ProcessNetworkDeath();
					return;
				}
			}
			if (flag)
			{
				MovementUpdate(num3);
				if (_handsController != null)
				{
					_handsController._E148(num3);
				}
				if ((EnabledAnimators & EAnimatorMask.Thirdperson) != 0)
				{
					_animators[0].Update(num3);
				}
				_E00D(obj2);
				if ((EnabledAnimators & EAnimatorMask.Arms) != 0)
				{
					_animators[1].Update(num3);
				}
				flag2 = true;
				MouseLook();
				if (_handsController != null)
				{
					_handsController._E196();
				}
			}
		}
		if (flag2)
		{
			PlayerBones._E003(_E000, PointOfView, CurrentAuthorityWeight);
			IkPreProcess();
			if ((EnabledAnimators & EAnimatorMask.Procedural) != 0 && (PointOfView == EPointOfView.FirstPerson || base.OnScreen))
			{
				base.ProceduralWeaponAnimation._E00C(_E000);
				base.ProceduralWeaponAnimation._E007(_E000);
			}
			_prevHeight = base.transform.position.y;
			_E119(_E000);
			PlayerBones._E000(base.ProceduralWeaponAnimation.CustomEffector._poseTime.Value);
		}
	}

	private void _E00D(_E519 _E000)
	{
		_E4C9 movementInfo = _E000.MovementInfo;
		if (base.MovementContext.CurrentState.Name == EPlayerState.Jump && movementInfo.EPlayerState != EPlayerState.Jump)
		{
			this.m__E000._E005();
		}
		if ((base.MovementContext.CurrentState.Name == EPlayerState.ProneIdle || base.MovementContext.CurrentState.Name == EPlayerState.ProneMove) && movementInfo.EPlayerState != EPlayerState.ProneMove && movementInfo.EPlayerState != EPlayerState.ProneIdle)
		{
			this.m__E000._E006();
		}
		if ((movementInfo.EPlayerState == EPlayerState.ProneIdle || movementInfo.EPlayerState == EPlayerState.ProneMove) && base.MovementContext.CurrentState.Name != EPlayerState.ProneMove && base.MovementContext.CurrentState.Name != EPlayerState.ProneIdle)
		{
			this.m__E000._E007();
		}
	}

	private void _E00E(_E4CF _E000)
	{
		if (_E000.OperationType != _E4CF.EOperationType.None)
		{
			switch (_E000.OperationType)
			{
			case _E4CF.EOperationType.CreateEmptyHands:
				_E002();
				break;
			case _E4CF.EOperationType.CreateKnife:
				_E006(_E000.ItemId);
				break;
			case _E4CF.EOperationType.CreateFirearm:
				_E003(_E000.ItemId);
				break;
			case _E4CF.EOperationType.CreateFoodDrink:
				_E007(_E000.ItemId);
				break;
			case _E4CF.EOperationType.CreateGrenade:
				_E004(_E000.ItemId);
				break;
			case _E4CF.EOperationType.CreateMeds:
				_E005(_E000.ItemId);
				break;
			case _E4CF.EOperationType.Drop:
				break;
			case _E4CF.EOperationType.FastDrop:
				break;
			case _E4CF.EOperationType.CreateQuickGrenadeThrow:
				_E008(_E000.ItemId);
				break;
			case _E4CF.EOperationType.CreateQuickKnifeKick:
				_E009(_E000.ItemId);
				break;
			default:
				throw new NotImplementedException(_E000.OperationType.ToString());
			}
		}
	}

	protected override void OnFovUpdatedEvent(int fov)
	{
	}

	private void _E00F(NetworkReader _E000)
	{
		Stopwatch stopwatch = Stopwatch.StartNew();
		int num = _E000.ReadInt32();
		bool flag = _E000.ReadBoolean();
		UnityEngine.Debug.LogFormat(_E914._E000(47661), num, flag);
		Quaternion rotation = _E000.ReadQuaternion();
		byte[] bytes = _E000.ReadBytesAndSize();
		string text = SimpleZlib.Decompress(bytes);
		Profile profile = text._E001<Profile>();
		stopwatch.Stop();
		UnityEngine.Debug.Log(text);
		UnityEngine.Debug.Log(_E914._E000(41379) + stopwatch.ElapsedMilliseconds);
		stopwatch = Stopwatch.StartNew();
		_E539 statisticsManager = new _E539(this);
		_E725 obj = new _E725(this, profile);
		Init(num, rotation, _E914._E000(3604), EPointOfView.ThirdPerson, profile, () => obj, () => _E493._E001(this, profile.Health, obj), statisticsManager, null);
		if (flag)
		{
			EController eController = (EController)_E000.ReadByte();
			switch (eController)
			{
			case EController.Empty:
				_E002();
				break;
			case EController.Firearm:
			{
				_E1C5 setupInfo = new _E1C5();
				setupInfo.Deserialize(_E000);
				_E1C5 setupInfo2 = new _E1C5();
				setupInfo2.Deserialize(_E000);
				_E003(_E000.ReadString());
				break;
			}
			case EController.FoodDrink:
				_E007(_E000.ReadString());
				break;
			case EController.Meds:
				_E005(_E000.ReadString());
				break;
			case EController.Grenade:
				_E004(_E000.ReadString());
				break;
			case EController.Knife:
				_E006(_E000.ReadString());
				break;
			case EController.QuickGrenade:
				_E008(_E000.ReadString());
				break;
			case EController.QuickKnife:
				_E009(_E000.ReadString());
				break;
			case EController.None:
				UnityEngine.Debug.LogWarning(_E914._E000(41372));
				return;
			default:
				throw new Exception(_E914._E000(42615) + eController);
			}
		}
		else
		{
			_E002();
			base.NetworkHealthController._E004();
		}
		stopwatch.Stop();
		UnityEngine.Debug.Log(_E914._E000(42583) + stopwatch.ElapsedMilliseconds);
	}

	private void _E010(NetworkReader _E000)
	{
		throw new Exception(_E914._E000(37554));
	}

	public override void _E1E5(_E1DE _E000, ulong _E001)
	{
		int i = this.m__E002.Size;
		this.m__E001._E000(_E000, this.m__E002);
		for (; i < this.m__E002.Size; i++)
		{
			this.m__E000._E001(this.m__E002[i].MovementInfo);
		}
	}

	protected override bool UpdateGrenadeAnimatorDuePoV()
	{
		return true;
	}

	public override void _E1EC(EPhraseTrigger _E000, float _E001)
	{
		base._E11E(_E000, _E001);
	}

	protected override void RpcToggleGoggles()
	{
		_E117(_E000: true);
	}

	[CompilerGenerated]
	private EmptyHandsController _E011()
	{
		return ObservedEmptyHandsController._E000(this);
	}

	[CompilerGenerated]
	private static void _E012()
	{
	}

	[CompilerGenerated]
	private new AbstractHandsController _E013()
	{
		return ObservedEmptyHandsController._E000(this);
	}

	private void _E014()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		bool flag2 = default(bool);
		return flag2 | flag;
	}
}
