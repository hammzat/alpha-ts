using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class RestorePasswordScreen : UIScreen
{
	[SerializeField]
	private InputField _login;

	[SerializeField]
	private Button _acceptButton;

	[SerializeField]
	private Button _backButton;

	private new Action<string> m__E000;

	private Action m__E001;

	private void Awake()
	{
		_acceptButton.onClick.AddListener(delegate
		{
			this.m__E000(_login.text);
		});
		_backButton.onClick.AddListener(delegate
		{
			this.m__E001();
		});
	}

	public void _E000(Action<string> _E000, Action _E001)
	{
		this.m__E000 = _E000;
		this.m__E001 = _E001;
		base.gameObject.SetActive(value: true);
	}

	public void _E001()
	{
		_login.text = string.Empty;
		base.gameObject.SetActive(value: false);
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		if (command == ECommand.Escape)
		{
			this.m__E001();
			return ETranslateResult.BlockAll;
		}
		return ETranslateResult.Block;
	}

	[CompilerGenerated]
	private void _E002()
	{
		this.m__E000(_login.text);
	}

	[CompilerGenerated]
	private void _E003()
	{
		this.m__E001();
	}
}
