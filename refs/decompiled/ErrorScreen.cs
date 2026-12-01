using System;
using System.Collections;
using System.Runtime.CompilerServices;
using EFT.UGUI;
using UnityEngine;
using UnityEngine.UI;

public class ErrorScreen : UIElement
{
	[CompilerGenerated]
	private sealed class _E5ED
	{
		internal Action _E000;

		internal void _E000()
		{
			this._E000();
		}
	}

	[SerializeField]
	private Text _errorHeader;

	[SerializeField]
	private Text _errorDescription;

	[SerializeField]
	private UIButtonSpawner _retryButton;

	private new Action m__E000;

	private new Coroutine m__E001;

	private string m__E002 = string.Empty;

	private void Awake()
	{
		_retryButton.SpawnedObject.onClick.AddListener(delegate
		{
			this.m__E000();
			Close();
		});
	}

	internal void _E000(string _E000, string _E001, Action _E002, float _E003 = 0f, Action _E004 = null)
	{
		base._E000();
		this.m__E002 = _E001;
		(base.transform as RectTransform).anchoredPosition = Vector2.zero;
		this.m__E000 = _E002;
		_errorHeader.text = ((!string.IsNullOrEmpty(_E000)) ? _E000 : _E914._E000(34979));
		_errorDescription.text = _E001;
		if (this.m__E001 != null)
		{
			StopCoroutine(this.m__E001);
		}
		if (_E003 > 0f && _E004 != null)
		{
			this.m__E001 = StartCoroutine(this._E001(DateTime.Now.AddSeconds(_E003), delegate
			{
				_E004();
			}));
		}
	}

	private IEnumerator _E001(DateTime _E000, Action _E001)
	{
		while (DateTime.Now < _E000)
		{
			_errorDescription.text = this.m__E002 + _E914._E000(34988) + (int)(_E000 - DateTime.Now).TotalSeconds + _E914._E000(11596)._E000() + _E914._E000(7275);
			yield return null;
		}
		_E001();
	}

	[CompilerGenerated]
	private void _E002()
	{
		this.m__E000();
		Close();
	}
}
