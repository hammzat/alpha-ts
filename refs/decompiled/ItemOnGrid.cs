using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.UI;

public class ItemOnGrid : UIElement
{
	[CompilerGenerated]
	private sealed class _E813
	{
		internal _E757 _E000;

		internal ItemOnGrid _E001;

		internal void _E000(bool _E000)
		{
			_E001.Icon.gameObject.SetActive(this._E000.Sprite != null);
			_E001.Icon.sprite = this._E000.Sprite;
			_E001.Icon.SetNativeSize();
		}
	}

	[SerializeField]
	protected Image Icon;

	public void _E000(Item _E000, bool _E001 = true)
	{
		base._E000();
		_E430 obj = ItemViewFactory._E002(_E000?.Width ?? 1, _E000?.Height ?? 1);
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
		_E757 obj2 = ((_E000 == null) ? null : ItemViewFactory._E003(_E000));
		if (obj2 != null)
		{
			UI._E003(obj2.Changed, delegate
			{
				Icon.gameObject.SetActive(obj2.Sprite != null);
				Icon.sprite = obj2.Sprite;
				Icon.SetNativeSize();
			});
		}
		else
		{
			Icon.gameObject.SetActive(value: false);
		}
	}
}
