using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SkillIcon : UIElement
{
	[CompilerGenerated]
	private sealed class _E807
	{
		internal _E51A _E000;

		internal _E527 _E001;

		internal SkillIcon _E002;

		internal void _E000(Action _E000)
		{
			this._E000._E000 += _E000;
		}

		internal void _E001(Action _E000)
		{
			this._E000._E000 -= _E000;
		}

		internal void _E002(Action _E000)
		{
			((_E529)this._E001)._E000 += _E000;
		}

		internal void _E003(Action _E000)
		{
			((_E529)this._E001)._E000 -= _E000;
		}

		internal void _E004()
		{
			bool isEliteLevel = this._E002.m__E000.IsEliteLevel;
			this._E002._progress.text = ((!isEliteLevel) ? string.Format(_E914._E000(89583), (int)(this._E002.m__E000.LevelProgress * (float)this._E002.m__E000.LevelExp), this._E002.m__E000.LevelExp) : _E914._E000(87725));
			this._E002._border.color = ((!isEliteLevel) ? Color.white : SkillIcon.m__E002);
			this._E002._levelPanel._E000(this._E002.m__E000);
		}
	}

	[SerializeField]
	private Image _border;

	[SerializeField]
	private Text _progress;

	[SerializeField]
	private Image _icon;

	[SerializeField]
	private Button _levelUpButton;

	[SerializeField]
	private Image _levelUpImage;

	[SerializeField]
	private Image _levelUpGlow;

	[SerializeField]
	private SkillLevelPanel _levelPanel;

	[SerializeField]
	private SkillClassIcon _classIcon;

	[SerializeField]
	private GameObject _mastering;

	[SerializeField]
	private Text _masteringText;

	private new _E527 m__E000;

	private new bool m__E001;

	private static readonly Color m__E002;

	private static readonly Dictionary<ESkillId, string> m__E003;

	private Action<bool, PointerEventData> m__E004;

	private _E51A m__E005;

	static SkillIcon()
	{
		SkillIcon.m__E002 = new Color32(183, 112, 0, byte.MaxValue);
		SkillIcon.m__E003 = new Dictionary<ESkillId, string>
		{
			{
				ESkillId.Endurance,
				_E914._E000(86618)
			},
			{
				ESkillId.Strength,
				_E914._E000(86607)
			},
			{
				ESkillId.Vitality,
				_E914._E000(86589)
			},
			{
				ESkillId.Health,
				_E914._E000(86547)
			},
			{
				ESkillId.Immunity,
				_E914._E000(86531)
			},
			{
				ESkillId.Metabolism,
				_E914._E000(86769)
			},
			{
				ESkillId.StressResistance,
				_E914._E000(86757)
			},
			{
				ESkillId.Perception,
				_E914._E000(86749)
			},
			{
				ESkillId.Intellect,
				_E914._E000(86707)
			},
			{
				ESkillId.Attention,
				_E914._E000(89774)
			},
			{
				ESkillId.Charisma,
				_E914._E000(86690)
			},
			{
				ESkillId.Memory,
				_E914._E000(86674)
			},
			{
				ESkillId.Pistol,
				_E914._E000(86684)
			},
			{
				ESkillId.Revolver,
				_E914._E000(86669)
			},
			{
				ESkillId.SMG,
				_E914._E000(86908)
			},
			{
				ESkillId.Assault,
				_E914._E000(86888)
			},
			{
				ESkillId.Shotgun,
				_E914._E000(86851)
			},
			{
				ESkillId.Sniper,
				_E914._E000(86835)
			},
			{
				ESkillId.LMG,
				_E914._E000(86823)
			},
			{
				ESkillId.HMG,
				_E914._E000(86803)
			},
			{
				ESkillId.Launcher,
				_E914._E000(86815)
			},
			{
				ESkillId.AttachedLauncher,
				_E914._E000(86798)
			},
			{
				ESkillId.Throwing,
				_E914._E000(87034)
			},
			{
				ESkillId.Misc,
				_E914._E000(86815)
			},
			{
				ESkillId.Melee,
				_E914._E000(87018)
			},
			{
				ESkillId.DMR,
				_E914._E000(86997)
			},
			{
				ESkillId.DrawMaster,
				_E914._E000(86977)
			},
			{
				ESkillId.AimMaster,
				_E914._E000(86965)
			},
			{
				ESkillId.RecoilControl,
				_E914._E000(86952)
			},
			{
				ESkillId.TroubleShooting,
				_E914._E000(86915)
			},
			{
				ESkillId.Sniping,
				_E914._E000(86132)
			},
			{
				ESkillId.CovertMovement,
				_E914._E000(86122)
			},
			{
				ESkillId.ProneMovement,
				_E914._E000(86081)
			},
			{
				ESkillId.FirstAid,
				_E914._E000(86073)
			},
			{
				ESkillId.FieldMedicine,
				_E914._E000(86034)
			},
			{
				ESkillId.LightVests,
				_E914._E000(86027)
			},
			{
				ESkillId.HeavyVests,
				_E914._E000(86270)
			},
			{
				ESkillId.WeaponModding,
				_E914._E000(86225)
			},
			{
				ESkillId.AdvancedModding,
				_E914._E000(86220)
			},
			{
				ESkillId.NightOps,
				_E914._E000(86188)
			},
			{
				ESkillId.SilentOps,
				_E914._E000(86154)
			},
			{
				ESkillId.Lockpicking,
				_E914._E000(86375)
			},
			{
				ESkillId.Search,
				_E914._E000(86361)
			},
			{
				ESkillId.WeaponTreatment,
				_E914._E000(86344)
			},
			{
				ESkillId.Freetrading,
				_E914._E000(86310)
			},
			{
				ESkillId.Auctions,
				_E914._E000(86296)
			},
			{
				ESkillId.Cleanoperations,
				_E914._E000(86285)
			},
			{
				ESkillId.Barter,
				_E914._E000(86507)
			},
			{
				ESkillId.Shadowconnections,
				_E914._E000(86490)
			},
			{
				ESkillId.Taskperformance,
				_E914._E000(86454)
			},
			{
				ESkillId.BearAssaultoperations,
				_E914._E000(86444)
			},
			{
				ESkillId.BearAuthority,
				_E914._E000(86413)
			},
			{
				ESkillId.BearAksystems,
				_E914._E000(87654)
			},
			{
				ESkillId.BearHeavycaliber,
				_E914._E000(87647)
			},
			{
				ESkillId.BearRawpower,
				_E914._E000(87605)
			},
			{
				ESkillId.UsecArsystems,
				_E914._E000(87599)
			},
			{
				ESkillId.UsecDeepweaponmodding,
				_E914._E000(87552)
			},
			{
				ESkillId.UsecLongrangeoptics,
				_E914._E000(87777)
			},
			{
				ESkillId.UsecNegotiations,
				_E914._E000(87772)
			},
			{
				ESkillId.UsecTactics,
				_E914._E000(87738)
			}
		};
	}

	private void Awake()
	{
		HoverTrigger hoverTrigger = _icon.gameObject.AddComponent<HoverTrigger>();
		hoverTrigger._E000 += delegate(PointerEventData _E000)
		{
			this.m__E001 = true;
			_E001();
			this.m__E004(arg1: true, _E000);
		};
		hoverTrigger._E001 += delegate(PointerEventData _E000)
		{
			this.m__E001 = false;
			_levelUpGlow.gameObject.SetActive(value: false);
			this.m__E004(arg1: false, _E000);
		};
		_levelUpButton.onClick.AddListener(delegate
		{
			this.m__E000._E002();
			_E001();
		});
	}

	private static Sprite _E000(_E527 _E000)
	{
		string value;
		return (!SkillIcon.m__E003.TryGetValue(_E000.Id, out value)) ? null : Resources.Load<Sprite>(_E914._E000(89403) + value);
	}

	private new void _E001()
	{
		bool flag = !this.m__E000.IsEliteLevel && this.m__E005.ExtraSkillsPoints > 0;
		_levelUpImage.gameObject.SetActive(flag);
		_levelUpGlow.gameObject.SetActive(flag && this.m__E001);
		_levelUpButton.interactable = flag;
	}

	public void _E002(_E51A _E000, _E527 _E001, Action<bool, PointerEventData> _E002)
	{
		base._E000();
		this.m__E004 = _E002;
		this.m__E005 = _E000;
		this.m__E000 = _E001;
		_classIcon._E000(_E001.Class);
		_icon.sprite = SkillIcon._E000(_E001);
		UI._E005(delegate(Action value)
		{
			_E000._E000 += value;
		}, delegate(Action value)
		{
			_E000._E000 -= value;
		}, this._E001);
		UI._E005(delegate(Action value)
		{
			((_E529)_E001)._E000 += value;
		}, delegate(Action value)
		{
			((_E529)_E001)._E000 -= value;
		}, delegate
		{
			bool isEliteLevel = this.m__E000.IsEliteLevel;
			_progress.text = ((!isEliteLevel) ? string.Format(_E914._E000(89583), (int)(this.m__E000.LevelProgress * (float)this.m__E000.LevelExp), this.m__E000.LevelExp) : _E914._E000(87725));
			_border.color = ((!isEliteLevel) ? Color.white : SkillIcon.m__E002);
			_levelPanel._E000(this.m__E000);
		});
	}

	[CompilerGenerated]
	private void _E003(PointerEventData _E000)
	{
		this.m__E001 = true;
		_E001();
		this.m__E004(arg1: true, _E000);
	}

	[CompilerGenerated]
	private void _E004(PointerEventData _E000)
	{
		this.m__E001 = false;
		_levelUpGlow.gameObject.SetActive(value: false);
		this.m__E004(arg1: false, _E000);
	}

	[CompilerGenerated]
	private void _E005()
	{
		this.m__E000._E002();
		_E001();
	}
}
