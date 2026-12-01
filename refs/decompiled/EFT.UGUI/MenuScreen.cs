using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class MenuScreen : UIScreen
{
	public enum Menu
	{
		Play,
		Player,
		PlayerNoStash,
		Trade,
		Mail,
		Wiki,
		Settings,
		Exit,
		Logout,
		HideScreen
	}

	[CompilerGenerated]
	private sealed class _E7D9
	{
		internal Action _E000;

		internal MenuScreen _E001;

		internal void _E000()
		{
			_E001.m__E003.gameObject.SetActive(value: false);
			this._E000();
		}
	}

	[CompilerGenerated]
	private sealed class _E7DA
	{
		internal Action<Menu> _E000;

		internal MenuScreen _E001;

		internal void _E000()
		{
			_E001._E2D4();
			_E001.m__E003._E001();
			_E001.m__E002 = this._E000;
		}
	}

	[SerializeField]
	private UIButtonSpawner _playButton;

	[SerializeField]
	private UIButtonSpawner _playerButton;

	[SerializeField]
	private UIButtonSpawner _noStashPlayerButton;

	[SerializeField]
	private UIButtonSpawner _tradeButton;

	[SerializeField]
	private UIButtonSpawner _exitButton;

	[SerializeField]
	private UIButtonSpawner _disconnectButton;

	[SerializeField]
	private Button _logoutButton;

	[SerializeField]
	private UIButtonSpawner _hideScreenButton;

	[SerializeField]
	private GameObject _warningGameObject;

	[SerializeField]
	private GameObject _alphaWarningGameObject;

	[SerializeField]
	private Text _alphaWarningLabel;

	private new Action m__E000;

	private Action m__E001;

	private Action<Menu> m__E002;

	private EnvironmentUI m__E003;

	private MenuChatBar m__E004;

	private DateTime m__E005;

	private bool m__E006;

	public Action OwnerOnLeaveGameEvent;

	[CompilerGenerated]
	private bool m__E007;

	internal new bool _E000
	{
		[CompilerGenerated]
		get
		{
			return this.m__E007;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E007 = value;
		}
	}

	internal void _E000(bool _E000)
	{
		_tradeButton.gameObject.SetActive(!_E000);
		_playerButton.gameObject.SetActive(!_E000);
		_alphaWarningGameObject.SetActive(!_E000);
		_alphaWarningLabel.text = ((!this.m__E006) ? _E914._E000(85998)._E000() : _E914._E000(86015)._E000());
		_warningGameObject.SetActive(_E000);
	}

	internal void _E001(EnvironmentUI _E000, MenuChatBar _E001, bool _E002)
	{
		this.m__E004 = _E001;
		this.m__E003 = _E000;
		this.m__E006 = _E002;
		_playButton.SpawnedObject.onClick.RemoveAllListeners();
		_playerButton.SpawnedObject.onClick.RemoveAllListeners();
		_noStashPlayerButton.SpawnedObject.onClick.RemoveAllListeners();
		_disconnectButton.SpawnedObject.onClick.RemoveAllListeners();
		_tradeButton.SpawnedObject.onClick.RemoveAllListeners();
		_exitButton.SpawnedObject.onClick.RemoveAllListeners();
		_logoutButton.onClick.RemoveAllListeners();
		_hideScreenButton.SpawnedObject.onClick.RemoveAllListeners();
		this.m__E004._E000 = null;
		this.m__E004._E001 = null;
		_playButton.SpawnedObject.onClick.AddListener(delegate
		{
			_E004(Menu.Play);
		});
		_playerButton.SpawnedObject.onClick.AddListener(delegate
		{
			_E004(Menu.Player);
		});
		_noStashPlayerButton.SpawnedObject.onClick.AddListener(delegate
		{
			_E004(Menu.PlayerNoStash);
		});
		_disconnectButton.SpawnedObject.onClick.AddListener(delegate
		{
			OwnerOnLeaveGameEvent();
		});
		_tradeButton.SpawnedObject.onClick.AddListener(delegate
		{
			_E004(Menu.Trade);
		});
		_exitButton.SpawnedObject.onClick.AddListener(delegate
		{
			_E004(Menu.Exit);
		});
		_logoutButton.onClick.AddListener(delegate
		{
			_E004(Menu.Logout);
		});
		_hideScreenButton.SpawnedObject.onClick.AddListener(_E007);
		MenuChatBar menuChatBar = this.m__E004;
		menuChatBar._E000 = (Action)Delegate.Combine(menuChatBar._E000, (Action)delegate
		{
			_E004(Menu.Wiki);
		});
		MenuChatBar menuChatBar2 = this.m__E004;
		menuChatBar2._E001 = (Action)Delegate.Combine(menuChatBar2._E001, (Action)delegate
		{
			_E004(Menu.Settings);
		});
	}

	internal void _E002(bool _E000)
	{
		this.m__E004.gameObject.SetActive(_E000);
	}

	internal void _E003(Action _E000)
	{
		this.m__E003.gameObject.SetActive(value: true);
		this.m__E003._E000();
		_E2B7();
		this.m__E001 = delegate
		{
			this.m__E003.gameObject.SetActive(value: false);
			_E000();
		};
	}

	private void _E004(Menu _E000)
	{
		this.m__E002(_E000);
	}

	internal void _E005(bool _E000)
	{
		this._E000 = _E000;
		_playButton.gameObject.SetActive(!_E000);
		_playerButton.gameObject.SetActive(!_E000);
		_tradeButton.gameObject.SetActive(!_E000);
		_logoutButton.gameObject.SetActive(!_E000);
		_exitButton.gameObject.SetActive(!_E000);
		_disconnectButton.gameObject.SetActive(_E000);
		_hideScreenButton.gameObject.SetActive(_E000);
		_noStashPlayerButton.gameObject.SetActive(value: false);
	}

	public void _E006(Action<Menu> _E000)
	{
		this.m__E000 = delegate
		{
			_E2D4();
			this.m__E003._E001();
			this.m__E002 = _E000;
		};
		this.m__E000();
	}

	public override void _E2B7()
	{
		if (this.m__E000 != null)
		{
			this.m__E000();
		}
		if (this.m__E002 != null)
		{
			_E006(this.m__E002);
		}
	}

	public void _E007()
	{
		if (this.m__E001 != null)
		{
			this.m__E001();
		}
		_E002(_E000: false);
		Close();
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		if (command == ECommand.ToggleInventory && !this._E000)
		{
			_E004(Menu.Player);
			return ETranslateResult.BlockAll;
		}
		if (command == ECommand.Escape && this._E000)
		{
			_E007();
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
	private void _E008()
	{
		_E004(Menu.Play);
	}

	[CompilerGenerated]
	private void _E009()
	{
		_E004(Menu.Player);
	}

	[CompilerGenerated]
	private void _E00A()
	{
		_E004(Menu.PlayerNoStash);
	}

	[CompilerGenerated]
	private void _E00B()
	{
		OwnerOnLeaveGameEvent();
	}

	[CompilerGenerated]
	private void _E00C()
	{
		_E004(Menu.Trade);
	}

	[CompilerGenerated]
	private void _E00D()
	{
		_E004(Menu.Exit);
	}

	[CompilerGenerated]
	private void _E00E()
	{
		_E004(Menu.Logout);
	}

	[CompilerGenerated]
	private void _E00F()
	{
		_E004(Menu.Wiki);
	}

	[CompilerGenerated]
	private void _E010()
	{
		_E004(Menu.Settings);
	}
}
