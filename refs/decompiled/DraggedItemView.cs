using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DraggedItemView : MonoBehaviour
{
	[SerializeField]
	private Image _mainImage;

	private _E757 m__E000;

	public _E780 CurrentContainerUnderCursor;

	public ItemView CurrentTargetItemView;

	[CompilerGenerated]
	private ItemRotation m__E001;

	[CompilerGenerated]
	private Item m__E002;

	[CompilerGenerated]
	private ItemView m__E003;

	[CompilerGenerated]
	private _E35E m__E004;

	public ItemRotation ItemRotation
	{
		[CompilerGenerated]
		get
		{
			return this.m__E001;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E001 = value;
		}
	}

	public Item Item
	{
		[CompilerGenerated]
		get
		{
			return this.m__E002;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E002 = value;
		}
	}

	public ItemView OriginalItemView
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

	public _E35E LocationInOwner
	{
		[CompilerGenerated]
		get
		{
			return this.m__E004;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E004 = value;
		}
	}

	public int RotatedWidth => (ItemRotation != ItemRotation.Horizontal) ? Item.Height : Item.Width;

	public int RotatedHeight => (ItemRotation != ItemRotation.Horizontal) ? Item.Width : Item.Height;

	public static DraggedItemView _E000(ItemView _E000, _E35E _E001, Color _E002)
	{
		return ItemViewFactory._E001<DraggedItemView>(_E914._E000(45816))._E001(_E000, _E001, _E002);
	}

	private DraggedItemView _E001(ItemView _E000, _E35E _E001, Color _E002)
	{
		base.transform.SetParent(GameObject.Find(_E914._E000(45796)).transform);
		LocationInOwner = _E001;
		OriginalItemView = _E000;
		Item = _E000.Item;
		ItemRotation = _E000.ItemRotation;
		this.m__E000 = ItemViewFactory._E003(_E000.Item);
		this.m__E000.Changed._E002(_E003);
		RectTransform rectTransform = (RectTransform)base.transform;
		rectTransform.anchorMin = new Vector2(0f, 0f);
		rectTransform.anchorMax = new Vector2(0f, 0f);
		_E004(_E000.ItemRotation);
		_mainImage.color = _E002;
		return this;
	}

	public void _E002()
	{
		this.m__E000.Changed._E003(_E003);
	}

	private void _E003(bool _E000)
	{
		_mainImage.gameObject.SetActive(this.m__E000.Sprite != null);
		_mainImage.sprite = this.m__E000.Sprite;
		_mainImage.SetNativeSize();
	}

	private void _E004(ItemRotation _E000)
	{
		ItemRotation = _E000;
		Quaternion rotation = ((_E000 != ItemRotation.Horizontal) ? ItemViewFactory.VerticalRotation : ItemViewFactory.HorizontalRotation);
		_mainImage.transform.rotation = rotation;
		((RectTransform)base.transform).sizeDelta = ItemViewFactory._E002(RotatedWidth, RotatedHeight);
	}

	public void _E005(PointerEventData _E000)
	{
		base.transform.localPosition = base.transform.localPosition + (Vector3)_E000.delta;
	}

	public void Update()
	{
		if (Input.GetKeyDown(KeyCode.R))
		{
			RectTransform rectTransform = (RectTransform)base.transform;
			Vector2 vector = (Vector2)Input.mousePosition - rectTransform.anchoredPosition;
			int num = (int)vector.x / 63;
			int num2 = (int)vector.y / 63;
			rectTransform.anchoredPosition += ((ItemRotation != ItemRotation.Horizontal) ? new Vector2((num - (RotatedHeight - num2 - 1)) * 63, (num2 - num) * 63) : new Vector2((num - num2) * 63, (num2 - (RotatedWidth - num - 1)) * 63));
			_E004((ItemRotation == ItemRotation.Horizontal) ? ItemRotation.Vertical : ItemRotation.Horizontal);
			if (CurrentContainerUnderCursor != null)
			{
				CurrentContainerUnderCursor._E2C2(this, CurrentTargetItemView);
			}
		}
		if ((Input.GetKeyUp(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyUp(KeyCode.RightControl) || Input.GetKeyDown(KeyCode.RightControl)) && CurrentContainerUnderCursor != null)
		{
			CurrentContainerUnderCursor._E2C2(this, CurrentTargetItemView);
		}
	}
}
