using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class CustomPath
{
	[NonSerialized]
	public Vector3 _up = Vector3.up * 1.1f;

	public List<Corner> Corners;

	[NonSerialized]
	public EPathStatus Status;

	private List<Corner> _temporarilyCorners = new List<Corner>(100);

	public CustomPath()
	{
		Corners = new List<Corner>(50);
	}

	public void _E000(params Corner[] _E000)
	{
		Corners.AddRange(_E000);
	}

	public void Update(Vector3 enemyWeaponRoot, List<_E0F1> leanPoints, _E115 lookController)
	{
		_temporarilyCorners.Clear();
		for (int i = 0; i < Corners.Count - 1; i++)
		{
			NavMeshPath navMeshPath = new NavMeshPath();
			if (NavMesh.CalculatePath(Corners[i].Pos, Corners[i + 1].Pos, -1, navMeshPath))
			{
				if (navMeshPath.status != NavMeshPathStatus.PathComplete)
				{
					Status = EPathStatus.Invalid;
				}
				Vector3[] corners = navMeshPath.corners;
				Corner[] array = new Corner[corners.Length];
				for (int j = 0; j < corners.Length; j++)
				{
					array[j] = new Corner
					{
						Pos = corners[j]
					};
				}
				array[0].PointsGroup = Corners[i].PointsGroup;
				array[array.Length - 1].PointsGroup = Corners[i + 1].PointsGroup;
				_temporarilyCorners.AddRange(array);
			}
		}
		int num = 1;
		while (num < _temporarilyCorners.Count - 1)
		{
			if ((_temporarilyCorners[num].Pos - _temporarilyCorners[num + 1].Pos).magnitude < 0.01f)
			{
				_temporarilyCorners.RemoveAt(num);
			}
			else
			{
				num++;
			}
		}
		for (int k = 0; k < _temporarilyCorners.Count - 1; k++)
		{
			Vector3 vector = (_temporarilyCorners[k + 1].Pos - _temporarilyCorners[k].Pos).normalized * 0.4f;
			vector.y = 0f;
			Vector3 vector2 = Quaternion.Euler(0f, 90f, 0f) * vector;
			Vector3 vector3 = Quaternion.Euler(0f, -90f, 0f) * vector;
			vector.y = 0f;
			NavMesh.SamplePosition(_temporarilyCorners[k].Pos + vector2, out var hit, 0.1f, -1);
			if (hit.hit)
			{
				_temporarilyCorners[k].Pos = hit.position;
				continue;
			}
			NavMesh.SamplePosition(_temporarilyCorners[k].Pos + vector3, out hit, 0.1f, -1);
			if (hit.hit)
			{
				_temporarilyCorners[k].Pos = hit.position;
			}
		}
		Corners = _temporarilyCorners;
		StaticManager._E003(_E001(enemyWeaponRoot, leanPoints, lookController, Corners));
	}

	public IEnumerator _E001(Vector3 _E000, List<_E0F1> _E001, _E115 _E002, List<Corner> _E003)
	{
		yield return _E006(_E002, _E003, _E000);
	}

	private IEnumerator _E002(Corner _E000, Corner _E001, bool _E002, List<_E0F1> _E003)
	{
		float num = 0.2f;
		CustomNavigationPoint pointsGroup = _E000.PointsGroup;
		Vector3 normalized = (_E001.Pos - _E000.Pos).normalized;
		Vector3 vector2;
		Vector3 vector3;
		if (!_E002)
		{
			Vector3 normalized2 = (pointsGroup.SidePoints[0].Origin - pointsGroup.Position).normalized;
			Vector3 normalized3 = (pointsGroup.SidePoints[1].Origin - pointsGroup.Position).normalized;
			Vector3 vector = _E000.Pos - pointsGroup.Position;
			if (Vector3.Dot(normalized2, normalized) > Vector3.Dot(normalized3, normalized))
			{
				vector2 = pointsGroup.SidePoints[0].Origin + vector + _up;
				vector3 = normalized2;
			}
			else
			{
				vector2 = pointsGroup.SidePoints[1].Origin + vector + _up;
				vector3 = normalized3;
			}
		}
		else
		{
			Vector3 vector4 = Quaternion.Euler(0f, 90f, 0f) * pointsGroup.ToWallVector;
			Vector3 vector5 = Quaternion.Euler(0f, -90f, 0f) * pointsGroup.ToWallVector;
			vector3 = ((!(Vector3.Dot(vector4, normalized) > Vector3.Dot(vector5, normalized))) ? vector5 : vector4);
			vector2 = _E000.Pos + _up;
		}
		Vector3 vector6 = vector2 + vector3;
		NavMesh.Raycast(_E000.Pos, _E000.Pos + vector3, out var hit, -1);
		if (hit.hit)
		{
			vector6 = hit.position - vector3 * 0.3f;
		}
		float num2 = _E0D4._E001(vector2.x - vector6.x, vector2.y - vector6.y, vector2.z - vector6.z);
		for (int i = 0; num2 > 0f || i < 10; i++)
		{
			vector2 += vector3 * num;
			num2 -= num;
			if (num2 < 0f)
			{
				vector2 = vector6;
			}
			if (this._E003(vector2, pointsGroup, vector3, _E003))
			{
				break;
			}
			yield return null;
		}
	}

	private bool _E003(Vector3 _E000, CustomNavigationPoint _E001, Vector3 _E002, ICollection<_E0F1> _E003)
	{
		if (Physics.Raycast(_E000, _E001.ToWallVector, out var hitInfo, (int)_E5B4.HighPolyWithTerrainMask))
		{
			if (hitInfo.distance < 10f)
			{
				return false;
			}
			_E003.Add(_E005(_E000, _E001.ToWallVector, _E004(_E001.ToWallVector, _E002)));
			return true;
		}
		_E003.Add(_E005(_E000, _E001.ToWallVector, _E004(_E001.ToWallVector, _E002)));
		return true;
	}

	private _E0F1.ELeanSide _E004(Vector3 _E000, Vector3 _E001)
	{
		return (!(_E000.z * _E001.x - _E000.x * _E001.z > 0f)) ? _E0F1.ELeanSide.Right : _E0F1.ELeanSide.Left;
	}

	private _E0F1 _E005(Vector3 _E000, Vector3 _E001, _E0F1.ELeanSide _E002)
	{
		_E0F1 obj = new _E0F1();
		obj.Point = _E000;
		obj.Direction = _E001;
		obj.Side = _E002;
		return obj;
	}

	private IEnumerator _E006(_E115 _E000, List<Corner> _E001, Vector3 _E002)
	{
		_E000.Reset();
		int num = 0;
		float num2 = 0.5f;
		float num3 = 20f;
		float num4 = 20f;
		Vector3 point = _E001[_E001.Count - 1].Pos;
		for (int i = 0; i < _E001.Count - 1; i++)
		{
			Vector3 vector = _E001[i].Pos + _up;
			Vector3 vector2 = _E001[i + 1].Pos + _up;
			Vector3 normalized = (vector2 - vector).normalized;
			bool flag = false;
			while ((vector2 - vector).magnitude > 0.01f)
			{
				if (!_E007(ref vector, vector2, ref num2))
				{
					vector = vector2;
					continue;
				}
				if (!Physics.Linecast(vector, _E002, out var hitInfo, _E5B4.HighPolyWithTerrainMask))
				{
					point = vector2;
					flag = true;
					break;
				}
				Vector3 vector3 = Quaternion.Euler(0f, 90f, 0f) * normalized;
				Vector3 vector4 = Quaternion.Euler(0f, -90f, 0f) * normalized;
				float num5 = ((!Physics.Raycast(vector, vector3, out hitInfo, 20f, _E5B4.HighPolyWithTerrainMask)) ? 20f : hitInfo.distance);
				float num6 = ((!Physics.Raycast(vector, vector4, out hitInfo, 20f, _E5B4.HighPolyWithTerrainMask)) ? 20f : hitInfo.distance);
				bool flag2 = num5 - num3 > 3f;
				bool flag3 = num6 - num4 > 3f;
				if (flag2 || flag3)
				{
					_E0F0 obj = new _E0F0
					{
						Point = vector,
						Right = null,
						Left = null
					};
					if (flag2)
					{
						obj.Left = vector3;
					}
					if (flag3)
					{
						obj.Right = vector4;
					}
					_E000._E000(obj);
				}
				num3 = num5;
				num4 = num6;
				num++;
				if (num > 2)
				{
					num = 0;
					yield return null;
				}
			}
			if (flag)
			{
				break;
			}
		}
		_E000._E000(new _E0F0
		{
			Point = point
		});
	}

	private bool _E007(ref Vector3 _E000, Vector3 _E001, ref float _E002)
	{
		Vector3 vector = _E001 - _E000;
		if (_E002 > vector.magnitude)
		{
			_E002 -= vector.magnitude;
			return false;
		}
		_E000 += vector.normalized * _E002;
		_E002 = 0.8f;
		return true;
	}
}
