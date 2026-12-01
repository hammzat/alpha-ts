using System.Collections.Generic;

namespace EFT.InventoryLogic;

public interface IContainerCollection
{
	IEnumerable<IContainer> Containers { get; }

	string CollectionId { get; }

	IContainer _E0C4(string _E000);

	IContainer _E0C4(Item _E000);
}
