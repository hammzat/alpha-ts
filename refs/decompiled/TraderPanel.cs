using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Utilities;
using EFT;
using EFT.UGUI;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class TraderPanel : UIElement
{
	[SerializeField]
	private Text _fullName;

	[SerializeField]
	private Text _location;

	[SerializeField]
	private Text _description;

	[SerializeField]
	private Text _nickName;

	[SerializeField]
	private RankPanel _rankPanel;

	[SerializeField]
	private GameObject _newTraderLabel;

	[SerializeField]
	private Image _avatar;

	[SerializeField]
	private GameObject _roublesContainer;

	[SerializeField]
	private GameObject _dollarsContainer;

	[SerializeField]
	private GameObject _eurosContainer;

	[SerializeField]
	private Text _roubles;

	[SerializeField]
	private Text _dollars;

	[SerializeField]
	private Text _euros;

	[SerializeField]
	private Text _commission;

	[SerializeField]
	private Text _timeLeft;

	[SerializeField]
	private Image _buysCheckbox;

	[SerializeField]
	private GameObject _notAvailableIcon;

	[SerializeField]
	private GameObject _availableIcon;

	[SerializeField]
	private Button _allowBarterButton;

	[SerializeField]
	private Image _discountIcon;

	[SerializeField]
	private Button _reloadButton;

	[SerializeField]
	private TradeItemType _sellTypeTemplate;

	[SerializeField]
	private RectTransform _sellTypesContainer;

	[SerializeField]
	private Sprite _goodDiscountSprite;

	[SerializeField]
	private Sprite _badDiscountSprite;

	private new _E833<EItemType, TradeItemType> m__E000;

	private new Profile m__E001;

	private _E6B5 m__E002;

	private _E6A5 m__E003;

	private TraderTooltip m__E004;

	private Action m__E005;

	[CompilerGenerated]
	private static Func<string, EItemType> m__E006;

	[CompilerGenerated]
	private static Action<EItemType, TradeItemType> m__E007;

	public void Awake()
	{
		_reloadButton.onClick.AddListener(delegate
		{
			this.m__E003._E000();
		});
		_allowBarterButton.onClick.AddListener(delegate
		{
			this.m__E005();
		});
		HoverTrigger hoverTrigger = _rankPanel.gameObject.AddComponent<HoverTrigger>();
		hoverTrigger._E000 += delegate
		{
			this.m__E004._E000(this.m__E002, this.m__E001);
		};
		hoverTrigger._E001 += delegate
		{
			this.m__E004._E001();
		};
	}

	public void _E000(Profile _E000, _E6A5 _E001, TraderTooltip _E002, Action _E003)
	{
		base._E000();
		this.m__E005 = _E003;
		this.m__E003 = _E001;
		this.m__E001 = _E000;
		this.m__E004 = _E002;
		UI._E003(_E001.InfoChanged, this._E002);
		UI._E003(_E001.AvatarChanged, this._E001);
	}

	private void _E001(bool _E000)
	{
		if (this.m__E003.Avatar != null)
		{
			Texture2D avatar = this.m__E003.Avatar;
			_avatar.sprite = Sprite.Create(avatar, new Rect(0f, 0f, avatar.width, avatar.height), new Vector2(0.5f, 0.5f), 100f);
		}
	}

	private void _E002(bool _E000)
	{
		_E6B5 obj = (this.m__E002 = this.m__E003.Info);
		this.m__E003._E003();
		_fullName.text = obj.FullName._E000();
		_nickName.text = obj.Nickname._E000();
		_newTraderLabel.SetActive(value: false);
		_roublesContainer.SetActive(obj.balance_rub > 0);
		_dollarsContainer.SetActive(obj.balance_dol > 0);
		_eurosContainer.SetActive(obj.balance_eur > 0);
		_roubles.text = _E78B._E000(obj.balance_rub);
		_dollars.text = _E78B._E000(obj.balance_dol);
		_euros.text = _E78B._E000(obj.balance_eur);
		_description.text = obj.Description._E000();
		_location.text = string.Format(_E914._E000(87105), obj.Location._E000(), _E914._E000(87101), _E914._E000(87077)._E000());
		float discount = obj.discount;
		_commission.text = ((!(discount > 0f)) ? string.Empty : _E914._E000(11168)) + discount + _E914._E000(87144);
		_commission.color = ((discount > 0f) ? Color.red : ((!(discount < 0f)) ? Color.yellow : Color.cyan));
		_discountIcon.gameObject.SetActive(discount != 0f);
		_discountIcon.sprite = ((!(discount >= 0f)) ? _goodDiscountSprite : _badDiscountSprite);
		_buysCheckbox.sprite = ((!obj.working) ? Resources.Load<Sprite>(_E914._E000(87071)) : Resources.Load<Sprite>(_E914._E000(87057)));
		_buysCheckbox.SetNativeSize();
		_allowBarterButton.GetComponent<Image>().color = ((!obj.working) ? new Color32(197, 0, 0, byte.MaxValue) : new Color32(197, 194, 164, byte.MaxValue));
		_allowBarterButton.enabled = obj.working;
		_availableIcon.SetActive(obj.working);
		_notAvailableIcon.SetActive(!obj.working);
		_rankPanel._E000(obj.standing.level);
		if (this.m__E000 != null)
		{
			this.m__E000.Dispose();
		}
		IEnumerable<EItemType> enumerable = obj.sell_category.Select((string key) => ItemViewFactory._E013(_E2A8.TypeTable[key])).Distinct();
		this.m__E000 = new _E833<EItemType, TradeItemType>(enumerable, _sellTypeTemplate, _sellTypesContainer, delegate(EItemType eItemType, TradeItemType _E001)
		{
			_E001._E000(eItemType);
		});
	}

	private void Update()
	{
		TimeSpan timeSpan = new DateTime(1970, 1, 1, 0, 0, 0, DateTimeKind.Utc).AddSeconds(this.m__E002.supply_next_time) - DateTime.UtcNow;
		_timeLeft.text = ((timeSpan.Ticks <= 0) ? string.Empty : (((timeSpan.Days <= 0) ? string.Empty : (timeSpan.Days + _E914._E000(87124))) + timeSpan.Hours.ToString(_E914._E000(87132)) + _E914._E000(25475) + timeSpan.Minutes.ToString(_E914._E000(87132)) + _E914._E000(25475) + timeSpan.Seconds.ToString(_E914._E000(87132))));
	}

	[CompilerGenerated]
	private void _E003()
	{
		this.m__E003._E000();
	}

	[CompilerGenerated]
	private void _E004()
	{
		this.m__E005();
	}

	[CompilerGenerated]
	private void _E005(PointerEventData _E000)
	{
		this.m__E004._E000(this.m__E002, this.m__E001);
	}

	[CompilerGenerated]
	private void _E006(PointerEventData _E000)
	{
		this.m__E004._E001();
	}

	[CompilerGenerated]
	private static EItemType _E007(string _E000)
	{
		return ItemViewFactory._E013(_E2A8.TypeTable[_E000]);
	}

	[CompilerGenerated]
	private static void _E008(EItemType _E000, TradeItemType _E001)
	{
		_E001._E000(_E000);
	}
}
