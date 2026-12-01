using EFT.Quests;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class QuestObjectiveView : MonoBehaviour
{
	[SerializeField]
	private Image _icon;

	[SerializeField]
	private Text _description;

	[SerializeField]
	private Image _progress;

	[SerializeField]
	private GameObject _progressBlock;

	[SerializeField]
	private Image _doneIcon;

	[SerializeField]
	private Text _counter;

	[SerializeField]
	private SpriteMap _icons;

	[SerializeField]
	private Image _back;

	[SerializeField]
	private ColorMap _backColors;

	private Condition m__E000;

	private QuestStatus m__E001;

	private SpriteMap _E002;

	private _E67E._E690 _E003;

	public void _E000(Condition _E000, QuestStatus _E001, SpriteMap _E002, _E67E._E690 _E003)
	{
		this.m__E000 = _E000;
		this.m__E001 = _E001;
		this._E002 = _E002;
		this._E003 = _E003;
		_counter.gameObject.SetActive(value: false);
		_progressBlock.gameObject.SetActive(value: false);
		bool flag = ((!this.m__E000.HasGetter()) ? (this.m__E001 == QuestStatus.Success) : this.m__E000.Test());
		_back.color = ((!flag || this.m__E001 == QuestStatus.Success || this.m__E001 == QuestStatus.Fail) ? _backColors[_E914._E000(87815)] : _backColors[_E914._E000(87836)]);
		_doneIcon.gameObject.SetActive(flag);
		bool flag2 = this.m__E000 is ConditionCounterCreator || this.m__E000 is ConditionCollectItem || this.m__E000 is ConditionStatisticsCounter || this.m__E000 is ConditionLevel || this.m__E000 is ConditionSkill || this.m__E000 is ConditionExperience || this.m__E000 is ConditionSellItemToTrader;
		_progressBlock.gameObject.SetActive(flag2);
		if (flag2)
		{
			_counter.gameObject.SetActive(value: true);
			_progressBlock.gameObject.SetActive(value: true);
			float a = 0f;
			if (this.m__E000.HasGetter())
			{
				a = this.m__E000.GetCurrentValue();
			}
			else if (flag)
			{
				a = this.m__E000.value;
			}
			a = Mathf.Min(a, this.m__E000.value);
			_counter.text = string.Format(_E914._E000(46317), a, this.m__E000.value);
			_progress.fillAmount = a / this.m__E000.value;
		}
		_description.text = this.m__E000.description;
		_icon.sprite = this._E001();
	}

	private Sprite _E001()
	{
		Sprite result = null;
		if (this.m__E000 is ConditionCounterCreator)
		{
			ConditionCounterCreator conditionCounterCreator = this.m__E000 as ConditionCounterCreator;
			result = _E002[conditionCounterCreator.type];
		}
		else if (this.m__E000 is ConditionCollectItem)
		{
			result = _E002[_E545.Type.PickUp];
		}
		else if (this.m__E000 is ConditionTraderStanding)
		{
			result = _E002[_E545.Type.Standing];
		}
		else if (this.m__E000 is ConditionVisitPlace)
		{
			result = _E002[_E545.Type.Exploration];
		}
		else if (this.m__E000 is ConditionStatisticsCounter)
		{
			result = _E002[_E545.Type.Levelling];
		}
		else if (this.m__E000 is ConditionQuest)
		{
			result = _E002[_E545.Type.Levelling];
		}
		else if (this.m__E000 is ConditionLevel)
		{
			result = _E002[_E545.Type.Levelling];
		}
		else if (this.m__E000 is ConditionSkill)
		{
			result = _E002[_E545.Type.Skill];
		}
		else if (this.m__E000 is ConditionTraderLoyalty)
		{
			result = _E002[_E545.Type.Loyalty];
		}
		else if (this.m__E000 is ConditionExperience)
		{
			result = _E002[_E545.Type.Experience];
		}
		else if (this.m__E000 is ConditionSellItemToTrader)
		{
			result = _E002[_E545.Type.Merchant];
		}
		else
		{
			Debug.LogFormat(_E914._E000(87816), this.m__E000.GetType());
		}
		return result;
	}
}
