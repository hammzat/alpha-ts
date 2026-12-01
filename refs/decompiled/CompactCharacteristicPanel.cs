using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

public class CompactCharacteristicPanel : UIElement
{
	[CompilerGenerated]
	private sealed class _E7A4
	{
		internal _E353 _E000;

		internal void _E000(Action _E000)
		{
			this._E000._E000 += _E000;
		}

		internal void _E001(Action _E000)
		{
			this._E000._E000 -= _E000;
		}
	}

	[SerializeField]
	protected Image Icon;

	[SerializeField]
	protected Text NameText;

	[SerializeField]
	protected Text ValueText;

	[SerializeField]
	private Color _increasingColor = new Color(84f, 193f, 255f, 255f);

	[SerializeField]
	private Color _decreasingColor = new Color(196f, 0f, 0f, 255f);

	protected _E353 ItemQuality;

	protected int PeakDurability;

	protected bool Examined;

	public void _E000(_E353 _E000, bool _E001 = true, int _E002 = 100)
	{
		base._E000();
		ItemQuality = _E000;
		PeakDurability = _E002;
		Examined = _E001;
		NameText.text = ItemQuality.Name._E000().ToUpper();
		Icon.sprite = Resources.Load<Sprite>(_E914._E000(46636) + ItemQuality.Key);
		if (Icon.sprite == null)
		{
			Debug.LogErrorFormat(_E914._E000(46597), ItemQuality.Key);
		}
		Icon.gameObject.SetActive(Icon.sprite != null);
		Icon.SetNativeSize();
		UI._E005(delegate(Action value)
		{
			_E000._E000 += value;
		}, delegate(Action value)
		{
			_E000._E000 -= value;
		}, _E2CC);
	}

	public virtual void _E2CC()
	{
		if (ValueText == null)
		{
			return;
		}
		ValueText.gameObject.SetActive(ItemQuality.IsDisplayable);
		if (!ItemQuality.IsDisplayable)
		{
			return;
		}
		if (Examined)
		{
			string text = string.Empty;
			if (ItemQuality.LabelVariations == EQualityLabelVariations.Colored)
			{
				if (ItemQuality.Base() < 0f)
				{
					ValueText.color = _decreasingColor;
					text = _E914._E000(21704);
				}
				else if (ItemQuality.Base() > 0f)
				{
					ValueText.color = _increasingColor;
					text = _E914._E000(11168);
				}
			}
			ValueText.text = text + ItemQuality.StringValue();
		}
		else
		{
			ValueText.text = _E914._E000(38831);
		}
	}
}
