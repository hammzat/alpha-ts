using System.Collections.Generic;
using Comfort.Common;
using EFT.Quests;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class QuestsListView : MonoBehaviour
{
	[SerializeField]
	private RectTransform _questListContainer;

	[SerializeField]
	private GameObject _questListItemPrefab;

	[SerializeField]
	private Text _questsCounterText;

	[SerializeField]
	private Toggle _toggleShowCompleted;

	[SerializeField]
	private Toggle _toggleShowLocked;

	[SerializeField]
	private GameObject _blocker;

	private _E549 _questController;

	private _E6A5 _trader;

	private QuestView _questView;

	private _E6A1 _backendSession;

	private _E67E._E690 _traders;

	private _E326 _inventory;

	private Dictionary<string, QuestListItem> _questListItems = new Dictionary<string, QuestListItem>();

	private QuestListItem _questListItemSelected;

	private List<QuestStatus> _questListExcludeFilter = new List<QuestStatus>();

	public void Show(_E6A1 backendSession, _E67E._E690 traders, _E326 inventory, _E549 questController, _E6A5 trader, QuestView questView)
	{
		_backendSession = backendSession;
		_traders = traders;
		_questController = questController;
		_trader = trader;
		_questView = questView;
		_inventory = inventory;
		_toggleShowCompleted.isOn = _questController.Quests.ListShowCompleted;
		_toggleShowLocked.isOn = _questController.Quests.ListShowLocked;
		ShowList();
	}

	private void ShowList()
	{
		_questListContainer._E004(_E001: true);
		_questListItemSelected = null;
		foreach (_E546 item in _questController.Quests._E005(_trader.Info._id))
		{
			QuestListItem questListItem = _questListContainer._E002<QuestListItem>(_questListItemPrefab);
			questListItem.Init(item, OnQuestSelected);
			_questListItems[item.id] = questListItem;
		}
		_questsCounterText.text = $"{_questController.Quests._E003(_trader.Info._id, QuestStatus.Success)}/{_questController.Quests._E004(_trader.Info._id)}";
		UpdateVisibility();
	}

	private void UpdateVisibility()
	{
		foreach (QuestListItem value in _questListItems.Values)
		{
			value.gameObject.SetActive(!_questListExcludeFilter.Contains(value.Quest.status));
		}
		if ((_questListItemSelected != null && !_questListItemSelected.gameObject.activeSelf) || _questListItemSelected == null)
		{
			AutoSelectQuest();
		}
	}

	private void AutoSelectQuest()
	{
		bool flag = false;
		foreach (QuestListItem value in _questListItems.Values)
		{
			if (value.gameObject.activeSelf)
			{
				OnQuestSelected(value);
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			_questListItemSelected = null;
			_questView.gameObject.SetActive(value: false);
		}
	}

	public void HideList()
	{
		foreach (QuestListItem value in _questListItems.Values)
		{
			Object.Destroy(value.gameObject);
		}
		_questListItems.Clear();
	}

	private void OnQuestSelected(QuestListItem view)
	{
		if (!(_questListItemSelected == view))
		{
			if (_questListItemSelected != null)
			{
				_questListItemSelected.SetSelected(selected: false);
			}
			_questListItemSelected = view;
			_questListItemSelected.SetSelected(selected: true);
			_questView.gameObject.SetActive(value: true);
			_questView.Show(_backendSession, _trader, _traders, _inventory, _questController, view.Quest, view.GetTextColors(), view.GetQuestTypeIcons());
			view.Quest.isViewed = true;
		}
	}

	public void OnToggleShowCompleted(bool show)
	{
		_questController.Quests.ListShowCompleted = show;
		if (show)
		{
			_questListExcludeFilter.Remove(QuestStatus.Success);
			_questListExcludeFilter.Remove(QuestStatus.Fail);
		}
		else
		{
			_questListExcludeFilter.Add(QuestStatus.Success);
			_questListExcludeFilter.Add(QuestStatus.Fail);
		}
		UpdateVisibility();
		if (!show || _questController.Quests.IsCompletedQuestsLoaded)
		{
			return;
		}
		_blocker.SetActive(value: true);
		_backendSession._E282(_E000: true, delegate(Result<_E19B> questsResult)
		{
			if (questsResult.Succeed)
			{
				_E547.GlobalTemplates = questsResult.Value.Templates;
				_questController._E002();
				_questController.Quests.IsCompletedQuestsLoaded = true;
			}
			else
			{
				Debug.LogError("bad quests server response");
			}
			ShowList();
			_blocker.SetActive(value: false);
		});
	}

	public void OnToggleShowLocked(bool show)
	{
		_questController.Quests.ListShowLocked = show;
		if (show)
		{
			_questListExcludeFilter.Remove(QuestStatus.Locked);
		}
		else
		{
			_questListExcludeFilter.Add(QuestStatus.Locked);
		}
		UpdateVisibility();
	}
}
