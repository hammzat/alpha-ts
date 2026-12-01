using EFT.UGUI.DragAndDrop;
using UnityEngine;

namespace EFT.UGUI;

public class ItemsPanel : UIElement
{
	public enum EItemsTab
	{
		Gear,
		Health
	}

	[SerializeField]
	private HealthParametersPanel _healthParametersPanel;

	[SerializeField]
	private EquipmentTab _equipmentPanel;

	[SerializeField]
	private InventoryScreenHealthPanel _healthPanel;

	[SerializeField]
	private ContainersPanel _containers;

	[SerializeField]
	private InventoryScreenStashPanel _stash;

	[SerializeField]
	private InventoryScreenQuickAccessPanel _quickUse;

	private new EItemsTab m__E000;

	private new _E284[] _E001;

	private _E357 _E002;

	private _E356 _E003;

	private int _E004;

	private _E7BA _E005;

	private _E51A _E006;

	public void _E000(EItemsTab _E000, _E326 _E001, _E357 _E002, _E284[] _E003, _E356 _E004, _E494 _E005, _E7BA _E006, _E51A _E007)
	{
		this.m__E000 = _E000;
		this._E001 = _E003;
		this._E002 = _E002;
		this._E003 = _E004;
		this._E005 = _E006;
		this._E004 = 0;
		this._E006 = _E007;
		if (!base.gameObject.activeSelf)
		{
			base._E000();
			switch (_E000)
			{
			case EItemsTab.Gear:
				_equipmentPanel._E000(_E001.Equipment, _E002, _E004, _E006, this._E006);
				_healthParametersPanel._E000(_E005, _E001);
				break;
			case EItemsTab.Health:
				_healthPanel._E000(_E005, _E001);
				break;
			}
			_containers._E000(_E001.Equipment, _E002, _E004, _E006, this._E006);
			_quickUse._E000(_E002, _E004, _E006);
			if (_E003.Length > 0)
			{
				_stash._E000(_E002, _E004, _E003[this._E004], _E006, this._E006);
			}
		}
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.C) && _E001.Length > 1)
		{
			_stash._E001();
			_E004 = (_E004 + 1) % _E001.Length;
			_stash._E000(_E002, _E003, _E001[_E004], _E005, _E006);
		}
	}

	public override void Close()
	{
		_containers._E001();
		if (_stash.gameObject.activeSelf)
		{
			_stash._E001();
		}
		_quickUse._E001();
		switch (this.m__E000)
		{
		case EItemsTab.Gear:
			_equipmentPanel._E001();
			_healthParametersPanel._E003();
			break;
		case EItemsTab.Health:
			_healthPanel._E001();
			break;
		}
		base.Close();
	}
}
