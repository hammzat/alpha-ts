using System.Collections;
using EFT.Quests;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class QuestObjectivesView : MonoBehaviour
{
	[SerializeField]
	private GameObject _objectivePrefab;

	[SerializeField]
	private GameObject _container;

	[SerializeField]
	private GameObject _failtyBlock;

	[SerializeField]
	private Text _timer;

	[SerializeField]
	private Image _penaltyIcon;

	private _E546 m__E000;

	private IEnumerator m__E001;

	public void _E000(_E53E _E000, _E546 _E001, SpriteMap _E002, _E67E._E690 _E003)
	{
		this.m__E000 = _E001;
		_container._E005(_E001: true);
		foreach (Condition item in _E000)
		{
			QuestObjectiveView questObjectiveView = _container._E003<QuestObjectiveView>(_objectivePrefab);
			questObjectiveView._E000(item, _E001.status, _E002, _E003);
		}
		if (_E001.status == QuestStatus.Started)
		{
			this.m__E001 = this._E001(1f, _E002: true, this._E001);
		}
		this._E001();
		_penaltyIcon.gameObject.SetActive(_E001.template.rewards[QuestStatus.Fail].Count > 0);
	}

	private void _E001()
	{
		int num = this.m__E000._E002();
		_failtyBlock.gameObject.SetActive(num > 0);
		if (num > 0)
		{
			_timer.text = QuestListItem.GetTimeLeftFormated(num);
		}
		else
		{
			this._E003(ref this.m__E001);
		}
	}
}
