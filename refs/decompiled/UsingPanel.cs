using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UsingPanel : UIElement
{
	[SerializeField]
	private Text _caption;

	[SerializeField]
	private Text _itemName;

	[SerializeField]
	private Image _progressBarImage;

	[SerializeField]
	private Color _defaultColor;

	[SerializeField]
	private Color _examineColor;

	private new DateTime m__E000;

	private new DateTime m__E001;

	private Coroutine m__E002;

	private _E474 m__E003;

	public void _E000(_E494 _E000, _E356 _E001)
	{
		_E000._E01C -= _E002;
		_E000._E01D -= _E006;
		_E000._E01C += _E002;
		_E000._E01D += _E006;
		_E001._E00D -= _E003;
		_E001._E00D += _E003;
	}

	private void _E001(string _E000, float _E001)
	{
		base._E000();
		if (this.m__E002 != null)
		{
			StopCoroutine(this.m__E002);
		}
		_itemName.text = _E000;
		this.m__E002 = StartCoroutine(_E004(_E001));
	}

	private void _E002(_E474 _E000)
	{
		_caption.text = _E914._E000(49117)._E000();
		_progressBarImage.color = _defaultColor;
		if (_E000 is _E45F.FoodDrinkEffect foodDrinkEffect)
		{
			this.m__E003 = foodDrinkEffect;
			_E001(foodDrinkEffect.FoodDrink.Name._E000(), foodDrinkEffect.FoodDrink.foodUseTime);
		}
		else if (_E000 is _E45F.MedEffect medEffect)
		{
			this.m__E003 = medEffect;
			_E001(medEffect.Med.Name._E000(), medEffect.Med.medUseTime);
		}
	}

	private void _E003(_E336 _E000)
	{
		_caption.text = _E914._E000(49095)._E000();
		_progressBarImage.color = _examineColor;
		_E001(_E000.Item.Name._E000(), _E000.ExamineTime);
	}

	private IEnumerator _E004(float _E000)
	{
		this.m__E000 = DateTime.Now;
		this.m__E001 = this.m__E000.AddSeconds(_E000);
		while (DateTime.Now < this.m__E001)
		{
			_progressBarImage.fillAmount = (float)((DateTime.Now - this.m__E000).TotalSeconds / (this.m__E001 - this.m__E000).TotalSeconds);
			yield return null;
		}
		Close();
	}

	private void _E005()
	{
		this.m__E002 = null;
	}

	private void _E006(_E474 _E000)
	{
		if (this.m__E003 == _E000)
		{
			Close();
		}
	}

	public override void Close()
	{
		base.Close();
		_E005();
	}
}
