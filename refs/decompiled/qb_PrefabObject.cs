using System;
using UnityEngine;

[Serializable]
public class qb_PrefabObject
{
	public UnityEngine.Object prefab;

	public float weight = 0.1f;

	public qb_PrefabObject(UnityEngine.Object _E000)
	{
		prefab = _E000;
	}

	public qb_PrefabObject(UnityEngine.Object _E000, float _E001)
	{
		prefab = _E000;
		weight = _E001;
	}
}
