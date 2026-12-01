using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;

public class CoverPointGroup : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E0E1
	{
		internal CoverPointGroup _E000;

		internal bool _E000(CoverPointGroup _E000)
		{
			return this._E000 == _E000;
		}
	}

	private Vector3 m__E000;

	public List<CoverPointGroup> Neighbors = new List<CoverPointGroup>();

	public Transform ToWallHelper;

	[SerializeField]
	private List<CustomPath> _toNeighborsPaths = new List<CustomPath>();

	public static List<CoverPointGroup> AllGroups;

	public static float CollinearDist;

	[CompilerGenerated]
	private static Func<Vector3, Corner> m__E001;

	public Vector3 ToWallVector
	{
		get
		{
			return this.m__E000;
		}
		set
		{
			this.m__E000 = value.normalized;
		}
	}

	public string GroupId => base.name;

	public List<CustomPath> NeighborsPaths => _toNeighborsPaths;

	public List<EFT.CoverPoint> Childs => base.transform.GetComponentsInChildren<EFT.CoverPoint>().ToList();

	public void _E000()
	{
		Neighbors.Clear();
		_toNeighborsPaths.Clear();
	}

	public void _E001(CoverPointGroup _E000)
	{
		if (!(Neighbors.Find((CoverPointGroup coverPointGroup) => _E000 == coverPointGroup) != null))
		{
			_E002(_E000);
		}
	}

	private void _E002(CoverPointGroup _E000)
	{
		if ((_E000.transform.position - base.transform.position).magnitude > 30f)
		{
			return;
		}
		NavMeshPath navMeshPath = new NavMeshPath();
		NavMesh.CalculatePath(_E000.transform.position, base.transform.position, -1, navMeshPath);
		if (navMeshPath.corners.Length < 1)
		{
			return;
		}
		float num = navMeshPath._E001();
		if (num < 35f && navMeshPath.status == NavMeshPathStatus.PathComplete)
		{
			CoverPointGroup component = _E000.GetComponent<CoverPointGroup>();
			Neighbors.Add(component);
			CustomPath customPath = new CustomPath();
			customPath._E000(navMeshPath.corners.Select((Vector3 pos) => new Corner
			{
				Pos = pos
			}).ToArray());
			_toNeighborsPaths.Add(customPath);
		}
	}

	public void _E003()
	{
		foreach (CoverPointGroup neighbor in Neighbors)
		{
			neighbor._E001(this);
		}
	}

	private bool _E004(CustomPath _E000, Vector3 _E001)
	{
		float collinearDist = CollinearDist;
		for (int i = 0; i < _E000.Corners.Count - 1; i++)
		{
			if (_E000.Corners.Count < 2)
			{
				return false;
			}
			Vector3 vector = _E000.Corners[i].Pos - _E000.Corners[i + 1].Pos;
			Vector3 sourcePosition = _E000.Corners[i + 1].Pos + vector / 2f;
			bool flag = NavMesh.Raycast(sourcePosition, _E001, out var _, -1);
			Vector3 lhs = _E001 - _E000.Corners[i].Pos;
			Vector3 vector2 = _E001 - _E000.Corners[i + 1].Pos;
			float magnitude = Vector3.Cross(vector, vector2).magnitude;
			float num = magnitude / vector.magnitude;
			float num2 = Vector3.Dot(lhs, vector);
			float num3 = Vector3.Dot(vector2, vector);
			if (!flag && num < collinearDist && num2 * num3 < 0f)
			{
				return true;
			}
		}
		return false;
	}

	public void _E005()
	{
		int num = 0;
		while (num < _toNeighborsPaths.Count)
		{
			int i = 0;
			CustomPath customPath = _toNeighborsPaths[num];
			bool flag = false;
			for (; i < Neighbors.Count; i++)
			{
				if (i != num && _E004(customPath, Neighbors[i].transform.position))
				{
					_toNeighborsPaths.RemoveAt(num);
					Neighbors.RemoveAt(num);
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				num++;
			}
		}
	}

	private void OnDrawGizmos()
	{
	}

	[CompilerGenerated]
	private static Corner _E006(Vector3 _E000)
	{
		return new Corner
		{
			Pos = _E000
		};
	}
}
