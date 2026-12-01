using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UGUI.DragAndDrop;
using UnityEngine;

namespace EFT.UGUI;

public class ContainersPanel : MonoBehaviour
{
	[SerializeField]
	private Transform _slotViewsContainer;

	public MinimizableSlotView SlotTemplate;

	private readonly List<SearchableSlotView> m__E000 = new List<SearchableSlotView>();

	private static readonly EquipmentSlot[] m__E001;

	static ContainersPanel()
	{
		ContainersPanel.m__E001 = new EquipmentSlot[4]
		{
			EquipmentSlot.TacticalVest,
			EquipmentSlot.Pockets,
			EquipmentSlot.Backpack,
			EquipmentSlot.SecuredContainer
		};
	}

	public void _E000(_E343 _E000, _E357 _E001, _E356 _E002, _E7BA _E003, _E51A _E004)
	{
		base.gameObject.SetActive(value: true);
		EquipmentSlot[] array = ContainersPanel.m__E001;
		foreach (EquipmentSlot equipmentSlot in array)
		{
			Slot slot = _E000._E000(equipmentSlot);
			MinimizableSlotView minimizableSlotView = Object.Instantiate(SlotTemplate);
			if (equipmentSlot != EquipmentSlot.SecuredContainer || slot.ParentItem.Parent._E000() == _E002 || !(slot.ContainedItem is _E2C2))
			{
				minimizableSlotView.transform.SetParent(_slotViewsContainer, worldPositionStays: false);
				minimizableSlotView._E2C7(slot, _E001, _E002, _E003, _E004);
				this.m__E000.Add(minimizableSlotView);
			}
		}
	}

	public void _E001()
	{
		foreach (SearchableSlotView item in this.m__E000)
		{
			item._E2BA();
			Object.DestroyImmediate(item.gameObject);
		}
		this.m__E000.Clear();
		base.gameObject.SetActive(value: false);
	}
}
