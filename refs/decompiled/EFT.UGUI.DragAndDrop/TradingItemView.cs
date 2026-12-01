using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UGUI.DragAndDrop;

public class TradingItemView : GridItemView
{
	[SerializeField]
	private Image _schemeIcon;

	[SerializeField]
	private Text _price;

	[SerializeField]
	private GameObject _selectedBorder;

	[SerializeField]
	private GameObject _selectedCorner;

	[SerializeField]
	private GameObject _prepareBorder;

	[SerializeField]
	private GameObject _barterIcon;

	private new _E6A5._E6A9 m__E000;

	private new bool m__E001;

	private new bool m__E002;

	private new TraderDealScreen.ETraderMode m__E003;

	private TradingItemViewType m__E004;

	protected _E5A2<bool> IsBeingSold = new _E5A2<bool>();

	[CompilerGenerated]
	private static Func<bool, bool, bool> m__E005;

	[CompilerGenerated]
	private static _E8E6<bool, bool, bool, bool, bool, bool, bool, bool> m__E006;

	protected override void InitTransparentBinding()
	{
		IsTransparent = new _E5A5<bool, bool, bool>(IsFilteredOut, IsBeingSold, (bool _E000, bool _E001) => _E000 || _E001);
	}

	protected override void InitInteractiveBinding()
	{
		IsInteractive = new _E5AA<bool, bool, bool, bool, bool, bool, bool, bool>(IsFilteredOut, IsBeingDragged, IsBeingAdded, IsBeingDrained, IsBeingRemoved, IsBeingSearched, IsBeingSold, (bool _E000, bool _E001, bool _E002, bool _E003, bool _E004, bool _E005, bool _E006) => !_E000 && !_E001 && !_E002 && !_E003 && !_E004 && !_E005 && !_E006);
	}

	public static TradingItemView _E000(Item _E000, ItemRotation _E001, _E6A5._E6A9 _E002, _E357 _E003, _E355 _E004, _E356 _E005, FilterPanel _E006, SimpleTooltip _E007, TraderDealScreen.ETraderMode _E008, bool _E009, bool _E00A, TradingItemViewType _E00B, _E7BA _E00C)
	{
		TradingItemView tradingItemView = ItemViewFactory._E000<TradingItemView>(_E914._E000(45162)).NewTradingItemView(_E000, _E001, _E002, _E003, _E004, _E005, _E006, _E007, _E008, _E009, _E00A, _E00B, _E00C);
		tradingItemView.Init();
		return tradingItemView;
	}

	protected TradingItemView NewTradingItemView(Item item, ItemRotation rotation, _E6A5._E6A9 assortment, _E357 itemController, _E355 itemOwner, _E356 inventoryOwner, FilterPanel filterPanel, SimpleTooltip tooltip, TraderDealScreen.ETraderMode traderMode, bool canSelect, bool canDrag, TradingItemViewType itemViewType, _E7BA inventoryScreen)
	{
		NewGridItemView(item, rotation, itemController, itemOwner, inventoryOwner, filterPanel, tooltip, inventoryScreen);
		this.m__E000 = assortment;
		Tooltip = tooltip;
		this.m__E003 = traderMode;
		this.m__E001 = canSelect;
		this.m__E002 = canDrag;
		this.m__E004 = itemViewType;
		SetBindings(this.m__E000.SelectedItemChanged._E002(_E002), this.m__E000.AssortmentUpdated._E002(_E003), this.m__E000.PreparedItemsChanged._E002(delegate
		{
			IsBeingSold.Value = this.m__E000._E002(base.Item);
		}), IsBeingSold._E239(delegate(bool _E000)
		{
			_barterIcon.SetActive(_E000);
		}));
		return this;
	}

	public void _E001(bool _E000)
	{
		if (_prepareBorder.activeSelf != _E000)
		{
			_prepareBorder.SetActive(_E000);
		}
	}

	private void _E002(bool _E000)
	{
		bool active = this.m__E000.SelectedItem == base.Item && this.m__E003 == TraderDealScreen.ETraderMode.Purchase;
		_selectedBorder.SetActive(active);
		_selectedCorner.SetActive(active);
	}

	private void _E003(bool _E000)
	{
		_E004(base.Item);
		_E2C8();
	}

	private void _E004(Item _E000)
	{
		_E6BA obj = this.m__E000._E006(_E000);
		_schemeIcon.gameObject.SetActive(obj != null);
		_price.gameObject.SetActive(obj != null);
		if (obj != null)
		{
			int count = obj[0][0].count;
			_price.text = count.ToString();
			_schemeIcon.sprite = EFTHardSettings.Instance.StaticIcons._E001(obj[0][0]._tpl);
			_schemeIcon.SetNativeSize();
		}
	}

	protected override void SetStaticInfo(Item item)
	{
		base.SetStaticInfo(item);
		_prepareBorder.SetActive(value: false);
		_E004(item);
	}

	public override void _E2C8()
	{
		base._E2C8();
		Caption.gameObject.SetActive(value: false);
		ItemValue.gameObject.SetActive(!IsBeingExamined && base.Item.StackObjectsCount != 1);
		if (base.Item.StackObjectsCount != 1)
		{
			SetItemValue(EItemValueFormat.OneValue, display: true, _E914._E000(45942), base.Item.StackObjectsCount);
		}
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Right)
		{
			if (this.m__E004 == TradingItemViewType.TradingTable)
			{
				this.m__E000._E00C(base.Item);
			}
			else
			{
				InventoryScreen._E2CE(this, eventData.pressPosition);
			}
		}
		if (this.m__E004 == TradingItemViewType.TradingTable || eventData.button != PointerEventData.InputButton.Left)
		{
			return;
		}
		bool flag = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
		if (!flag && _mouseClicked && _doubleClickTimer < _doubleClickDelay)
		{
			InventoryScreen._E2CD(this);
		}
		if (eventData.button == PointerEventData.InputButton.Left && !_mouseClicked)
		{
			_mouseClicked = true;
		}
		if (eventData.button == PointerEventData.InputButton.Left && flag && this.m__E003 == TraderDealScreen.ETraderMode.Sale && this.m__E000._E004(base.Item))
		{
			if (Tooltip != null)
			{
				Tooltip.Close();
			}
			_E049<GUISounds>.Instance._E001(base.Item.ItemSound, EInventorySoundType.pickup);
		}
		if (this.m__E001)
		{
			this.m__E000._E007(base.Item);
		}
	}

	public override void OnBeginDrag(PointerEventData eventData)
	{
		if (this.m__E002)
		{
			base.OnBeginDrag(eventData);
		}
	}

	public override void OnDrag(PointerEventData eventData)
	{
		if (this.m__E002)
		{
			base.OnDrag(eventData);
		}
	}

	public override void OnEndDrag(PointerEventData eventData)
	{
		if (this.m__E002)
		{
			base.OnEndDrag(eventData);
		}
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		base.OnPointerEnter(eventData);
		if (Tooltip is PriceTooltip)
		{
			((PriceTooltip)Tooltip)._E000((!base.Examined) ? _E914._E000(42007)._E000() : base.Item.Name._E000(), this.m__E000._E006(base.Item), eventData.position);
		}
		else
		{
			Debug.LogWarning(_E914._E000(45752) + base.name + _E914._E000(45732));
		}
	}

	[CompilerGenerated]
	private static bool _E005(bool _E000, bool _E001)
	{
		return _E000 || _E001;
	}

	[CompilerGenerated]
	private static bool _E006(bool _E000, bool _E001, bool _E002, bool _E003, bool _E004, bool _E005, bool _E006)
	{
		return !_E000 && !_E001 && !_E002 && !_E003 && !_E004 && !_E005 && !_E006;
	}

	[CompilerGenerated]
	private void _E007(bool _E000)
	{
		IsBeingSold.Value = this.m__E000._E002(base.Item);
	}

	[CompilerGenerated]
	private void _E008(bool _E000)
	{
		_barterIcon.SetActive(_E000);
	}
}
