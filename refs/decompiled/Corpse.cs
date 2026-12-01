using System.Collections;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

public class Corpse : LootItem
{
	[CompilerGenerated]
	private new _E512 m__E000;

	public _E512 Customization
	{
		[CompilerGenerated]
		get
		{
			return this.m__E000;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E000 = value;
		}
	}

	public static Corpse _E000(GameObject _E000, _E343 _E001, _E512 _E002, bool _E003, GameWorld _E004)
	{
		return _E000.AddComponent<Corpse>().NewCorpse(_E001, _E002, _E003, _E004);
	}

	public override void Start()
	{
		int layer = LayerMask.NameToLayer(_E914._E000(3645));
		Rigidbody[] componentsInChildren = base.gameObject.GetComponentsInChildren<Rigidbody>();
		Rigidbody[] array = componentsInChildren;
		foreach (Rigidbody rigidbody in array)
		{
			rigidbody.isKinematic = false;
			rigidbody.angularDrag = 0.25f;
			rigidbody.maxDepenetrationVelocity = 2f;
			rigidbody.gameObject.layer = layer;
		}
		StartCoroutine(_E001(componentsInChildren));
	}

	protected Corpse NewCorpse(_E343 equipment, _E512 customization, bool reinitBody, GameWorld gameWorld)
	{
		NewLootItem(equipment, _E914._E000(10256), gameWorld);
		Customization = customization;
		PlayerBody componentInChildren = GetComponentInChildren<PlayerBody>();
		if (reinitBody)
		{
			componentInChildren._E000(customization, equipment, LayerMask.NameToLayer(_E914._E000(3604)));
		}
		componentInChildren._E005(ItemOwner);
		return this;
	}

	public override void _E065()
	{
		PlayerBody componentInChildren = GetComponentInChildren<PlayerBody>();
		componentInChildren._E006();
		componentInChildren._E00F();
		base._E065();
	}

	public IEnumerator _E001(Rigidbody[] _E000)
	{
		yield return new WaitForSeconds(1f);
		bool flag = false;
		do
		{
			int num = 0;
			foreach (Rigidbody rigidbody in _E000)
			{
				rigidbody.drag *= 1.1f;
				rigidbody.angularDrag *= 1.1f;
				if (rigidbody.IsSleeping())
				{
					num++;
				}
			}
			flag = num > 6;
			yield return new WaitForSeconds(0.5f);
		}
		while (!flag);
		foreach (Rigidbody rigidbody2 in _E000)
		{
			rigidbody2.isKinematic = true;
		}
		foreach (Rigidbody rigidbody3 in _E000)
		{
			Joint component = rigidbody3.GetComponent<Joint>();
			if (component != null)
			{
				Object.Destroy(component);
			}
			Object.Destroy(rigidbody3);
			yield return new WaitForEndOfFrame();
		}
	}
}
