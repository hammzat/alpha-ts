using UnityEngine;
using UnityEngine.UI;

public class LocationInfoPanel : MonoBehaviour
{
	[SerializeField]
	private Text _name;

	[SerializeField]
	private GameObject _lockedPanel;

	[SerializeField]
	private Text _availableOnLevelLabel;

	[SerializeField]
	private GameObject _watchIntro;

	[SerializeField]
	private Image _banner;

	[SerializeField]
	private Text _description;

	[SerializeField]
	private Text _area;

	[SerializeField]
	private Text _playTime;

	[SerializeField]
	private Text _difficulty;

	[SerializeField]
	private Text _players;

	[SerializeField]
	private LocationWarningPanel _warningPanel;

	[SerializeField]
	private Text _warningInfo;

	[SerializeField]
	private GameObject _bottomPanel;

	public void _E000(_E18C._E18D _E000, int _E001)
	{
		base.gameObject.SetActive(value: true);
		_bottomPanel.SetActive(_E000 != null);
		if (_E000 == null)
		{
			_name.text = _E914._E000(85556)._E000();
			_description.text = _E914._E000(85565);
			_lockedPanel.SetActive(value: false);
			_watchIntro.SetActive(value: false);
			return;
		}
		_name.text = (_E000._Id + _E914._E000(1105))._E000();
		bool flag = _E000.Locked || _E001 < _E000.RequiredPlayerLevel;
		_lockedPanel.SetActive(flag);
		_availableOnLevelLabel.text = ((!_E000.Locked) ? string.Format(_E914._E000(85515)._E000(), _E000.RequiredPlayerLevel) : _E914._E000(85531)._E000());
		_watchIntro.SetActive(!flag && !_E5BD.DisabledForNow);
		_description.text = (_E000._Id + _E914._E000(1115))._E000();
		_area.text = _E000.Area + _E914._E000(85756);
		_playTime.text = _E000.AveragePlayTime + _E914._E000(85734);
		_players.text = _E000.MinPlayers + _E914._E000(21704) + _E000.MaxPlayers;
		_warningPanel._E000(_E000.Rules);
		int num = _E000.AveragePlayerLevel - _E001;
		if (num < -5)
		{
			_difficulty.text = _E914._E000(85737);
		}
		else if (num < 0)
		{
			_difficulty.text = _E914._E000(85714);
		}
		else if (num < 5)
		{
			_difficulty.text = _E914._E000(85717);
		}
		else if (num < 10)
		{
			_difficulty.text = _E914._E000(85726);
		}
		else
		{
			_difficulty.text = _E914._E000(85697);
		}
	}
}
