using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;

public class FirearmsAnimator : ObjectInHandsAnimator
{
	public enum EInteractionGrab
	{
		None,
		TakeLoot,
		NVOn,
		NVOff,
		Interact
	}

	public const string IDLE_STATE_NAME = "IDLE";

	public const int HANDS_LAYER_INDEX = 1;

	public const string BOLT_CATCH_LAYER_NAME = "Catch";

	public const string HAMMER_LAYER_NAME = "Hammer";

	public const string ADDITIONAL_HANDS_LAYER_NAME = "Additional_Hands";

	public int BOLT_CATCH_LAYER_INDEX;

	public int HAMMER_LAYER_INDEX;

	public int ADDITIONAL_HANDS_LAYER_INDEX;

	public static readonly int BOOL_ALTERNATIVE_FIRE = Animator.StringToHash("AltFire");

	public static readonly int BOOL_ARMED = Animator.StringToHash("Armed");

	public static readonly int BOOL_BOLT_CATCH = Animator.StringToHash("BoltCatch");

	public static readonly int BOOL_CAN_RELOAD = Animator.StringToHash("CanReload");

	public static readonly int BOOL_FIRE = Animator.StringToHash("Fire");

	public static readonly int BOOL_JAM = Animator.StringToHash("Jam");

	public static readonly int BOOL_MAG_FULL = Animator.StringToHash("MagFull");

	public static readonly int BOOL_MAG_IN_WEAPON = Animator.StringToHash("MagInWeapon");

	public static readonly int BOOL_MAG_SWAP = Animator.StringToHash("MagSwap");

	public static readonly int BOOL_MAG_SWAP_END = Animator.StringToHash("MagSwapEnd");

	public static readonly int BOOL_MISFIRE = Animator.StringToHash("Misfire");

	public static readonly int BOOL_RELOAD = Animator.StringToHash("Reload");

	public static readonly int BOOL_RELOAD_FAST = Animator.StringToHash("ReloadFast");

	public static readonly int BOOL_PICKUP = Animator.StringToHash("Pickup");

	public static readonly int BOOL_LOOT = Animator.StringToHash("Loot");

	public static readonly int INT_GRAB = Animator.StringToHash("Grab");

	public static readonly int BOOL_LAUNCHER = Animator.StringToHash("LauncherReady");

	public static readonly int FLOAT_AMMO_IN_CHAMBER_COUNT = Animator.StringToHash("AmmoInChamber");

	public static readonly int FLOAT_AMMO_IN_MAG_COUNT = Animator.StringToHash("AmmoInMag");

	public static readonly int FLOAT_FIREMODE = Animator.StringToHash("FireMode");

	public static readonly int FLOAT_IDLE_POSITION = Animator.StringToHash("IdlePosition");

	public static readonly int FLOAT_IDLE_TYPE = Animator.StringToHash("IdleVar");

	public static readonly int FLOAT_RELOAD_TYPE_NEW = Animator.StringToHash("RelTypeNew");

	public static readonly int FLOAT_RELOAD_TYPE_OLD = Animator.StringToHash("RelTypeOld");

	public static readonly int FLOAT_SHELS_IN_CHAMBER_COUNT = Animator.StringToHash("ShellsInWeapon");

	public static readonly int FLOAT_WEAPON_LEVEL = Animator.StringToHash("WeaponLevel");

	public static readonly int FLOAT_LAUNCHER_ID = Animator.StringToHash("LauncherID");

	public static readonly int TRIGGER_CHECK_AMMO = Animator.StringToHash("CheckAmmo");

	public static readonly int TRIGGER_CHECK_CHAMBER = Animator.StringToHash("CheckChamber");

	public static readonly int TRIGGER_IDLE_TIME = Animator.StringToHash("IdleTime");

	public static readonly int TRIGGER_INSERT_MAG_FROM_INVENTORY = Animator.StringToHash("MagInFromInv");

	public static readonly int TRIGGER_LOAD_ONE = Animator.StringToHash("LoadOne");

	public static readonly int TRIGGER_LOOK = Animator.StringToHash("Look");

	public static readonly int TRIGGER_PULL_OUT_MAG_TO_INVENTORY = Animator.StringToHash("MagOutFromInv");

	public static readonly int TRIGGER_SET_UP_MOD = Animator.StringToHash("ModSet");

	public static readonly int TRIGGER_SWITCH_FIREMODE = Animator.StringToHash("FiremodeSwitch");

	public static readonly int TRIGGER_CLOCK = Animator.StringToHash("Clock");

	public static readonly int TRIGGER_DISCHARGE = Animator.StringToHash("Discharge");

	public static readonly int TRIGGER_MOD_SWITCH = Animator.StringToHash("ModSwitch");

	public static readonly int FLOAT_RELOAD_SPEED = Animator.StringToHash("ReloadSpeed");

	public static readonly int FLOAT_DRAW_SPEED = Animator.StringToHash("DrawSpeed");

	public static readonly int FLOAT_FIX_SPEED = Animator.StringToHash("FixSpeed");

	private HashSet<int> _existedParameters;

	public event Action DelAmmoChamberEvent;

	public event Action AddAmmoToMagEvent;

	public event Action DellAmmoFromMagEvent;

	public event Action ShellEjectEvent;

	public event Action AddAmmoInChamberEvent;

	public event Action RemoveShellEvent;

	public event Action<bool> OnOffBoltCatchEvent;

	public event Action<Weapon.EFireMode> ChangeFireModeEvent;

	public event Action FixMisfireEvent;

	public event Action FixJamEvent;

	public event Action FireEndEvent;

	public event Action FireEvent;

	public event Action OnModChanged;

	public event Action OnMagInsertedToWeapon;

	public event Action OnMagPulledOutFromWeapon;

	public event Action OnMagAppeared;

	public event Action OnMagDisappeared;

	public event Action OnUseSecondMagForReload;

	public event Action OnReplaceSecondMag;

	public event Action OnPutMagToRig;

	public event Action<bool> SetPatronInWeaponVisibleEvent;

	public event Action OnLauncherAppeared;

	public event Action OnLauncherDisappeared;

	public override void SetAnimator(Animator animator)
	{
		base.SetAnimator(animator);
		BOLT_CATCH_LAYER_INDEX = base.Animator.GetLayerIndex("Catch");
		HAMMER_LAYER_INDEX = base.Animator.GetLayerIndex("Hammer");
		ADDITIONAL_HANDS_LAYER_INDEX = base.Animator.GetLayerIndex("Additional_Hands");
		LACTIONS_LAYER_INDEX = base.Animator.GetLayerIndex("LActions");
		_existedParameters = new HashSet<int>();
		AnimatorControllerParameter[] parameters = base.Animator.parameters;
		foreach (AnimatorControllerParameter animatorControllerParameter in parameters)
		{
			_existedParameters.Add(animatorControllerParameter.nameHash);
		}
	}

	internal void Reload(int currentMagType, int nextMagType, bool isFast)
	{
		SetMagTypeCurrent(currentMagType);
		SetMagTypeNew(nextMagType);
		if (isFast)
		{
			ReloadFast(b: true);
		}
		else
		{
			Reload(b: true);
		}
	}

	public bool IsIdling()
	{
		return CurrentStateNameIs(1, "IDLE");
	}

	internal void SetSpeedParameters(float reload = 1f, float draw = 1f, float fix = 1f)
	{
		base.Animator.SetFloat(FLOAT_RELOAD_SPEED, reload);
		base.Animator.SetFloat(FLOAT_DRAW_SPEED, draw);
		base.Animator.SetFloat(FLOAT_FIX_SPEED, fix);
	}

	internal void Idle()
	{
		base.Animator.SetTrigger(TRIGGER_IDLE_TIME);
		base.Animator.SetFloat(FLOAT_IDLE_TYPE, UnityEngine.Random.Range(0, 3));
	}

	internal void SetMagFull(bool b)
	{
		base.Animator.SetBool(BOOL_MAG_FULL, b);
	}

	public void SetFire(bool fire)
	{
		base.Animator.SetBool(BOOL_FIRE, fire);
	}

	public void SetAlternativeFire(bool fire)
	{
		base.Animator.SetBool(BOOL_ALTERNATIVE_FIRE, fire);
	}

	public void SetMagInWeapon(bool ok)
	{
		base.Animator.SetBool(BOOL_MAG_IN_WEAPON, ok);
	}

	public void SetBoltCatch(bool active)
	{
		if (_existedParameters.Contains(BOOL_BOLT_CATCH))
		{
			base.Animator.SetBool(BOOL_BOLT_CATCH, active);
		}
		if (_existedParameters.Contains(FLOAT_IDLE_POSITION))
		{
			base.Animator.SetFloat(FLOAT_IDLE_POSITION, active ? 1 : 0);
		}
		base.Animator.SetLayerWeight(BOLT_CATCH_LAYER_INDEX, active ? 1 : 0);
	}

	public void SetCanReload(bool canReload)
	{
		base.Animator.SetBool(BOOL_CAN_RELOAD, canReload);
	}

	public void Misfire(bool misfire)
	{
		base.Animator.SetBool(BOOL_MISFIRE, misfire);
	}

	public void Jam(bool jam)
	{
		if (_existedParameters.Contains(BOOL_JAM))
		{
			base.Animator.SetBool(BOOL_JAM, jam);
		}
	}

	public void SetAmmoOnMag(int count)
	{
		base.Animator.SetFloat(FLOAT_AMMO_IN_MAG_COUNT, count);
	}

	public void SetAmmoInChamber(int count)
	{
		base.Animator.SetFloat(FLOAT_AMMO_IN_CHAMBER_COUNT, count);
	}

	public void SetShellsInWeapon(int count)
	{
		base.Animator.SetFloat(FLOAT_SHELS_IN_CHAMBER_COUNT, count);
	}

	public void SetFireMode(Weapon.EFireMode fireMode)
	{
		base.Animator.SetFloat(FLOAT_FIREMODE, (int)fireMode);
		base.Animator.SetTrigger(TRIGGER_SWITCH_FIREMODE);
	}

	public void SetMagTypeCurrent(int magType)
	{
		base.Animator.SetFloat(FLOAT_RELOAD_TYPE_OLD, magType);
	}

	public void SetMagTypeNew(int magType)
	{
		base.Animator.SetFloat(FLOAT_RELOAD_TYPE_NEW, magType);
	}

	public void SwapMagazine(bool isSwapping)
	{
		base.Animator.SetBool(BOOL_MAG_SWAP, isSwapping);
		base.Animator.SetBool(BOOL_MAG_SWAP_END, isSwapping);
	}

	public void SetWeaponLevel(float weaponLevel)
	{
		base.Animator.SetFloat(FLOAT_WEAPON_LEVEL, weaponLevel);
	}

	public void SetPickup(bool p)
	{
		if (p)
		{
			base.Animator.SetBool(Player._E37F.USE_LEFT_HAND, value: true);
		}
		base.Animator.SetInteger(Player._E37F.LEFT_ACTION_INDEX, 1);
	}

	public void SetInteract(bool p, int actionIndex)
	{
		if (p)
		{
			base.Animator.SetBool(Player._E37F.USE_LEFT_HAND, value: true);
		}
		base.Animator.SetInteger(Player._E37F.LEFT_ACTION_INDEX, actionIndex);
	}

	internal void WatchClock(EPlayerSide playerSide)
	{
		if (playerSide != EPlayerSide.Savage)
		{
			base.Animator.SetBool(Player._E37F.USE_LEFT_HAND, value: true);
			base.Animator.SetInteger(Player._E37F.LEFT_ACTION_INDEX, (playerSide != EPlayerSide.Bear) ? 302 : 301);
		}
	}

	public void SetLooting(bool b)
	{
		if (b)
		{
			base.Animator.SetBool(Player._E37F.USE_LEFT_HAND, value: true);
		}
	}

	public void ReloadFast(bool b)
	{
		base.Animator.SetBool(BOOL_RELOAD_FAST, b);
	}

	public void LoadOneTrigger()
	{
		base.Animator.SetTrigger(TRIGGER_LOAD_ONE);
	}

	public void Reload(bool b)
	{
		base.Animator.SetBool(BOOL_RELOAD, b);
	}

	public void LookTrigger()
	{
		base.Animator.SetTrigger(TRIGGER_LOOK);
	}

	public void InsertMagInInventoryMode()
	{
		base.Animator.SetTrigger(TRIGGER_INSERT_MAG_FROM_INVENTORY);
	}

	public void PullOutMagInInventoryMode()
	{
		base.Animator.SetTrigger(TRIGGER_PULL_OUT_MAG_TO_INVENTORY);
	}

	public void SetupMod()
	{
		base.Animator.SetTrigger(TRIGGER_SET_UP_MOD);
	}

	public void CheckAmmo()
	{
		base.Animator.SetTrigger(TRIGGER_CHECK_AMMO);
	}

	public void CheckChamber()
	{
		base.Animator.SetTrigger(TRIGGER_CHECK_CHAMBER);
	}

	public void SetLauncher(bool isLauncherenabled)
	{
		base.Animator.SetBool(BOOL_LAUNCHER, isLauncherenabled);
		SetLauncherId(-1);
	}

	public void SetLauncherId(int launcherId)
	{
		base.Animator.SetFloat(FLOAT_LAUNCHER_ID, launcherId);
	}

	public void Discharge()
	{
		base.Animator.SetTrigger(TRIGGER_DISCHARGE);
	}

	public void ModToggleTrigger()
	{
		base.Animator.SetTrigger(TRIGGER_MOD_SWITCH);
	}

	public void LauncherAppeared()
	{
		if (OnLauncherAppeared != null)
		{
			OnLauncherAppeared();
		}
	}

	public void LauncherDisappeared()
	{
		if (OnLauncherDisappeared != null)
		{
			OnLauncherDisappeared();
		}
	}

	public void UseSecondMagForReload()
	{
		if (OnUseSecondMagForReload != null)
		{
			OnUseSecondMagForReload();
		}
	}

	public void ReplaceSecondMag()
	{
		if (OnReplaceSecondMag != null)
		{
			OnReplaceSecondMag();
		}
	}

	public void PutMagToRig()
	{
		if (OnPutMagToRig != null)
		{
			OnPutMagToRig();
		}
	}

	public void Arm()
	{
		base.Animator.SetBool(BOOL_ARMED, value: true);
		if (HAMMER_LAYER_INDEX >= 0)
		{
			base.Animator.SetLayerWeight(HAMMER_LAYER_INDEX, 0f);
		}
	}

	public void Disarm()
	{
		base.Animator.SetBool(BOOL_ARMED, value: false);
		if (HAMMER_LAYER_INDEX >= 0)
		{
			base.Animator.SetLayerWeight(HAMMER_LAYER_INDEX, 1f);
		}
	}

	public void MagShow()
	{
		if (OnMagAppeared != null)
		{
			OnMagAppeared();
		}
	}

	public void MagHide()
	{
		if (OnMagDisappeared != null)
		{
			OnMagDisappeared();
		}
	}

	public void FireEnd()
	{
		if (FireEndEvent != null)
		{
			FireEndEvent();
		}
	}

	public void JamOff()
	{
		SetFire(fire: false);
		if (FixJamEvent != null)
		{
			FixJamEvent();
		}
	}

	public void MisfireOff()
	{
		SetFire(fire: false);
		if (FixMisfireEvent != null)
		{
			FixMisfireEvent();
		}
	}

	public void FiringBullet()
	{
		if (FireEvent != null)
		{
			FireEvent();
		}
	}

	public void FiringLauncher()
	{
		if (FireEvent != null)
		{
			FireEvent();
		}
	}

	public void DelAmmoChamber()
	{
		if (DelAmmoChamberEvent != null)
		{
			DelAmmoChamberEvent();
		}
	}

	public void ShellEject()
	{
		if (ShellEjectEvent != null)
		{
			ShellEjectEvent();
		}
	}

	public void DelAmmoFromMag()
	{
		if (DellAmmoFromMagEvent != null)
		{
			DellAmmoFromMagEvent();
		}
	}

	public void AddAmmoInMag()
	{
		if (AddAmmoToMagEvent != null)
		{
			AddAmmoToMagEvent();
		}
	}

	public void AddAmmoInChamber()
	{
		if (AddAmmoInChamberEvent != null)
		{
			AddAmmoInChamberEvent();
		}
	}

	public void AddLauncherAmmo()
	{
		if (AddAmmoInChamberEvent != null)
		{
			AddAmmoInChamberEvent();
		}
	}

	public void RemoveShell()
	{
		if (RemoveShellEvent != null)
		{
			RemoveShellEvent();
		}
	}

	public void OnBoltCatch()
	{
		if (OnOffBoltCatchEvent != null)
		{
			OnOffBoltCatchEvent(obj: true);
		}
	}

	public void OffBoltCatch()
	{
		if (OnOffBoltCatchEvent != null)
		{
			OnOffBoltCatchEvent(obj: false);
		}
	}

	[Obsolete]
	public void SetFiremode1()
	{
		if (ChangeFireModeEvent != null)
		{
			ChangeFireModeEvent(Weapon.EFireMode.single);
		}
	}

	[Obsolete]
	public void SetFiremode0()
	{
		if (ChangeFireModeEvent != null)
		{
			ChangeFireModeEvent(Weapon.EFireMode.fullauto);
		}
	}

	public void MagOut()
	{
		if (OnMagPulledOutFromWeapon != null)
		{
			OnMagPulledOutFromWeapon();
		}
	}

	public void MagIn()
	{
		if (OnMagInsertedToWeapon != null)
		{
			OnMagInsertedToWeapon();
		}
		Reload(b: false);
		SetFire(fire: false);
	}

	public void MagSwapEnd()
	{
		SwapMagazine(isSwapping: false);
	}

	public void ModChanged()
	{
		OnModChanged();
	}

	public void SetPatronInWeaponVisible(bool visible)
	{
		if (SetPatronInWeaponVisibleEvent != null)
		{
			SetPatronInWeaponVisibleEvent(visible);
		}
	}

	public void AdventureTime()
	{
		Debug.Log("What time is it?");
	}

	public bool IsHandsProcessing()
	{
		return base.Animator.GetBool(Player._E37F.USE_LEFT_HAND);
	}
}
