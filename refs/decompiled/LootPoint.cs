using System.Linq;
using UnityEngine;

public class LootPoint : MonoBehaviour
{
	public LootPointInner Settings;

	private _E433[] m__E000;

	public _E433[] Trees
	{
		get
		{
			if (this.m__E000 == null || this.m__E000.Length == 0)
			{
				return this.m__E000 = Location.TemplatesTree.Select(_E433._E000).ToArray();
			}
			return this.m__E000;
		}
	}

	public LootPointInner _E000()
	{
		Settings.Position = _E432._E001(base.transform.position);
		Settings.Rotation = _E432._E001(base.transform.rotation.eulerAngles);
		Settings.Id = base.gameObject.name;
		return Settings;
	}

	public void _E001(LootPointInner _E000)
	{
		Settings = _E000;
		base.transform.position = _E000.Position._E000();
		base.transform.rotation = Quaternion.Euler(_E000.Rotation._E000());
		base.gameObject.name = _E000.Id;
	}
}
