using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class LocalizedText : Text
{
	[SerializeField]
	private string _unformattedString;

	public string localizationKey;

	private object[] m__E000;

	public string LocalizationKey
	{
		get
		{
			return localizationKey;
		}
		set
		{
			localizationKey = value;
			_E000();
		}
	}

	protected override void OnEnable()
	{
		base.OnEnable();
		if (Application.isPlaying)
		{
			_E000();
		}
	}

	internal void _E000()
	{
		if (!string.IsNullOrEmpty(_E794._E001._E002(localizationKey)))
		{
			_unformattedString = _E794._E001._E002(localizationKey);
			if (this.m__E000 != null)
			{
				_E001(this.m__E000);
			}
			else
			{
				text = _unformattedString;
			}
		}
	}

	internal void _E001(params object[] _E000)
	{
		this.m__E000 = _E000;
		if (!string.IsNullOrEmpty(_unformattedString))
		{
			text = string.Format(_unformattedString, _E000);
		}
		else
		{
			Debug.LogWarning(_E914._E000(48843));
		}
	}
}
