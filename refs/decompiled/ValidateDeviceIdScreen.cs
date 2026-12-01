using System;
using System.Runtime.CompilerServices;
using EFT.UGUI;
using UnityEngine;
using UnityEngine.UI;

public class ValidateDeviceIdScreen : UIScreen
{
	[SerializeField]
	public InputField _deviceIdInputField;

	[SerializeField]
	public Text _errorLabel;

	[SerializeField]
	public UIButtonSpawner _nextButton;

	[SerializeField]
	public UIButtonSpawner _cancelButton;

	private new Action<string> m__E000;

	private Action m__E001;

	private void Awake()
	{
		_nextButton.SpawnedObject.onClick.AddListener(delegate
		{
			_nextButton.gameObject.SetActive(value: false);
			_E001();
		});
		_cancelButton.SpawnedObject.onClick.AddListener(delegate
		{
			_E2D5();
			this.m__E001();
		});
		_deviceIdInputField.onValueChanged.AddListener(delegate(string _E000)
		{
			_deviceIdInputField.text = _E000.ToUpper();
		});
	}

	public void _E000(Action _E000, Action<string> _E001)
	{
		_deviceIdInputField.text = string.Empty;
		_E002(string.Empty);
		_E2B7();
		this.m__E001 = _E000;
		this.m__E000 = _E001;
	}

	public void _E001()
	{
		this.m__E000(_deviceIdInputField.text);
	}

	public override void _E2B7()
	{
		base._E2B7();
		_nextButton.gameObject.SetActive(value: true);
	}

	public void _E002(string _E000)
	{
		_nextButton.gameObject.SetActive(value: true);
		_errorLabel.text = _E000;
	}

	private void Update()
	{
		if ((Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter)) && !string.IsNullOrEmpty(_deviceIdInputField.text) && this.m__E000 != null)
		{
			_E001();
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
	private void _E003()
	{
		_nextButton.gameObject.SetActive(value: false);
		_E001();
	}

	[CompilerGenerated]
	private void _E004()
	{
		_E2D5();
		this.m__E001();
	}

	[CompilerGenerated]
	private void _E005(string _E000)
	{
		_deviceIdInputField.text = _E000.ToUpper();
	}
}
