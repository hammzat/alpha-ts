using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

public class CharacteristicPanel : CompactCharacteristicPanel
{
	[SerializeField]
	protected Image Border;

	[SerializeField]
	protected Image Current;

	[SerializeField]
	protected Color CurrentColor = new Color32(92, 98, 105, byte.MaxValue);

	[SerializeField]
	protected Color LowColor = new Color32(92, 98, 105, byte.MaxValue);

	[SerializeField]
	protected Image Delta;

	[SerializeField]
	protected Color SubColor = new Color32(92, 0, 0, byte.MaxValue);

	[SerializeField]
	protected Color AddColor = new Color32(0, 0, 133, byte.MaxValue);

	[SerializeField]
	protected Sprite AddSprite;

	[SerializeField]
	protected Sprite SubSprite;

	public _E000 _E000<_E000>(Item _E000, string _E001)
	{
		return (_E000)_E000.GetType().GetField(_E001).GetValue(_E000);
	}

	public void _E001(Item _E000)
	{
	}

	public override void _E2CC()
	{
		base._E2CC();
		if (!(Current == null) && !(Delta == null) && ItemQuality is _E354)
		{
			_E354 obj = (_E354)ItemQuality;
			float num = ((!Examined) ? 0f : (obj.Base() * obj.Delta()));
			float value = ((!Examined) ? 0f : ((!(num > 0f)) ? (obj.Base() + num) : obj.Base()));
			float value2 = ((!Examined) ? 0f : ((!(num > 0f)) ? obj.Base() : (obj.Base() + num)));
			Delta.sprite = ((!(num > 0f)) ? SubSprite : AddSprite);
			if (obj.LessIsGood)
			{
				Delta.color = ((!(num > 0f)) ? AddColor : SubColor);
			}
			else
			{
				Delta.color = ((!(num > 0f)) ? SubColor : AddColor);
			}
			float x = Mathf.InverseLerp(obj.Range._E000(), obj.Range._E001(), value);
			float x2 = Mathf.InverseLerp(obj.Range._E000(), obj.Range._E001(), value2);
			Current.rectTransform.anchorMax = new Vector2(x, 0.5f);
			Delta.rectTransform.anchorMax = new Vector2(x2, 0.5f);
		}
	}
}
