using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI.DragAndDrop;

public class SlotView : MonoBehaviour, _E780
{
	[CompilerGenerated]
	private sealed class _E783
	{
		internal Item _E000;

		internal SlotView _E001;

		internal bool _E000(KeyValuePair<EBoundItem, Slot> _E000)
		{
			return _E000.Value == this._E001.Slot;
		}

		internal bool _E001(KeyValuePair<EBoundItem, Item> _E000)
		{
			return _E000.Value == this._E000;
		}
	}

	[CompilerGenerated]
	private sealed class _E784
	{
		internal Item _E000;

		internal _E360 _E001;

		internal Item _E002;

		internal SlotView _E003;

		internal void _E000(int _E000)
		{
			_E049<SplitDialog>.Instance._E004();
			_E003.ItemController._E0DE(this._E000, this._E001, _E000);
		}

		internal void _E001(int _E000)
		{
			_E049<SplitDialog>.Instance._E004();
			_E003.ItemController._E0E0(this._E000, _E002, _E000);
		}
	}

	[SerializeField]
	protected RectTransform _slotPlace;

	[SerializeField]
	private Image slotBackground;

	[SerializeField]
	protected Image slotBackImage;

	[SerializeField]
	protected SimpleTooltip _tooltip;

	[SerializeField]
	protected Image _emptyBorder;

	[SerializeField]
	protected Image _fullBorder;

	[SerializeField]
	protected Image _selectedBorder;

	[SerializeField]
	protected Image _selectedCorner;

	[SerializeField]
	protected GameObject _searchIcon;

	[SerializeField]
	private Text _headerText;

	private static readonly Color m__E000;

	private static readonly Color m__E001;

	private static readonly Color m__E002;

	private static readonly Color m__E003;

	protected _E355 ItemOwner;

	protected _E356 InventoryOwner;

	protected GridItemView ItemView;

	private Color m__E004;

	private Color m__E005;

	private Color m__E006;

	private _E51A m__E007;

	protected _E357 ItemController;

	protected _E7BA InventoryScreen;

	private Action m__E008;

	private Action m__E009;

	private Action _E00A;

	[CompilerGenerated]
	private Slot _E00B;

	[CompilerGenerated]
	private static Action _E00C;

	[CompilerGenerated]
	private static Action _E00D;

	public Slot Slot
	{
		[CompilerGenerated]
		get
		{
			return _E00B;
		}
		[CompilerGenerated]
		protected set
		{
			_E00B = value;
		}
	}

	public ItemView ContainedItemView => ItemView;

	protected string VisitorId => ItemController.ProfileId;

	public event Action _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E008 = (Action)Delegate.Combine(this.m__E008, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E008 = (Action)Delegate.Remove(this.m__E008, value);
		}
	}

	public event Action _E001
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E009 = (Action)Delegate.Combine(this.m__E009, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E009 = (Action)Delegate.Remove(this.m__E009, value);
		}
	}

	public event Action _E002
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_E00A = (Action)Delegate.Combine(_E00A, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_E00A = (Action)Delegate.Remove(_E00A, value);
		}
	}

	static SlotView()
	{
		SlotView.m__E000 = Color.red;
		SlotView.m__E001 = Color.green;
		SlotView.m__E002 = Color.blue;
		SlotView.m__E003 = Color.yellow;
	}

	void _E780._E2BC(_E780 _E000, DraggedItemView _E001, ItemView _E002, _E8D5 _E003)
	{
		if (!object.ReferenceEquals(_E000, this))
		{
			_E006(_E001, _E002, _E003);
		}
	}

	void _E780._E2BD(_E780 _E000, DraggedItemView _E001, ItemView _E002, _E8D5 _E003)
	{
		_E006(_E001, _E002, _E003);
	}

	void _E780._E2BE(_E780 _E000, DraggedItemView _E001, ItemView _E002)
	{
		_E000._E2C0(_E001);
	}

	protected virtual void Start()
	{
		if (_emptyBorder != null)
		{
			this.m__E004 = _emptyBorder.color;
		}
		if (_fullBorder != null)
		{
			this.m__E005 = _fullBorder.color;
		}
		if (_selectedBorder != null)
		{
			this.m__E006 = _selectedBorder.color;
		}
	}

	public _E35E _E2BB(Item _E000)
	{
		return new _E360(Slot);
	}

	public virtual void _E2C7(Slot _E000, _E357 _E001, _E356 _E002, _E7BA _E003, _E51A _E004 = null)
	{
		base.gameObject.SetActive(value: true);
		Slot = _E000;
		ItemOwner = _E000.ParentItem.Parent._E000();
		InventoryOwner = _E002;
		ItemController = _E001;
		this.m__E007 = _E004;
		InventoryScreen = _E003;
		if (_headerText != null)
		{
			_headerText.text = _E000.ID._E000().ToUpper();
		}
		base.name = _E000.ID + _E914._E000(48129);
		ItemOwner._E008 += this._E000;
		ItemOwner._E009 += this._E001;
		if (_E002 != null)
		{
			_E002._E001 += this._E003;
			_E002._E002 += this._E004;
		}
		if (Slot.ContainedItem != null)
		{
			_slotPlace.gameObject.SetActive(!Slot.ContainedItem.NotShownInSlot);
			if (!Slot.ContainedItem.NotShownInSlot)
			{
				CreateItemView(Slot.ContainedItem);
			}
		}
		else
		{
			SetSlotGraphics(fullSlot: false, selected: false);
		}
		_E333[] activeEvents = ItemOwner.ActiveEvents;
		foreach (_E333 obj in activeEvents)
		{
			if (obj is _E334)
			{
				_E334 obj2 = obj as _E334;
				if (obj2.To.Container == Slot)
				{
					if (ItemView == null)
					{
						CreateItemView(obj2.Item);
					}
					ItemView.IsBeingAdded.Value = true;
				}
			}
			else if (obj is _E335)
			{
				_E335 obj3 = obj as _E335;
				if (obj3.From.Container == Slot)
				{
					if (ItemView == null)
					{
						CreateItemView(obj3.Item);
					}
					ItemView.IsBeingRemoved.Value = true;
				}
			}
			else if (obj is _E33C)
			{
				_E33C obj4 = obj as _E33C;
				if (ItemView != null && obj4.Item == ItemView.Item)
				{
					ItemView.IsBeingDrained.Value = true;
				}
			}
			else if (obj is _E336)
			{
				_E336 obj5 = obj as _E336;
				if (ItemView != null && obj5.Item == ItemView.Item)
				{
					ItemView._E002(obj as _E336);
				}
			}
		}
	}

	public virtual void _E2BA()
	{
		if (Slot != null)
		{
			if (ItemView != null)
			{
				_E002();
			}
			ItemOwner._E008 -= _E000;
			ItemOwner._E009 -= _E001;
			if (InventoryOwner != null)
			{
				InventoryOwner._E001 -= _E003;
				InventoryOwner._E002 -= _E004;
			}
		}
		if (_tooltip.isActiveAndEnabled)
		{
			_tooltip.Close();
		}
		Slot = null;
		base.gameObject.SetActive(value: false);
	}

	private void _E000(_E334 _E000)
	{
		if (_E000.To is _E360 obj && obj.Slot == Slot)
		{
			OnAddToSlot(_E000.Item, _E000.Status);
		}
	}

	private void _E001(_E335 _E000)
	{
		if (_E000.From is _E360 obj && obj.Slot == Slot)
		{
			OnRemoveFromSlot(_E000.Item, _E000.Status);
		}
	}

	protected virtual void CreateItemView(Item item)
	{
		ItemView = SlotItemView._E000(item, ItemController, ItemOwner, InventoryOwner, _tooltip, InventoryScreen, this.m__E007);
		ItemView.Container = this;
		ItemView.transform.SetParent(_slotPlace);
		ItemView.transform.localPosition = Vector3.zero;
		ItemView.transform.localScale = Vector3.one;
		ItemView.GetComponent<RectTransform>().anchorMin = new Vector2(0f, 0f);
		ItemView.GetComponent<RectTransform>().anchorMax = new Vector2(1f, 1f);
		ItemView.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
		ItemView.GetComponent<RectTransform>().pivot = Vector2.zero;
		ItemView.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
		ItemView.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
		bool selected = false;
		if (InventoryOwner != null)
		{
			KeyValuePair<EBoundItem, Slot> keyValuePair = InventoryOwner.FastAccess.BoundCells.FirstOrDefault((KeyValuePair<EBoundItem, Slot> _E000) => _E000.Value == Slot);
			if (keyValuePair.Value != null)
			{
				ItemView._E00A(keyValuePair.Key);
			}
			else
			{
				KeyValuePair<EBoundItem, Item> keyValuePair2 = InventoryOwner.FastAccess.BoundItems.FirstOrDefault((KeyValuePair<EBoundItem, Item> _E000) => _E000.Value == item);
				if (keyValuePair2.Value != null)
				{
					ItemView._E00A(keyValuePair2.Key);
				}
				else
				{
					ItemView._E00B();
				}
			}
			selected = InventoryOwner.ItemInHands == item;
		}
		ScaleItem(_slotPlace.rect.size);
		SetSlotGraphics(fullSlot: true, selected);
	}

	protected virtual void OnAddToSlot(Item item, CommandStatus status)
	{
		switch (status)
		{
		case CommandStatus.Begin:
			CreateItemView(item);
			ItemView.IsBeingAdded.Value = true;
			_E049<GUISounds>.Instance._E001(item.ItemSound, EInventorySoundType.drop);
			break;
		case CommandStatus.Succeed:
			ItemView.IsBeingAdded.Value = false;
			if (this.m__E009 != null)
			{
				this.m__E009();
			}
			break;
		case CommandStatus.Failed:
			_E002();
			break;
		}
	}

	private void _E002()
	{
		ItemView._E2CA();
		ItemView = null;
		SetSlotGraphics(fullSlot: false, selected: false);
	}

	protected virtual void OnRemoveFromSlot(Item item, CommandStatus status)
	{
		switch (status)
		{
		case CommandStatus.Begin:
			ItemView.IsBeingRemoved.Value = true;
			if (_E00A != null)
			{
				_E00A();
			}
			break;
		case CommandStatus.Succeed:
			_E002();
			break;
		case CommandStatus.Failed:
			ItemView.IsBeingRemoved.Value = false;
			_E2C5(ItemView);
			break;
		}
	}

	private void _E003(_E337 _E000)
	{
		if (_E000.Item == Slot.ContainedItem && _E000.Status == CommandStatus.Succeed)
		{
			SetSlotGraphics(fullSlot: true, selected: true);
		}
	}

	private void _E004(_E338 _E000)
	{
		if (_E000.Item == Slot.ContainedItem && _E000.Status == CommandStatus.Succeed)
		{
			SetSlotGraphics(fullSlot: true, selected: false);
		}
	}

	protected void ScaleItem(Vector2 size)
	{
		ItemView.IconScale = size;
	}

	protected void SetSlotGraphics(bool fullSlot, bool selected)
	{
		if (_emptyBorder != null && _fullBorder != null)
		{
			_emptyBorder.gameObject.SetActive(!fullSlot);
			_fullBorder.gameObject.SetActive(fullSlot && !selected);
			if (_selectedBorder != null)
			{
				_selectedBorder.gameObject.SetActive(fullSlot && selected);
			}
			if (_selectedCorner != null)
			{
				_selectedCorner.gameObject.SetActive(fullSlot && selected);
			}
		}
		if (slotBackground != null)
		{
			slotBackground.gameObject.SetActive(!fullSlot);
		}
		if (slotBackImage != null)
		{
			slotBackImage.gameObject.SetActive(!fullSlot);
		}
	}

	public void _E2C2(DraggedItemView _E000, ItemView _E001)
	{
		Item item = _E000.Item;
		_E35E locationInOwner = _E000.LocationInOwner;
		Color color = _E005(item, locationInOwner);
		if (_emptyBorder != null)
		{
			_emptyBorder.color = color;
		}
		if (_fullBorder != null)
		{
			_fullBorder.color = color;
		}
		if (_selectedBorder != null)
		{
			_selectedBorder.color = color;
		}
	}

	private Color _E005(Item _E000, _E35E _E001)
	{
		if (object.ReferenceEquals(_E001.Container, Slot))
		{
			return SlotView.m__E001;
		}
		Item containedItem = Slot.ContainedItem;
		_E360 obj = new _E360(Slot);
		switch (GridView._E009(ItemController, _E000, _E001, containedItem, obj, _E005: false).Action)
		{
		case GridView.PossibleAction.Move:
		case GridView.PossibleAction.Apply:
			return SlotView.m__E001;
		case GridView.PossibleAction.Merge:
		case GridView.PossibleAction.Split:
		case GridView.PossibleAction.Transfer:
			return SlotView.m__E003;
		case GridView.PossibleAction.Swap:
			return SlotView.m__E002;
		default:
			return SlotView.m__E000;
		}
	}

	public void _E2C3()
	{
		if (_emptyBorder != null)
		{
			_emptyBorder.color = this.m__E004;
		}
		if (_fullBorder != null)
		{
			_fullBorder.color = this.m__E005;
		}
		if (_selectedBorder != null)
		{
			_selectedBorder.color = this.m__E006;
		}
	}

	public virtual void _E2C4(ItemView _E000)
	{
		if (_E00A != null)
		{
			_E00A();
		}
	}

	public virtual void _E2C5(ItemView _E000)
	{
		_E000.IsBeingDragged.Value = false;
		if (this.m__E009 != null)
		{
			this.m__E009();
		}
	}

	public void _E006(DraggedItemView _E000, ItemView _E001, _E8D5 _E002)
	{
		Item item = _E000.Item;
		_E35E locationInOwner = _E000.LocationInOwner;
		Item containedItem = Slot.ContainedItem;
		_E360 obj = new _E360(Slot);
		GridView._E77B obj2 = GridView._E009(ItemController, item, locationInOwner, containedItem, obj, _E005: false);
		switch (obj2.Action)
		{
		case GridView.PossibleAction.Move:
			ItemController._E0DC(item, obj, _E002);
			break;
		case GridView.PossibleAction.Merge:
			ItemController._E0DF(item, _E001.Item, _E002);
			break;
		case GridView.PossibleAction.Split:
			_E000.OriginalItemView.Container._E2C5(_E000.OriginalItemView);
			if (obj2.Count > 1 && obj2.ShowDialog)
			{
				_E049<SplitDialog>.Instance._E000(_E914._E000(39045)._E000(), obj2.Count, ((RectTransform)_E000.transform).anchoredPosition, delegate(int num)
				{
					_E049<SplitDialog>.Instance._E004();
					ItemController._E0DE(item, obj, num);
				}, delegate
				{
					_E049<SplitDialog>.Instance._E004();
				});
			}
			else
			{
				ItemController._E0DE(item, obj, obj2.Count, _E002);
			}
			break;
		case GridView.PossibleAction.Transfer:
			_E000.OriginalItemView.Container._E2C5(_E000.OriginalItemView);
			if (obj2.Count > 1 && obj2.ShowDialog)
			{
				_E049<SplitDialog>.Instance._E000(_E914._E000(39281)._E000(), obj2.Count, ((RectTransform)_E000.transform).anchoredPosition, delegate(int num)
				{
					_E049<SplitDialog>.Instance._E004();
					ItemController._E0E0(item, containedItem, num);
				}, delegate
				{
					_E049<SplitDialog>.Instance._E004();
				});
			}
			else
			{
				ItemController._E0E0(item, containedItem, obj2.Count, _E002);
			}
			break;
		case GridView.PossibleAction.Swap:
			ItemController._E0E7(item, locationInOwner, _E001.Item, obj, _E002);
			break;
		case GridView.PossibleAction.Apply:
			ItemController._E0E9(item, _E001.Item, _E002);
			break;
		}
	}

	public bool _E2C1(DraggedItemView _E000, ItemView _E001)
	{
		Item item = _E000.Item;
		_E35E locationInOwner = _E000.LocationInOwner;
		Item containedItem = Slot.ContainedItem;
		_E360 obj = new _E360(Slot);
		return GridView._E009(ItemController, item, locationInOwner, containedItem, obj, _E005: false).Action != GridView.PossibleAction.None;
	}

	public bool _E2BF(ItemView _E000)
	{
		return !ItemOwner.Locked;
	}

	public void _E2C0(DraggedItemView _E000)
	{
		Debug.Log(_E914._E000(48139));
	}

	public void _E007()
	{
		if (this.m__E008 != null)
		{
			this.m__E008();
		}
	}

	[CompilerGenerated]
	private static void _E008()
	{
		_E049<SplitDialog>.Instance._E004();
	}

	[CompilerGenerated]
	private static void _E009()
	{
		_E049<SplitDialog>.Instance._E004();
	}
}
