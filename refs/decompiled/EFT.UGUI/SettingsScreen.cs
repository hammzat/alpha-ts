using System;
using System.Runtime.CompilerServices;
using EFT.UGUI.Settings;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class SettingsScreen : UIScreen
{
	[CompilerGenerated]
	private sealed class _E7FB
	{
		internal Action<GameSettings> _E000;

		internal Action _E001;

		internal _E6A1 _E002;

		internal SettingsScreen _E003;

		internal void _E000(GameSettings _E000)
		{
			_E003._E2D4();
			_E003.m__E002 = _E000;
			_E003.m__E001 = new GameSettings
			{
				Shared = _E003.m__E002.Shared._E020(),
				Local = _E003.m__E002.Local._E01D()
			};
			_E003.m__E001.Local._E000(_E003.m__E002.Local.LocationId);
			_E003._E000(_E003._controlsSettingsTabScreen.gameObject);
			_E003._controlsButton._E000 = true;
			_E003.m__E004 = this._E000;
			_E003.m__E005 = _E001;
			_E003._gameSettingsScreen._E000(_E003.m__E001, _E002);
			_E003._graphicsSettingsScreen._E000(_E003.m__E001);
			_E003._soundSettingsScreen._E000(_E003.m__E001);
			_E003._controlsSettingsTabScreen._E000(_E003.m__E001);
		}
	}

	[SerializeField]
	private UIAnimatedToggleSpawner _gameButton;

	[SerializeField]
	private UIAnimatedToggleSpawner _graphicsButton;

	[SerializeField]
	private UIAnimatedToggleSpawner _soundButton;

	[SerializeField]
	private UIAnimatedToggleSpawner _controlsButton;

	[SerializeField]
	private ToggleGroup _toggleGroup;

	[SerializeField]
	private UIButtonSpawner _saveButton;

	[SerializeField]
	private UIButtonSpawner _backButton;

	[SerializeField]
	private UIButtonSpawner _defaultButton;

	[SerializeField]
	private MessageWindow _messageWindow;

	[SerializeField]
	private GameSettingsTab _gameSettingsScreen;

	[SerializeField]
	private GraphicsSettingsTab _graphicsSettingsScreen;

	[SerializeField]
	private SoundSettingsTab _soundSettingsScreen;

	[SerializeField]
	private ControlSettingsTab _controlsSettingsTabScreen;

	private new GameObject m__E000;

	private GameSettings m__E001;

	private GameSettings m__E002;

	private Action<GameSettings> m__E003;

	private Action<GameSettings> m__E004;

	private Action m__E005;

	private void Awake()
	{
		_backButton.SpawnedObject.onClick.AddListener(delegate
		{
			this.m__E005();
		});
		_saveButton.SpawnedObject.onClick.AddListener(delegate
		{
			this.m__E001._E000(_E000: false);
			_gameSettingsScreen._E001();
			this.m__E004(this.m__E001);
		});
		_defaultButton.SpawnedObject.onClick.AddListener(delegate
		{
			if (!_messageWindow.isActiveAndEnabled)
			{
				_messageWindow._E000(new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f), _E914._E000(47062)._E000(), _E914._E000(88782)._E000(), delegate
				{
					_E572._E001(delegate
					{
						this.m__E003(GameSettings.Instance);
						_messageWindow._E003();
					});
				}, delegate
				{
					_messageWindow._E003();
				}, 0f);
			}
		});
		_gameButton.SpawnedObject.onValueChanged.AddListener(delegate(bool _E000)
		{
			if (_E000)
			{
				this._E000(_gameSettingsScreen.gameObject);
			}
		});
		_graphicsButton.SpawnedObject.onValueChanged.AddListener(delegate(bool _E000)
		{
			if (_E000)
			{
				this._E000(_graphicsSettingsScreen.gameObject);
			}
		});
		_soundButton.SpawnedObject.onValueChanged.AddListener(delegate(bool _E000)
		{
			if (_E000)
			{
				this._E000(_soundSettingsScreen.gameObject);
			}
		});
		_controlsButton.SpawnedObject.onValueChanged.AddListener(delegate(bool _E000)
		{
			if (_E000)
			{
				this._E000(_controlsSettingsTabScreen.gameObject);
			}
		});
	}

	private void _E000(GameObject _E000)
	{
		if (this.m__E000 != null)
		{
			this.m__E000.SetActive(value: false);
		}
		this.m__E000 = _E000;
		this.m__E000.SetActive(value: true);
		if (_messageWindow.isActiveAndEnabled)
		{
			_messageWindow._E003();
		}
	}

	public void _E001(_E6A1 _E000, Action<GameSettings> _E001, Action _E002)
	{
		this.m__E003 = delegate(GameSettings gameSettings)
		{
			_E2D4();
			this.m__E002 = gameSettings;
			this.m__E001 = new GameSettings
			{
				Shared = this.m__E002.Shared._E020(),
				Local = this.m__E002.Local._E01D()
			};
			this.m__E001.Local._E000(this.m__E002.Local.LocationId);
			this._E000(_controlsSettingsTabScreen.gameObject);
			_controlsButton._E000 = true;
			this.m__E004 = _E001;
			this.m__E005 = _E002;
			_gameSettingsScreen._E000(this.m__E001, _E000);
			_graphicsSettingsScreen._E000(this.m__E001);
			_soundSettingsScreen._E000(this.m__E001);
			_controlsSettingsTabScreen._E000(this.m__E001);
		};
		this.m__E003(GameSettings.Instance);
	}

	public override void Close()
	{
		_gameSettingsScreen.Close();
		_graphicsSettingsScreen.Close();
		_soundSettingsScreen.Close();
		_controlsSettingsTabScreen.Close();
		base.Close();
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		if (command == ECommand.Escape && _controlsSettingsTabScreen._E003)
		{
			this.m__E005();
			return ETranslateResult.BlockAll;
		}
		return ETranslateResult.Block;
	}

	protected override void TranslateAxes(ref float[] axes)
	{
		axes = null;
	}

	protected override ECursorResult ShouldLockCursor()
	{
		return ECursorResult.ShowCursor;
	}

	[CompilerGenerated]
	private void _E002()
	{
		this.m__E005();
	}

	[CompilerGenerated]
	private void _E003()
	{
		this.m__E001._E000(_E000: false);
		_gameSettingsScreen._E001();
		this.m__E004(this.m__E001);
	}

	[CompilerGenerated]
	private void _E004()
	{
		if (_messageWindow.isActiveAndEnabled)
		{
			return;
		}
		_messageWindow._E000(new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f), _E914._E000(47062)._E000(), _E914._E000(88782)._E000(), delegate
		{
			_E572._E001(delegate
			{
				this.m__E003(GameSettings.Instance);
				_messageWindow._E003();
			});
		}, delegate
		{
			_messageWindow._E003();
		}, 0f);
	}

	[CompilerGenerated]
	private void _E005(bool _E000)
	{
		if (_E000)
		{
			this._E000(_gameSettingsScreen.gameObject);
		}
	}

	[CompilerGenerated]
	private void _E006(bool _E000)
	{
		if (_E000)
		{
			this._E000(_graphicsSettingsScreen.gameObject);
		}
	}

	[CompilerGenerated]
	private void _E007(bool _E000)
	{
		if (_E000)
		{
			this._E000(_soundSettingsScreen.gameObject);
		}
	}

	[CompilerGenerated]
	private void _E008(bool _E000)
	{
		if (_E000)
		{
			this._E000(_controlsSettingsTabScreen.gameObject);
		}
	}

	[CompilerGenerated]
	private void _E009()
	{
		_E572._E001(delegate
		{
			this.m__E003(GameSettings.Instance);
			_messageWindow._E003();
		});
	}

	[CompilerGenerated]
	private void _E00A()
	{
		_messageWindow._E003();
	}

	[CompilerGenerated]
	private void _E00B()
	{
		this.m__E003(GameSettings.Instance);
		_messageWindow._E003();
	}
}
