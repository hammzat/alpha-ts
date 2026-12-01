using System;
using EFT;
using UnityEngine;

[Serializable]
public class CoverPoint : _E0E8
{
	public Vector3 PointForRaycast;

	public bool GoodAllocation;

	public BotOwner Owner;

	public float Side;

	public bool SidePoint;

	[NonSerialized]
	public CustomNavigationPoint Parent;

	public CoverPoint(Vector3 _E000, Vector3 _E001, bool _E002, CustomNavigationPoint _E003 = null)
	{
		Origin = _E000;
		PointForRaycast = _E001;
		SidePoint = _E002;
		if (_E003 != null)
		{
			Parent = _E003;
			Side = Math.Sign(Vector3.Cross(_E000 - _E003.Position, _E003.ToWallVector).y);
		}
		else
		{
			_E1E1._E000(_E914._E000(25664));
		}
	}

	public void Reset()
	{
		Owner = null;
	}
}
