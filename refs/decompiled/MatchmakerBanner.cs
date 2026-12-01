using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class MatchmakerBanner : UIElement
{
	[CompilerGenerated]
	private sealed class _E773
	{
		internal bool _E000;

		internal MatchmakerBanner _E001;

		internal void _E000()
		{
			_E001._bannerImageAnimator.SetBool(_E914._E000(48784), this._E000);
			_E001.m__E000 = this._E000;
		}
	}

	[SerializeField]
	private Animator _bannerImageAnimator;

	[SerializeField]
	private Image _bannerImage;

	[HideInInspector]
	public string BannerName;

	[HideInInspector]
	public string BannerDescription;

	private new bool m__E000;

	public void _E000(string _E000, string _E001, Sprite _E002)
	{
		BannerName = _E000;
		BannerDescription = _E001;
		_bannerImage.sprite = _E002;
	}

	public void _E001(bool _E000)
	{
		if (_E000)
		{
			base.gameObject.SetActive(value: true);
		}
		if (this.m__E000 == !_E000)
		{
			StartCoroutine(_E002(delegate
			{
				_bannerImageAnimator.SetBool(_E914._E000(48784), _E000);
				this.m__E000 = _E000;
			}));
		}
	}

	private IEnumerator _E002(Action _E000)
	{
		yield return new WaitForEndOfFrame();
		_E000();
	}
}
