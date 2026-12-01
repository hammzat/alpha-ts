using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class BodyPartView : MonoBehaviour
{
	[SerializeField]
	private Text _valueText;

	[SerializeField]
	private Image _healthBar;

	[SerializeField]
	private Image _healthBarBorder;

	[SerializeField]
	private Image _image;

	[SerializeField]
	private Image _brokenCross;

	public EffectsPanel EffectsPanel;

	public HealthBarButton Button;

	private Color m__E000;

	private int _E001;

	private void Awake()
	{
		this.m__E000 = _healthBarBorder.color;
	}

	public void _E000(_E49A _E000, bool _E001)
	{
		int num = (int)_E000.CurrentValue;
		if (num != this._E001)
		{
			this._E001 = num;
			float num2 = _E000._E000();
			float num3 = 1f - num2 / 0.8f;
			_valueText.text = num + _E914._E000(833) + _E000.MaxValue;
			_valueText.color = ((!(num2 > 0.15f)) ? Color.red : Color.white);
			_image.color = (_E001 ? new Color(0f, 0f, 0f, 1f) : ((!(num2 > 0.8f)) ? new Color(1f, 0f, 0f, 1f - num2 / 0.8f) : new Color(1f, 0f, 0f, 0f)));
			_healthBar.fillAmount = _E000._E000();
			_healthBar.color = ((!(num2 > 0.8f)) ? _E5AC._E000(120f - num3 * 120f, 1f, 1f) : new Color(0f, 1f, 0f, 1f));
			_healthBarBorder.color = ((!_E001) ? this.m__E000 : Color.red);
			_brokenCross.gameObject.SetActive(_E001);
		}
	}
}
