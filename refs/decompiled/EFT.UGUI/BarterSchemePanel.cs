using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class BarterSchemePanel : UIElement
{
	[CompilerGenerated]
	private sealed class _E810
	{
		internal _E357 _E000;

		internal _E6A5._E6A9 _E001;

		internal BarterSchemePanel _E002;

		internal void _E000(bool _E000)
		{
			if (this._E002.m__E000 != null)
			{
				this._E002.m__E000.Dispose();
			}
			Item selectedItem = this._E002.m__E001.SelectedItem;
			this._E002._mainPart.gameObject.SetActive(selectedItem != null);
			this._E002._noItemsSelectedPanel.gameObject.SetActive(selectedItem == null);
			if (this._E002._itemOnDisplay.gameObject.activeSelf)
			{
				this._E002._itemOnDisplay.Close();
			}
			if (selectedItem != null)
			{
				this._E002._purchaseCaption.text = _E914._E000(87856)._E000() + _E914._E000(7374) + ((!this._E000._E0D6(selectedItem)) ? _E914._E000(42007)._E000() : selectedItem.ShortName._E000());
				this._E002._itemOnDisplay._E000(selectedItem);
				this._E002.m__E000 = new _E833<_E6A5._E6A6, TradingRequisitePanel>(this._E002.m__E001.CurrentRequisites, this._E002._requisiteTemplate, this._E002._requisitesContainer, delegate(_E6A5._E6A6 obj, TradingRequisitePanel _E001)
				{
					_E001._E000(obj, this._E002.m__E001);
				});
			}
			else
			{
				this._E002._itemOnDisplay._E000(null);
			}
		}

		internal void _E001(bool _E000)
		{
			this._E002._warning.SetActive(!this._E002.m__E001.IsValid);
		}

		internal void _E002(bool _E000)
		{
			this._E002._quantity.text = this._E002.m__E001.CurrentQuantity.ToString();
		}

		internal void _E003(bool _E000)
		{
			bool transactionInProgress = this._E001.TransactionInProgress;
			this._E002._canvasGroup.interactable = !transactionInProgress;
			this._E002._canvasGroup.alpha = ((!transactionInProgress) ? 1f : 0.3f);
			this._E002._canvasGroup.blocksRaycasts = !transactionInProgress;
		}

		internal void _E004(_E6A5._E6A6 _E000, TradingRequisitePanel _E001)
		{
			_E001._E000(_E000, this._E002.m__E001);
		}
	}

	[CompilerGenerated]
	private sealed class _E811
	{
		internal _E6A5._E6A6 _E000;

		internal bool _E000(Item _E000)
		{
			return _E000.TemplateId == this._E000.RequiredItem.TemplateId;
		}

		internal bool _E001(Item _E000)
		{
			return this._E000._E000(_E000);
		}
	}

	[SerializeField]
	private GridView _gridView;

	[SerializeField]
	private Button _buyButton;

	[SerializeField]
	private Button _cancelButton;

	[SerializeField]
	private Button _autoButton;

	[SerializeField]
	private InputField _quantity;

	[SerializeField]
	private Text _purchaseCaption;

	[SerializeField]
	private ItemOnGrid _itemOnDisplay;

	[SerializeField]
	private GameObject _warning;

	[SerializeField]
	private TradingRequisitePanel _requisiteTemplate;

	[SerializeField]
	private Transform _requisitesContainer;

	[SerializeField]
	private GameObject _mainPart;

	[SerializeField]
	private GameObject _noItemsSelectedPanel;

	[SerializeField]
	public CanvasGroup _canvasGroup;

	private new _E833<_E6A5._E6A6, TradingRequisitePanel> m__E000;

	private new _E6A5._E6A9 m__E001;

	private _E23C m__E002;

	[CompilerGenerated]
	private static Func<Item, int> m__E003;

	private void Awake()
	{
		_quantity.onValueChanged.AddListener(delegate(string _E000)
		{
			if (int.TryParse(_E000, out var result))
			{
				this.m__E001._E008(result);
			}
		});
		_autoButton.onClick.AddListener(_E001);
	}

	public void _E000(_E6A5._E6A9 _E000, _E357 _E001, _E23C _E002)
	{
		base._E000();
		this.m__E001 = _E000;
		this.m__E002 = _E002;
		UI._E003(_E000.SelectedItemChanged, delegate
		{
			if (this.m__E000 != null)
			{
				this.m__E000.Dispose();
			}
			Item selectedItem = this.m__E001.SelectedItem;
			_mainPart.gameObject.SetActive(selectedItem != null);
			_noItemsSelectedPanel.gameObject.SetActive(selectedItem == null);
			if (_itemOnDisplay.gameObject.activeSelf)
			{
				_itemOnDisplay.Close();
			}
			if (selectedItem != null)
			{
				_purchaseCaption.text = _E914._E000(87856)._E000() + _E914._E000(7374) + ((!_E001._E0D6(selectedItem)) ? _E914._E000(42007)._E000() : selectedItem.ShortName._E000());
				_itemOnDisplay._E000(selectedItem);
				this.m__E000 = new _E833<_E6A5._E6A6, TradingRequisitePanel>(this.m__E001.CurrentRequisites, _requisiteTemplate, _requisitesContainer, delegate(_E6A5._E6A6 obj, TradingRequisitePanel tradingRequisitePanel)
				{
					tradingRequisitePanel._E000(obj, this.m__E001);
				});
			}
			else
			{
				_itemOnDisplay._E000(null);
			}
		});
		UI._E003(_E000.ValidityChanged, delegate
		{
			_warning.SetActive(!this.m__E001.IsValid);
		});
		UI._E003(_E000.QuantityChanged, delegate
		{
			_quantity.text = this.m__E001.CurrentQuantity.ToString();
		});
		UI._E003(_E000.TransactionChanged, delegate
		{
			bool transactionInProgress = _E000.TransactionInProgress;
			_canvasGroup.interactable = !transactionInProgress;
			_canvasGroup.alpha = ((!transactionInProgress) ? 1f : 0.3f);
			_canvasGroup.blocksRaycasts = !transactionInProgress;
		});
	}

	private new void _E001()
	{
		_E6A5._E6A6[] currentRequisites = this.m__E001.CurrentRequisites;
		foreach (_E6A5._E6A6 obj in currentRequisites)
		{
			_E6A5._E6A6 obj2 = obj;
			IOrderedEnumerable<Item> source = from _E000 in this.m__E002.ContainedItems.Keys
				where _E000.TemplateId == obj2.RequiredItem.TemplateId
				orderby _E000.StackObjectsCount
				select _E000;
			foreach (Item item in source.TakeWhile((Item _E000) => obj2._E000(_E000)))
			{
				obj2._E001(item);
			}
		}
	}

	public override void Close()
	{
		if (this.m__E000 != null)
		{
			this.m__E000.Dispose();
		}
		base.Close();
	}

	[CompilerGenerated]
	private void _E002(string _E000)
	{
		if (int.TryParse(_E000, out var result))
		{
			this.m__E001._E008(result);
		}
	}

	[CompilerGenerated]
	private static int _E003(Item _E000)
	{
		return _E000.StackObjectsCount;
	}
}
