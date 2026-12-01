using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class AmmoCountPanel : MonoBehaviour
{
	[SerializeField]
	private Text _ammoCount;

	private string[] m__E000 = new string[4]
	{
		_E914._E000(48734),
		_E914._E000(48713),
		_E914._E000(48698),
		_E914._E000(48679)
	};

	public void _E000(int _E000, int _E001, int _E002)
	{
		base.gameObject.GetComponent<Animator>().SetTrigger(_E914._E000(47390));
		_ammoCount.text = this._E001(_E000, _E001, _E002);
		base.gameObject.SetActive(value: true);
	}

	public string _E001(int _E000, int _E001, int _E002)
	{
		switch (_E002)
		{
		case 0:
			if (_E000 >= _E001 - 1)
			{
				return _E914._E000(48659)._E000();
			}
			if (_E000 == 0)
			{
				return _E914._E000(28520)._E000();
			}
			return this.m__E000[(int)(3.33f * (float)_E000 / (float)_E001 + 0.5f)];
		case 1:
			if (_E000 >= 5)
			{
				return _E914._E000(48662)._E000() + _E914._E000(24357) + (int)(((float)_E000 / 5f + 0.5f) * 5f);
			}
			return (_E001 > 10) ? _E914._E000(48670)._E000() : _E000.ToString();
		default:
			return _E000.ToString();
		}
	}

	public void _E002()
	{
		base.gameObject.SetActive(value: false);
	}
}
