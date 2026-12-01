using System;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class RoadSolidMarkGenerator : MonoBehaviour
{
	public RoadSplineGenerator Parent;

	public int Road;

	public float Shift;

	public float Width = 0.1f;

	[Range(0f, 1f)]
	public float Start;

	[Range(0f, 1f)]
	public float End = 1f;

	public Rect UvRect = new Rect(0f, 0f, 1f, 1f);

	public float RoadOffset = 0.01f;

	public int LodParts;

	[Range(0f, 100f)]
	public float CullingRate;

	private MeshFilter m__E000;

	private float m__E001;

	public string Culled;

	public LayerMask Mask = -1;

	private float m__E002;

	private bool m__E003;

	private void Awake()
	{
		this.m__E002 = Start;
	}

	private void OnValidate()
	{
		if (Parent != null)
		{
			Road = Mathf.Clamp(Road, 0, Parent.Roads.Length);
		}
		LodParts = Math.Max(0, LodParts);
		this.m__E001 = 1f - CullingRate * 0.01f;
		Culled = this.m__E001.ToString(_E914._E000(47357));
		this.m__E003 = !Mathf.Approximately(this.m__E002, Start);
		this.m__E002 = Start;
		_E000();
	}

	private void _E000()
	{
		if (Parent == null || Parent.Roads == null || Parent.Roads.Length == 0)
		{
			return;
		}
		Parent._E000 -= OnValidate;
		if (!this)
		{
			return;
		}
		Parent._E000 += OnValidate;
		base.transform.position = Parent.transform.position + new Vector3(0f, RoadOffset, 0f);
		Vector3[] array = _E006(Parent.Roads[Road].Optimized, Start, End, Shift);
		for (int i = 0; i < array.Length; i++)
		{
			ref Vector3 reference = ref array[i];
			reference = _E002(array[i]);
		}
		if (LodParts > 1)
		{
			_E001(array, LodParts, this.m__E001);
			GetComponent<Renderer>().enabled = false;
			return;
		}
		GetComponent<Renderer>().enabled = true;
		if (this.m__E000 == null)
		{
			this.m__E000 = GetComponent<MeshFilter>() ?? base.gameObject.AddComponent<MeshFilter>();
		}
		float y = UvRect.y;
		this.m__E000.sharedMesh = _E003(array, _E007(array), ref y, this.m__E000.sharedMesh);
	}

	private void _E001(Vector3[] _E000, int _E001, float _E002)
	{
		Vector3[] array = _E007(_E000);
		_E004(_E000, array, _E001, out var array2, out var array3);
		MeshRenderer component = GetComponent<MeshRenderer>();
		float y = UvRect.y;
		for (int i = 0; i < _E001; i++)
		{
			Mesh mesh = null;
			string text = _E914._E000(47330) + i + _E914._E000(10959);
			Transform transform = base.transform.Find(text);
			if (transform == null)
			{
				GameObject gameObject = new GameObject(text, typeof(MeshFilter), typeof(MeshRenderer), typeof(LODGroup));
				gameObject.isStatic = base.gameObject.isStatic;
				transform = gameObject.transform;
				transform.parent = base.transform;
				transform.localPosition = Vector3.zero;
				MeshRenderer component2 = gameObject.GetComponent<MeshRenderer>();
				component2.shadowCastingMode = component.shadowCastingMode;
				component2.receiveShadows = component.receiveShadows;
				component2.sharedMaterials = component.sharedMaterials;
				component2.useLightProbes = component.useLightProbes;
				component2.reflectionProbeUsage = component.reflectionProbeUsage;
				component2.probeAnchor = component.probeAnchor;
			}
			else
			{
				mesh = transform.GetComponent<MeshFilter>().sharedMesh;
			}
			transform.GetComponent<MeshFilter>().sharedMesh = _E003(array2[i], array3[i], ref y, mesh);
			transform.GetComponent<LODGroup>().SetLODs(new LOD[1]
			{
				new LOD(_E002, new Renderer[1] { transform.GetComponent<MeshRenderer>() })
			});
		}
	}

	public Vector3 _E002(Vector3 _E000)
	{
		Vector3 origin = _E000;
		origin.y += 100f;
		origin += base.transform.position;
		if (Physics.Raycast(origin, Vector3.down, out var hitInfo, 200f, Mask))
		{
			_E000 = hitInfo.point;
			_E000.y += RoadOffset;
			_E000 -= base.transform.position;
		}
		return _E000;
	}

	private Mesh _E003(Vector3[] _E000, Vector3[] _E001, ref float _E002, Mesh _E003 = null)
	{
		int num = _E000.Length * 2;
		Vector3[] array = new Vector3[num];
		Vector3[] array2 = new Vector3[num];
		Vector4[] array3 = new Vector4[num];
		Vector2[] array4 = new Vector2[num];
		int[] array5 = new int[(_E000.Length - 1) * 6];
		Color[] array6 = new Color[num];
		Color[] array7 = null;
		if (_E003 != null)
		{
			array7 = _E003.colors;
		}
		_E005(_E000, _E001, array5, array, array2, array3, array4, UvRect, Width, ref _E002, array6, array7, this.m__E003);
		if (_E003 == null)
		{
			Mesh mesh = new Mesh();
			mesh.vertices = array;
			mesh.normals = array2;
			mesh.tangents = array3;
			mesh.triangles = array5;
			mesh.uv = array4;
			_E003 = mesh;
		}
		else
		{
			_E003.Clear();
			_E003.vertices = array;
			_E003.normals = array2;
			_E003.tangents = array3;
			_E003.triangles = array5;
			_E003.uv = array4;
			if (array7 != null)
			{
				_E003.colors = array6;
			}
		}
		_E003.RecalculateBounds();
		_E003.RecalculateNormals();
		return _E003;
	}

	private static void _E004(Vector3[] _E000, Vector3[] _E001, int _E002, out Vector3[][] _E003, out Vector3[][] _E004)
	{
		int num = _E000.Length;
		float[] array = new float[num];
		_E003 = new Vector3[_E002][];
		_E004 = new Vector3[_E002][];
		float num2 = 0f;
		array[0] = 0f;
		for (int i = 1; i < num; i++)
		{
			num2 = (array[i] = num2 + Vector3.Distance(_E000[i - 1], _E000[i]));
		}
		float num3 = num2 / (float)_E002;
		float num4 = num3;
		int j = 1;
		int num5 = 0;
		int num6 = 0;
		for (; j < num; j++)
		{
			if (!(array[j] < num4))
			{
				num4 += num3;
				_E003[num5] = new Vector3[j - num6 + 1];
				_E004[num5] = new Vector3[_E003[num5].Length];
				Array.Copy(_E000, num6, _E003[num5], 0, _E003[num5].Length);
				Array.Copy(_E001, num6, _E004[num5], 0, _E004[num5].Length);
				num6 = j;
				num5++;
				if (num5 == _E002 - 1)
				{
					_E003[num5] = new Vector3[num - num6];
					_E004[num5] = new Vector3[_E003[num5].Length];
					Array.Copy(_E000, num6, _E003[num5], 0, _E003[num5].Length);
					Array.Copy(_E001, num6, _E004[num5], 0, _E004[num5].Length);
					break;
				}
			}
		}
	}

	private static void _E005(Vector3[] _E000, Vector3[] _E001, int[] _E002, Vector3[] _E003, Vector3[] _E004, Vector4[] _E005, Vector2[] _E006, Rect _E007, float _E008, ref float _E009, Color[] _E00A, Color[] _E00B, bool _E00C)
	{
		_E008 *= 0.5f;
		Vector3 up = Vector3.up;
		float xMin = _E007.xMin;
		float xMax = _E007.xMax;
		float height = _E007.height;
		int i = 0;
		int num = 0;
		for (; i < _E000.Length; i++)
		{
			if (i != 0)
			{
				_E009 += Vector3.Distance(_E000[i], _E000[i - 1]) * height;
			}
			Vector3 vector = _E000[i];
			Vector3 vector2 = _E001[i];
			Vector3 normalized = RoadSplineGenerator._E014(vector2).normalized;
			Vector3 vector3 = normalized * _E008;
			Vector4 vector4 = new Vector4(normalized.x, normalized.y, normalized.z, 1f);
			int num2 = num++;
			int num3 = num++;
			ref Vector3 reference = ref _E003[num2];
			reference = vector - vector3;
			ref Vector3 reference2 = ref _E003[num3];
			reference2 = vector + vector3;
			_E004[num2] = up;
			_E004[num3] = up;
			_E005[num2] = vector4;
			_E005[num3] = vector4;
			ref Vector2 reference3 = ref _E006[num2];
			reference3 = new Vector2(xMin, _E009);
			ref Vector2 reference4 = ref _E006[num3];
			reference4 = new Vector2(xMax, _E009);
			if (_E00B != null && _E00B.Length > num3 && !_E00C)
			{
				ref Color reference5 = ref _E00A[num2];
				reference5 = _E00B[num2];
				ref Color reference6 = ref _E00A[num3];
				reference6 = _E00B[num3];
			}
		}
		if (_E00B != null && _E00C)
		{
			for (int j = 0; j < _E00B.Length && _E00A.Length - 1 - j >= 0; j++)
			{
				ref Color reference7 = ref _E00A[_E00A.Length - 1 - j];
				reference7 = _E00B[_E00B.Length - 1 - j];
			}
		}
		int num4 = _E000.Length - 1;
		int k = 0;
		int num5 = 0;
		for (; k < num4; k++)
		{
			int num6 = k << 1;
			int num7 = num6 + 1;
			int num8 = num6 + 2;
			int num9 = num6 + 3;
			_E002[num5++] = num6;
			_E002[num5++] = num7;
			_E002[num5++] = num9;
			_E002[num5++] = num9;
			_E002[num5++] = num8;
			_E002[num5++] = num6;
		}
	}

	public static Vector3[] _E006(Vector3[] _E000, float _E001, float _E002, float _E003)
	{
		int num = _E000.Length;
		float[] array = new float[num];
		float num2 = 0f;
		array[0] = 0f;
		for (int i = 1; i < num; i++)
		{
			num2 = (array[i] = num2 + Vector3.Distance(_E000[i - 1], _E000[i]));
		}
		_E001 *= num2;
		_E002 *= num2;
		int num3 = -1;
		int num4 = -1;
		Vector3 vector = default(Vector3);
		Vector3 vector2 = default(Vector3);
		for (int j = 1; j < num; j++)
		{
			if (!(array[j] < _E001))
			{
				float num5 = (_E001 - array[j - 1]) / (array[j] - array[j - 1]);
				vector = _E008(_E000[j - 1], _E000[j], num5);
				num3 = j - 1;
				break;
			}
		}
		for (int k = num3; k < num; k++)
		{
			if (!(array[k] < _E002))
			{
				float num6 = (_E002 - array[k - 1]) / (array[k] - array[k - 1]);
				vector2 = _E008(_E000[k - 1], _E000[k], num6);
				num4 = k + 1;
				break;
			}
		}
		num = num4 - num3;
		Vector3[] array2 = new Vector3[num];
		for (int l = 0; l < num; l++)
		{
			ref Vector3 reference = ref array2[l];
			reference = _E000[l + num3];
		}
		array2[0] = vector;
		array2[num - 1] = vector2;
		Vector3[] array3 = new Vector3[num];
		Vector3[] array4 = new Vector3[num];
		int num7 = num - 1;
		ref Vector3 reference2 = ref array3[0];
		reference2 = array2[1] - array2[0];
		ref Vector3 reference3 = ref array3[num7];
		reference3 = array2[num7] - array2[num7 - 1];
		for (int m = 1; m < num7; m++)
		{
			ref Vector3 reference4 = ref array3[m];
			reference4 = array2[m + 1] - array2[m - 1];
		}
		for (int n = 0; n < num; n++)
		{
			ref Vector3 reference5 = ref array4[n];
			reference5 = RoadSplineGenerator._E014(array3[n]).normalized;
		}
		for (int num8 = 0; num8 < num; num8++)
		{
			array2[num8] += array4[num8] * _E003;
		}
		return array2;
	}

	public static Vector3[] _E007(Vector3[] _E000)
	{
		Vector3[] array = new Vector3[_E000.Length];
		int num = _E000.Length - 1;
		ref Vector3 reference = ref array[0];
		reference = _E000[1] - _E000[0];
		ref Vector3 reference2 = ref array[num];
		reference2 = _E000[num] - _E000[num - 1];
		for (int i = 1; i < num; i++)
		{
			ref Vector3 reference3 = ref array[i];
			reference3 = _E000[i + 1] - _E000[i - 1];
		}
		return array;
	}

	public static Vector3 _E008(Vector3 _E000, Vector3 _E001, float _E002)
	{
		return new Vector3(_E000.x + (_E001.x - _E000.x) * _E002, _E000.y + (_E001.y - _E000.y) * _E002, _E000.z + (_E001.z - _E000.z) * _E002);
	}
}
