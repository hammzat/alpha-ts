using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Utilities;
using EFT.UGUI;
using UnityEngine;

public class MatchmakerOfflineRaid : UIScreen
{
	[CompilerGenerated]
	private sealed class _E7D6
	{
		internal Action<bool, bool, bool> _E000;

		internal Action _E001;

		internal MatchmakerOfflineRaid _E002;

		internal void _E000()
		{
			_E002._E000(_E002._offlineModeToggle.isOn);
			_E002._E2D4();
			_E002.m__E000 = this._E000;
			_E002.m__E001 = _E001;
		}
	}

	[SerializeField]
	private UpdatableToggle _offlineModeToggle;

	[SerializeField]
	private UpdatableToggle _botsEnabledToggle;

	[SerializeField]
	private UpdatableToggle _randomWeatherToggle;

	[SerializeField]
	private List<CanvasGroup> _canvasGroups;

	[SerializeField]
	private UIButtonSpawner _nextButtonSpawner;

	[SerializeField]
	private UIButtonSpawner _backButtonSpawner;

	private new Action<bool, bool, bool> m__E000;

	private Action m__E001;

	private Action m__E002;

	private void Awake()
	{
		_offlineModeToggle.onValueChanged.AddListener(_E000);
		_nextButtonSpawner.SpawnedObject.onClick.AddListener(delegate
		{
			this.m__E000(_offlineModeToggle.isOn, _botsEnabledToggle.isOn, _randomWeatherToggle.isOn);
		});
		_backButtonSpawner.SpawnedObject.onClick.AddListener(delegate
		{
			this.m__E001();
		});
	}

	private void _E000(bool _E000)
	{
		if (!_E000)
		{
			_botsEnabledToggle.isOn = false;
			_randomWeatherToggle.isOn = false;
		}
		else
		{
			_randomWeatherToggle.isOn = true;
		}
		foreach (CanvasGroup canvasGroup in _canvasGroups)
		{
			canvasGroup.interactable = _E000;
			canvasGroup.alpha = ((!_E000) ? 0.3f : 1f);
		}
	}

	public void _E001(Action _E000, Action<bool, bool, bool> _E001)
	{
		this.m__E002 = delegate
		{
			this._E000(_offlineModeToggle.isOn);
			_E2D4();
			this.m__E000 = _E001;
			this.m__E001 = _E000;
		};
		this.m__E002();
	}

	public override void _E2B7()
	{
		base._E2B7();
		this.m__E002();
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
	private void _E002()
	{
		this.m__E000(_offlineModeToggle.isOn, _botsEnabledToggle.isOn, _randomWeatherToggle.isOn);
	}

	[CompilerGenerated]
	private void _E003()
	{
		this.m__E001();
	}
}
