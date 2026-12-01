using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UGUI.DragAndDrop;
using UnityEngine;

namespace EFT.UGUI;

public class InventoryScreenQuickAccessPanel : MonoBehaviour
{
	[SerializeField]
	private BoundSlotView slot0;

	[SerializeField]
	private BoundSlotView slot1;

	[SerializeField]
	private BoundSlotView slot2;

	[SerializeField]
	private BoundSlotView slot3;

	[SerializeField]
	private BoundItemView slot4;

	[SerializeField]
	private BoundItemView slot5;

	[SerializeField]
	private BoundItemView slot6;

	[SerializeField]
	private BoundItemView slot7;

	[SerializeField]
	private BoundItemView slot8;

	[SerializeField]
	private BoundItemView slot9;

	[SerializeField]
	private BoundItemView slot10;

	private Dictionary<EBoundItem, BoundSlotView> m__E000;

	private Dictionary<EBoundItem, BoundItemView> m__E001;

	private void Awake()
	{
		this.m__E000 = new Dictionary<EBoundItem, BoundSlotView>
		{
			{
				EBoundItem.ItemV,
				slot0
			},
			{
				EBoundItem.Item1,
				slot1
			},
			{
				EBoundItem.Item2,
				slot2
			},
			{
				EBoundItem.Item3,
				slot3
			}
		};
		this.m__E001 = new Dictionary<EBoundItem, BoundItemView>
		{
			{
				EBoundItem.Item4,
				slot4
			},
			{
				EBoundItem.Item5,
				slot5
			},
			{
				EBoundItem.Item6,
				slot6
			},
			{
				EBoundItem.Item7,
				slot7
			},
			{
				EBoundItem.Item8,
				slot8
			},
			{
				EBoundItem.Item9,
				slot9
			},
			{
				EBoundItem.Item10,
				slot10
			}
		};
	}

	public void _E000(_E357 _E000, _E356 _E001, _E7BA _E002)
	{
		base.gameObject.SetActive(value: true);
		if (this.m__E000 == null || this.m__E001 == null)
		{
			Awake();
		}
		foreach (KeyValuePair<EBoundItem, BoundSlotView> item in this.m__E000)
		{
			item.Value._E000(item.Key, _E000.Inventory.FastAccess.BoundCells[item.Key], _E000, _E001, _E002);
		}
		foreach (KeyValuePair<EBoundItem, BoundItemView> item2 in this.m__E001)
		{
			item2.Value._E000(item2.Key, _E000, _E001, _E002);
		}
	}

	public void _E001()
	{
		foreach (KeyValuePair<EBoundItem, BoundSlotView> item in this.m__E000)
		{
			item.Value._E2BA();
		}
		foreach (KeyValuePair<EBoundItem, BoundItemView> item2 in this.m__E001)
		{
			item2.Value._E2BA();
		}
		base.gameObject.SetActive(value: false);
	}
}
