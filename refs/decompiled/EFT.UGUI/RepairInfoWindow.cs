using System;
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

public class RepairInfoWindow : UIElement, IEventSystemHandler, IPointerClickHandler
{
	[CompilerGenerated]
	private sealed class _E7B5
	{
		internal _E51A _E000;

		internal Weapon _E001;

		internal RepairInfoWindow _E002;

		internal float _E000()
		{
			return _E002._E000 ? ((int)(this._E000.Mastering[_E001.TemplateId].LevelProgress * (float)this._E000.Mastering[_E001.TemplateId].LevelingTreshold)) : 0;
		}
	}

	[CompilerGenerated]
	private sealed class _E7B6
	{
		internal IRepairable _E000;

		internal RepairInfoWindow _E001;

		internal void _E000(string _E000)
		{
			if (!string.IsNullOrEmpty(_E000))
			{
				Debug.LogError(_E914._E000(46211) + _E000);
				return;
			}
			_E001._repairProcess.SetActive(value: false);
			this._E000.MaxDurability -= _E001._repairerParameters.RepairQuality * this._E000.MaxDurability / 100f;
			this._E000.Durability += _E001._repairerParameters.RepairAmount;
			if (this._E000.Durability > this._E000.MaxDurability)
			{
				this._E000.Durability = this._E000.MaxDurability;
			}
			if (this._E000.MaxDurability - this._E000.Durability < 0.1f)
			{
				this._E000.Durability = this._E000.MaxDurability;
			}
			_E001.m__E000._E0CD();
			_E001.m__E001._E2C8();
			_E001._repairerParameters._E001();
			_E001._repairerParameters._E004();
			_E001._repairWarningStatusPanel._E001(ERepairStatusWarning.BrokenItem, _E001.m__E009.Base() <= 1f);
			PreloaderUI._E006(_E914._E000(46439)._E000() + _E914._E000(24357) + Math.Round(this._E000.Durability, 1));
		}
	}

	[SerializeField]
	private RectTransform _placeholder;

	[SerializeField]
	private GameObject _captionPanel;

	[SerializeField]
	private Button _closeButton;

	[SerializeField]
	private Text _masteringLabel;

	[SerializeField]
	private RepairerParametersPanel _repairerParameters;

	[SerializeField]
	private RepairWarningStatusPanel _repairWarningStatusPanel;

	[SerializeField]
	private Transform _charPanelContainer;

	[SerializeField]
	private ModSlotView _modSlotViewPrefab;

	[SerializeField]
	private Transform _modsPanel;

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
	private UIButtonSpawner _repairButton;

	[SerializeField]
	private GameObject _repairProcess;

	public WeaponPreview WeaponPreview;

	private new Item m__E000;

	private new ItemView m__E001;

	private _E6A1 m__E002;

	private _E357 m__E003;

	private _E355 m__E004;

	private Vector3 m__E005;

	private Slot[] m__E006;

	private Action<RepairInfoWindow> m__E007;

	private Action<RepairInfoWindow> m__E008;

	private _E353 m__E009;

	private _E353 m__E00A;

	[CompilerGenerated]
	private static Predicate<_E353> m__E00B;

	[CompilerGenerated]
	private static Predicate<_E353> _E00C;

	private new bool _E000 => this.m__E003._E0D6(this.m__E000);

	private void Awake()
	{
		_captionPanel.GetComponent<DragTrigger>()._E001 += delegate
		{
			this.m__E007(this);
		};
		_captionPanel.AddComponent<DragTrigger>()._E000 += delegate(PointerEventData _E000)
		{
			base.transform.localPosition = base.transform.localPosition + (Vector3)_E000.delta;
			_E004();
		};
		_closeButton.onClick.AddListener(Close);
		_rightStretchButton._E000(base.transform as RectTransform, 650f, 1000f, StretchType.Horizontal);
		_repairButton.SpawnedObject.onClick.AddListener(_E002);
	}

	public void _E000(ItemView _E000, _E326 _E001, _E357 _E002, _E67E._E690 _E003, _E6A1 _E004, _E51A _E005, Action<RepairInfoWindow> _E006, WeaponPreview _E007, Action<RepairInfoWindow> _E008)
	{
		base._E000();
		this._E004();
		this.m__E001 = _E000;
		this.m__E000 = _E000.Item;
		this.m__E000._E0CD();
		this.m__E002 = _E004;
		this.m__E009 = this.m__E000.Qualities.Find((_E353 obj3) => obj3.Name == _E914._E000(11280));
		this.m__E00A = this.m__E000.Qualities.Find((_E353 obj3) => obj3.Name == _E914._E000(11302));
		_repairerParameters._E000(this.m__E000, _E001, _E003.ToArray(), this.m__E009, this.m__E00A);
		_repairWarningStatusPanel._E001(ERepairStatusWarning.BrokenItem, this.m__E009.Base() <= 1f);
		WeaponPreview = _E007;
		_cameraImage._E000(WeaponPreview.WeaponPreviewCamera);
		_itemLabels._E000(WeaponPreview);
		this.m__E007 = _E006;
		this.m__E008 = _E008;
		this.m__E003 = _E002;
		this.m__E004 = this.m__E000.Parent._E000();
		this.m__E004._E008 += this._E005;
		this.m__E004._E009 += this._E006;
		WeaponPreview._E000(this.m__E000);
		WeaponPreview._E005(-1.5f);
		Weapon weapon = this.m__E000 as Weapon;
		_masteringLabel.gameObject.SetActive(weapon != null);
		if (_E005 != null && weapon != null)
		{
			bool flag = _E005.Mastering.ContainsKey(weapon.TemplateId);
			_E354 obj = new _E354(_E914._E000(45953));
			obj.Name = string.Format(_E914._E000(45967), (!flag) ? 1 : (_E005.Mastering[weapon.TemplateId].Level + 1));
			_E354 obj2 = obj;
			if (flag)
			{
				obj2.Base = () => this._E000 ? ((int)(_E005.Mastering[weapon.TemplateId].LevelProgress * (float)_E005.Mastering[weapon.TemplateId].LevelingTreshold)) : 0;
			}
			_masteringLabel.text = string.Format(_E914._E000(45159), (!flag) ? 1 : (_E005.Mastering[weapon.TemplateId].Level + 1));
		}
		this._E001();
	}

	private new void _E001()
	{
		Type type = this.m__E000.GetType();
		_itemLabels._E001(_E914._E000(46257)._E000() + ((!this._E000) ? _E914._E000(42007)._E000() : this.m__E000.Name._E000()));
		_itemLabels._E002((!this._E000) ? _E914._E000(38831) : type.Name);
		_itemLabels._E004(this.m__E000.GetTruncatedWeight + _E914._E000(45551)._E000());
	}

	private void _E002()
	{
		IRepairable repairable = this.m__E000 as IRepairable;
		if (repairable == null)
		{
			Debug.LogError(_E914._E000(46264) + this.m__E000.GetType());
		}
		else
		{
			if (_repairerParameters.RepairAmount <= 0f)
			{
				return;
			}
			_repairProcess.SetActive(value: true);
			this.m__E002._E275(_repairerParameters.CurrentTrader.Info._id, new _E6B7[1]
			{
				new _E6B7(this.m__E000.Id, _repairerParameters.RepairAmount)
			}, delegate(string _E000)
			{
				if (!string.IsNullOrEmpty(_E000))
				{
					Debug.LogError(_E914._E000(46211) + _E000);
				}
				else
				{
					_repairProcess.SetActive(value: false);
					repairable.MaxDurability -= _repairerParameters.RepairQuality * repairable.MaxDurability / 100f;
					repairable.Durability += _repairerParameters.RepairAmount;
					if (repairable.Durability > repairable.MaxDurability)
					{
						repairable.Durability = repairable.MaxDurability;
					}
					if (repairable.MaxDurability - repairable.Durability < 0.1f)
					{
						repairable.Durability = repairable.MaxDurability;
					}
					this.m__E000._E0CD();
					this.m__E001._E2C8();
					_repairerParameters._E001();
					_repairerParameters._E004();
					_repairWarningStatusPanel._E001(ERepairStatusWarning.BrokenItem, this.m__E009.Base() <= 1f);
					PreloaderUI._E006(_E914._E000(46439)._E000() + _E914._E000(24357) + Math.Round(repairable.Durability, 1));
				}
			});
		}
	}

	public void _E003(Item _E000)
	{
		if (_E000 == this.m__E000)
		{
			Close();
		}
	}

	private void _E004()
	{
		base.transform._E004(_placeholder);
	}

	private void _E005(_E334 _E000)
	{
		_E360 obj = _E000.To as _E360;
		if (_E000.Status == CommandStatus.Succeed && obj != null)
		{
			if (this.m__E006 != null && this.m__E006.Contains(obj.Slot))
			{
				_E007();
			}
			_repairerParameters._E001();
			if (_E000.Item == this.m__E000)
			{
				Close();
			}
		}
	}

	private void _E006(_E335 _E000)
	{
		_E360 obj = _E000.From as _E360;
		if (_E000.Status == CommandStatus.Succeed)
		{
			if (obj != null && this.m__E006 != null && this.m__E006.Contains(obj.Slot))
			{
				_E007();
			}
			_repairerParameters._E001();
			if (_E000.Item == this.m__E000)
			{
				Close();
			}
		}
	}

	private void _E007()
	{
		WeaponPreview._E000(this.m__E000);
		this.m__E000._E0CD();
		_itemLabels._E004(this.m__E000.GetTruncatedWeight + _E914._E000(45551)._E000());
	}

	public override void Close()
	{
		base.Close();
		this.m__E004._E008 -= _E005;
		this.m__E004._E009 -= _E006;
		if (_messageWindow.isActiveAndEnabled)
		{
			_messageWindow._E003();
		}
		if (WeaponPreview != null)
		{
			WeaponPreview._E004();
		}
		_repairerParameters.Close();
		_cameraImage._E000(null);
		_E77A._E000(ECursorType.Idle);
		if (this.m__E008 != null)
		{
			this.m__E008(this);
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		this.m__E007(this);
	}

	[CompilerGenerated]
	private void _E008(PointerEventData _E000)
	{
		this.m__E007(this);
	}

	[CompilerGenerated]
	private void _E009(PointerEventData _E000)
	{
		base.transform.localPosition = base.transform.localPosition + (Vector3)_E000.delta;
		_E004();
	}

	[CompilerGenerated]
	private static bool _E00A(_E353 _E000)
	{
		return _E000.Name == _E914._E000(11280);
	}

	[CompilerGenerated]
	private static bool _E00B(_E353 _E000)
	{
		return _E000.Name == _E914._E000(11302);
	}
}
