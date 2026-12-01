using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.UGUI;
using UnityEngine;
using UnityEngine.UI;

public class SessionResultExitStatus : UIScreen
{
	[SerializeField]
	private UIButtonSpawner _nextButton;

	[SerializeField]
	private PlayerLevelPanel _levelPanel;

	[SerializeField]
	private PlayerNamePanel _namePanel;

	[SerializeField]
	private PlayerModelView _playerModelView;

	[SerializeField]
	private GameObject _survivedPanel;

	[SerializeField]
	private GameObject _leftPanel;

	[SerializeField]
	private GameObject _missingPanel;

	[SerializeField]
	private GameObject _killedPanel;

	[SerializeField]
	private GameObject _runnerPanel;

	[SerializeField]
	private GameObject _warningPanel;

	[SerializeField]
	private LocalizedText _warningCaption;

	[SerializeField]
	private Text _warningDescription;

	[SerializeField]
	private Text _raidTime;

	[SerializeField]
	private Text _experience;

	private new Action m__E000;

	private void Awake()
	{
		_nextButton.SpawnedObject.onClick.AddListener(delegate
		{
			this.m__E000();
		});
	}

	public void _E000(Profile _E000, ExitStatus _E001, TimeSpan _E002, int _E003, Action _E004)
	{
		_E2D4();
		_levelPanel._E000(_E000.Info.Level);
		_namePanel._E000(_E000.Info.Nickname);
		_playerModelView._E000(_E000);
		UI._E000(_playerModelView);
		_survivedPanel.SetActive(_E001 == ExitStatus.Survived);
		_leftPanel.SetActive(_E001 == ExitStatus.Left);
		_missingPanel.SetActive(_E001 == ExitStatus.MissingInAction);
		_killedPanel.SetActive(_E001 == ExitStatus.Killed);
		_runnerPanel.SetActive(_E001 == ExitStatus.Runner);
		_warningPanel.SetActive(_E001 != ExitStatus.Survived);
		switch (_E001)
		{
		case ExitStatus.Left:
			_warningCaption.text = _E914._E000(82495)._E000();
			_warningDescription.text = _E914._E000(82669)._E000();
			break;
		case ExitStatus.Killed:
		case ExitStatus.MissingInAction:
			_warningCaption.text = _E914._E000(82574)._E000();
			_warningDescription.text = _E914._E000(82723)._E000();
			break;
		case ExitStatus.Runner:
			_warningCaption.text = _E914._E000(82896)._E000();
			_warningDescription.text = _E914._E000(82858)._E000();
			break;
		}
		_raidTime.text = string.Format(_E914._E000(81986), _E002.Minutes, _E002.Seconds);
		_experience.text = _E003._E000();
		this.m__E000 = _E004;
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		return ETranslateResult.Block;
	}

	[CompilerGenerated]
	private void _E001()
	{
		this.m__E000();
	}
}
