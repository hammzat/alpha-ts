using System.Collections.Generic;

namespace EFT.InventoryLogic;

public interface IContainer
{
	string ID { get; }

	IEnumerable<Item> Items { get; }

	Item ParentItem { get; }
}
