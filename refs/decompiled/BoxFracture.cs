using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

[AddComponentMenu("Destruction/Box Fracture")]
[RequireComponent(typeof(Trigger))]
[RequireComponent(typeof(BoxCollider))]
[RequireComponent(typeof(Rigidbody))]
public class BoxFracture : BaseFracture
{
	[CompilerGenerated]
	private sealed class _E88F : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal Vector3[] _E000;

		internal int _E001;

		internal int _E002;

		internal int _E003;

		internal Vector3 _E004;

		internal int _E005;

		internal object _E006;

		internal Vector3[] _E007;

		internal BoxFracture _E008;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _E006;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _E006;
			}
		}

		public bool MoveNext()
		{
			uint num = (uint)_E005;
			_E005 = -1;
			switch (num)
			{
			case 0u:
				_E008.InitializeDestruction();
				_E008.m__E000 = new List<Vector3>(this._E000);
				_E001 = 0;
				_E002 = this._E000.Length;
				goto case 1u;
			case 1u:
				if (_E002 > 0)
				{
					for (_E003 = 0; _E003 < Mathf.Min(_E008.ShardsPerFrame, _E002); _E003++)
					{
						_E002--;
						_E004 = this._E000[_E001++];
						_E008._E000(_E004);
						_E008.m__E000.Sort(_E000);
						_E008._E001(_E004);
						if (_E008.Vertices.Count > 3)
						{
							_E008.NewVertices = _E008.Vertices.ToArray();
							_E008.NewTriangles = ConvexHull._E000(_E008.NewVertices);
							if (_E008.NewTriangles != null)
							{
								_E008.CreateShardMesh(_E004);
							}
						}
					}
					_E006 = null;
					_E005 = 1;
					return true;
				}
				_E008.FinalizeDestruction();
				_E005 = -1;
				break;
			}
			return false;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			_E005 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		internal int _E000(Vector3 _E000, Vector3 _E001)
		{
			float sqrMagnitude = (_E000 - _E004).sqrMagnitude;
			float num = sqrMagnitude;
			double num2 = (_E001 - _E004).sqrMagnitude;
			return num.CompareTo((float)num2);
		}
	}

	[CompilerGenerated]
	private sealed class _E890
	{
		internal Vector3[] _E000;
	}

	[CompilerGenerated]
	private sealed class _E891
	{
		internal int _E000;

		internal _E890 _E001;

		internal int _E000(Vector3 _E000, Vector3 _E001)
		{
			float sqrMagnitude = (_E000 - this._E001._E000[this._E000]).sqrMagnitude;
			float num = sqrMagnitude;
			float sqrMagnitude2 = (_E001 - this._E001._E000[this._E000]).sqrMagnitude;
			return num.CompareTo(sqrMagnitude2);
		}
	}

	private new List<Vector3> m__E000;

	protected override void ImmediateFracture(Vector3[] points)
	{
		InitializeDestruction();
		this.m__E000 = new List<Vector3>(points);
		int i;
		for (i = 0; i < points.Length; i++)
		{
			_E000(points[i]);
			this.m__E000.Sort(delegate(Vector3 _E000, Vector3 _E001)
			{
				float sqrMagnitude = (_E000 - points[i]).sqrMagnitude;
				float num = sqrMagnitude;
				float sqrMagnitude2 = (_E001 - points[i]).sqrMagnitude;
				return num.CompareTo(sqrMagnitude2);
			});
			_E001(points[i]);
			if (Vertices.Count > 3)
			{
				NewVertices = Vertices.ToArray();
				NewTriangles = ConvexHull._E000(NewVertices);
				if (NewTriangles != null)
				{
					CreateShardMesh(points[i]);
				}
			}
		}
		FinalizeDestruction();
	}

	protected override IEnumerator SpreadFracture(Vector3[] points)
	{
		InitializeDestruction();
		this.m__E000 = new List<Vector3>(points);
		int num = 0;
		int num2 = points.Length;
		while (num2 > 0)
		{
			for (int i = 0; i < Mathf.Min(ShardsPerFrame, num2); i++)
			{
				num2--;
				Vector3 vector = points[num++];
				_E000(vector);
				this.m__E000.Sort(((_E88F)(object)this)._E000);
				_E001(vector);
				if (Vertices.Count > 3)
				{
					NewVertices = Vertices.ToArray();
					NewTriangles = ConvexHull._E000(NewVertices);
					if (NewTriangles != null)
					{
						CreateShardMesh(vector);
					}
				}
			}
			yield return null;
		}
		FinalizeDestruction();
	}

	private void _E000(Vector3 _E000)
	{
		Vector3 vector = _E000 - MaxBounds;
		Vector3 vector2 = MinBounds - _E000;
		BaseFracture.InitPlanes[0].w = vector.x;
		BaseFracture.InitPlanes[1].w = vector.y;
		BaseFracture.InitPlanes[2].w = vector.z;
		BaseFracture.InitPlanes[3].w = vector2.x;
		BaseFracture.InitPlanes[4].w = vector2.y;
		BaseFracture.InitPlanes[5].w = vector2.z;
		Planes.Clear();
		Planes.AddRange(BaseFracture.InitPlanes);
	}

	private new void _E001(Vector3 _E000)
	{
		float num = float.PositiveInfinity;
		for (int i = 1; i < this.m__E000.Count; i++)
		{
			Vector3 vector = this.m__E000[i] - _E000;
			float sqrMagnitude = vector.sqrMagnitude;
			if ((double)sqrMagnitude > (double)num * (double)num)
			{
				break;
			}
			Vector4 item = vector.normalized;
			item.w = (0f - Mathf.Sqrt(sqrMagnitude)) / 2f;
			Planes.Add(item);
			GetVerticesInPlane();
			if (Vertices.Count <= 3)
			{
				break;
			}
			_E003();
			num = _E002();
		}
	}

	private float _E002()
	{
		float num = Vertices[0].sqrMagnitude;
		int count = Vertices.Count;
		for (int i = 1; i < count; i++)
		{
			float sqrMagnitude = Vertices[i].sqrMagnitude;
			if ((double)num < (double)sqrMagnitude)
			{
				num = sqrMagnitude;
			}
		}
		return Mathf.Sqrt(num) * 2f;
	}

	private void _E003()
	{
		if (PlaneIndices.Count == Planes.Count)
		{
			return;
		}
		int num = 0;
		foreach (int planeIndex in PlaneIndices)
		{
			if (num != planeIndex)
			{
				Planes[num] = Planes[planeIndex];
			}
			num++;
		}
		int num2 = PlaneIndices.Count - num;
		if (num2 < 0)
		{
			Planes.RemoveRange(num - 1, num2);
		}
	}
}
