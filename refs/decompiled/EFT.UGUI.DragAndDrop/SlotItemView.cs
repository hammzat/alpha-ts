using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UGUI.DragAndDrop;

public class SlotItemView : GridItemView
{
	[CompilerGenerated]
	private sealed class _E78D
	{
		internal _E51A _E000;

		internal Weapon _E001;
	}

	[CompilerGenerated]
	private sealed class _E78E
	{
		internal bool _E000;

		internal _E78D _E001;

		internal float _E000()
		{
			return this._E000 ? ((int)(_E001._E000.Mastering[_E001._E001.TemplateId].LevelProgress * 100f)) : 0;
		}
	}

	[SerializeField]
	private Slider _masteringSlider;

	[SerializeField]
	private Image _masteringIcon;

	[SerializeField]
	private DurabilitySlider _durabilitySlider;

	[SerializeField]
	private Text _masteringLabel;

	private new readonly float m__E000 = 10f;

	private new _E353 m__E001;

	[CompilerGenerated]
	private new static Predicate<_E353> m__E002;

	protected override string ValueFormat => _E914._E000(46023);

	protected override void OnBeingExaminedChanged(bool isBeingExamined)
	{
		base.OnBeingExaminedChanged(isBeingExamined);
		bool active = base.Item is Weapon && !isBeingExamined;
		_masteringSlider.gameObject.SetActive(active);
		_masteringIcon.gameObject.SetActive(active);
		_durabilitySlider.gameObject.SetActive(active);
		_masteringLabel.gameObject.SetActive(active);
	}

	public static SlotItemView _E000(Item _E000, _E357 _E001, _E355 _E002, _E356 _E003, SimpleTooltip _E004, _E7BA _E005, _E51A _E006)
	{
		SlotItemView slotItemView = ItemViewFactory._E000<SlotItemView>(_E914._E000(45973)).NewSlotItemView(_E000, ItemRotation.Horizontal, _E001, _E002, _E003, _E004, _E005, _E006);
		slotItemView.Init();
		return slotItemView;
	}

	protected SlotItemView NewSlotItemView(Item item, ItemRotation rotation, _E357 itemController, _E355 itemOwner, _E356 inventoryOwner, SimpleTooltip tooltip, _E7BA inventoryScreen, _E51A skills)
	{
		NewGridItemView(item, rotation, itemController, itemOwner, inventoryOwner, null, tooltip, inventoryScreen);
		Weapon weapon = item as Weapon;
		if (weapon != null)
		{
			_durabilitySlider._E000((Weapon)item, this.m__E000);
			this.m__E001 = ((Weapon)item).Qualities.Find((_E353 _E000) => _E000.Name == _E914._E000(11280));
			this.m__E001._E000 -= _E001;
			this.m__E001._E000 += _E001;
			if (skills != null)
			{
				bool flag = skills.Mastering.ContainsKey(weapon.TemplateId);
				_E354 obj = new _E354(_E914._E000(45953));
				obj.Name = string.Format(_E914._E000(45967), (!flag) ? 1 : (skills.Mastering[weapon.TemplateId].Level + 1));
				_E354 obj2 = obj;
				obj2.Base = () => flag ? ((int)(skills.Mastering[weapon.TemplateId].LevelProgress * 100f)) : 0;
				_masteringLabel.text = string.Format(_E914._E000(45159), (!flag) ? 1 : (skills.Mastering[weapon.TemplateId].Level + 1));
				_masteringSlider.value = obj2.Base();
			}
		}
		base.RectTransform.anchorMin = new Vector2(0f, 0f);
		base.RectTransform.anchorMax = new Vector2(1f, 1f);
		base.RectTransform.sizeDelta = new Vector2(0f, 0f);
		base.RectTransform.pivot = new Vector2(0f, 0f);
		return this;
	}

	private void _E001()
	{
		_durabilitySlider._E001(this.m__E001.Base());
	}

	public override void OnPointerClick(PointerEventData eventData)
	{
		base.OnPointerClick(eventData);
		((SlotView)Container)._E007();
	}

	[CompilerGenerated]
	private static bool _E002(_E353 _E000)
	{
		return _E000.Name == _E914._E000(11280);
	}
}
