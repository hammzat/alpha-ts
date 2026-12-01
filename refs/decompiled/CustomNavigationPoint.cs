using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

[Serializable]
public class CustomNavigationPoint
{
	public string Id;

	public Vector3 Position;

	public bool SideInCurrentTime;

	public CoverPoint[] CovPoints;

	public CoverPoint[] SidePoints;

	public Vector3 ToWallVector;

	public float CurrentPathLengthToPlayer;

	public string[] NeighIds;

	public float[] NeighDist;

	public CustomPath[] Paths;

	public float CurrTimeInNavigationPoint;

	public CustomPath CoveringPath;

	public float CoveringWeight;

	public List<int> CurrentValidPoints = new List<int>();

	public List<Vector3> DangerPoints = new List<Vector3>();

	public float Weight;

	public float G;

	public float H;

	public CustomNavigationPoint PathParent;

	public CustomNavigationPoint(string _E000, Vector3 _E001, Vector3 _E002, List<CoverPointGroup> _E003, List<CustomPath> _E004)
	{
		Id = _E000;
		Position = _E001;
		ToWallVector = _E002.normalized;
		NeighIds = _E003.Select((CoverPointGroup coverPointGroup) => coverPointGroup.GroupId).ToArray();
		NeighDist = _E004.Select((CustomPath customPath) => customPath._E002()).ToArray();
		Paths = _E004.ToArray();
	}

	public CustomNavigationPoint(CustomNavigationPoint _E000)
	{
		Id = _E000.Id;
		Position = _E000.Position;
		CovPoints = _E000.CovPoints;
		SidePoints = _E000.SidePoints;
		ToWallVector = _E000.ToWallVector;
		NeighIds = _E000.NeighIds;
		NeighDist = _E000.NeighDist;
		Paths = _E000.Paths;
	}

	public void _E000(EFT.CoverPoint[] _E000)
	{
		CovPoints = _E000.Select((EFT.CoverPoint coverPoint) => new CoverPoint(coverPoint.transform.position, coverPoint.transform.GetChild(0).position - ToWallVector.normalized, coverPoint.SidePoint, this)).ToArray();
		if (CovPoints.Length > 1)
		{
			CoverPoint[] array = CovPoints.Where((CoverPoint coverPoint) => coverPoint.SidePoint).ToArray();
			if (array.Length > 1)
			{
				SidePoints = new CoverPoint[2]
				{
					array[0],
					array[1]
				};
			}
		}
	}

	[CompilerGenerated]
	private static string _E001(CoverPointGroup _E000)
	{
		return _E000.GroupId;
	}

	[CompilerGenerated]
	private static float _E002(CustomPath _E000)
	{
		return _E000._E002();
	}

	[CompilerGenerated]
	private CoverPoint _E003(EFT.CoverPoint _E000)
	{
		return new CoverPoint(_E000.transform.position, _E000.transform.GetChild(0).position - ToWallVector.normalized, _E000.SidePoint, this);
	}

	[CompilerGenerated]
	private static bool _E004(CoverPoint _E000)
	{
		return _E000.SidePoint;
	}
}
