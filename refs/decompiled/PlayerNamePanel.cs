using EFT.UGUI;
using UnityEngine;
using UnityEngine.UI;

public class PlayerNamePanel : MonoBehaviour
{
	[SerializeField]
	private Text _name;

	[SerializeField]
	private Text _description;

	[SerializeField]
	private Image _icon;

	public void _E000(string _E000, MatchMakerSideSelectionScreen.ESideType? _E001 = null)
	{
		bool flag = false;
		if (_E001.HasValue)
		{
			flag = _E001 == MatchMakerSideSelectionScreen.ESideType.Savage;
		}
		_description.text = ((!flag) ? _E914._E000(84377)._E000() : string.Empty);
		bool flag2 = !_E5BD.True;
		_icon.gameObject.SetActive(flag2);
		_name.text = ((!flag) ? string.Format(_E914._E000(85455), _E000, (!flag2) ? _E914._E000(85416) : _E914._E000(85415)) : _E914._E000(85446)._E000());
	}
}
