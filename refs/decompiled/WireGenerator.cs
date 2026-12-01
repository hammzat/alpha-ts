using System;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class WireGenerator : MonoBehaviour
{
	[Serializable]
	public class Wire
	{
		public Vector3 A;

		public Vector3 B;

		public float Gravity;

		public int Parts;

		public int _E000(_E8CF _E000)
		{
			return _E000.TrisA.Length * 6 * Parts;
		}

		public int _E001(_E8CF _E000)
		{
			return _E000.Vertices.Length * (Parts + 1);
		}

		public void _E002(_E8CF _E000, int _E001, int _E002, int[] _E003, Vector3[] _E004, Vector2[] _E005, Vector2[] _E006)
		{
			Wire._E006(_E000, this._E005(), _E001, _E002, _E003, _E004, _E005);
			this._E004(_E001, _E000.Vertices.Length, _E006);
		}

		public Vector3[] _E003()
		{
			int parts = Parts;
			int num = parts + 1;
			Vector3[] array = new Vector3[num];
			Vector3 a = A;
			Vector3 b = B;
			Vector3 vector = b - a;
			float num2 = 1f / (float)parts;
			Vector3 vector2 = vector * num2;
			Vector3 vector3 = a;
			for (int i = 0; i < num; i++)
			{
				array[i] = vector3;
				vector3 += vector2;
			}
			float num3 = 0f;
			for (int j = 0; j < num; j++)
			{
				float num4 = Mathf.Abs(0.5f - num3) * 2f;
				array[j].y -= (1f - num4 * num4) * Gravity;
				num3 += num2;
			}
			return array;
		}

		public void _E004(int _E000, int _E001, Vector2[] _E002)
		{
			int parts = Parts;
			int num = parts + 1;
			float num2 = 1f / (float)parts;
			float y = 1f / Gravity;
			float num3 = 0f;
			int num4 = 0;
			while (num4 < num * _E001)
			{
				float num5 = Mathf.Abs(0.5f - num3) * 2f;
				Vector2 vector = new Vector2((1f - num5 * num5) * Gravity, y);
				for (int i = 0; i < _E001; i++)
				{
					int num6 = _E000 + num4++;
					_E002[num6] = vector;
				}
				num3 += num2;
			}
		}

		public _E8D0[] _E005()
		{
			int parts = Parts;
			int num = parts + 1;
			_E8D0[] array = new _E8D0[num];
			Vector3[] array2 = new Vector3[num];
			Vector3[] array3 = new Vector3[num];
			Vector3[] array4 = new Vector3[num];
			Vector3 a = A;
			Vector3 b = B;
			Vector3 vector = b - a;
			float num2 = 1f / (float)parts;
			Vector3 vector2 = vector * num2;
			Vector3 normalized = new Vector3(vector.z, 0f, 0f - vector.x).normalized;
			Vector3 vector3 = a;
			for (int i = 0; i < num; i++)
			{
				array2[i] = vector3;
				vector3 += vector2;
			}
			float num3 = 0f;
			for (int j = 0; j < num; j++)
			{
				float num4 = Mathf.Abs(0.5f - num3) * 2f;
				array2[j].y -= (1f - num4 * num4) * Gravity;
				num3 += num2;
			}
			ref Vector3 reference = ref array3[0];
			reference = (array2[1] - array2[0]).normalized;
			ref Vector3 reference2 = ref array3[parts];
			reference2 = (array2[parts] - array2[parts - 1]).normalized;
			for (int k = 1; k < parts; k++)
			{
				ref Vector3 reference3 = ref array3[k];
				reference3 = (array2[k + 1] - array2[k - 1]).normalized;
			}
			for (int l = 0; l < num; l++)
			{
				ref Vector3 reference4 = ref array4[l];
				reference4 = Vector3.Cross(array3[l], normalized).normalized;
			}
			for (int m = 0; m < num; m++)
			{
				ref _E8D0 reference5 = ref array[m];
				reference5 = new _E8D0
				{
					Position = array2[m],
					Right = normalized,
					Upward = array4[m]
				};
			}
			return array;
		}

		public static void _E006(_E8CF _E000, _E8D0[] _E001, int _E002, int _E003, int[] _E004, Vector3[] _E005, Vector2[] _E006)
		{
			int num = _E002;
			int num2 = _E003;
			for (int i = 0; i < _E001.Length; i++)
			{
				_E8D0 obj = _E001[i];
				for (int j = 0; j < _E000.Vertices.Length; j++)
				{
					ref Vector3 reference = ref _E005[num + j];
					reference = obj.Position + _E000.Vertices[j].x * obj.Right + _E000.Vertices[j].y * obj.Upward;
				}
				if (_E000.Uv != null)
				{
					for (int k = 0; k < _E000.Vertices.Length; k++)
					{
						ref Vector2 reference2 = ref _E006[num + k];
						reference2 = new Vector2(_E000.Uv[k], 0f);
					}
				}
				if (i != 0)
				{
					for (int l = 0; l < _E000.TrisA.Length; l++)
					{
						int num3 = num + _E000.TrisA[l];
						int num4 = num3 - _E000.Vertices.Length;
						int num5 = num + _E000.TrisB[l];
						int num6 = num5 - _E000.Vertices.Length;
						int num7 = num2 + l * 6;
						_E004[num7] = num3;
						_E004[num7 + 1] = num4;
						_E004[num7 + 2] = num6;
						_E004[num7 + 3] = num6;
						_E004[num7 + 4] = num5;
						_E004[num7 + 5] = num3;
					}
					num2 += _E000.TrisA.Length * 6;
				}
				num += _E000.Vertices.Length;
			}
		}
	}

	public class _E8CF
	{
		public Vector2[] Vertices;

		public float[] Uv;

		public int[] TrisA;

		public int[] TrisB;
	}

	public struct _E8D0
	{
		public Vector3 Position;

		public Vector3 Upward;

		public Vector3 Right;
	}

	public Wire[] Wires;

	public int ShapeDetails = 5;

	public float ShapeSize = 0.1f;

	private MeshFilter m__E000;

	public Mesh Mesh;

	private static _E8CF _E000(int _E000, float _E001)
	{
		_E8CF obj = new _E8CF();
		if (_E000 > 2)
		{
			obj.Vertices = new Vector2[_E000];
			float num = (float)Math.PI * 2f / (float)_E000;
			float num2 = 0f;
			for (int i = 0; i < _E000; i++)
			{
				ref Vector2 reference = ref obj.Vertices[i];
				reference = new Vector2(Mathf.Sin(num2), Mathf.Cos(num2)) * _E001;
				num2 += num;
			}
			obj.TrisA = new int[_E000];
			obj.TrisB = new int[_E000];
			for (int j = 0; j < _E000; j++)
			{
				obj.TrisA[j] = j;
				obj.TrisB[j] = ((j <= 0) ? (_E000 - 1) : (j - 1));
			}
		}
		else if (_E000 == 2)
		{
			obj.Vertices = new Vector2[4]
			{
				new Vector2(0f, _E001),
				new Vector2(0f, 0f - _E001),
				new Vector2(_E001, 0f),
				new Vector2(0f - _E001, 0f)
			};
			obj.Uv = new float[4] { 0f, 1f, 0f, 1f };
			obj.TrisA = new int[2] { 0, 2 };
			obj.TrisB = new int[2] { 1, 3 };
		}
		else if (_E000 == 1)
		{
			obj.Vertices = new Vector2[2]
			{
				new Vector2(0f, _E001),
				new Vector2(0f, 0f - _E001)
			};
			obj.Uv = new float[2] { 0f, 1f };
			obj.TrisA = new int[1];
			obj.TrisB = new int[1] { 1 };
		}
		else if (_E000 < 1)
		{
			obj.Vertices = new Vector2[2]
			{
				new Vector2(_E001, 0f),
				new Vector2(0f - _E001, 0f)
			};
			obj.Uv = new float[2] { 0f, 1f };
			obj.TrisA = new int[1];
			obj.TrisB = new int[1] { 1 };
		}
		return obj;
	}

	public void _E001()
	{
		if (Wires != null && Wires.Length != 0)
		{
			_E8CF obj = _E000(ShapeDetails, ShapeSize);
			int num = 0;
			int num2 = 0;
			Wire[] wires = Wires;
			foreach (Wire wire in wires)
			{
				num += wire._E000(obj);
				num2 += wire._E001(obj);
			}
			int[] array = new int[num];
			Vector3[] array2 = new Vector3[num2];
			Vector2[] array3 = new Vector2[num2];
			Vector2[] array4 = new Vector2[num2];
			int num3 = 0;
			int num4 = 0;
			Wire[] wires2 = Wires;
			foreach (Wire wire2 in wires2)
			{
				wire2._E002(obj, num4, num3, array, array2, array3, array4);
				num3 += wire2._E000(obj);
				num4 += wire2._E001(obj);
			}
			if (this.m__E000 == null)
			{
				this.m__E000 = GetComponent<MeshFilter>() ?? base.gameObject.AddComponent<MeshFilter>();
			}
			if (Mesh == null)
			{
				this.m__E000.mesh = (Mesh = new Mesh
				{
					vertices = array2,
					triangles = array,
					uv = array3,
					uv2 = array4
				});
			}
			else
			{
				Mesh.Clear();
				Mesh.vertices = array2;
				Mesh.triangles = array;
				Mesh.uv = array3;
				Mesh.uv2 = array4;
			}
			Mesh.RecalculateBounds();
			Mesh.RecalculateNormals();
		}
	}
}
