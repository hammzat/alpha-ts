using System;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UGUI.DragAndDrop;

public class ItemViewFactory : MonoBehaviour
{
	public const int CellSize = 62;

	public const int BorderSize = 1;

	public const string PrefabLayoutsPath = "Prefabs/UGUI/Layouts/";

	private const string m__E000 = "Icons/";

	public static readonly Quaternion VerticalRotation = Quaternion.Euler(0f, 0f, 270f);

	public static readonly Quaternion HorizontalRotation = Quaternion.identity;

	public static _E000 _E000<_E000>(string _E000) where _E000 : UnityEngine.Object
	{
		return MonoBehaviourSingleton<UiPools>.Instance._E001<_E000>(_E914._E000(48364) + _E000);
	}

	public static _E000 _E001<_E000>(string _E000) where _E000 : UnityEngine.Object
	{
		return UnityEngine.Object.Instantiate(Resources.Load<_E000>(_E914._E000(48364) + _E000));
	}

	public static _E430 _E002(int _E000, int _E001)
	{
		return new _E430(_E000 * 63 + 1, _E001 * 63 + 1);
	}

	public static _E757 _E003(Item _E000)
	{
		ResourceKey prefab = _E000.Prefab;
		if (prefab == null || string.IsNullOrEmpty(prefab.path))
		{
			_E757 obj = new _E757(new _E756(0));
			obj.Sprite = Resources.Load<Sprite>(_E914._E000(48326));
			return obj;
		}
		return _E049<_E758>.Instance._E004(_E000, _E002(_E000.Width, _E000.Height));
	}

	public static Sprite _E004(Item _E000)
	{
		return _E005(_E000.GetType());
	}

	public static Sprite _E005(Type _E000)
	{
		string text = _E007(_E000);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return Resources.Load<Sprite>(_E914._E000(48329) + text);
	}

	public static string _E006(Item _E000)
	{
		return _E007(_E000.GetType());
	}

	public static string _E007(Type _E000)
	{
		return _E008(_E000) switch
		{
			EModSubclass.Bipod => _E914._E000(48292), 
			EModSubclass.IronSight => _E914._E000(48302), 
			EModSubclass.Launcher => _E914._E000(48276), 
			EModSubclass.LightLaser => _E914._E000(48259), 
			EModSubclass.Mount => _E914._E000(48264), 
			EModSubclass.MuzzleMod => _E914._E000(48498), 
			EModSubclass.Railcovers => _E914._E000(48507), 
			EModSubclass.SightMod => _E914._E000(48480), 
			EModSubclass.TacticalCombo => _E914._E000(48490), 
			_ => string.Empty, 
		};
	}

	public static EModSubclass _E008(Type _E000)
	{
		if (typeof(_E27C).IsAssignableFrom(_E000))
		{
			return EModSubclass.Bipod;
		}
		if (typeof(_E29D).IsAssignableFrom(_E000))
		{
			return EModSubclass.IronSight;
		}
		if (typeof(_E2AE).IsAssignableFrom(_E000))
		{
			return EModSubclass.Launcher;
		}
		if (typeof(_E2B0).IsAssignableFrom(_E000))
		{
			return EModSubclass.LightLaser;
		}
		if (typeof(_E2C7).IsAssignableFrom(_E000))
		{
			return EModSubclass.Mount;
		}
		if (typeof(_E30B).IsAssignableFrom(_E000))
		{
			return EModSubclass.MuzzleMod;
		}
		if (typeof(_E2CF).IsAssignableFrom(_E000))
		{
			return EModSubclass.Railcovers;
		}
		if (typeof(_E313).IsAssignableFrom(_E000))
		{
			return EModSubclass.SightMod;
		}
		if (typeof(_E2E9).IsAssignableFrom(_E000))
		{
			return EModSubclass.TacticalCombo;
		}
		return EModSubclass.None;
	}

	public static Sprite _E009(Item _E000)
	{
		return _E00A(_E000.GetType());
	}

	public static Sprite _E00A(Type _E000)
	{
		string text = _E00C(_E000);
		if (string.IsNullOrEmpty(text))
		{
			return null;
		}
		return Resources.Load<Sprite>(_E914._E000(48465) + text);
	}

	public static string _E00B(Item _E000)
	{
		return _E00C(_E000.GetType());
	}

	public static string _E00C(Type _E000)
	{
		return _E00D(_E000) switch
		{
			EModClass.Functional => _E914._E000(48456), 
			EModClass.Gear => _E914._E000(48432), 
			EModClass.Master => _E914._E000(48443), 
			_ => string.Empty, 
		};
	}

	public static EModClass _E00D(Type _E000)
	{
		if (typeof(_E291).IsAssignableFrom(_E000))
		{
			return EModClass.Functional;
		}
		if (typeof(_E295).IsAssignableFrom(_E000))
		{
			return EModClass.Gear;
		}
		if (typeof(_E2BB).IsAssignableFrom(_E000))
		{
			return EModClass.Master;
		}
		return EModClass.None;
	}

	public static EModClass _E00E(EWeaponModType _E000)
	{
		if (_E000 == EWeaponModType.mod_mount || _E000 == EWeaponModType.mod_stock || _E000 == EWeaponModType.mod_magazine || _E000 == EWeaponModType.mod_barrel || _E000 == EWeaponModType.mod_handguard || _E000 == EWeaponModType.mod_reciever || _E000 == EWeaponModType.mod_charge || _E000 == EWeaponModType.mod_pistol_grip || _E000 == EWeaponModType.mod_launcher || _E000 == EWeaponModType.mod_mag_shaft)
		{
			return EModClass.Gear;
		}
		return EModClass.Functional;
	}

	public static string _E00F(EWeaponModType _E000)
	{
		return _E000 switch
		{
			EWeaponModType.mod_magazine => _E914._E000(48445), 
			EWeaponModType.mod_barrel => _E914._E000(48420), 
			EWeaponModType.mod_foregrip => _E914._E000(48429), 
			EWeaponModType.mod_reciever => _E914._E000(48404), 
			EWeaponModType.mod_stock => _E914._E000(48387), 
			EWeaponModType.mod_charge => _E914._E000(48389), 
			EWeaponModType.mod_pistol_grip => _E914._E000(48398), 
			EWeaponModType.mod_mag_shaft => _E914._E000(48624), 
			_ => _E000.ToString(), 
		};
	}

	public static bool _E010(Item _E000)
	{
		if (_E000 is _E2C2 && ((_E2C2)_E000).isSecured)
		{
			return true;
		}
		return false;
	}

	public static string _E011(Item _E000)
	{
		if (_E000 is _E2C2)
		{
			return _E914._E000(48634);
		}
		if (_E000 is _E2DB)
		{
			return _E914._E000(48608);
		}
		return string.Empty;
	}

	public static Sprite _E012(Type _E000)
	{
		Sprite sprite = EFTHardSettings.Instance.StaticIcons._E000(_E013(_E000));
		if (sprite == null)
		{
			Debug.LogError(_E914._E000(48595) + _E000);
		}
		return sprite;
	}

	public static EItemType _E013(Type _E000)
	{
		if (typeof(_E260).IsAssignableFrom(_E000) || typeof(AmmoBox).IsAssignableFrom(_E000))
		{
			return EItemType.Ammo;
		}
		if (typeof(_E26A).IsAssignableFrom(_E000))
		{
			return EItemType.Barter;
		}
		if (typeof(_E2C2).IsAssignableFrom(_E000))
		{
			return EItemType.Container;
		}
		if (typeof(_E28D).IsAssignableFrom(_E000))
		{
			return EItemType.Food;
		}
		if (typeof(_E2F3).IsAssignableFrom(_E000))
		{
			return EItemType.Backpack;
		}
		if (typeof(_E321).IsAssignableFrom(_E000))
		{
			return EItemType.Goggles;
		}
		if (typeof(_E2CD).IsAssignableFrom(_E000))
		{
			return EItemType.Rig;
		}
		if (typeof(_E31F).IsAssignableFrom(_E000))
		{
			return EItemType.Equipment;
		}
		if (typeof(_E263).IsAssignableFrom(_E000))
		{
			return EItemType.Armor;
		}
		if (typeof(_E288).IsAssignableFrom(_E000))
		{
			return EItemType.Equipment;
		}
		if (typeof(_E31D).IsAssignableFrom(_E000))
		{
			return EItemType.Grenade;
		}
		if (typeof(_E301).IsAssignableFrom(_E000))
		{
			return EItemType.Info;
		}
		if (typeof(_E2B9).IsAssignableFrom(_E000))
		{
			return EItemType.Info;
		}
		if (typeof(_E2AA).IsAssignableFrom(_E000))
		{
			return EItemType.Keys;
		}
		if (typeof(_E2AC).IsAssignableFrom(_E000))
		{
			return EItemType.Knife;
		}
		if (typeof(_E2B6).IsAssignableFrom(_E000))
		{
			return EItemType.Magazine;
		}
		if (typeof(_E2BF).IsAssignableFrom(_E000))
		{
			return EItemType.Meds;
		}
		if (typeof(Mod).IsAssignableFrom(_E000))
		{
			return EItemType.Mod;
		}
		if (typeof(_E2DB).IsAssignableFrom(_E000))
		{
			return EItemType.Special;
		}
		if (typeof(Weapon).IsAssignableFrom(_E000))
		{
			return EItemType.Weapon;
		}
		Debug.LogWarning(_E914._E000(48576) + _E000);
		return EItemType.None;
	}
}
