using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Animations;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT;

public sealed class Firearms : ObjectInHands
{
	[CompilerGenerated]
	private sealed class _E4E0
	{
		internal RainCondensator[] _E000;

		internal bool _E000(RainCondensator _E000)
		{
			return this._E000.Contains(_E000);
		}
	}

	private const string m__E000 = "shellport";

	private const string m__E001 = "patron_in_weapon";

	private FirearmsEffects m__E002;

	private readonly List<SightView> m__E003 = new List<SightView>();

	private Transform m__E004;

	private Transform[] m__E005;

	private AmmoPoolObject[] m__E006;

	private static WeaponSounds m__E007;

	private TacticalComboVisualController[] m__E008;

	private SightModVisualControllers[] m__E009;

	private ShellExtractionData m__E00A;

	private Transform m__E00B;

	private Vector3 m__E00C;

	private GameObject m__E00D;

	private WeaponCubeMapper m__E00E;

	private List<RainCondensator> m__E00F;

	private bool m__E010;

	[CompilerGenerated]
	private static Func<Renderer, bool> m__E011;

	[CompilerGenerated]
	private static Func<Renderer, RainCondensator> m__E012;

	[CompilerGenerated]
	private static Func<IContainerCollection, IEnumerable<IContainer>> m__E013;

	public override void _E1F2(ProceduralWeaponAnimation _E000, ContainerCollectionView _E001, bool _E002, Transform _E003 = null)
	{
		base._E1F2(_E000, _E001, _E002, _E003);
		this.m__E010 = _E002;
		this.m__E002 = base.gameObject.AddComponent<FirearmsEffects>();
		this.m__E002._E002(_E003);
		this.m__E00B = _E003;
		this.m__E003.AddRange(base.gameObject.GetComponentsInChildren<SightView>());
		this._E001();
		this._E002();
		_E019();
		if (Firearms.m__E007 == null)
		{
			Firearms.m__E007 = _E049<_E024>.Instance._E000<WeaponSounds>(_E914._E000(3041));
		}
		this.m__E002._E002(_E003);
		this.m__E00E = _E003.GetChild(0).gameObject.AddComponent<WeaponCubeMapper>();
		this.m__E00E._E000();
		if (this.m__E010)
		{
			this.m__E00F = Firearms._E000(_E003.GetChild(0).gameObject).ToList();
		}
		this.m__E00A = GetComponent<ShellExtractionData>();
	}

	private static IEnumerable<RainCondensator> _E000(GameObject _E000)
	{
		return from renderer in _E000.GetComponentsInChildren<Renderer>(includeInactive: true)
			where renderer.transform.parent.GetComponent<Shell>() == null
			select renderer.gameObject.AddComponent<RainCondensator>();
	}

	public void OnDestroy()
	{
		if (this.m__E00E != null)
		{
			UnityEngine.Object.Destroy(this.m__E00E);
		}
		if (this.m__E002 != null)
		{
			UnityEngine.Object.Destroy(this.m__E002);
		}
		if (this.m__E00F == null)
		{
			return;
		}
		foreach (RainCondensator item in this.m__E00F)
		{
			UnityEngine.Object.Destroy(item);
		}
	}

	private void _E001()
	{
		this.m__E004 = _E5BB._E015(this.m__E00B, _E914._E000(53519));
		this.m__E00C = this.m__E004.localPosition;
	}

	private void _E002()
	{
		List<Transform> list = _E5BB._E018(this.m__E00B, _E914._E000(53749), _E002: false);
		bool flag = this.m__E005 == null;
		if (!flag)
		{
			foreach (Transform item in list)
			{
				flag |= !this.m__E005.Contains(item);
			}
		}
		if (!flag)
		{
			return;
		}
		this.m__E005 = list.ToArray();
		this.m__E006 = new AmmoPoolObject[this.m__E005.Length];
		for (int i = 0; i < this.m__E005.Length; i++)
		{
			Transform transform = this.m__E005[i];
			if (transform.childCount > 0)
			{
				Transform child = transform.GetChild(0);
				AssetPoolObject._E000(child.gameObject);
			}
		}
		if (this.m__E005 == null)
		{
			Debug.LogError(_E914._E000(53732));
		}
	}

	public void _E003(_E260 _E000, int _E001 = 0)
	{
		if (this.m__E006[_E001] != null)
		{
			AssetPoolObject._E000(this.m__E006[_E001].gameObject);
			this.m__E006[_E001] = null;
		}
		GameObject gameObject = _E011(_E000, this.m__E005[_E001]);
		gameObject.transform.SetParent(this.m__E005[_E001]);
		AmmoPoolObject component = gameObject.GetComponent<AmmoPoolObject>();
		if (component != null)
		{
			component._E001(_E000.IsUsed);
		}
		this.m__E006[_E001] = component;
	}

	public void _E004(_E260 _E000, int _E001 = 0)
	{
		this.m__E00D = _E011(_E000, this.m__E004);
		this.m__E00D.transform.parent = this.m__E004;
	}

	public void _E005(int _E000 = 0)
	{
		AmmoPoolObject ammoPoolObject = this.m__E006[_E000];
		if (ammoPoolObject != null)
		{
			AssetPoolObject._E000(ammoPoolObject.gameObject);
			this.m__E006[_E000] = null;
		}
	}

	public void _E006(int _E000 = 0)
	{
		this.m__E006[_E000]._E001(_E000: true);
	}

	public void _E007(bool _E000, int _E001 = 0)
	{
		this.m__E005[_E001].gameObject.SetActive(_E000);
	}

	public IEnumerator _E008(Item _E000, Vector3 _E001)
	{
		yield return new WaitForEndOfFrame();
		AmmoPoolObject ammoPoolObject = _E00C(_E000, _E001);
		ammoPoolObject._E001(_E000: true);
	}

	public IEnumerator _E009(Item _E000, Vector3 _E001)
	{
		yield return new WaitForEndOfFrame();
		this.m__E00D.transform.parent = null;
		Vector3 vector = this.m__E00A._E000();
		Vector3 vector2 = this.m__E00A._E001();
		Vector3 vector3 = this.m__E004.localPosition - this.m__E00C;
		Vector3 vector4 = vector3 * this.m__E00A._E002() + vector2;
		AmmoPoolObject ammoPoolObject = _E00E(vector4, vector, this.m__E00D, _E001);
		ammoPoolObject._E002();
		ammoPoolObject._E001(_E000: false);
	}

	public void _E00A(Item _E000, Vector3 _E001)
	{
		StartCoroutine(_E008(_E000, _E001));
	}

	public void _E00B(Item _E000, Vector3 _E001)
	{
		StartCoroutine(_E009(_E000, _E001));
	}

	private AmmoPoolObject _E00C(Item _E000, Vector3 _E001)
	{
		this.m__E00D.transform.parent = null;
		Vector3 vector = this.m__E00A._E003();
		Vector3 vector2 = this.m__E00A._E004();
		Vector3 vector3 = this.m__E004.localPosition - this.m__E00C;
		Vector3 vector4 = vector3 * this.m__E00A._E005() + vector2;
		AmmoPoolObject ammoPoolObject = _E00E(vector4, vector, this.m__E00D, _E001);
		ammoPoolObject._E002();
		return ammoPoolObject;
	}

	public void _E00D(Item _E000, int _E001 = 0)
	{
		this.m__E00D.transform.parent = null;
		Vector3 vector = this.m__E00A._E006();
		Vector3 vector2 = this.m__E00A._E007();
		Vector3 vector3 = this.m__E004.localPosition - this.m__E00C;
		Vector3 vector4 = vector3 * this.m__E00A._E008() + vector2;
		AmmoPoolObject ammoPoolObject = _E00E(vector4, vector, this.m__E00D, Vector3.zero);
		ammoPoolObject._E001(_E000: true);
		ammoPoolObject._E002(3f);
	}

	private static AmmoPoolObject _E00E(Vector3 _E000, Vector3 _E001, GameObject _E002, Vector3 _E003)
	{
		AmmoPoolObject component = _E002.GetComponent<AmmoPoolObject>();
		component.BulletCollider.isTrigger = false;
		Rigidbody bulleteRigidbody = component.BulleteRigidbody;
		bulleteRigidbody.isKinematic = false;
		bulleteRigidbody.velocity = bulleteRigidbody.rotation * _E000 + _E003;
		component.RotationVector = _E001;
		_E002.layer = LayerMask.NameToLayer(_E914._E000(53255));
		ECaliber eCaliber = ((!_E002.name.Contains(_E914._E000(53697))) ? (_E002.name.Contains(_E914._E000(53701)) ? ECaliber.Shell12Cal : ECaliber.Shell556Mm) : ECaliber.Shell9Mm);
		component.Shell._E000(eCaliber);
		component.Shell.CollisionAction = _E00F;
		return component;
	}

	private static void _E00F(Vector3 _E000, BaseBallistic.ESurfaceSound _E001, ECaliber _E002)
	{
		SoundBank soundBank = null;
		float num = 1f;
		switch (_E001)
		{
		case BaseBallistic.ESurfaceSound.Concrete:
		case BaseBallistic.ESurfaceSound.Asphalt:
			soundBank = _E002 switch
			{
				ECaliber.Shell9Mm => Firearms.m__E007.Shell9mmConcrete, 
				ECaliber.Shell556Mm => Firearms.m__E007.Shell556mmConcrete, 
				ECaliber.Shell12Cal => Firearms.m__E007.Shell12calConcrete, 
				_ => null, 
			};
			break;
		case BaseBallistic.ESurfaceSound.Metal:
			soundBank = _E002 switch
			{
				ECaliber.Shell9Mm => Firearms.m__E007.Shell9mmMetal, 
				ECaliber.Shell556Mm => Firearms.m__E007.Shell556mmMetal, 
				ECaliber.Shell12Cal => Firearms.m__E007.Shell12calMetal, 
				_ => null, 
			};
			break;
		case BaseBallistic.ESurfaceSound.Wood:
			soundBank = _E002 switch
			{
				ECaliber.Shell9Mm => Firearms.m__E007.Shell9mmWood, 
				ECaliber.Shell556Mm => Firearms.m__E007.Shell556mmWood, 
				ECaliber.Shell12Cal => Firearms.m__E007.Shell12calWood, 
				_ => null, 
			};
			break;
		case BaseBallistic.ESurfaceSound.Soil:
		case BaseBallistic.ESurfaceSound.Gravel:
			soundBank = _E002 switch
			{
				ECaliber.Shell9Mm => Firearms.m__E007.Shell9mmSoil, 
				ECaliber.Shell556Mm => Firearms.m__E007.Shell556mmSoil, 
				ECaliber.Shell12Cal => Firearms.m__E007.Shell12calSoil, 
				_ => null, 
			};
			break;
		case BaseBallistic.ESurfaceSound.Grass:
			soundBank = _E002 switch
			{
				ECaliber.Shell9Mm => Firearms.m__E007.Shell9mmSoil, 
				ECaliber.Shell556Mm => Firearms.m__E007.Shell556mmSoil, 
				ECaliber.Shell12Cal => Firearms.m__E007.Shell12calSoil, 
				_ => null, 
			};
			num = 0.6f;
			break;
		}
		if (soundBank != null)
		{
			_E049<BetterAudio>.Instance._E00C(_E000, soundBank, _E6C3._E00A(_E000), num, -1f);
		}
	}

	private static void _E010(GameObject _E000)
	{
		List<Transform> list = _E5BB._E018(_E000.transform, _E914._E000(53274), _E002: false);
		foreach (Transform item in list)
		{
			item.gameObject.SetActive(value: false);
		}
	}

	private static GameObject _E011(Item _E000, Transform _E001)
	{
		GameObject gameObject = null;
		gameObject = _E049<_E4E2>.Instance._E00A(_E000);
		if (gameObject == null)
		{
			Debug.LogError(string.Concat(_E914._E000(53706), _E000.Prefab, _E914._E000(53682)));
			gameObject = UnityEngine.Object.Instantiate(Resources.Load<GameObject>(_E914._E000(1892)));
		}
		if (_E001 != null)
		{
			gameObject.transform.position = _E001.position;
			gameObject.transform.rotation = _E001.rotation;
			gameObject.transform.localRotation *= Quaternion.Euler(90f, 0f, 0f);
		}
		return gameObject;
	}

	public void _E012()
	{
		this.m__E002._E000();
	}

	public void _E013()
	{
		this.m__E002._E001();
	}

	public void _E014(bool _E000)
	{
		foreach (SightView item in this.m__E003)
		{
			if (_E000)
			{
				item._E001();
			}
			else
			{
				item._E000();
			}
		}
	}

	public override void _E1F3(EPointOfView _E000)
	{
		base._E1F3(_E000);
		if (null != this.m__E002)
		{
			this.m__E002.enabled = true;
		}
		else
		{
			Debug.LogWarning(_E914._E000(53695) + base.transform);
		}
	}

	public void _E015(Slot _E000, GameObject _E001)
	{
		Transform parent = ContainerCollectionView._E004(_E000);
		ContainerCollectionView._E001(_E001.transform);
		_E001.transform.parent = parent;
		_E001.transform.localPosition = Vector3.zero;
		_E001.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
		_E001.transform.localScale = Vector3.one;
		_E5BB._E01A(_E001, LayerMask.NameToLayer(_E914._E000(3604)));
		this._E001();
		_E002();
		if (this.m__E010)
		{
			this.m__E00F.AddRange(Firearms._E000(_E001));
		}
		_E1F3(_pointOfView);
		if (_E000.Id == EWeaponModType.mod_scope.ToString())
		{
			_E014(_E000: true);
		}
		_E019();
		if (_E000.Id != EWeaponModType.mod_magazine.ToString())
		{
			base._proceduralWeaponAnimation._E005();
		}
		if (_E000.Id == EWeaponModType.mod_muzzle.ToString())
		{
			this.m__E002._E003();
		}
	}

	public void _E016(Slot _E000)
	{
		if (_E000.ContainedItem is IContainerCollection containerCollection)
		{
			ContainerCollectionView._E003(_E347._E004(new IContainerCollection[1] { containerCollection }).Concat(new Item[1] { _E000.ContainedItem }).OfType<IContainerCollection>()
				.SelectMany((IContainerCollection containerCollection2) => containerCollection2.Containers));
		}
		Transform transform = ContainerCollectionView._E004(_E000);
		int index = transform.childCount - 1;
		Transform child = transform.GetChild(index);
		if (this.m__E010)
		{
			RainCondensator[] componentsInChildren = child.GetComponentsInChildren<RainCondensator>(includeInactive: true);
			this.m__E00F.RemoveAll((RainCondensator value) => componentsInChildren.Contains(value));
		}
		AssetPoolObject._E000(child.gameObject);
		if (_E000.Id == EWeaponModType.mod_scope.ToString())
		{
			_E014(_E000: false);
		}
		else if (_E000.Id == EWeaponModType.mod_muzzle.ToString())
		{
			this.m__E002._E003();
		}
		_E019();
		if (_E000.Id != EWeaponModType.mod_magazine.ToString())
		{
			base._proceduralWeaponAnimation._E005();
		}
	}

	public void _E017(bool _E000)
	{
		base._proceduralWeaponAnimation.IsAiming = _E000;
	}

	internal void _E018()
	{
		base._proceduralWeaponAnimation._E011();
	}

	private void _E019()
	{
		this.m__E008 = this.m__E00B.GetComponentsInChildren<TacticalComboVisualController>();
		this.m__E009 = this.m__E00B.GetComponentsInChildren<SightModVisualControllers>();
	}

	public void _E01A(_E2B6 _E000, EWeaponModType _E001)
	{
		string text = _E001.ToString();
		Transform transform = _E5BB._E011(this.m__E00B, text);
		GameObject gameObject = transform.GetChild(0).gameObject;
		GameObject gameObject2 = _E049<_E4E2>.Instance._E00D(_E000);
		gameObject2.transform.position = gameObject.transform.position;
		gameObject2.transform.rotation = gameObject.transform.rotation;
		AssetPoolObject._E000(gameObject);
		LootItem._E003(gameObject2, _E000, _E000.ShortName, _E049<GameWorld>.Instance);
	}

	public void _E01B()
	{
		TacticalComboVisualController[] array = this.m__E008;
		foreach (TacticalComboVisualController tacticalComboVisualController in array)
		{
			tacticalComboVisualController._E000();
		}
	}

	public void _E01C()
	{
		SightModVisualControllers[] array = this.m__E009;
		foreach (SightModVisualControllers sightModVisualControllers in array)
		{
			sightModVisualControllers._E000();
		}
	}

	[CompilerGenerated]
	private static bool _E01D(Renderer _E000)
	{
		return _E000.transform.parent.GetComponent<Shell>() == null;
	}

	[CompilerGenerated]
	private static RainCondensator _E01E(Renderer _E000)
	{
		return _E000.gameObject.AddComponent<RainCondensator>();
	}

	[CompilerGenerated]
	private static IEnumerable<IContainer> _E01F(IContainerCollection _E000)
	{
		return _E000.Containers;
	}
}
