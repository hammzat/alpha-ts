using EFT.InventoryLogic;

namespace EFT.UGUI.DragAndDrop;

public class BoundSlotView : QuickSlotView
{
	private new Slot m__E000;

	public override _E35E _E2BB(Item _E000)
	{
		return null;
	}

	public void _E000(EBoundItem _E000, Slot _E001, _E357 _E002, _E356 _E003, _E7BA _E004)
	{
		this.m__E000 = _E001;
		ItemController = _E002;
		InventoryOwner = _E003;
		InventoryScreen = _E004;
		InventoryOwner._E008 += this._E004;
		InventoryOwner._E009 += this._E003;
		Item containedItem = this.m__E000.ContainedItem;
		if (containedItem != null)
		{
			SetItemView(QuickSlotItemView._E000(containedItem, _E002, _E003, _E004));
		}
		else
		{
			base._E000(_E000: false);
		}
		ShowInfoPanel(containedItem);
		_hotKey.text = GameSettings.Instance.Shared.GetBoundItemNames[_E000];
		base.gameObject.SetActive(value: true);
		InventoryOwner._E001 += this._E001;
		InventoryOwner._E002 += this._E002;
	}

	private void _E001(_E337 _E000)
	{
		if (this.m__E000.ContainedItem == _E000.Item)
		{
			base._E000(_E000: true);
		}
	}

	private void _E002(_E338 _E000)
	{
		if (this.m__E000.ContainedItem == _E000.Item)
		{
			base._E000(_E000: false);
		}
	}

	private void _E003(_E335 _E000)
	{
		if (!object.ReferenceEquals(_E000.From.Container, this.m__E000))
		{
			return;
		}
		if (ItemView != null)
		{
			if (ItemView.Item == _E000.Item)
			{
				base._E000(_E000: false);
			}
			RemoveItemView();
		}
		ShowInfoPanel(null);
	}

	private void _E004(_E334 _E000)
	{
		if (_E000.To.Container == this.m__E000)
		{
			if (ItemView != null)
			{
				RemoveItemView();
			}
			SetItemView(QuickSlotItemView._E000(_E000.Item, ItemController, InventoryOwner, InventoryScreen));
			ShowInfoPanel(_E000.Item);
		}
	}

	public override void _E2BA()
	{
		InventoryOwner._E008 -= _E004;
		InventoryOwner._E009 -= _E003;
		this.m__E000 = null;
		base._E2BA();
		InventoryOwner._E001 -= _E001;
		InventoryOwner._E002 -= _E002;
	}

	public override bool _E2C1(DraggedItemView _E000, ItemView _E001)
	{
		return false;
	}

	public override bool _E2BF(ItemView _E000)
	{
		return false;
	}
}
