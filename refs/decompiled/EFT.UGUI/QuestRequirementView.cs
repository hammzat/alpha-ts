using EFT.Quests;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class QuestRequirementView : MonoBehaviour
{
	[SerializeField]
	private Image _icon;

	[SerializeField]
	private Text _text;

	[SerializeField]
	private Image _checkMark;

	[SerializeField]
	private SpriteMap _icons;

	[SerializeField]
	private ColorMap _colors;

	public void _E000(Condition _E000)
	{
		bool flag = _E000.Test();
		_text.color = ((!flag) ? _colors[_E914._E000(88018)] : _colors[_E914._E000(88043)]);
		_checkMark.gameObject.SetActive(flag);
		_text.text = _E000.value.ToString();
		_icon.sprite = _icons[_E000.GetType().Name];
		if (_icon.sprite == null)
		{
			Debug.LogError(_E914._E000(88025) + _E000.GetType());
		}
	}
}
