using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class ExitScreen : UIInputNode
{
	[SerializeField]
	private Button _quitButton;

	[SerializeField]
	private Button _cancelButton;

	private new Action m__E000;

	private Action m__E001;

	private void Awake()
	{
		_quitButton.onClick.AddListener(delegate
		{
			this.m__E000();
		});
		_cancelButton.onClick.AddListener(delegate
		{
			this.m__E001();
		});
	}

	public void _E000(Action _E000, Action _E001)
	{
		this.m__E000 = _E000;
		this.m__E001 = _E001;
		base.gameObject.SetActive(value: true);
	}

	public void _E001()
	{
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

	protected override void TranslateAxes(ref float[] axes)
	{
		axes = null;
	}

	protected override ECursorResult ShouldLockCursor()
	{
		return ECursorResult.ShowCursor;
	}

	[CompilerGenerated]
	private void _E002()
	{
		this.m__E000();
	}

	[CompilerGenerated]
	private void _E003()
	{
		this.m__E001();
	}
}
