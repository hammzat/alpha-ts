using System;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class HealthParameterPanel : MonoBehaviour
{
	[SerializeField]
	private Text _currentValue;

	[SerializeField]
	private Text _maxValue;

	[SerializeField]
	private Image _glow;

	[SerializeField]
	private Color _warningColor;

	private Color m__E000;

	private void Awake()
	{
		this.m__E000 = _currentValue.color;
	}

	public void _E000(_E49A _E000, float _E001, int _E002)
	{
		_currentValue.text = Math.Round(_E000.CurrentValue, _E002).ToString(CultureInfo.InvariantCulture);
		_maxValue.text = _E914._E000(833) + (int)_E000.MaxValue;
		if (_E001 > 0f)
		{
			bool flag = (float)(int)_E000.CurrentValue <= _E001;
			_currentValue.color = ((!flag) ? this.m__E000 : _warningColor);
			if (_glow != null && _glow.gameObject.activeSelf != flag)
			{
				_glow.gameObject.SetActive(flag);
			}
		}
	}
}
