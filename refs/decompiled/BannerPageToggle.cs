using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class BannerPageToggle : Toggle
{
	[CompilerGenerated]
	private sealed class _E76E
	{
		internal Action<MatchmakerBanner, bool> _E000;

		internal MatchmakerBanner _E001;

		internal BannerPageToggle _E002;

		internal void _E000(bool _E000)
		{
			this._E000(_E001, _E000);
			_E002._E001(_E000);
		}
	}

	[SerializeField]
	private Image _image;

	[SerializeField]
	private Sprite _onSprite;

	[SerializeField]
	private Sprite _offSprite;

	public void _E000(ToggleGroup _E000, MatchmakerBanner _E001, Action<MatchmakerBanner, bool> _E002)
	{
		base.group = _E000;
		onValueChanged.RemoveAllListeners();
		onValueChanged.AddListener(delegate(bool flag)
		{
			_E002(_E001, flag);
			this._E001(flag);
		});
	}

	public void _E001(bool _E000)
	{
		_image.sprite = ((!_E000) ? _offSprite : _onSprite);
	}
}
