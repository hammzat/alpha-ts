using System;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UGUI.DragAndDrop;

public class QuickSlotItemView : ItemView
{
	public static QuickSlotItemView _E000(Item _E000, _E357 _E001, _E356 _E002, _E7BA _E003)
	{
		QuickSlotItemView quickSlotItemView = ItemViewFactory._E000<QuickSlotItemView>(_E914._E000(46033)).NewQuickSlotItemView(_E000, ItemRotation.Horizontal, _E001, _E002, _E003);
		quickSlotItemView.Init();
		return quickSlotItemView;
	}

	protected QuickSlotItemView NewQuickSlotItemView(Item item, ItemRotation rotation, _E357 itemController, _E356 inventoryOwner, _E7BA inventoryScreen)
	{
		NewItemView(item, rotation, itemController, inventoryOwner, inventoryOwner, inventoryScreen);
		base.RectTransform.anchorMin = new Vector2(0f, 0f);
		base.RectTransform.anchorMax = new Vector2(1f, 1f);
		base.RectTransform.sizeDelta = new Vector2(0f, 0f);
		base.RectTransform.pivot = new Vector2(0.5f, 0.5f);
		return this;
	}

	public override void _E2CB()
	{
		if (_mainImage.gameObject.activeSelf)
		{
			Quaternion quaternion;
			Vector3 localScale;
			if (_iconScale.HasValue)
			{
				quaternion = Quaternion.Euler(0f, 0f, 45f);
				Vector3 vector = quaternion * _mainImage.rectTransform.rect.size;
				float val = _iconScale.Value.x / Mathf.Abs(vector.x);
				float val2 = _iconScale.Value.y / Mathf.Abs(vector.y);
				localScale = Vector3.one * Math.Min(val, val2);
			}
			else
			{
				localScale = Vector3.one;
				quaternion = Quaternion.identity;
			}
			_mainImage.transform.localRotation = quaternion;
			_mainImage.transform.localScale = localScale;
		}
	}

	public override bool _E2C9()
	{
		return false;
	}
}
