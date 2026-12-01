using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class NicknameInputStartScreen : UIScreen
{
	private new const int m__E000 = 13;

	private Action<string> m__E001;

	private Action<Action<bool, string>, string> m__E002;

	[SerializeField]
	private InputField _nicknameInputField;

	[SerializeField]
	private Button _acceptButton;

	[SerializeField]
	private Text _inputTextLength;

	[SerializeField]
	private Text _message;

	[SerializeField]
	private Text _errorMessage;

	[SerializeField]
	private Image _errorPanel;

	private void Awake()
	{
		_nicknameInputField.onValueChanged.AddListener(delegate
		{
			_inputTextLength.text = string.Format(_E794._E001._E002(_E914._E000(85266)).ToLower(), _nicknameInputField.text.Length, 13);
			_errorPanel.gameObject.SetActive(value: false);
			this.m__E002(_E001, _nicknameInputField.text);
		});
		_acceptButton.onClick.AddListener(delegate
		{
			this.m__E001(_nicknameInputField.text);
		});
	}

	public void _E000(Action<string> _E000, Action<Action<bool, string>, string> _E001)
	{
		_nicknameInputField.characterLimit = 13;
		this.m__E001 = _E000;
		this.m__E002 = _E001;
		base.gameObject.SetActive(value: true);
	}

	private void _E001(bool _E000, string _E001)
	{
		_errorPanel.gameObject.SetActive(value: false);
		if (_nicknameInputField.text != _E001)
		{
			this.m__E002(this._E001, _nicknameInputField.text);
		}
		else if (!_E000)
		{
			_errorPanel.gameObject.SetActive(value: true);
			_errorMessage.text = _E794._E001._E002(_E914._E000(85285));
		}
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		return ETranslateResult.Block;
	}

	[CompilerGenerated]
	private void _E002(string _E000)
	{
		_inputTextLength.text = string.Format(_E794._E001._E002(_E914._E000(85266)).ToLower(), _nicknameInputField.text.Length, 13);
		_errorPanel.gameObject.SetActive(value: false);
		this.m__E002(_E001, _nicknameInputField.text);
	}

	[CompilerGenerated]
	private void _E003()
	{
		this.m__E001(_nicknameInputField.text);
	}
}
