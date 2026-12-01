using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;

public class CompactCharacteristicDropdownPanel : CompactCharacteristicPanel
{
	[SerializeField]
	private GameObject _dropdownImage;

	[SerializeField]
	private SimpleTooltip _tooltip;

	private new string m__E000;

	private void Awake()
	{
		HoverTrigger hoverTrigger = _dropdownImage.AddComponent<HoverTrigger>();
		hoverTrigger._E000 += delegate(PointerEventData _E000)
		{
			_tooltip._E000(this.m__E000, _E000.position, 0f);
		};
		hoverTrigger._E001 += delegate
		{
			_tooltip.Close();
		};
	}

	private void OnDisable()
	{
		if (_tooltip.isActiveAndEnabled)
		{
			_tooltip.Close();
		}
	}

	public override void _E2CC()
	{
		if (!(ValueText == null))
		{
			ValueText.gameObject.SetActive(value: false);
			this.m__E000 = string.Empty;
			this.m__E000 += ((!Examined) ? _E914._E000(45950) : ItemQuality.StringValue());
		}
	}

	[CompilerGenerated]
	private void _E000(PointerEventData _E000)
	{
		_tooltip._E000(this.m__E000, _E000.position, 0f);
	}

	[CompilerGenerated]
	private void _E001(PointerEventData _E000)
	{
		_tooltip.Close();
	}
}
