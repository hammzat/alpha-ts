using System;
using System.Collections.Generic;
using UnityEngine;

public class RoadsTerrainAligner : MonoBehaviour
{
	private class _E75D
	{
		public Vector3[] HitWorldPoints = new Vector3[3];

		public List<Vector3[]> HeightmapPointsVariants = new List<Vector3[]>();

		public void _E000(Vector3 _E000, Vector3 _E001, int _E002)
		{
			Vector3[] array = new Vector3[3];
			Vector3[] array2 = new Vector3[3];
			Vector3[] array3 = new Vector3[3];
			Vector3[] array4 = new Vector3[3];
			for (int i = 0; i < 3; i++)
			{
				Vector3 vector = HitWorldPoints[i] - _E000;
				vector.x /= _E001.x;
				vector.y /= _E001.y;
				vector.z /= _E001.z;
				vector.x *= _E002;
				vector.z *= _E002;
				float x = vector.x;
				float z = vector.z;
				vector.x = Mathf.CeilToInt(x);
				vector.z = Mathf.CeilToInt(z);
				array[i] = vector;
				vector.x = Mathf.FloorToInt(x);
				vector.z = Mathf.FloorToInt(z);
				array2[i] = vector;
				vector.x = Mathf.FloorToInt(x);
				vector.z = Mathf.CeilToInt(z);
				array3[i] = vector;
				vector.x = Mathf.CeilToInt(x);
				vector.z = Mathf.FloorToInt(z);
				array4[i] = vector;
			}
			HeightmapPointsVariants.Clear();
			HeightmapPointsVariants.Add(array);
			HeightmapPointsVariants.Add(array2);
			HeightmapPointsVariants.Add(array3);
			HeightmapPointsVariants.Add(array4);
			this._E001();
		}

		private void _E001()
		{
			if (HeightmapPointsVariants[0][0].z > HeightmapPointsVariants[0][1].z)
			{
				for (int i = 0; i < HeightmapPointsVariants.Count; i++)
				{
					_E002(ref HeightmapPointsVariants[i][0], ref HeightmapPointsVariants[i][1]);
				}
				_E002(ref HitWorldPoints[0], ref HitWorldPoints[1]);
			}
			if (HeightmapPointsVariants[0][0].z > HeightmapPointsVariants[0][2].z)
			{
				for (int j = 0; j < HeightmapPointsVariants.Count; j++)
				{
					_E002(ref HeightmapPointsVariants[j][0], ref HeightmapPointsVariants[j][2]);
				}
				_E002(ref HitWorldPoints[0], ref HitWorldPoints[2]);
			}
			if (HeightmapPointsVariants[0][1].z > HeightmapPointsVariants[0][2].z)
			{
				for (int k = 0; k < HeightmapPointsVariants.Count; k++)
				{
					_E002(ref HeightmapPointsVariants[k][1], ref HeightmapPointsVariants[k][2]);
				}
				_E002(ref HitWorldPoints[1], ref HitWorldPoints[2]);
			}
		}

		private void _E002(ref Vector3 _E000, ref Vector3 _E001)
		{
			Vector3 vector = _E000;
			_E000 = _E001;
			_E001 = vector;
		}

		public override string ToString()
		{
			string text = _E914._E000(47254);
			string text2 = _E914._E000(47232);
			for (int i = 0; i < 3; i++)
			{
				text = text + _E914._E000(24357) + HitWorldPoints[i].ToString(_E914._E000(47478));
			}
			return text + _E914._E000(12001) + text2;
		}
	}

	public Texture2D Heightmap;

	[SerializeField]
	private float _offsetFromMesh = 0.02f;

	[SerializeField]
	private float _raycastOffset = 10f;

	[SerializeField]
	private float _raycastDistance = 500f;

	private Terrain m__E000;

	private TerrainData m__E001;

	private List<_E75D> m__E002 = new List<_E75D>();

	private void _E000()
	{
		MeshFilter component = GetComponent<MeshFilter>();
		Mesh sharedMesh = component.sharedMesh;
		this.m__E002.Clear();
		Vector3[] vertices = sharedMesh.vertices;
		int[] triangles = sharedMesh.triangles;
		for (int i = 0; i < triangles.Length; i += 3)
		{
			_E75D obj = new _E75D();
			Vector3 vector = base.transform.TransformPoint(vertices[triangles[i]]);
			Vector3 vector2 = base.transform.TransformPoint(vertices[triangles[i + 1]]);
			Vector3 vector3 = base.transform.TransformPoint(vertices[triangles[i + 2]]);
			int layerMask = 1 << LayerMask.NameToLayer(_E914._E000(4812));
			Vector3 vector4 = Vector3.up * _raycastOffset;
			if (!Physics.Raycast(vector + vector4, Vector3.down, out var hitInfo, _raycastDistance, layerMask) || !Physics.Raycast(vector2 + vector4, Vector3.down, out var hitInfo2, _raycastDistance, layerMask) || !Physics.Raycast(vector3 + vector4, Vector3.down, out var hitInfo3, _raycastDistance, layerMask))
			{
				continue;
			}
			if (this.m__E001 == null)
			{
				this.m__E000 = hitInfo.collider.gameObject.GetComponent<Terrain>();
				if (this.m__E000 != null)
				{
					this.m__E001 = this.m__E000.terrainData;
				}
			}
			if (!(this.m__E001 == null) && !(this.m__E000 == null))
			{
				obj.HitWorldPoints = new Vector3[3]
				{
					new Vector3(hitInfo.point.x, vector.y - _offsetFromMesh, hitInfo.point.z),
					new Vector3(hitInfo2.point.x, vector2.y - _offsetFromMesh, hitInfo2.point.z),
					new Vector3(hitInfo3.point.x, vector3.y - _offsetFromMesh, hitInfo3.point.z)
				};
				Color color = ((i != 0) ? Color.green : Color.red);
				Vector3 vector5 = new Vector3(0f, (float)i * 0f);
				Debug.DrawRay(obj.HitWorldPoints[0] + vector5, Vector3.up * 2f, color, 10f);
				Debug.DrawRay(obj.HitWorldPoints[1] + vector5, Vector3.up * 2f, color, 10f);
				Debug.DrawRay(obj.HitWorldPoints[2] + vector5, Vector3.up * 2f, color, 10f);
				obj._E000(this.m__E000.transform.position, this.m__E001.size, this.m__E001.heightmapResolution);
				this.m__E002.Add(obj);
			}
		}
		if (!(this.m__E001 == null) && !(this.m__E000 == null))
		{
			_E001(this.m__E002, this.m__E001, this.m__E000);
			this.m__E000.ApplyDelayedHeightmapModification();
			_E005();
		}
	}

	private void _E001(List<_E75D> _E000, TerrainData _E001, Terrain _E002)
	{
		foreach (_E75D item in _E000)
		{
			this._E002(item, _E001, _E002);
		}
	}

	private void _E002(_E75D _E000, TerrainData _E001, Terrain _E002)
	{
		Vector3 vector = _E000.HeightmapPointsVariants[0][0];
		Vector3 vector2 = _E000.HeightmapPointsVariants[0][1];
		Vector3 vector3 = _E000.HeightmapPointsVariants[0][2];
		_E003(_E001, vector, vector2, vector3);
		for (int i = 0; i < _E000.HeightmapPointsVariants.Count; i++)
		{
			vector = _E000.HeightmapPointsVariants[i][0];
			vector2 = _E000.HeightmapPointsVariants[i][1];
			vector3 = _E000.HeightmapPointsVariants[i][2];
			_E001.SetHeightsDelayLOD((int)vector.x, (int)vector.z, new float[1, 2] { { vector.y, vector.y } });
			_E001.SetHeightsDelayLOD((int)vector2.x, (int)vector2.z, new float[1, 2] { { vector2.y, vector2.y } });
			_E001.SetHeightsDelayLOD((int)vector3.x, (int)vector3.z, new float[1, 2] { { vector3.y, vector3.y } });
		}
	}

	private static void _E003(TerrainData _E000, Vector3 _E001, Vector3 _E002, Vector3 _E003)
	{
		_E000.SetHeightsDelayLOD((int)_E001.x, (int)_E001.z, new float[1, 2] { { _E001.y, _E001.y } });
		_E000.SetHeightsDelayLOD((int)_E002.x, (int)_E002.z, new float[1, 2] { { _E002.y, _E002.y } });
		_E000.SetHeightsDelayLOD((int)_E003.x, (int)_E003.z, new float[1, 2] { { _E003.y, _E003.y } });
		float num = _E003.z - _E001.z;
		for (int i = 0; (float)i < num; i++)
		{
			bool flag = (float)i > _E002.z - _E001.z || Math.Abs(_E002.z - _E001.z) < Mathf.Epsilon;
			int num2 = ((!flag) ? ((int)(_E002.z - _E001.z)) : ((int)(_E003.z - _E002.z)));
			float num3 = (float)i / num;
			float num4 = ((float)i - ((!flag) ? 0f : (_E002.z - _E001.z))) / (float)num2;
			Vector3 vector = _E001 + (_E003 - _E001) * num3;
			Vector3 vector2 = ((!flag) ? (_E001 + (_E002 - _E001) * num4) : (_E002 + (_E003 - _E002) * num4));
			if (vector.x > vector2.x)
			{
				Vector3 vector3 = vector;
				vector = vector2;
				vector2 = vector3;
			}
			float num5 = vector2.y - vector.y;
			float num6 = vector2.x - vector.x;
			for (int j = (int)vector.x; j <= (int)vector2.x; j++)
			{
				float num7 = vector.y + ((float)j - vector.x) * num5 / num6;
				_E000.SetHeightsDelayLOD(j, (int)_E001.z + i, new float[1, 2] { { num7, num7 } });
			}
		}
	}

	[_E83E]
	private void _E004()
	{
		_E000();
	}

	private void _E005()
	{
		if (this.m__E001 == null || this.m__E000 == null)
		{
			return;
		}
		float[,] heights = this.m__E001.GetHeights(0, 0, this.m__E001.heightmapResolution, this.m__E001.heightmapResolution);
		Color[] array = new Color[this.m__E001.heightmapResolution * this.m__E001.heightmapResolution];
		int num = 0;
		float num2 = 40f;
		for (int i = 0; i < this.m__E001.heightmapResolution; i++)
		{
			for (int j = 0; j < this.m__E001.heightmapResolution; j++)
			{
				ref Color reference = ref array[j + this.m__E001.heightmapResolution * i];
				reference = new Color(heights[i, j] * num2, heights[i, j] * num2, heights[i, j] * num2);
			}
		}
		if (Heightmap == null)
		{
			Heightmap = new Texture2D(this.m__E001.heightmapResolution, this.m__E001.heightmapResolution);
		}
		Heightmap.SetPixels(array);
		Heightmap.Apply();
	}
}
