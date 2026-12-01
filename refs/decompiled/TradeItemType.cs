using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TradeItemType : UIElement, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField]
	private Image _icon;

	[SerializeField]
	private SimpleTooltip _tooltip;

	private new readonly Color m__E000 = new Color(0.51f, 0.04f, 0.031f);

	private new EItemType _E001;

	public void _E000(EItemType _E000)
	{
		base._E000();
		_E001 = _E000;
		_icon.sprite = EFTHardSettings.Instance.StaticIcons._E000(_E000);
		_icon.SetNativeSize();
		_icon.color = ((!_E5BD.True) ? this.m__E000 : Color.white);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_tooltip._E000(_E001.ToString()._E000(), eventData.position, 0f);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_tooltip.Close();
	}

	public override void Close()
	{
		base.Close();
		if (_tooltip.isActiveAndEnabled)
		{
			_tooltip.Close();
		}
	}
}
