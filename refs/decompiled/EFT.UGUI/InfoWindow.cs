using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI;
using Assets.Scripts.UGUI.Utilities;
using Assets.Scripts.UGUI.WeaponPreview;
using EFT.InventoryLogic;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UGUI;

public class InfoWindow : UIElement, IEventSystemHandler, IPointerClickHandler
{
	[CompilerGenerated]
	private sealed class _E7AA
	{
		internal Weapon _E000;

		internal InfoWindow _E001;

		internal void _E000(_E353 _E000, CharacteristicPanel _E001)
		{
			_E001._E000(_E000, this._E001._E000);
		}

		internal void _E001(_E353 _E000, CompactCharacteristicPanel _E001)
		{
			_E001._E000(_E000, this._E001._E000);
		}

		internal float _E002()
		{
			return this._E001._E000 ? ((int)(this._E001.m__E010.Mastering[this._E000.TemplateId].LevelProgress * (float)this._E001.m__E010.Mastering[this._E000.TemplateId].LevelingTreshold)) : 0;
		}
	}

	[CompilerGenerated]
	private sealed class _E7AB
	{
		internal List<string> _E000;

		internal InfoWindow _E001;

		internal string _E000()
		{
			return (this._E000.Count <= 0) ? _E914._E000(47013)._E000() : this._E000._E001(_E914._E000(12001), _E002: false);
		}

		internal void _E001(_E353 _E000, CompactCharacteristicDropdownPanel _E001)
		{
			_E001._E000(_E000, this._E001._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E7AC
	{
		internal Action _E000;

		internal InfoWindow _E001;

		internal void _E000()
		{
			this._E000();
			this._E001._messageWindow._E003();
		}

		internal void _E001()
		{
			this._E001._messageWindow._E003();
		}
	}

	[SerializeField]
	private RectTransform _placeholder;

	[SerializeField]
	private GameObject _captionPanel;

	[SerializeField]
	private Text _masteringText;

	[SerializeField]
	private Image _masteringBg;

	[SerializeField]
	private Button _closeButton;

	[SerializeField]
	private InfoWindowInteractionButtonsPanel _interactionButtonsPanel;

	[SerializeField]
	private CharacteristicPanel _charPanelTemplate;

	[SerializeField]
	private CharacteristicPanel _charDurability;

	[SerializeField]
	private CharacteristicPanel _charMastering;

	[SerializeField]
	private CompactCharacteristicPanel _compactCharTemplate;

	[SerializeField]
	private CompactCharacteristicDropdownPanel _compactCharDropdownTemplate;

	[SerializeField]
	private ExamineCharacteristicPanel _examineCharacteristicPanel;

	[SerializeField]
	private Transform _charPanelContainer;

	[SerializeField]
	private Scrollbar _modsScrollBar;

	[SerializeField]
	private ModSlotView _modSlotViewPrefab;

	[SerializeField]
	private Transform _modsPanel;

	[SerializeField]
	private Transform _compactPanel;

	[SerializeField]
	private Transform _barsPanel;

	[SerializeField]
	private GameObject _descriptionPanel;

	[SerializeField]
	private RectTransform _modsContainer;

	[SerializeField]
	private ItemInfoWindowLabels _itemLabels;

	[SerializeField]
	private MessageWindow _messageWindow;

	[SerializeField]
	private SimpleTooltip _itemTooltip;

	[SerializeField]
	private CameraImage _cameraImage;

	[SerializeField]
	private StretchButton _rightStretchButton;

	[SerializeField]
	private StretchButton _bottomStretchButton;

	[SerializeField]
	private StretchButton _cornerStretchButton;

	public WeaponPreview WeaponPreview;

	private new ItemView m__E000;

	private new Item m__E001;

	private _E357 m__E002;

	private _E355 m__E003;

	private _E356 m__E004;

	private _E494 m__E005;

	private EIngameStatus m__E006;

	private Vector3 m__E007;

	private Slot[] m__E008;

	private Action<InfoWindow> m__E009;

	private Action<InfoWindow> m__E00A;

	private _E284[] m__E00B;

	private _E284[] m__E00C;

	private bool m__E00D;

	private _E6A5 m__E00E;

	private _E7BA m__E00F;

	private _E51A m__E010;

	private _E833<_E353, CompactCharacteristicPanel> m__E011;

	private _E833<_E353, CharacteristicPanel> m__E012;

	private _E833<_E353, CompactCharacteristicDropdownPanel> m__E013;

	[CompilerGenerated]
	private static Func<_E353, bool> _E014;

	[CompilerGenerated]
	private static Func<_E353, bool> _E015;

	[CompilerGenerated]
	private static Predicate<_E353> _E016;

	private new bool _E000 => this.m__E002._E0D6(this.m__E001);

	private void Awake()
	{
		_captionPanel.AddComponent<DragTrigger>()._E000 += delegate(PointerEventData _E000)
		{
			base.transform.localPosition = base.transform.localPosition + (Vector3)_E000.delta;
			_E006();
		};
		_captionPanel.GetComponent<DragTrigger>()._E001 += delegate
		{
			this.m__E009(this);
		};
		_closeButton.onClick.AddListener(Close);
		_rightStretchButton._E000(base.transform as RectTransform, 550f, 1000f, StretchType.Horizontal);
		_bottomStretchButton._E000(base.transform as RectTransform, 500f, 1000f, StretchType.Vertical);
		_cornerStretchButton._E000(base.transform as RectTransform, 500f, 1000f, StretchType.Corner);
	}

	public void _E000(ItemView _E000, _E357 _E001, _E284[] _E002, _E284[] _E003, _E6A5 _E004, _E356 _E005, _E494 _E006, _E51A _E007, Action<InfoWindow> _E008, WeaponPreview _E009, EIngameStatus _E00A, _E7BA _E00B, Action<InfoWindow> _E00C)
	{
		base._E000();
		this._E006();
		WeaponPreview = _E009;
		_cameraImage._E000(WeaponPreview.WeaponPreviewCamera);
		_itemLabels._E000(WeaponPreview);
		this.m__E009 = _E008;
		this.m__E00A = _E00C;
		this.m__E000 = _E000;
		this.m__E001 = _E000.Item;
		this.m__E002 = _E001;
		this.m__E003 = this.m__E001.Parent._E000();
		this.m__E004 = _E005;
		this.m__E00F = _E00B;
		this.m__E005 = _E006;
		this.m__E00B = _E003;
		this.m__E00C = _E003.Concat(_E002).ToArray();
		this.m__E006 = _E00A;
		this.m__E010 = _E007;
		this.m__E00D = (_E002.Length > 0 && !_E347._E004(_E003).Contains(_E000.Item)) || (_E002.Length > 0 && _E347._E004(_E002).Contains(_E000.Item));
		this.m__E00E = _E004;
		_E004?.AssortmentChanged._E002(this._E002);
		this.m__E003._E008 += this._E008;
		this.m__E003._E009 += this._E00B;
		this.m__E003._E00C += this._E009;
		WeaponPreview._E000(this.m__E001);
		WeaponPreview._E005(-1.5f);
		this._E001();
		_interactionButtonsPanel._E000(this.m__E000, this.m__E002, this.m__E00C, this.m__E005, this.m__E006, this.m__E00E, this.m__E00D);
		_interactionButtonsPanel._E001 = delegate(Action action)
		{
			this._E00C(action, (!this._E000) ? _E914._E000(42007)._E000() : this.m__E001.Name);
		};
	}

	private new void _E001()
	{
		_modsScrollBar.value = 0f;
		Type type = this.m__E001.GetType();
		Weapon weapon = this.m__E001 as Weapon;
		_itemLabels._E001(_E914._E000(46953)._E000() + ((!this._E000) ? _E914._E000(42007)._E000() : this.m__E001.Name._E000()));
		_itemLabels._E002((!this._E000) ? _E914._E000(38831) : type.Name);
		_itemLabels._E003((!this._E000) ? string.Empty : this.m__E001.Description._E000());
		_itemLabels._E004(this.m__E001.GetTruncatedWeight + _E914._E000(45551)._E000());
		_descriptionPanel.SetActive(this._E000);
		_examineCharacteristicPanel._E000(this.m__E000);
		List<_E353> list = this.m__E001.Qualities.Where((_E353 _E000) => _E000.DisplayType == EQualityDisplayType.FullBar).ToList();
		List<_E353> list2 = this.m__E001.Qualities.Where((_E353 _E000) => _E000.DisplayType == EQualityDisplayType.Compact).ToList();
		if (this.m__E012 != null && this.m__E011 != null)
		{
			this.m__E012.Dispose();
			this.m__E011.Dispose();
		}
		this.m__E012 = new _E833<_E353, CharacteristicPanel>(list, _charPanelTemplate, _charPanelContainer, delegate(_E353 _E000, CharacteristicPanel _E001)
		{
			_E001._E000(_E000, this._E000);
		});
		this.m__E011 = new _E833<_E353, CompactCharacteristicPanel>(list2, _compactCharTemplate, _compactPanel, delegate(_E353 _E000, CompactCharacteristicPanel _E001)
		{
			_E001._E000(_E000, this._E000);
		});
		_modsPanel.gameObject.SetActive(weapon != null);
		_masteringBg.gameObject.SetActive(weapon != null);
		_masteringText.gameObject.SetActive(weapon != null);
		if (weapon != null)
		{
			if (this._E000)
			{
				_itemLabels._E002(_E914._E000(45483) + weapon.Template.weapClass, _E001: true);
			}
			if (this.m__E010 != null)
			{
				bool flag = this.m__E010.Mastering.ContainsKey(weapon.TemplateId);
				_E354 obj = new _E354(_E914._E000(45953));
				obj.Name = string.Format(_E914._E000(45967), (!flag) ? 1 : (this.m__E010.Mastering[weapon.TemplateId].Level + 1));
				_E354 obj2 = obj;
				MasteringCharacteristicPanel masteringCharacteristicPanel = _charMastering as MasteringCharacteristicPanel;
				if (masteringCharacteristicPanel != null)
				{
					masteringCharacteristicPanel.MaxVal = 1500;
				}
				if (flag)
				{
					obj2.Base = () => this._E000 ? ((int)(this.m__E010.Mastering[weapon.TemplateId].LevelProgress * (float)this.m__E010.Mastering[weapon.TemplateId].LevelingTreshold)) : 0;
					if (masteringCharacteristicPanel != null)
					{
						masteringCharacteristicPanel.MaxVal = this.m__E010.Mastering[weapon.TemplateId].LevelingTreshold;
						obj2.Range = new Vector2(0f, this.m__E010.Mastering[weapon.TemplateId].LevelingTreshold);
					}
				}
				_charMastering.Dispose();
				UI._E000(_charMastering);
				_charMastering._E000(obj2, this._E000);
				_masteringText.text = string.Format(_E914._E000(45159), (!flag) ? 1 : (this.m__E010.Mastering[weapon.TemplateId].Level + 1));
				_E004(weapon);
				_modsContainer.localPosition = new Vector3(0f, _modsContainer.localPosition.y, _modsContainer.localPosition.z);
				_charDurability.Dispose();
				UI._E000(_charDurability);
				_charDurability._E000(this.m__E001.Qualities.Find((_E353 _E000) => _E000.Name == _E914._E000(11280)), this._E000, ((IRepairable)this.m__E001).PeakDurability);
				this.m__E001._E0CD();
				_charDurability.gameObject.SetActive(this._E000);
				_charMastering.gameObject.SetActive(this._E000);
			}
		}
		if (this.m__E001 is Mod mod)
		{
			IEnumerable<Weapon> enumerable = mod._E000(this.m__E00B);
			List<string> list3 = new List<string>();
			foreach (Weapon item2 in enumerable)
			{
				string item = item2.ShortName._E000() + _E914._E000(7270) + _E00A(item2) + _E914._E000(7275);
				if (!list3.Contains(item))
				{
					list3.Add(item);
				}
			}
			if (this.m__E013 != null)
			{
				this.m__E013.Dispose();
			}
			this.m__E013 = new _E833<_E353, CompactCharacteristicDropdownPanel>(new List<_E353>
			{
				new _E353(_E914._E000(46935))
				{
					Name = _E914._E000(46912)._E000(),
					StringValue = () => (list3.Count <= 0) ? _E914._E000(47013)._E000() : list3._E001(_E914._E000(12001), _E002: false),
					DisplayType = EQualityDisplayType.Compact
				}
			}, _compactCharDropdownTemplate, _compactPanel, delegate(_E353 _E000, CompactCharacteristicDropdownPanel _E001)
			{
				_E001._E000(_E000, this._E000);
			});
		}
		_examineCharacteristicPanel.gameObject.SetActive(!this._E000);
		_cameraImage._E002((!this._E000) ? new Color32(0, 0, 0, byte.MaxValue) : ((Color32)Color.white));
	}

	private void _E002(bool _E000)
	{
		if (this.m__E00E.CurrentAssortment != null)
		{
			this.m__E00E.CurrentAssortment._E002 += _E003;
		}
	}

	public void _E003(Item _E000)
	{
		if (_E000 == this.m__E001)
		{
			Close();
		}
	}

	private void _E004(_E284 _E000)
	{
		if (!this._E000)
		{
			_modsPanel.gameObject.SetActive(value: false);
			return;
		}
		this.m__E008 = _E000.AllSlots.ToArray();
		Slot[] array = this.m__E008;
		foreach (Slot slot in array)
		{
			ModSlotView modSlotView = UnityEngine.Object.Instantiate(_modSlotViewPrefab);
			modSlotView.transform.SetParent(_modsContainer);
			modSlotView.transform.localPosition = Vector3.zero;
			modSlotView.transform.localScale = Vector3.one;
			modSlotView._E000(_E005(this.m__E006, slot), _itemTooltip);
			modSlotView._E2C7(slot, this.m__E002, this.m__E004, this.m__E00F, this.m__E010);
		}
	}

	private KeyValuePair<EModLockedState, string> _E005(EIngameStatus _E000, Slot _E001)
	{
		Mod mod = _E001.ContainedItem as Mod;
		if (this.m__E00D)
		{
			return new KeyValuePair<EModLockedState, string>(EModLockedState.TraderLock, _E914._E000(46910) + _E914._E000(46890)._E000() + _E914._E000(45905));
		}
		if (_E000 == EIngameStatus.Gameplay && ((mod != null && !mod.RaidModdable) || (this.m__E001 as _E284).GetVitalParts.Contains(_E001)))
		{
			return new KeyValuePair<EModLockedState, string>(EModLockedState.RaidLock, _E914._E000(46910) + _E914._E000(46870)._E000() + _E914._E000(45905));
		}
		if (_E000 == EIngameStatus.MainMenu && (this.m__E001 as _E284).GetVitalParts.Contains(_E001) && this.m__E002._E000(this.m__E001))
		{
			return new KeyValuePair<EModLockedState, string>(EModLockedState.RaidLock, _E914._E000(46910) + _E914._E000(46876)._E000() + _E914._E000(45905));
		}
		return new KeyValuePair<EModLockedState, string>(EModLockedState.Unlocked, string.Empty);
	}

	private void _E006()
	{
		base.transform._E004(_placeholder);
	}

	private void _E007()
	{
		for (int num = _modsContainer.childCount - 1; num >= 0; num--)
		{
			_modsContainer.GetChild(num).GetComponent<ModSlotView>()._E2BA();
			UnityEngine.Object.DestroyImmediate(_modsContainer.GetChild(num).gameObject);
		}
	}

	private void _E008(_E334 _E000)
	{
		_E360 obj = _E000.To as _E360;
		if (_E000.Status == CommandStatus.Succeed && obj != null)
		{
			if (this.m__E008 != null && this.m__E008.Contains(obj.Slot))
			{
				_E00D();
			}
			if (_E000.Item == this.m__E001)
			{
				Close();
			}
		}
	}

	private void _E009(_E336 _E000)
	{
		if (_E000.Item.TemplateId == this.m__E001.TemplateId && _E000.Status == CommandStatus.Succeed)
		{
			_E001();
			_cameraImage._E002(Color.white);
		}
		_examineCharacteristicPanel._E000(this.m__E000);
		_interactionButtonsPanel._E001();
	}

	private static string _E00A(Item _E000)
	{
		Item parentItem = _E000.Parent.Container.ParentItem;
		if (parentItem is _E2D3 || parentItem is _E2D9 || parentItem is _E2B2)
		{
			return _E914._E000(47098)._E000();
		}
		if (parentItem is _E2E1)
		{
			return _E914._E000(47077)._E000();
		}
		return _E914._E000(47087)._E000();
	}

	private void _E00B(_E335 _E000)
	{
		_E360 obj = _E000.From as _E360;
		if (_E000.Status == CommandStatus.Succeed)
		{
			if (obj != null && this.m__E008 != null && this.m__E008.Contains(obj.Slot))
			{
				_E00D();
			}
			if (_E000.Item == this.m__E001)
			{
				Close();
			}
		}
	}

	private void _E00C(Action _E000, string _E001)
	{
		if (_messageWindow.isActiveAndEnabled)
		{
			_messageWindow._E003();
		}
		_messageWindow._E000(new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f), _E914._E000(47062)._E000(), _E914._E000(47041)._E000() + _E914._E000(24357) + _E001._E000() + _E914._E000(47008), delegate
		{
			_E000();
			_messageWindow._E003();
		}, delegate
		{
			_messageWindow._E003();
		}, 0f);
	}

	private void _E00D()
	{
		WeaponPreview._E000(this.m__E001);
		if (this.m__E001 is Weapon weapon)
		{
			weapon._E0CD();
		}
		if (this.m__E001 is _E284)
		{
			_E007();
			_E004(this.m__E001 as _E284);
		}
		_itemLabels._E004(this.m__E001.GetTruncatedWeight + _E914._E000(45551)._E000());
	}

	public override void Close()
	{
		base.Close();
		this.m__E003._E008 -= _E008;
		this.m__E003._E009 -= _E00B;
		this.m__E003._E00C -= _E009;
		if (this.m__E00E != null)
		{
			this.m__E00E.AssortmentChanged._E003(_E002);
			if (this.m__E00E.CurrentAssortment != null)
			{
				this.m__E00E.CurrentAssortment._E002 -= _E003;
			}
		}
		_E007();
		_interactionButtonsPanel.Close();
		if (_messageWindow.isActiveAndEnabled)
		{
			_messageWindow._E003();
		}
		if (WeaponPreview != null)
		{
			WeaponPreview._E004();
		}
		_cameraImage._E000(null);
		_E77A._E000(ECursorType.Idle);
		if (this.m__E00A != null)
		{
			this.m__E00A(this);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		this.m__E009(this);
	}

	[CompilerGenerated]
	private void _E00E(PointerEventData _E000)
	{
		base.transform.localPosition = base.transform.localPosition + (Vector3)_E000.delta;
		_E006();
	}

	[CompilerGenerated]
	private void _E00F(PointerEventData _E000)
	{
		this.m__E009(this);
	}

	[CompilerGenerated]
	private void _E010(Action _E000)
	{
		_E00C(_E000, (!this._E000) ? _E914._E000(42007)._E000() : this.m__E001.Name);
	}

	[CompilerGenerated]
	private static bool _E011(_E353 _E000)
	{
		return _E000.DisplayType == EQualityDisplayType.FullBar;
	}

	[CompilerGenerated]
	private static bool _E012(_E353 _E000)
	{
		return _E000.DisplayType == EQualityDisplayType.Compact;
	}

	[CompilerGenerated]
	private static bool _E013(_E353 _E000)
	{
		return _E000.Name == _E914._E000(11280);
	}
}
