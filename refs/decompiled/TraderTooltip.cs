using EFT;
using UnityEngine;
using UnityEngine.UI;

public class TraderTooltip : MonoBehaviour
{
	private const string m__E000 = "#747b7e";

	private const string m__E001 = "#54c1ff";

	private const string _E002 = "#c40000";

	[SerializeField]
	private Text _loyaltyLevel;

	[SerializeField]
	private Text _standing;

	[SerializeField]
	private Text _moneySpent;

	[SerializeField]
	private GameObject _nextLevelContainer;

	[SerializeField]
	private Text _standingRequired;

	[SerializeField]
	private Text _moneySpentRequired;

	[SerializeField]
	private Text _playerLevelRequired;

	[SerializeField]
	private GameObject _standingMet;

	[SerializeField]
	private GameObject _moneySpentMet;

	[SerializeField]
	private GameObject _playerLevelMet;

	public void _E000(_E6B5 _E000, Profile _E001)
	{
		base.gameObject.SetActive(value: true);
		_loyaltyLevel.text = _E914._E000(87046)._E000() + string.Format(_E914._E000(87291), _E000.standing.level, _E914._E000(87101));
		_standing.text = _E914._E000(87250)._E000() + string.Format(_E914._E000(87257), _E000.standing.standing, _E914._E000(87101), _E78B._E005(_E000.standing.standing)._E000());
		_moneySpent.text = _E914._E000(87226)._E000() + string.Format(_E914._E000(87291), _E78B._E000(_E000.standing.sales_sum) + _E914._E000(24357) + _E78B._E003(_E000.currency), _E914._E000(87101));
		bool flag = _E000.standing.next_level != null;
		_nextLevelContainer.SetActive(flag);
		if (flag)
		{
			bool active = _E000.standing.standing >= _E000.standing.next_level.standing;
			bool flag2 = _E000.standing.sales_sum >= _E000.standing.next_level.min_sales_sum;
			bool flag3 = _E001.Info.Level >= _E000.standing.next_level.min_level;
			_standingRequired.text = _E914._E000(87250)._E000() + string.Format(_E914._E000(87257), _E000.standing.next_level.standing, _E914._E000(87101), _E78B._E005(_E000.standing.next_level.standing)._E000());
			_moneySpentRequired.text = _E914._E000(87228)._E000() + string.Format(_E914._E000(87291), _E78B._E000(_E000.standing.next_level.min_sales_sum) + _E914._E000(24357) + _E78B._E003(_E000.currency), (!flag2) ? _E914._E000(87187) : _E914._E000(87211));
			_playerLevelRequired.text = _E914._E000(87195)._E000() + string.Format(_E914._E000(87291), _E000.standing.next_level.min_level, (!flag3) ? _E914._E000(87187) : _E914._E000(87211));
			_standingMet.SetActive(active);
			_moneySpentMet.SetActive(flag2);
			_playerLevelMet.SetActive(flag3);
		}
	}

	public void _E001()
	{
		base.gameObject.SetActive(value: false);
	}
}
