using Comfort.Common;
using EFT.Quests;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class QuestView : MonoBehaviour
{
	[SerializeField]
	private Text _title;

	[SerializeField]
	private Text _status;

	[SerializeField]
	private Text _type;

	[SerializeField]
	private Image _lockedIcon;

	[SerializeField]
	private Image _timeIcon;

	[SerializeField]
	private Text _timeLimitedText;

	[SerializeField]
	private Image _typeIcon;

	[SerializeField]
	private Image _image;

	[SerializeField]
	private Text _description;

	[SerializeField]
	private GameObject _rewardListPrefab;

	[SerializeField]
	private GameObject _initialsContainer;

	[SerializeField]
	private GameObject _rewardsContainer;

	[SerializeField]
	private QuestRequirementsView _requirementsBlock;

	[SerializeField]
	private QuestObjectivesView _objectivesBlock;

	[SerializeField]
	private Image _titleBack;

	[SerializeField]
	private ColorMap _titleBackColors;

	[SerializeField]
	private SpriteMap _buttonIcons;

	[SerializeField]
	private UIButtonSpawner _button;

	[SerializeField]
	private Text _buttonTitle;

	private _E549 _questController;

	public _E546 Quest;

	private _E6A1 _backendSession;

	private _E326 _inventory;

	private ColorMap _statusColors;

	private SpriteMap _questTypeIcons;

	private _E6A5 _trader;

	private _E67E._E690 _traders;

	public void Show(_E6A1 backendSession, _E6A5 trader, _E67E._E690 traders, _E326 inventory, _E549 questController, _E546 quest, ColorMap statusColors, SpriteMap questTypeIcons)
	{
		Quest = quest;
		_questController = questController;
		_statusColors = statusColors;
		_questTypeIcons = questTypeIcons;
		_backendSession = backendSession;
		_inventory = inventory;
		_trader = trader;
		_traders = traders;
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
		ShowDecriptionBlock();
		ShowButtonBlock();
		ShowRequirementsBlock(Quest.status == QuestStatus.Locked);
		ShowObjectivesBlock(Quest.status != QuestStatus.Locked);
		ShowInitialBlock(Quest.status != QuestStatus.Locked && Quest.template.rewards[QuestStatus.Started].Count > 0);
		ShowRewardsBlock(Quest.status != QuestStatus.Locked && Quest.template.rewards[QuestStatus.Success].Count > 0);
	}

	private void ShowDecriptionBlock()
	{
		_title.text = Quest.template.name;
		_titleBack.color = _titleBackColors[Quest.status];
		_status.text = ("QuestStatus" + Quest.status)._E000();
		_status.color = _statusColors["Status" + Quest.status];
		_type.text = ("QuestType" + Quest.template.type)._E000();
		_typeIcon.sprite = _questTypeIcons[Quest.template.type];
		_description.text = Quest.template.description;
		_lockedIcon.gameObject.SetActive(Quest.status == QuestStatus.Locked);
		_timeIcon.gameObject.SetActive(Quest.status == QuestStatus.AvailableForStart && Quest._E002() > 0);
		_timeLimitedText.gameObject.SetActive(_timeIcon.gameObject.activeSelf);
		if (_backendSession is _E19C obj)
		{
			_image.enabled = false;
			obj._E00B(Quest.template.image, delegate(Result<Texture2D> result)
			{
				if (result.Succeed)
				{
					_image.sprite = Sprite.Create(result.Value, new Rect(0f, 0f, result.Value.width, result.Value.height), Vector2.one * 0.5f);
					_image.enabled = true;
				}
				else
				{
					_image.sprite = null;
					Debug.LogError(result.Error);
				}
			});
		}
		else
		{
			Debug.LogError("where's backend session?");
		}
	}

	private void ShowButtonBlock()
	{
		_buttonTitle.text = $"{_title.text} ({_status.text})";
		_button.gameObject.SetActive(value: true);
		_button.SpawnedObject.onClick.RemoveAllListeners();
		if (Quest.status == QuestStatus.AvailableForFinish)
		{
			_button.SpawnedObject.onClick.AddListener(FinishQuest);
			_button._E000(_buttonIcons["done"]);
			_button._E2D6("Complete", 36, _E002: true);
		}
		else if (Quest.status == QuestStatus.AvailableForStart)
		{
			_button.SpawnedObject.onClick.AddListener(StartQuest);
			_button._E000(_buttonIcons["accept"]);
			_button._E2D6("Accept", 36, _E002: true);
		}
		else
		{
			_button.gameObject.SetActive(value: false);
		}
	}

	private void ShowInitialBlock(bool show)
	{
		_initialsContainer._E005(_E001: true);
		_initialsContainer.gameObject.SetActive(show);
		if (show)
		{
			QuestRewardList questRewardList = _initialsContainer._E003<QuestRewardList>(_rewardListPrefab);
			questRewardList._E000("QuestInitialsEquipment"._E000(), Quest.template.rewards[QuestStatus.Started], _traders, Quest.status >= QuestStatus.Started);
		}
	}

	private void ShowRewardsBlock(bool show)
	{
		_rewardsContainer._E005(_E001: true);
		_rewardsContainer.gameObject.SetActive(show);
		if (show)
		{
			QuestRewardList questRewardList = _rewardsContainer._E003<QuestRewardList>(_rewardListPrefab);
			string text = null;
			if (Quest.status == QuestStatus.AvailableForFinish)
			{
				text = "QuestRecieveRequared"._E000();
			}
			else if (Quest.status == QuestStatus.Success)
			{
				text = "QuestRewardsRecieved"._E000();
			}
			questRewardList._E000("QuestRewardsTitle"._E000(), Quest.template.rewards[QuestStatus.Success], _traders, Quest.status == QuestStatus.AvailableForFinish || Quest.status == QuestStatus.Success, text);
		}
	}

	private void ShowRequirementsBlock(bool show)
	{
		_requirementsBlock.gameObject.SetActive(show);
		if (show)
		{
			_requirementsBlock._E000(Quest.template.conditions[QuestStatus.AvailableForStart]);
		}
	}

	private void ShowObjectivesBlock(bool show)
	{
		_objectivesBlock.gameObject.SetActive(show);
		if (show)
		{
			_objectivesBlock._E000(Quest.template.conditions[QuestStatus.AvailableForFinish], Quest, _questTypeIcons, _traders);
		}
	}

	private void StartQuest()
	{
		_backendSession._E283(Quest.id, delegate(Result<_E6BE> result)
		{
			if (result.Succeed)
			{
				_questController._E21F(Quest, QuestStatus.Started);
				_E6A5._E6A9._E011(_trader.TraderController, _inventory.Stash, result.Value.items);
			}
			else if (result.ErrorCode == _E1AA.BackEndErrorCode.NoFreeSpaceForRewards)
			{
				Debug.LogError("(no free space) fail to change quest status to started: " + Quest.id);
			}
			else
			{
				Debug.LogError("fail to change quest status to started: " + Quest.id);
			}
		});
	}

	private void FinishQuest()
	{
		_backendSession._E284(Quest.id, _E001: true, delegate(Result<_E6BE> result)
		{
			if (result.Succeed)
			{
				_questController._E21F(Quest, QuestStatus.Success);
				_E6A5._E6A9._E011(_trader.TraderController, _inventory.Stash, result.Value.items);
			}
			else if (result.ErrorCode == _E1AA.BackEndErrorCode.NoFreeSpaceForRewards)
			{
				Debug.LogError("(no free space) fail to change quest status to success: " + Quest.id);
			}
			else
			{
				Debug.LogError("fail to change quest status to success: " + Quest.id);
			}
		});
	}
}
