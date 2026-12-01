using System;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class WireSplineGenerator : MonoBehaviour
{
	[Serializable]
	public class Wire
	{
		public Vector3[] Positins;

		public Vector3[] Normals;

		public int Parts;

		private Vector3[] _optimized;

		public void _E000(float _E000)
		{
			_optimized = WireSplineGenerator._E004(WireSplineGenerator._E002(this), _E000);
		}

		public int _E001(_E8D1 _E000)
		{
			int num = _optimized.Length - 1;
			return _E000.TrisA.Length * 6 * num;
		}

		public int _E002(_E8D1 _E000)
		{
			int num = _optimized.Length;
			return _E000.Vertices.Length * num;
		}

		public void _E003(_E8D1 _E000, ref int _E001, ref int _E002, int[] _E003, Vector3[] _E004, Vector2[] _E005, float _E006)
		{
			Vector3[] array = WireSplineGenerator._E004(WireSplineGenerator._E002(this), _E006);
			_E8D2[] array2 = this._E004(array);
			Wire._E005(_E000, array2, ref _E001, ref _E002, _E003, _E004, _E005);
		}

		public _E8D2[] _E004(Vector3[] _E000)
		{
			int num = _E000.Length;
			int num2 = num - 1;
			_E8D2[] array = new _E8D2[num];
			Vector3[] array2 = new Vector3[num];
			Vector3[] array3 = new Vector3[num];
			Vector3[] array4 = new Vector3[num];
			ref Vector3 reference = ref array2[0];
			reference = (_E000[1] - _E000[0]).normalized;
			ref Vector3 reference2 = ref array2[num2];
			reference2 = (_E000[num2] - _E000[num2 - 1]).normalized;
			for (int i = 1; i < num2; i++)
			{
				ref Vector3 reference3 = ref array2[i];
				reference3 = (_E000[i + 1] - _E000[i - 1]).normalized;
			}
			if (array2[0].y > 0.9f || array2[0].y < -0.9f)
			{
				ref Vector3 reference4 = ref array3[0];
				reference4 = new Vector3(1f, 0f, 0f);
			}
			else
			{
				ref Vector3 reference5 = ref array3[0];
				reference5 = new Vector3(0f, 1f, 0f);
			}
			ref Vector3 reference6 = ref array4[0];
			reference6 = Vector3.Cross(array2[0], array3[0]).normalized;
			ref Vector3 reference7 = ref array3[0];
			reference7 = Vector3.Cross(array2[0], array4[0]).normalized;
			for (int j = 1; j < num; j++)
			{
				ref Vector3 reference8 = ref array4[j];
				reference8 = Vector3.Cross(array2[j], -array3[j - 1]).normalized;
				ref Vector3 reference9 = ref array3[j];
				reference9 = Vector3.Cross(array2[j], array4[j]).normalized;
			}
			for (int k = 0; k < num; k++)
			{
				ref _E8D2 reference10 = ref array[k];
				reference10 = new _E8D2
				{
					Position = _E000[k],
					Right = array4[k],
					Upward = array3[k]
				};
			}
			return array;
		}

		public static void _E005(_E8D1 _E000, _E8D2[] _E001, ref int _E002, ref int _E003, int[] _E004, Vector3[] _E005, Vector2[] _E006)
		{
			int num = _E002;
			int num2 = _E003;
			for (int i = 0; i < _E001.Length; i++)
			{
				_E8D2 obj = _E001[i];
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
			_E002 = num;
			_E003 = num2;
		}
	}

	public class _E8D1
	{
		public Vector2[] Vertices;

		public float[] Uv;

		public int[] TrisA;

		public int[] TrisB;
	}

	public struct _E8D2
	{
		public Vector3 Position;

		public Vector3 Upward;

		public Vector3 Right;
	}

	public Wire[] Wires;

	public int ShapeDetails = 5;

	public float ShapeSize = 0.1f;

	public float Error = 0.05f;

	private MeshFilter m__E000;

	public Mesh Mesh;

	private static _E8D1 _E000(int _E000, float _E001)
	{
		_E8D1 obj = new _E8D1();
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
			_E8D1 obj = _E000(ShapeDetails, ShapeSize);
			int num = 0;
			int num2 = 0;
			Wire[] wires = Wires;
			foreach (Wire wire in wires)
			{
				wire._E000(Error);
				num += wire._E001(obj);
				num2 += wire._E002(obj);
			}
			int[] array = new int[num];
			Vector3[] array2 = new Vector3[num2];
			Vector2[] array3 = new Vector2[num2];
			int num3 = 0;
			int num4 = 0;
			Wire[] wires2 = Wires;
			foreach (Wire wire2 in wires2)
			{
				wire2._E003(obj, ref num4, ref num3, array, array2, array3, Error);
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
					uv = array3
				});
			}
			else
			{
				Mesh.Clear();
				Mesh.vertices = array2;
				Mesh.triangles = array;
				Mesh.uv = array3;
			}
			Mesh.RecalculateBounds();
			Mesh.RecalculateNormals();
		}
	}

	private static Vector3[] _E002(Wire _E000)
	{
		int num = _E000.Parts + 1;
		int num2 = num * (_E000.Positins.Length - 1);
		num2 -= _E000.Positins.Length - 2;
		Vector3[] array = new Vector3[num2];
		float num3 = 1f / (float)_E000.Parts;
		Vector3[] positins = _E000.Positins;
		Vector3[] normals = _E000.Normals;
		int i = 1;
		int num4 = 0;
		for (; i < positins.Length; i++)
		{
			Vector3 vector = positins[i - 1];
			Vector3 vector2 = positins[i];
			Vector3 vector3 = normals[i - 1];
			Vector3 vector4 = normals[i];
			float num5 = 0f;
			int num6 = 0;
			while (num6 < num)
			{
				ref Vector3 reference = ref array[num4];
				reference = _E006(num5, vector, vector3, vector4, vector2);
				num5 += num3;
				num6++;
				num4++;
			}
			num4--;
		}
		return array;
	}

	public static Vector3[] _E003(Vector3 _E000, Vector3 _E001, Vector3 _E002, Vector3 _E003, int _E004)
	{
		int num = _E004 + 1;
		float num2 = 1f / (float)_E004;
		Vector3[] array = new Vector3[num];
		float num3 = 0f;
		for (int i = 0; i < num; i++)
		{
			ref Vector3 reference = ref array[i];
			reference = _E006(num3, _E000, _E002, _E003, _E001);
			num3 += num2;
		}
		return array;
	}

	private static Vector3[] _E004(Vector3[] _E000, float _E001)
	{
		LinkedList<Vector3> linkedList = new LinkedList<Vector3>(_E000);
		int num = int.MaxValue;
		while (linkedList.Count < num)
		{
			num = linkedList.Count;
			_E005(linkedList, _E001);
			_E001 *= 0.5f;
		}
		_E000 = new Vector3[linkedList.Count];
		linkedList.CopyTo(_E000, 0);
		return _E000;
	}

	private static void _E005(LinkedList<Vector3> _E000, float _E001)
	{
		LinkedListNode<Vector3> linkedListNode = _E000.First;
		while (linkedListNode.Next != null && linkedListNode.Next.Next != null)
		{
			Vector3 value = linkedListNode.Value;
			Vector3 value2 = linkedListNode.Next.Next.Value;
			Vector3 value3 = linkedListNode.Next.Value;
			Vector3 onNormal = value2 - value;
			Vector3 vector = value3 - value;
			Vector3 vector2 = Vector3.Project(vector, onNormal);
			float num = (vector - vector2).magnitude / onNormal.magnitude;
			if (num < _E001)
			{
				_E000.Remove(linkedListNode.Next);
			}
			linkedListNode = linkedListNode.Next;
		}
	}

	public static Vector3 _E006(float _E000, Vector3 _E001, Vector3 _E002, Vector3 _E003, Vector3 _E004)
	{
		return _E007(_E000, _E001, _E002, _E003, _E004);
	}

	private static Vector3 _E007(float _E000, Vector3 _E001, Vector3 _E002, Vector3 _E003, Vector3 _E004)
	{
		float num = _E000 * _E000;
		float num2 = num * _E000;
		float num3 = 3f * num;
		float num4 = 2f * num2;
		return (num4 - num3 + 1f) * _E001 + (num2 - 2f * num + _E000) * _E002 + (num3 - num4) * _E004 + (num2 - num) * _E003;
	}

	private static Vector3 _E008(float _E000, Vector3 _E001, Vector3 _E002, Vector3 _E003, Vector3 _E004)
	{
		float num = 1f - _E000;
		float num2 = num * num;
		float num3 = num2 * num;
		float num4 = _E000 * _E000;
		float num5 = num4 * _E000;
		return num3 * _E001 + num2 * _E000 * _E002 + num * num4 * _E003 + num5 * _E004;
	}
}
