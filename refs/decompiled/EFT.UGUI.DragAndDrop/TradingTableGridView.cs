using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UGUI.DragAndDrop;

public class TradingTableGridView : GridView
{
	[SerializeField]
	private FilterPanel _filterPanel;

	private new _E6A5._E6A9 m__E000;

	public new void _E000(_E23C _E000, _E6A5._E6A9 _E001)
	{
		this.m__E000 = _E001;
		_moveOnly = true;
		base._E000(_E000, null, InventoryOwner, _filterPanel, InventoryScreen);
	}

	protected override ItemView CreateItemView(Item item, LocationInGrid location, _E7BA inventoryScreen)
	{
		return TradingItemView._E000(item, location.r, this.m__E000, ItemController, ItemOwner, InventoryOwner, FilterPanel, _tooltip, TraderDealScreen.ETraderMode.Sale, _E009: false, _E00A: false, TradingItemViewType.TradingTable, inventoryScreen);
	}

	public override void _E2C6(DraggedItemView _E000, ItemView _E001, _E8D5 _E002)
	{
		LocationInGrid locationInGrid = CalculateItemLocation(_E000);
		_E000.OriginalItemView.Container._E2C5(_E000.OriginalItemView);
		this.m__E000._E001(_E000.Item, locationInGrid);
	}

	public override bool _E2C1(DraggedItemView _E000, ItemView _E001)
	{
		return this.m__E000._E005(_E000.Item) && _E42D._E001(_E000.Item, new _E362(Grid, CalculateItemLocation(_E000)), null);
	}

	protected override Color GetHighlightColor(Item item, _E35E from, ItemView targetItemView, LocationInGrid targetPlace)
	{
		if (targetItemView == null && this.m__E000._E005(item))
		{
			return GridView.ValidMoveColor;
		}
		return GridView.InvalidOperationColor;
	}
}
