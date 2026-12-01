using UnityEngine.UI;

namespace EFT.UGUI;

public class CustomToggle : Toggle
{
	public Graphic graphicDisabled;

	protected override void Awake()
	{
		onValueChanged.AddListener(_E000);
	}

	private void _E000(bool _E000)
	{
		if (graphicDisabled != null)
		{
			graphicDisabled.enabled = !_E000;
		}
	}
}
