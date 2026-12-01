using System.Runtime.CompilerServices;
using EFT;
using EFT.UGUI;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.UI;

public class TraderDealScreen : UIElement
{
	public enum ETraderMode
	{
		Purchase,
		Sale
	}

	[SerializeField]
	private TradingGridView _traderGridView;

	[SerializeField]
	private TradingGridView _stashGridView;

	[SerializeField]
	private BarterSchemePanel _barterSchemePanel;

	[SerializeField]
	private TradingTable _tradingTable;

	[SerializeField]
	private SplitDialog _splitDialog;

	[SerializeField]
	private UIButtonSpawner _dealButton;

	[SerializeField]
	private GameObject _traderGridLoader;

	[SerializeField]
	private GameObject _userGridLoader;

	[SerializeField]
	private GameObject _transactionLoader;

	[SerializeField]
	private GameObject _equivalentSumObject;

	[SerializeField]
	private Text _equivalentSumValue;

	private new _E6A5 m__E000;

	private new ETraderMode m__E001;

	private _E32E m__E002;

	private _E2E1 m__E003;

	private TraderScreensGroup m__E004;

	private void Awake()
	{
		_dealButton.SpawnedObject.onClick.AddListener(delegate
		{
			switch (this.m__E001)
			{
			case ETraderMode.Purchase:
				this.m__E000.CurrentAssortment._E010(this.m__E003);
				break;
			case ETraderMode.Sale:
				this.m__E000.CurrentAssortment._E012(this.m__E003);
				break;
			}
		});
	}

	public void _E000(_E6A5 _E000, Profile _E001, _E32E _E002, ETraderMode _E003, TraderScreensGroup _E004)
	{
		base._E000();
		this.m__E000 = _E000;
		this.m__E001 = _E003;
		this.m__E002 = _E002;
		this.m__E003 = _E002.Inventory.Stash;
		this.m__E004 = _E004;
		_E049<SplitDialog>._E000(_splitDialog);
		UI._E003(_E000.AssortmentChanged, delegate
		{
			if (this.m__E000.CurrentAssortment != null)
			{
				this._E001();
			}
			else
			{
				this._E004();
			}
		});
		UI._E003(_E000.AssortmentLoadingChanged, delegate
		{
			bool active = this.m__E000.CurrentAssortment == null && this.m__E000.AssortmentLoading;
			_traderGridLoader.SetActive(active);
			_userGridLoader.SetActive(active);
		});
	}

	private new void _E001()
	{
		if (_traderGridView.gameObject.activeSelf)
		{
			Debug.LogWarning(_E914._E000(87159));
			return;
		}
		UI._E003(this.m__E000.CurrentAssortment.PreparedSumChanged, _E002);
		UI._E003(this.m__E000.CurrentAssortment.ValidityChanged, _E003);
		UI._E003(this.m__E000.CurrentAssortment.TransactionChanged, delegate(bool _E000)
		{
			_transactionLoader.SetActive(this.m__E000.CurrentAssortment.TransactionInProgress);
			_E003(_E000);
		});
		_E23C grid = this.m__E003.Grid;
		_E6A5._E6A9 currentAssortment = this.m__E000.CurrentAssortment;
		_traderGridView._E000(((_E2E1)currentAssortment.TraderController.RootItem).Grid, currentAssortment, this.m__E002, this.m__E001, this.m__E001 == ETraderMode.Purchase, _E005: false, this.m__E004);
		_stashGridView._E000(grid, currentAssortment, this.m__E002, this.m__E001, _E004: false, _E005: true, this.m__E004);
		if (this.m__E001 == ETraderMode.Purchase)
		{
			_barterSchemePanel._E000(currentAssortment, this.m__E002, grid);
		}
		else
		{
			_tradingTable._E000(currentAssortment);
		}
	}

	private void _E002(bool _E000)
	{
		int preparedSum = this.m__E000.CurrentAssortment.PreparedSum;
		_equivalentSumObject.SetActive(preparedSum > 0 && this.m__E001 == ETraderMode.Sale);
		_equivalentSumValue.text = preparedSum.ToString();
	}

	private void _E003(bool _E000)
	{
		switch (this.m__E001)
		{
		case ETraderMode.Purchase:
			_dealButton.gameObject.SetActive(this.m__E000.CurrentAssortment.IsValid && !this.m__E000.CurrentAssortment.TransactionInProgress);
			break;
		case ETraderMode.Sale:
			_dealButton.gameObject.SetActive(!this.m__E000.CurrentAssortment.TransactionInProgress);
			break;
		}
	}

	public void _E004()
	{
		_dealButton.gameObject.SetActive(value: false);
		if (_traderGridView.gameObject.activeSelf)
		{
			_traderGridView._E2BA();
			_stashGridView._E2BA();
			if (this.m__E001 == ETraderMode.Purchase)
			{
				_barterSchemePanel.Close();
			}
			else
			{
				_tradingTable.Close();
			}
		}
	}

	public override void Close()
	{
		_E004();
		_E049<SplitDialog>._E001(_splitDialog);
		base.Close();
	}

	[CompilerGenerated]
	private void _E005()
	{
		switch (this.m__E001)
		{
		case ETraderMode.Purchase:
			this.m__E000.CurrentAssortment._E010(this.m__E003);
			break;
		case ETraderMode.Sale:
			this.m__E000.CurrentAssortment._E012(this.m__E003);
			break;
		}
	}

	[CompilerGenerated]
	private void _E006(bool _E000)
	{
		if (this.m__E000.CurrentAssortment != null)
		{
			_E001();
		}
		else
		{
			_E004();
		}
	}

	[CompilerGenerated]
	private void _E007(bool _E000)
	{
		bool active = this.m__E000.CurrentAssortment == null && this.m__E000.AssortmentLoading;
		_traderGridLoader.SetActive(active);
		_userGridLoader.SetActive(active);
	}

	[CompilerGenerated]
	private void _E008(bool _E000)
	{
		_transactionLoader.SetActive(this.m__E000.CurrentAssortment.TransactionInProgress);
		_E003(_E000);
	}
}
