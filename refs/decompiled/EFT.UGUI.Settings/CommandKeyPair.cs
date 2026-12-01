using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI.Settings;

public class CommandKeyPair : MonoBehaviour
{
	[SerializeField]
	private Text _commandName;

	[SerializeField]
	private Button _keyButton;

	[SerializeField]
	private Text _keyName;

	private GameSettings.KeyGroup m__E000;

	internal Action _E001;

	internal Action _E002;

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
		if (this._E001 != null)
		{
			this._E001();
		}
		GameSettings.InputSource inputSource = null;
		while (inputSource == null)
		{
			inputSource = GameSettings.InputSource._E001();
			yield return null;
		}
		this.m__E000.variants[0] = inputSource;
		if (this._E002 != null)
		{
			this._E002();
		}
		_keyName.text = inputSource.ToString();
	}

	public void _E001(GameSettings.KeyGroup _E000)
	{
		if (_E000 == null)
		{
			throw new ArgumentNullException(_E914._E000(83254));
		}
		this.m__E000 = _E000;
		_commandName.text = this.m__E000.keyName.ToString()._E000();
		_keyName.text = this.m__E000.variants[0].ToString();
	}

	[CompilerGenerated]
	private void _E002()
	{
		StartCoroutine(_E000());
	}
}
