using UnityEngine;
using UnityEngine.UI;

public class BattleStanceNotch : MonoBehaviour
{
	[SerializeField]
	private Color _availableColor;

	[SerializeField]
	private Color _unavailableColor;

	[SerializeField]
	private Image _notchImage;

	public void _E000(RectTransform _E000)
	{
		base.transform.SetParent(_E000);
		base.transform._E001();
		_E001(_E000: true);
	}

	public void _E001(bool _E000)
	{
		base.gameObject.SetActive(value: true);
		_notchImage.color = ((!_E000) ? _unavailableColor : _availableColor);
	}
}
