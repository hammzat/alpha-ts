using System;
using System.Collections;
using System.Runtime.CompilerServices;
using EFT;
using EFT.UGUI;
using UnityEngine;
using UnityEngine.UI;

public class ReconnectionScreen : UIInputNode
{
	[CompilerGenerated]
	private sealed class _E7EB
	{
		internal ReconnectionScreen _E000;

		internal Action _E001;

		internal Action _E002;

		internal Profile _E003;

		internal _E18C._E18D _E004;

		internal MatchMakerSideSelectionScreen.ESideType _E005;

		internal Action _E006;

		internal Action _E007;

		internal Action _E008;

		internal void _E000()
		{
			this._E000.Close();
			this._E001();
		}

		internal void _E001()
		{
			MonoBehaviourSingleton<EnvironmentUI>.Instance._E002();
			this._E000.Close();
			this._E002();
		}

		internal void _E002()
		{
			this._E000._E001(this._E003, _E004, _E005, _E006, _E007, delegate
			{
				this._E000.Close();
				_E008();
			});
		}

		internal void _E003()
		{
			this._E000.Close();
			_E008();
		}
	}

	[CompilerGenerated]
	private sealed class _E7EC
	{
		internal Action _E000;

		internal Action _E001;

		internal Action _E002;

		internal void _E000()
		{
			if (this._E000 != null)
			{
				this._E000();
			}
		}

		internal void _E001()
		{
			if (this._E001 != null)
			{
				this._E001();
			}
		}

		internal void _E002()
		{
			this._E002();
		}
	}

	[SerializeField]
	private LocalizedText _timeLeftLabel;

	[SerializeField]
	private UIButtonSpawner _reconnectButton;

	[SerializeField]
	private UIButtonSpawner _backButton;

	[SerializeField]
	private GameObject _redHoverObject;

	[SerializeField]
	private Text _reconnectDescription;

	[SerializeField]
	private UIButtonSpawner _exitButton;

	[SerializeField]
	private Text _locationName;

	[SerializeField]
	private Text _locationDescription;

	[SerializeField]
	private PlayerLevelPanel _levelPanel;

	[SerializeField]
	private GameObject _savageImage;

	[SerializeField]
	private PlayerModelView _playerModelView;

	[SerializeField]
	private GameObject _leavingProgressGameObject;

	private new float m__E000 = 150f;

	private DateTime m__E001;

	public static Action _E000(Profile _E000, Action _E001, Action _E002, Action _E003, _E18C._E18D _E004, MatchMakerSideSelectionScreen.ESideType _E005)
	{
		ReconnectionScreen reconnectionScreen = MonoBehaviourSingleton<CommonUI>.Instance.ReconnectionScreen;
		Action action = ((_E001 != null) ? ((Action)delegate
		{
			reconnectionScreen.Close();
			_E001();
		}) : null);
		Action action2 = ((_E002 != null) ? ((Action)delegate
		{
			MonoBehaviourSingleton<EnvironmentUI>.Instance._E002();
			reconnectionScreen.Close();
			_E002();
		}) : null);
		return delegate
		{
			reconnectionScreen._E001(_E000, _E004, _E005, action, action2, delegate
			{
				reconnectionScreen.Close();
				_E003();
			});
		};
	}

	private void _E001(Profile _E000, _E18C._E18D _E001, MatchMakerSideSelectionScreen.ESideType _E002, Action _E003, Action _E004, Action _E005)
	{
		_E2B7();
		_levelPanel._E000(_E000.Info.Level);
		if (_E002 == MatchMakerSideSelectionScreen.ESideType.Savage)
		{
			_savageImage.SetActive(value: true);
		}
		else
		{
			_savageImage.SetActive(value: false);
			_playerModelView._E000(_E000);
			UI._E000(_playerModelView);
		}
		_locationName.text = ((_E001 == null) ? _E914._E000(85556) : (_E001._Id + _E914._E000(1105)))._E000();
		_locationDescription.text = ((_E001 == null) ? _E914._E000(85556) : (_E001._Id + _E914._E000(1115)))._E000();
		this.m__E001 = DateTime.Now.AddSeconds(this.m__E000);
		StartCoroutine(this._E002());
		_reconnectButton.SpawnedObject.gameObject.SetActive(_E004 != null);
		_backButton.SpawnedObject.gameObject.SetActive(_E003 != null);
		_reconnectButton.SpawnedObject.onClick.AddListener(delegate
		{
			if (_E004 != null)
			{
				_E004();
			}
		});
		_backButton.SpawnedObject.onClick.AddListener(delegate
		{
			if (_E003 != null)
			{
				_E003();
			}
		});
		_exitButton.SpawnedObject.onClick.AddListener(delegate
		{
			_E005();
		});
	}

	public override void Close()
	{
		_reconnectButton.SpawnedObject.onClick.RemoveAllListeners();
		_exitButton.SpawnedObject.onClick.RemoveAllListeners();
		_backButton.SpawnedObject.onClick.RemoveAllListeners();
		base.Close();
	}

	private IEnumerator _E002()
	{
		while (true)
		{
			TimeSpan timeSpan = this.m__E001 - DateTime.Now;
			timeSpan = ((!(timeSpan.TotalSeconds < 0.0)) ? timeSpan : new TimeSpan(0L));
			_timeLeftLabel._E001(string.Format(_E914._E000(47417), (int)timeSpan.TotalMinutes, timeSpan.Seconds));
			yield return null;
		}
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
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
}
