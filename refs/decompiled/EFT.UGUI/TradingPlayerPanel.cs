using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class TradingPlayerPanel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E819
	{
		internal IEnumerable<string> _E000;

		internal bool _E000(Item _E000)
		{
			return this._E000.Contains(_E000.TemplateId);
		}
	}

	[CompilerGenerated]
	private sealed class _E81A
	{
		internal Dictionary<Item, LocationInGrid>.KeyCollection _E000;

		internal int _E000(KeyValuePair<ECurrencyType, string[]> _E000)
		{
			return TradingPlayerPanel._E000(this._E000, _E000.Value);
		}
	}

	private const string m__E000 = "#747b7e";

	private const string m__E001 = "#54c1ff";

	private const string m__E002 = "#c40000";

	[SerializeField]
	private Text _level;

	[SerializeField]
	private Image _levelIcon;

	[SerializeField]
	private Text _nickname;

	[SerializeField]
	private Text _dollars;

	[SerializeField]
	private Text _euros;

	[SerializeField]
	private Text _roubles;

	[SerializeField]
	private GameObject _nextRankPanel;

	[SerializeField]
	private RankPanel _currentRank;

	[SerializeField]
	private RankPanel _nextRank;

	[SerializeField]
	private Text _currentLevel;

	[SerializeField]
	private Text _nextLevel;

	[SerializeField]
	private Text _currentStanding;

	[SerializeField]
	private Text _nextStanding;

	[SerializeField]
	private Text _currentMoney;

	[SerializeField]
	private Text _nextMoney;

	private static readonly Dictionary<ECurrencyType, string[]> m__E003;

	[CompilerGenerated]
	private static Func<Item, int> _E004;

	[CompilerGenerated]
	private static Func<KeyValuePair<ECurrencyType, string[]>, ECurrencyType> _E005;

	static TradingPlayerPanel()
	{
		TradingPlayerPanel.m__E003 = new Dictionary<ECurrencyType, string[]>
		{
			{
				ECurrencyType.USD,
				new string[1] { _E914._E000(45101) }
			},
			{
				ECurrencyType.EUR,
				new string[1] { _E914._E000(45060) }
			},
			{
				ECurrencyType.RUB,
				new string[2]
				{
					_E914._E000(45110),
					_E914._E000(46365)
				}
			}
		};
	}

	private static int _E000(IEnumerable<Item> _E000, IEnumerable<string> _E001)
	{
		return _E000.Where((Item item) => _E001.Contains(item.TemplateId)).Sum((Item item) => item.StackObjectsCount);
	}

	public void _E001(Profile _E000, _E6A5 _E001)
	{
		_level.text = _E000.Info.Level.ToString();
		PlayerLevelPanel._E001(_levelIcon, _E000.Info.Level);
		_nickname.text = string.Format(_E914._E000(87150), _E000.Info.Nickname, _E914._E000(87174)._E000());
		Dictionary<Item, LocationInGrid>.KeyCollection keys = _E000.Inventory.Stash.Grid.ContainedItems.Keys;
		Dictionary<ECurrencyType, int> dictionary = TradingPlayerPanel.m__E003.ToDictionary((KeyValuePair<ECurrencyType, string[]> keyValuePair) => keyValuePair.Key, (KeyValuePair<ECurrencyType, string[]> keyValuePair) => TradingPlayerPanel._E000(keys, keyValuePair.Value));
		int num = dictionary[ECurrencyType.USD];
		int num2 = dictionary[ECurrencyType.EUR];
		int num3 = dictionary[ECurrencyType.RUB];
		NumberFormatInfo numberFormatInfo = new NumberFormatInfo();
		numberFormatInfo.NumberGroupSeparator = _E914._E000(24357);
		NumberFormatInfo numberFormatInfo2 = numberFormatInfo;
		_dollars.text = num.ToString(_E914._E000(87415), numberFormatInfo2);
		_euros.text = num2.ToString(_E914._E000(87415), numberFormatInfo2);
		_roubles.text = num3.ToString(_E914._E000(87415), numberFormatInfo2);
		_currentRank._E000(_E001.Info.standing.level);
		_currentLevel.text = _E000.Info.Level.ToString();
		_currentStanding.text = _E001.Info.standing.standing.ToString(_E914._E000(46501));
		_currentMoney.text = string.Format(_E914._E000(87150), _E78B._E000(_E001.Info.standing.sales_sum), _E914._E000(87412)._E000());
		_nextRankPanel.SetActive(_E001.Info.standing.next_level != null);
		if (_E001.Info.standing.next_level != null)
		{
			bool flag = _E000.Info.Level >= _E001.Info.standing.next_level.min_level;
			bool flag2 = _E001.Info.standing.standing >= _E001.Info.standing.next_level.standing;
			bool flag3 = _E001.Info.standing.sales_sum >= _E001.Info.standing.next_level.min_sales_sum;
			_nextRank._E000(_E001.Info.standing.level + 1);
			_nextLevel.text = string.Format(_E914._E000(87392), _E001.Info.standing.next_level.min_level, (!flag) ? _E914._E000(87187) : _E914._E000(87211));
			_nextStanding.text = string.Format(_E914._E000(87392), _E001.Info.standing.next_level.standing.ToString(_E914._E000(46501)), (!flag2) ? _E914._E000(87187) : _E914._E000(87211));
			_nextMoney.text = string.Format(_E914._E000(87385), _E78B._E000(_E001.Info.standing.next_level.min_sales_sum), (!flag3) ? _E914._E000(87187) : _E914._E000(87211), _E914._E000(87412)._E000());
		}
	}

	[CompilerGenerated]
	private static int _E002(Item _E000)
	{
		return _E000.StackObjectsCount;
	}

	[CompilerGenerated]
	private static ECurrencyType _E003(KeyValuePair<ECurrencyType, string[]> _E000)
	{
		return _E000.Key;
	}
}
