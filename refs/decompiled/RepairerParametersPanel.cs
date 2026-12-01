using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UGUI;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.UI;

public class RepairerParametersPanel : UIElement
{
	[CompilerGenerated]
	private sealed class _E7B7
	{
		internal Item _E000;

		internal RepairerParametersPanel _E001;

		internal bool _E000(_E6A5 _E000)
		{
			return this._E001._E003(this._E000, _E000);
		}

		internal bool _E001(_E6A5 _E000)
		{
			return this._E001._E003(this._E000, _E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E7B8
	{
		internal IEnumerable<string> _E000;

		internal bool _E000(Item _E000)
		{
			return this._E000.Contains(_E000.TemplateId);
		}
	}

	[SerializeField]
	private DropDownBox _tradersDropDown;

	[SerializeField]
	private RankPanel _rankPanel;

	[SerializeField]
	private Image _avatar;

	[SerializeField]
	private Text _repairPriceRate;

	[SerializeField]
	private Text _repairerStanding;

	[SerializeField]
	private Text _repairSpeed;

	[SerializeField]
	private Text _repairQuality;

	[SerializeField]
	private RepairWarningStatusPanel _repairWarningStatusPanel;

	[SerializeField]
	private ConditionCharacteristicsSlider _conditionSlider;

	[SerializeField]
	private Text _repairTime;

	[SerializeField]
	private Text _repairDp;

	[SerializeField]
	private Text _cashInStash;

	[SerializeField]
	private Text _sumToPay;

	[SerializeField]
	private TradeItemType _sellTypeTemplate;

	[SerializeField]
	private RectTransform _sellTypesContainer;

	[SerializeField]
	private Color _criticalColor;

	[SerializeField]
	private Color _defaultColor;

	private new _E6A5[] m__E000;

	private new Item m__E001;

	private _E326 m__E002;

	private bool m__E003;

	private static readonly Dictionary<ECurrencyType, string[]> m__E004;

	private _E833<EItemType, TradeItemType> m__E005;

	[CompilerGenerated]
	private _E6A5 m__E006;

	[CompilerGenerated]
	private static Func<_E6A5, string> m__E007;

	[CompilerGenerated]
	private static Func<KeyValuePair<ECurrencyType, string[]>, ECurrencyType> m__E008;

	[CompilerGenerated]
	private static Func<Item, int> m__E009;

	[CompilerGenerated]
	private static Func<string, EItemType> m__E00A;

	[CompilerGenerated]
	private static Action<EItemType, TradeItemType> m__E00B;

	public _E6A5 CurrentTrader
	{
		[CompilerGenerated]
		get
		{
			return this.m__E006;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E006 = value;
		}
	}

	private new Dictionary<Item, LocationInGrid>.KeyCollection _E000 => this.m__E002.Stash.Grid.ContainedItems.Keys;

	private new float _E001 => this.m__E001.RepairCost;

	public float RepairAmount => _conditionSlider.Value;

	public float RealCurrentDurability => _conditionSlider.RealCurrentDurability;

	public float RepairQuality => CurrentTrader.Info.repair.quality;

	static RepairerParametersPanel()
	{
		RepairerParametersPanel.m__E004 = new Dictionary<ECurrencyType, string[]>
		{
			{
				ECurrencyType.USD,
				new string[1] { _E914._E000(45101) }
			},
			{
				ECurrencyType.EUR,
				new string[1] { _E914._E000(45060) }
			},
			{
				ECurrencyType.RUB,
				new string[2]
				{
					_E914._E000(45110),
					_E914._E000(46365)
				}
			}
		};
	}

	private void Awake()
	{
		_tradersDropDown._E2D2(delegate(float _E000)
		{
			CurrentTrader = this.m__E000[(int)_E000];
			float num = _E007(CurrentTrader);
			CurrentTrader._E003(delegate
			{
				_E005(CurrentTrader);
			});
			_repairPriceRate.text = num / 100f + _E009(num);
			_repairerStanding.text = CurrentTrader.Info.standing.standing.ToString(_E914._E000(46501));
			_repairSpeed.text = _E914._E000(46506)._E000() + _E914._E000(46484) + _E914._E000(46468)._E000() + _E914._E000(45905);
			_repairQuality.text = _E914._E000(46476)._E000() + _E914._E000(46484) + _E00A(CurrentTrader.Info.repair.quality)._E000() + _E914._E000(7270) + CurrentTrader.Info.repair.quality + _E914._E000(84604);
			_repairTime.text = _E914._E000(26719);
			_conditionSlider._E001(CurrentTrader);
			_rankPanel._E000(CurrentTrader.Info.standing.level);
			_repairWarningStatusPanel._E001(ERepairStatusWarning.ExceptionItem, !_E003(this.m__E001, CurrentTrader));
			IEnumerable<EItemType> enumerable = CurrentTrader.Info.repair.excluded_category.Select((string key) => ItemViewFactory._E013(_E2A8.TypeTable[key])).Distinct();
			foreach (Transform item in _sellTypesContainer.transform)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
			if (this.m__E005 != null)
			{
				this.m__E005.Dispose();
			}
			this.m__E005 = new _E833<EItemType, TradeItemType>(enumerable, _sellTypeTemplate, _sellTypesContainer, delegate(EItemType eItemType, TradeItemType _E001)
			{
				_E001._E000(eItemType);
			});
			_E001();
		});
		ConditionCharacteristicsSlider conditionSlider = _conditionSlider;
		conditionSlider.OnSliderValueChangedEvent = (Action<float>)Delegate.Combine(conditionSlider.OnSliderValueChangedEvent, (Action<float>)delegate
		{
			_E001();
		});
	}

	public void _E000(Item _E000, _E326 _E001, _E6A5[] _E002, _E353 _E003, _E353 _E004)
	{
		_E6A5 obj = (CurrentTrader = _E002.FirstOrDefault((_E6A5 obj3) => this._E003(_E000, obj3)));
		this.m__E001 = _E000;
		this.m__E000 = _E002;
		this.m__E002 = _E001;
		if (this.m__E001 is IRepairable repairable)
		{
			_conditionSlider._E000(_E003, _E004, repairable.PeakDurability);
			_conditionSlider._E001(obj);
		}
		else
		{
			Debug.LogError(_E914._E000(46580));
		}
		Dictionary<string, bool> dictionary = this.m__E000.ToDictionary((_E6A5 obj3) => obj3.Info.Nickname._E000(), (_E6A5 obj3) => this._E003(_E000, obj3));
		_tradersDropDown._E003(dictionary);
		_tradersDropDown._E2D1(Array.IndexOf(_E002, obj));
	}

	public new void _E001()
	{
		_repairDp.text = Math.Round(RealCurrentDurability, 1) + _E914._E000(46550) + Math.Round(RepairAmount, 1) + _E914._E000(46554) + (Math.Round(RealCurrentDurability, 1) + Math.Round(RepairAmount, 1));
		Dictionary<ECurrencyType, int> dictionary = RepairerParametersPanel.m__E004.ToDictionary((KeyValuePair<ECurrencyType, string[]> _E000) => _E000.Key, (KeyValuePair<ECurrencyType, string[]> _E000) => _E008(this._E000, _E000.Value));
		_cashInStash.text = dictionary[ECurrencyType.RUB].ToString();
		int num = _E006(CurrentTrader, _conditionSlider.Value);
		this.m__E003 = num > dictionary[ECurrencyType.RUB];
		_repairWarningStatusPanel._E001(ERepairStatusWarning.NotEnoughMoney, this.m__E003);
		_repairWarningStatusPanel._E000(0f, CurrentTrader.Info.repair.quality);
		_sumToPay.text = num.ToString();
		_sumToPay.color = ((!this.m__E003) ? _defaultColor : _criticalColor);
	}

	public bool _E002(Item _E000, string[] _E001)
	{
		return !_E24F._E001(_E000, _E001);
	}

	public bool _E003(Item _E000, _E6A5 _E001)
	{
		return _E002(_E000, _E001.Info.repair.excluded_category);
	}

	public void _E004()
	{
		_conditionSlider._E003();
	}

	private void _E005(_E6A5 _E000)
	{
		if (!(_E000.Avatar == null))
		{
			Texture2D avatar = _E000.Avatar;
			_avatar.sprite = Sprite.Create(avatar, new Rect(0f, 0f, avatar.width, avatar.height), new Vector2(0.5f, 0.5f), 100f);
		}
	}

	private int _E006(_E6A5 _E000, float _E001)
	{
		return (int)((this._E001 + this._E001 * _E007(_E000) / 100f) * _E001 * _E000.Info.repair.currency_coefficient);
	}

	private static float _E007(_E6A5 _E000)
	{
		return _E000.Info.repair.price_rate;
	}

	private static int _E008(IEnumerable<Item> _E000, IEnumerable<string> _E001)
	{
		return _E000.Where((Item item) => _E001.Contains(item.TemplateId)).Sum((Item item) => item.StackObjectsCount);
	}

	private static string _E009(float _E000)
	{
		if (_E000 >= 100f)
		{
			return _E914._E000(7270) + _E914._E000(46558)._E000() + _E914._E000(7275);
		}
		if (80f <= _E000 && _E000 < 100f)
		{
			return _E914._E000(7270) + _E914._E000(46533)._E000() + _E914._E000(7275);
		}
		if (50f <= _E000 && _E000 < 80f)
		{
			return _E914._E000(7270) + _E914._E000(46537)._E000() + _E914._E000(7275);
		}
		if (30f <= _E000 && _E000 < 50f)
		{
			return _E914._E000(7270) + _E914._E000(46540)._E000() + _E914._E000(7275);
		}
		if (_E000 < 30f)
		{
			return _E914._E000(7270) + _E914._E000(46519)._E000() + _E914._E000(7275);
		}
		return _E914._E000(7270) + _E914._E000(46525)._E000() + _E914._E000(7275);
	}

	private static string _E00A(float _E000)
	{
		if (_E000 >= 10f)
		{
			return _E914._E000(7270) + _E914._E000(46558)._E000() + _E914._E000(7275);
		}
		if (6f <= _E000 && _E000 < 10f)
		{
			return _E914._E000(7270) + _E914._E000(46533)._E000() + _E914._E000(7275);
		}
		if (4f <= _E000 && _E000 < 6f)
		{
			return _E914._E000(7270) + _E914._E000(46537)._E000() + _E914._E000(7275);
		}
		if (2f <= _E000 && _E000 < 4f)
		{
			return _E914._E000(7270) + _E914._E000(46540)._E000() + _E914._E000(7275);
		}
		if (_E000 <= 1f)
		{
			return _E914._E000(7270) + _E914._E000(46519)._E000() + _E914._E000(7275);
		}
		return _E914._E000(7270) + _E914._E000(46525)._E000() + _E914._E000(7275);
	}

	public override void Close()
	{
		_conditionSlider.Close();
		base.Close();
	}

	[CompilerGenerated]
	private void _E00B(float _E000)
	{
		CurrentTrader = this.m__E000[(int)_E000];
		float num = _E007(CurrentTrader);
		CurrentTrader._E003(delegate
		{
			_E005(CurrentTrader);
		});
		_repairPriceRate.text = num / 100f + _E009(num);
		_repairerStanding.text = CurrentTrader.Info.standing.standing.ToString(_E914._E000(46501));
		_repairSpeed.text = _E914._E000(46506)._E000() + _E914._E000(46484) + _E914._E000(46468)._E000() + _E914._E000(45905);
		_repairQuality.text = _E914._E000(46476)._E000() + _E914._E000(46484) + _E00A(CurrentTrader.Info.repair.quality)._E000() + _E914._E000(7270) + CurrentTrader.Info.repair.quality + _E914._E000(84604);
		_repairTime.text = _E914._E000(26719);
		_conditionSlider._E001(CurrentTrader);
		_rankPanel._E000(CurrentTrader.Info.standing.level);
		_repairWarningStatusPanel._E001(ERepairStatusWarning.ExceptionItem, !_E003(this.m__E001, CurrentTrader));
		IEnumerable<EItemType> enumerable = CurrentTrader.Info.repair.excluded_category.Select((string key) => ItemViewFactory._E013(_E2A8.TypeTable[key])).Distinct();
		foreach (Transform item in _sellTypesContainer.transform)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
		if (this.m__E005 != null)
		{
			this.m__E005.Dispose();
		}
		this.m__E005 = new _E833<EItemType, TradeItemType>(enumerable, _sellTypeTemplate, _sellTypesContainer, delegate(EItemType eItemType, TradeItemType _E001)
		{
			_E001._E000(eItemType);
		});
		_E001();
	}

	[CompilerGenerated]
	private void _E00C(float _E000)
	{
		_E001();
	}

	[CompilerGenerated]
	private static string _E00D(_E6A5 _E000)
	{
		return _E000.Info.Nickname._E000();
	}

	[CompilerGenerated]
	private static ECurrencyType _E00E(KeyValuePair<ECurrencyType, string[]> _E000)
	{
		return _E000.Key;
	}

	[CompilerGenerated]
	private int _E00F(KeyValuePair<ECurrencyType, string[]> _E000)
	{
		return _E008(this._E000, _E000.Value);
	}

	[CompilerGenerated]
	private static int _E010(Item _E000)
	{
		return _E000.StackObjectsCount;
	}

	[CompilerGenerated]
	private void _E011()
	{
		_E005(CurrentTrader);
	}

	[CompilerGenerated]
	private static EItemType _E012(string _E000)
	{
		return ItemViewFactory._E013(_E2A8.TypeTable[_E000]);
	}

	[CompilerGenerated]
	private static void _E013(EItemType _E000, TradeItemType _E001)
	{
		_E001._E000(_E000);
	}
}
