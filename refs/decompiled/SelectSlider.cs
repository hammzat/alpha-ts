using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class SelectSlider : MonoBehaviour, _E827
{
	[SerializeField]
	private Slider _slider;

	[SerializeField]
	private Text _valueText;

	[SerializeField]
	private GameObject _notchTemplate;

	[SerializeField]
	private RectTransform _notchContainer;

	private string[] m__E000;

	private Action<float> m__E001;

	private readonly List<GameObject> m__E002 = new List<GameObject>();

	internal float _E000 => _slider.value;

	private void Awake()
	{
		_slider.onValueChanged.AddListener(delegate(float _E000)
		{
			_E2D1((int)_E000);
		});
		_slider.wholeNumbers = true;
	}

	private void _E000()
	{
		foreach (GameObject item in this.m__E002)
		{
			UnityEngine.Object.DestroyImmediate(item);
		}
		this.m__E002.Clear();
	}

	public void _E001(string[] _E000)
	{
		this.m__E000 = _E000;
		_slider.maxValue = _E000.Length - 1;
		this._E000();
		for (int i = 0; i < _E000.Length - 1; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(_notchTemplate);
			gameObject.transform.SetParent(_notchContainer, worldPositionStays: false);
			gameObject.SetActive(value: true);
			this.m__E002.Add(gameObject);
		}
	}

	public void _E2D1(float _E000, bool _E001 = true, float? _E002 = null, float? _E003 = null)
	{
		if (this.m__E000 != null && this.m__E000.Length != 0)
		{
			_E000 = ((!_E002.HasValue || !_E003.HasValue) ? Mathf.Clamp(_E000, 0f, this.m__E000.Length - 1) : Mathf.Clamp(_E000, _E002.Value, _E003.Value));
			_slider._E001(_E000, _E001);
			this._E002(this.m__E000[(int)_E000]);
			if (this.m__E001 != null && _E001)
			{
				this.m__E001(_E000);
			}
		}
	}

	internal void _E002(string _E000)
	{
		_valueText.text = _E000;
	}

	public void _E2D2(Action<float> _E000)
	{
		this.m__E001 = _E000;
	}

	public float _E2D3()
	{
		return _slider.value;
	}

	[CompilerGenerated]
	private void _E003(float _E000)
	{
		_E2D1((int)_E000);
	}
}
