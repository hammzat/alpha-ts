using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class UISpawnableButton : ButtonFeedback
{
	[SerializeField]
	private Text _headerLabel;

	[SerializeField]
	private Image _iconSprite;

	private GameObject m__E000;

	internal void _E000(string _E000, int _E001, bool _E002, Sprite _E003, GameObject _E004)
	{
		this.m__E000 = _E004;
		_headerLabel.text = ((!_E002) ? _E000._E000() : _E000._E000().ToUpper());
		_headerLabel.fontSize = _E001;
		if (_iconSprite != null)
		{
			_iconSprite.gameObject.SetActive(_E003 != null);
			if (_E003 != null)
			{
				_iconSprite.sprite = _E003;
			}
		}
	}

	public virtual void Highlighted()
	{
		_headerLabel.fontStyle = FontStyle.Bold;
		if (this.m__E000 != null)
		{
			this.m__E000.SetActive(value: true);
		}
	}

	public virtual void Default()
	{
		_headerLabel.fontStyle = FontStyle.Normal;
		if (this.m__E000 != null)
		{
			this.m__E000.SetActive(value: false);
		}
	}
}
