using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class IntSlider : MonoBehaviour, _E827
{
	[SerializeField]
	private Slider _slider;

	[SerializeField]
	private InputField _valueInput;

	[SerializeField]
	private GameObject _notchTemplate;

	[SerializeField]
	private GameObject _notchNotAvailableTemplate;

	[SerializeField]
	private RectTransform _notchContainer;

	private readonly List<GameObject> m__E000 = new List<GameObject>();

	private int m__E001;

	private int m__E002;

	private int m__E003;

	private void Awake()
	{
		_valueInput.characterValidation = InputField.CharacterValidation.Integer;
		_slider.onValueChanged.AddListener(_E000);
		_valueInput.onValueChanged.AddListener(_E001);
		_valueInput.onEndEdit.AddListener(delegate(string _E000)
		{
			if (!int.TryParse(_E000, out var result))
			{
				_valueInput.text = this.m__E001.ToString();
			}
			else if ((float)result < _slider.minValue)
			{
				_valueInput.text = _slider.minValue.ToString();
			}
			else if ((float)result > _slider.maxValue)
			{
				_valueInput.text = _slider.maxValue.ToString();
			}
		});
	}

	private void _E000(float _E000)
	{
		_E2D1((int)_E000);
	}

	private void _E001(string _E000)
	{
		if (int.TryParse(_E000, out var result))
		{
			result = result + this.m__E002 - 1;
			_E2D1(result);
		}
	}

	private void _E002()
	{
		foreach (GameObject item in this.m__E000)
		{
			UnityEngine.Object.DestroyImmediate(item);
		}
		this.m__E000.Clear();
	}

	public void _E003(int _E000, int _E001, int _E002, int _E003, int _E004)
	{
		_slider.minValue = _E000;
		_slider.maxValue = _E001;
		this.m__E002 = _E002;
		this.m__E003 = _E003;
		this._E002();
		for (int i = 0; i < _E001 - _E000; i++)
		{
			GameObject gameObject = null;
			gameObject = ((this.m__E002 - 1 > i || i > this.m__E003) ? UnityEngine.Object.Instantiate(_notchNotAvailableTemplate) : UnityEngine.Object.Instantiate(_notchTemplate));
			gameObject.transform.SetParent(_notchContainer, worldPositionStays: false);
			gameObject.SetActive(value: true);
			this.m__E000.Add(gameObject);
		}
		_E2D1(_E004);
	}

	public void _E2D1(float _E000, bool _E001 = true, float? _E002 = null, float? _E003 = null)
	{
		if (_E000 < (float)this.m__E002)
		{
			_E000 = this.m__E002;
		}
		if (_E000 > (float)this.m__E003)
		{
			_E000 = this.m__E003;
		}
		string text = (_E000 - (float)this.m__E002 + 1f).ToString();
		if (text != _valueInput.text)
		{
			_valueInput.text = text;
		}
		if (!Mathf.Approximately(_slider.value, _E000))
		{
			_slider.value = _E000;
		}
		this.m__E001 = (int)_E000;
	}

	public void _E2D2(Action<float> _E000)
	{
	}

	public float _E2D3()
	{
		return this.m__E001 - this.m__E002 + 1;
	}

	[CompilerGenerated]
	private void _E004(string _E000)
	{
		if (!int.TryParse(_E000, out var result))
		{
			_valueInput.text = this.m__E001.ToString();
		}
		else if ((float)result < _slider.minValue)
		{
			_valueInput.text = _slider.minValue.ToString();
		}
		else if ((float)result > _slider.maxValue)
		{
			_valueInput.text = _slider.maxValue.ToString();
		}
	}
}
