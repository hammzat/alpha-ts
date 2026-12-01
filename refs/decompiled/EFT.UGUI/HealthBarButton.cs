using EFT.InventoryLogic;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UGUI;

public sealed class HealthBarButton : MonoBehaviour, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IDropHandler
{
	private EBodyPart m__E000;

	private _E494 m__E001;

	public void _E000(_E494 _E000, EBodyPart _E001)
	{
		this.m__E000 = _E001;
		this.m__E001 = _E000;
		base.gameObject.SetActive(value: true);
	}

	public void _E001()
	{
		base.gameObject.SetActive(value: false);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		ItemView itemView = ((!(eventData.pointerDrag == null)) ? eventData.pointerDrag.GetComponent<ItemView>() : null);
		if (!(itemView == null) && this.m__E001._E1C9(this.m__E000, itemView.Item))
		{
			GetComponent<Animator>().SetTrigger(_E914._E000(48854));
		}
	}

	public void OnDrop(PointerEventData eventData)
	{
		ItemView component = eventData.pointerDrag.GetComponent<ItemView>();
		if (component == null)
		{
			return;
		}
		component.IsBeingDragged.Value = false;
		if (component.DraggedItemView != null)
		{
			component.DraggedItemView._E002();
			Object.DestroyImmediate(component.DraggedItemView.gameObject);
		}
		Item item = component.Item;
		if (this.m__E001._E1C9(this.m__E000, item))
		{
			if (item is _E28D obj)
			{
				this.m__E001._E1C8(obj, (float)obj.hpPercent / (float)obj.MaxResource);
			}
			else
			{
				this.m__E001._E1C7((_E2BF)item, this.m__E000);
			}
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		GetComponent<Animator>().SetTrigger(_E914._E000(48834));
	}
}
