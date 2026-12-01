using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using BehaviourMachine;
using Comfort.Common;
using EFT.Animations;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT;

public sealed class BotOwner : MonoBehaviour, _E44B
{
	[CompilerGenerated]
	private sealed class _E44C : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal _E219 _E000;

		internal BotZone _E001;

		internal BotZone _E002;

		internal _E103 _E003;

		internal int _E004;

		internal object _E005;

		internal _E219 _E006;

		internal BotZone _E007;

		internal _E103 _E008;

		internal BotOwner _E009;

		private static Func<CustomNavigationPoint, string> _E00A;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _E005;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _E005;
			}
		}

		public bool MoveNext()
		{
			uint num = (uint)_E004;
			_E004 = -1;
			switch (num)
			{
			case 0u:
				_E009.GameDataTime = this._E000;
				_E002 = _E001;
				_E009.BotsGroup = _E003;
				_E009.CustomNavigationPoints = _E002._E002();
				_E005 = null;
				_E004 = 1;
				break;
			case 1u:
				_E009.CustomNavigationPointsDict = _E009.CustomNavigationPoints.ToDictionary(_E000);
				_E005 = null;
				_E004 = 2;
				break;
			case 2u:
				_E009.m__E002 = new _E0DC(_E009, _E009.m__E003);
				_E005 = null;
				_E004 = 3;
				break;
			case 3u:
				_E009.LookSensor = new _E10B(_E009);
				_E009.HearingSensor = new _E0D6(_E009);
				_E009.Memory = new _E0D7(_E009, _E009.BotsGroup);
				_E005 = null;
				_E004 = 4;
				break;
			case 4u:
				_E009.DiversionHelper = _E0FC._E000();
				_E009._E006();
				_E009.BotState = EBotState.PreActive;
				_E004 = -1;
				goto default;
			default:
				return false;
			}
			return true;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_E004 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		private static string _E000(CustomNavigationPoint _E000)
		{
			return _E000.Id;
		}
	}

	[CompilerGenerated]
	private sealed class _E44D
	{
		internal _E8D5 _E000;

		internal BotOwner _E001;

		internal void _E000(Result<_E4A5> _E000)
		{
			if (_E000.Value != null)
			{
				_E000.Value._E18F(delegate
				{
					this._E001._E001();
					this._E000();
				});
			}
		}

		internal void _E001(Result<_E4A4<_E31D>> _E000)
		{
			this._E001._E001();
			this._E000();
		}
	}

	[CompilerGenerated]
	private sealed class _E44E
	{
		private sealed class _E44F
		{
			internal Item _E000;

			internal _E44E _E001;

			internal bool _E000(_E24F _E000)
			{
				return _E000._E000(this._E000);
			}
		}

		internal _E24F[] _E000;

		internal bool _E000(Item _E000)
		{
			return _E000 is _E2B6 && this._E000.Any((_E24F obj) => obj._E000(_E000)) && ((_E2B6)_E000).Count > 0;
		}
	}

	[CompilerGenerated]
	private sealed class _E450
	{
		internal Item _E000;

		internal bool _E000(_E24F _E000)
		{
			return _E000._E000(this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E451
	{
		internal _E2B6 _E000;

		internal _E362 _E000(_E23C _E000)
		{
			return _E000._E002(this._E000);
		}
	}

	public const float DIST_CHECK_NAVMESH = 0.2f;

	public static int BotCount;

	public float CriticalBulletCount;

	public List<Transform> PatrolPoints = new List<Transform>();

	public _E0D7 Memory;

	public GameObject BotBrain;

	private bool m__E000;

	public BotDebugger._E0D0 BotDebugState = new BotDebugger._E0D0();

	public _E0DE Settings = new _E0DE();

	public CustomPath CurrPath;

	public _E0DB TacticalParameters;

	private EBotState m__E001;

	public Transform LookedTransform;

	public int MovePriority;

	private _E0DC m__E002;

	private Player m__E003;

	private float m__E004;

	private float m__E005;

	private Action<Vector3, float> m__E006;

	[CompilerGenerated]
	private _E0FC m__E007;

	[CompilerGenerated]
	private _E10B m__E008;

	[CompilerGenerated]
	private _E0D6 m__E009;

	[CompilerGenerated]
	private Transform m__E00A;

	[CompilerGenerated]
	private CustomNavigationPoint[] m__E00B;

	[CompilerGenerated]
	private Dictionary<string, CustomNavigationPoint> m__E00C;

	[CompilerGenerated]
	private _E49F m__E00D;

	[CompilerGenerated]
	private _E219 m__E00E;

	[CompilerGenerated]
	private Vector2 m__E00F;

	[CompilerGenerated]
	private Vector3 m__E010;

	[CompilerGenerated]
	private _E103 m__E011;

	[CompilerGenerated]
	private _E100[] m__E012;

	[CompilerGenerated]
	private static Func<_E362, bool> m__E013;

	public _E0FC DiversionHelper
	{
		[CompilerGenerated]
		get
		{
			return this.m__E007;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E007 = value;
		}
	}

	public _E10B LookSensor
	{
		[CompilerGenerated]
		get
		{
			return this.m__E008;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E008 = value;
		}
	}

	public _E0D6 HearingSensor
	{
		[CompilerGenerated]
		get
		{
			return this.m__E009;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E009 = value;
		}
	}

	public Transform MyHead
	{
		[CompilerGenerated]
		get
		{
			return this.m__E00A;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E00A = value;
		}
	}

	public _E0DC._E0DD NavmeshPath => this.m__E002.NavmeshPathCorners;

	public CustomNavigationPoint[] CustomNavigationPoints
	{
		[CompilerGenerated]
		get
		{
			return this.m__E00B;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E00B = value;
		}
	}

	public Dictionary<string, CustomNavigationPoint> CustomNavigationPointsDict
	{
		[CompilerGenerated]
		get
		{
			return this.m__E00C;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E00C = value;
		}
	}

	public _E49F ShootController
	{
		[CompilerGenerated]
		get
		{
			return this.m__E00D;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E00D = value;
		}
	}

	public _E219 GameDataTime
	{
		[CompilerGenerated]
		get
		{
			return this.m__E00E;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E00E = value;
		}
	}

	public Vector2 Lean
	{
		[CompilerGenerated]
		get
		{
			return this.m__E00F;
		}
		[CompilerGenerated]
		set
		{
			this.m__E00F = value;
		}
	}

	public Vector3 Destination
	{
		[CompilerGenerated]
		get
		{
			return this.m__E010;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E010 = value;
		}
	}

	public Vector3 NormalizedVelocity => this.m__E002.NormalizedVelocity;

	public bool HasPathAndNotComplete => this.m__E002.HasPathAndNoComplete;

	public bool IsCurrentPathComplete => this.m__E002.IsCurrentPathComplete;

	public bool CanSay => this.m__E004 < (float)Settings.PhrasePerMinute;

	public int MaxBulletCount
	{
		get
		{
			if (ShootController == null)
			{
				return 0;
			}
			Weapon item = ShootController.Item;
			if (item.ReloadMode == Weapon.EReloadMode.OnlyBarrel)
			{
				return BotDebugState.MaxBulletCount = item.Chambers.Length;
			}
			return BotDebugState.MaxBulletCount = item._E007().MaxCount;
		}
	}

	public int BulletCount
	{
		get
		{
			if (ShootController == null)
			{
				return 0;
			}
			Weapon item = ShootController.Item;
			if (item.ReloadMode == Weapon.EReloadMode.OnlyBarrel)
			{
				return BotDebugState.BulletCount = item.ChamberAmmoCount;
			}
			return BotDebugState.BulletCount = ((item._E007() != null) ? (item._E007().Count + item.ChamberAmmoCount) : 0);
		}
	}

	public _E103 BotsGroup
	{
		[CompilerGenerated]
		get
		{
			return this.m__E011;
		}
		[CompilerGenerated]
		set
		{
			this.m__E011 = value;
		}
	}

	public int Id => this.m__E003.PlayerId;

	public bool IsAI => false;

	public EPlayerSide Side => this.m__E003.Profile.Info.Side;

	public Transform Transform => this.m__E003.Transform;

	public Transform WeaponRoot => this.m__E003.WeaponRoot;

	public _E494 HealthController => this.m__E003.HealthController;

	public Weapon Weapon
	{
		get
		{
			if (ShootController == null || ShootController.Item == null)
			{
				return null;
			}
			return ShootController.Item;
		}
	}

	public Profile Profile => this.m__E003.Profile;

	public Player GetPlayer => this.m__E003;

	public _E100[] MainParts
	{
		[CompilerGenerated]
		get
		{
			return this.m__E012;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E012 = value;
		}
	}

	public EBotState BotState
	{
		get
		{
			return this.m__E001;
		}
		set
		{
			this.m__E001 = value;
		}
	}

	public event Action<Vector3, float> _E013
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E006 = (Action<Vector3, float>)Delegate.Combine(this.m__E006, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E006 = (Action<Vector3, float>)Delegate.Remove(this.m__E006, value);
		}
	}

	static BotOwner()
	{
		PathFinderManager._E000();
	}

	public void _E124(_E44B _E000, Vector3? _E001 = null)
	{
	}

	public static BotOwner _E000(Player _E000, GameObject _E001, _E219 _E002)
	{
		_E000.ProceduralWeaponAnimation.Mask = EProceduralAnimationMask.DrawDown;
		BotOwner botOwner = _E000.gameObject.AddComponent<BotOwner>();
		botOwner.name = _E914._E000(53141) + ++BotCount;
		botOwner.m__E003 = _E000;
		botOwner.m__E003.HealthController.DamageCoeff = botOwner.Settings.DamageCoeff;
		botOwner.MyHead = _E5BB._E015(botOwner.transform, _E914._E000(53145));
		botOwner.BotBrain = ((!(_E001 != null)) ? (UnityEngine.Object.Instantiate(Resources.Load(_E914._E000(5614), typeof(GameObject))) as GameObject) : UnityEngine.Object.Instantiate(_E001).gameObject);
		botOwner.BotBrain.transform.SetParent(botOwner.transform, worldPositionStays: false);
		botOwner.BotBrain.transform.localPosition = Vector3.zero;
		botOwner.BotBrain.SetActive(value: true);
		botOwner.GameDataTime = _E002;
		botOwner._E001();
		PlayerBones componentInChildren = botOwner.Transform.gameObject.GetComponentInChildren<PlayerBones>(includeInactive: true);
		botOwner.MainParts = _E100._E000(botOwner, componentInChildren);
		BotDebugger.Instance._E000(botOwner);
		return botOwner;
	}

	public void _E11E(EPhraseTrigger _E000, float _E001 = 0f)
	{
		this.m__E004++;
		this.m__E003._E11E(_E000, _E001);
	}

	private void _E001()
	{
		_E8D6<_E49D> obj = delegate(Result<_E49D> _E000)
		{
			if (_E000.Succeed && _E000.Value is _E49F)
			{
				ShootController = (_E49F)_E000.Value;
			}
			else
			{
				UnityEngine.Debug.LogError(_E914._E000(52273));
			}
		};
		_E343 equipment = this.m__E003._E003.Inventory.Equipment;
		if (equipment._E000(EquipmentSlot.FirstPrimaryWeapon).ContainedItem != null)
		{
			this.m__E003._E055(EquipmentSlot.FirstPrimaryWeapon, obj);
		}
		else if (equipment._E000(EquipmentSlot.SecondPrimaryWeapon).ContainedItem != null)
		{
			this.m__E003._E055(EquipmentSlot.SecondPrimaryWeapon, obj);
		}
		else if (equipment._E000(EquipmentSlot.Holster).ContainedItem != null)
		{
			this.m__E003._E055(EquipmentSlot.Holster, obj);
		}
		else
		{
			UnityEngine.Debug.LogError(_E914._E000(53130));
		}
	}

	public IEnumerator _E002(BotZone _E000, _E219 _E001, _E103 _E002)
	{
		GameDataTime = _E001;
		BotsGroup = _E002;
		CustomNavigationPoints = _E000._E002();
		yield return null;
		CustomNavigationPointsDict = ((IEnumerable<CustomNavigationPoint>)CustomNavigationPoints).ToDictionary((Func<CustomNavigationPoint, string>)(object)_E44C._E000);
		yield return null;
		this.m__E002 = new _E0DC(this, this.m__E003);
		yield return null;
		LookSensor = new _E10B(this);
		HearingSensor = new _E0D6(this);
		Memory = new _E0D7(this, BotsGroup);
		yield return null;
		DiversionHelper = _E0FC._E000();
		_E006();
		BotState = EBotState.PreActive;
	}

	private void _E003(_E44B _E000, float _E001)
	{
	}

	public void _E004(_E44B[] _E000)
	{
		foreach (_E44B obj in _E000)
		{
			if (obj != null && obj.GetPlayer != this.m__E003)
			{
				BotOwner component = obj.GetPlayer.GetComponent<BotOwner>();
				if (obj.Profile.Info.Side == this.m__E003.Side && component != null)
				{
					BotsGroup._E00D(component);
				}
				else
				{
					BotsGroup._E016(obj);
				}
			}
		}
	}

	private void _E005(Func<int, bool> _E000, _E44B _E001)
	{
		BotsGroup._E015(_E001);
		if (Memory.GoalEnemy.Person.Id == _E001.Id)
		{
			Memory.GoalEnemy = null;
		}
	}

	private void _E006()
	{
		this.m__E003._E000 += _E00A;
		this.m__E003.HealthController._E014 += _E008;
		this.m__E003.HealthController._E019 += _E007;
	}

	private void _E007(_E494 _E000)
	{
		_E009();
		Collider[] componentsInChildren = GetComponentsInChildren<Collider>();
		foreach (Collider collider in componentsInChildren)
		{
			collider.isTrigger = false;
		}
		if (HearingSensor != null)
		{
			HearingSensor._E001();
		}
	}

	private void _E008(EBodyPart _E000, float _E001, _E45F.EDamageType _E002, List<_E476> _E003)
	{
		if (_E002 != _E45F.EDamageType.Bloodloss)
		{
			Memory.DamageHaved = true;
		}
	}

	private void _E009()
	{
		this.m__E003._E000 -= _E00A;
		this.m__E003.HealthController._E014 -= _E008;
		this.m__E003.HealthController._E019 -= _E007;
	}

	private void _E00A(_E4DC _E000, EBodyPart _E001)
	{
		if (!(_E000.Player == null))
		{
			Vector3 position = _E000.Player.Position;
			BotsGroup._E011(position, 5550f);
			BotsGroup._E005(this);
		}
	}

	public void _E00B()
	{
		BotState = EBotState.Active;
		Memory._E00A();
		BotBrain.GetComponent<BehaviourTree>().enabled = true;
	}

	private void Update()
	{
		if (BotState == EBotState.PreActive && NavMesh.SamplePosition(this.m__E003.Position, out var _, 0.2f, -1))
		{
			_E00B();
		}
		if (BotState == EBotState.Active && this.m__E003.HealthController.IsAlive)
		{
			BotDebugState.CurrentCustomPath = ((CurrPath == null) ? null : CurrPath.Corners);
			_E00C();
			this.m__E002._E003();
			Memory._E003(Time.deltaTime);
			LookSensor._E001();
		}
	}

	private void FixedUpdate()
	{
		if (BotState == EBotState.Active)
		{
			this.m__E002._E004();
		}
	}

	private void _E00C()
	{
		if (this.m__E005 < 0f)
		{
			this.m__E005 = 60f;
			this.m__E004 = 0f;
		}
		if (this.m__E005 > 0f)
		{
			this.m__E005 -= Time.deltaTime;
		}
	}

	public void _E00D(_E8D5 _E000, float? _E001 = null)
	{
		List<Item> list = this.m__E003._E003.Inventory._E004().ToList();
		_E31D obj = null;
		for (int i = 0; i < list.Count; i++)
		{
			obj = list[i] as _E31D;
			if (obj != null)
			{
				break;
			}
		}
		if (obj != null)
		{
			this.m__E003._E051(obj, delegate(Result<_E4A5> result)
			{
				if (result.Value != null)
				{
					result.Value._E18F(delegate
					{
						this._E001();
						_E000();
					});
				}
			});
		}
		else
		{
			_E000();
		}
		if (_E001.HasValue)
		{
			this.m__E002._E00B(_E001.Value);
		}
	}

	public bool _E00E(out _E2B6 _E000)
	{
		_E000 = null;
		if (ShootController == null)
		{
			return false;
		}
		Weapon item = ShootController.Item;
		switch (item.ReloadMode)
		{
		case Weapon.EReloadMode.ExternalMagazine:
		{
			_E24F[] filters = item._E006().Filters;
			_E8E2 obj = (Item item2) => item2 is _E2B6 && filters.Any((_E24F obj2) => obj2._E000(item2)) && ((_E2B6)item2).Count > 0;
			_E000 = this.m__E003._E003._E0DA(obj).OfType<_E2B6>().FirstOrDefault();
			if (_E000 == null)
			{
				return false;
			}
			return ShootController._E147();
		}
		case Weapon.EReloadMode.InternalMagazine:
		case Weapon.EReloadMode.OnlyBarrel:
		{
			List<_E260> list = this.m__E003._E003._E0DA(_E00F).OfType<_E260>().ToList();
			return list.Count > 0;
		}
		default:
			return false;
		}
	}

	private bool _E00F(Item _E000)
	{
		Weapon item = ShootController.Item;
		return _E000 is _E260 && item.Chambers[0].Filters.Any((_E24F obj) => obj._E000(_E000)) && ((_E260)_E000).StackCount > 0;
	}

	public void _E010(_E8D5 _E000)
	{
		if (ShootController == null)
		{
			_E000(_E914._E000(52334));
			return;
		}
		Weapon item = ShootController.Item;
		if (!_E00E(out var obj))
		{
			return;
		}
		switch (item.ReloadMode)
		{
		case Weapon.EReloadMode.ExternalMagazine:
		{
			_E362 obj2 = null;
			if (item._E007() != null)
			{
				_E2B6 obj3 = item._E007();
				obj2 = (from obj4 in _E345._E001(this.m__E003._E003.Inventory.Equipment, obj3)
					select obj4._E002(obj3)).FirstOrDefault((_E362 obj4) => obj4 != null);
			}
			UnityEngine.Debug.Log(_E914._E000(52304) + obj.Id + _E914._E000(52315) + obj2.LocationInGrid);
			ShootController._E144(obj, obj2, _E000);
			break;
		}
		case Weapon.EReloadMode.InternalMagazine:
		case Weapon.EReloadMode.OnlyBarrel:
		{
			List<_E260> list = this.m__E003._E003._E0DA(_E00F).OfType<_E260>().ToList();
			if (list.Count > 0)
			{
				ShootController._E146(new _E23A(list), _E000);
			}
			else
			{
				_E000(_E914._E000(52290));
			}
			break;
		}
		}
	}

	public void _E011()
	{
		if (!this.m__E000)
		{
			this.m__E000 = true;
			if (ShootController != null)
			{
				ShootController._E13C(_E000: true);
			}
		}
	}

	public void _E012()
	{
		if (this.m__E000)
		{
			this.m__E000 = false;
			if (ShootController != null)
			{
				ShootController._E13C(_E000: false);
			}
		}
	}

	public void _E013(Vector2 _E000)
	{
		Lean = _E000;
	}

	public void _E014(float _E000)
	{
		this.m__E002._E00B(_E000);
	}

	public void _E015()
	{
		this.m__E002._E012();
	}

	public void _E016(float _E000)
	{
		this.m__E002._E015(_E000);
	}

	public void _E017()
	{
		this.m__E002._E011();
	}

	public void _E018(float _E000, float _E001 = 1f)
	{
		this.m__E002._E013(_E000, _E001);
	}

	public void _E019()
	{
		this.m__E002._E010();
	}

	public NavMeshPathStatus _E01A(Vector3 _E000)
	{
		Destination = _E000;
		return this.m__E002._E00F(_E000);
	}

	public void _E01B(float _E000 = 1f)
	{
		this.m__E002._E00E(_E000);
	}

	public void _E01C(Vector3 _E000, float _E001 = 1f)
	{
		this.m__E002._E00C(_E000);
	}

	public void _E01D(float _E000 = 1f)
	{
		this.m__E002._E00D(_E000);
	}

	public void _E01E(Player _E000, Vector3 _E001)
	{
		if (!LookSensor._E004(_E001) && !Physics.Linecast(_E001, WeaponRoot.position, _E5B4.HighPolyWithTerrainMask))
		{
			Memory.PressingLookPoint = _E001;
		}
		Memory._E009(this, _E000, _E001);
	}

	private void OnDrawGizmos()
	{
	}

	public void _E01F(bool _E000)
	{
		this.m__E003._E076();
		LookSensor._E000(_E000);
	}

	[CompilerGenerated]
	private void _E020(Result<_E49D> _E000)
	{
		if (_E000.Succeed && _E000.Value is _E49F)
		{
			ShootController = (_E49F)_E000.Value;
		}
		else
		{
			UnityEngine.Debug.LogError(_E914._E000(52273));
		}
	}

	[CompilerGenerated]
	private static bool _E021(_E362 _E000)
	{
		return _E000 != null;
	}
}
