using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI.DragAndDrop;

public class SearchableItemView : MonoBehaviour
{
	[SerializeField]
	private SearchButton _searchButton;

	[SerializeField]
	private Button _stopSearchButton;

	[SerializeField]
	private TimerText _searchTimer;

	[SerializeField]
	private Button _unsearchedPanel;

	[SerializeField]
	private GameObject _unsearchedButtonLoader;

	[SerializeField]
	private ContainedGridsView _containedGridsTemplate;

	[SerializeField]
	private ContainedGridsView _tacticalRigGridsTemplate;

	[SerializeField]
	private Transform _gridsContainer;

	private ContainedGridsView m__E000;

	private _E284 m__E001;

	private _E356 m__E002;

	private _E357 m__E003;

	private FilterPanel m__E004;

	private _E7BA m__E005;

	[CompilerGenerated]
	private bool m__E006;

	public bool IsShown
	{
		[CompilerGenerated]
		get
		{
			return this.m__E006;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E006 = value;
		}
	}

	private void Start()
	{
		IsShown = false;
		_unsearchedPanel.onClick.AddListener(delegate
		{
			this.m__E003._E0D2((_E2D3)this.m__E001);
		});
	}

	public void _E000(_E284 _E000, _E357 _E001, _E356 _E002, FilterPanel _E003, _E7BA _E004)
	{
		this.m__E001 = _E000;
		this.m__E003 = _E001;
		this.m__E002 = _E002;
		this.m__E004 = _E003;
		this.m__E005 = _E004;
		_E002._E012 += _E006;
		_E002._E011 += _E007;
		_E005(this.m__E001);
		this._E002();
		_searchButton._E000(delegate(bool flag)
		{
			if (flag)
			{
				this.m__E003._E0D2((_E2D3)this.m__E001);
			}
			else
			{
				this.m__E003._E0D9();
			}
		});
		IsShown = true;
	}

	public void _E001()
	{
		this.m__E002._E012 -= _E006;
		this.m__E002._E011 -= _E007;
		this.m__E003._E0D9();
		_E003();
		UnityEngine.Object.DestroyImmediate(this.m__E000.gameObject);
		IsShown = false;
	}

	public void _E002()
	{
		_E2D3 obj = this.m__E001 as _E2D3;
		if (obj != null && this.m__E003._E0F0(obj) != SearchedState.FullySearched)
		{
			_searchButton.gameObject.SetActive(value: true);
		}
		_unsearchedButtonLoader.SetActive(value: false);
		_searchTimer._E001();
		if (obj != null && this.m__E003._E0F0(obj) == SearchedState.Unsearched)
		{
			_unsearchedPanel.gameObject.SetActive(value: true);
			return;
		}
		_unsearchedPanel.gameObject.SetActive(value: false);
		this.m__E000._E2B8(this.m__E001, this.m__E003, this.m__E002, this.m__E004, this.m__E005);
	}

	public void _E003()
	{
		if (this.m__E000 != null && this.m__E000.isActiveAndEnabled)
		{
			this.m__E000._E2B9();
		}
		_unsearchedPanel.gameObject.SetActive(value: false);
		_searchButton.gameObject.SetActive(value: false);
	}

	public void _E004()
	{
		if (this.m__E001 is _E2D3 obj)
		{
			this.m__E003._E0DD(obj, this.m__E003.Inventory.Equipment, this.m__E003.InventoryOwner);
		}
	}

	private void _E005(Item _E000)
	{
		if (_E000 is _E31F)
		{
			this.m__E000 = UnityEngine.Object.Instantiate(_tacticalRigGridsTemplate);
		}
		else
		{
			this.m__E000 = UnityEngine.Object.Instantiate(_containedGridsTemplate);
		}
		this.m__E000.transform.SetParent(_gridsContainer, worldPositionStays: false);
	}

	private void _E006(_E33E _E000)
	{
		if (_E000.Item == this.m__E001)
		{
			if (_E000.Active)
			{
				_unsearchedPanel.interactable = false;
				_unsearchedButtonLoader.SetActive(value: true);
				_searchTimer._E000(DateTime.Now);
				_searchButton._E002(_E000: true);
				return;
			}
			_unsearchedPanel.interactable = true;
			_searchTimer._E001();
			_unsearchedButtonLoader.SetActive(value: false);
			_searchButton._E002(_E000: false);
			if (!_E000.Active)
			{
				_E008();
			}
		}
		else
		{
			_unsearchedPanel.enabled = !_E000.Active;
			_searchButton._E001(!_E000.Active);
		}
	}

	private void _E007(_E33D _E000)
	{
		if (_E000.Item != this.m__E001)
		{
			if (_E000.Status == CommandStatus.Begin)
			{
				_unsearchedPanel.enabled = false;
				_searchButton._E001(_E000: false);
			}
			else if (_E000.Status == CommandStatus.Failed)
			{
				_unsearchedPanel.enabled = true;
				_searchButton._E001(_E000: true);
			}
		}
		else if (_E000.Status == CommandStatus.Succeed)
		{
			_E009();
			_E008();
		}
	}

	private void _E008()
	{
		SearchedState searchedState = this.m__E003._E0F0((_E2D3)this.m__E001);
		_searchButton.gameObject.SetActive(searchedState != SearchedState.FullySearched);
	}

	private void _E009()
	{
		_unsearchedPanel.gameObject.SetActive(value: false);
		this.m__E000._E2B8(this.m__E001, this.m__E003, this.m__E002, this.m__E004, this.m__E005);
	}

	[CompilerGenerated]
	private void _E00A()
	{
		this.m__E003._E0D2((_E2D3)this.m__E001);
	}

	[CompilerGenerated]
	private void _E00B(bool _E000)
	{
		if (_E000)
		{
			this.m__E003._E0D2((_E2D3)this.m__E001);
		}
		else
		{
			this.m__E003._E0D9();
		}
	}
}
