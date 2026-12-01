using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class UIDropDown : Dropdown
{
	[SerializeField]
	private Image _openImage;

	[SerializeField]
	private Image _closeImage;

	public override void OnPointerClick(PointerEventData eventData)
	{
		base.OnPointerClick(eventData);
	}

	public override void OnPointerDown(PointerEventData eventData)
	{
		base.OnPointerDown(eventData);
	}
}
