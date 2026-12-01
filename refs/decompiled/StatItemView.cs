using EFT;
using UnityEngine;
using UnityEngine.UI;

public class StatItemView : UIElement
{
	[SerializeField]
	private Text _caption;

	[SerializeField]
	private Text _value;

	public void _E000(Profile._E514._E515 _E000)
	{
		base._E000();
		_caption.text = _E000.Caption;
		_value.text = string.Concat(_E000.Value, _E001(_E000.Type));
	}

	private static string _E001(Profile._E514.StatType _E000)
	{
		if (_E000 == Profile._E514.StatType.Litres)
		{
			return _E914._E000(88897);
		}
		return string.Empty;
	}
}
