using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class BuffableHealthParameterPanel : HealthParameterPanel
{
	[SerializeField]
	private Image _upBuffArrow;

	[SerializeField]
	private Image _downBuffArrow;

	[SerializeField]
	private Text _buffValue;

	private new static readonly Color m__E000;

	private static readonly Color _E001;

	static BuffableHealthParameterPanel()
	{
		BuffableHealthParameterPanel.m__E000 = new Color(0.349f, 0.667f, 0.835f);
		_E001 = new Color(0.729f, 0f, 0f);
	}

	public void _E000(float _E000)
	{
		_downBuffArrow.gameObject.SetActive(_E000 < 0f);
		_upBuffArrow.gameObject.SetActive(_E000 > 0f);
		_buffValue.gameObject.SetActive(_E000 > 0f || _E000 < 0f);
		_buffValue.text = _E000.ToString(_E914._E000(47611));
		_buffValue.color = ((!(_E000 > 0f)) ? _E001 : BuffableHealthParameterPanel.m__E000);
		_downBuffArrow.color = _E001;
		_upBuffArrow.color = BuffableHealthParameterPanel.m__E000;
	}
}
