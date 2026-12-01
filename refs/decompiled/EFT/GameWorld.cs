using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Systems.Effects;
using EFT.Ballistics;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT;

[_E0CE(-2000)]
public class GameWorld : MonoBehaviour, _E141
{
	[CompilerGenerated]
	private sealed class _E132
	{
		internal _E17E _E000;

		internal bool _E000(_E573 _E000)
		{
			return _E000.Id == this._E000.Id;
		}
	}

	[CompilerGenerated]
	private sealed class _E133
	{
		internal string _E000;

		internal bool _E000(Player.PlayerInventoryController _E000)
		{
			return _E000.ID == this._E000;
		}
	}

	private readonly Dictionary<Weapon, BallisticCalculator> m__E000 = new Dictionary<Weapon, BallisticCalculator>();

	public readonly List<BallisticCalculator> BallisticCalculatorsCachedList = new List<BallisticCalculator>();

	private readonly List<BallisticCalculator> m__E001 = new List<BallisticCalculator>();

	public readonly List<_E135> LootList = new List<_E135>(1000);

	public readonly List<Player> RegisteredPlayers = new List<Player>(40);

	private static int m__E002;

	private static int m__E003;

	private static int m__E004;

	private static int m__E005;

	protected Dictionary<string, Turnable> Turnables = new Dictionary<string, Turnable>();

	protected EffectsCommutator _effectsCommutator;

	private BallisticCollider m__E006;

	internal World _E007;

	private _E01F<_E02C>._E020[] m__E008;

	private static Action<Grenade> m__E009;

	private static Action<GrenadeCartridge> m__E00A;

	[CompilerGenerated]
	private static Func<BallisticCalculator, bool> m__E00B;

	[CompilerGenerated]
	private static Func<LootItem, _E17E> m__E00C;

	[CompilerGenerated]
	private static Func<LootableContainer, bool> m__E00D;

	[CompilerGenerated]
	private static Func<LootableContainer, _E17E> m__E00E;

	[CompilerGenerated]
	private static Func<Player, Player.PlayerInventoryController> m__E00F;

	public static event Action<Grenade> _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			GameWorld.m__E009 = (Action<Grenade>)Delegate.Combine(GameWorld.m__E009, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			GameWorld.m__E009 = (Action<Grenade>)Delegate.Remove(GameWorld.m__E009, value);
		}
	}

	public static event Action<GrenadeCartridge> _E001
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			GameWorld.m__E00A = (Action<GrenadeCartridge>)Delegate.Combine(GameWorld.m__E00A, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			GameWorld.m__E00A = (Action<GrenadeCartridge>)Delegate.Remove(GameWorld.m__E00A, value);
		}
	}

	BallisticCalculator _E141._E059(Weapon _E000, int _E001, Player _E002)
	{
		BallisticCalculator ballisticCalculator = BallisticCalculator._E000(base.gameObject, _E001, _E061, _E002, _E000);
		this.m__E000[_E000] = ballisticCalculator;
		BallisticCalculatorsCachedList.Add(ballisticCalculator);
		return ballisticCalculator;
	}

	void _E141._E05A(Grenade _E000)
	{
		if (GameWorld.m__E009 != null)
		{
			GameWorld.m__E009(_E000);
		}
		_E000._E000 += _E002;
	}

	void _E141._E05A(GrenadeCartridge _E000)
	{
		if (GameWorld.m__E00A != null)
		{
			GameWorld.m__E00A(_E000);
		}
		_E000._E000 += this._E000;
	}

	public void _E05B(Weapon _E000)
	{
		BallisticCalculator item = this.m__E000[_E000];
		this.m__E000.Remove(_E000);
		this.m__E001.Add(item);
		BallisticCalculatorsCachedList.Remove(item);
	}

	private void _E000(Player _E000, _E260 _E001, Item _E002, Vector3 _E003)
	{
		float num = 5f;
		float num2 = 3f;
		Collider[] array = Physics.OverlapSphere(_E003, num);
		Collider[] array2 = array;
		foreach (Collider collider in array2)
		{
			BallisticCollider component = collider.gameObject.GetComponent<BallisticCollider>();
			if (!(component != null))
			{
				continue;
			}
			float num3 = Vector3.Distance(component.transform.position, _E003);
			if (!(num3 > num))
			{
				float num4 = 300f;
				float t = 0f;
				if (num3 > num2)
				{
					float num5 = (num - num3) / num;
					num4 *= num5 * num5;
					t = num5;
				}
				_E061(new _E4DD(_E001, 0, 0, Vector3.zero, Vector3.zero, 0f, num4, 0f, 0f, 0f, 0f, 0, 0, null, null, 1f, _E000, _E002, -1)
				{
					HittedBallisticCollider = component,
					Fragments = new _E4DD[0]
				});
				Player componentInParent = component.GetComponentInParent<Player>();
				if (componentInParent != null)
				{
					componentInParent.HealthController._E1BB(0f, Mathf.Lerp(0f, 1.22f, t));
				}
			}
		}
	}

	private void _E001(LampController _E000)
	{
	}

	private void _E002(_E31D _E000, Vector3 _E001, Grenade _E002)
	{
		Collider[] array = Physics.OverlapSphere(_E001, _E000.MaxExplosionDistance * 1.5f, GameWorld.m__E004);
		Collider[] array2 = array;
		foreach (Collider collider in array2)
		{
			Player component = collider.gameObject.GetComponent<Player>();
			if (component != null)
			{
				_E003(_E000, _E001, _E002, component);
				continue;
			}
			LampController component2 = collider.gameObject.GetComponent<LampController>();
			if (component2 != null)
			{
				_E004(_E000, _E001, _E002, component2);
			}
			else if (collider.transform.parent != null)
			{
				WindowBreaker component3 = collider.transform.parent.GetComponent<WindowBreaker>();
				if (component3 != null)
				{
					_E005(_E000, _E001, _E002, component3);
				}
			}
		}
	}

	private void _E003(_E31D _E000, Vector3 _E001, Grenade _E002, Player _E003)
	{
		float num = Vector3.Distance(_E003.transform.position, _E001);
		float num2 = Mathf.InverseLerp(_E000.MaxExplosionDistance * 1.5f, _E000.MinExplosionDistance, num);
		if (_E003.PointOfView == EPointOfView.FirstPerson && num2 > 0f)
		{
			_E003.ProceduralWeaponAnimation.StartCoroutine(_E003.ProceduralWeaponAnimation._E000(num2));
		}
		if (num > _E000.MaxExplosionDistance)
		{
			return;
		}
		float num3 = _E000.GetThrowDamMax;
		int num4 = UnityEngine.Random.Range(0, 4);
		if (num < _E000.MinExplosionDistance)
		{
			float num5 = (_E000.MinExplosionDistance - num) / _E000.MinExplosionDistance;
			float t = num5;
			num4 += 2;
			_E003.HealthController._E1BB(0f, Mathf.Lerp(0f, 1.6f, t));
		}
		else
		{
			float num6 = (_E000.MaxExplosionDistance - num) / _E000.MaxExplosionDistance;
			num3 *= num6;
		}
		BodyPartCollider[] bodyPartColliders = _E003.PlayerBones.BodyPartColliders;
		for (int i = 0; i < num4; i++)
		{
			BodyPartCollider bodyPartCollider = bodyPartColliders[UnityEngine.Random.Range(0, bodyPartColliders.Length)];
			if (!Physics.Linecast(_E001, bodyPartCollider.transform.position, GameWorld.m__E005))
			{
				bodyPartCollider._E085(new _E4DC(new _E4DD(_E000, 0, 0, Vector3.zero, Vector3.zero, 0f, num3, 0f, 0f, 0f, 0f, 0, 0, null, null, 1f, _E002.Player, _E002.GrenadeItem, -1)
				{
					HittedBallisticCollider = bodyPartCollider,
					Fragments = new _E4DD[0]
				}));
			}
		}
	}

	private void _E004(_E31D _E000, Vector3 _E001, Grenade _E002, LampController _E003)
	{
		float num = Vector3.Distance(_E003.transform.position, _E001);
		_E003._E0BC(Mathf.InverseLerp(_E000.MaxExplosionDistance * 2f, _E000.MinExplosionDistance / 2f, num));
		if (!(num > _E000.MinExplosionDistance * 2f) && !Physics.Linecast(_E001, _E003.transform.position, GameWorld.m__E005))
		{
			_E003._E0BD(Turnable.State.Destroyed);
		}
	}

	private void _E005(_E31D _E000, Vector3 _E001, Grenade _E002, WindowBreaker _E003)
	{
		Vector3 vector = _E003.transform.position - _E001;
		float magnitude = vector.magnitude;
		bool flag = false;
		if (magnitude <= _E000.MinExplosionDistance)
		{
			flag = true;
		}
		else if (magnitude <= _E000.MaxExplosionDistance)
		{
			float num = 1f - (magnitude - _E000.MinExplosionDistance) / (_E000.MaxExplosionDistance - _E000.MinExplosionDistance);
			if (UnityEngine.Random.value <= num)
			{
				flag = true;
			}
		}
		if (flag)
		{
			vector = vector.normalized;
			Vector3 vector2 = vector * (_E000.MaxExplosionDistance - magnitude) * 5f;
			int num2 = (int)Mathf.Lerp(1f, 10f, (_E000.MaxExplosionDistance - magnitude) / _E000.MaxExplosionDistance);
			_E003._E00E(vector2, num2);
		}
	}

	internal virtual void _E05C(World _E000)
	{
		this._E007 = _E000;
	}

	public void _E006(Turnable _E000)
	{
		if (!Turnables.ContainsKey(_E000.Id))
		{
			Turnables.Add(_E000.Id, _E000);
		}
	}

	public virtual void _E05D(Turnable _E000, Turnable.State _E001)
	{
		_E000._E0BD(_E001);
	}

	public virtual IEnumerator _E05E(_E4E1 _E000, _E5CF<_E134> _E001 = null)
	{
		UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
		yield return PreloadBundles();
		this.m__E008 = _E049<_E024>.Instance._E005(GetPreloadedBundles());
		yield return _E027._E008(this.m__E008);
		_E5B0._E000();
		GameObject gameObject = _E049<_E024>.Instance._E000<GameObject>(_E914._E000(28848));
		gameObject.transform.position = new Vector3(float.MaxValue, float.MaxValue, float.MaxValue);
		this.m__E006 = gameObject.GetComponent<BallisticCollider>();
		if (!_E049<_E4E2>.Instantiated)
		{
			_E4E2 obj = new _E4E2();
			_E049<_E4E2>._E000(obj);
		}
		_E049<_E4E2>.Instance.UsePools = true;
		yield return _E049<_E4E2>.Instance._E1F4(base.transform, _E049<_E25D>.Instance.ItemTemplates, base.StartCoroutine, _E000, _E001);
	}

	public void _E007<_E000>(_E000 _E000) where _E000 : MonoBehaviour, _E135
	{
		LootList.Add(_E000);
	}

	public void _E008(_E135 _E000)
	{
		_E000._E065();
		LootList.Remove(_E000);
	}

	internal void _E009(string _E000)
	{
		_E181 obj = _E000._E001<_E181>();
		_E00A(obj);
	}

	internal void _E00A(_E181 _E000)
	{
		_E573[] first = UnityEngine.Object.FindObjectsOfType<StaticLoot>();
		first = first.Concat(UnityEngine.Object.FindObjectsOfType<LootableContainer>()).ToArray();
		_E17E current;
		foreach (_E17E item in _E000)
		{
			current = item;
			if (current.Item is AmmoBox)
			{
				_E00B((AmmoBox)current.Item);
			}
			else if (current.Item is IContainerCollection)
			{
				foreach (AmmoBox item2 in _E347._E004(new IContainerCollection[1] { (IContainerCollection)current.Item }).OfType<AmmoBox>())
				{
					_E00B(item2);
				}
			}
			if (current.IsStatic)
			{
				_E573 obj = first.FirstOrDefault((_E573 obj2) => obj2.Id == current.Id);
				if (obj == null)
				{
					Debug.LogError(current.Id + _E914._E000(3650));
				}
				if (obj is StaticLoot)
				{
					LootItem._E000(((StaticLoot)obj).gameObject, current.Item, current.Item.ShortName, this, current.Id);
				}
				else if (obj is LootableContainer)
				{
					LootItem._E001((LootableContainer)obj, current.Item, current.Item.ShortName, this, current.Id);
				}
			}
			else if (!(current is _E17F))
			{
				GameObject gameObject = _E049<_E4E2>.Instance._E00D(current.Item);
				if (gameObject != null)
				{
					gameObject.transform.position = current.Position;
					gameObject.transform.rotation = Quaternion.Euler(current.Rotation);
					LootItem._E003(gameObject, current.Item, current.Item.ShortName, this);
				}
				else
				{
					Debug.LogError(current.Id);
				}
			}
		}
	}

	private static void _E00B(AmmoBox _E000)
	{
		string text = _E000.Cartridges.Filters[0].AcceptableNodes[0];
		_E260 obj = (_E260)_E049<_E25D>.Instance._E000(Guid.NewGuid().ToString(), text, null);
		obj.StackObjectsCount = UnityEngine.Random.Range(6, _E000.MaxCount);
		_E000.Cartridges.Add(obj);
	}

	protected virtual IEnumerator PreloadBundles()
	{
		yield break;
	}

	protected virtual string[] GetPreloadedBundles()
	{
		return _E12F.BUNDLES_TO_PRELOAD;
	}

	public LootItem _E05F(Item _E000, Player _E001, bool _E002 = false)
	{
		GameObject gameObject = _E049<_E4E2>.Instance._E00D(_E000);
		LootItem lootItem = LootItem._E003(gameObject, _E000, _E000.ShortName, this);
		lootItem.transform.position = ((!_E002) ? (_E001.WeaponRoot.position + _E001.HandsRotation * new Vector3(0f, 0f, 0.5f)) : _E001.WeaponRoot.position);
		lootItem.transform.rotation = _E001.WeaponRoot.rotation * Quaternion.Euler(90f, 0f, 0f);
		Rigidbody component = lootItem.GetComponent<Rigidbody>();
		Vector3 vector = _E001.HandsRotation * new Vector3(0f, 1f, 1f);
		component.velocity = ((!_E002) ? vector : (Vector3.up / 2f + vector / 2f));
		if (_E002)
		{
			component.angularVelocity = new Vector3(UnityEngine.Random.Range(-3f, 3f), UnityEngine.Random.Range(-3f, 3f), 2f * Mathf.Sign(UnityEngine.Random.Range(-1, 2)));
		}
		else
		{
			component.angularVelocity = new Vector3(0f, -2f, -2f);
		}
		component.velocity += _E001.Velocity / 2f;
		return lootItem;
	}

	public void _E060()
	{
		throw new NotImplementedException();
	}

	protected virtual void Start()
	{
		GameWorld.m__E002 = LayerMask.GetMask(_E914._E000(3662), _E914._E000(3633), _E914._E000(3645));
		GameWorld.m__E003 = LayerMask.GetMask(_E914._E000(3620));
		GameWorld.m__E004 = LayerMask.GetMask(_E914._E000(3604), _E914._E000(3633));
		GameWorld.m__E005 = LayerMask.GetMask(_E914._E000(3620));
	}

	public virtual void _E061(_E4DD _E000)
	{
		if (!_E000.IsFlyingOutOfTime)
		{
			_E4DC obj = new _E4DC(_E000);
			_E000.HittedBallisticCollider._E085(obj);
		}
	}

	public virtual void _E062(string _E000)
	{
	}

	public virtual void _E063(string _E000, Turnable.State _E001)
	{
	}

	public virtual void _E064(_E4DC _E000)
	{
		if (null == _E000.HittedBallisticCollider)
		{
			_E000.HittedBallisticCollider = this.m__E006;
		}
		_E000.HittedBallisticCollider._E085(_E000);
	}

	protected virtual void FixedUpdate()
	{
		float deltaTime = Time.deltaTime;
		for (int i = 0; i < BallisticCalculatorsCachedList.Count; i++)
		{
			BallisticCalculator ballisticCalculator = BallisticCalculatorsCachedList[i];
			ballisticCalculator._E004(deltaTime);
		}
		for (int j = 0; j < this.m__E001.Count; j++)
		{
			BallisticCalculator ballisticCalculator2 = this.m__E001[j];
			ballisticCalculator2._E004(deltaTime);
		}
		if (this.m__E001.Count > 0)
		{
			List<BallisticCalculator> list = this.m__E001.Where((BallisticCalculator _E000) => _E000.Shots.Count == 0).ToList();
			for (int num = 0; num < list.Count; num++)
			{
				BallisticCalculator ballisticCalculator3 = list[num];
				UnityEngine.Object.DestroyImmediate(ballisticCalculator3);
				this.m__E001.Remove(ballisticCalculator3);
			}
		}
	}

	protected virtual void OnDestroy()
	{
	}

	public void _E00C()
	{
		foreach (_E135 loot in LootList)
		{
			if ((UnityEngine.Object)loot != null)
			{
				loot._E065();
			}
		}
		LootList.Clear();
		_E00D();
	}

	private void _E00D()
	{
		if (_E049<_E4E2>.Instantiated)
		{
			_E4E2 instance = _E049<_E4E2>.Instance;
			if (instance != null)
			{
				instance._E001();
				instance.UsePools = false;
			}
			global::_E01E._E000(this.m__E008);
			this.m__E008 = null;
		}
	}

	public static InteractableObject _E00E(Ray _E000, out RaycastHit _E001)
	{
		return (!Physics.Raycast(_E000, out _E001, EFTHardSettings.Instance.LOOT_RAYCAST_DISTANCE, GameWorld.m__E002)) ? null : _E001.collider.gameObject.GetComponentInParent<InteractableObject>();
	}

	public string _E00F()
	{
		return UnityEngine.Object.FindObjectsOfType<LootItem>().Select(delegate(LootItem _E000)
		{
			_E17E obj = ((!(_E000 is Corpse)) ? new _E17E() : new _E17F
			{
				Customization = ((Corpse)_E000).Customization
			});
			obj.Position = _E000.transform.position;
			obj.Rotation = _E000.transform.rotation.eulerAngles;
			obj.Item = _E000.ItemOwner.RootItem;
			obj.Id = _E000.StaticId;
			obj.IsStatic = _E000.StaticId != null;
			return obj;
		}).Concat(from _E000 in UnityEngine.Object.FindObjectsOfType<LootableContainer>()
			where _E000.ItemOwner != null
			select new _E17E
			{
				Position = _E000.transform.position,
				Rotation = _E000.transform.rotation.eulerAngles,
				Item = _E000.ItemOwner.RootItem,
				Id = _E000.Id,
				IsStatic = true
			})
			._E000();
	}

	public static LootItem _E010(string _E000, Vector3 _E001)
	{
		Collider[] array = Physics.OverlapSphere(_E001, 100f, GameWorld.m__E002, QueryTriggerInteraction.Collide);
		Collider[] array2 = array;
		foreach (Collider collider in array2)
		{
			LootItem componentInParent = collider.gameObject.GetComponentInParent<LootItem>();
			if (componentInParent != null)
			{
				Item rootItem = componentInParent.ItemOwner.RootItem;
				if (rootItem.Id == _E000)
				{
					return componentInParent;
				}
			}
		}
		Debug.LogError(_E914._E000(3613) + _E000 + _E914._E000(3833) + _E001);
		return _E012(_E000);
	}

	public static _E355 _E011(string _E000, Vector3 _E001)
	{
		Collider[] array = Physics.OverlapSphere(_E001, 100f, GameWorld.m__E002, QueryTriggerInteraction.Collide);
		foreach (Collider collider in array)
		{
			LootItem componentInParent = collider.gameObject.GetComponentInParent<LootItem>();
			if (componentInParent != null)
			{
				Item rootItem = componentInParent.ItemOwner.RootItem;
				if (rootItem.Id == _E000)
				{
					return componentInParent.ItemOwner;
				}
			}
			LootableContainer componentInParent2 = collider.gameObject.GetComponentInParent<LootableContainer>();
			if (componentInParent2 != null)
			{
				return componentInParent2.ItemOwner;
			}
		}
		Debug.LogError(_E914._E000(3613) + _E000 + _E914._E000(3833) + _E001);
		return null;
	}

	public static LootItem _E012(string _E000)
	{
		LootItem[] array = UnityEngine.Object.FindObjectsOfType<LootItem>();
		foreach (LootItem lootItem in array)
		{
			Item rootItem = lootItem.ItemOwner.RootItem;
			if (rootItem.Id == _E000)
			{
				return lootItem;
			}
		}
		Debug.LogError(_E914._E000(3819) + _E000);
		return null;
	}

	public static WorldInteractiveObject _E013(Vector3 _E000, string _E001)
	{
		Collider[] array = Physics.OverlapSphere(_E000, 15f, GameWorld.m__E002);
		foreach (Collider collider in array)
		{
			WorldInteractiveObject worldInteractiveObject = collider.gameObject.GetComponentInParent<WorldInteractiveObject>();
			if (worldInteractiveObject == null)
			{
				worldInteractiveObject = collider.gameObject.GetComponent<WorldInteractiveObject>();
			}
			if (worldInteractiveObject != null && worldInteractiveObject.Id == _E001)
			{
				return worldInteractiveObject;
			}
		}
		return null;
	}

	public void _E014(Player _E000)
	{
		RegisteredPlayers.Add(_E000);
	}

	public void _E015(Player _E000)
	{
		RegisteredPlayers.Remove(_E000);
	}

	public _E35E _E016(_E364 _E000)
	{
		return _E017(_E000.Container.ParentId).Parent._E000()._E100(_E000);
	}

	public Item _E017(string _E000)
	{
		List<Player> registeredPlayers = RegisteredPlayers;
		for (int i = 0; i < registeredPlayers.Count; i++)
		{
			Player player = registeredPlayers[i];
			_E355 obj = player._E003;
			if (_E018(_E000, obj, out var result))
			{
				return result;
			}
		}
		List<_E135> lootList = LootList;
		for (int j = 0; j < lootList.Count; j++)
		{
			_E135 obj2 = lootList[j];
			LootItem lootItem = obj2 as LootItem;
			if (lootItem != null)
			{
				_E355 itemOwner = lootItem.ItemOwner;
				if (_E018(_E000, itemOwner, out var result2))
				{
					return result2;
				}
			}
			LootableContainer lootableContainer = obj2 as LootableContainer;
			if (lootableContainer != null)
			{
				_E359 itemOwner2 = lootableContainer.ItemOwner;
				if (_E018(_E000, itemOwner2, out var result3))
				{
					return result3;
				}
			}
		}
		return null;
	}

	private bool _E018(string _E000, _E355 _E001, out Item _E002)
	{
		if (_E001 != null)
		{
			if (_E001.RootItem is IContainerCollection containerCollection)
			{
				Item item = containerCollection._E000(_E000);
				if (item != null)
				{
					_E002 = item;
					return true;
				}
			}
			if (_E001.RootItem.Id == _E000)
			{
				_E002 = _E001.RootItem;
				return true;
			}
		}
		_E002 = null;
		return false;
	}

	public _E359 _E019(string _E000)
	{
		return RegisteredPlayers.Select((Player player) => player._E003).FirstOrDefault((Player.PlayerInventoryController playerInventoryController) => playerInventoryController.ID == _E000);
	}

	[CompilerGenerated]
	private static bool _E01A(BallisticCalculator _E000)
	{
		return _E000.Shots.Count == 0;
	}

	[CompilerGenerated]
	private static _E17E _E01B(LootItem _E000)
	{
		_E17E obj = ((!(_E000 is Corpse)) ? new _E17E() : new _E17F
		{
			Customization = ((Corpse)_E000).Customization
		});
		obj.Position = _E000.transform.position;
		obj.Rotation = _E000.transform.rotation.eulerAngles;
		obj.Item = _E000.ItemOwner.RootItem;
		obj.Id = _E000.StaticId;
		obj.IsStatic = _E000.StaticId != null;
		return obj;
	}

	[CompilerGenerated]
	private static bool _E01C(LootableContainer _E000)
	{
		return _E000.ItemOwner != null;
	}

	[CompilerGenerated]
	private static _E17E _E01D(LootableContainer _E000)
	{
		return new _E17E
		{
			Position = _E000.transform.position,
			Rotation = _E000.transform.rotation.eulerAngles,
			Item = _E000.ItemOwner.RootItem,
			Id = _E000.Id,
			IsStatic = true
		};
	}

	[CompilerGenerated]
	private static Player.PlayerInventoryController _E01E(Player _E000)
	{
		return _E000._E003;
	}
}
