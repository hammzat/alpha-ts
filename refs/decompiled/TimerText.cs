using System;
using UnityEngine;
using UnityEngine.UI;

public class TimerText : MonoBehaviour
{
	[SerializeField]
	private Text _text;

	private DateTime m__E000;

	public void _E000(DateTime _E000)
	{
		base.gameObject.SetActive(value: true);
		this.m__E000 = _E000;
	}

	private void Update()
	{
		TimeSpan timeSpan = DateTime.Now - this.m__E000;
		_text.text = string.Format(_E914._E000(45254), (int)timeSpan.TotalMinutes, timeSpan.Seconds);
	}

	public void _E001()
	{
		base.gameObject.SetActive(value: false);
	}
}
