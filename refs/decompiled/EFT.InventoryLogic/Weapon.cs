using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.InventoryLogic;

[Serializable]
public class Weapon : _E284, IApplicable, IRepairable
{
	public enum EErgonomicModifier
	{
		Armor
	}

	[Flags]
	public enum EFireMode : byte
	{
		fullauto = 0,
		single = 1,
		doublet = 2,
		burst = single | doublet
	}

	public enum EReloadMode
	{
		ExternalMagazine,
		InternalMagazine,
		OnlyBarrel
	}

	public enum EMalfunctionState : byte
	{
		None,
		Misfire,
		Jam
	}

	[CompilerGenerated]
	private sealed class _E2EA
	{
		internal _E354 _E000;

		internal Weapon _E001;

		internal Slot _E000(Slot _E000)
		{
			return new Slot(_E000, this._E001);
		}

		internal float _E001()
		{
			return this._E001.MaxDurability;
		}

		internal float _E002()
		{
			return this._E001.Durability;
		}

		internal float _E003()
		{
			return this._E000.Base() - this._E001.Durability;
		}

		internal float _E004()
		{
			return this._E001.Template.Ergonomics;
		}

		internal float _E005()
		{
			return this._E001.GetErgonomicsDelta;
		}

		internal float _E006()
		{
			return this._E001.GetCenterOfImpactBase;
		}

		internal float _E007()
		{
			return this._E001.GetCenterOfImpactDelta;
		}

		internal float _E008()
		{
			return this._E001.GetRecoilBase;
		}

		internal float _E009()
		{
			return this._E001.GetRecoilDelta;
		}

		internal float _E00A()
		{
			return this._E001.GetVelocityBase * (1f + this._E001.Template.Velocity / 100f);
		}

		internal float _E00B()
		{
			return this._E001.GetVelocityDelta;
		}

		internal string _E00C()
		{
			return this._E001.GetVelocityBase * (1f + this._E001.Template.Velocity / 100f) + _E914._E000(24357) + _E914._E000(11298)._E000();
		}

		internal float _E00D()
		{
			return this._E001.WeapFireType.Length;
		}

		internal string _E00E()
		{
			return this._E001.WeapFireType._E001(_E914._E000(26671));
		}

		internal float _E00F()
		{
			return this._E001.Template.ammoCaliber.Length;
		}

		internal string _E010()
		{
			return this._E001.Template.ammoCaliber;
		}

		internal float _E011()
		{
			return this._E001.Template.bFirerate;
		}

		internal string _E012()
		{
			return this._E001.Template.bFirerate + _E914._E000(24357) + _E914._E000(14752)._E000();
		}

		internal float _E013()
		{
			return this._E001.Template.bEffDist;
		}

		internal string _E014()
		{
			return this._E001.Template.bEffDist + _E914._E000(24357) + _E914._E000(14378)._E000();
		}
	}

	[CompilerGenerated]
	private sealed class _E2EB
	{
		internal string _E000;

		internal bool _E000(Slot _E000)
		{
			return _E000.ID == this._E000;
		}

		internal bool _E001(Slot _E000)
		{
			return _E000.ID == this._E000;
		}

		internal bool _E002(_E23C _E000)
		{
			return _E000.ID == this._E000;
		}
	}

	public Slot[] Chambers;

	protected float _ergonomicModifier;

	protected Dictionary<EErgonomicModifier, float> _ergonomicModifiers = new Dictionary<EErgonomicModifier, float>();

	public WeaponType WeaponType;

	public int selectedFiremodIndex;

	public EMalfunctionState MalfunctionState;

	private Slot _magSlotCache;

	public EReloadMode ReloadMode => GetTemplate<WeaponTemplate>().ReloadMode;

	public EFireMode[] WeapFireType => GetTemplate<WeaponTemplate>().weapFireType;

	public float RecoilForceBack => GetTemplate<WeaponTemplate>().RecoilForceBack;

	public bool IsBoltCatch => GetTemplate<WeaponTemplate>().isBoltCatch;

	[_E25E]
	public float Durability { get; set; }

	[_E25E]
	public float MaxDurability { get; set; }

	public int PeakDurability { get; set; }

	public int DeviationCurve => Template.DeviationCurve;

	public int DeviationMax => Template.DeviationMax;

	public float GetRecoilBase => Template.RecoilForceUp + Template.RecoilForceBack;

	public float GetRecoilDelta => GetMods.Sum((Mod _E000) => _E000.Template.Recoil) / 100f;

	public float GetErgonomicsTotal => Template.Ergonomics * (1f + GetErgonomicsDelta);

	public float GetErgonomicsDelta => (GetMods.Sum((Mod _E000) => _E000.Template.Ergonomics) + _ergonomicModifier) / 100f;

	public float GetCenterOfImpactBase => (_E005<_E268>() == null) ? Template.CenterOfImpact : _E005<_E268>().Template.CenterOfImpact;

	public float GetCenterOfImpactDelta => (float)GetMods.Sum((Mod _E000) => _E000.Template.Accuracy) / 100f;

	public float GetVelocityBase
	{
		get
		{
			Slot slot = Chambers.FirstOrDefault();
			if (slot == null)
			{
				return 0f;
			}
			_E24F obj = slot.Filters.FirstOrDefault();
			string key = obj.AcceptableNodes.FirstOrDefault();
			return (_E049<_E25D>.Instance.ItemTemplates[key] as AmmoTemplate).InitialSpeed;
		}
	}

	public float GetVelocityDelta => (float)GetMods.Sum((Mod _E000) => _E000.Template.Velocity) / 100f;

	public override IEnumerable<IContainer> Containers => base.Containers.Concat(Chambers);

	public override List<EItemInfoButton> GetItemInteractionButtons
	{
		get
		{
			List<EItemInfoButton> list = new List<EItemInfoButton>();
			list.Add(EItemInfoButton.Modding);
			list.Add(EItemInfoButton.Repair);
			list.Add(EItemInfoButton.Reload);
			list.Add(EItemInfoButton.Load);
			list.Add(EItemInfoButton.Unload);
			list.Add(EItemInfoButton.FindAmmo);
			list.Add(EItemInfoButton.Equip);
			list.Add(EItemInfoButton.Unequip);
			list.Add(EItemInfoButton.Examine);
			list.Add(EItemInfoButton.Dispose);
			return list;
		}
	}

	public new WeaponTemplate Template => GetTemplate<WeaponTemplate>();

	public EFireMode SelectedFireMod => GetTemplate<WeaponTemplate>().weapFireType[selectedFiremodIndex];

	public int ChamberAmmoCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < Chambers.Length; i++)
			{
				_E260 obj = Chambers[i].ContainedItem as _E260;
				num += ((obj != null && !obj.IsUsed) ? 1 : 0);
			}
			return num;
		}
	}

	public int shellsInChamberCount
	{
		get
		{
			int num = 0;
			for (int i = 0; i < Chambers.Length; i++)
			{
				_E260 obj = Chambers[i].ContainedItem as _E260;
				num += ((obj != null && obj.IsUsed) ? 1 : 0);
			}
			return num;
		}
	}

	public Mod[] GetMods => AllSlots.Select((Slot _E000) => _E000.ContainedItem).OfType<Mod>().ToArray();

	public override IEnumerable<Slot> AllSlots => base.AllSlots.Concat(Chambers);

	public Weapon(string _E000, WeaponTemplate _E001)
		: base(_E000, _E001)
	{
		Weapon weapon = this;
		Durability = 100f;
		MaxDurability = 100f;
		PeakDurability = 100;
		Chambers = Array.ConvertAll(_E001.Chambers, (Slot slot) => new Slot(slot, weapon));
		Qualities = new List<_E353>();
		_E354 obj = new _E354(_E914._E000(11302))
		{
			Name = _E914._E000(11302),
			Base = () => weapon.MaxDurability,
			DisplayType = EQualityDisplayType.Special,
			Range = new Vector2(0f, PeakDurability)
		};
		Qualities.Add(new _E354(_E914._E000(11280))
		{
			Name = _E914._E000(11280),
			Base = () => weapon.Durability,
			Delta = () => obj.Base() - weapon.Durability,
			DisplayType = EQualityDisplayType.Special,
			Range = new Vector2(0f, PeakDurability)
		});
		Qualities.Add(obj);
		Qualities.Add(new _E354(_E914._E000(11643))
		{
			Name = _E914._E000(11643),
			Base = () => weapon.Template.Ergonomics,
			Delta = () => weapon.GetErgonomicsDelta,
			IsDisplayable = false,
			DisplayType = EQualityDisplayType.FullBar
		});
		Qualities.Add(new _E354(_E914._E000(14647))
		{
			Name = _E914._E000(14717),
			Base = () => weapon.GetCenterOfImpactBase,
			Delta = () => weapon.GetCenterOfImpactDelta,
			Range = new Vector2(1f, 0.01f),
			IsDisplayable = false,
			DisplayType = EQualityDisplayType.FullBar
		});
		Qualities.Add(new _E354(_E914._E000(14692))
		{
			Name = _E914._E000(14692),
			Range = new Vector2(0f, 1000f),
			LessIsGood = true,
			Base = () => weapon.GetRecoilBase,
			Delta = () => weapon.GetRecoilDelta,
			DisplayType = EQualityDisplayType.FullBar
		});
		Qualities.Add(new _E354(_E914._E000(14701))
		{
			Name = _E914._E000(14701),
			Range = new Vector2(0f, 1500f),
			Base = () => weapon.GetVelocityBase * (1f + weapon.Template.Velocity / 100f),
			Delta = () => weapon.GetVelocityDelta,
			StringValue = () => weapon.GetVelocityBase * (1f + weapon.Template.Velocity / 100f) + _E914._E000(24357) + _E914._E000(11298)._E000(),
			DisplayType = EQualityDisplayType.FullBar
		});
		_E004(new _E354(_E914._E000(14624))
		{
			Name = _E914._E000(14611),
			Base = () => weapon.WeapFireType.Length,
			StringValue = () => weapon.WeapFireType._E001(_E914._E000(26671)),
			DisplayType = EQualityDisplayType.Compact
		});
		_E004(new _E354(_E914._E000(14621))
		{
			Name = _E914._E000(14601),
			Base = () => weapon.Template.ammoCaliber.Length,
			StringValue = () => weapon.Template.ammoCaliber,
			DisplayType = EQualityDisplayType.Compact
		});
		_E004(new _E354(_E914._E000(14833))
		{
			Name = _E914._E000(14847),
			Base = () => weapon.Template.bFirerate,
			StringValue = () => weapon.Template.bFirerate + _E914._E000(24357) + _E914._E000(14752)._E000(),
			DisplayType = EQualityDisplayType.Compact
		});
		_E004(new _E354(_E914._E000(14821))
		{
			Name = _E914._E000(14828),
			Base = () => weapon.Template.bEffDist,
			StringValue = () => weapon.Template.bEffDist + _E914._E000(24357) + _E914._E000(14378)._E000(),
			DisplayType = EQualityDisplayType.Compact
		});
	}

	public void _E000(EErgonomicModifier _E000, float _E001)
	{
		_ergonomicModifiers[_E000] = _E001;
		_E002();
	}

	public void _E001(EErgonomicModifier _E000)
	{
		_ergonomicModifiers.Remove(_E000);
		_E002();
	}

	private void _E002()
	{
		_ergonomicModifier = 0f;
		foreach (float value in _ergonomicModifiers.Values)
		{
			float num = value;
			_ergonomicModifier += num;
		}
	}

	public IEnumerable<Mod> _E003(IEnumerable<Mod> _E000)
	{
		Slot[] array = AllSlots.Where((Slot slot2) => !slot2.Id.StartsWith(_E914._E000(14776))).ToArray();
		List<Mod> list = new List<Mod>();
		Slot[] array2 = array;
		foreach (Slot slot in array2)
		{
			foreach (Mod item in _E000)
			{
				if (_E347._E003(item, slot.Filters) && !list.Contains(item))
				{
					list.Add(item);
				}
			}
		}
		return list;
	}

	public bool _E004(Mod _E000, IEnumerable<Mod> _E001)
	{
		return _E003(_E001).Contains(_E000);
	}

	public override IContainer _E0C4(string _E000)
	{
		return (IContainer)(Array.Find(Slots, (Slot slot) => slot.ID == _E000) ?? ((object)Array.Find(Chambers, (Slot slot) => slot.ID == _E000)) ?? ((object)Array.Find(Grids, (_E23C obj) => obj.ID == _E000)));
	}

	public _E000 _E005<_E000>()
	{
		return GetMods.OfType<_E000>().FirstOrDefault();
	}

	public Slot _E006()
	{
		return _magSlotCache ?? (_magSlotCache = Array.Find(Slots, (Slot _E000) => _E000.Id == EWeaponModType.mod_magazine.ToString()));
	}

	public _E2B6 _E007()
	{
		Slot slot = _E006();
		return (slot == null) ? null : ((_E2B6)slot.ContainedItem);
	}

	public ApplyResult _E0C2(ref _E246 _E000)
	{
		_E2B6 obj = _E000.FromItem as _E2B6;
		Mod mod = _E000.FromItem as Mod;
		Slot slot = _E006();
		if (obj != null && slot != null)
		{
			_E360 obj2 = new _E360(slot);
			if (_E42D._E001(obj, obj2, _E000.VisitorId))
			{
				_E000.ToContainer = obj2;
				_E000.TargetItem = null;
				return ApplyResult.Move;
			}
			Item containedItem = slot.ContainedItem;
			if (!_E5BD.DisabledForNow && _E42C._E000(obj, _E000.FromContainer.Container, containedItem, slot))
			{
				_E000.ToContainer = obj2;
				_E000.TargetItem = containedItem;
				return ApplyResult.Swap;
			}
		}
		else if (mod != null)
		{
			foreach (Slot allSlot in AllSlots)
			{
				if (_E000.Status == EIngameStatus.Gameplay && (!mod.RaidModdable || (base.GetVitalParts.Contains(allSlot) && allSlot._E000(mod))))
				{
					return ApplyResult.Failed;
				}
				if (_E347._E003(mod, allSlot.Filters))
				{
					_E360 obj3 = new _E360(allSlot);
					if (_E42D._E001(mod, obj3, _E000.VisitorId))
					{
						_E000.ToContainer = obj3;
						_E000.TargetItem = null;
						return ApplyResult.Move;
					}
					Item containedItem2 = allSlot.ContainedItem;
					if (!_E5BD.DisabledForNow && _E42C._E000(mod, _E000.FromContainer.Container, containedItem2, allSlot))
					{
						_E000.ToContainer = obj3;
						_E000.TargetItem = containedItem2;
						return ApplyResult.Swap;
					}
				}
			}
		}
		return ApplyResult.Failed;
	}

	public bool _E0C3(Item _E000)
	{
		throw new Exception(_E914._E000(14785));
	}

	public int _E008()
	{
		return (_E007() != null) ? _E007().Count : 0;
	}

	public void _E009(float _E000)
	{
		if (!(Durability <= 0f))
		{
			Durability -= (float)PeakDurability / (Template.OperatingResource + 1f) * _E000;
			if (Durability < 0f)
			{
				Durability = 0f;
			}
		}
	}

	public _E2AE _E00A()
	{
		Slot slot = AllSlots.FirstOrDefault((Slot _E000) => _E000.ContainedItem is _E2AE);
		if (slot == null)
		{
			return null;
		}
		return slot.ContainedItem as _E2AE;
	}

	[CompilerGenerated]
	private static float _E00B(Mod _E000)
	{
		return _E000.Template.Recoil;
	}

	[CompilerGenerated]
	private static float _E00C(Mod _E000)
	{
		return _E000.Template.Ergonomics;
	}

	[CompilerGenerated]
	private static int _E00D(Mod _E000)
	{
		return _E000.Template.Accuracy;
	}

	[CompilerGenerated]
	private static int _E00E(Mod _E000)
	{
		return _E000.Template.Velocity;
	}

	[CompilerGenerated]
	private static Item _E00F(Slot _E000)
	{
		return _E000.ContainedItem;
	}

	[CompilerGenerated]
	private static bool _E010(Slot _E000)
	{
		return !_E000.Id.StartsWith(_E914._E000(14776));
	}

	[CompilerGenerated]
	private static bool _E011(Slot _E000)
	{
		return _E000.Id == EWeaponModType.mod_magazine.ToString();
	}

	[CompilerGenerated]
	private static bool _E012(Slot _E000)
	{
		return _E000.ContainedItem is _E2AE;
	}
}
