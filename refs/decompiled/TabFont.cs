using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TabFont : Tab
{
	[SerializeField]
	private Text _label;

	[SerializeField]
	private Color _defaultColor;

	[SerializeField]
	private Color _hoverColor;

	[SerializeField]
	private FontStyle _defaultFont;

	[SerializeField]
	private FontStyle _hoverFont;

	public override void OnPointerEnter(PointerEventData eventData)
	{
		_label.fontStyle = _hoverFont;
		_label.color = _hoverColor;
	}

	public override void OnPointerExit(PointerEventData eventData)
	{
		_label.fontStyle = _defaultFont;
		_label.color = _defaultColor;
	}

	internal override void _E2D0(bool _E000)
	{
		Interactable = _E000;
	}
}
