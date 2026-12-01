using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UGUI.DragAndDrop;

public class SearchableSlotView : SlotView
{
	[SerializeField]
	protected SearchableItemView SearchableItemView;

	public override void _E2C7(Slot _E000, _E357 _E001, _E356 _E002, _E7BA _E003, _E51A _E004 = null)
	{
		base._E2C7(_E000, _E001, _E002, _E003, _E004);
		if (base.Slot.ContainedItem is _E284 obj)
		{
			SearchableItemView._E000(obj, _E001, _E002, null, _E003);
		}
		InventoryOwner._E012 += OnSearch;
	}

	public override void _E2BA()
	{
		if (base.Slot.ContainedItem is _E284)
		{
			SearchableItemView._E001();
		}
		InventoryOwner._E012 -= OnSearch;
		base._E2BA();
	}

	protected virtual void OnSearch(_E33E args)
	{
		if (args.Item == base.Slot.ContainedItem)
		{
			SetBeingSearched(args.Active);
		}
	}

	protected void SetBeingSearched(bool value)
	{
		if (ItemView != null)
		{
			ItemView.IsBeingSearched.Value = value;
		}
		_searchIcon.SetActive(value);
	}

	public override void _E2C4(ItemView _E000)
	{
		SearchableItemView._E003();
		base._E2C4(_E000);
	}

	public override void _E2C5(ItemView _E000)
	{
		DragCancelledInternal();
		base._E2C5(_E000);
	}

	protected virtual void DragCancelledInternal()
	{
		SearchableItemView._E002();
	}

	protected override void OnAddToSlot(Item item, CommandStatus status)
	{
		base.OnAddToSlot(item, status);
		if (status == CommandStatus.Succeed && item is _E284 obj)
		{
			SearchableItemView._E000(obj, ItemController, InventoryOwner, null, InventoryScreen);
		}
	}

	protected override void OnRemoveFromSlot(Item item, CommandStatus status)
	{
		base.OnRemoveFromSlot(item, status);
		if (status == CommandStatus.Succeed)
		{
			if (item is _E284)
			{
				SearchableItemView._E001();
			}
		}
		else
		{
			SearchableItemView._E003();
		}
	}
}
