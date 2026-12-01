using EFT.InventoryLogic;
using EFT.UGUI.DragAndDrop;
using UnityEngine;

public class TraderGridView : TradingGridView
{
	public override bool _E2C1(DraggedItemView _E000, ItemView _E001)
	{
		return false;
	}

	protected override Color GetHighlightColor(Item item, _E35E from, ItemView targetItemView, LocationInGrid targetPlace)
	{
		return GridView.InvalidOperationColor;
	}
}
