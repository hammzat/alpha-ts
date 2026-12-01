using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EFT.InventoryLogic;

[_E07A(typeof(_E255))]
public class Slot : IContainer
{
	public readonly string Id;

	public readonly bool Required;

	public readonly _E24F[] Filters;

	private Item _containedItem;

	public Item ContainedItem
	{
		get
		{
			return _containedItem;
		}
		set
		{
			if (value.Parent != null)
			{
				throw new _E37D(string.Concat(_E914._E000(11898), value, _E914._E000(11883), this, _E914._E000(11886), value.Parent));
			}
			_containedItem = value;
			value.Parent = new _E360(this);
		}
	}

	public string ID => Id;

	public IEnumerable<Item> Items
	{
		get
		{
			if (ContainedItem != null)
			{
				yield return ContainedItem;
			}
		}
	}

	public Item ParentItem { get; private set; }

	public Slot(Slot _E000, Item _E001)
		: this(_E000.Id, _E000.Filters, _E000.Required)
	{
		ParentItem = _E001;
	}

	public Slot(string _E000, _E24F[] _E001, bool _E002)
	{
		Id = _E000;
		ParentItem = null;
		Required = _E002;
		Filters = _E001;
	}

	public bool _E000(Item _E000)
	{
		if (_E000 == null)
		{
			return false;
		}
		if (Filters == null)
		{
			Debug.LogWarningFormat(_E914._E000(11970), ID);
			return true;
		}
		if (Filters.Length == 0)
		{
			return true;
		}
		for (int i = 0; i < Filters.Length; i++)
		{
			_E24F obj = Filters[i];
			if (obj._E000(_E000))
			{
				return true;
			}
		}
		return false;
	}

	public bool _E001(Item _E000)
	{
		return !(ParentItem.Parent._E000() is _E32E obj) || obj._E0D6(_E000);
	}

	public int _E002(Item _E000)
	{
		Weapon weapon = _E000 as Weapon;
		_E260 obj = _E000 as _E260;
		if ((!_E001(_E000) && obj == null) || (weapon != null && weapon.GetMissingVitalParts.Any()))
		{
			return 0;
		}
		return (this._E000(_E000) && ContainedItem == null) ? 1 : 0;
	}

	public bool Add(Item item)
	{
		if (_E002(item) >= item.StackObjectsCount)
		{
			ContainedItem = item;
			return true;
		}
		return false;
	}

	public bool _E003(Item _E000)
	{
		return _E000 != null && ContainedItem == _E000;
	}

	public bool _E004(Item _E000)
	{
		if (_E003(_E000))
		{
			_containedItem = null;
			_E000.Parent = null;
			return true;
		}
		return false;
	}

	public bool _E005(Item _E000, Item _E001)
	{
		return _E003(_E000) && this._E000(_E001);
	}

	public override string ToString()
	{
		return _E914._E000(11927) + Id + _E914._E000(10702) + ParentItem;
	}

	public _E360 _E006(Item _E000)
	{
		return (_E002(_E000) != _E000.StackObjectsCount) ? null : new _E360(this);
	}
}
