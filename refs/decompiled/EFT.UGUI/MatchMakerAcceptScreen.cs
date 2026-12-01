using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class MatchMakerAcceptScreen : UIScreen
{
	[CompilerGenerated]
	private sealed class _E7CF
	{
		internal Action<string, EMatchingType> _E000;

		internal Action _E001;

		internal _E6A1 _E002;

		internal _E18C._E18D _E003;

		internal bool _E004;

		internal MatchMakerSideSelectionScreen.ESideType _E005;

		internal MatchMakerAcceptScreen _E006;

		internal void _E000()
		{
			_E006._E2D4();
			_E006.m__E001 = this._E000;
			_E006.m__E002 = this._E001;
			Profile profile = this._E002.Profile;
			_E5DC weather = this._E002.Weather;
			_E006._playersRaidReadyPanel._E000(this._E002, profile.Id, _E003.Id, delegate(EMatchingType _E000)
			{
				_E006._acceptButton.SpawnedObject.gameObject.SetActive(_E000 == EMatchingType.GroupLeader || _E000 == EMatchingType.Single);
			}, delegate(_E187._E18B _E000)
			{
				_E006.m__E001(_E000._id, EMatchingType.GroupPlayer);
			});
			if (_E004)
			{
				_E006._acceptButton.SpawnedObject.gameObject.SetActive(value: true);
				_E006._playersRaidReadyPanel.Close();
			}
			_E006._locationName.text = (_E003._Id + _E914._E000(1105))._E000();
			_E006._warningPanel._E000(_E003.Rules);
			_E006._levelPanel._E000(profile.Info.Level);
			_E006._namePanel._E000(profile.Info.Nickname, _E005);
			if (_E005 == MatchMakerSideSelectionScreen.ESideType.Savage)
			{
				_E006._savageImage.SetActive(value: true);
			}
			else
			{
				_E006._savageImage.SetActive(value: false);
				_E006._playerModelView._E000(profile);
				_E006.UI._E000(_E006._playerModelView);
			}
			if (_E003.Id == _E914._E000(60923))
			{
				_E006._conditions._E000(new DateTime(2016, 8, 4, 15, 28, 0), EWeatherType.ClearDay);
			}
			else if (_E003.Id == _E914._E000(85878) || _E003.Id == _E914._E000(85887) || _E003.Id == _E914._E000(85863))
			{
				_E006._conditions._E001(this._E002, _E5DE._E000(weather));
			}
			else
			{
				_E006._conditions._E001(null, EWeatherType.None);
			}
		}

		internal void _E001(EMatchingType _E000)
		{
			_E006._acceptButton.SpawnedObject.gameObject.SetActive(_E000 == EMatchingType.GroupLeader || _E000 == EMatchingType.Single);
		}

		internal void _E002(_E187._E18B _E000)
		{
			_E006.m__E001(_E000._id, EMatchingType.GroupPlayer);
		}
	}

	[SerializeField]
	private PlayersRaidReadyPanel _playersRaidReadyPanel;

	[SerializeField]
	private UIButtonSpawner _acceptButton;

	[SerializeField]
	private UIButtonSpawner _backButton;

	[SerializeField]
	private Text _locationName;

	[SerializeField]
	private PlayerLevelPanel _levelPanel;

	[SerializeField]
	private PlayerNamePanel _namePanel;

	[SerializeField]
	private LocationWarningPanel _warningPanel;

	[SerializeField]
	private PlayerModelView _playerModelView;

	[SerializeField]
	private LocationConditionsPanel _conditions;

	[SerializeField]
	private Camera _playerModelViewCamera;

	[SerializeField]
	private GameObject _savageImage;

	[SerializeField]
	private Image _preview;

	private new Action m__E000;

	private Action<string, EMatchingType> m__E001;

	private Action m__E002;

	private new string _E000 => _playersRaidReadyPanel.GroupId;

	private void Awake()
	{
		_acceptButton.SpawnedObject.onClick.AddListener(delegate
		{
			bool flag = string.IsNullOrEmpty(this._E000);
			this.m__E001(this._E000, (!flag) ? EMatchingType.GroupLeader : EMatchingType.Single);
			if (flag)
			{
				_E001();
			}
		});
		_backButton.SpawnedObject.onClick.AddListener(delegate
		{
			this.m__E002();
			_E001();
		});
	}

	public void _E000(_E6A1 _E000, MatchMakerSideSelectionScreen.ESideType _E001, _E18C._E18D _E002, bool _E003, Action<string, EMatchingType> _E004, Action _E005)
	{
		this.m__E000 = delegate
		{
			_E2D4();
			this.m__E001 = _E004;
			this.m__E002 = _E005;
			Profile profile = _E000.Profile;
			_E5DC weather = _E000.Weather;
			_playersRaidReadyPanel._E000(_E000, profile.Id, _E002.Id, delegate(EMatchingType eMatchingType)
			{
				_acceptButton.SpawnedObject.gameObject.SetActive(eMatchingType == EMatchingType.GroupLeader || eMatchingType == EMatchingType.Single);
			}, delegate(_E187._E18B obj)
			{
				this.m__E001(obj._id, EMatchingType.GroupPlayer);
			});
			if (_E003)
			{
				_acceptButton.SpawnedObject.gameObject.SetActive(value: true);
				_playersRaidReadyPanel.Close();
			}
			_locationName.text = (_E002._Id + _E914._E000(1105))._E000();
			_warningPanel._E000(_E002.Rules);
			_levelPanel._E000(profile.Info.Level);
			_namePanel._E000(profile.Info.Nickname, _E001);
			if (_E001 == MatchMakerSideSelectionScreen.ESideType.Savage)
			{
				_savageImage.SetActive(value: true);
			}
			else
			{
				_savageImage.SetActive(value: false);
				_playerModelView._E000(profile);
				UI._E000(_playerModelView);
			}
			if (_E002.Id == _E914._E000(60923))
			{
				_conditions._E000(new DateTime(2016, 8, 4, 15, 28, 0), EWeatherType.ClearDay);
			}
			else if (_E002.Id == _E914._E000(85878) || _E002.Id == _E914._E000(85887) || _E002.Id == _E914._E000(85863))
			{
				_conditions._E001(_E000, _E5DE._E000(weather));
			}
			else
			{
				_conditions._E001(null, EWeatherType.None);
			}
		};
		this.m__E000();
	}

	public override void _E2B7()
	{
		base._E2B7();
		this.m__E000();
	}

	public override void Close()
	{
		base.Close();
		_playersRaidReadyPanel.Close();
	}

	private void _E001()
	{
		_playersRaidReadyPanel._E009();
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		if (command == ECommand.Escape)
		{
			this.m__E002();
			return ETranslateResult.BlockAll;
		}
		return ETranslateResult.Block;
	}

	[CompilerGenerated]
	private void _E002()
	{
		bool flag = string.IsNullOrEmpty(this._E000);
		this.m__E001(this._E000, (!flag) ? EMatchingType.GroupLeader : EMatchingType.Single);
		if (flag)
		{
			_E001();
		}
	}

	[CompilerGenerated]
	private void _E003()
	{
		this.m__E002();
		_E001();
	}
}
