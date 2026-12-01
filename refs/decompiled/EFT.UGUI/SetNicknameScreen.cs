using System;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class SetNicknameScreen : UIScreen
{
	private new const float m__E000 = 0.2f;

	[SerializeField]
	private Text _headerLabel;

	[SerializeField]
	private InputField _nicknameInput;

	[SerializeField]
	private LocalizedText _usedSymbolsCount;

	[SerializeField]
	private UIButtonSpawner _nextButton;

	[SerializeField]
	private Color _outOfRangeColor;

	[SerializeField]
	private Color _defaultColor;

	[SerializeField]
	private CanvasGroup _canvasGroup;

	private Action<string> m__E001;

	private void Awake()
	{
		_nextButton.SpawnedObject.onClick.AddListener(_E002);
		_nicknameInput.onValueChanged.AddListener(delegate(string _E000)
		{
			_E001(string.Empty);
			Regex regex = new Regex(_E914._E000(83107));
			if (!regex.IsMatch(_E000) && _E000.Length > 0)
			{
				_nicknameInput.text = _E000.Remove(_E000.Length - 1);
				_E001(_E914._E000(83090)._E000());
				StartCoroutine(_nicknameInput.textComponent._E002(0.2f, _defaultColor, _outOfRangeColor));
				StartCoroutine(_nicknameInput.textComponent._E002(0.2f, _outOfRangeColor, _defaultColor));
			}
			if (_nicknameInput.text.Length < 3)
			{
				_E001(_E914._E000(83080)._E000());
			}
			if (_E000.Length >= _nicknameInput.characterLimit)
			{
				StartCoroutine(_usedSymbolsCount._E002(0.2f, _defaultColor, _outOfRangeColor));
				StartCoroutine(_usedSymbolsCount._E002(0.2f, _outOfRangeColor, _defaultColor));
			}
			_usedSymbolsCount._E001(_E914._E000(83148) + _nicknameInput.text.Length + _E914._E000(833) + _nicknameInput.characterLimit + _E914._E000(45905));
		});
	}

	public void _E000(string _E000, Action<string> _E001)
	{
		_E2B7();
		if (string.IsNullOrEmpty(_nicknameInput.text))
		{
			_nicknameInput.text = _E000;
		}
		_usedSymbolsCount._E001(_E914._E000(83148) + _nicknameInput.text.Length + _E914._E000(833) + _nicknameInput.characterLimit + _E914._E000(45905));
		this.m__E001 = _E001;
	}

	public void _E001(string _E000)
	{
		_headerLabel.text = _E000;
	}

	private void _E002()
	{
		this.m__E001(_nicknameInput.text);
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		return ETranslateResult.Block;
	}

	[CompilerGenerated]
	private void _E003(string _E000)
	{
		_E001(string.Empty);
		Regex regex = new Regex(_E914._E000(83107));
		if (!regex.IsMatch(_E000) && _E000.Length > 0)
		{
			_nicknameInput.text = _E000.Remove(_E000.Length - 1);
			_E001(_E914._E000(83090)._E000());
			StartCoroutine(_nicknameInput.textComponent._E002(0.2f, _defaultColor, _outOfRangeColor));
			StartCoroutine(_nicknameInput.textComponent._E002(0.2f, _outOfRangeColor, _defaultColor));
		}
		if (_nicknameInput.text.Length < 3)
		{
			_E001(_E914._E000(83080)._E000());
		}
		if (_E000.Length >= _nicknameInput.characterLimit)
		{
			StartCoroutine(_usedSymbolsCount._E002(0.2f, _defaultColor, _outOfRangeColor));
			StartCoroutine(_usedSymbolsCount._E002(0.2f, _outOfRangeColor, _defaultColor));
		}
		_usedSymbolsCount._E001(_E914._E000(83148) + _nicknameInput.text.Length + _E914._E000(833) + _nicknameInput.characterLimit + _E914._E000(45905));
	}
}
