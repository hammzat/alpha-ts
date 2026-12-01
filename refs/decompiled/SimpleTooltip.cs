using UnityEngine;
using UnityEngine.UI;

public class SimpleTooltip : Tooltip
{
	[SerializeField]
	protected Text _text;

	public void _E000(string _E000, Vector2 _E001, float _E002 = 0f, bool _E003 = true)
	{
		Show(_E001, _E002);
		_text.text = _E000;
		_text.color = new Color(_text.color.r, _text.color.g, _text.color.b, (!_E003) ? 0.3f : 1f);
	}
}
