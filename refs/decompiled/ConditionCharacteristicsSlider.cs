using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class ConditionCharacteristicsSlider : UIElement
{
	[SerializeField]
	private Image _border;

	[SerializeField]
	private Image _currentDurabilityImage;

	[SerializeField]
	private Image _selectedDurabilityImage;

	[SerializeField]
	private Image _maximumDirabilityImage;

	[SerializeField]
	private Image _maximumDurabilityRemovedImage;

	[SerializeField]
	private Slider _durabilitySlider;

	[SerializeField]
	private Text _durabilityLabel;

	[SerializeField]
	private Button _maximumSliderValueButton;

	[SerializeField]
	private Color _criticalColor;

	[SerializeField]
	private Color _defaultColor;

	private new float m__E000;

	private new int m__E001 = 100;

	public Action<float> OnSliderValueChangedEvent;

	private _E353 m__E002;

	private _E353 m__E003;

	private _E6A5 m__E004;

	private new float _E000 => Mathf.InverseLerp(0f, this.m__E001, this.m__E002.Base());

	private new float _E001 => Mathf.InverseLerp(0f, this.m__E001, this.m__E003.Base());

	public float RealCurrentDurability => this._E000 * (float)this.m__E001;

	public float Value => (!(this.m__E000 > 0f)) ? 0f : (this.m__E000 * 100f);

	public float MaxDurabilityChangePrediction => this.m__E004.Info.repair.quality * this.m__E003.Base() / 100f;

	private void Awake()
	{
		_durabilitySlider.onValueChanged.AddListener(_E002);
		_maximumSliderValueButton.onClick.AddListener(delegate
		{
			_durabilitySlider.value = _durabilitySlider.maxValue;
		});
	}

	public void _E000(_E353 _E000, _E353 _E001, int _E002)
	{
		this.m__E002 = _E000;
		this.m__E003 = _E001;
		this.m__E001 = _E002;
	}

	public void _E001(_E6A5 _E000)
	{
		this.m__E004 = _E000;
		_E003();
		_durabilitySlider.value = _durabilitySlider.maxValue;
	}

	private void _E002(float _E000)
	{
		this.m__E000 = _E000;
		_E003(_E000: false);
		if (OnSliderValueChangedEvent != null)
		{
			OnSliderValueChangedEvent(_E000);
		}
	}

	public void _E003(bool _E000 = true)
	{
		if (_E000)
		{
			_currentDurabilityImage.rectTransform.anchorMax = new Vector2(this._E000, 0.5f);
			_maximumDirabilityImage.rectTransform.anchorMax = new Vector2(this._E001, 0.5f);
			(_durabilitySlider.transform as RectTransform).anchorMin = new Vector2(0.01f + this._E000, 0.5f);
			(_durabilitySlider.transform as RectTransform).anchorMax = new Vector2(this._E001 - MaxDurabilityChangePrediction / (float)this.m__E001, 0.5f);
			_durabilitySlider.minValue = 0.001f;
			_durabilitySlider.maxValue = (this._E001 * (float)this.m__E001 - RealCurrentDurability - MaxDurabilityChangePrediction) / 100f;
			_maximumDurabilityRemovedImage.rectTransform.anchorMin = new Vector2(this._E000 + _durabilitySlider.maxValue * 100f / (float)this.m__E001, 0.5f);
			_maximumDurabilityRemovedImage.rectTransform.anchorMax = new Vector2(this._E001, 0.5f);
			bool flag = _durabilitySlider.maxValue < _durabilitySlider.minValue;
			if (flag)
			{
				_durabilitySlider.maxValue = 0f;
				_durabilitySlider.minValue = 0f;
				_durabilitySlider.value = 0f;
			}
			_durabilitySlider.gameObject.SetActive(!flag);
		}
		_selectedDurabilityImage.rectTransform.anchorMin = new Vector2(this._E000 / (float)this.m__E001, 0.5f);
		_selectedDurabilityImage.rectTransform.anchorMax = new Vector2(this._E000 + this.m__E000 * 100f / (float)this.m__E001, 0.5f);
		_durabilityLabel.text = Math.Round(RealCurrentDurability, 1) + _E914._E000(833) + Math.Round(this._E001 * (float)this.m__E001, 1) + string.Format(_E914._E000(46293), this.m__E001);
	}

	public void _E004(bool _E000)
	{
		Color color = ((!_E000) ? _defaultColor : _criticalColor);
		_durabilityLabel.color = color;
		_border.color = color;
		_currentDurabilityImage.color = color;
	}

	public void _E005(bool _E000)
	{
		_durabilitySlider.interactable = !_E000;
	}

	[CompilerGenerated]
	private void _E006()
	{
		_durabilitySlider.value = _durabilitySlider.maxValue;
	}
}
