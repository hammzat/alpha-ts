using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UGUI.WeaponModding;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UGUI;

public class DropdownItemSelector : MonoBehaviour, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField]
	private GameObject _itemPrefab;

	[SerializeField]
	private GameObject _container;

	[SerializeField]
	private Toggle _toggle;

	private readonly List<ModdingItem> m__E000 = new List<ModdingItem>();

	private ModdingItem m__E001;

	private ModdingItem m__E002;

	private _E357 m__E003;

	private Action<Item> m__E004;

	public event Action<Item> _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E004 = (Action<Item>)Delegate.Combine(this.m__E004, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E004 = (Action<Item>)Delegate.Remove(this.m__E004, value);
		}
	}

	private void Awake()
	{
		_toggle.onValueChanged.AddListener(_E006);
	}

	public void _E000(IEnumerable<Item> _E000, _E357 _E001, Item _E002, bool _E003)
	{
		this._E001();
		this.m__E003 = _E001;
		foreach (Item item in _E000)
		{
			this._E002(item);
		}
		if (_E003)
		{
			this.m__E002 = this._E002(null);
		}
		_E004(_E002);
		_E008();
	}

	private void _E001()
	{
		foreach (ModdingItem item in this.m__E000)
		{
			item._E005();
			UnityEngine.Object.Destroy(item.gameObject);
		}
		this.m__E000.Clear();
		this.m__E001 = null;
		this.m__E002 = null;
	}

	private ModdingItem _E002(Item _E000)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(_itemPrefab);
		gameObject.transform.SetParent(_container.transform);
		gameObject.transform.localPosition = Vector3.zero;
		gameObject.SetActive(value: true);
		ModdingItem component = gameObject.GetComponent<ModdingItem>();
		component._E000(_E000, !this.m__E003._E0D6(_E000));
		component._E000 += _E003;
		this.m__E000.Add(component);
		return component;
	}

	private void _E003(Item _E000)
	{
		if (!(this.m__E001 != null) || this.m__E001._item != _E000)
		{
			_E004(_E000);
			if (this.m__E004 != null)
			{
				this.m__E004(_E000);
			}
		}
	}

	private void _E004(Item _E000)
	{
		if (_E000 != null && this.m__E002 != null)
		{
			this.m__E002.transform.SetAsFirstSibling();
		}
		ModdingItem moddingItem = _E005(_E000);
		moddingItem.transform.SetAsFirstSibling();
		this.m__E001 = moddingItem;
		_toggle.isOn = false;
	}

	private ModdingItem _E005(Item _E000)
	{
		foreach (ModdingItem item in this.m__E000)
		{
			if (item._item != _E000)
			{
				continue;
			}
			return item;
		}
		return null;
	}

	private void _E006(bool _E000)
	{
		if (_E000)
		{
			_E007();
		}
		else
		{
			_E008();
		}
	}

	private void _E007()
	{
		foreach (ModdingItem item in this.m__E000)
		{
			item.gameObject.SetActive(value: true);
		}
	}

	private void _E008()
	{
		foreach (ModdingItem item in this.m__E000)
		{
			if (item != this.m__E001)
			{
				item.gameObject.SetActive(value: false);
			}
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_toggle.gameObject.SetActive(value: true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_toggle.gameObject.SetActive(value: false);
	}
}
