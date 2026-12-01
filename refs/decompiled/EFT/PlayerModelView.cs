using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT;

public class PlayerModelView : UIElement
{
	[CompilerGenerated]
	private sealed class _E774
	{
		internal Profile _E000;

		internal Item _E001;

		internal Action _E002;

		internal PlayerModelView _E003;

		internal Slot _E000(EquipmentSlot _E000)
		{
			return this._E000.Inventory.Equipment._E000(_E000);
		}

		internal void _E001()
		{
			_E003._progressSpinner.Close();
			_E003.ModelGameObject = _E049<_E024>.Instance._E000<GameObject>(_E914._E000(49014));
			PlayerBody component = _E003.ModelGameObject.GetComponent<PlayerBody>();
			component._E000(this._E000.Customization, this._E000.Inventory.Equipment, LayerMask.NameToLayer(_E914._E000(47120)));
			component.BodySkins[EBodyModelPart.Hands].SkinnedMeshRenderer.enabled = false;
			Animator animator = null;
			if (this._E001 != null)
			{
				_E003.m__E000 = _E049<_E4E2>.Instance._E00E(this._E001).GetComponent<WeaponPrefab>();
				_E003.m__E000.transform.SetParent(_E003.ModelGameObject.transform);
				_E003.m__E000.transform.localPosition = Vector3.zero;
				_E003.m__E000.transform.localRotation = Quaternion.identity;
				Transform transform = _E5BB._E011(_E003.ModelGameObject.transform, _E914._E000(13360));
				_E003.m__E000._E000(transform);
				animator = transform.GetComponentInParent<Animator>();
			}
			Animator component2 = _E003.ModelGameObject.GetComponent<Animator>();
			bool flag = !_E5BD.DisabledForNow;
			if (animator != null)
			{
				animator.enabled = true;
				animator.SetBool(_E914._E000(52522), value: true);
				animator.SetBool(_E914._E000(25824), value: true);
				animator.Play(_E914._E000(48792));
			}
			component._E004(this._E001);
			UnityEngine.Object.DestroyImmediate(_E003.ModelGameObject.GetComponent<CharacterController>());
			_E003.ModelGameObject.transform.SetParent(_E003.transform);
			_E003.ModelGameObject.transform.localPosition = new Vector3(0f, -1f, 5f);
			_E003.ModelGameObject.transform.localRotation = new Quaternion(0f, 180f, 0f, 0f);
			_E003.ModelGameObject.transform.localScale = Vector3.one;
			_E5BB._E01A(_E003.ModelGameObject, LayerMask.NameToLayer(_E914._E000(47120)));
			_E003.ModelGameObject.GetComponent<MenuPlayerPoser>().PlayerAnimatorController = component2;
			_E003.ModelGameObject.GetComponent<MenuPlayerPoser>()._E000(animator);
			if (_E002 != null)
			{
				_E002();
			}
		}
	}

	[SerializeField]
	private ProgressSpinner _progressSpinner;

	private new WeaponPrefab m__E000;

	private new _E01F<_E02C>._E020[] m__E001;

	private _E1A8 m__E002;

	[CompilerGenerated]
	private GameObject m__E003;

	[CompilerGenerated]
	private static Func<Slot, Item> m__E004;

	[CompilerGenerated]
	private static Func<Item, bool> m__E005;

	[CompilerGenerated]
	private static Func<ResourceKey, string> m__E006;

	[CompilerGenerated]
	private static Func<Item, string> m__E007;

	[CompilerGenerated]
	private static Func<string, bool> _E008;

	[CompilerGenerated]
	private static Func<string, _E01F<_E02C>._E020> _E009;

	public GameObject ModelGameObject
	{
		[CompilerGenerated]
		get
		{
			return this.m__E003;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E003 = value;
		}
	}

	public void _E000(Profile _E000, Action _E001 = null, float _E002 = 0f)
	{
		base._E000();
		List<Slot> source = new EquipmentSlot[4]
		{
			EquipmentSlot.FirstPrimaryWeapon,
			EquipmentSlot.SecondPrimaryWeapon,
			EquipmentSlot.Holster,
			EquipmentSlot.Scabbard
		}.Select((EquipmentSlot equipmentSlot) => _E000.Inventory.Equipment._E000(equipmentSlot)).ToList();
		Item item = source.Select((Slot slot) => slot.ContainedItem).FirstOrDefault((Item item2) => item2 != null);
		this.m__E001 = (from text in new string[2]
			{
				_E914._E000(49014),
				_E914._E000(2670)
			}.Concat(_E000.Customization.Values.Select((ResourceKey resourceKey) => resourceKey.path)).Concat(from item2 in _E000.Inventory.Equipment._E005()
				select item2.Prefab.path into value
				where !string.IsNullOrEmpty(value)
				select value)
			select _E049<_E024>.Instance._E004(text)).ToArray();
		_progressSpinner._E000();
		_E027._E006(this.m__E001, delegate
		{
			_progressSpinner.Close();
			ModelGameObject = _E049<_E024>.Instance._E000<GameObject>(_E914._E000(49014));
			PlayerBody component = ModelGameObject.GetComponent<PlayerBody>();
			component._E000(_E000.Customization, _E000.Inventory.Equipment, LayerMask.NameToLayer(_E914._E000(47120)));
			component.BodySkins[EBodyModelPart.Hands].SkinnedMeshRenderer.enabled = false;
			Animator animator = null;
			if (item != null)
			{
				this.m__E000 = _E049<_E4E2>.Instance._E00E(item).GetComponent<WeaponPrefab>();
				this.m__E000.transform.SetParent(ModelGameObject.transform);
				this.m__E000.transform.localPosition = Vector3.zero;
				this.m__E000.transform.localRotation = Quaternion.identity;
				Transform transform = _E5BB._E011(ModelGameObject.transform, _E914._E000(13360));
				this.m__E000._E000(transform);
				animator = transform.GetComponentInParent<Animator>();
			}
			Animator component2 = ModelGameObject.GetComponent<Animator>();
			bool flag = !_E5BD.DisabledForNow;
			if (animator != null)
			{
				animator.enabled = true;
				animator.SetBool(_E914._E000(52522), value: true);
				animator.SetBool(_E914._E000(25824), value: true);
				animator.Play(_E914._E000(48792));
			}
			component._E004(item);
			UnityEngine.Object.DestroyImmediate(ModelGameObject.GetComponent<CharacterController>());
			ModelGameObject.transform.SetParent(base.transform);
			ModelGameObject.transform.localPosition = new Vector3(0f, -1f, 5f);
			ModelGameObject.transform.localRotation = new Quaternion(0f, 180f, 0f, 0f);
			ModelGameObject.transform.localScale = Vector3.one;
			_E5BB._E01A(ModelGameObject, LayerMask.NameToLayer(_E914._E000(47120)));
			ModelGameObject.GetComponent<MenuPlayerPoser>().PlayerAnimatorController = component2;
			ModelGameObject.GetComponent<MenuPlayerPoser>()._E000(animator);
			if (_E001 != null)
			{
				_E001();
			}
		}, this.m__E002 = new _E1A8(), new _E5D0<float>(_progressSpinner._E001));
	}

	public void _E001(GameObject _E000)
	{
		base._E000();
		ModelGameObject = _E000.gameObject;
	}

	public override void Close()
	{
		if (!base.gameObject.activeSelf)
		{
			Debug.LogError(_E914._E000(48960));
			return;
		}
		this.m__E002._E000();
		if (this.m__E000 != null)
		{
			AssetPoolObject._E000(this.m__E000.gameObject);
			this.m__E000 = null;
		}
		if (ModelGameObject != null)
		{
			ModelGameObject.GetComponent<PlayerBody>()._E00F();
			UnityEngine.Object.DestroyImmediate(ModelGameObject);
			ModelGameObject = null;
		}
		_E01E._E000(this.m__E001);
		this.m__E001 = null;
		base.Close();
	}

	[CompilerGenerated]
	private static Item _E002(Slot _E000)
	{
		return _E000.ContainedItem;
	}

	[CompilerGenerated]
	private static bool _E003(Item _E000)
	{
		return _E000 != null;
	}

	[CompilerGenerated]
	private static string _E004(ResourceKey _E000)
	{
		return _E000.path;
	}

	[CompilerGenerated]
	private static string _E005(Item _E000)
	{
		return _E000.Prefab.path;
	}

	[CompilerGenerated]
	private static bool _E006(string _E000)
	{
		return !string.IsNullOrEmpty(_E000);
	}

	[CompilerGenerated]
	private static _E01F<_E02C>._E020 _E007(string _E000)
	{
		return _E049<_E024>.Instance._E004(_E000);
	}
}
