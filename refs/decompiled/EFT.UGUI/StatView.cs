using EFT.Quests;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class StatView : MonoBehaviour
{
	[SerializeField]
	private Image _icon;

	[SerializeField]
	private Text _value;

	[SerializeField]
	private Text _name;

	[SerializeField]
	private SpriteMap _icons;

	[SerializeField]
	private ColorMap _colors;

	public void _E000(_E559 _E000, _E67E._E690 _E001)
	{
		_icon.sprite = _icons[_E000.type];
		if (_icon.sprite == null)
		{
			Debug.LogError(_E914._E000(87999) + _E000.type);
		}
		if (_E000.value > 0f)
		{
			_value.text = _E914._E000(11168);
		}
		_value.text += _E000.value;
		_value.color = ((!(_E000.value >= 0f)) ? _colors[_E914._E000(88018)] : _colors[_E914._E000(88043)]);
		_name.text = string.Empty;
		if (_E000.type == RewardType.Skill)
		{
			_name.text = _E000.target._E000();
		}
		else if (_E000.type == RewardType.TraderStanding)
		{
			_E6A5 obj = _E001._E000(_E000.target);
			if (obj != null)
			{
				_name.text = obj.Info.Nickname._E000();
			}
			else
			{
				Debug.LogError(_E914._E000(87954) + _E000.target);
			}
		}
		if (_name.text == string.Empty)
		{
			_name.gameObject.SetActive(value: false);
		}
	}
}
