using System;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class AlphaClientWatermark : UIElement
{
	[SerializeField]
	private Text _label;

	private new Profile m__E000;

	private new Coroutine m__E001;

	public void _E000(Profile _E000)
	{
		this.m__E000 = _E000;
		_E001();
		_E002();
	}

	public new void _E001()
	{
		if (this.m__E001 != null)
		{
			StopCoroutine(this.m__E001);
		}
	}

	private void _E002()
	{
		RectTransform rectTransform = base.transform as RectTransform;
		rectTransform.anchoredPosition = _E003(Screen.height, Screen.width, (int)rectTransform.rect.height, (int)rectTransform.rect.width);
		_label.text = this.m__E000.AccountId + _E914._E000(12001) + this.m__E000.Info.Nickname + _E914._E000(12001) + DateTime.Now.ToString(_E914._E000(47487) + DateTime.Now.ToString(_E914._E000(47461)));
		this.m__E001 = StartCoroutine(_E42E._E002(2f, _E002));
	}

	private static Vector2 _E003(int _E000, int _E001, int _E002, int _E003)
	{
		System.Random random = new System.Random();
		int num = _E001 / 2 - _E003 / 2;
		int num2 = _E000 / 2 - _E002 / 2;
		int num3 = ((-num >= num) ? random.Next(num, -num) : random.Next(-num, num));
		int num4 = ((-num2 >= num2) ? random.Next(num2, -num2) : random.Next(-num2, num2));
		return new Vector2(num3, num4);
	}
}
