using System;

namespace EFT.InventoryLogic;

[Serializable]
public class AmmoBoxTemplate : ItemTemplate
{
	public int magAnimationIndex;

	public _E257<_E260>[] StackSlots = new _E257<_E260>[0];
}
