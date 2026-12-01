using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UGUI.DragAndDrop;

public class TradingGridView : GridView
{
	private new _E6A5._E6A9 m__E000;

	private bool m__E001;

	private bool m__E002;

	[SerializeField]
	private FilterPanel _filterPanel;

	private TraderDealScreen.ETraderMode m__E003;

	[CompilerGenerated]
	private static Func<_E6A5._E6A6, IEnumerable<_E6A5._E6A8>> _E004;

	[CompilerGenerated]
	private static Func<_E6A5._E6A8, Item> _E005;

	public new void _E000(_E23C _E000, _E6A5._E6A9 _E001, _E357 _E002, TraderDealScreen.ETraderMode _E003, bool _E004, bool _E005, _E7BA _E006)
	{
		this.m__E000 = _E001;
		this.m__E003 = _E003;
		this.m__E002 = _E005;
		this.m__E001 = _E004;
		base._E000(_E000, _E002, InventoryOwner, _filterPanel, _E006);
		this.m__E000._E000 += this._E001;
		this._E001();
	}

	private void _E001()
	{
		HashSet<Item> hashSet = ((this.m__E000.CurrentRequisites == null) ? null : new HashSet<Item>(from _E000 in this.m__E000.CurrentRequisites.SelectMany((_E6A5._E6A6 _E000) => _E000.PreparedItems)
			select _E000.Item));
		foreach (TradingItemView item in base._E000.Cast<TradingItemView>())
		{
			item._E001(hashSet?.Contains(item.Item) ?? false);
		}
	}

	protected override ItemView CreateItemView(Item item, LocationInGrid location, _E7BA inventoryScreen)
	{
		return TradingItemView._E000(item, location.r, this.m__E000, ItemController, ItemOwner, InventoryOwner, FilterPanel, _tooltip, this.m__E003, this.m__E001, this.m__E002, TradingItemViewType.Person, inventoryScreen);
	}

	public override void _E2BA()
	{
		this.m__E000._E000 -= _E001;
		base._E2BA();
	}

	[CompilerGenerated]
	private static IEnumerable<_E6A5._E6A8> _E002(_E6A5._E6A6 _E000)
	{
		return _E000.PreparedItems;
	}

	[CompilerGenerated]
	private static Item _E003(_E6A5._E6A8 _E000)
	{
		return _E000.Item;
	}
}
