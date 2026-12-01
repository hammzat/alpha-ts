using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Utilities;
using EFT.UGUI;
using UnityEngine;

public class MenuChatBar : UIElement
{
	[CompilerGenerated]
	private sealed class _E7D8
	{
		internal Action _E000;

		internal void _E000(float _E000)
		{
			if (_E000 > 0f)
			{
				this._E000();
			}
		}
	}

	[SerializeField]
	private Animator _animator;

	[SerializeField]
	private UpdatableToggle _handbookToggle;

	[SerializeField]
	private UpdatableToggle _settingsToggle;

	[SerializeField]
	private List<LocalizedText> _localizedTextList;

	internal new Action _E000;

	internal new Action _E001;

	private List<UIElement> m__E002;

	private bool _E003;

	private void Start()
	{
		_E000(_settingsToggle, delegate
		{
			this._E001();
		});
		_E000(_handbookToggle, delegate
		{
			this._E000();
		});
	}

	private void _E000(_E827 _E000, Action _E001)
	{
		_E000._E2D2(delegate(float num)
		{
			if (num > 0f)
			{
				_E001();
			}
		});
	}

	[CompilerGenerated]
	private new void _E001()
	{
		this._E001();
	}

	[CompilerGenerated]
	private void _E002()
	{
		this._E000();
	}
}
