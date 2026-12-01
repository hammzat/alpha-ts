using System;
using System.Collections;
using UnityEngine;

namespace EFT.UGUI;

public sealed class ProfileLoadingScreen : UIScreen
{
	[SerializeField]
	private RectTransform _loadingPanel;

	[SerializeField]
	private RectTransform _errorPanel;

	public new void _E000()
	{
		_E002(_E000: true);
	}

	public void _E001(Action _E000 = null)
	{
		_E002(_E000: false);
		if (_E000 != null)
		{
			StartCoroutine(_E003(_E000));
		}
	}

	private void _E002(bool _E000)
	{
		_E2D4(_E000: true);
		_loadingPanel.gameObject.SetActive(_E000);
		_errorPanel.gameObject.SetActive(!_E000);
	}

	private static IEnumerator _E003(Action _E000)
	{
		yield return new WaitForSeconds(6f);
		_E000();
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		return ETranslateResult.Block;
	}
}
