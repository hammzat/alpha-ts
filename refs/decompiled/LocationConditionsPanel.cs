using System;
using UnityEngine;
using UnityEngine.UI;

public class LocationConditionsPanel : MonoBehaviour
{
	[SerializeField]
	private Text _currentTime;

	[SerializeField]
	private Image _weatherIcon;

	[SerializeField]
	public Toggle _amToggle;

	[SerializeField]
	public Toggle _pmToggle;

	private Coroutine m__E000;

	private _E6A1 m__E001;

	private bool m__E002;

	private DateTime _E000 => this.m__E001.GetCurrentLocationTime;

	public void _E000(DateTime _E000, EWeatherType _E001)
	{
		base.gameObject.SetActive(_E001 != EWeatherType.None);
		if (base.gameObject.activeSelf)
		{
			this.m__E001 = null;
			if (_pmToggle != null)
			{
				_pmToggle.isOn = true;
			}
			_weatherIcon.sprite = Resources.Load<Sprite>(_E914._E000(85594) + _E001);
			_currentTime.text = string.Format(_E914._E000(85577), _E000);
		}
	}

	public void _E001(_E6A1 _E000, EWeatherType _E001)
	{
		base.gameObject.SetActive(_E001 != EWeatherType.None);
		if (base.gameObject.activeSelf)
		{
			_weatherIcon.sprite = Resources.Load<Sprite>(_E914._E000(85594) + _E001);
			this.m__E001 = _E000;
			_E002();
			if (_amToggle != null && _pmToggle != null)
			{
				int hours = this._E000.TimeOfDay.Hours;
				this.m__E002 = hours >= 13 && (hours <= 24 || hours <= 0);
				_amToggle.isOn = !this.m__E002;
				_pmToggle.isOn = this.m__E002;
			}
		}
	}

	private void Update()
	{
		_E002();
	}

	private void _E002()
	{
		if (this.m__E001 != null)
		{
			_currentTime.text = string.Format(_E914._E000(85577), this._E000);
		}
	}
}
