using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UGUI;

public class ModSlotView : SlotView, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	[CompilerGenerated]
	private sealed class _E781
	{
		internal Slot _E000;

		internal bool _E000(string _E000)
		{
			return this._E000.Id.Contains(_E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E782
	{
		internal _E184 _E000;

		internal Type _E000(string _E000)
		{
			return _E2A8.TypeTable.ContainsKey(_E000) ? _E2A8.TypeTable[_E000] : ((!this._E000.ContainsKey(_E000)) ? null : _E2A8.TypeTable[this._E000[_E000]._parent]);
		}
	}

	[SerializeField]
	private CanvasGroup _canvasGroup;

	[SerializeField]
	private Text slotName;

	[SerializeField]
	private RectTransform filtersGroup;

	private new string m__E000;

	private new bool m__E001;

	[CompilerGenerated]
	private new static Func<_E24F, IEnumerable<string>> m__E002;

	[CompilerGenerated]
	private static Func<Type, Sprite> m__E003;

	[CompilerGenerated]
	private static Func<Sprite, bool> m__E004;

	public new void _E000(KeyValuePair<EModLockedState, string> _E000, SimpleTooltip _E001)
	{
		_tooltip = _E001;
		this.m__E000 = _E000.Value;
		switch (_E000.Key)
		{
		case EModLockedState.Unlocked:
			this._E001(_E000: false);
			break;
		case EModLockedState.TraderLock:
		case EModLockedState.RaidLock:
			this._E001(_E000: true);
			break;
		default:
			throw new ArgumentOutOfRangeException(_E914._E000(48203), _E000, null);
		}
	}

	private new void _E001(bool _E000)
	{
		this.m__E001 = _E000;
		_canvasGroup.alpha = ((!this.m__E001) ? 1f : 0.3f);
		_canvasGroup.blocksRaycasts = !this.m__E001;
		_canvasGroup.interactable = !this.m__E001;
	}

	public override void _E2C7(Slot _E000, _E357 _E001, _E356 _E002, _E7BA _E003, _E51A _E004 = null)
	{
		string text = Enum.GetNames(typeof(EWeaponModType)).FirstOrDefault((string value) => _E000.Id.Contains(value));
		if (string.IsNullOrEmpty(text))
		{
			Debug.Log(string.Format(_E914._E000(48183), _E000.Id));
		}
		Sprite sprite = Resources.Load<Sprite>(_E914._E000(48188) + text);
		slotBackImage.sprite = sprite;
		slotBackImage.SetNativeSize();
		bool flag = _E000.ContainedItem == null;
		slotName.text = _E000.ID._E000().ToUpper();
		slotName.gameObject.SetActive(flag);
		if (flag)
		{
			this._E002(_E000);
		}
		base._E2C7(_E000, _E001, _E002, _E003, _E004);
	}

	protected override void CreateItemView(Item item)
	{
		ItemView = GridItemView._E000(item, ItemRotation.Horizontal, ItemController, ItemOwner, InventoryOwner, null, _tooltip, InventoryScreen);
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
		ItemView._E00B();
		ScaleItem((base.transform as RectTransform).sizeDelta);
		SetSlotGraphics(fullSlot: true, selected: false);
		_fullBorder.transform.SetAsLastSibling();
	}

	private new void _E002(Slot _E000)
	{
		if (_E000.Filters == null)
		{
			return;
		}
		string[] source = _E000.Filters.SelectMany((_E24F obj) => obj.AcceptableNodes).ToArray();
		_E184 itemTemplates = _E049<_E25D>.Instance.ItemTemplates;
		IEnumerable<Type> source2 = source.Select((string key) => _E2A8.TypeTable.ContainsKey(key) ? _E2A8.TypeTable[key] : ((!itemTemplates.ContainsKey(key)) ? null : _E2A8.TypeTable[itemTemplates[key]._parent]));
		IEnumerable<Sprite> enumerable = (from type in source2
			select ItemViewFactory._E005(type) into sprite
			where sprite != null
			select sprite).Distinct();
		foreach (Sprite item in enumerable)
		{
			Image image = UnityEngine.Object.Instantiate(Resources.Load<Image>(_E914._E000(48165)));
			image.transform.SetParent(filtersGroup, worldPositionStays: false);
			image.sprite = item;
			image.SetNativeSize();
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (ItemView != null && this.m__E001 && this.m__E000 != string.Empty)
		{
			_tooltip._E000(this.m__E000 + _E914._E000(48156) + ItemView.Item.Name._E000(), eventData.position, 0f);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_tooltip.Close();
	}

	[CompilerGenerated]
	private static IEnumerable<string> _E003(_E24F _E000)
	{
		return _E000.AcceptableNodes;
	}

	[CompilerGenerated]
	private static Sprite _E004(Type _E000)
	{
		return ItemViewFactory._E005(_E000);
	}

	[CompilerGenerated]
	private static bool _E005(Sprite _E000)
	{
		return _E000 != null;
	}
}
