using EFT.InventoryLogic;

public class BackpackView : ThreePieceSuit
{
	public override void _E1AD()
	{
		Dress dress = PlayerBody.Dresses[EquipmentSlot.ArmorVest];
		if (dress == null)
		{
			_E000(EWidth.Thin);
		}
		else if (dress is LightArmorView)
		{
			_E000(EWidth.Normal);
		}
		else if (dress is HeavyArmorView)
		{
			_E000(EWidth.Thick);
		}
	}
}
