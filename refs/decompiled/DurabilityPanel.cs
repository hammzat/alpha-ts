using System;
using UnityEngine;

public class DurabilityPanel : CharacteristicPanel
{
	public override void _E2CC()
	{
		if (ItemQuality is _E354)
		{
			_E354 obj = (_E354)ItemQuality;
			ValueText.text = string.Format(_E914._E000(46784), Math.Round(obj.Base(), 1), (!(obj.Base() + obj.Delta() < 10f)) ? _E914._E000(43746) : _E914._E000(51663), Math.Round(obj.Base() + obj.Delta(), 1), PeakDurability);
			float num = obj.Base() / obj.Range.y;
			Color color = ((!(num > 0.15f)) ? LowColor : CurrentColor);
			Current.color = color;
			Border.color = color;
			float x = Mathf.InverseLerp(obj.Range.x, obj.Range.y, obj.Base() + obj.Delta());
			Current.rectTransform.anchorMax = new Vector2(num, 0.5f);
			Delta.rectTransform.anchorMax = new Vector2(x, 0.5f);
		}
	}
}
