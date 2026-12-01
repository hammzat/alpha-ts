using System.Collections.Generic;
using System.Linq;
using EFT;
using EFT.AssetsManager;
using EFT.InventoryLogic;
using UnityEngine;

public class LootItem : InteractableObject
{
	private Rigidbody m__E000;

	public _E355 ItemOwner;

	public string Name;

	public string StaticId;

	public string ItemID;

	public static LootItem _E000(GameObject _E000, Item _E001, string _E002, GameWorld _E003, string _E004 = null)
	{
		return _E000.AddComponent<LootItem>().NewLootItem(_E001, _E002, _E003, _E004);
	}

	protected LootItem NewLootItem(Item item, string name, GameWorld gameWorld, string staticId = null)
	{
		ItemOwner = new _E359(item, string.Empty, name);
		Name = name;
		ItemID = item.Id;
		StaticId = staticId;
		gameWorld._E007(this);
		AssetPoolObject component = base.gameObject.GetComponent<AssetPoolObject>();
		if (component != null)
		{
			component.RegisteredComponentsToClean.Add(this);
		}
		return this;
	}

	public static void _E001(LootableContainer _E000, Item _E001, string _E002, GameWorld _E003, string _E004 = null)
	{
		_E003._E007(_E000);
		_E000.ItemOwner = new _E359(_E001, string.Empty, _E002);
	}

	private static void _E002(GameObject _E000, IEnumerable<Collider> _E001)
	{
		Vector3 position = _E000.transform.position;
		Quaternion rotation = _E000.transform.rotation;
		Vector3 localScale = _E000.transform.localScale;
		_E000.transform.position = Vector3.zero;
		_E000.transform.rotation = Quaternion.identity;
		_E000.transform.localScale = Vector3.one;
		Bounds bounds = _E001._E000();
		BoxCollider boxCollider = _E000.AddComponent<BoxCollider>();
		boxCollider.isTrigger = true;
		boxCollider.center = bounds.center;
		boxCollider.size = bounds.size * 2f;
		AssetPoolObject component = _E000.GetComponent<AssetPoolObject>();
		if (component != null)
		{
			component.RegisteredComponentsToClean.Add(boxCollider);
		}
		_E000.transform.position = position;
		_E000.transform.rotation = rotation;
		_E000.transform.localScale = localScale;
	}

	public static LootItem _E003(GameObject _E000, Item _E001, string _E002, GameWorld _E003)
	{
		LootItem lootItem = LootItem._E000(_E000, _E001, _E002, _E003);
		AssetPoolObject component = lootItem.GetComponent<AssetPoolObject>();
		lootItem.m__E000 = lootItem.gameObject.GetComponent<Rigidbody>();
		if (lootItem.m__E000 == null)
		{
			lootItem.m__E000 = lootItem.gameObject.AddComponent<Rigidbody>();
		}
		if (component != null)
		{
			component.RegisteredComponentsToClean.Add(lootItem.m__E000);
		}
		lootItem.m__E000.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
		lootItem.m__E000.isKinematic = false;
		Collider collider = _E000.GetComponentsInChildren<Collider>(includeInactive: true).FirstOrDefault();
		if (collider == null)
		{
			Debug.LogError(_E914._E000(10592) + _E000.name);
		}
		Collider[] componentsInChildren = lootItem.GetComponentsInChildren<Collider>(includeInactive: true);
		Collider[] array = componentsInChildren;
		foreach (Collider collider2 in array)
		{
			Collider[] array2 = componentsInChildren;
			foreach (Collider collider3 in array2)
			{
				if (collider2 != collider3 && collider2.enabled && collider3.enabled)
				{
					Physics.IgnoreCollision(collider2, collider3);
				}
			}
		}
		Vector3 centerOfMass = lootItem.m__E000.centerOfMass;
		LootItem._E002(lootItem.gameObject, componentsInChildren);
		lootItem.m__E000.centerOfMass = centerOfMass;
		return lootItem;
	}

	public virtual void Start()
	{
		_E5BB._E01A(base.gameObject, LayerMask.NameToLayer(_E914._E000(3662)));
	}

	public override void _E065()
	{
		base._E065();
		AssetPoolObject._E001(base.gameObject);
	}
}
