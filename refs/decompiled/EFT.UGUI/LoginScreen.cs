using System;
using System.Runtime.CompilerServices;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UGUI;

public class LoginScreen : UIScreen
{
	[SerializeField]
	private InputField _loginInput;

	[SerializeField]
	private InputField _passwordInput;

	[SerializeField]
	private Toggle _passwordToggle;

	[SerializeField]
	private Text _errorLabel;

	[SerializeField]
	private UIButtonSpawner _nextButton;

	[SerializeField]
	private UIButtonSpawner _exitButton;

	[SerializeField]
	private GameObject BlockPanel;

	private new Action<string, string, bool, Action<string, double>> m__E000;

	private Action m__E001;

	private Action m__E002;

	private Action m__E003;

	private string m__E004;

	[CompilerGenerated]
	private static UnityAction m__E005;

	private void Awake()
	{
		_nextButton.SpawnedObject.onClick.AddListener(delegate
		{
			_nextButton.gameObject.SetActive(value: false);
			_exitButton.gameObject.SetActive(value: false);
			_E002();
		});
		_exitButton.SpawnedObject.onClick.AddListener(delegate
		{
			Application.Quit();
		});
	}

	public new void _E000()
	{
		BlockPanel.SetActive(value: true);
	}

	public void _E001(string _E000, string _E001, bool _E002, Action<string, string, bool, Action<string, double>> _E003, Action _E004, Action _E005, Action _E006)
	{
		_E2B7();
		_loginInput.text = _E000 ?? string.Empty;
		this.m__E004 = _E001;
		_passwordInput.text = _E001 ?? string.Empty;
		_passwordToggle.isOn = _E002;
		this.m__E000 = _E003;
		this.m__E001 = _E004;
		this.m__E002 = _E005;
		this.m__E003 = _E006;
		_errorLabel.text = string.Empty;
		BlockPanel.SetActive(value: false);
	}

	public void _E002()
	{
		if (this.m__E004 != _passwordInput.text)
		{
			this.m__E004 = _passwordInput.text;
			using MD5 mD = MD5.Create();
			this.m__E004 = _E67E._E003(mD, this.m__E004);
		}
		this.m__E000(_loginInput.text, this.m__E004, _passwordToggle.isOn, _E006);
	}

	public override void _E2B7()
	{
		base._E2B7();
		_nextButton.gameObject.SetActive(value: true);
		_exitButton.gameObject.SetActive(value: true);
	}

	public void _E003()
	{
		this.m__E001();
	}

	public void _E004()
	{
		this.m__E002();
	}

	public void _E005()
	{
		this.m__E003();
	}

	public void _E006(string _E000, double _E001)
	{
		_nextButton.gameObject.SetActive(value: true);
		_exitButton.gameObject.SetActive(value: true);
		BlockPanel.SetActive(value: false);
		_errorLabel.text = _E000._E000() + _E007(_E001);
	}

	private static string _E007(double _E000)
	{
		if (_E000 == 0.0)
		{
			return string.Empty;
		}
		DateTime dateTime = new DateTime(1970, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc).AddSeconds(_E000).ToLocalTime();
		return string.Concat(_E914._E000(12001), _E914._E000(84823)._E000(), _E914._E000(24357), dateTime, _E914._E000(12001), _E914._E000(84814)._E000());
	}

	private void Update()
	{
		if ((Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Return)) && !string.IsNullOrEmpty(_loginInput.text) && !string.IsNullOrEmpty(_passwordInput.text) && this.m__E000 != null)
		{
			_E002();
		}
		else if (Input.GetKeyDown(KeyCode.Tab))
		{
			if (_loginInput.isFocused)
			{
				_passwordInput.Select();
			}
			else if (_passwordInput.isFocused)
			{
				_loginInput.Select();
			}
		}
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
	private void _E008()
	{
		_nextButton.gameObject.SetActive(value: false);
		_exitButton.gameObject.SetActive(value: false);
		_E002();
	}

	[CompilerGenerated]
	private static void _E009()
	{
		Application.Quit();
	}
}
