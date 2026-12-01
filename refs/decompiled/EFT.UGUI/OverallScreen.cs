using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Utilities;
using EFT.Counters;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UGUI;

public class OverallScreen : UIElement
{
	[CompilerGenerated]
	private sealed class _E805
	{
		internal _E8D5 _E000;

		internal OverallScreen _E001;

		internal void _E000()
		{
			this._E000();
		}

		internal void _E001()
		{
			this._E001._rotator._E000(this._E001._playerModelView.ModelGameObject.transform);
			this._E001.m__E001._E000 += this._E001._E001;
			this._E001.UI._E001(delegate
			{
				this._E001.m__E001._E000 -= this._E001._E001;
			});
		}

		internal void _E002()
		{
			this._E001.m__E001._E000 -= this._E001._E001;
		}
	}

	[SerializeField]
	private StatisticsSpawn _statsSpawn;

	[SerializeField]
	private Text _nicknameLabel;

	[SerializeField]
	private Text _experienceLabel;

	[SerializeField]
	private PlayerModelView _playerModelView;

	[SerializeField]
	private XCoordRotation _rotator;

	[SerializeField]
	private PlayerLevelPanel _playerLevelPanel;

	[SerializeField]
	private UIButtonSpawner _backButton;

	[SerializeField]
	private ShortStatsPanel _shortStatsPanel;

	[SerializeField]
	private Image _sideImage;

	[SerializeField]
	private Sprite _bearSprite;

	[SerializeField]
	private Sprite _usecSprite;

	[SerializeField]
	private Text _raidsLabel;

	[SerializeField]
	private Text _runsLabel;

	[SerializeField]
	private Text _survivedLabel;

	[SerializeField]
	private Text _survivalRate;

	[SerializeField]
	private Text _kiaLabel;

	[SerializeField]
	private Text _averageLifetimeLabel;

	[SerializeField]
	private Text _miaLabel;

	[SerializeField]
	private Text _rowSLabel;

	[SerializeField]
	private Text _awolLabel;

	[SerializeField]
	private Text _leaveRateLabel;

	[SerializeField]
	private Text _killsLabel;

	[SerializeField]
	private Text _kdRatioLabel;

	[SerializeField]
	private LocalizedText _onlineTimeLabel;

	[SerializeField]
	private LocalizedText _overallLifetimeLabel;

	[SerializeField]
	private UIAnimatedToggleSpawner _overallToggle;

	[SerializeField]
	private UIAnimatedToggleSpawner _pmcToggle;

	[SerializeField]
	private UIAnimatedToggleSpawner _scavToggle;

	private new Profile m__E000;

	private new DragTrigger m__E001;

	private void Awake()
	{
		_overallToggle.SpawnedObject.onValueChanged.AddListener(delegate(bool _E000)
		{
			_E002(_overallToggle, _E000);
		});
		_pmcToggle.SpawnedObject.onValueChanged.AddListener(delegate(bool _E000)
		{
			_E002(_pmcToggle, _E000);
		});
		_scavToggle.SpawnedObject.onValueChanged.AddListener(delegate(bool _E000)
		{
			_E002(_scavToggle, _E000);
		});
	}

	public void _E000(Profile _E000, _E8D5 _E001)
	{
		this.m__E000 = _E000;
		base._E000();
		_E002(_overallToggle, _E001: true);
		_overallToggle._E000 = true;
		_backButton.SpawnedObject.onClick.AddListener(delegate
		{
			_E001();
		});
		_playerLevelPanel._E000(_E000.Info.Level);
		_nicknameLabel.text = _E000.Info.Nickname;
		NumberFormatInfo numberFormatInfo = (NumberFormatInfo)CultureInfo.InvariantCulture.NumberFormat.Clone();
		numberFormatInfo.NumberGroupSeparator = _E914._E000(24357);
		_experienceLabel.text = _E000.Info.Experience.ToString(_E914._E000(89487), numberFormatInfo);
		this.m__E001 = _playerModelView.gameObject.GetComponent<DragTrigger>();
		_playerModelView._E000(_E000, delegate
		{
			_rotator._E000(_playerModelView.ModelGameObject.transform);
			this.m__E001._E000 += this._E001;
			UI._E001(delegate
			{
				this.m__E001._E000 -= this._E001;
			});
		});
		UI._E000(_playerModelView);
		_statsSpawn._E000(_E000, StatisticsSpawn.Type.Overall);
		UI._E000(_statsSpawn);
		switch (_E000.Info.Side)
		{
		case EPlayerSide.Bear:
			_sideImage.sprite = _bearSprite;
			break;
		case EPlayerSide.Usec:
			_sideImage.sprite = _usecSprite;
			break;
		case EPlayerSide.Savage:
			_sideImage.sprite = null;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		long num = this.m__E000.Stats.OverallCounters._E021(CounterTag.Sessions);
		long num2 = this.m__E000.Stats.OverallCounters._E021(CounterTag.ExitStatus, ExitStatus.Left);
		long num3 = this.m__E000.Stats.OverallCounters._E021(CounterTag.ExitStatus, ExitStatus.Survived);
		long num4 = this.m__E000.Stats.OverallCounters._E021(CounterTag.ExitStatus, ExitStatus.Killed);
		long num5 = this.m__E000.Stats.OverallCounters._E021(CounterTag.Killed);
		long num6 = this.m__E000.Stats.OverallCounters._E021(CounterTag.LifeTime);
		ShortStatsPanel shortStatsPanel = _shortStatsPanel;
		float num7 = num5;
		shortStatsPanel._E000(num, num7, (num > 0) ? ((int)((float)num2 / (float)num * 100f)) : 0, (num > 0) ? ((int)((float)num3 / (float)num * 100f)) : 0, (num4 <= 0) ? 0f : ((float)num5 / (float)num4), _E003(num6));
	}

	private void _E001(PointerEventData _E000)
	{
		_rotator._E001(_E000.delta.x);
	}

	public override void Close()
	{
		base.Close();
		_backButton.SpawnedObject.onClick.RemoveAllListeners();
	}

	private void _E002(UIAnimatedToggleSpawner _E000, bool _E001)
	{
		if (_E001)
		{
			if (_E000 == _pmcToggle || _E000 == _scavToggle)
			{
				CounterTag counterTag = ((!(_E000 == _scavToggle)) ? CounterTag.Pmc : CounterTag.Scav);
				long num = this.m__E000.Stats.OverallCounters._E002(CounterTag.Sessions, counterTag);
				_raidsLabel.text = num.ToString();
				_runsLabel.text = this.m__E000.Stats.OverallCounters._E002(CounterTag.ExitStatus, ExitStatus.Runner, counterTag).ToString();
				long num2 = this.m__E000.Stats.OverallCounters._E002(CounterTag.ExitStatus, ExitStatus.Survived, counterTag);
				_survivedLabel.text = num2.ToString();
				long num3 = this.m__E000.Stats.OverallCounters._E002(CounterTag.ExitStatus, ExitStatus.Killed, counterTag);
				_kiaLabel.text = num3.ToString();
				_miaLabel.text = this.m__E000.Stats.OverallCounters._E002(CounterTag.ExitStatus, ExitStatus.MissingInAction, counterTag).ToString();
				long num4 = this.m__E000.Stats.OverallCounters._E002(CounterTag.ExitStatus, ExitStatus.Left, counterTag);
				_awolLabel.text = num4.ToString();
				_survivalRate.text = ((num <= 0) ? _E914._E000(21704) : ((int)((float)num2 / (float)num * 100f) + _E914._E000(11629)));
				_leaveRateLabel.text = ((num <= 0) ? _E914._E000(21704) : ((int)((float)num4 / (float)num * 100f) + _E914._E000(11629)));
				long num5 = this.m__E000.Stats.OverallCounters._E002(CounterTag.LifeTime, counterTag);
				_onlineTimeLabel._E001(_E003(num5));
				_averageLifetimeLabel.text = ((num <= 0) ? _E914._E000(21704) : _E004((long)((float)num5 / (float)num)));
				_overallLifetimeLabel._E001(_E005(this.m__E000.Info.RegistrationDate));
				_rowSLabel.text = this.m__E000.Stats.OverallCounters._E002(CounterTag.LongestWinStreak, counterTag).ToString();
				long num6 = this.m__E000.Stats.OverallCounters._E002(CounterTag.Killed, counterTag);
				_killsLabel.text = num6.ToString();
				_kdRatioLabel.text = ((num3 <= 0) ? _E914._E000(21704) : string.Format(_E914._E000(86643), (float)num6 / (float)num3));
			}
			else if (_E000 == _overallToggle)
			{
				long num7 = this.m__E000.Stats.OverallCounters._E021(CounterTag.Sessions);
				_raidsLabel.text = num7.ToString();
				_runsLabel.text = this.m__E000.Stats.OverallCounters._E021(CounterTag.ExitStatus, ExitStatus.Runner).ToString();
				long num8 = this.m__E000.Stats.OverallCounters._E021(CounterTag.ExitStatus, ExitStatus.Survived);
				_survivedLabel.text = num8.ToString();
				long num9 = this.m__E000.Stats.OverallCounters._E021(CounterTag.ExitStatus, ExitStatus.Killed);
				_kiaLabel.text = num9.ToString();
				_miaLabel.text = this.m__E000.Stats.OverallCounters._E021(CounterTag.ExitStatus, ExitStatus.MissingInAction).ToString();
				long num10 = this.m__E000.Stats.OverallCounters._E021(CounterTag.ExitStatus, ExitStatus.Left);
				_awolLabel.text = num10.ToString();
				_survivalRate.text = ((num7 <= 0) ? _E914._E000(21704) : ((int)((float)num8 / (float)num7 * 100f) + _E914._E000(11629)));
				_leaveRateLabel.text = ((num7 <= 0) ? _E914._E000(21704) : ((int)((float)num10 / (float)num7 * 100f) + _E914._E000(11629)));
				long num11 = this.m__E000.Stats.OverallCounters._E021(CounterTag.LifeTime);
				_onlineTimeLabel._E001(_E003(num11));
				_averageLifetimeLabel.text = ((num7 <= 0) ? _E914._E000(21704) : _E004((long)((float)num11 / (float)num7)));
				_overallLifetimeLabel._E001(_E005(this.m__E000.Info.RegistrationDate));
				_rowSLabel.text = this.m__E000.Stats.OverallCounters._E021(CounterTag.LongestWinStreak).ToString();
				long num12 = this.m__E000.Stats.OverallCounters._E021(CounterTag.Killed);
				_killsLabel.text = num12.ToString();
				_kdRatioLabel.text = ((num9 <= 0) ? _E914._E000(21704) : string.Format(_E914._E000(86643), (float)num12 / (float)num9));
			}
		}
	}

	private string _E003(long _E000)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(_E000);
		return string.Format(_E914._E000(83748), timeSpan.TotalHours);
	}

	private string _E004(long _E000)
	{
		TimeSpan timeSpan = TimeSpan.FromSeconds(_E000);
		return string.Format(_E914._E000(86649), timeSpan.Minutes, timeSpan.Seconds);
	}

	private string _E005(int _E000)
	{
		DateTime dateTime = _E031._E000(_E000);
		TimeSpan timeSpan = DateTime.Now - dateTime;
		return string.Format(_E914._E000(83748), timeSpan.TotalDays / 30.0);
	}

	[CompilerGenerated]
	private void _E006(bool _E000)
	{
		_E002(_overallToggle, _E000);
	}

	[CompilerGenerated]
	private void _E007(bool _E000)
	{
		_E002(_pmcToggle, _E000);
	}

	[CompilerGenerated]
	private void _E008(bool _E000)
	{
		_E002(_scavToggle, _E000);
	}
}
