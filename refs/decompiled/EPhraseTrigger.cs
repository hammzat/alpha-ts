using System;

[Flags]
public enum EPhraseTrigger
{
	None = 0,
	OnAgony = 1,
	OnGoodWork = 2,
	OnEnemyGrenade = OnAgony | OnGoodWork,
	OnFirstContact = 4,
	OnLostVisual = OnAgony | OnFirstContact,
	OnFriendlyDown = OnGoodWork | OnFirstContact,
	OnBeingHurt = OnEnemyGrenade | OnFirstContact,
	OnBeingHurtDissapoinment = 8,
	OnEnemyConversation = OnAgony | OnBeingHurtDissapoinment,
	OnEnemyDown = OnGoodWork | OnBeingHurtDissapoinment,
	OnEnemyShot = OnEnemyGrenade | OnBeingHurtDissapoinment,
	OnOutOfAmmo = OnFirstContact | OnBeingHurtDissapoinment,
	OnRepeatedContact = OnLostVisual | OnBeingHurtDissapoinment,
	OnGrenade = OnFriendlyDown | OnBeingHurtDissapoinment,
	OnWeaponReload = OnBeingHurt | OnBeingHurtDissapoinment,
	OnWeaponJammed = 0x10,
	OnWeaponMisfired = OnAgony | OnWeaponJammed,
	OnDeath = OnGoodWork | OnWeaponJammed,
	OnFight = OnEnemyGrenade | OnWeaponJammed,
	OnMutter = OnFirstContact | OnWeaponJammed,
	OnBreath = OnLostVisual | OnWeaponJammed
}
