using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UGUI.DragAndDrop;
using UnityEngine;

public class EquipmentTab : MonoBehaviour
{
	[SerializeField]
	private SlotView _scabbardSlot;

	[SerializeField]
	private SlotView _holsterSlot;

	[SerializeField]
	private SlotView _primaryWeaponSlot;

	[SerializeField]
	private SlotView _seconaryWeaponSlot;

	[SerializeField]
	private SlotView _glassSlot;

	[SerializeField]
	private SlotView _helmSlot;

	[SerializeField]
	private SlotView _armorSlot;

	[SerializeField]
	private SlotView _headsetSlot;

	private _E357 m__E000;

	private _E343 m__E001;

	private Dictionary<EquipmentSlot, SlotView> _E002;

	public void _E000(_E343 _E000, _E357 _E001, _E356 _E002, _E7BA _E003, _E51A _E004)
	{
		this.m__E000 = _E001;
		this.m__E001 = _E000;
		base.gameObject.SetActive(value: true);
		this._E002 = new Dictionary<EquipmentSlot, SlotView>
		{
			{
				EquipmentSlot.Scabbard,
				_scabbardSlot
			},
			{
				EquipmentSlot.Holster,
				_holsterSlot
			},
			{
				EquipmentSlot.FirstPrimaryWeapon,
				_primaryWeaponSlot
			},
			{
				EquipmentSlot.SecondPrimaryWeapon,
				_seconaryWeaponSlot
			},
			{
				EquipmentSlot.HeadGear,
				_glassSlot
			},
			{
				EquipmentSlot.Helm,
				_helmSlot
			},
			{
				EquipmentSlot.ArmorVest,
				_armorSlot
			},
			{
				EquipmentSlot.Headset,
				_headsetSlot
			}
		};
		foreach (KeyValuePair<EquipmentSlot, SlotView> item in this._E002)
		{
			item.Value._E2C7(this.m__E001._E000(item.Key), this.m__E000, _E002, _E003, _E004);
		}
	}

	public void _E001()
	{
		foreach (KeyValuePair<EquipmentSlot, SlotView> item in _E002)
		{
			item.Value._E2BA();
		}
		base.gameObject.SetActive(value: false);
	}
}
