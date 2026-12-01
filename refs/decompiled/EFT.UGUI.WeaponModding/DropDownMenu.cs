using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UGUI.WeaponModding;

public class DropDownMenu : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E7DC
	{
		internal _E24F[] _E000;

		internal bool _E000(Item _E000)
		{
			return _E347._E003(_E000, this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E7DD
	{
		internal Item _E000;

		internal _E360 _E001;

		internal DropDownMenu _E002;

		internal void _E000(string _E000)
		{
			if (string.IsNullOrEmpty(_E000))
			{
				StaticManager.Instance._E001(0.4f, delegate
				{
					_E002.m__E001._E0DC(this._E000, this._E001);
				});
			}
		}

		internal void _E001()
		{
			_E002.m__E001._E0DC(this._E000, this._E001);
		}
	}

	[CompilerGenerated]
	private sealed class _E7DE
	{
		internal Item _E000;

		internal _E362 _E000(_E284 _E000, _E23C _E001)
		{
			return _E001._E002(this._E000);
		}
	}

	[SerializeField]
	private ModdingItem _noneItem;

	[SerializeField]
	private RectTransform _itemsContainer;

	private ModdingScreenSlotView m__E000;

	private _E357 m__E001;

	private _E284[] m__E002;

	private Action<ModdingScreenSlotView> m__E003;

	private Action<ModdingScreenSlotView> m__E004;

	[CompilerGenerated]
	private static Func<_E284, IEnumerable<_E23C>> m__E005;

	[CompilerGenerated]
	private static Func<_E362, bool> m__E006;

	public event Action<ModdingScreenSlotView> _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E003 = (Action<ModdingScreenSlotView>)Delegate.Combine(this.m__E003, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E003 = (Action<ModdingScreenSlotView>)Delegate.Remove(this.m__E003, value);
		}
	}

	public event Action<ModdingScreenSlotView> _E001
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E004 = (Action<ModdingScreenSlotView>)Delegate.Combine(this.m__E004, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E004 = (Action<ModdingScreenSlotView>)Delegate.Remove(this.m__E004, value);
		}
	}

	public void Start()
	{
		_noneItem._E000(null, _E001: false);
		_noneItem._E000 += _E001;
	}

	public void _E000(ModdingScreenSlotView _E000, _E284[] _E001, _E357 _E002)
	{
		this.m__E000 = _E000;
		this.m__E001 = _E002;
		this.m__E002 = _E001;
		for (int num = _itemsContainer.childCount - 1; num >= 0; num--)
		{
			UnityEngine.Object.DestroyImmediate(_itemsContainer.GetChild(num).gameObject);
		}
		_E24F[] filters = _E000.Slot.Filters;
		IEnumerable<Item> enumerable = from item in _E347._E002(_E001)
			where _E347._E003(item, filters)
			select item;
		foreach (Item item in enumerable)
		{
			ModdingItem moddingItem = UnityEngine.Object.Instantiate(Resources.Load<ModdingItem>(_E914._E000(85955)));
			moddingItem.transform.SetParent(_itemsContainer, worldPositionStays: false);
			moddingItem._E000(item, !this.m__E001._E0D6(item));
			moddingItem._E000 += this._E001;
		}
		if (this.m__E003 != null)
		{
			this.m__E003(_E000);
		}
		_E004();
		base.gameObject.SetActive(value: true);
	}

	private void _E001(Item _E000)
	{
		Item containedItem = this.m__E000.Slot.ContainedItem;
		_E360 obj = new _E360(this.m__E000.Slot);
		if (_E000 == null)
		{
			if (containedItem != null)
			{
				_E049<GUISounds>.Instance._E001(containedItem.ItemSound, EInventorySoundType.use);
				_E35E obj2 = _E002(containedItem);
				if (obj2 != null)
				{
					this.m__E001._E0DC(containedItem, obj2);
					return;
				}
				PreloaderUI._E005(_E914._E000(47021)._E000());
				_E003();
			}
			else
			{
				_E003();
			}
			return;
		}
		_E049<GUISounds>.Instance._E001(_E000.ItemSound, EInventorySoundType.use);
		if (containedItem != null)
		{
			_E35E obj3 = _E002(containedItem);
			if (obj3 != null)
			{
				this.m__E001._E0DC(containedItem, obj3, delegate(string value)
				{
					if (string.IsNullOrEmpty(value))
					{
						StaticManager.Instance._E001(0.4f, delegate
						{
							this.m__E001._E0DC(_E000, obj);
						});
					}
				});
			}
			else
			{
				PreloaderUI._E005(_E914._E000(47021)._E000());
				_E003();
			}
		}
		else
		{
			this.m__E001._E0DC(_E000, obj);
		}
	}

	private _E35E _E002(Item _E000)
	{
		return (from obj in this.m__E002
			from _E001 in obj.Containers.OfType<_E23C>()
			select _E001._E002(_E000)).FirstOrDefault((_E362 obj) => obj != null);
	}

	public void _E003()
	{
		if (this.m__E004 != null)
		{
			this.m__E004(this.m__E000);
		}
		this.m__E000 = null;
		base.gameObject.SetActive(value: false);
	}

	private void _E004()
	{
		base.transform.position = this.m__E000.MenuAnchor.position;
	}

	private void Update()
	{
		_E004();
	}

	[CompilerGenerated]
	private static IEnumerable<_E23C> _E005(_E284 _E000)
	{
		return _E000.Containers.OfType<_E23C>();
	}

	[CompilerGenerated]
	private static bool _E006(_E362 _E000)
	{
		return _E000 != null;
	}
}
