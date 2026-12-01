using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.Quests;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class QuestRewardList : MonoBehaviour
{
	[SerializeField]
	private Text _title;

	[SerializeField]
	private Text _info;

	[SerializeField]
	private RectTransform _container;

	[SerializeField]
	private GameObject _itemPrefab;

	[SerializeField]
	private GameObject _statPrefab;

	[SerializeField]
	private GameObject _unknownPrefab;

	public void _E000(string _E000, List<_E559> _E001, _E67E._E690 _E002, bool _E003, string _E004 = null)
	{
		_title.text = _E000;
		_info.gameObject.SetActive(_E004 != null);
		_info.text = _E004;
		foreach (_E559 item2 in _E001)
		{
			if (item2.unknown && !_E003)
			{
				_container._E000(_unknownPrefab);
			}
			else if (item2.type == RewardType.Experience || item2.type == RewardType.TraderStanding)
			{
				StatView statView = _container._E002<StatView>(_statPrefab);
				statView._E000(item2, _E002);
			}
			else if (item2.type == RewardType.Item)
			{
				ItemWideView itemWideView = _container._E002<ItemWideView>(_itemPrefab);
				Item item = item2._E000();
				itemWideView._E000(item);
			}
			else
			{
				Debug.LogError(_E914._E000(87999) + item2.type);
			}
		}
	}
}
