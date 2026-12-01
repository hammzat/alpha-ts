using System.Collections.Generic;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UGUI.DragAndDrop;

public class BoundItemView : QuickSlotView
{
	private new EBoundItem m__E000;

	public void _E000(EBoundItem _E000, _E357 _E001, _E356 _E002, _E7BA _E003)
	{
		ItemController = _E001;
		InventoryOwner = _E002;
		InventoryScreen = _E003;
		_E002._E006 += this._E003;
		_E002._E007 += _E004;
		this.m__E000 = _E000;
		Dictionary<EBoundItem, Item> boundItems = _E001.Inventory.FastAccess.BoundItems;
		if (boundItems.ContainsKey(_E000))
		{
			Item item = boundItems[_E000];
			ShowInfoPanel(item);
			if (item != null)
			{
				SetItemView(QuickSlotItemView._E000(item, _E001, _E002, _E003));
			}
		}
		_hotKey.text = GameSettings.Instance.Shared.GetBoundItemNames[_E000];
		_E002._E001 += this._E001;
		_E002._E002 += this._E002;
		base.gameObject.SetActive(value: true);
	}

	public override void _E2BA()
	{
		InventoryOwner._E006 -= _E003;
		InventoryOwner._E007 -= _E004;
		InventoryOwner._E001 -= _E001;
		InventoryOwner._E002 -= _E002;
		base._E2BA();
	}

	private void _E001(_E337 _E000)
	{
		if (ItemView != null && ItemView.Item == _E000.Item)
		{
			base._E000(_E000: true);
		}
	}

	private void _E002(_E338 _E000)
	{
		if (ItemView != null && ItemView.Item == _E000.Item)
		{
			base._E000(_E000: false);
		}
		else if (_E000.Item == null)
		{
			base._E000(_E000: true);
		}
	}

	private void _E003(_E339 _E000)
	{
		if (_E000.Index == this.m__E000)
		{
			if (ItemView != null)
			{
				RemoveItemView();
			}
			SetItemView(QuickSlotItemView._E000(_E000.Item, ItemController, InventoryOwner, InventoryScreen));
			ShowInfoPanel(_E000.Item);
		}
	}

	private void _E004(_E33A _E000)
	{
		if (_E000.Index != this.m__E000)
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

	private void _E005(DraggedItemView _E000)
	{
		ItemController._E0CF(this.m__E000, _E000.Item);
	}

	public override _E35E _E2BB(Item _E000)
	{
		return null;
	}

	public override void _E2BC(_E780 _E000, DraggedItemView _E001, ItemView _E002, _E8D5 _E003)
	{
		_E000._E2C5(_E001.OriginalItemView);
		_E005(_E001);
	}

	public override void _E2BD(_E780 _E000, DraggedItemView _E001, ItemView _E002, _E8D5 _E003)
	{
		_E000._E2C5(_E001.OriginalItemView);
		_E005(_E001);
	}

	public override void _E2BE(_E780 _E000, DraggedItemView _E001, ItemView _E002)
	{
		_E005(_E001);
	}

	public override bool _E2BF(ItemView _E000)
	{
		Debug.LogError(_E914._E000(49081));
		return true;
	}

	public override void _E2C0(DraggedItemView _E000)
	{
		ItemController._E0D0(this.m__E000);
	}

	public override bool _E2C1(DraggedItemView _E000, ItemView _E001)
	{
		return ItemController._E0CE(this.m__E000, _E000.Item);
	}
}
