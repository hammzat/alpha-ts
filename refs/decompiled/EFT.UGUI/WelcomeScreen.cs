using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.UGUI;

public class WelcomeScreen : UIScreen
{
	[SerializeField]
	private UIButtonSpawner _acceptButton;

	[SerializeField]
	private GameObject _loadingCaption;

	[SerializeField]
	private List<LocalizedText> _localizedTextList;

	[SerializeField]
	private UIAnimatedToggleSpawner _englishToggle;

	[SerializeField]
	private UIAnimatedToggleSpawner _russianToggle;

	[SerializeField]
	private CanvasGroup _canvasGroup;

	private new Action m__E000;

	private void Awake()
	{
		_E002(_E000: true, ELocale.En);
		_englishToggle.SpawnedObject.onValueChanged.AddListener(delegate(bool _E000)
		{
			_E002(_E000, ELocale.En);
		});
		_russianToggle.SpawnedObject.onValueChanged.AddListener(delegate(bool _E000)
		{
			_E002(_E000, ELocale.Ru);
		});
		_englishToggle._E000 = true;
		_acceptButton.SpawnedObject.onClick.AddListener(delegate
		{
			_E572._E004(GameSettings.Instance);
			this.m__E000();
		});
	}

	public void _E000(Action _E000)
	{
		_E2B7();
		this.m__E000 = _E000;
	}

	public void _E001(bool _E000)
	{
		_loadingCaption.SetActive(!_E000);
		_acceptButton.gameObject.SetActive(_E000);
	}

	private void _E002(bool _E000, ELocale _E001)
	{
		if (!_E000)
		{
			return;
		}
		GameSettings.Instance.Shared.Culture = _E001;
		if (_E794._E001 != null)
		{
			_E794._E001._E000 = _E001;
		}
		foreach (LocalizedText localizedText in _localizedTextList)
		{
			localizedText._E000();
		}
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		return ETranslateResult.Block;
	}

	[CompilerGenerated]
	private void _E003(bool _E000)
	{
		_E002(_E000, ELocale.En);
	}

	[CompilerGenerated]
	private void _E004(bool _E000)
	{
		_E002(_E000, ELocale.Ru);
	}

	[CompilerGenerated]
	private void _E005()
	{
		_E572._E004(GameSettings.Instance);
		this.m__E000();
	}
}
