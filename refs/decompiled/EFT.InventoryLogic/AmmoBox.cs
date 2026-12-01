using System;
using System.Collections.Generic;
using System.Linq;

namespace EFT.InventoryLogic;

[Serializable]
public class AmmoBox : Item, IContainerCollection
{
	public _E257<_E260> Cartridges;

	public int MaxCount => Cartridges.MaxCount;

	public int magAnimationIndex => GetTemplate<AmmoBoxTemplate>().magAnimationIndex;

	public int Count => Cartridges.Count;

	public IEnumerable<IContainer> Containers
	{
		get
		{
			yield return Cartridges;
		}
	}

	public virtual string CollectionId => Id;

	public override List<EItemInfoButton> GetItemInteractionButtons => base.GetItemInteractionButtons.Concat(new EItemInfoButton[1] { EItemInfoButton.UnloadAmmo }).ToList();

	public AmmoBox(string _E000, AmmoBoxTemplate _E001)
		: base(_E000, _E001)
	{
		Cartridges = new _E257<_E260>(_E001.StackSlots[0], this);
	}

	public IContainer _E0C4(string _E000)
	{
		return (Cartridges == null || !(Cartridges.ID == _E000)) ? null : Cartridges;
	}

	public IContainer _E0C4(Item _E000)
	{
		return (Cartridges == null || !Cartridges._E000(_E000)) ? null : Cartridges;
	}

	public _E260 _E000(int _E000)
	{
		return Cartridges._E009(_E000);
	}
}
