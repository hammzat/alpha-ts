using System;
using UnityEngine;
using UnityEngine.UI;

public class MatchmakerFinalCountdown : UIScreen
{
	[SerializeField]
	private Text _time;

	[SerializeField]
	private PlayerNamePanel _namePanel;

	private new DateTime m__E000;

	public void _E000(string _E000, DateTime _E001)
	{
		_E2D4();
		this.m__E000 = _E001;
		_namePanel._E000(_E000);
	}

	private void Update()
	{
		TimeSpan timeSpan = this.m__E000 - DateTime.Now;
		timeSpan = ((!(timeSpan.TotalSeconds < 0.0)) ? timeSpan : new TimeSpan(0L));
		_time.text = string.Format(_E914._E000(85815), (int)timeSpan.TotalMinutes, timeSpan.Seconds, timeSpan.Milliseconds);
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		return ETranslateResult.Block;
	}
}
