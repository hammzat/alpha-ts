using System;
using EFT;
using UnityEngine;
using UnityEngine.UI;

public class BattleUIPanelDeath : BattleUIPanel
{
	[SerializeField]
	private Text _nickname;

	[SerializeField]
	private Text _time;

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
	private BattleUIPanelExitTrigger _battleUiPanelExitTrigger;

	private new Coroutine m__E000;

	public void _E000(string _E000, ExitStatus _E001, TimeSpan _E002)
	{
		base._E000();
		_battleUiPanelExitTrigger.Close();
		this.m__E000 = StaticManager._E003(Co_ShowInfoPanel(1f, 0.8f));
		_nickname.text = _E000;
		_time.text = string.Format(_E914._E000(47417), _E002.Minutes, _E002.Seconds);
		_survivedPanel.SetActive(_E001 == ExitStatus.Survived);
		_leftPanel.SetActive(_E001 == ExitStatus.Left);
		_missingPanel.SetActive(_E001 == ExitStatus.MissingInAction);
		_killedPanel.SetActive(_E001 == ExitStatus.Killed);
		_runnerPanel.SetActive(_E001 == ExitStatus.Runner);
	}

	protected void StopShowingPanel()
	{
		StaticManager._E004(this.m__E000);
	}

	public override void Close()
	{
		base.Close();
		StopShowingPanel();
	}
}
