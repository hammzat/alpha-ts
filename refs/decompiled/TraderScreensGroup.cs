using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.WeaponPreview;
using EFT;
using EFT.InventoryLogic;
using EFT.UGUI;
using EFT.UGUI.DragAndDrop;
using UnityEngine;

public class TraderScreensGroup : UIInputNode, _E7BA
{
	[CompilerGenerated]
	private sealed class _E814
	{
		internal _E6A5 _E000;

		internal Profile _E001;

		internal _E32E _E002;

		internal _E6B4 _E003;

		internal TraderScreensGroup _E004;

		internal void _E000(TraderDealScreen _E000)
		{
			_E000._E000(this._E000, this._E001, this._E002, TraderDealScreen.ETraderMode.Purchase, _E004);
		}

		internal void _E001(TraderDealScreen _E000)
		{
			_E000._E000(this._E000, this._E001, this._E002, TraderDealScreen.ETraderMode.Sale, _E004);
		}

		internal void _E002(QuestsScreen _E000)
		{
			_E000._E000(_E004.m__E005, this._E003.Traders, this._E001.Inventory, _E004._E007, this._E000);
		}

		internal void _E003(TraderDealScreen _E000)
		{
			_E000._E000(this._E000, this._E001, this._E002, TraderDealScreen.ETraderMode.Sale, _E004);
		}
	}

	[CompilerGenerated]
	private sealed class _E815
	{
		internal WeaponPreview _E000;

		internal TraderScreensGroup _E001;

		internal void _E000(InfoWindow _E000)
		{
			_E001.m__E001.Add(this._E000);
			this._E000.gameObject.SetActive(value: false);
			_E001.m__E000.Remove(_E000);
			UnityEngine.Object.Destroy(_E000.gameObject);
		}
	}

	[SerializeField]
	private Action _onClosed;

	[SerializeField]
	private UIButtonSpawner _closeButton;

	[SerializeField]
	private Tab _buyTab;

	[SerializeField]
	private Tab _sellTab;

	[SerializeField]
	private Tab _tasksTab;

	[SerializeField]
	private Tab _servicesTab;

	[SerializeField]
	private TraderDealScreen _traderDealScreen;

	[SerializeField]
	private QuestsScreen _questsScreen;

	[SerializeField]
	private _E80D _tabs;

	[SerializeField]
	private TraderInfoPanel _traderPanel;

	[SerializeField]
	private TradingPlayerPanel _playerPanel;

	[SerializeField]
	private List<WeaponPreview> _weaponPreviewList;

	[SerializeField]
	private InfoWindow _infoWindowTemplate;

	[SerializeField]
	private EFT.UGUI.DragAndDrop.ContextMenu _contextMenu;

	[SerializeField]
	private GameObject _alpha;

	[SerializeField]
	private CanvasGroup _questsCanvasGroup;

	[SerializeField]
	private List<CanvasGroup> _textCanvasGroups;

	private new readonly List<InfoWindow> m__E000 = new List<InfoWindow>();

	private readonly List<WeaponPreview> m__E001 = new List<WeaponPreview>();

	private InfoWindow m__E002;

	private _E32E m__E003;

	private _E6A5 m__E004;

	private _E6A1 m__E005;

	private Profile m__E006;

	private _E549 _E007;

	private _E2E1 _E008;

	private _E32E _E009;

	[CompilerGenerated]
	private static Func<Slot, Item> _E00A;

	private new _E284[] _E000 => new _E284[1] { (_E2E1)this.m__E004.CurrentAssortment.TraderController.RootItem }.ToArray();

	private _E284[] _E001 => this.m__E003.Inventory.Equipment.AllSlots.Select((Slot _E000) => _E000.ContainedItem).OfType<_E284>().Concat(new _E284[1] { this.m__E003.Inventory.Stash })
		.ToArray();

	private void Awake()
	{
		_closeButton.SpawnedObject.onClick.AddListener(delegate
		{
			_onClosed();
		});
		_tabs = new _E80D(new Tab[4] { _buyTab, _sellTab, _tasksTab, _servicesTab }, _buyTab);
		foreach (WeaponPreview weaponPreview in _weaponPreviewList)
		{
			this.m__E001.Add(weaponPreview);
			weaponPreview.gameObject.SetActive(value: false);
		}
	}

	public void _E000(_E6A5 _E000, Profile _E001, _E32E _E002, _E6A1 _E003, _E6B4 _E004, Action _E005)
	{
		base.gameObject.SetActive(value: true);
		this.m__E004 = _E000;
		this.m__E003 = _E002;
		this.m__E005 = _E003;
		this.m__E006 = _E001;
		_onClosed = _E005;
		if (!_E000.AssortmentLoading && !_E000.AssortmentUpdateTimeout)
		{
			if (_E000.CurrentAssortment == null)
			{
				_E000._E001();
			}
			else
			{
				_E000.CurrentAssortment._E000();
			}
		}
		_E007 = new _E755();
		_E007._E000(_E001, this.m__E003);
		_playerPanel._E001(this.m__E006, this.m__E004);
		_traderPanel._E000(this.m__E004);
		_tabs._E001(_buyTab, _traderDealScreen, delegate(TraderDealScreen traderDealScreen)
		{
			traderDealScreen._E000(_E000, _E001, _E002, TraderDealScreen.ETraderMode.Purchase, this);
		});
		_tabs._E001(_sellTab, _traderDealScreen, delegate(TraderDealScreen traderDealScreen)
		{
			traderDealScreen._E000(_E000, _E001, _E002, TraderDealScreen.ETraderMode.Sale, this);
		});
		_tabs._E001(_tasksTab, _questsScreen, delegate(QuestsScreen questsScreen)
		{
			questsScreen._E000(this.m__E005, _E004.Traders, _E001.Inventory, _E007, _E000);
		});
		_tabs._E001(_servicesTab, _traderDealScreen, delegate(TraderDealScreen traderDealScreen)
		{
			traderDealScreen._E000(_E000, _E001, _E002, TraderDealScreen.ETraderMode.Sale, this);
		});
		((_E359)_E002)._E008 += this._E002;
		((_E359)_E002)._E009 += this._E003;
		((_E359)_E002)._E00A += this._E001;
		_E008 = _E002.Inventory.Stash;
		_E009 = _E002;
		_tabs._E002(null);
	}

	public void _E2CD(ItemView _E000)
	{
		if (this.m__E000.Count >= 4)
		{
			this.m__E000[0].Close();
		}
		InfoWindow infoWindow = UnityEngine.Object.Instantiate(_infoWindowTemplate);
		if (this.m__E002 != null)
		{
			Vector2 anchoredPosition = (this.m__E002.transform as RectTransform).anchoredPosition;
			(infoWindow.transform as RectTransform).anchoredPosition = new Vector2(anchoredPosition.x + 40f, anchoredPosition.y - 40f);
		}
		WeaponPreview weaponPreview = this.m__E001.FirstOrDefault();
		infoWindow.transform.SetParent(_infoWindowTemplate.transform.parent, worldPositionStays: false);
		infoWindow._E000(_E000, this.m__E003, this._E000, this._E001, this.m__E004, this.m__E003, null, this.m__E006.Skills, _E004, weaponPreview, EIngameStatus.Trading, this, delegate(InfoWindow infoWindow2)
		{
			this.m__E001.Add(weaponPreview);
			weaponPreview.gameObject.SetActive(value: false);
			this.m__E000.Remove(infoWindow2);
			UnityEngine.Object.Destroy(infoWindow2.gameObject);
		});
		this.m__E000.Add(infoWindow);
		this.m__E001.Remove(weaponPreview);
		weaponPreview.gameObject.SetActive(value: true);
		this.m__E002 = infoWindow;
	}

	private void _E001(_E33B _E000)
	{
		if (_E000.Item is _E2C5)
		{
			_playerPanel._E001(this.m__E006, this.m__E004);
		}
	}

	private void _E002(_E334 _E000)
	{
		if (_E000.To.Container == _E008.Grid && _E000.Item is _E2C5)
		{
			_playerPanel._E001(this.m__E006, this.m__E004);
		}
	}

	private void _E003(_E335 _E000)
	{
		if (_E000.From.Container == _E008.Grid && _E000.Item is _E2C5)
		{
			_playerPanel._E001(this.m__E006, this.m__E004);
		}
	}

	public void _E2CE(ItemView _E000, Vector2 _E001)
	{
		_contextMenu._E000(_E001);
		_contextMenu._E001(_E000, this.m__E003, this.m__E004, this._E000, this._E001, null, EIngameStatus.Trading, this.m__E006);
	}

	public void _E2CF(Action _E000, string _E001)
	{
	}

	private void _E004(InfoWindow _E000)
	{
		this.m__E000.Remove(_E000);
		this.m__E000.Add(_E000);
		_E000.transform.SetAsLastSibling();
	}

	public override void Close()
	{
		_E007.Dispose();
		if (_contextMenu.gameObject.activeSelf)
		{
			_contextMenu._E00A();
		}
		_tabs._E004();
		_traderPanel.Close();
		((_E359)_E009)._E008 -= _E002;
		((_E359)_E009)._E009 -= _E003;
		((_E359)_E009)._E00A -= _E001;
		for (int num = this.m__E000.Count - 1; num >= 0; num--)
		{
			this.m__E000[num].Close();
		}
		base.Close();
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		if (command == ECommand.Escape)
		{
			if (this.m__E000.Any())
			{
				this.m__E000[this.m__E000.Count - 1].Close();
			}
			else
			{
				_onClosed();
			}
			return ETranslateResult.BlockAll;
		}
		return ETranslateResult.Block;
	}

	protected override void TranslateAxes(ref float[] axes)
	{
		axes = null;
	}

	protected override ECursorResult ShouldLockCursor()
	{
		return ECursorResult.ShowCursor;
	}

	[CompilerGenerated]
	private static Item _E005(Slot _E000)
	{
		return _E000.ContainedItem;
	}

	[CompilerGenerated]
	private void _E006()
	{
		_onClosed();
	}
}
