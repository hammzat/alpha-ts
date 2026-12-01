using System;
using UnityEngine;

[RequireComponent(typeof(MeshRenderer))]
[RequireComponent(typeof(MeshFilter))]
public class RoadMarksGenerator : MonoBehaviour
{
	public RoadSplineGenerator Parent;

	public int Road;

	public float Shift;

	public float Width = 0.1f;

	public float MarkLength = 0.4f;

	public float MarkDist = 0.2f;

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
		this.m__E003 = !Mathf.Approximately(this.m__E002, Start);
		this.m__E002 = Start;
		Culled = this.m__E001.ToString(_E914._E000(47357));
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
		Vector3[] array = _E006(Parent.Roads[Road], Shift, MarkLength, MarkDist, Start, End);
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
		this.m__E000.sharedMesh = _E003(array, this.m__E000.sharedMesh);
	}

	private void _E001(Vector3[] _E000, int _E001, float _E002)
	{
		Vector3[][] array = _E004(_E000, _E001);
		MeshRenderer component = GetComponent<MeshRenderer>();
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
			transform.GetComponent<MeshFilter>().sharedMesh = _E003(array[i], mesh);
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

	private Mesh _E003(Vector3[] _E000, Mesh _E001 = null)
	{
		int num = _E000.Length * 2;
		Vector3[] array = new Vector3[num];
		Vector3[] array2 = new Vector3[num];
		Vector4[] array3 = new Vector4[num];
		Vector2[] array4 = new Vector2[num];
		Color[] array5 = new Color[num];
		int[] array6 = new int[_E000.Length * 3];
		Color[] array7 = null;
		if (_E001 != null)
		{
			array7 = _E001.colors;
		}
		_E005(_E000, array6, array, array2, array3, array4, UvRect, Width, array5, array7, this.m__E003);
		if (_E001 == null)
		{
			Mesh mesh = new Mesh();
			mesh.vertices = array;
			mesh.normals = array2;
			mesh.tangents = array3;
			mesh.triangles = array6;
			mesh.uv = array4;
			_E001 = mesh;
		}
		else
		{
			_E001.Clear();
			_E001.vertices = array;
			_E001.normals = array2;
			_E001.tangents = array3;
			_E001.triangles = array6;
			_E001.uv = array4;
			if (array7 != null)
			{
				_E001.colors = array5;
			}
		}
		_E001.RecalculateBounds();
		_E001.RecalculateNormals();
		return _E001;
	}

	private Vector3[][] _E004(Vector3[] _E000, int _E001)
	{
		int num = _E000.Length;
		Vector3[][] array = new Vector3[_E001][];
		int num2 = (num >> 1) / _E001 << 1;
		for (int i = 0; i < _E001; i++)
		{
			int num3 = i * num2;
			int num4 = ((i != _E001 - 1) ? num2 : (num - num3));
			array[i] = new Vector3[num4];
			Array.Copy(_E000, num3, array[i], 0, num4);
		}
		return array;
	}

	private void _E005(Vector3[] _E000, int[] _E001, Vector3[] _E002, Vector3[] _E003, Vector4[] _E004, Vector2[] _E005, Rect _E006, float _E007, Color[] _E008, Color[] _E009, bool _E00A)
	{
		_E007 *= 0.5f;
		Vector3 up = Vector3.up;
		Vector2 vector = new Vector2(_E006.xMin, _E006.yMin);
		Vector2 vector2 = new Vector2(_E006.xMax, _E006.yMin);
		Vector2 vector3 = new Vector2(_E006.xMin, _E006.yMax);
		Vector2 vector4 = new Vector2(_E006.xMax, _E006.yMax);
		int i = 0;
		int num = 0;
		int num2 = 0;
		for (; i < _E000.Length; i += 2)
		{
			Vector3 vector5 = _E000[i];
			Vector3 vector6 = _E000[i + 1];
			Vector3 normalized = RoadSplineGenerator._E014(vector6 - vector5).normalized;
			Vector3 vector7 = normalized * _E007;
			Vector4 vector8 = new Vector4(normalized.x, normalized.y, normalized.z, 1f);
			int num3 = num2++;
			int num4 = num2++;
			int num5 = num2++;
			int num6 = num2++;
			ref Vector3 reference = ref _E002[num3];
			reference = vector5 - vector7;
			ref Vector3 reference2 = ref _E002[num4];
			reference2 = vector5 + vector7;
			ref Vector3 reference3 = ref _E002[num5];
			reference3 = vector6 - vector7;
			ref Vector3 reference4 = ref _E002[num6];
			reference4 = vector6 + vector7;
			_E003[num3] = up;
			_E003[num4] = up;
			_E003[num5] = up;
			_E003[num6] = up;
			_E004[num3] = vector8;
			_E004[num4] = vector8;
			_E004[num5] = vector8;
			_E004[num6] = vector8;
			if (_E009 != null && _E009.Length > num6 && !_E00A)
			{
				ref Color reference5 = ref _E008[num3];
				reference5 = _E009[num3];
				ref Color reference6 = ref _E008[num4];
				reference6 = _E009[num4];
				ref Color reference7 = ref _E008[num5];
				reference7 = _E009[num5];
				ref Color reference8 = ref _E008[num6];
				reference8 = _E009[num6];
			}
			_E005[num3] = vector;
			_E005[num4] = vector2;
			_E005[num5] = vector3;
			_E005[num6] = vector4;
			_E001[num++] = num3;
			_E001[num++] = num4;
			_E001[num++] = num6;
			_E001[num++] = num6;
			_E001[num++] = num5;
			_E001[num++] = num3;
		}
		if (_E009 != null && _E00A)
		{
			for (int j = 0; j < _E009.Length && _E008.Length - 1 - j >= 0; j++)
			{
				ref Color reference9 = ref _E008[_E008.Length - 1 - j];
				reference9 = _E009[_E009.Length - 1 - j];
			}
		}
	}

	private static Vector3[] _E006(RoadSplineGenerator.Road _E000, float _E001, float _E002, float _E003, float _E004, float _E005)
	{
		Vector3[] array = new Vector3[_E000.Optimized.Length];
		_E000.Optimized.CopyTo(array, 0);
		float[] array2 = new float[array.Length];
		_E008(array, array2, _E001);
		float num = array2[array2.Length - 1];
		_E004 = _E004 * (num + _E002) - _E002;
		_E005 *= num;
		_E004 = Math.Max(0f - _E002, _E004);
		_E005 = Math.Min(num, _E005);
		int num2 = (int)((_E005 - _E004 + (_E002 + _E003)) / (_E002 + _E003));
		Vector3[] array3 = new Vector3[num2 << 1];
		bool flag = false;
		float num3 = _E004;
		int num4 = array.Length - 1;
		int num5 = 0;
		int num6 = 0;
		while (num5 < num4 && num6 < array3.Length)
		{
			if (num3 > array2[num5 + 1])
			{
				num5++;
				continue;
			}
			num3 = Math.Min(num3, _E005);
			float val = (num3 - array2[num5]) / (array2[num5 + 1] - array2[num5]);
			val = Math.Max(val, 0f);
			ref Vector3 reference = ref array3[num6++];
			reference = _E007(array[num5], array[num5 + 1], val);
			flag = !flag;
			num3 += ((!flag) ? _E003 : _E002);
		}
		if (flag)
		{
			ref Vector3 reference2 = ref array3[array3.Length - 1];
			reference2 = array[array.Length - 1];
		}
		return array3;
	}

	public static Vector3 _E007(Vector3 _E000, Vector3 _E001, float _E002)
	{
		return new Vector3(_E000.x + (_E001.x - _E000.x) * _E002, _E000.y + (_E001.y - _E000.y) * _E002, _E000.z + (_E001.z - _E000.z) * _E002);
	}

	public static void _E008(Vector3[] _E000, float[] _E001, float _E002)
	{
		int num = _E000.Length;
		int num2 = num - 1;
		Vector3[] array = new Vector3[num];
		Vector3[] array2 = new Vector3[num];
		ref Vector3 reference = ref array[0];
		reference = _E000[1] - _E000[0];
		ref Vector3 reference2 = ref array[num2];
		reference2 = _E000[num2] - _E000[num2 - 1];
		for (int i = 1; i < num2; i++)
		{
			ref Vector3 reference3 = ref array[i];
			reference3 = _E000[i + 1] - _E000[i - 1];
		}
		for (int j = 0; j < num; j++)
		{
			ref Vector3 reference4 = ref array2[j];
			reference4 = RoadSplineGenerator._E014(array[j]).normalized;
		}
		for (int k = 0; k < num; k++)
		{
			_E000[k] += array2[k] * _E002;
		}
		float num3 = 0f;
		_E001[0] = 0f;
		for (int l = 1; l < num; l++)
		{
			num3 = (_E001[l] = num3 + Vector3.Distance(_E000[l - 1], _E000[l]));
		}
	}
}
