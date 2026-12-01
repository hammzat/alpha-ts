using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class TimerPanel : MonoBehaviour
{
	private const int m__E000 = 10;

	[SerializeField]
	private Text _timerText;

	[SerializeField]
	private Color _defaultColor;

	[SerializeField]
	private Color _warningColor;

	private DateTime m__E001;

	private TimeSpan m__E002;

	private Coroutine m__E003;

	private Coroutine m__E004;

	private bool _E005;

	public void _E000(DateTime _E000)
	{
		Debug.Log(_E914._E000(49144) + _E000);
		this.m__E001 = _E000;
		_E003();
	}

	public void _E001()
	{
		if (this.m__E003 != null)
		{
			StopCoroutine(this.m__E003);
			this.m__E003 = null;
		}
		this.m__E003 = StartCoroutine(_E002());
	}

	private IEnumerator _E002()
	{
		if (!_E005)
		{
			Animator component = GetComponent<Animator>();
			component.SetBool(_E914._E000(47390), value: true);
			yield return new WaitForSeconds(3f);
			component.SetBool(_E914._E000(47390), value: false);
		}
	}

	private void _E003()
	{
		this.m__E002 = this.m__E001 - DateTime.Now;
		if (this.m__E002.Hours <= 0 && this.m__E002.Minutes <= 0 && this.m__E002.Seconds < 0)
		{
			return;
		}
		_timerText.text = string.Format(_E914._E000(49130), this.m__E002.Hours, this.m__E002.Minutes, this.m__E002.Seconds);
		if (this.m__E004 != null)
		{
			StopCoroutine(this.m__E004);
			this.m__E004 = null;
		}
		this.m__E004 = StartCoroutine(_E004(1f, _E003));
		_E005 = this.m__E002.Minutes < 10 && this.m__E002.Hours <= 0;
		if (_E005)
		{
			GetComponent<Animator>().SetBool(_E914._E000(47390), _E005);
			if (_timerText.color != _warningColor)
			{
				_timerText.color = _warningColor;
			}
		}
		else if (_timerText.color != _defaultColor)
		{
			_timerText.color = _defaultColor;
		}
	}

	private static IEnumerator _E004(float _E000, Action _E001)
	{
		yield return new WaitForSeconds(_E000);
		_E001();
	}
}
