using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RaidReadyPlayerPanel : UIElement, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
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

	[SerializeField]
	private GameObject _inviteSentGameObject;

	[SerializeField]
	private GameObject _lookingForGroupGameObject;

	private new _E7CD m__E000;

	private new bool m__E001;

	public void _E000(_E7CD _E000, string _E001)
	{
		base._E000();
		this.m__E000 = _E000;
		string text = string.Empty;
		this.m__E001 = _E001 == _E000._id;
		if (this.m__E001)
		{
			text = _E914._E000(7270) + _E914._E000(84741)._E000() + _E914._E000(7275);
			_characterLabel.text = _E914._E000(84395) + _E914._E000(84377)._E000() + _E914._E000(45905);
		}
		_nameLabel.text = _E000.Info.Nickname;
		_sideLabel.text = _E914._E000(84765) + _E000.Info.Level + _E914._E000(84738) + _E000.Info.Side.ToUpper() + _E914._E000(10959);
		_statusLabel.text = text;
		_E003();
		this._E001(_E000.LookingForGroup);
		UI._E003(_E000.InfoChanged, this._E001);
	}

	public void _E001(bool _E000)
	{
		if (!_inviteSentGameObject.activeSelf)
		{
			_lookingForGroupGameObject.SetActive(this.m__E000.LookingForGroup);
		}
	}

	public void _E002(bool _E000)
	{
		if (this.m__E000.LookingForGroup)
		{
			_lookingForGroupGameObject.SetActive(!_E000);
		}
		_inviteSentGameObject.SetActive(_E000);
	}

	private void _E003()
	{
		_backgroundImage.color = ((!this.m__E001) ? _defaultImageColor : _yourImageColor);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_backgroundImage.color = _selectedImageColor;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_E003();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Right)
		{
			_raidReadyPanel._E001(this.m__E000, eventData.position);
		}
	}
}
