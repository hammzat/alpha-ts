using System;
using UnityEngine;

[Serializable]
public class StaticIcons : ScriptableObject
{
	public Sprite AmmoItemType;

	public Sprite BarterItemType;

	public Sprite ContainerItemType;

	public Sprite FoodItemType;

	public Sprite BackpackItemType;

	public Sprite GogglesItemType;

	public Sprite RigItemType;

	public Sprite ArmorItemType;

	public Sprite EquipmentItemType;

	public Sprite GrenadeItemType;

	public Sprite InfoItemType;

	public Sprite KeysItemType;

	public Sprite KnifeItemType;

	public Sprite MagazineItemType;

	public Sprite MedsItemType;

	public Sprite ModItemType;

	public Sprite SpecialItemType;

	public Sprite WeaponItemType;

	public Sprite RoubleSign;

	public Sprite DollarSign;

	public Sprite EuroSign;

	public Sprite BarterSign;

	public Sprite MessageNotification;

	public Sprite AlertNotification;

	public Sprite FriendNotification;

	public Sprite MailNotification;

	public Sprite NoteNotification;

	public Sprite _E000(EItemType _E000)
	{
		return _E000 switch
		{
			EItemType.Ammo => AmmoItemType, 
			EItemType.Barter => BarterItemType, 
			EItemType.Container => ContainerItemType, 
			EItemType.Food => FoodItemType, 
			EItemType.Backpack => BackpackItemType, 
			EItemType.Goggles => GogglesItemType, 
			EItemType.Rig => RigItemType, 
			EItemType.Armor => ArmorItemType, 
			EItemType.Equipment => EquipmentItemType, 
			EItemType.Grenade => GrenadeItemType, 
			EItemType.Info => InfoItemType, 
			EItemType.Keys => KeysItemType, 
			EItemType.Knife => KnifeItemType, 
			EItemType.Magazine => MagazineItemType, 
			EItemType.Meds => MedsItemType, 
			EItemType.Mod => ModItemType, 
			EItemType.Special => SpecialItemType, 
			EItemType.Weapon => WeaponItemType, 
			_ => null, 
		};
	}

	public Sprite _E001(string _E000)
	{
		if (_E000 == _E914._E000(45110))
		{
			return RoubleSign;
		}
		if (_E000 == _E914._E000(45101))
		{
			return DollarSign;
		}
		if (_E000 == _E914._E000(45060))
		{
			return EuroSign;
		}
		return BarterSign;
	}

	public Sprite _E002(_E6C7 _E000)
	{
		if (_E000 is _E6C8)
		{
			return MessageNotification;
		}
		if (_E000 is _E6C9 || _E000 is _E6CA || _E000 is _E6CB || _E000 is _E6CC || _E000 is _E6CD || _E000 is _E6CE || _E000 is _E6CF)
		{
			return MessageNotification;
		}
		if (_E000 is _E6D0)
		{
			return MessageNotification;
		}
		if (_E000 is _E6D1)
		{
			return AlertNotification;
		}
		Debug.LogError(_E914._E000(45283) + _E000);
		return null;
	}
}
