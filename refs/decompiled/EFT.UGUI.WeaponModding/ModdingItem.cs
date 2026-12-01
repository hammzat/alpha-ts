using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UGUI.WeaponModding;

public class ModdingItem : MonoBehaviour, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
	[SerializeField]
	private Text _name;

	[SerializeField]
	private GameObject _infoPanel;

	[SerializeField]
	private Image _modClassIcon;

	[SerializeField]
	private Image _modIcon;

	[SerializeField]
	private Image _itemIcon;

	[SerializeField]
	private Image _background;

	[SerializeField]
	private Sprite _unexaminedSprite;

	[SerializeField]
	private Sprite _defaultSprite;

	[SerializeField]
	private CanvasGroup _canvasGroup;

	private _E757 m__E000;

	private Color m__E001 = Color.white;

	private Action<Item> m__E002;

	[CompilerGenerated]
	private Item m__E003;

	public Item _item
	{
		[CompilerGenerated]
		get
		{
			return this.m__E003;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E003 = value;
		}
	}

	public event Action<Item> _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E002 = (Action<Item>)Delegate.Combine(this.m__E002, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E002 = (Action<Item>)Delegate.Remove(this.m__E002, value);
		}
	}

	public void _E000(Item _E000, bool _E001)
	{
		_item = _E000;
		if (_E000 == null)
		{
			_name.text = _E914._E000(85948);
			_infoPanel.SetActive(value: false);
			return;
		}
		_name.text = ((!_E001) ? _E000.ShortName._E000() : _E914._E000(38831));
		_background.sprite = ((!_E001) ? _defaultSprite : _unexaminedSprite);
		this._E001(!_E001);
		if (_E001)
		{
			_itemIcon.color = Color.black;
		}
		this.m__E000 = ItemViewFactory._E003(_E000);
		this.m__E000.Changed._E002(_E002);
		_modIcon.sprite = ItemViewFactory._E004(_E000);
		_modClassIcon.sprite = ItemViewFactory._E009(_E000);
		_modIcon.gameObject.SetActive(_modIcon.sprite != null);
		_modClassIcon.gameObject.SetActive(_modClassIcon.sprite != null);
		_itemIcon.SetNativeSize();
		_modIcon.SetNativeSize();
		_modClassIcon.SetNativeSize();
		_E003(((RectTransform)base.transform).rect.size);
	}

	private void _E001(bool _E000)
	{
		if (!(_canvasGroup == null))
		{
			_canvasGroup.alpha = ((!_E000) ? 0.8f : 1f);
			_canvasGroup.interactable = _E000;
			_canvasGroup.blocksRaycasts = _E000;
		}
	}

	private void _E002(bool _E000)
	{
		_itemIcon.sprite = this.m__E000.Sprite;
		_itemIcon.gameObject.SetActive(this.m__E000.Sprite != null);
	}

	private void _E003(Vector2 _E000)
	{
		float num = _E000.x / _itemIcon.GetComponent<RectTransform>().sizeDelta.x;
		float num2 = _E000.y / _itemIcon.GetComponent<RectTransform>().sizeDelta.y;
		if (!(num > 1f) || !(num2 > 1f))
		{
			float num3 = Mathf.Min(num, num2);
			_itemIcon.rectTransform.localScale = new Vector3(num3, num3, 1f);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_background.color = Color.gray;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_background.color = this.m__E001;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (this.m__E002 != null)
		{
			this.m__E002(_item);
		}
	}

	public void _E004(Color _E000)
	{
		this.m__E001 = _E000;
		_background.color = _E000;
	}

	public void _E005()
	{
		this.m__E000.Changed._E003(_E002);
	}
}
