using System;
using UnityEngine;
using UnityEngine.UI;

public class FloatSlider : MonoBehaviour, _E827
{
	[SerializeField]
	private Slider _slider;

	[SerializeField]
	private InputField _valueInput;

	[SerializeField]
	private GameObject _notchTemplate;

	[SerializeField]
	private RectTransform _notchContainer;

	private Action<float> m__E000;

	private void Awake()
	{
		_slider.onValueChanged.AddListener(_E000);
	}

	private void _E000(float _E000)
	{
		_E000 = _E5BD._E006(_E000, 2);
		string text = _E000.ToString();
		if (_valueInput != null && _valueInput.text != text)
		{
			_valueInput.text = text;
		}
		if (_slider.value.ToString() != text)
		{
			_slider.value = _E000;
		}
		if (this.m__E000 != null)
		{
			this.m__E000(_E000);
		}
	}

	public void _E001(float _E000, float _E001)
	{
		_slider.minValue = _E000;
		_slider.maxValue = _E001;
	}

	public void _E2D1(float _E000, bool _E001 = true, float? _E002 = null, float? _E003 = null)
	{
		if (_slider.maxValue != 0f)
		{
			_E000 = ((!_E002.HasValue || !_E003.HasValue) ? Mathf.Clamp(_E000, 0f, _slider.maxValue) : Mathf.Clamp(_E000, _E002.Value, _E003.Value));
			this._E000(_E000);
		}
	}

	public void _E2D2(Action<float> _E000)
	{
		this.m__E000 = _E000;
	}

	public float _E2D3()
	{
		return _slider.value;
	}
}
