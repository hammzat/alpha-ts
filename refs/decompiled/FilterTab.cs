using UnityEngine;
using UnityEngine.UI;

public class FilterTab : Tab
{
	[SerializeField]
	private Image _filterIcon;

	internal override void _E2D0(bool _E000)
	{
		base._E2D0(_E000);
		_filterIcon._E001((!_E000) ? 0.15f : 1f);
		ButtonFeedback component = GetComponent<ButtonFeedback>();
		component.enabled = _E000;
	}
}
