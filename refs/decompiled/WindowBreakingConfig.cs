using System;
using System.Collections.Generic;
using UnityEngine;

public class WindowBreakingConfig : ScriptableObject
{
	[Serializable]
	public class Polygon
	{
		public Vector2[] Points;

		public float[] Distances;

		public float[] RandomRanges;

		public float Mass;

		public bool Intersects;

		public Polygon(Vector2[] _E000, float _E001)
		{
			Points = _E000;
			Mass = _E001;
		}

		public Polygon _E000(Vector4 _E000)
		{
			Vector2[] array = _E00B(Points, _E000, out var flag);
			Polygon polygon = new Polygon(array, Mass);
			polygon.Intersects = !flag;
			return polygon;
		}

		public Polygon _E001(Vector4 _E000, Vector2 _E001)
		{
			Vector2[] array = _E00A(Points, _E001);
			array = _E00B(array, _E000, out var flag);
			Polygon polygon = new Polygon(array, Mass);
			polygon.Intersects = !flag;
			return polygon;
		}

		public void _E002(Color _E000)
		{
			if (Points != null && Points.Length >= 3)
			{
				Vector2 vector = Points[Points.Length - 1];
				for (int i = 0; i < Points.Length; i++)
				{
					Debug.DrawLine(vector, Points[i], _E000);
					vector = Points[i];
				}
			}
		}
	}

	[Serializable]
	public class Crack
	{
		public Polygon[] Polygons;

		public bool GetFromSelectedMeshes;

		public float Scale = 1f;
	}

	public class _E89B
	{
		public int[] Triangles;

		public Vector3[] Vertices;

		public Vector3[] Normals;

		public Vector2[] Uv;

		public Mesh _E000(Vector2 _E000)
		{
			Vector3[] array = new Vector3[Vertices.Length];
			for (int i = 0; i < array.Length; i++)
			{
				Vector3 vector = Vertices[i];
				ref Vector3 reference = ref array[i];
				reference = new Vector3(vector.x - _E000.x, vector.y - _E000.y, vector.z);
			}
			Mesh mesh = new Mesh();
			mesh.vertices = array;
			mesh.triangles = Triangles;
			mesh.normals = Normals;
			mesh.uv = Uv;
			return mesh;
		}
	}

	private const int m__E000 = 128;

	private static readonly List<Vector2> m__E001;

	private static readonly List<Vector2> m__E002;

	public Crack[] Cracks;

	private static Vector2[] m__E003;

	private static int m__E004;

	static WindowBreakingConfig()
	{
		WindowBreakingConfig.m__E001 = new List<Vector2>(512);
		WindowBreakingConfig.m__E002 = new List<Vector2>(512);
	}

	private void OnValidate()
	{
	}

	public static Mesh _E000(Vector2[] _E000, Vector2 _E001, float _E002)
	{
		if (_E000 == null || _E000.Length < 3)
		{
			return null;
		}
		int num = _E000.Length - 2;
		int num2 = _E000.Length << 1;
		int num3 = num2 + (num << 1);
		int[] array = new int[num3 * 3];
		Vector3[] array2 = new Vector3[num2];
		Vector3[] array3 = new Vector3[array2.Length];
		int num4 = num * 3;
		int num5 = _E000.Length;
		int i = 2;
		int num6 = 0;
		for (; i < num5; i++)
		{
			int num7 = num6++;
			int num8 = num6++;
			int num9 = num6++;
			array[num7] = 0;
			array[num9] = i - 1;
			array[num8] = i;
			array[num7 + num4] = num5;
			array[num8 + num4] = i - 1 + num5;
			array[num9 + num4] = i + num5;
		}
		int num10 = num5 - 1;
		int j = 0;
		int num11 = num4 << 1;
		for (; j < num5; j++)
		{
			int num12 = j;
			int num13 = j + 1;
			int num14 = j + num5;
			int num15 = num14 + 1;
			if (j == num10)
			{
				num13 -= num5;
				num15 -= num5;
			}
			array[num11++] = num12;
			array[num11++] = num13;
			array[num11++] = num15;
			array[num11++] = num15;
			array[num11++] = num14;
			array[num11++] = num12;
		}
		for (int k = 0; k < num5; k++)
		{
			Vector2 vector = _E000[k] - _E001;
			ref Vector3 reference = ref array2[k];
			reference = new Vector3(vector.x, vector.y, _E002);
			ref Vector3 reference2 = ref array2[k + num5];
			reference2 = new Vector3(vector.x, vector.y, 0f - _E002);
			ref Vector3 reference3 = ref array3[k];
			reference3 = new Vector3(0f, 0f, 1f);
			ref Vector3 reference4 = ref array3[k + num5];
			reference4 = new Vector3(0f, 0f, -1f);
		}
		Mesh mesh = new Mesh();
		mesh.vertices = array2;
		mesh.triangles = array;
		mesh.normals = array3;
		return mesh;
	}

	public static Mesh _E001(Vector2[] _E000, Vector2 _E001, bool _E002, Vector2 _E003, Vector2 _E004, Vector2 _E005)
	{
		if (_E000 == null || _E000.Length < 3)
		{
			return null;
		}
		int num = _E000.Length - 2;
		int num2 = _E000.Length << 1;
		int num3 = num2 + (num << 1);
		int[] array = new int[num3 * 3];
		Vector3[] array2 = new Vector3[num2];
		Vector3[] array3 = new Vector3[array2.Length];
		Vector2[] array4 = new Vector2[array2.Length];
		int num4 = num * 3;
		int num5 = _E000.Length;
		int i = 2;
		int num6 = 0;
		for (; i < num5; i++)
		{
			int num7 = num6++;
			int num8 = num6++;
			int num9 = num6++;
			array[num7] = 0;
			array[num9] = i - 1;
			array[num8] = i;
			array[num7 + num4] = num5;
			array[num8 + num4] = i - 1 + num5;
			array[num9 + num4] = i + num5;
		}
		int num10 = num5 - 1;
		int j = 0;
		int num11 = num4 << 1;
		for (; j < num5; j++)
		{
			int num12 = j;
			int num13 = j + 1;
			int num14 = j + num5;
			int num15 = num14 + 1;
			if (j == num10)
			{
				num13 -= num5;
				num15 -= num5;
			}
			array[num11++] = num12;
			array[num11++] = num13;
			array[num11++] = num15;
			array[num11++] = num15;
			array[num11++] = num14;
			array[num11++] = num12;
		}
		for (int k = 0; k < num5; k++)
		{
			int num16 = k + num5;
			Vector2 vector = _E000[k] - _E001;
			ref Vector3 reference = ref array2[k];
			reference = new Vector3(vector.x, vector.y, _E005.x);
			ref Vector3 reference2 = ref array2[num16];
			reference2 = new Vector3(vector.x, vector.y, _E005.y);
			ref Vector3 reference3 = ref array3[k];
			reference3 = new Vector3(0f, 0f, 1f);
			ref Vector3 reference4 = ref array3[num16];
			reference4 = new Vector3(0f, 0f, -1f);
			vector = _E000[k];
			ref Vector2 reference5 = ref array4[k];
			reference5 = Vector2.Scale(vector, _E003) + _E004;
			ref Vector2 reference6 = ref array4[num16];
			reference6 = array4[k];
		}
		Mesh mesh = new Mesh();
		mesh.vertices = array2;
		mesh.triangles = array;
		mesh.normals = array3;
		mesh.uv = array4;
		return mesh;
	}

	public static _E89B _E002(Vector2[] _E000, bool _E001, Vector2 _E002, Vector2 _E003, Vector2 _E004, float _E005)
	{
		if (_E000 == null || _E000.Length < 3)
		{
			return null;
		}
		if (WindowBreakingConfig.m__E003 == null)
		{
			WindowBreakingConfig.m__E003 = _E013(128);
		}
		int num = _E000.Length - 2;
		int num2 = _E000.Length << 1;
		int num3 = num2 + (num << 1);
		int[] array = new int[num3 * 3];
		Vector3[] array2 = new Vector3[num2];
		Vector3[] array3 = new Vector3[array2.Length];
		Vector2[] array4 = new Vector2[array2.Length];
		int num4 = num * 3;
		int num5 = _E000.Length;
		int i = 2;
		int num6 = 0;
		for (; i < num5; i++)
		{
			int num7 = num6++;
			int num8 = num6++;
			int num9 = num6++;
			array[num7] = 0;
			array[num9] = i - 1;
			array[num8] = i;
			array[num7 + num4] = num5;
			array[num8 + num4] = i - 1 + num5;
			array[num9 + num4] = i + num5;
		}
		int num10 = num5 - 1;
		int j = 0;
		int num11 = num4 << 1;
		for (; j < num5; j++)
		{
			int num12 = j;
			int num13 = j + 1;
			int num14 = j + num5;
			int num15 = num14 + 1;
			if (j == num10)
			{
				num13 -= num5;
				num15 -= num5;
			}
			array[num11++] = num12;
			array[num11++] = num13;
			array[num11++] = num15;
			array[num11++] = num15;
			array[num11++] = num14;
			array[num11++] = num12;
		}
		for (int k = 0; k < num5; k++)
		{
			int num16 = k + num5;
			Vector2 a = _E000[k];
			float num17 = Math.Max(0f, _E005 - Math.Abs(a.x) * _E005);
			float num18 = Math.Max(0f, _E005 - Math.Abs(a.y) * _E005);
			Vector2 vector = WindowBreakingConfig.m__E003[WindowBreakingConfig.m__E004++ % 128];
			ref Vector3 reference = ref array2[k];
			reference = new Vector3(a.x, a.y, _E004.x);
			ref Vector3 reference2 = ref array2[num16];
			reference2 = new Vector3(a.x + vector.x * num17, a.y + vector.y * num18, _E004.y);
			ref Vector3 reference3 = ref array3[k];
			reference3 = new Vector3(0f, 0f, -1f);
			ref Vector3 reference4 = ref array3[num16];
			reference4 = new Vector3(0f, 0f, 1f);
			ref Vector2 reference5 = ref array4[k];
			reference5 = Vector2.Scale(a, _E002) + _E003;
			ref Vector2 reference6 = ref array4[num16];
			reference6 = array4[k];
		}
		_E89B obj = new _E89B();
		obj.Vertices = array2;
		obj.Triangles = array;
		obj.Normals = array3;
		obj.Uv = array4;
		return obj;
	}

	public static Mesh _E003(_E89B[] _E000)
	{
		int num = 0;
		int num2 = 0;
		foreach (_E89B obj in _E000)
		{
			num += obj.Vertices.Length;
			num2 += obj.Triangles.Length;
		}
		int[] array = new int[num2];
		Vector3[] array2 = new Vector3[num];
		Vector3[] array3 = new Vector3[num];
		Vector2[] array4 = new Vector2[num];
		int num3 = 0;
		int num4 = 0;
		foreach (_E89B obj2 in _E000)
		{
			obj2.Vertices.CopyTo(array2, num3);
			obj2.Normals.CopyTo(array3, num3);
			obj2.Uv.CopyTo(array4, num3);
			for (int k = 0; k < obj2.Triangles.Length; k++)
			{
				array[num4++] = obj2.Triangles[k] + num3;
			}
			num3 += obj2.Vertices.Length;
		}
		Mesh mesh = new Mesh();
		mesh.vertices = array2;
		mesh.triangles = array;
		mesh.normals = array3;
		mesh.uv = array4;
		return mesh;
	}

	public static Polygon _E004(Mesh _E000, float _E001)
	{
		Vector3[] vertices = _E000.vertices;
		int[] triangles = _E000.triangles;
		_E010(vertices, out var index, out var index2);
		for (int i = 0; i < vertices.Length; i++)
		{
			vertices[i] *= _E001;
		}
		HashSet<int>[] array = new HashSet<int>[vertices.Length];
		for (int j = 0; j < array.Length; j++)
		{
			array[j] = new HashSet<int>();
		}
		int num = triangles.Length / 3;
		int k = 0;
		int num2 = 0;
		for (; k < num; k++)
		{
			int num3 = triangles[num2++];
			int num4 = triangles[num2++];
			int num5 = triangles[num2++];
			if (!array[num3].Add(num4))
			{
				array[num3].Remove(num4);
			}
			if (!array[num3].Add(num5))
			{
				array[num3].Remove(num5);
			}
			if (!array[num4].Add(num3))
			{
				array[num4].Remove(num3);
			}
			if (!array[num4].Add(num5))
			{
				array[num4].Remove(num5);
			}
			if (!array[num5].Add(num3))
			{
				array[num5].Remove(num3);
			}
			if (!array[num5].Add(num4))
			{
				array[num5].Remove(num4);
			}
		}
		Vector2 vector = Vector3.zero;
		Vector3[] array2 = vertices;
		for (int l = 0; l < array2.Length; l++)
		{
			Vector3 vector2 = array2[l];
			vector += new Vector2(vector2[index], vector2[index2]);
		}
		vector /= (float)vertices.Length;
		int[] array3 = new int[vertices.Length];
		array3[0] = 0;
		int[] array4 = new int[2];
		array[0].CopyTo(array4);
		array3[1] = array4[0];
		Vector2 vector3 = new Vector2(vertices[0][index], vertices[0][index2]);
		Vector2 vector4 = new Vector2(vertices[array4[0]][index], vertices[array4[0]][index2]);
		Vector2 vector5 = vector4 - vector3;
		vector5 = new Vector2(vector5.y, 0f - vector5.x);
		Vector2 rhs = vector - vector3;
		if (Vector2.Dot(vector5, rhs) < 0f)
		{
			array3[1] = array4[0];
		}
		else
		{
			array3[1] = array4[1];
		}
		for (int m = 2; m < array3.Length; m++)
		{
			int num6 = array3[m - 1];
			int num7 = array3[m - 2];
			int[] array5 = new int[2];
			array[num6].CopyTo(array5);
			if (array5[0] == num7)
			{
				array3[m] = array5[1];
			}
			else if (array5[1] == num7)
			{
				array3[m] = array5[0];
			}
			else
			{
				Debug.Log(_E914._E000(38530));
			}
		}
		Vector2[] array6 = new Vector2[vertices.Length];
		for (int n = 0; n < array6.Length; n++)
		{
			Vector3 vector6 = vertices[array3[n]];
			ref Vector2 reference = ref array6[n];
			reference = new Vector2(vector6[index], vector6[index2]);
		}
		return new Polygon(array6, _E00F(array6));
	}

	private static int _E005(ref Vector2 _E000, ref Vector2 _E001, Vector4 _E002)
	{
		Vector2 vector = _E001 - _E000;
		bool flag = true;
		if (_E000.x < _E002.x)
		{
			if (_E001.x < _E002.x)
			{
				return -1;
			}
			_E000 = new Vector2(_E002.x, _E000.y + vector.y * (_E002.x - _E000.x) / vector.x);
			flag = false;
		}
		if (_E000.x > _E002.z)
		{
			if (_E001.x > _E002.z)
			{
				return -1;
			}
			_E000 = new Vector2(_E002.z, _E000.y + vector.y * (_E002.z - _E000.x) / vector.x);
			flag = false;
		}
		if (_E000.y < _E002.y)
		{
			if (_E001.y < _E002.y)
			{
				return -1;
			}
			_E000 = new Vector2(_E000.x + vector.x * (_E002.y - _E000.y) / vector.y, _E002.y);
			flag = false;
		}
		if (_E000.y > _E002.w)
		{
			if (_E001.y > _E002.w)
			{
				return -1;
			}
			_E000 = new Vector2(_E000.x + vector.x * (_E002.w - _E000.y) / vector.y, _E002.w);
			flag = false;
		}
		if (_E001.x < _E002.x)
		{
			_E001 = new Vector2(_E002.x, _E001.y + vector.y * (_E002.x - _E001.x) / vector.x);
			flag = false;
		}
		if (_E001.x > _E002.z)
		{
			_E001 = new Vector2(_E002.z, _E001.y + vector.y * (_E002.z - _E001.x) / vector.x);
			flag = false;
		}
		if (_E001.y < _E002.y)
		{
			_E001 = new Vector2(_E001.x + vector.x * (_E002.y - _E001.y) / vector.y, _E002.y);
			flag = false;
		}
		if (_E001.y > _E002.w)
		{
			_E001 = new Vector2(_E001.x + vector.x * (_E002.w - _E001.y) / vector.y, _E002.w);
			flag = false;
		}
		return flag ? 1 : 0;
	}

	private static int _E006(ref Vector2 _E000, ref Vector2 _E001, bool _E002, bool _E003, float _E004)
	{
		Vector2 vector = _E001 - _E000;
		int index = ((!_E002) ? 1 : 0);
		int index2 = (_E002 ? 1 : 0);
		bool flag = ((!_E003) ? (_E000[index] > _E004) : (_E000[index] < _E004));
		bool flag2 = ((!_E003) ? (_E001[index] > _E004) : (_E001[index] < _E004));
		if (flag)
		{
			if (flag2)
			{
				return -1;
			}
			_E000[index2] += vector[index2] * (_E004 - _E000[index]) / vector[index];
			_E000[index] = _E004;
			return 0;
		}
		if (flag2)
		{
			_E001[index2] += vector[index2] * (_E004 - _E001[index]) / vector[index];
			_E001[index] = _E004;
			return 0;
		}
		return 1;
	}

	private static Vector2 _E007(Vector2 _E000, Vector2 _E001, bool _E002, float _E003)
	{
		Vector2 vector = _E001 - _E000;
		if (_E002)
		{
			_E001.y += vector.y * (_E003 - _E001.x) / vector.x;
			_E001.x = _E003;
		}
		else
		{
			_E001.x += vector.x * (_E003 - _E001.y) / vector.y;
			_E001.y = _E003;
		}
		return _E001;
	}

	private static void _E008(List<Vector2> _E000, IList<Vector2> _E001, bool _E002, bool _E003, float _E004)
	{
		int count = _E001.Count;
		Vector2 vector = _E001[count - 1];
		int index = ((!_E002) ? 1 : 0);
		bool flag = _E003 == vector[index] < _E004;
		for (int i = 0; i < count; i++)
		{
			Vector2 vector2 = _E001[i];
			bool flag2 = _E003 == vector2[index] < _E004;
			if (flag == flag2)
			{
				if (!flag2)
				{
					_E000.Add(vector2);
				}
			}
			else if (flag2)
			{
				_E000.Add(_E007(vector, vector2, _E002, _E004));
			}
			else
			{
				_E000.Add(_E007(vector2, vector, _E002, _E004));
				_E000.Add(vector2);
			}
			vector = vector2;
			flag = flag2;
		}
	}

	public static Vector2 _E009(float _E000)
	{
		float f = _E000 * ((float)Math.PI * 2f);
		float y = Mathf.Sin(f);
		float x = Mathf.Cos(f);
		return new Vector2(x, y);
	}

	private static Vector2[] _E00A(Vector2[] _E000, Vector2 _E001)
	{
		Vector2[] array = new Vector2[_E000.Length];
		float x = _E001.x;
		float y = _E001.y;
		float num = 0f - y;
		for (int i = 0; i < _E000.Length; i++)
		{
			float x2 = _E000[i].x;
			float y2 = _E000[i].y;
			array[i].x = x2 * x + y2 * num;
			array[i].y = x2 * y + y2 * x;
		}
		return array;
	}

	private static Vector2[] _E00B(Vector2[] _E000, Vector4 _E001, out bool _E002)
	{
		IList<Vector2> list = _E000;
		_E002 = true;
		bool flag = true;
		switch (_E00D(list, _E001: true, _E002: true, _E001.x))
		{
		case 0:
		{
			List<Vector2> list2 = WindowBreakingConfig.m__E001;
			list2.Clear();
			_E008(list2, list, _E002: true, _E003: true, _E001.x);
			list = list2;
			flag = false;
			_E002 = false;
			break;
		}
		case -1:
			return null;
		}
		switch (_E00D(list, _E001: true, _E002: false, _E001.z))
		{
		case 0:
		{
			List<Vector2> list3 = ((!flag) ? WindowBreakingConfig.m__E002 : WindowBreakingConfig.m__E001);
			list3.Clear();
			_E008(list3, list, _E002: true, _E003: false, _E001.z);
			list = list3;
			flag = !flag;
			_E002 = false;
			break;
		}
		case -1:
			return null;
		}
		switch (_E00D(list, _E001: false, _E002: true, _E001.y))
		{
		case 0:
		{
			List<Vector2> list4 = ((!flag) ? WindowBreakingConfig.m__E002 : WindowBreakingConfig.m__E001);
			list4.Clear();
			_E008(list4, list, _E002: false, _E003: true, _E001.y);
			list = list4;
			flag = !flag;
			_E002 = false;
			break;
		}
		case -1:
			return null;
		}
		switch (_E00D(list, _E001: false, _E002: false, _E001.w))
		{
		case 0:
		{
			List<Vector2> list5 = ((!flag) ? WindowBreakingConfig.m__E002 : WindowBreakingConfig.m__E001);
			list5.Clear();
			_E008(list5, list, _E002: false, _E003: false, _E001.w);
			list = list5;
			_E002 = false;
			break;
		}
		case -1:
			return null;
		}
		if (!_E002)
		{
			_E000 = new Vector2[list.Count];
			list.CopyTo(_E000, 0);
		}
		return _E000;
	}

	private static int _E00C(Vector2[] _E000, Vector4 _E001)
	{
		bool flag = false;
		bool flag2 = false;
		for (int i = 0; i < _E000.Length; i++)
		{
			Vector2 vector = _E000[i];
			if (vector.x < _E001.x)
			{
				flag = true;
			}
			else if (vector.x > _E001.z)
			{
				flag = true;
			}
			else if (vector.y < _E001.y)
			{
				flag = true;
			}
			else if (vector.y > _E001.w)
			{
				flag = true;
			}
			else
			{
				flag2 = true;
			}
		}
		return (!flag) ? 1 : ((!flag2) ? (-1) : 0);
	}

	private static int _E00D(IList<Vector2> _E000, bool _E001, bool _E002, float _E003)
	{
		bool flag = false;
		bool flag2 = false;
		if (_E001)
		{
			for (int i = 0; i < _E000.Count; i++)
			{
				if (_E000[i].x < _E003)
				{
					flag = true;
				}
				else
				{
					flag2 = true;
				}
			}
		}
		else
		{
			for (int j = 0; j < _E000.Count; j++)
			{
				if (_E000[j].y < _E003)
				{
					flag = true;
				}
				else
				{
					flag2 = true;
				}
			}
		}
		if (_E002)
		{
			bool flag3 = flag2;
			flag2 = flag;
			flag = flag3;
		}
		return (!flag2) ? 1 : ((!flag) ? (-1) : 0);
	}

	private static int[] _E00E(Vector2[] _E000)
	{
		int num = _E000.Length - 2;
		int[] array = new int[num + (num << 1)];
		int i = 2;
		int num2 = 0;
		for (; i < _E000.Length; i++)
		{
			array[num2++] = 0;
			array[num2++] = i - 1;
			array[num2++] = i;
		}
		return array;
	}

	private static float _E00F(Vector2[] _E000)
	{
		float num = 0f;
		for (int i = 0; i < _E000.Length; i++)
		{
			Vector2 vector = _E000[i];
			Vector2 vector2 = _E000[(i + 1) % _E000.Length];
			float num2 = vector2.x - vector.x;
			float num3 = (vector2.y + vector.y) * 0.5f;
			num += num2 * num3;
		}
		return num;
	}

	private static void _E010(Vector3[] _E000, out int _E001, out int _E002)
	{
		Vector3 vector = _E000[0];
		Vector3 vector2 = _E000[0];
		foreach (Vector3 rhs in _E000)
		{
			vector = Vector3.Min(vector, rhs);
			vector2 = Vector3.Max(vector2, rhs);
		}
		Vector3 vector3 = vector2 - vector;
		_E011(vector3, out _E001, out _E002);
	}

	public static void _E011(Vector3 _E000, out int _E001, out int _E002)
	{
		int num = 0;
		_E012(_E000, out _E001, out _E002, out num);
	}

	public static void _E012(Vector3 _E000, out int _E001, out int _E002, out int _E003)
	{
		int num = 0;
		float num2 = _E000[0];
		for (int i = 1; i < 3; i++)
		{
			if (_E000[i] < num2)
			{
				num = i;
				num2 = _E000[i];
			}
		}
		_E003 = num;
		if (_E003 == 0)
		{
			_E001 = 1;
			_E002 = 2;
		}
		else if (_E003 == 1)
		{
			_E001 = 0;
			_E002 = 2;
		}
		else
		{
			_E001 = 0;
			_E002 = 1;
		}
	}

	private static Vector2[] _E013(int _E000)
	{
		Vector2[] array = new Vector2[_E000];
		for (int i = 0; i < _E000; i++)
		{
			ref Vector2 reference = ref array[i];
			reference = UnityEngine.Random.insideUnitCircle.normalized;
		}
		return array;
	}
}
