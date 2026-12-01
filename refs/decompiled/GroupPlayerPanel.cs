using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class GroupPlayerPanel : UIElement, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
	[CompilerGenerated]
	private sealed class _E7C0
	{
		internal string _E000;

		internal string _E001;

		internal GroupPlayerPanel _E002;

		internal void _E000(_E7CD _E000)
		{
			_E002._characterLabel.text = ((!(_E000._id == this._E000)) ? (_E914._E000(84964) + _E914._E000(84948)._E000().ToUpper() + _E914._E000(45905)) : (_E914._E000(84745) + _E914._E000(84985)._E000() + _E914._E000(45905)));
			if (_E000._id == _E002.m__E000._id)
			{
				_E002._statusLabel.text = _E914._E000(84931)._E000() + _E001;
			}
			else
			{
				_E002._statusLabel.text = _E914._E000(84932)._E000() + _E001;
			}
		}
	}

	[SerializeField]
	private PlayersRaidReadyPanel _raidReadyPanel;

	[SerializeField]
	private Image _backgroundImage;

	[SerializeField]
	private Color _defaultImageColor;

	[SerializeField]
	private Color _yourImageColor;

	[SerializeField]
	private Color _selectedImageColor;

	[SerializeField]
	private Text _nameLabel;

	[SerializeField]
	private Text _sideLabel;

	[SerializeField]
	private Text _statusLabel;

	[SerializeField]
	private Text _characterLabel;

	private new _E7CD m__E000;

	private new bool m__E001;

	public void _E000(_E7CD _E000, string _E001, _E7C3 _E002)
	{
		base._E000();
		this.m__E000 = _E000;
		_nameLabel.text = _E000.Info.Nickname;
		_sideLabel.text = _E914._E000(84765) + _E000.Info.Level + _E914._E000(84738) + _E000.Info.Side.ToUpper() + _E914._E000(10959);
		this.m__E001 = _E001 == _E000._id;
		string text = ((!this.m__E001) ? string.Empty : (_E914._E000(7270) + _E914._E000(84741)._E000() + _E914._E000(7275)));
		UI._E001(_E002.Owner._E239(delegate(_E7CD obj)
		{
			_characterLabel.text = ((!(obj._id == _E001)) ? (_E914._E000(84964) + _E914._E000(84948)._E000().ToUpper() + _E914._E000(45905)) : (_E914._E000(84745) + _E914._E000(84985)._E000() + _E914._E000(45905)));
			if (obj._id == this.m__E000._id)
			{
				_statusLabel.text = _E914._E000(84931)._E000() + text;
			}
			else
			{
				_statusLabel.text = _E914._E000(84932)._E000() + text;
			}
		}));
		this._E001();
	}

	private new void _E001()
	{
		_backgroundImage.color = ((!this.m__E001) ? _defaultImageColor : _yourImageColor);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_backgroundImage.color = _selectedImageColor;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_E001();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Right)
		{
			_raidReadyPanel._E001(this.m__E000, eventData.position);
		}
	}
}
