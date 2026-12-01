using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UGUI.DragAndDrop;

public class GridItemView : ItemView
{
	protected enum EItemValueFormat
	{
		OneValue,
		TwoValues,
		Other
	}

	[CompilerGenerated]
	private sealed class _E78C
	{
		internal Item _E000;

		internal GridItemView _E001;

		internal bool _E000(KeyValuePair<EBoundItem, Item> _E000)
		{
			return _E000.Value == this._E000;
		}

		internal void _E001(bool _E000)
		{
			this._E001._notExaminedBackground.gameObject.SetActive(!_E000 && !this._E001.Examined);
		}
	}

	[SerializeField]
	protected Image _notExaminedBackground;

	[SerializeField]
	protected Image _modTypeIcon;

	[SerializeField]
	protected Image _modIcon;

	[SerializeField]
	protected Image _secureIcon;

	[SerializeField]
	protected Image _lockedIcon;

	[SerializeField]
	protected Image _specialIcon;

	[SerializeField]
	protected Text ItemInscription;

	[SerializeField]
	protected Text ItemValue;

	[SerializeField]
	protected Text Caption;

	[SerializeField]
	protected BindPanel _bindPanel;

	[SerializeField]
	protected RectTransform _infoPanel;

	protected FilterPanel FilterPanel;

	protected virtual string ValueFormat => _E914._E000(45777);

	protected override void OnBeingExaminedChanged(bool isBeingExamined)
	{
		base.OnBeingExaminedChanged(isBeingExamined);
		ItemInscription.gameObject.SetActive(!isBeingExamined);
		ItemValue.gameObject.SetActive(!isBeingExamined);
		Caption.gameObject.SetActive(!isBeingExamined);
	}

	public static GridItemView _E000(Item _E000, ItemRotation _E001, _E357 _E002, _E355 _E003, _E356 _E004, FilterPanel _E005, SimpleTooltip _E006, _E7BA _E007)
	{
		GridItemView gridItemView = ItemViewFactory._E000<GridItemView>(_E914._E000(45772)).NewGridItemView(_E000, _E001, _E002, _E003, _E004, _E005, _E006, _E007);
		gridItemView.Init();
		return gridItemView;
	}

	protected GridItemView NewGridItemView(Item item, ItemRotation rotation, _E357 itemController, _E355 itemOwner, _E356 inventoryOwner, FilterPanel filterPanel, SimpleTooltip tooltip, _E7BA inventoryScreen)
	{
		NewItemView(item, rotation, itemController, itemOwner, inventoryOwner, inventoryScreen);
		base.RectTransform.anchorMin = new Vector2(0f, 0f);
		base.RectTransform.anchorMax = new Vector2(0f, 0f);
		Tooltip = tooltip;
		FilterPanel = filterPanel;
		itemOwner._E008 += _E005;
		itemOwner._E009 += _E003;
		itemOwner._E00A += _E002;
		itemOwner._E00B += _E008;
		itemOwner._E00C += _E009;
		if (InventoryOwner != null)
		{
			InventoryOwner._E006 += _E007;
			InventoryOwner._E007 += _E006;
			KeyValuePair<EBoundItem, Item> keyValuePair = inventoryOwner.FastAccess.BoundItems.FirstOrDefault((KeyValuePair<EBoundItem, Item> _E000) => _E000.Value == item);
			if (keyValuePair.Value != null)
			{
				_E00A(keyValuePair.Key);
			}
			else
			{
				_E00B();
			}
		}
		if (FilterPanel != null)
		{
			FilterPanel._E001(this);
			FilterPanel._E000 += _E001;
		}
		SetBindings(IsBeingDragged._E239(delegate(bool _E000)
		{
			_notExaminedBackground.gameObject.SetActive(!_E000 && !base.Examined);
		}));
		return this;
	}

	private void _E001()
	{
		IsFilteredOut.Value = !FilterPanel.CurrentFilter.Any((Type _E000) => base.Item.GetType().IsSubclassOf(_E000)) && !FilterPanel.CurrentFilter.Any((Type _E000) => base.Item.GetType() == _E000);
	}

	private void _E002(_E33B _E000)
	{
		if (_E000.Item == base.Item)
		{
			IsBeingDragged.Value = false;
			_E2C8();
		}
	}

	private void _E003(_E335 _E000)
	{
		if (_E000.Status == CommandStatus.Succeed)
		{
			_E004(_E000.From);
		}
	}

	private void _E004(_E35E _E000)
	{
		if (this == null)
		{
			return;
		}
		_E35E obj = _E000;
		while (obj != null && !(obj is _E35F))
		{
			if (obj.Container.ParentItem == base.Item)
			{
				if (ItemIcon != null)
				{
					ItemIcon.Changed._E003(base.OnIconChanged);
				}
				ItemIcon = ItemViewFactory._E003(base.Item);
				ItemIcon.Changed._E002(base.OnIconChanged);
				_E2C8();
				break;
			}
			obj = obj.Container.ParentItem.Parent;
		}
	}

	private void _E005(_E334 _E000)
	{
		if (_E000.Status == CommandStatus.Succeed)
		{
			_E004(_E000.To);
		}
	}

	private void _E006(_E33A _E000)
	{
		if (_E000.Item == base.Item)
		{
			_E00B();
		}
	}

	private void _E007(_E339 _E000)
	{
		if (_E000.Item == base.Item)
		{
			_E00A(_E000.Index);
		}
	}

	private void _E008(_E33C _E000)
	{
		if (_E000.Item == base.Item)
		{
			IsBeingDrained.Value = _E000.Status == CommandStatus.Begin;
		}
	}

	private void _E009(_E336 _E000)
	{
		if (_E000.Item == base.Item)
		{
			_E002(_E000);
			_E2C8();
			UpdateExaminedStatus();
		}
		else if (_E000.Item.TemplateId == base.Item.TemplateId)
		{
			_E2C8();
		}
	}

	public override void OnPointerEnter(PointerEventData eventData)
	{
		base.OnPointerEnter(eventData);
		if (Tooltip != null)
		{
			Tooltip._E000((!base.Examined) ? _E914._E000(42007)._E000() : base.Item.Name._E000(), eventData.position, 1.5f);
		}
		else
		{
			Debug.LogWarning(_E914._E000(45752) + base.name + _E914._E000(45732));
		}
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		base.OnPointerExit(eventData);
		if (Tooltip != null)
		{
			Tooltip.Close();
		}
		else
		{
			Debug.LogWarning(_E914._E000(45752) + base.name + _E914._E000(45732));
		}
	}

	protected override void SetStaticInfo(Item item)
	{
		base.SetStaticInfo(item);
		ItemInscription.text = string.Empty;
		Sprite sprite = ItemViewFactory._E004(item);
		Sprite sprite2 = ItemViewFactory._E009(item);
		string text = ItemViewFactory._E011(item);
		_modTypeIcon.gameObject.SetActive(sprite2 != null && base.Examined);
		_modIcon.gameObject.SetActive(sprite != null && base.Examined);
		_specialIcon.gameObject.SetActive(!string.IsNullOrEmpty(text) && base.Examined);
		if (sprite != null)
		{
			_modIcon.sprite = sprite;
			_modIcon.SetNativeSize();
		}
		if (sprite2 != null)
		{
			_modTypeIcon.sprite = sprite2;
			_modTypeIcon.SetNativeSize();
		}
		if (!string.IsNullOrEmpty(text))
		{
			_specialIcon.sprite = Resources.Load<Sprite>(_E914._E000(45714) + text);
			_specialIcon.SetNativeSize();
		}
	}

	protected static string GetStackColor(Item item)
	{
		string result = _E914._E000(45702);
		if (item is _E2C5)
		{
			result = _E914._E000(45710);
		}
		else if (item is _E260)
		{
			result = _E914._E000(45942);
		}
		return result;
	}

	public override void _E2C8()
	{
		Weapon weapon = base.Item as Weapon;
		_E2B6 obj = base.Item as _E2B6;
		AmmoBox ammoBox = base.Item as AmmoBox;
		_E2BF obj2 = base.Item as _E2BF;
		_E28D obj3 = base.Item as _E28D;
		_E263 obj4 = base.Item as _E263;
		bool examined = base.Examined;
		string text = ((!examined) ? _E914._E000(45950) : base.Item.ShortName._E000());
		Caption.text = _E914._E000(45922) + text + _E914._E000(45905);
		ItemValue.text = string.Empty;
		if (base.Item.UnlimitedCount)
		{
			SetItemValue(EItemValueFormat.OneValue, display: true, GetStackColor(base.Item), _E914._E000(45912)._E000());
		}
		else if (base.Item.StackObjectsCount != 1)
		{
			SetItemValue(EItemValueFormat.OneValue, display: true, GetStackColor(base.Item), base.Item.StackObjectsCount);
		}
		_lockedIcon.gameObject.SetActive(base.Item is _E2B2 && ((_E2B2)base.Item).Locked);
		if (ItemViewFactory._E010(base.Item) && !IsBeingExamined)
		{
			_secureIcon.gameObject.SetActive(value: true);
			_lockedIcon.gameObject.SetActive(value: false);
		}
		else
		{
			_secureIcon.gameObject.SetActive(value: false);
		}
		if (weapon != null)
		{
			_E2B6 obj5 = weapon._E007();
			string text2 = null;
			if (!examined)
			{
				text2 = _E914._E000(38831);
			}
			else
			{
				Slot slot = weapon.Chambers.FirstOrDefault();
				if (slot != null)
				{
					_E24F obj6 = slot.Filters.FirstOrDefault();
					if (obj6 != null)
					{
						string text3 = obj6.AcceptableNodes.FirstOrDefault();
						if (text3 != null)
						{
							_E184 itemTemplates = _E049<_E25D>.Instance.ItemTemplates;
							text2 = itemTemplates[text3].ShortNameLocalizationKey._E000();
						}
					}
				}
			}
			ItemInscription.text = text2;
			ItemInscription.gameObject.SetActive(text2 != null);
			if (obj5 != null)
			{
				float num = (float)obj5.Count / (float)obj5.MaxCount;
				SetItemValue(EItemValueFormat.Other, examined, (!(num < 0.15f)) ? _E914._E000(45942) : _E914._E000(51663), obj5.Count, obj5.MaxCount);
			}
			else
			{
				SetItemValue(EItemValueFormat.TwoValues, examined, _E914._E000(51663), 0, 0);
			}
		}
		else if (obj != null)
		{
			SetItemValue(EItemValueFormat.TwoValues, examined, _E914._E000(45942), obj.Count, obj.MaxCount);
		}
		else if (ammoBox != null)
		{
			SetItemValue(EItemValueFormat.TwoValues, examined, _E914._E000(45942), ammoBox.Count, ammoBox.MaxCount);
		}
		else if (obj2 != null && obj2.MaxHpResource > 0f)
		{
			SetItemValue(EItemValueFormat.TwoValues, examined, _E914._E000(45890), Mathf.RoundToInt(obj2.hpResource), Mathf.RoundToInt(obj2.MaxHpResource));
		}
		else if (obj3 != null && obj3.MaxResource > 0)
		{
			SetItemValue(EItemValueFormat.TwoValues, examined, _E914._E000(45890), obj3.hpPercent, obj3.MaxResource);
		}
		else if (obj4 != null)
		{
			SetItemValue(EItemValueFormat.TwoValues, examined, (!(obj4.Durability <= 0f)) ? _E914._E000(45874) : _E914._E000(45898), Math.Round(obj4.Durability, 1), Math.Round(obj4.MaxDurability, 1));
		}
		bool flag = base.Item is _E284 && ((_E284)base.Item).GetMissingVitalParts.Any();
		if (!examined)
		{
			_mainImage.color = new Color(0f, 0f, 0f, 0.75f);
			_backgroundColor = new Color32(0, 0, 0, 100);
		}
		else if (flag)
		{
			_mainImage.color = Color.red;
			_backgroundColor = new Color32(83, 0, 0, 63);
		}
		else
		{
			_mainImage.color = Color.white;
			_backgroundColor = _originalBackgroundColor;
		}
		_notExaminedBackground.gameObject.SetActive(!examined);
		_colorPanel.color = _backgroundColor;
		_animator.SetBool(_E914._E000(45882), examined);
	}

	protected void SetItemValue(EItemValueFormat format, bool display, string color, object arg1, object arg2 = null)
	{
		if (!display)
		{
			arg1 = _E914._E000(38831);
			arg2 = _E914._E000(38831);
		}
		switch (format)
		{
		case EItemValueFormat.OneValue:
			ItemValue.text = string.Format(_E914._E000(45857), arg1, color);
			break;
		case EItemValueFormat.TwoValues:
			ItemValue.text = string.Format(_E914._E000(45848), arg1, arg2, color);
			break;
		case EItemValueFormat.Other:
			ItemValue.text = string.Format(ValueFormat, arg1, arg2, color);
			break;
		}
	}

	protected override void UpdateInfoVisibility(bool isVisible)
	{
		base.UpdateInfoVisibility(isVisible);
		_infoPanel.gameObject.SetActive(isVisible);
	}

	public override bool _E2C9()
	{
		return true;
	}

	public void _E00A(EBoundItem _E000)
	{
		_bindPanel._E000(_E000);
	}

	public void _E00B()
	{
		_bindPanel._E001();
	}

	public override void _E2CA()
	{
		if (FilterPanel != null)
		{
			FilterPanel._E000 -= _E001;
			FilterPanel._E002(this);
		}
		if (InventoryOwner != null)
		{
			InventoryOwner._E006 -= _E007;
			InventoryOwner._E007 -= _E006;
		}
		ItemOwner._E008 -= _E005;
		ItemOwner._E009 -= _E003;
		ItemOwner._E00A -= _E002;
		ItemOwner._E00B -= _E008;
		ItemOwner._E00C -= _E009;
		if (Tooltip != null)
		{
			if (Tooltip.isActiveAndEnabled)
			{
				Tooltip.Close();
			}
		}
		else
		{
			Debug.LogWarning(_E914._E000(45752) + base.name + _E914._E000(45732));
		}
		base._E2CA();
	}

	[CompilerGenerated]
	private bool _E00C(Type _E000)
	{
		return base.Item.GetType().IsSubclassOf(_E000);
	}

	[CompilerGenerated]
	private bool _E00D(Type _E000)
	{
		return base.Item.GetType() == _E000;
	}
}
