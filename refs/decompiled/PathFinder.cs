using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathFinder : MonoBehaviour
{
	public int MaxDepth = 1000;

	public float ToEnemyDistPenalty = 40f;

	public float VisiblePenaltyPerRaycast;

	public float IgnoreEnemyDistance = 30f;

	private Dictionary<string, CustomNavigationPoint> m__E000;

	private readonly Dictionary<string, CustomNavigationPoint> m__E001 = new Dictionary<string, CustomNavigationPoint>();

	private readonly Dictionary<string, CustomNavigationPoint> m__E002 = new Dictionary<string, CustomNavigationPoint>();

	private CustomNavigationPoint m__E003;

	private CustomNavigationPoint m__E004;

	private CustomNavigationPoint m__E005;

	private Vector3[] m__E006;

	private int _E007;

	private readonly Vector3 _E008 = Vector3.up * 1.36f;

	private string _E009;

	private Coroutine _E00A;

	public bool Busy;

	private readonly _E5BF _E00B = new _E5BF();

	public void _E000(_E111 _E000, Action<_E111> _E001)
	{
		_E1E1._E001(_E000.Owner, _E914._E000(25950));
		_E00B._E001(this._E001(_E000, _E001));
	}

	private void Update()
	{
		_E00B.Update();
	}

	public IEnumerator _E001(_E111 _E000, Action<_E111> _E001)
	{
		this.m__E006 = _E000.EnemiesPositions;
		this.m__E000 = _E000.ZoneGroupsDict;
		this.m__E001.Clear();
		this.m__E002.Clear();
		this.m__E003 = (this.m__E004 = _E000.InitGroup);
		this.m__E002.Add(this.m__E004.Id, this.m__E004);
		this.m__E005 = _E000.DestGroup;
		this.m__E003.PathParent = null;
		_E007 = 0;
		bool flag = true;
		_E009 = string.Empty;
		while (this.m__E004.Id != this.m__E005.Id)
		{
			if (!_E003(_E000))
			{
				if (_E000.Break)
				{
					yield return _E002(_E000);
					_E1E1._E001(_E000.Owner, _E914._E000(26096));
					_E001(_E000);
					yield break;
				}
				_E1E1._E001(_E000.Owner, _E914._E000(25897));
				yield return _E004(_E000);
				_E1E1._E001(_E000.Owner, _E914._E000(25887));
			}
			_E1E1._E001(_E000.Owner, _E914._E000(26090));
			if (this.m__E002.Count == 0)
			{
				_E009 = _E914._E000(26077) + _E007;
				_E1E1._E001(_E000.Owner, _E009);
				flag = false;
				break;
			}
			if (_E007 > MaxDepth)
			{
				_E009 = _E914._E000(26045);
				_E1E1._E001(_E000.Owner, _E009);
				flag = false;
				break;
			}
		}
		CustomPath customPath = new CustomPath
		{
			Status = EPathStatus.Calculate
		};
		if (flag)
		{
			CustomNavigationPoint customNavigationPoint = this.m__E004;
			customPath._E000(new Corner
			{
				Pos = customNavigationPoint.Position,
				PointsGroup = customNavigationPoint
			});
			while (customNavigationPoint.PathParent != null && customNavigationPoint.PathParent != _E000.InitGroup)
			{
				CustomNavigationPoint pathParent = customNavigationPoint.PathParent;
				customPath._E000(new Corner
				{
					Pos = pathParent.Position,
					PointsGroup = pathParent
				});
				customNavigationPoint = pathParent;
			}
			customPath._E000(new Corner
			{
				Pos = this.m__E003.Position,
				PointsGroup = _E000.InitGroup
			});
			_E1E1._E001(_E000.Owner, _E914._E000(26003));
			PathLabelsDrawer._E000(customPath.Corners);
			yield return _E002(_E000);
			customPath.Status = EPathStatus.Complete;
			_E000.Callback(customPath);
			_E1E1._E001(_E000.Owner, _E914._E000(26008));
			_E001(_E000);
		}
		else
		{
			_E1E1._E000(_E009);
			customPath.Status = EPathStatus.Invalid;
			_E000.Callback(customPath);
			yield return _E002(_E000);
			_E001(_E000);
		}
	}

	private IEnumerator _E002(_E111 _E000)
	{
		_E1E1._E001(_E000.Owner, _E914._E000(25994));
		Dictionary<string, CustomNavigationPoint>.ValueCollection values = this.m__E001.Values;
		int num = 0;
		foreach (CustomNavigationPoint item in values)
		{
			item.PathParent = null;
			int num2;
			num = (num2 = num + 1);
			if (num2 % 20 == 0)
			{
				yield return null;
			}
		}
		_E1E1._E001(_E000.Owner, _E914._E000(31330));
	}

	private bool _E003(_E111 _E000)
	{
		_E007++;
		_E1E1._E001(_E000.Owner, _E914._E000(25932) + _E007);
		CustomNavigationPoint customNavigationPoint = null;
		float num = float.MaxValue;
		foreach (KeyValuePair<string, CustomNavigationPoint> item in this.m__E002)
		{
			CustomNavigationPoint value = item.Value;
			if (value.Weight < num)
			{
				num = value.Weight;
				customNavigationPoint = item.Value;
			}
		}
		if (this.m__E002.ContainsKey(this.m__E005.Id) && num >= this.m__E000[this.m__E005.Id].Weight * 1.3f)
		{
			this.m__E005.PathParent = this.m__E004;
			this.m__E004 = this.m__E005;
			return true;
		}
		if (customNavigationPoint != null)
		{
			this.m__E004 = customNavigationPoint;
			this.m__E001.Add(customNavigationPoint.Id, customNavigationPoint);
			this.m__E002.Remove(customNavigationPoint.Id);
			return false;
		}
		return true;
	}

	private IEnumerator _E004(_E111 _E000)
	{
		int num = this.m__E004.NeighIds.Length;
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			_E1E1._E001(_E000.Owner, _E914._E000(31316) + _E000.GetHashCode() + _E914._E000(31324) + _E000.Break);
			if (_E000.Break)
			{
				_E1E1._E001(_E000.Owner, _E914._E000(31300));
				break;
			}
			_E1E1._E001(_E000.Owner, i.ToString());
			CustomNavigationPoint customNavigationPoint = this.m__E000[this.m__E004.NeighIds[i]];
			if (!this.m__E001.ContainsKey(customNavigationPoint.Id))
			{
				if (!this.m__E002.ContainsKey(customNavigationPoint.Id))
				{
					customNavigationPoint.PathParent = this.m__E004;
					customNavigationPoint.H = (customNavigationPoint.Position - this.m__E005.Position).magnitude;
					customNavigationPoint.G = _E005(this.m__E004, i, _E000.Step, ref num2);
					customNavigationPoint.Weight = customNavigationPoint.G + customNavigationPoint.H;
					this.m__E002.Add(customNavigationPoint.Id, customNavigationPoint);
					_E1E1._E001(_E000.Owner, _E914._E000(31266));
				}
				else
				{
					float num3 = _E005(this.m__E004, i, _E000.Step, ref num2);
					if (num3 < customNavigationPoint.G)
					{
						customNavigationPoint.Weight = (customNavigationPoint.G = num3) + customNavigationPoint.H;
						customNavigationPoint.PathParent = this.m__E004;
					}
				}
			}
			if (num2 > 80)
			{
				num2 = 0;
				yield return _E000;
			}
		}
	}

	private float _E005(CustomNavigationPoint _E000, int _E001, float _E002, ref int _E003)
	{
		float num = 0f;
		CustomPath customPath = _E000.Paths[_E001];
		float num2 = _E002;
		int num3 = customPath.Corners.Count - 1;
		Vector3 vector3 = default(Vector3);
		for (int i = 0; i < num3; i++)
		{
			Vector3 vector = customPath.Corners[i].Pos + _E008;
			Vector3 vector2 = customPath.Corners[i + 1].Pos + _E008;
			vector3.x = vector2.x - vector.x;
			vector3.y = vector2.y - vector.y;
			vector3.z = vector2.z - vector.z;
			float num4 = _E0D4._E002(vector3);
			vector3.x /= num4;
			vector3.y /= num4;
			vector3.z /= num4;
			while (num4 > 0.01f)
			{
				if (num2 > num4)
				{
					num2 -= num4;
					break;
				}
				vector.x += vector3.x * num2;
				vector.y += vector3.y * num2;
				vector.z += vector3.z * num2;
				if (this.m__E006 != null)
				{
					num += _E006(vector, ref _E003);
				}
				num2 = _E002;
				num4 = (vector - vector2).magnitude;
			}
		}
		return _E000.G + _E000.NeighDist[_E001] + num;
	}

	private float _E006(Vector3 _E000, ref int _E001)
	{
		float num = 0f;
		for (int i = 0; i < this.m__E006.Length; i++)
		{
			Vector3 vector = this.m__E006[i];
			float magnitude = (_E000 - vector).magnitude;
			if (!(magnitude > IgnoreEnemyDistance))
			{
				_E001++;
				if (!Physics.Linecast(_E000, vector, _E5B4.HighPolyWithTerrainMask))
				{
					num += ToEnemyDistPenalty / magnitude + VisiblePenaltyPerRaycast;
				}
			}
		}
		return num;
	}
}
