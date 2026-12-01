using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI.DragAndDrop;

public class InventoryScreenStashPanel : UIElement
{
	[SerializeField]
	private Image _gridIcon;

	[SerializeField]
	private Text _simpleGridName;

	[SerializeField]
	private Text _complexGridName;

	[SerializeField]
	private GameObject _containerNamePanel;

	[SerializeField]
	private Text _containerName;

	[SerializeField]
	private Transform _lootPanel;

	[SerializeField]
	private EquipmentTab _equipmentPanelSource;

	[SerializeField]
	private ContainersPanel _containersPanel;

	[SerializeField]
	private SearchableItemView _simplePanel;

	[SerializeField]
	private GameObject _complexPanel;

	[SerializeField]
	private FilterPanel _filterPanel;

	private new EquipmentTab m__E000;

	public void _E000(_E357 _E000, _E356 _E001, _E284 _E002, _E7BA _E003, _E51A _E004)
	{
		base._E000();
		_E355 obj = _E002.Parent._E000();
		Text complexGridName = _complexGridName;
		string text = ((!(_E002 is _E2E1)) ? _E914._E000(84618) : _E914._E000(84608))._E000();
		_simpleGridName.text = text;
		complexGridName.text = text;
		_gridIcon.gameObject.SetActive(value: true);
		_containerNamePanel.SetActive(value: true);
		_containerName.text = obj.Name._E000().ToUpper();
		_containerNamePanel.SetActive(obj != _E001);
		if (_E002 is _E343 obj2)
		{
			_complexPanel.SetActive(value: true);
			this.m__E000 = Object.Instantiate(_equipmentPanelSource);
			this.m__E000.transform.SetParent(_lootPanel, worldPositionStays: false);
			this.m__E000._E000(obj2, _E000, _E001, _E003, _E004);
			_containersPanel._E000(obj2, _E000, _E001, _E003, _E004);
		}
		else
		{
			_simplePanel.gameObject.SetActive(value: true);
			_simplePanel._E000(_E002, _E000, _E001, _filterPanel, _E003);
			if (_E002 is _E2D3 && _E000._E0F0((_E2D3)_E002) != SearchedState.FullySearched)
			{
				_E000._E0D2((_E2D3)_E002);
			}
		}
	}

	private void Update()
	{
		if ((Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift)) && Input.GetKeyDown(KeyCode.S))
		{
			Debug.LogWarning(_E914._E000(84621));
		}
	}

	public new void _E001()
	{
		if (_complexPanel.activeSelf)
		{
			this.m__E000._E001();
			Object.DestroyImmediate(this.m__E000.gameObject);
			_containersPanel._E001();
			_complexPanel.SetActive(value: false);
		}
		if (_simplePanel.gameObject.activeSelf)
		{
			_simplePanel._E001();
			_simplePanel.gameObject.SetActive(value: false);
		}
		base._E001();
	}
}
