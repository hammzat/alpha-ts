using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Systems.Effects;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.Rendering;

namespace EFT;

public class PlayerBody : MonoBehaviour
{
	[SerializeField]
	private Transform _meshTransform;

	public PlayerBones PlayerBones;

	public Skeleton SkeletonRootJoint;

	public Skeleton SkeletonHands;

	private Action m__E000;

	private Item m__E001;

	private int m__E002;

	public readonly Dictionary<EBodyModelPart, SkinnedMeshInfo> BodySkins = new Dictionary<EBodyModelPart, SkinnedMeshInfo>(default(_E5AE<EBodyModelPart>));

	private PluggableBone m__E003;

	private _E457[] m__E004;

	public readonly Dictionary<EquipmentSlot, Dress> Dresses = new Dictionary<EquipmentSlot, Dress>
	{
		{
			EquipmentSlot.ArmorVest,
			null
		},
		{
			EquipmentSlot.TacticalVest,
			null
		},
		{
			EquipmentSlot.Backpack,
			null
		},
		{
			EquipmentSlot.Helm,
			null
		},
		{
			EquipmentSlot.HeadGear,
			null
		},
		{
			EquipmentSlot.Headset,
			null
		}
	};

	private _E355 m__E005;

	private Slot[][] m__E006;

	private Slot[] m__E007;

	private Item m__E008;

	public EPointOfView PointOfView = EPointOfView.Undecided;

	[CompilerGenerated]
	private static Func<SkinnedMeshInfo, SkinnedMeshRenderer> m__E009;

	[CompilerGenerated]
	private static Func<Dress, bool> m__E00A;

	[CompilerGenerated]
	private static Func<Dress, bool> m__E00B;

	[CompilerGenerated]
	private static Func<Dress, _E457> m__E00C;

	public void _E000(_E512 _E000, _E343 _E001, int _E002)
	{
		this.m__E002 = _E002;
		foreach (KeyValuePair<EBodyModelPart, ResourceKey> item in _E000)
		{
			_E003(item, (item.Key != EBodyModelPart.Hands) ? SkeletonRootJoint : SkeletonHands);
		}
		if (_E000[EBodyModelPart.Hands].path == _E914._E000(30445))
		{
			this._E001(_E914._E000(2670), SkeletonHands);
		}
		this.m__E004 = new _E457[1]
		{
			new _E457
			{
				DecalType = EDecalTextureType.Blood,
				Renderers = BodySkins.Values.Select((SkinnedMeshInfo skinnedMeshInfo3) => skinnedMeshInfo3.SkinnedMeshRenderer).Cast<Renderer>().ToArray()
			}
		};
		EquipmentSlot[] array = Dresses.Keys.ToArray();
		foreach (EquipmentSlot equipmentSlot in array)
		{
			Dresses[equipmentSlot] = _E00C(_E001._E000(equipmentSlot).ContainedItem);
		}
		_E00D();
		SkinnedMeshInfo skinnedMeshInfo = BodySkins[EBodyModelPart.Feet];
		LegsView component = skinnedMeshInfo.GetComponent<LegsView>();
		if (component.HasHolster)
		{
			component._E000(this);
		}
		this.m__E007 = (component.HasHolster ? new Slot[3]
		{
			_E001._E000(EquipmentSlot.FirstPrimaryWeapon),
			_E001._E000(EquipmentSlot.SecondPrimaryWeapon),
			_E001._E000(EquipmentSlot.Holster)
		} : new Slot[2]
		{
			_E001._E000(EquipmentSlot.FirstPrimaryWeapon),
			_E001._E000(EquipmentSlot.SecondPrimaryWeapon)
		});
		this.m__E006 = new Slot[this.m__E007.Length][];
		for (int num2 = 0; num2 < this.m__E007.Length; num2++)
		{
			Item containedItem = this.m__E007[num2].ContainedItem;
			if (containedItem is Weapon)
			{
				this.m__E006[num2] = ((Weapon)containedItem).AllSlots.ToArray();
			}
		}
		SkinnedMeshInfo skinnedMeshInfo2 = BodySkins[EBodyModelPart.Hands];
		skinnedMeshInfo2.SkinnedMeshRenderer.shadowCastingMode = ShadowCastingMode.Off;
	}

	private void _E001(string _E000, Skeleton _E001)
	{
		this.m__E003 = _E049<_E024>.Instance._E000<PluggableBone>(_E000);
		this.m__E003._E000(_E001);
		Watch component = this.m__E003.GetComponent<Watch>();
		component._E000(new TimeSpan(0L));
	}

	public void _E002(EPointOfView _E000)
	{
		bool flag = _E000 == EPointOfView.ThirdPerson;
		foreach (SkinnedMeshInfo item in BodySkins.Values.Where((SkinnedMeshInfo skinnedMeshInfo2) => skinnedMeshInfo2 != BodySkins[EBodyModelPart.Feet] && skinnedMeshInfo2 != BodySkins[EBodyModelPart.Hands]))
		{
			item.SkinnedMeshRenderer.shadowCastingMode = (flag ? ShadowCastingMode.On : ShadowCastingMode.ShadowsOnly);
		}
		foreach (Dress item2 in Dresses.Values.Where((Dress dress) => dress != null))
		{
			item2._E1B0(_E000);
		}
		SkinnedMeshInfo skinnedMeshInfo = BodySkins[EBodyModelPart.Hands];
		skinnedMeshInfo.SkinnedMeshRenderer.enabled = _E000 == EPointOfView.FirstPerson;
		if (this.m__E003 != null)
		{
			this.m__E003.gameObject.SetActive(_E000 == EPointOfView.FirstPerson);
		}
	}

	public void _E003(KeyValuePair<EBodyModelPart, ResourceKey> _E000, Skeleton _E001)
	{
		SkinnedMeshInfo skinnedMeshInfo = _E049<_E024>.Instance._E001<SkinnedMeshInfo>(_E000.Value);
		skinnedMeshInfo._E001(_E001);
		skinnedMeshInfo.gameObject.layer = this.m__E002;
		skinnedMeshInfo.transform.SetParent(_meshTransform, worldPositionStays: false);
		if (BodySkins.ContainsKey(_E000.Key))
		{
			UnityEngine.Object.DestroyImmediate(BodySkins[_E000.Key].gameObject);
		}
		BodySkins[_E000.Key] = skinnedMeshInfo;
	}

	public void _E004(Item _E000)
	{
		this.m__E008 = _E000;
		for (int i = 0; i < this.m__E007.Length; i++)
		{
			_E009(PlayerBones.Holsters[i], this.m__E007[i].ContainedItem);
		}
	}

	public void _E005(_E355 _E000)
	{
		this.m__E005 = _E000;
		this.m__E005._E008 += _E008;
		this.m__E005._E009 += _E007;
		if (_E000 is _E356 obj)
		{
			obj._E001 += _E00B;
		}
	}

	public void _E006()
	{
		this.m__E005._E008 -= _E008;
		this.m__E005._E009 -= _E007;
		if (this.m__E005 is _E356 obj)
		{
			obj._E001 -= _E00B;
		}
		this.m__E005 = null;
	}

	private void _E007(_E335 _E000)
	{
		_E360 obj = _E000.From as _E360;
		if (_E000.Status == CommandStatus.Succeed && obj != null)
		{
			_E00A(_E000.Item, ((_E360)_E000.From).Slot, _E002: false);
		}
	}

	private void _E008(_E334 _E000)
	{
		_E360 obj = _E000.To as _E360;
		if (_E000.Status == CommandStatus.Succeed && obj != null)
		{
			_E00A(_E000.Item, obj.Slot, _E002: true);
		}
	}

	private void _E009(Transform _E000, Item _E001)
	{
		if (_E001 != null)
		{
			GameObject gameObject = _E049<_E4E2>.Instance._E00E(_E001);
			gameObject.transform.parent = _E000;
			gameObject.transform.localRotation = Quaternion.identity;
			gameObject.transform.localPosition = Vector3.zero;
			Transform transform = gameObject.transform._E013(_E914._E000(55214));
			if (transform == null)
			{
				Debug.LogError(_E914._E000(55191) + _E001);
				return;
			}
			Quaternion quaternion = Quaternion.Inverse(transform.rotation) * _E000.rotation;
			gameObject.transform.localRotation *= quaternion;
			Vector3 vector = _E000.position - transform.position;
			gameObject.transform.position += vector;
			gameObject.SetActive(this.m__E008 != _E001);
		}
	}

	private void _E00A(Item _E000, Slot _E001, bool _E002)
	{
		for (int i = 0; i < this.m__E007.Length; i++)
		{
			if (this.m__E007[i] == _E001)
			{
				if (_E000 is Weapon)
				{
					this.m__E006[i] = ((Weapon)_E000).AllSlots.ToArray();
				}
				for (int num = PlayerBones.Holsters[i].childCount - 1; num >= 0; num--)
				{
					AssetPoolObject._E000(PlayerBones.Holsters[i].GetChild(num).gameObject);
				}
				if (_E002)
				{
					_E009(PlayerBones.Holsters[i], this.m__E007[i].ContainedItem);
				}
				else if (this.m__E001 == _E000)
				{
					this.m__E001 = null;
					if (this.m__E000 != null)
					{
						this.m__E000();
						this.m__E000 = null;
					}
				}
				return;
			}
			if (this.m__E006[i] != null && this.m__E006[i].Contains(_E001))
			{
				for (int num2 = PlayerBones.Holsters[i].childCount - 1; num2 >= 0; num2--)
				{
					AssetPoolObject._E000(PlayerBones.Holsters[i].GetChild(num2).gameObject);
				}
				_E009(PlayerBones.Holsters[i], this.m__E007[i].ContainedItem);
				return;
			}
		}
		if (!Enum.IsDefined(typeof(EquipmentSlot), _E001.Id))
		{
			return;
		}
		EquipmentSlot key = (EquipmentSlot)(int)Enum.Parse(typeof(EquipmentSlot), _E001.Id);
		if (Dresses.ContainsKey(key))
		{
			if (_E002)
			{
				Dresses[key] = _E00C(_E000);
			}
			else if (Dresses[key] != null)
			{
				Dresses[key]._E1AE();
				AssetPoolObject._E001(Dresses[key].transform.parent.gameObject);
				Dresses[key] = null;
			}
			_E00D();
		}
	}

	private void _E00B(_E337 _E000)
	{
		this.m__E008 = _E000.Item;
		for (int i = 0; i < this.m__E007.Length; i++)
		{
			if (PlayerBones.Holsters[i].childCount > 0)
			{
				PlayerBones.Holsters[i].GetChild(0).gameObject.SetActive(this.m__E007[i].ContainedItem != this.m__E008);
			}
		}
	}

	private Dress _E00C(Item _E000)
	{
		if (_E000 == null)
		{
			return null;
		}
		GameObject gameObject = _E049<_E4E2>.Instance._E00A(_E000);
		DressItem component = gameObject.GetComponent<DressItem>();
		if (component == null)
		{
			Debug.LogError(string.Concat(_E000, _E914._E000(54398)));
			AssetPoolObject._E001(gameObject);
			return null;
		}
		component.transform.SetParent(_meshTransform, worldPositionStays: false);
		Dress component2 = component.DressPrefab.GetComponent<Dress>();
		component._E000(_E000: false);
		component2._E000(this, base.transform.FindChild(_E914._E000(54380)), _meshTransform);
		component2._E1B0(PointOfView);
		_E5BB._E01A(component2.gameObject, this.m__E002);
		return component2;
	}

	private void _E00D()
	{
		foreach (Dress value in Dresses.Values)
		{
			if (value != null)
			{
				value._E1AD();
			}
		}
	}

	public void _E00E(EffectsCommutator _E000, _E4DC _E001)
	{
		IEnumerable<_E457> enumerable = (from dress in Dresses.Values
			where dress != null
			select dress._E001()).Concat(this.m__E004);
		_E000._E000(enumerable, _E001.HitPoint, _E001.Direction);
	}

	public void _E00F()
	{
		EquipmentSlot[] array = Dresses.Keys.ToArray();
		foreach (EquipmentSlot key in array)
		{
			Dress dress = Dresses[key];
			if (!(dress == null))
			{
				dress._E1AE();
				AssetPoolObject._E001(dress.transform.parent.gameObject);
				Dresses[key] = null;
			}
		}
		if (this.m__E003 != null)
		{
			UnityEngine.Object.Destroy(this.m__E003.gameObject);
		}
		Transform[] holsters = PlayerBones.Holsters;
		foreach (Transform transform in holsters)
		{
			for (int num = transform.childCount - 1; num >= 0; num--)
			{
				AssetPoolObject._E000(transform.GetChild(num).gameObject);
			}
		}
	}

	public void _E010(Item _E000, Action _E001)
	{
		this.m__E001 = _E000;
		this.m__E000 = _E001;
	}

	[CompilerGenerated]
	private static SkinnedMeshRenderer _E011(SkinnedMeshInfo _E000)
	{
		return _E000.SkinnedMeshRenderer;
	}

	[CompilerGenerated]
	private bool _E012(SkinnedMeshInfo _E000)
	{
		return _E000 != BodySkins[EBodyModelPart.Feet] && _E000 != BodySkins[EBodyModelPart.Hands];
	}

	[CompilerGenerated]
	private static bool _E013(Dress _E000)
	{
		return _E000 != null;
	}

	[CompilerGenerated]
	private static bool _E014(Dress _E000)
	{
		return _E000 != null;
	}

	[CompilerGenerated]
	private static _E457 _E015(Dress _E000)
	{
		return _E000._E001();
	}
}
