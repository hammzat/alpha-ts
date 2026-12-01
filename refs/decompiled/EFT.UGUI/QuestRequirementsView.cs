using EFT.Quests;
using UnityEngine;

namespace EFT.UGUI;

public class QuestRequirementsView : MonoBehaviour
{
	[SerializeField]
	private GameObject _itemPrefab;

	[SerializeField]
	private GameObject _container;

	public void _E000(_E53E _E000)
	{
		_container._E005(_E001: true);
		foreach (Condition item in _E000)
		{
			QuestRequirementView questRequirementView = _container._E003<QuestRequirementView>(_itemPrefab);
			questRequirementView._E000(item);
		}
	}
}
