using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class StepSlider : MonoBehaviour, _E827
{
	[CompilerGenerated]
	private sealed class _E82A
	{
		internal int _E000;

		internal int _E000(int _E000, int _E001)
		{
			return (Math.Abs(_E000 - this._E000) >= Math.Abs(_E001 - this._E000)) ? _E001 : _E000;
		}
	}

	[SerializeField]
	private Slider _slider;

	[SerializeField]
	private InputField _valueInput;

	[SerializeField]
	private GameObject _notchTemplate;

	[SerializeField]
	private RectTransform _notchContainer;

	private readonly List<GameObject> m__E000 = new List<GameObject>();

	private readonly List<int> m__E001 = new List<int>();

	private int m__E002;

	private int m__E003;

	private int m__E004;

	private int m__E005;

	private void Awake()
	{
		_slider.onValueChanged.AddListener(delegate(float _E000)
		{
			int num = this.m__E001[(int)_slider.value - 1];
			if (this.m__E005 != num)
			{
				_E004(num, _E000);
			}
		});
		_valueInput.onValueChanged.AddListener(delegate(string _E000)
		{
			if (int.TryParse(_E000, out var result) && this.m__E005 != result)
			{
				_E004(result, _E003(this.m__E001, result));
				_valueInput.text = result.ToString();
			}
		});
		_valueInput.onEndEdit.AddListener(delegate(string _E000)
		{
			if (!int.TryParse(_E000, out var result))
			{
				_valueInput.text = _E2D3().ToString();
			}
			else if (result < this.m__E002)
			{
				_valueInput.text = this.m__E002.ToString();
			}
			else if (result > this.m__E003)
			{
				_valueInput.text = this.m__E003.ToString();
			}
		});
	}

	public void _E000(int _E000, int _E001, int _E002)
	{
		Reset();
		int num = 24;
		this.m__E004 = StepSlider._E002((decimal)_E001 / (decimal)num);
		if (_E001 / this.m__E004 < num)
		{
			num = StepSlider._E002((decimal)_E001 / (decimal)this.m__E004);
		}
		bool flag = this.m__E004 == 1;
		for (int i = (flag ? 1 : 0); i < num; i++)
		{
			this._E001(this.m__E004 * i);
		}
		this.m__E001.Add(StepSlider._E002(_E001));
		_slider.minValue = 1f;
		_slider.maxValue = ((!flag) ? (num + 1) : num);
		this.m__E002 = _E000;
		this.m__E003 = _E001;
		_E004(_E002, _E003(this.m__E001, _E002));
	}

	private void _E001(int _E000)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(_notchTemplate);
		gameObject.transform.SetParent(_notchContainer, worldPositionStays: false);
		gameObject.SetActive(value: true);
		this.m__E000.Add(gameObject);
		this.m__E001.Add(_E002(_E000));
	}

	private static int _E002(decimal _E000)
	{
		if (_E000 <= 0m)
		{
			_E000 = 1m;
		}
		return (int)Math.Ceiling(_E000);
	}

	private int _E003(IList<int> _E000, int _E001)
	{
		if (_E001 >= this.m__E003)
		{
			return _E000.Count;
		}
		int item = _E000.Aggregate((int num, int num2) => (Math.Abs(num - _E001) >= Math.Abs(num2 - _E001)) ? num2 : num);
		return _E000.IndexOf(item);
	}

	private void _E004(int _E000, float _E001)
	{
		if (_E001 < _slider.minValue)
		{
			_E001 = _slider.minValue;
		}
		if (_E001 > _slider.maxValue)
		{
			_E001 = _slider.maxValue;
		}
		if (_slider.value != _E001)
		{
			_E2D1(_E001);
		}
		if (_E000 < this.m__E002)
		{
			_E000 = this.m__E002;
		}
		if (_E000 > this.m__E003)
		{
			_E000 = this.m__E003;
		}
		if (this.m__E005 != _E000)
		{
			this.m__E005 = _E000;
			if (_valueInput.text != this.m__E005.ToString())
			{
				_valueInput.text = this.m__E005.ToString();
			}
		}
	}

	public void _E2D1(float _E000, bool _E001 = true, float? _E002 = null, float? _E003 = null)
	{
		_slider.value = _E000;
	}

	public void _E2D2(Action<float> _E000)
	{
	}

	public float _E2D3()
	{
		return this.m__E005;
	}

	private void Reset()
	{
		foreach (GameObject item in this.m__E000)
		{
			UnityEngine.Object.DestroyImmediate(item);
		}
		this.m__E000.Clear();
		this.m__E001.Clear();
	}

	[CompilerGenerated]
	private void _E005(float _E000)
	{
		int num = this.m__E001[(int)_slider.value - 1];
		if (this.m__E005 != num)
		{
			_E004(num, _E000);
		}
	}

	[CompilerGenerated]
	private void _E006(string _E000)
	{
		if (int.TryParse(_E000, out var result) && this.m__E005 != result)
		{
			_E004(result, _E003(this.m__E001, result));
			_valueInput.text = result.ToString();
		}
	}

	[CompilerGenerated]
	private void _E007(string _E000)
	{
		if (!int.TryParse(_E000, out var result))
		{
			_valueInput.text = _E2D3().ToString();
		}
		else if (result < this.m__E002)
		{
			_valueInput.text = this.m__E002.ToString();
		}
		else if (result > this.m__E003)
		{
			_valueInput.text = this.m__E003.ToString();
		}
	}
}
