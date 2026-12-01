using UnityEngine;
using UnityEngine.UI;

public class PriceTooltip : SimpleTooltip
{
	[SerializeField]
	private Image _currencyIcon;

	[SerializeField]
	private Text _price;

	[SerializeField]
	private GameObject _priceContainer;

	public void _E000(string _E000, _E6BA _E001, Vector2 _E002)
	{
		base._E000(_E000, _E002, 0f);
		_priceContainer.SetActive(_E001 != null);
		if (_E001 != null)
		{
			_price.text = _E001[0][0].count.ToString();
			_currencyIcon.sprite = EFTHardSettings.Instance.StaticIcons._E001(_E001[0][0]._tpl);
			_currencyIcon.SetNativeSize();
		}
	}
}
