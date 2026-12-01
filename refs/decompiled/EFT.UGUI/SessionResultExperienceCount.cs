using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class SessionResultExperienceCount : UIScreen
{
	[SerializeField]
	private UIButtonSpawner _nextButton;

	[SerializeField]
	private UIButtonSpawner _backButton;

	[SerializeField]
	private SessionExperiencePanel _experiencePanel;

	[SerializeField]
	private Text _resultExperience;

	[SerializeField]
	private Transform _sectionsContainer;

	[SerializeField]
	private ExperienceSectionView _sectionTemplate;

	[SerializeField]
	private SpriteMap _bonusGlow;

	[SerializeField]
	private SpriteMap _bonusIcons;

	[SerializeField]
	private Text _bonusTitle;

	[SerializeField]
	private Text _bonusValue;

	[SerializeField]
	private Image _bonusBack;

	[SerializeField]
	private Image _bonusIcon;

	[SerializeField]
	private Image _bonusHalo;

	private new Action m__E000;

	private Action m__E001;

	private _E833<_E7EF, ExperienceSectionView> m__E002;

	[CompilerGenerated]
	private static Action<_E7EF, ExperienceSectionView> m__E003;

	private void Awake()
	{
		_nextButton.SpawnedObject.onClick.AddListener(delegate
		{
			this.m__E000();
		});
		_backButton.SpawnedObject.onClick.AddListener(delegate
		{
			this.m__E001();
		});
	}

	public void _E000(Profile _E000, ExitStatus _E001, Action _E002, Action _E003)
	{
		_E2D4();
		this.m__E000 = _E002;
		this.m__E001 = _E003;
		_E7F0 obj = new _E7F0();
		_E7EF obj2 = new _E7EF(_E914._E000(81997)._E000());
		obj2.Add(_E914._E000(81959)._E000() + string.Format(_E914._E000(81942), _E000.Stats.SessionCounters._E00B(_E534.Killed)), _E000.Stats.SessionCounters._E00B(_E534.ExpKillBase));
		obj2.Add(_E914._E000(81951)._E000() + string.Format(_E914._E000(81942), _E000.Stats.SessionCounters._E00B(_E534.HeadShots)), _E000.Stats.SessionCounters._E00B(_E534.ExpKillBodyPartBonus));
		obj2.Add(_E914._E000(81929)._E000(), _E000.Stats.SessionCounters._E00B(_E534.ExpKillStreakBonus));
		obj2.Add(_E914._E000(82165)._E000(), _E000.Stats.SessionCounters._E00B(_E534.ExpDamage));
		_E7EF obj3 = obj2;
		if (obj3.Articles.Count > 0)
		{
			obj.Sections.Add(obj3);
		}
		obj2 = new _E7EF(_E914._E000(59674)._E000());
		obj2.Add(_E914._E000(82158)._E000(), _E000.Stats.SessionCounters._E00B(_E534.ExpExitStatus));
		obj2.Add(_E914._E000(59659)._E000(), _E000.Stats.SessionCounters._E00B(_E534.ExpTrigger));
		_E7EF obj4 = obj2;
		if (obj4.Articles.Count > 0)
		{
			obj.Sections.Add(obj4);
		}
		obj2 = new _E7EF(_E914._E000(59862)._E000());
		obj2.Add(_E914._E000(59847)._E000(), _E000.Stats.SessionCounters._E00B(_E534.ExpHeal));
		obj2.Add(_E914._E000(82138)._E000(), _E000.Stats.SessionCounters._E00B(_E534.ExpEnergy));
		obj2.Add(_E914._E000(82118)._E000(), _E000.Stats.SessionCounters._E00B(_E534.ExpHydration));
		_E7EF obj5 = obj2;
		if (obj5.Articles.Count > 0)
		{
			obj.Sections.Add(obj5);
		}
		obj2 = new _E7EF(_E914._E000(59393)._E000());
		obj2.Add(_E914._E000(60930)._E000(), _E000.Stats.SessionCounters._E00B(_E534.ExpItemLooting));
		obj2.Add(_E914._E000(59617)._E000(), _E000.Stats.SessionCounters._E00B(_E534.ExpDoorUnlocked));
		obj2.Add(_E914._E000(59404)._E000(), _E000.Stats.SessionCounters._E00B(_E534.ExpDoorBreached));
		obj2.Add(_E914._E000(60930)._E000(), _E000.Stats.SessionCounters._E00B(_E534.ExpStationaryContainer));
		_E7EF obj6 = obj2;
		if (obj6.Articles.Count > 0)
		{
			obj.Sections.Add(obj6);
		}
		_experiencePanel._E000(_E000, _E000.Stats.TotalSessionExperience);
		if (this.m__E002 != null)
		{
			this.m__E002.Dispose();
		}
		this.m__E002 = UI._E006(obj.Sections, _sectionTemplate, _sectionsContainer, delegate(_E7EF obj7, ExperienceSectionView experienceSectionView)
		{
			experienceSectionView._E000(obj7);
		});
		_bonusIcon.sprite = _bonusIcons[_E001];
		_bonusHalo.sprite = _bonusGlow[_E001];
		_bonusTitle.text = (_E914._E000(82103) + _E001)._E000();
		Color color = Color.red;
		switch (_E001)
		{
		case ExitStatus.Survived:
			color = new Color(0.48046875f, 0.6875f, 0.01953125f);
			break;
		case ExitStatus.Killed:
			color = new Color(43f / 64f, 0.05859375f, 0.05859375f);
			break;
		case ExitStatus.Left:
			color = new Color(0.71484375f, 0.29296875f, 0.0625f);
			break;
		case ExitStatus.Runner:
			color = new Color(87f / 128f, 87f / 128f, 87f / 128f);
			break;
		case ExitStatus.MissingInAction:
			color = new Color(43f / 64f, 0.05859375f, 0.05859375f);
			break;
		}
		float sessionExperienceMult = _E000.Stats.SessionExperienceMult;
		int totalSessionExperience = _E000.Stats.TotalSessionExperience;
		int num = (int)((float)totalSessionExperience / sessionExperienceMult);
		_bonusBack.color = color;
		_bonusValue.text = ((totalSessionExperience <= 0) ? _E914._E000(26719) : string.Format(_E914._E000(82110), num, sessionExperienceMult, totalSessionExperience));
		_resultExperience.text = totalSessionExperience._E000();
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		if (command == ECommand.Escape)
		{
			this.m__E001();
			return ETranslateResult.BlockAll;
		}
		return ETranslateResult.Block;
	}

	[CompilerGenerated]
	private void _E001()
	{
		this.m__E000();
	}

	[CompilerGenerated]
	private void _E002()
	{
		this.m__E001();
	}

	[CompilerGenerated]
	private static void _E003(_E7EF _E000, ExperienceSectionView _E001)
	{
		_E001._E000(_E000);
	}
}
