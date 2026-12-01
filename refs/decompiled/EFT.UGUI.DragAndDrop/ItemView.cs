using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UGUI.DragAndDrop;

public abstract class ItemView : AssetPoolObject, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler, IDragHandler, IBeginDragHandler, IEndDragHandler
{
	protected const int BackgroundAlpha = 77;

	[SerializeField]
	protected Image _mainImage;

	[SerializeField]
	protected Image _colorPanel;

	[SerializeField]
	protected Image _border;

	[SerializeField]
	protected Animator _animator;

	[SerializeField]
	protected GameObject _drainLoader;

	[SerializeField]
	protected GameObject _examineLoader;

	[SerializeField]
	protected GameObject _iconLoader;

	[SerializeField]
	protected CanvasGroup _canvasGroup;

	[SerializeField]
	protected Text ExamineProgressLabel;

	[SerializeField]
	protected Slider ExamineProgressSlider;

	[SerializeField]
	protected float _mainImageAlpha;

	private new float m__E000;

	private new bool m__E001;

	public _E5A2<bool> IsBeingDragged = new _E5A2<bool>();

	public _E5A2<bool> IsBeingRemoved = new _E5A2<bool>();

	public _E5A2<bool> IsBeingAdded = new _E5A2<bool>();

	public _E5A2<bool> IsBeingDrained = new _E5A2<bool>();

	public _E5A2<bool> IsFilteredOut = new _E5A2<bool>();

	public _E5A2<bool> IsBeingSearched = new _E5A2<bool>();

	public _E5A2<bool> IsBeingExamined = new _E5A2<bool>();

	protected _E59E<bool> Blinking;

	protected _E59E<bool> InfoVisibility;

	protected _E59E<bool> IsTransparent;

	protected _E59E<bool> IsInteractive;

	protected _E7BA InventoryScreen;

	protected bool _mouseClicked;

	protected float _doubleClickTimer;

	protected float _doubleClickDelay = 0.3f;

	protected Color _originalBackgroundColor;

	protected Color _backgroundColor;

	protected _E357 ItemController;

	protected _E355 ItemOwner;

	protected _E356 InventoryOwner;

	public _E780 Container;

	private ItemRotation m__E002;

	protected SimpleTooltip Tooltip;

	private new Color32 m__E003;

	private readonly List<Action> m__E004 = new List<Action>();

	protected _E757 ItemIcon;

	protected Vector2? _iconScale;

	[CompilerGenerated]
	private Item m__E005;

	[CompilerGenerated]
	private DraggedItemView m__E006;

	[CompilerGenerated]
	private DateTime m__E007;

	[CompilerGenerated]
	private DateTime m__E008;

	[CompilerGenerated]
	private static Func<bool, bool, bool> m__E009;

	[CompilerGenerated]
	private static Func<bool, bool, bool, bool> m__E00A;

	[CompilerGenerated]
	private static Func<bool, bool> m__E00B;

	[CompilerGenerated]
	private static _E8E5<bool, bool, bool, bool, bool, bool, bool> m__E00C;

	[CompilerGenerated]
	private static _E8D5 m__E00D;

	public bool Examined => ItemController == null || ItemController._E0D6(Item);

	public Item Item
	{
		[CompilerGenerated]
		get
		{
			return this.m__E005;
		}
		[CompilerGenerated]
		protected set
		{
			this.m__E005 = value;
		}
	}

	public ItemRotation ItemRotation
	{
		get
		{
			return this.m__E002;
		}
		protected set
		{
			this.m__E002 = value;
			_mainImage.transform.rotation = ((value != ItemRotation.Horizontal) ? ItemViewFactory.VerticalRotation : ItemViewFactory.HorizontalRotation);
			RectTransform.sizeDelta = ItemViewFactory._E002(RotatedWidth, RotatedHeight);
		}
	}

	public int RotatedWidth => (ItemRotation != ItemRotation.Horizontal) ? Item.Height : Item.Width;

	public int RotatedHeight => (ItemRotation != ItemRotation.Horizontal) ? Item.Width : Item.Height;

	protected RectTransform RectTransform => (RectTransform)base.transform;

	public DraggedItemView DraggedItemView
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

	public Vector2? IconScale
	{
		get
		{
			return _iconScale;
		}
		set
		{
			_iconScale = value;
			_E2CB();
		}
	}

	public DateTime ExaminedEndTime
	{
		[CompilerGenerated]
		get
		{
			return this.m__E007;
		}
		[CompilerGenerated]
		set
		{
			this.m__E007 = value;
		}
	}

	public DateTime ExaminedStartTime
	{
		[CompilerGenerated]
		get
		{
			return this.m__E008;
		}
		[CompilerGenerated]
		set
		{
			this.m__E008 = value;
		}
	}

	protected void InitBinding()
	{
		InfoVisibility = new _E5A5<bool, bool, bool>(IsBeingDragged, IsBeingRemoved, (bool _E000, bool _E001) => !_E000 && !_E001);
		Blinking = new _E5A6<bool, bool, bool, bool>(IsBeingAdded, IsBeingRemoved, IsBeingExamined, (bool _E000, bool _E001, bool _E002) => _E000 || _E001 || _E002);
		InitTransparentBinding();
		InitInteractiveBinding();
	}

	protected virtual void InitTransparentBinding()
	{
		IsTransparent = new _E5A4<bool, bool>(IsFilteredOut, (bool _E000) => _E000);
	}

	protected virtual void InitInteractiveBinding()
	{
		IsInteractive = new _E5A9<bool, bool, bool, bool, bool, bool, bool>(IsFilteredOut, IsBeingDragged, IsBeingAdded, IsBeingDrained, IsBeingRemoved, IsBeingSearched, (bool _E000, bool _E001, bool _E002, bool _E003, bool _E004, bool _E005) => !_E000 && !_E001 && !_E002 && !_E003 && !_E004 && !_E005);
	}

	protected void SetBindings(params Action[] actions)
	{
		this.m__E004.AddRange(actions);
	}

	protected void ReleaseBindings()
	{
		foreach (Action item in this.m__E004)
		{
			item();
		}
		this.m__E004.Clear();
	}

	protected ItemView NewItemView(Item item, ItemRotation rotation, _E357 itemController, _E355 itemOwner, _E356 inventoryOwner, _E7BA inventoryScreen)
	{
		ItemOwner = itemOwner;
		ItemController = itemController;
		InventoryOwner = inventoryOwner;
		InventoryScreen = inventoryScreen;
		Item = item;
		ItemRotation = rotation;
		IsBeingExamined.Value = false;
		IsBeingSearched.Value = false;
		IsBeingDragged.Value = false;
		IsBeingDrained.Value = false;
		IsFilteredOut.Value = false;
		IsBeingRemoved.Value = false;
		IsBeingAdded.Value = false;
		this.m__E001 = false;
		IconScale = null;
		InitBinding();
		SetBindings(IsBeingDragged._E239(delegate(bool _E000)
		{
			_animator.SetBool(_E914._E000(46075), _E000);
		}), IsBeingDrained._E239(delegate(bool _E000)
		{
			_drainLoader.SetActive(_E000);
		}), IsBeingSearched._E239(delegate(bool _E000)
		{
			_animator.SetBool(_E914._E000(46051), _E000);
		}), IsBeingExamined._E239(OnBeingExaminedChanged), InfoVisibility._E239(UpdateInfoVisibility), IsTransparent._E239(delegate(bool _E000)
		{
			_canvasGroup.alpha = ((!_E000) ? 1f : 0.25f);
		}), IsInteractive._E239(delegate(bool _E000)
		{
			_canvasGroup.blocksRaycasts = _E000;
		}), Blinking._E239(delegate(bool _E000)
		{
			_animator.SetBool(_E914._E000(46058), _E000);
		}));
		return this;
	}

	protected virtual void OnBeingExaminedChanged(bool isBeingExamined)
	{
		ExamineProgressLabel.gameObject.SetActive(isBeingExamined);
		ExamineProgressSlider.gameObject.SetActive(isBeingExamined);
		_examineLoader.SetActive(isBeingExamined);
		_animator.SetBool(_E914._E000(45882), Examined);
	}

	protected virtual void UpdateInfoVisibility(bool isVisible)
	{
		if (_border != null)
		{
			_border.gameObject.SetActive(isVisible);
		}
		_colorPanel.gameObject.SetActive(isVisible);
	}

	protected void Init()
	{
		SetStaticInfo(Item);
		_E2C8();
	}

	protected virtual void SetStaticInfo(Item item)
	{
		if (ItemIcon != null)
		{
			ItemIcon.Changed._E003(OnIconChanged);
		}
		ItemIcon = ItemViewFactory._E003(item);
		ItemIcon.Changed._E002(OnIconChanged);
		_backgroundColor = item.BackgroundColor._E000();
		_backgroundColor.a = 0.3019608f;
		_colorPanel.color = _backgroundColor;
		_originalBackgroundColor = _backgroundColor;
		ExamineProgressSlider.maxValue = 1f;
	}

	protected void OnIconChanged(bool islive)
	{
		_iconLoader.SetActive(ItemIcon.Sprite == null);
		_mainImage.gameObject.SetActive(ItemIcon.Sprite != null);
		_mainImage.sprite = ItemIcon.Sprite;
		_mainImage.SetNativeSize();
		_E2CB();
	}

	public virtual void _E2C8()
	{
	}

	protected void UpdateExaminedStatus()
	{
		float num = (float)((DateTime.Now - ExaminedStartTime).TotalSeconds / (ExaminedEndTime - ExaminedStartTime).TotalSeconds);
		int num2 = Mathf.Clamp((int)(Item.ExamineTime * 10f * num / (Item.ExamineTime * 10f) * 100f), 0, 100);
		ExamineProgressLabel.text = num2.ToString();
		ExamineProgressSlider.value = num;
	}

	public virtual void OnBeginDrag(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left && Container._E2BF(this))
		{
			_E049<GUISounds>.Instance._E001(Item.ItemSound, EInventorySoundType.pickup);
			IsBeingDragged.Value = true;
			DraggedItemView = DraggedItemView._E000(this, Container._E2BB(Item), (!Examined) ? new Color(0f, 0f, 0f, 0.85f) : Color.white);
			DraggedItemView.transform.position = base.transform.position;
			((RectTransform)DraggedItemView.transform).pivot = RectTransform.pivot;
			Container._E2C4(this);
		}
	}

	public virtual void OnDrag(PointerEventData eventData)
	{
		if (eventData.button != PointerEventData.InputButton.Left || !Container._E2BF(this))
		{
			return;
		}
		DraggedItemView._E005(eventData);
		if (_E2C9())
		{
			ItemView itemView = ((!(eventData.pointerEnter == null)) ? eventData.pointerEnter.GetComponentInParent<ItemView>() : null);
			_E780 obj2;
			if (eventData.pointerEnter == null)
			{
				_E780 obj = null;
				obj2 = obj;
			}
			else
			{
				obj2 = eventData.pointerEnter.GetComponentInParent<_E780>();
			}
			_E780 obj3 = obj2;
			obj3?._E2C2(DraggedItemView, itemView);
			if (DraggedItemView.CurrentContainerUnderCursor != null && obj3 != DraggedItemView.CurrentContainerUnderCursor)
			{
				DraggedItemView.CurrentContainerUnderCursor._E2C3();
			}
			DraggedItemView.CurrentContainerUnderCursor = obj3;
			DraggedItemView.CurrentTargetItemView = itemView;
		}
	}

	public virtual void OnEndDrag(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left && Container._E2BF(this))
		{
			_E000(eventData);
			if (DraggedItemView.CurrentContainerUnderCursor != null)
			{
				DraggedItemView.CurrentContainerUnderCursor._E2C3();
			}
			if (DraggedItemView != null)
			{
				DraggedItemView._E002();
				UnityEngine.Object.DestroyImmediate(DraggedItemView.gameObject);
			}
		}
	}

	private void _E000(PointerEventData _E000)
	{
		ItemView itemView = ((!(_E000.pointerEnter == null)) ? _E000.pointerEnter.GetComponentInParent<ItemView>() : null);
		_E780 obj2;
		if (_E000.pointerEnter == null)
		{
			_E780 obj = null;
			obj2 = obj;
		}
		else
		{
			obj2 = _E000.pointerEnter.GetComponentInParent<_E780>();
		}
		_E780 obj3 = obj2;
		if (obj3 != null)
		{
			obj3._E2C3();
			if (obj3._E2C1(DraggedItemView, itemView))
			{
				if (Container is SlotView)
				{
					obj3._E2BC(Container, DraggedItemView, itemView, _E001);
				}
				else if (Container is GridView)
				{
					obj3._E2BD(Container, DraggedItemView, itemView, _E001);
				}
				else if (Container is QuickSlotView)
				{
					obj3._E2BE(Container, DraggedItemView, itemView);
				}
				return;
			}
		}
		if (Container is QuickSlotView)
		{
			Container._E2C0(DraggedItemView);
		}
		else
		{
			Container._E2C5(DraggedItemView.OriginalItemView);
		}
	}

	private void _E001(string _E000)
	{
		if (string.IsNullOrEmpty(_E000) && !ItemController.Inventory._E008(_E326.BindAvailableSlots, Item))
		{
			ItemController._E0D0(Item);
		}
	}

	protected virtual void Update()
	{
		if ((bool)IsBeingDrained)
		{
			_E2C8();
		}
		if ((bool)IsBeingExamined)
		{
			UpdateExaminedStatus();
		}
		if (_mouseClicked)
		{
			_doubleClickTimer += Time.deltaTime;
		}
		if (_doubleClickTimer >= _doubleClickDelay)
		{
			_doubleClickTimer = 0f;
			_mouseClicked = false;
		}
		if (InventoryScreen != null && this.m__E001 && Input.GetKeyDown(KeyCode.Delete))
		{
			InventoryScreen._E2CF(delegate
			{
				ItemController._E104(Item, delegate
				{
				});
			}, (!ItemController._E0D6(Item)) ? _E914._E000(42007)._E000() : Item.ShortName);
		}
		if (Math.Abs(this.m__E000 - _mainImageAlpha) > 0.01f)
		{
			this.m__E000 = _mainImageAlpha;
			Color color = _mainImage.color;
			color.a = _mainImageAlpha;
			_mainImage.color = color;
		}
	}

	public virtual void OnPointerEnter(PointerEventData eventData)
	{
		this.m__E001 = true;
		_colorPanel.color = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, 77);
	}

	public virtual void OnPointerExit(PointerEventData eventData)
	{
		this.m__E001 = false;
		_colorPanel.color = _backgroundColor;
	}

	public void _E002(_E336 _E000)
	{
		ExaminedStartTime = DateTime.Now;
		ExaminedEndTime = ExaminedStartTime.AddSeconds(_E000.ExamineTime);
		IsBeingExamined.Value = _E000.Status == CommandStatus.Begin;
	}

	public virtual void OnPointerClick(PointerEventData eventData)
	{
		if (InventoryScreen == null)
		{
			return;
		}
		bool flag = Input.GetKey(KeyCode.LeftControl) || Input.GetKey(KeyCode.RightControl);
		if (eventData.button == PointerEventData.InputButton.Right)
		{
			InventoryScreen._E2CE(this, eventData.pressPosition);
		}
		if (!flag && _mouseClicked && _doubleClickTimer < _doubleClickDelay)
		{
			InventoryScreen._E2CD(this);
		}
		if (eventData.button == PointerEventData.InputButton.Left && !_mouseClicked)
		{
			_mouseClicked = true;
		}
		if (eventData.button == PointerEventData.InputButton.Left && flag && ItemController._E0D1(Item))
		{
			if (Tooltip != null)
			{
				Tooltip.Close();
			}
			_E049<GUISounds>.Instance._E001(Item.ItemSound, EInventorySoundType.pickup);
		}
	}

	public virtual void _E2CB()
	{
		if (_mainImage.gameObject.activeSelf)
		{
			if (_iconScale.HasValue)
			{
				float num = _iconScale.Value.x / _mainImage.rectTransform.sizeDelta.x;
				float num2 = _iconScale.Value.y / _mainImage.rectTransform.sizeDelta.y;
				float num3 = ((!(num > 1f) || !(num2 > 1f)) ? Mathf.Min(num, num2) : 1f);
				_mainImage.rectTransform.localScale = new Vector3(num3, num3, 1f);
			}
			else
			{
				_mainImage.rectTransform.localScale = Vector3.one;
			}
		}
	}

	public abstract bool _E2C9();

	public virtual void _E2CA()
	{
		ReleaseBindings();
		if (DraggedItemView != null)
		{
			DraggedItemView._E002();
			UnityEngine.Object.DestroyImmediate(DraggedItemView.gameObject);
		}
		ReturnToPool();
	}

	[CompilerGenerated]
	private static bool _E003(bool _E000, bool _E001)
	{
		return !_E000 && !_E001;
	}

	[CompilerGenerated]
	private static bool _E004(bool _E000, bool _E001, bool _E002)
	{
		return _E000 || _E001 || _E002;
	}

	[CompilerGenerated]
	private static bool _E005(bool _E000)
	{
		return _E000;
	}

	[CompilerGenerated]
	private static bool _E006(bool _E000, bool _E001, bool _E002, bool _E003, bool _E004, bool _E005)
	{
		return !_E000 && !_E001 && !_E002 && !_E003 && !_E004 && !_E005;
	}

	[CompilerGenerated]
	private void _E007(bool _E000)
	{
		_animator.SetBool(_E914._E000(46075), _E000);
	}

	[CompilerGenerated]
	private void _E008(bool _E000)
	{
		_drainLoader.SetActive(_E000);
	}

	[CompilerGenerated]
	private void _E009(bool _E000)
	{
		_animator.SetBool(_E914._E000(46051), _E000);
	}

	[CompilerGenerated]
	private void _E00A(bool _E000)
	{
		_canvasGroup.alpha = ((!_E000) ? 1f : 0.25f);
	}

	[CompilerGenerated]
	private void _E00B(bool _E000)
	{
		_canvasGroup.blocksRaycasts = _E000;
	}

	[CompilerGenerated]
	private void _E00C(bool _E000)
	{
		_animator.SetBool(_E914._E000(46058), _E000);
	}

	[CompilerGenerated]
	private void _E00D()
	{
		ItemController._E104(Item, delegate
		{
		});
	}

	[CompilerGenerated]
	private static void _E00E(string _E000)
	{
	}
}
