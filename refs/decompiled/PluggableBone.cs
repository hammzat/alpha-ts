using System;
using System.Collections.Generic;
using UnityEngine;

public class PluggableBone : MonoBehaviour
{
	[SerializeField]
	public string BonePath;

	public void _E000(Skeleton _E000)
	{
		Dictionary<string, Transform> bones = _E000.Bones;
		if (!bones.ContainsKey(BonePath))
		{
			throw new Exception(_E914._E000(60131) + BonePath + _E914._E000(60112) + _E000);
		}
		base.transform.SetParent(bones[BonePath], worldPositionStays: false);
	}

	public void _E001()
	{
		base.transform.SetParent(null, worldPositionStays: false);
	}
}
