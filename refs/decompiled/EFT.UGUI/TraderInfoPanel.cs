using System;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class TraderInfoPanel : UIElement
{
	[SerializeField]
	private Text _nickName;

	[SerializeField]
	private RankPanel _rankPanel;

	[SerializeField]
	private Image _avatar;

	[SerializeField]
	private Image _currency;

	[SerializeField]
	private Text _money;

	[SerializeField]
	private Text _discount;

	[SerializeField]
	private Text _timeLeft;

	[SerializeField]
	private Text _standing;

	[SerializeField]
	private GameObject _notAvailableIcon;

	[SerializeField]
	private GameObject _availableIcon;

	[SerializeField]
	private Button _reloadButton;

	private new _E6A5 m__E000;

	private new _E6B5 m__E001;

	private void Awake()
	{
		_reloadButton.onClick.AddListener(delegate
		{
			if (this.m__E000.CurrentAssortment == null)
			{
				this.m__E000._E001();
			}
			else
			{
				this.m__E000.CurrentAssortment._E000();
			}
			this.m__E000._E000();
		});
	}

	public void _E000(_E6A5 _E000)
	{
		base._E000();
		this.m__E000 = _E000;
		UI._E003(_E000.InfoChanged, _E002);
		UI._E003(_E000.AvatarChanged, _E001);
	}

	private void _E001(bool _E000)
	{
		if (this.m__E000.Avatar != null)
		{
			Texture2D avatar = this.m__E000.Avatar;
			_avatar.sprite = Sprite.Create(avatar, new Rect(0f, 0f, avatar.width, avatar.height), new Vector2(0.5f, 0.5f), 100f);
		}
	}

	private void _E002(bool _E000)
	{
		_E6B5 obj = (this.m__E001 = this.m__E000.Info);
		this.m__E000._E003();
		float discount = obj.discount;
		_discount.text = ((!(discount > 0f)) ? string.Empty : _E914._E000(11168)) + discount + _E914._E000(87144);
		_discount.color = ((discount > 0f) ? Color.red : ((!(discount < 0f)) ? Color.yellow : Color.cyan));
		_availableIcon.SetActive(obj.working);
		_notAvailableIcon.SetActive(!obj.working);
		_rankPanel._E000(obj.standing.level);
		_nickName.text = obj.Nickname._E000();
		_standing.text = string.Format(_E914._E000(87150), obj.standing.standing.ToString(_E914._E000(46501)), _E78B._E005(obj.standing.standing)._E000());
		int num = 0;
		switch (obj.currency)
		{
		case ECurrencyType.USD:
			num = obj.balance_dol;
			break;
		case ECurrencyType.EUR:
			num = obj.balance_eur;
			break;
		case ECurrencyType.RUB:
			num = obj.balance_rub;
			break;
		}
		_money.text = _E78B._E000(num);
		_currency.sprite = _E78B._E001(obj.currency);
	}

	private void _E003()
	{
		bool flag = this.m__E000.InfoUpdateTimeout || this.m__E000.AssortmentUpdateTimeout;
		bool flag2 = this.m__E000.AssortmentLoading || this.m__E000.InfoLoading;
		_reloadButton.interactable = !flag && !flag2;
		_reloadButton.GetComponent<Animation>().enabled = flag2;
		if (!flag2)
		{
			_reloadButton.transform.localRotation = Quaternion.identity;
		}
	}

	private void Update()
	{
		TimeSpan timeSpan = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(this.m__E001.supply_next_time) - DateTime.UtcNow;
		_timeLeft.text = ((timeSpan.Ticks <= 0) ? string.Empty : (((timeSpan.Days <= 0) ? string.Empty : (timeSpan.Days + _E914._E000(87124))) + timeSpan.Hours.ToString(_E914._E000(87132)) + _E914._E000(25475) + timeSpan.Minutes.ToString(_E914._E000(87132)) + _E914._E000(25475) + timeSpan.Seconds.ToString(_E914._E000(87132))));
		_E003();
	}

	[CompilerGenerated]
	private void _E004()
	{
		if (this.m__E000.CurrentAssortment == null)
		{
			this.m__E000._E001();
		}
		else
		{
			this.m__E000.CurrentAssortment._E000();
		}
		this.m__E000._E000();
	}
}
