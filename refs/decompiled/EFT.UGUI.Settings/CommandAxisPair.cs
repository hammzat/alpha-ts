using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI.Settings;

public class CommandAxisPair : MonoBehaviour
{
	[SerializeField]
	private Text _commandName;

	[SerializeField]
	private Button _keyButton;

	[SerializeField]
	private Text _keyName;

	private GameSettings.AxisGroup m__E000;

	private bool m__E001;

	internal Action _E002;

	internal Action _E003;

	private void Awake()
	{
		_keyButton.onClick.AddListener(delegate
		{
			StartCoroutine(_E000());
		});
	}

	private IEnumerator _E000()
	{
		_keyName.text = _E914._E000(83271)._E000();
		if (this._E002 != null)
		{
			this._E002();
		}
		GameSettings.InputSource inputSource = null;
		while (inputSource == null)
		{
			inputSource = GameSettings.InputSource._E001();
			yield return null;
		}
		if (this.m__E001)
		{
			this.m__E000.pairs[0].positive = inputSource;
		}
		else
		{
			this.m__E000.pairs[0].negative = inputSource;
		}
		if (this._E002 != null)
		{
			this._E002();
		}
		_keyName.text = inputSource.ToString();
	}

	public void _E001(GameSettings.AxisGroup _E000, bool _E001)
	{
		if (_E000 == null)
		{
			throw new ArgumentNullException(_E914._E000(83301));
		}
		this.m__E000 = _E000;
		this.m__E001 = _E001;
		GameSettings.InputSource inputSource = ((!_E001) ? _E000.pairs[0].negative : _E000.pairs[0].positive);
		_commandName.text = string.Concat(_E000.axisName, (!_E001) ? _E914._E000(83289) : _E914._E000(83283))._E000();
		_keyName.text = inputSource.ToString();
	}

	[CompilerGenerated]
	private void _E002()
	{
		StartCoroutine(_E000());
	}
}
