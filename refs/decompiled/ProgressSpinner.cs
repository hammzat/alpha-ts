using UnityEngine;
using UnityEngine.UI;

public class ProgressSpinner : UIElement
{
	[SerializeField]
	private Image _fillImage;

	public new void _E000()
	{
		base._E000();
		_E001(0f);
	}

	public void _E001(float _E000)
	{
		_fillImage.fillAmount = _E000;
	}
}
