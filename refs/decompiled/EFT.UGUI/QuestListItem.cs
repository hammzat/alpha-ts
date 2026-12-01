using System;
using System.Collections;
using EFT.Quests;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class QuestListItem : MonoBehaviour
{
	[SerializeField]
	private Image _typeIcon;

	[SerializeField]
	private Text _title;

	[SerializeField]
	private Image _starIcon;

	[SerializeField]
	private Text _status;

	[SerializeField]
	private Image _lockedIcon;

	[SerializeField]
	private Text _timer;

	[SerializeField]
	private Image _timerIcon;

	[SerializeField]
	private Image _selectedIcon;

	[SerializeField]
	private Image _background;

	[SerializeField]
	private ColorMap _backColors;

	[SerializeField]
	private SpriteMap _questTypeIcons;

	[SerializeField]
	private ColorMap _textColors;

	public _E546 Quest;

	private Action<QuestListItem> _onSelect;

	private bool _isSelected;

	private IEnumerator _timerWoker;

	public void Init(_E546 quest, Action<QuestListItem> onSelect)
	{
		Quest = quest;
		_onSelect = onSelect;
		Quest._E000 += OnQuestStatusChanged;
		UpdateView();
	}

	private void OnDestroy()
	{
		Quest._E000 -= OnQuestStatusChanged;
	}

	private void OnQuestStatusChanged(_E546 quest)
	{
		UpdateView();
	}

	public void UpdateView()
	{
		_title.text = Quest.template.name;
		_typeIcon.sprite = _questTypeIcons[Quest.template.type];
		_starIcon.gameObject.SetActive(Quest.template.isKey);
		_status.gameObject.SetActive(((Quest.status != QuestStatus.Locked && Quest.status != QuestStatus.AvailableForStart) || !Quest.isViewed) && !_isSelected);
		if (_status.gameObject.activeSelf)
		{
			if (Quest.isViewed)
			{
				_status.text = ("QuestStatus" + Quest.status)._E000();
				_status.color = _textColors["Status" + Quest.status];
			}
			else
			{
				_status.text = "QuestIsNew"._E000();
				_status.color = _textColors["IsNew"];
			}
		}
		_lockedIcon.gameObject.SetActive(Quest.status == QuestStatus.Locked && !_isSelected);
		_background.color = ((!_isSelected) ? _backColors[Quest.status] : _backColors["Selected"]);
		_title.color = ((!_isSelected) ? _textColors["Title"] : _textColors["Selected"]);
		_selectedIcon.gameObject.SetActive(_isSelected);
		_timer.gameObject.SetActive(value: true);
		_timerIcon.gameObject.SetActive(value: true);
		_timerWoker = this._E001(1f, _E002: true, UpdateTimer);
		UpdateTimer();
	}

	private void UpdateTimer()
	{
		int num = Quest._E002();
		if (num > 0 && !_isSelected && Quest.status == QuestStatus.Started)
		{
			_timer.text = GetTimeLeftFormated(num);
			return;
		}
		this._E003(ref _timerWoker);
		_timer.gameObject.SetActive(value: false);
		_timerIcon.gameObject.SetActive(value: false);
	}

	public void SetSelected(bool selected)
	{
		_isSelected = selected;
		UpdateView();
	}

	public static string GetTimeLeftFormated(int time)
	{
		string text = string.Empty;
		TimeSpan timeSpan = TimeSpan.FromSeconds(time);
		if (timeSpan.Days > 0)
		{
			text += string.Format("{0} {1} ", timeSpan.Days, "TimeDaysShort"._E000());
		}
		return text + $"{timeSpan.Hours:00}:{timeSpan.Minutes:00}:{timeSpan.Seconds:00}";
	}

	public void OnClick()
	{
		_onSelect(this);
	}

	public ColorMap GetTextColors()
	{
		return _textColors;
	}

	public SpriteMap GetQuestTypeIcons()
	{
		return _questTypeIcons;
	}
}
