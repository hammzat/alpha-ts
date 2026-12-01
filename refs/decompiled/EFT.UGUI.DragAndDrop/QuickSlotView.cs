using System;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI.DragAndDrop;

public abstract class QuickSlotView : MonoBehaviour, _E780
{
	[SerializeField]
	protected Image InstallPlace;

	[SerializeField]
	protected Text _hotKey;

	[SerializeField]
	protected Text _caption;

	[SerializeField]
	protected Image _border;

	[SerializeField]
	protected Image _background;

	protected _E357 ItemController;

	protected _E356 InventoryOwner;

	protected _E7BA InventoryScreen;

	protected ItemView ItemView;

	protected void SetItemView(ItemView itemView)
	{
		ItemView = itemView;
		itemView.Container = this;
		itemView.transform.SetParent(InstallPlace.transform);
		itemView.transform.localPosition = Vector3.zero;
		itemView.transform.localScale = Vector3.one;
		itemView.GetComponent<RectTransform>().sizeDelta = Vector2.zero;
		itemView.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
		itemView.IconScale = ((RectTransform)base.transform).sizeDelta;
	}

	public virtual void _E2BA()
	{
		base.gameObject.SetActive(value: false);
		if (ItemView != null)
		{
			RemoveItemView();
		}
	}

	protected void RemoveItemView()
	{
		ItemView._E2CA();
		ItemView = null;
		_caption.text = string.Empty;
	}

	protected void ShowInfoPanel(Item item)
	{
		_caption.gameObject.SetActive(item != null);
		if (item != null)
		{
			_caption.text = item.ShortName._E000();
		}
	}

	public void _E2C2(DraggedItemView _E000, ItemView _E001)
	{
		Color color = ((!_E2C1(_E000, _E001)) ? Color.red : new Color(0f, 0.4f, 0f));
		_border.color = color;
	}

	public void _E2C3()
	{
		_border.color = Color.white;
	}

	public void _E000(bool _E000)
	{
		if (!(_background == null))
		{
			_background.color = ((!_E000) ? new Color(0f, 0f, 0f, 0.6f) : Color.white);
			_caption.color = ((!_E000) ? Color.white : Color.black);
			_caption.fontStyle = FontStyle.Normal;
		}
	}

	public void _E2C4(ItemView _E000)
	{
	}

	public void _E2C5(ItemView _E000)
	{
		throw new NotImplementedException();
	}

	public virtual void _E2BC(_E780 _E000, DraggedItemView _E001, ItemView _E002, _E8D5 _E003)
	{
	}

	public virtual void _E2BD(_E780 _E000, DraggedItemView _E001, ItemView _E002, _E8D5 _E003)
	{
	}

	public virtual void _E2BE(_E780 _E000, DraggedItemView _E001, ItemView _E002)
	{
	}

	public abstract bool _E2BF(ItemView _E000);

	public virtual void _E2C0(DraggedItemView _E000)
	{
	}

	public abstract bool _E2C1(DraggedItemView _E000, ItemView _E001);

	public abstract _E35E _E2BB(Item _E000);
}
