using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class ButtonSpriteSwitcher : Button
{
	[CompilerGenerated]
	private sealed class _E812
	{
		internal Action _E000;

		internal void _E000()
		{
			this._E000();
		}
	}

	[SerializeField]
	private Image _image;

	[SerializeField]
	private Sprite _onSprite;

	[SerializeField]
	private Sprite _offSprite;

	public void _E000(Action _E000)
	{
		_image.sprite = _offSprite;
		base.onClick.AddListener(_E001);
		base.onClick.AddListener(delegate
		{
			_E000();
		});
	}

	private void _E001()
	{
		_image.sprite = ((!(_image.sprite == _offSprite)) ? _offSprite : _onSprite);
	}
}
