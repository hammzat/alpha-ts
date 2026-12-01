using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace EFT.UGUI;

public class RegistrationScreen : MonoBehaviour
{
	public enum Step
	{
		Registration,
		UserAgreement,
		GameConditions,
		Nickname,
		Character,
		LastStep
	}

	public enum ErrorType
	{
		None,
		Unknown,
		NotEqual,
		Empty,
		LoginExist,
		ForbiddenPassword
	}

	private UnityAction m__E000;

	private UnityAction m__E001;

	[SerializeField]
	private InputField _login;

	[SerializeField]
	private InputField _password;

	[SerializeField]
	private InputField _confirm;

	[SerializeField]
	private Text _errorText;

	[SerializeField]
	private GameObject BlockPanel;

	[SerializeField]
	private GameObject _firstStep;

	[SerializeField]
	private GameObject _secondStep;

	[SerializeField]
	private GameObject _thirdStep;

	[SerializeField]
	private GameObject _fourthStep;

	[SerializeField]
	private GameObject _fifthStep;

	[SerializeField]
	private GameObject _sixthStep;

	private Dictionary<Step, GameObject> m__E002;

	[SerializeField]
	private Button _acceptButton;

	private void Awake()
	{
		this.m__E002 = new Dictionary<Step, GameObject>
		{
			{
				Step.Registration,
				_firstStep
			},
			{
				Step.UserAgreement,
				_secondStep
			},
			{
				Step.GameConditions,
				_thirdStep
			},
			{
				Step.Nickname,
				_fourthStep
			},
			{
				Step.Character,
				_fifthStep
			},
			{
				Step.LastStep,
				_sixthStep
			}
		};
		_acceptButton.onClick.AddListener(_E000);
	}

	private void _E000()
	{
		_E004(ErrorType.None);
		BlockPanel.SetActive(value: true);
		if (_password.text.Equals(_confirm.text))
		{
			_acceptButton.gameObject.SetActive(value: false);
		}
		else
		{
			_E004(ErrorType.NotEqual);
		}
	}

	public void _E001(Action<string, string, Action<ErrorType>> _E000, Action _E001, Action _E002)
	{
		_E004(ErrorType.None);
		BlockPanel.SetActive(value: false);
		base.gameObject.SetActive(value: true);
	}

	public void _E002()
	{
		base.gameObject.SetActive(value: false);
	}

	private void _E003(Step _E000)
	{
		foreach (GameObject value in this.m__E002.Values)
		{
			value.SetActive(value: false);
		}
		this.m__E002[_E000].SetActive(value: true);
	}

	private void _E004(ErrorType _E000)
	{
		BlockPanel.SetActive(value: false);
		switch (_E000)
		{
		case ErrorType.None:
			_errorText.text = string.Empty;
			break;
		case ErrorType.Unknown:
			_errorText.text = _E794._E001._E002(_E914._E000(82538));
			break;
		case ErrorType.ForbiddenPassword:
			_errorText.text = _E794._E001._E002(_E914._E000(82517));
			break;
		case ErrorType.Empty:
			_errorText.text = _E794._E001._E002(_E914._E000(28520));
			break;
		case ErrorType.NotEqual:
			_errorText.text = _E794._E001._E002(_E914._E000(82507));
			break;
		case ErrorType.LoginExist:
			_errorText.text = _E794._E001._E002(_E914._E000(82482));
			break;
		}
	}
}
