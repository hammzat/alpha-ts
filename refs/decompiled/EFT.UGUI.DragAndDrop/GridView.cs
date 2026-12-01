using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI.DragAndDrop;

public class GridView : MonoBehaviour, _E780
{
	public enum PossibleAction
	{
		None,
		Move,
		Merge,
		Split,
		Transfer,
		Swap,
		Apply
	}

	public struct _E77B
	{
		public PossibleAction Action;

		public bool ShowDialog;

		public int Count;
	}

	[CompilerGenerated]
	private sealed class _E77C
	{
		internal _E362 _E000;

		internal GridView _E001;

		internal bool _E000(ItemView _E000)
		{
			return _E001.Grid._E00C(_E000.Item) == this._E000.LocationInGrid;
		}
	}

	[CompilerGenerated]
	private sealed class _E77D
	{
		internal _E362 _E000;

		internal GridView _E001;

		internal bool _E000(ItemView _E000)
		{
			return _E001.Grid._E00C(_E000.Item) == this._E000.LocationInGrid;
		}
	}

	[CompilerGenerated]
	private sealed class _E77E
	{
		internal Item _E000;

		internal _E362 _E001;

		internal Item _E002;

		internal GridView _E003;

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

	[CompilerGenerated]
	private sealed class _E77F
	{
		internal Item _E000;

		internal Func<ItemView, bool> _E001;

		internal bool _E000(ItemView _E000)
		{
			return _E000.Item == this._E000 && _E001(_E000);
		}
	}

	[SerializeField]
	private Image highlightPanel;

	[SerializeField]
	protected SimpleTooltip _tooltip;

	[SerializeField]
	private bool _nonInteractable;

	[SerializeField]
	protected bool _moveOnly;

	protected FilterPanel FilterPanel;

	public _E23C Grid;

	protected _E355 ItemOwner;

	protected _E356 InventoryOwner;

	protected _E357 ItemController;

	protected _E7BA InventoryScreen;

	protected static readonly Color InvalidOperationColor = new Color(0.68f, 0f, 0f, 0.57f);

	protected static readonly Color ValidMoveColor = new Color(0.06f, 0.38f, 0.06f, 0.57f);

	protected static readonly Color SwapColor = new Color(0f, 0.16f, 0.48f, 0.57f);

	protected static readonly Color SplitMergeColor = new Color(0.69f, 0.66f, 0f, 0.57f);

	internal readonly List<ItemView> _E000 = new List<ItemView>();

	[SerializeField]
	private bool _drawDebugGizmos;

	[CompilerGenerated]
	private static Func<ItemView, bool> m__E001;

	[CompilerGenerated]
	private static Func<ItemView, bool> m__E002;

	[CompilerGenerated]
	private static Func<ItemView, bool> m__E003;

	[CompilerGenerated]
	private static Func<ItemView, bool> m__E004;

	[CompilerGenerated]
	private static Func<ItemView, bool> m__E005;

	[CompilerGenerated]
	private static Func<ItemView, bool> m__E006;

	[CompilerGenerated]
	private static Func<ItemView, bool> m__E007;

	[CompilerGenerated]
	private static Action m__E008;

	[CompilerGenerated]
	private static Action m__E009;

	public _E35E _E2BB(Item _E000)
	{
		return new _E362(Grid, Grid._E00C(_E000));
	}

	public void _E000(_E23C _E000, _E357 _E001, _E356 _E002, FilterPanel _E003, _E7BA _E004)
	{
		base.gameObject.SetActive(value: true);
		Grid = _E000;
		ItemOwner = _E000.ParentItem.Parent._E000();
		InventoryOwner = _E002;
		ItemController = _E001;
		InventoryScreen = _E004;
		FilterPanel = _E003;
		if (FilterPanel != null)
		{
			FilterPanel._E000();
		}
		_E430 obj = ItemViewFactory._E002(Grid.GridWidth, Grid.GridHeight);
		LayoutElement component = GetComponent<LayoutElement>();
		if (component != null)
		{
			component.minWidth = obj.X;
			component.minHeight = obj.Y;
		}
		else
		{
			((RectTransform)base.transform).sizeDelta = obj;
		}
		ItemOwner._E008 += this._E001;
		ItemOwner._E009 += this._E002;
		if (InventoryOwner != null)
		{
			InventoryOwner._E001 += this._E003;
			InventoryOwner._E002 += this._E004;
		}
		object obj2;
		if (_E000 is _E250)
		{
			IEnumerable<KeyValuePair<Item, LocationInGrid>> enumerable = ((_E250)_E000)._E000(ItemController.ProfileId);
			obj2 = enumerable;
		}
		else
		{
			obj2 = _E000.ContainedItems;
		}
		IEnumerable<KeyValuePair<Item, LocationInGrid>> enumerable2 = (IEnumerable<KeyValuePair<Item, LocationInGrid>>)obj2;
		foreach (KeyValuePair<Item, LocationInGrid> item in enumerable2)
		{
			_E006(CreateItemView(item.Key, item.Value, _E004), item.Value);
		}
		_E008();
		_E333[] activeEvents = ItemOwner.ActiveEvents;
		foreach (_E333 obj3 in activeEvents)
		{
			if (obj3 is _E334)
			{
				_E334 obj4 = obj3 as _E334;
				if (obj4.To.Container == Grid)
				{
					_E362 obj5 = (_E362)obj4.To;
					ItemView itemView = _E00A(obj4.Item, (ItemView itemView5) => Grid._E00C(itemView5.Item) == obj5.LocationInGrid);
					if (itemView == null)
					{
						itemView = CreateItemView(obj4.Item, obj5.LocationInGrid, _E004);
						_E006(itemView, obj5.LocationInGrid);
					}
					itemView.IsBeingAdded.Value = true;
				}
			}
			else if (obj3 is _E335)
			{
				_E335 obj6 = obj3 as _E335;
				if (obj6.From.Container == Grid)
				{
					_E362 obj7 = (_E362)obj6.From;
					ItemView itemView2 = _E00A(obj6.Item, (ItemView itemView5) => Grid._E00C(itemView5.Item) == obj7.LocationInGrid);
					if (itemView2 == null)
					{
						itemView2 = CreateItemView(obj6.Item, obj7.LocationInGrid, _E004);
						_E006(itemView2, obj7.LocationInGrid);
					}
					itemView2.IsBeingRemoved.Value = true;
				}
			}
			else if (obj3 is _E33C)
			{
				_E33C obj8 = obj3 as _E33C;
				ItemView itemView3 = _E00A(obj8.Item, (ItemView itemView5) => true);
				if (itemView3 != null)
				{
					itemView3.IsBeingDrained.Value = true;
				}
			}
			else if (obj3 is _E336)
			{
				_E336 obj9 = obj3 as _E336;
				ItemView itemView4 = _E00A(obj9.Item, (ItemView itemView5) => true);
				if (itemView4 != null)
				{
					itemView4._E002(obj3 as _E336);
				}
			}
		}
	}

	public virtual void _E2BA()
	{
		if (Grid == null)
		{
			Debug.LogWarning(_E914._E000(49039), this);
			return;
		}
		Grid = null;
		foreach (ItemView item in this._E000)
		{
			item._E2CA();
		}
		this._E000.Clear();
		ItemOwner._E008 -= _E001;
		ItemOwner._E009 -= _E002;
		if (InventoryOwner != null)
		{
			InventoryOwner._E001 -= _E003;
			InventoryOwner._E002 -= _E004;
		}
		if (FilterPanel != null)
		{
			FilterPanel._E006();
		}
		base.gameObject.SetActive(value: false);
	}

	private void OnDrawGizmos()
	{
		if (!_drawDebugGizmos)
		{
			return;
		}
		for (int i = 0; i < Grid.GridHeight; i++)
		{
			for (int j = 0; j < Grid.GridWidth; j++)
			{
				if (Grid.LayoutBuffer[j, i])
				{
					_E430 obj = ItemViewFactory._E002(j, i);
					Vector3 vector = new Vector3((float)obj.X + 31f, (float)(-obj.Y) - 31f);
					Gizmos.DrawIcon(base.transform.position + vector, _E914._E000(48250), allowScaling: true);
				}
			}
		}
	}

	private void _E001(_E334 _E000)
	{
		if (_E000.To.Container != Grid)
		{
			return;
		}
		switch (_E000.Status)
		{
		case CommandStatus.Begin:
		{
			ItemView itemView2 = CreateItemView(_E000.Item, ((_E362)_E000.To).LocationInGrid, InventoryScreen);
			itemView2.IsBeingAdded.Value = true;
			_E006(itemView2, ((_E362)_E000.To).LocationInGrid);
			_E049<GUISounds>.Instance._E001(_E000.Item.ItemSound, EInventorySoundType.drop);
			break;
		}
		case CommandStatus.Succeed:
		{
			ItemView itemView3 = _E00A(_E000.Item, (ItemView itemView4) => itemView4.IsBeingAdded);
			itemView3.IsBeingAdded.Value = false;
			break;
		}
		case CommandStatus.Failed:
		{
			ItemView itemView = _E00A(_E000.Item, (ItemView itemView4) => itemView4.IsBeingAdded);
			this._E000.Remove(itemView);
			itemView._E2CA();
			break;
		}
		}
	}

	private void _E002(_E335 _E000)
	{
		if (_E000.From.Container != Grid)
		{
			return;
		}
		switch (_E000.Status)
		{
		case CommandStatus.Begin:
		{
			ItemView itemView2 = _E00A(_E000.Item, (ItemView itemView4) => true);
			itemView2.IsBeingRemoved.Value = true;
			break;
		}
		case CommandStatus.Succeed:
		{
			ItemView itemView3 = _E00A(_E000.Item, (ItemView itemView4) => itemView4.IsBeingRemoved);
			this._E000.Remove(itemView3);
			itemView3._E2CA();
			break;
		}
		case CommandStatus.Failed:
		{
			ItemView itemView = _E00A(_E000.Item, (ItemView itemView4) => itemView4.IsBeingRemoved);
			itemView.IsBeingRemoved.Value = false;
			_E2C5(itemView);
			break;
		}
		}
	}

	private void _E003(_E337 _E000)
	{
	}

	private void _E004(_E338 _E000)
	{
	}

	private void _E005(ItemView _E000, LocationInGrid _E001)
	{
		_E000.transform.localScale = Vector3.one;
		_E000.gameObject.GetComponent<RectTransform>().pivot = new Vector2(0f, 0f);
		_E000.gameObject.GetComponent<RectTransform>().anchorMin = new Vector2(0f, 0f);
		_E000.gameObject.GetComponent<RectTransform>().anchorMax = new Vector2(0f, 0f);
		_E000.transform.localPosition = Vector3.zero;
		_E000.gameObject.GetComponent<RectTransform>().anchoredPosition = new Vector2(_E001.x * 63, (Grid.GridHeight - _E001.y - _E000.RotatedHeight) * 63);
	}

	protected virtual ItemView CreateItemView(Item item, LocationInGrid location, _E7BA inventoryScreen)
	{
		return GridItemView._E000(item, location.r, ItemController, ItemOwner, InventoryOwner, FilterPanel, _tooltip, inventoryScreen);
	}

	private void _E006(ItemView _E000, LocationInGrid _E001)
	{
		_E000.transform.SetParent(base.transform);
		_E005(_E000, _E001);
		_E000.Container = this;
		this._E000.Add(_E000);
	}

	private void _E007()
	{
		if (!highlightPanel.gameObject.activeSelf)
		{
			highlightPanel.gameObject.SetActive(value: true);
		}
	}

	private void _E008()
	{
		highlightPanel.gameObject.SetActive(value: false);
	}

	public void _E2C2(DraggedItemView _E000, ItemView _E001)
	{
		_E007();
		Item item = _E000.Item;
		_E35E locationInOwner = _E000.LocationInOwner;
		LocationInGrid locationInGrid = CalculateItemLocation(_E000);
		if (locationInGrid.x < 0 || locationInGrid.x >= Grid.GridWidth || locationInGrid.y < 0 || locationInGrid.y >= Grid.GridHeight)
		{
			highlightPanel.color = InvalidOperationColor;
		}
		else
		{
			highlightPanel.color = GetHighlightColor(item, locationInOwner, _E001, locationInGrid);
		}
		highlightPanel.rectTransform.localScale = Vector3.one;
		highlightPanel.rectTransform.pivot = new Vector2(0f, 0f);
		highlightPanel.rectTransform.anchorMin = new Vector2(0f, 0f);
		highlightPanel.rectTransform.anchorMax = new Vector2(0f, 0f);
		highlightPanel.rectTransform.localPosition = Vector3.zero;
		int x = locationInGrid.x;
		int num = Grid.GridHeight - locationInGrid.y - _E000.RotatedHeight;
		int value = x + _E000.RotatedWidth;
		int value2 = num + _E000.RotatedHeight;
		x = Mathf.Clamp(x, 0, Grid.GridWidth);
		num = Mathf.Clamp(num, 0, Grid.GridHeight);
		value = Mathf.Clamp(value, 0, Grid.GridWidth);
		value2 = Mathf.Clamp(value2, 0, Grid.GridHeight);
		highlightPanel.rectTransform.anchoredPosition = new Vector2(x * 63, num * 63);
		highlightPanel.rectTransform.sizeDelta = new Vector2((value - x) * 63, (value2 - num) * 63);
	}

	protected virtual Color GetHighlightColor(Item item, _E35E from, ItemView targetItemView, LocationInGrid targetPlace)
	{
		if (_nonInteractable)
		{
			return InvalidOperationColor;
		}
		if (object.ReferenceEquals(from.Container, Grid))
		{
			LocationInGrid locationInGrid = Grid._E00C(item);
			if (locationInGrid == targetPlace)
			{
				return ValidMoveColor;
			}
		}
		Item item2 = ((!(targetItemView != null)) ? null : targetItemView.Item);
		_E362 obj = new _E362(Grid, targetPlace);
		switch (_E009(ItemController, item, from, item2, obj, _moveOnly).Action)
		{
		case PossibleAction.Move:
		case PossibleAction.Apply:
			return ValidMoveColor;
		case PossibleAction.Merge:
		case PossibleAction.Split:
		case PossibleAction.Transfer:
			return SplitMergeColor;
		case PossibleAction.Swap:
			return SwapColor;
		default:
			return InvalidOperationColor;
		}
	}

	public void _E2C3()
	{
		_E008();
	}

	protected LocationInGrid CalculateItemLocation(DraggedItemView itemView)
	{
		RectTransform rectTransform = (RectTransform)itemView.transform;
		Vector2 vector = ((Vector2)base.transform.InverseTransformPoint(itemView.transform.position) + rectTransform.rect.min) * (1f / 63f);
		vector.x += 0.5f;
		vector.y += (float)itemView.RotatedHeight - 0.5f;
		return new LocationInGrid((vector.x >= 0f) ? ((int)vector.x) : 0, (0f - vector.y >= 0f) ? (-(int)vector.y) : 0, itemView.ItemRotation);
	}

	public void _E2C4(ItemView _E000)
	{
	}

	public void _E2C5(ItemView _E000)
	{
		_E000.IsBeingDragged.Value = false;
	}

	public virtual bool _E2C1(DraggedItemView _E000, ItemView _E001)
	{
		if (_nonInteractable)
		{
			return false;
		}
		Item item = _E000.Item;
		_E35E locationInOwner = _E000.LocationInOwner;
		LocationInGrid locationInGrid = CalculateItemLocation(_E000);
		Item item2 = ((!(_E001 != null)) ? null : _E001.Item);
		_E362 obj = new _E362(Grid, locationInGrid);
		return _E009(ItemController, item, locationInOwner, item2, obj, _moveOnly).Action != PossibleAction.None;
	}

	public bool _E2BF(ItemView _E000)
	{
		return !ItemOwner.Locked;
	}

	public static _E77B _E009(_E357 _E000, Item _E001, _E35E _E002, Item _E003, _E35E _E004, bool _E005)
	{
		bool flag = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
		_E77B result = new _E77B
		{
			Action = PossibleAction.None
		};
		if (!flag)
		{
			if (_E003 == null)
			{
				if (_E000._E0EB(_E001, _E004))
				{
					result.Action = PossibleAction.Move;
				}
				else if ((result.Count = _E000._E0EF(_E001, _E004)) > 0)
				{
					result.Action = PossibleAction.Split;
				}
			}
			else if (!_E005)
			{
				if (_E000._E0ED(_E001, _E003))
				{
					result.Action = PossibleAction.Merge;
				}
				else if ((result.Count = _E000._E0EE(_E001, _E003)) > 0)
				{
					result.Action = PossibleAction.Transfer;
				}
				else if (_E000._E0EA(_E001, _E003))
				{
					result.Action = PossibleAction.Apply;
				}
				else if (_E000._E0EC(_E001, _E002, _E003, _E004))
				{
					result.Action = PossibleAction.Swap;
				}
			}
		}
		else if (!_E005)
		{
			result.ShowDialog = true;
			if (_E003 == null)
			{
				if ((result.Count = _E000._E0EF(_E001, _E004)) > 0)
				{
					result.Action = PossibleAction.Split;
				}
			}
			else if ((result.Count = _E000._E0EE(_E001, _E003)) > 0)
			{
				result.Action = PossibleAction.Transfer;
			}
		}
		return result;
	}

	public virtual void _E2C6(DraggedItemView _E000, ItemView _E001, _E8D5 _E002)
	{
		if (_nonInteractable)
		{
			return;
		}
		Item item = _E000.Item;
		_E35E locationInOwner = _E000.LocationInOwner;
		LocationInGrid locationInGrid = CalculateItemLocation(_E000);
		Item item2 = ((!(_E001 != null)) ? null : _E001.Item);
		_E362 obj = new _E362(Grid, locationInGrid);
		_E77B obj2 = _E009(ItemController, item, locationInOwner, item2, obj, _moveOnly);
		switch (obj2.Action)
		{
		case PossibleAction.Move:
			ItemController._E0DC(item, obj, _E002);
			break;
		case PossibleAction.Merge:
			ItemController._E0DF(item, item2, _E002);
			break;
		case PossibleAction.Split:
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
		case PossibleAction.Transfer:
			_E000.OriginalItemView.Container._E2C5(_E000.OriginalItemView);
			if (obj2.Count > 1 && obj2.ShowDialog)
			{
				_E049<SplitDialog>.Instance._E000(_E914._E000(39281)._E000(), obj2.Count, ((RectTransform)_E000.transform).anchoredPosition, delegate(int num)
				{
					_E049<SplitDialog>.Instance._E004();
					ItemController._E0E0(item, item2, num);
				}, delegate
				{
					_E049<SplitDialog>.Instance._E004();
				});
			}
			else
			{
				ItemController._E0E0(item, item2, obj2.Count, _E002);
			}
			break;
		case PossibleAction.Swap:
			ItemController._E0E7(item, locationInOwner, item2, obj, _E002);
			break;
		case PossibleAction.Apply:
			ItemController._E0E9(item, _E001.Item, _E002);
			_E049<GUISounds>.Instance._E001(item.ItemSound, EInventorySoundType.use);
			break;
		}
	}

	public void _E2C0(DraggedItemView _E000)
	{
		throw new NotImplementedException();
	}

	public virtual void _E2BC(_E780 _E000, DraggedItemView _E001, ItemView _E002, _E8D5 _E003)
	{
		_E2C6(_E001, _E002, _E003);
	}

	public virtual void _E2BD(_E780 _E000, DraggedItemView _E001, ItemView _E002, _E8D5 _E003)
	{
		_E2C6(_E001, _E002, _E003);
	}

	public virtual void _E2BE(_E780 _E000, DraggedItemView _E001, ItemView _E002)
	{
		_E000._E2C0(_E001);
	}

	private ItemView _E00A(Item _E000, Func<ItemView, bool> _E001)
	{
		return this._E000.Find((ItemView itemView) => itemView.Item == _E000 && _E001(itemView));
	}

	[CompilerGenerated]
	private static bool _E00B(ItemView _E000)
	{
		return true;
	}

	[CompilerGenerated]
	private static bool _E00C(ItemView _E000)
	{
		return true;
	}

	[CompilerGenerated]
	private static bool _E00D(ItemView _E000)
	{
		return _E000.IsBeingAdded;
	}

	[CompilerGenerated]
	private static bool _E00E(ItemView _E000)
	{
		return _E000.IsBeingAdded;
	}

	[CompilerGenerated]
	private static bool _E00F(ItemView _E000)
	{
		return true;
	}

	[CompilerGenerated]
	private static bool _E010(ItemView _E000)
	{
		return _E000.IsBeingRemoved;
	}

	[CompilerGenerated]
	private static bool _E011(ItemView _E000)
	{
		return _E000.IsBeingRemoved;
	}

	[CompilerGenerated]
	private static void _E012()
	{
		_E049<SplitDialog>.Instance._E004();
	}

	[CompilerGenerated]
	private static void _E013()
	{
		_E049<SplitDialog>.Instance._E004();
	}
}
