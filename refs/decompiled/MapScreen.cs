using System.Linq;
using EFT.InventoryLogic;
using EFT.UGUI;
using EFT.UGUI.DragAndDrop;
using UnityEngine;

public class MapScreen : UIElement
{
	[SerializeField]
	private GameObject _mapCamera;

	[SerializeField]
	private PocketMap _pocketMap;

	[SerializeField]
	private PocketMapMarkerManager _mapMarkerManager;

	[SerializeField]
	private MapMarkerWindow _markerWindow;

	[SerializeField]
	private MessageWindow _messageWindow;

	[SerializeField]
	private GameObject _mapBlock;

	[SerializeField]
	private GameObject _emptyBlock;

	[SerializeField]
	private DropdownItemSelector _mapSelector;

	private new _E357 m__E000;

	private new EFT.UGUI.DragAndDrop.ContextMenu m__E001;

	private _E2B9 m__E002;

	private _E2B9[] _E003;

	public void _E000(_E357 _E000, _E284[] _E001, EFT.UGUI.DragAndDrop.ContextMenu _E002)
	{
		base._E000();
		this.m__E000 = _E000;
		this.m__E001 = _E002;
		_E2B9[] array = _E000.Inventory._E004().Concat(_E347._E004(_E001)).OfType<_E2B9>()
			.ToArray();
		if (array.Any())
		{
			if (this.m__E002 == null || _E003 != array)
			{
				_E003 = array;
				this.m__E002 = array.FirstOrDefault();
			}
			_mapBlock.SetActive(value: true);
			_emptyBlock.SetActive(value: false);
			_mapSelector._E000(array, _E000, this.m__E002, _E003: false);
			_mapSelector._E000 -= this._E002;
			_mapSelector._E000 += this._E002;
			this._E001(this.m__E002);
		}
		else
		{
			_mapBlock.SetActive(value: false);
			_emptyBlock.SetActive(value: true);
		}
	}

	public void _E001(_E2B9 _E000)
	{
		if (_pocketMap.Shown)
		{
			_pocketMap.Hide();
		}
		_pocketMap.Show(_E000);
		_mapMarkerManager.Show(_E000, this.m__E000, this.m__E001, _markerWindow, _messageWindow);
	}

	private void _E002(Item _E000)
	{
		this.m__E002 = (_E2B9)_E000;
		_E001((_E2B9)_E000);
	}

	public override void Close()
	{
		base.Close();
		if (_pocketMap.Shown)
		{
			_pocketMap.Hide();
		}
		_mapMarkerManager.Hide();
	}
}
