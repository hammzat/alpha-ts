using System;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
public class SimpleSparksRenderer : MonoBehaviour
{
	public int Segments;

	public int Count = 250;

	private Vector3[] m__E000;

	private Vector3[] m__E001;

	private Vector4[] m__E002;

	private Color32[] _E003;

	private Mesh _E004;

	private Bounds _E005;

	private Material _E006;

	private bool _E007;

	private int _E008;

	private float _E009;

	private void OnValidate()
	{
		Segments = Math.Max(Segments, 2);
		Count = Math.Max(Count, 1);
		int num = Segments + 1 << 1;
		int val = 65535 / num;
		Count = Math.Min(Count, val);
	}

	public void Awake()
	{
		int num = Segments + 1 << 1;
		int num2 = Count * num;
		int num3 = Count * Segments * 6;
		this.m__E000 = new Vector3[num2];
		int[] array = new int[num3];
		Vector2[] array2 = new Vector2[num2];
		Vector2[] array3 = new Vector2[num2];
		Vector2[] array4 = new Vector2[num2];
		this.m__E001 = new Vector3[num2];
		this.m__E002 = new Vector4[num2];
		_E003 = new Color32[num2];
		for (int i = 0; i < Count; i++)
		{
			_E000(i, array2, array3, array);
		}
		float[] array5 = new float[num];
		for (int j = 0; j < Segments + 1; j++)
		{
			float num4 = (float)Mathf.Clamp(j - 1, 0, Segments - 2) / (float)(Segments - 2);
			array5[j << 1] = (array5[(j << 1) + 1] = num4);
		}
		int k = 0;
		int num5 = 0;
		for (; k < Count; k++)
		{
			float value = UnityEngine.Random.value;
			int num6 = 0;
			while (num6 < num)
			{
				ref Vector2 reference = ref array4[num5];
				reference = new Vector2(array5[num6], value);
				num6++;
				num5++;
			}
		}
		_E005 = new Bounds(Vector3.zero, Vector3.zero);
		_E004 = new Mesh
		{
			vertices = this.m__E000,
			triangles = array,
			uv = array2,
			uv2 = array3,
			uv3 = array4,
			normals = this.m__E001,
			tangents = this.m__E002,
			colors32 = _E003
		};
		GetComponent<MeshFilter>().mesh = _E004;
		_E006 = GetComponent<Renderer>().sharedMaterial;
	}

	public void _E000(int _E000, Vector2[] _E001, Vector2[] _E002, int[] _E003)
	{
		int num = Segments + 1;
		int num2 = num << 1;
		int num3 = _E000 * num2;
		int num4 = num - 1;
		for (int i = 1; i < num4; i++)
		{
			int num5 = num3 + (i << 1);
			int num6 = num5 + 1;
			ref Vector2 reference = ref _E001[num5];
			reference = new Vector2(0.5f, 0f);
			ref Vector2 reference2 = ref _E001[num6];
			reference2 = new Vector2(0.5f, 1f);
			ref Vector2 reference3 = ref _E002[num5];
			reference3 = new Vector2(0f, -1f);
			ref Vector2 reference4 = ref _E002[num6];
			reference4 = new Vector2(0f, 1f);
		}
		int num7 = num3;
		int num8 = num3 + 1;
		ref Vector2 reference5 = ref _E001[num7];
		reference5 = new Vector2(0f, 0f);
		ref Vector2 reference6 = ref _E001[num8];
		reference6 = new Vector2(0f, 1f);
		ref Vector2 reference7 = ref _E002[num7];
		reference7 = new Vector2(-1f, -1f);
		ref Vector2 reference8 = ref _E002[num8];
		reference8 = new Vector2(-1f, 1f);
		int num9 = num3 + num2 - 2;
		int num10 = num9 + 1;
		ref Vector2 reference9 = ref _E001[num9];
		reference9 = new Vector2(1f, 0f);
		ref Vector2 reference10 = ref _E001[num10];
		reference10 = new Vector2(1f, 1f);
		ref Vector2 reference11 = ref _E002[num9];
		reference11 = new Vector2(1f, -1f);
		ref Vector2 reference12 = ref _E002[num10];
		reference12 = new Vector2(1f, 1f);
		int num11 = _E000 * Segments * 6;
		for (int j = 0; j < Segments; j++)
		{
			int num12 = num3 + (j << 1);
			int num13 = num12++;
			int num14 = num12++;
			int num15 = num12++;
			_E003[num11++] = num13;
			_E003[num11++] = num15;
			_E003[num11++] = num12;
			_E003[num11++] = num12;
			_E003[num11++] = num14;
			_E003[num11++] = num13;
		}
	}

	public void _E001(Vector3 _E000, Vector3 _E001, float _E002, float _E003, float _E004, float _E005, byte _E006 = 255, byte _E007 = 255, byte _E008 = 255, byte _E009 = 255)
	{
		int num = Segments + 1;
		int num2 = num << 1;
		int i = this._E008 * num2;
		int num3 = i + num2;
		int num4 = 0;
		for (; i < num3; i++)
		{
			this.m__E000[i] = _E000;
			this.m__E001[i] = _E001;
			ref Vector4 reference = ref this.m__E002[i];
			reference = new Vector4(_E002, _E005, _E003, _E004);
			ref Color32 reference2 = ref this._E003[i];
			reference2 = new Color32(_E006, _E007, _E008, _E009);
			num4++;
		}
		this._E008++;
		if (this._E008 >= Count)
		{
			this._E008 = 0;
		}
		float num5 = (_E001.x + _E001.y + _E001.z) * _E005 + _E003 * _E005 * _E005;
		SimpleSparksRenderer._E002(ref this._E005, _E000, num5);
		this._E007 = true;
	}

	public static void _E002(ref Bounds _E000, Vector3 _E001, float _E002)
	{
		_E001.x = ((!(_E001.x > 0f)) ? (0f - _E001.x) : _E001.x);
		_E001.y = ((!(_E001.y > 0f)) ? (0f - _E001.y) : _E001.y);
		_E001.z = ((!(_E001.z > 0f)) ? (0f - _E001.z) : _E001.z);
		_E001.x += _E002;
		_E001.y += _E002;
		_E001.z += _E002;
		Vector3 extents = _E000.extents;
		extents.x = ((!(extents.x > _E001.x)) ? _E001.x : extents.x);
		extents.y = ((!(extents.y > _E001.y)) ? _E001.y : extents.y);
		extents.z = ((!(extents.z > _E001.z)) ? _E001.z : extents.z);
		_E000.extents = extents;
	}

	private void LateUpdate()
	{
		if (_E007)
		{
			_E004.vertices = this.m__E000;
			_E004.normals = this.m__E001;
			_E004.tangents = this.m__E002;
			_E004.colors32 = _E003;
			_E004.bounds = _E005;
			_E007 = false;
		}
	}

	private void Update()
	{
		_E006.SetFloat(_E914._E000(91886), Time.time);
		_E006.SetFloat(_E914._E000(91860), _E009);
		_E009 = Time.time;
	}
}
