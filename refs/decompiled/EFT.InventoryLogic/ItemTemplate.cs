using System.Collections.Generic;
using JsonType;

namespace EFT.InventoryLogic;

[_E07A(typeof(_E351))]
public class ItemTemplate
{
	public string Name;

	public string ShortName;

	public string Description;

	public float Weight;

	public bool ExaminedByDefault;

	public float ExamineTime;

	public TaxonomyColor BackgroundColor;

	public int Width;

	public int Height;

	public int StackMaxSize;

	public int StackObjectsCount;

	public int CreditsPrice;

	public string ItemSound;

	public ResourceKey Prefab;

	public ELootRarity Rarity;

	public float SpawnChance;

	public bool NotShownInSlot;

	public int LootExperience;

	public bool HideEntrails;

	public int ExamineExperience;

	public int RepairCost;

	public int RepairSpeed;

	public string _id;

	public string _name;

	public string _parent;

	public NodeType _type;

	public string ShortNameLocalizationKey => _id + _E914._E000(11568);

	public string NameLocalizationKey => _id + _E914._E000(1105);

	public virtual IEnumerable<ResourceKey> AllResources
	{
		get
		{
			if (!string.IsNullOrEmpty(Prefab.path))
			{
				yield return Prefab;
			}
		}
	}

	public virtual Dictionary<string, _E34C> _E0CC()
	{
		return new Dictionary<string, _E34C>();
	}
}
