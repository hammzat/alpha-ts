using System;
using System.Collections.Generic;
using EFT;
using UnityEngine;

public class LightningController : MonoBehaviour
{
	private class _E8A1
	{
		public bool Strong;

		public float Power;

		public float UVStartY;

		public Vector3[] Points;

		public Vector3[] NormalizedDirections;

		public float[] Ys;

		public int _E000()
		{
			return Points.Length << 1;
		}

		public int _E001()
		{
			int num = Points.Length - 1;
			return num * 6;
		}

		public void _E002(int _E000, int _E001, int[] _E002, Vector3[] _E003, Vector3[] _E004, Vector2[] _E005, Vector4[] _E006)
		{
			int num = Points.Length - 1;
			Vector3 vector = NormalizedDirections[0];
			for (int i = 0; i < Points.Length; i++)
			{
				int num2 = _E000 + (i << 1);
				int num3 = num2 + 1;
				Vector3 vector2 = Points[i];
				Vector3 vector3 = NormalizedDirections[i];
				Vector3 vector4 = vector + vector3;
				vector = vector3;
				float y = Ys[i];
				ref Vector2 reference = ref _E005[num2];
				reference = new Vector2(0f, y);
				ref Vector2 reference2 = ref _E005[num3];
				reference2 = new Vector2(1f, y);
				ref Vector3 reference3 = ref _E003[num2];
				reference3 = (_E003[num3] = vector2);
				ref Vector3 reference4 = ref _E004[num2];
				reference4 = (_E004[num3] = vector4);
			}
			Vector4 vector5 = new Vector4(Power, 0f, 0f, 0f);
			int num4 = _E000 + (Points.Length << 1);
			if (Strong)
			{
				for (int j = _E000; j < num4; j++)
				{
					_E006[j] = vector5;
				}
			}
			else
			{
				float num5 = Power / (float)Points.Length;
				int num6 = _E000;
				while (num6 < num4)
				{
					ref Vector4 reference5 = ref _E006[num6++];
					reference5 = (_E006[num6++] = vector5);
					vector5.x -= num5;
				}
			}
			for (int k = 0; k < num; k++)
			{
				int num7 = _E000 + (k << 1);
				int num8 = num7++;
				int num9 = num7++;
				int num10 = num7++;
				_E002[_E001++] = num8;
				_E002[_E001++] = num10;
				_E002[_E001++] = num7;
				_E002[_E001++] = num7;
				_E002[_E001++] = num9;
				_E002[_E001++] = num8;
			}
		}

		public void _E003()
		{
			NormalizedDirections = new Vector3[Points.Length];
			Ys = new float[NormalizedDirections.Length];
			Vector3 vector = Points[0];
			float num = UVStartY;
			Ys[0] = 0f;
			for (int i = 1; i < Points.Length; i++)
			{
				Vector3 vector2 = Points[i];
				Vector3 vector3 = vector2 - vector;
				float magnitude = vector3.magnitude;
				num += magnitude;
				Vector3 vector4 = vector3 / magnitude;
				int num2 = i - 1;
				NormalizedDirections[num2] = vector4;
				Ys[i] = num;
				vector = vector2;
			}
			ref Vector3 reference = ref NormalizedDirections[NormalizedDirections.Length - 1];
			reference = NormalizedDirections[NormalizedDirections.Length - 2];
		}
	}

	public Material LightningLightOnClouds;

	public Light LightSource;

	[Space(16f)]
	public SoundBank SoundBank;

	[Space(32f)]
	[Header("Generation", order = 2)]
	public float MapSize = 1000f;

	public int MainSegmentsPow2;

	public float MainRndVal;

	public float BranchRndVal;

	public int Iterations;

	public float Probobility;

	public float BranchDirectionality;

	public float CloudYLevel = 100f;

	public float CloudAttraction;

	public float CloudWidthByYLevel = 0.2f;

	public float Damping;

	public float UntouchingLightninigSize = 2f;

	[Space(32f)]
	[Header("Rendering", order = 2)]
	public float CloudBlursIntensity;

	public float[] CloudBlurs;

	[Space(16f)]
	public float LightningIntensity = 1f;

	public float CloudScaterredLightIntensity = 1f;

	public float CloudForwardLightIntensity = 1f;

	public float LightIntensity = 1f;

	public float BlinkingSpeed = 5f;

	[_E170(0f, 2f, -1f)]
	public Vector2 LightningDuration = new Vector2(0.1f, 0.8f);

	private CloudsController.CloudLayer m__E000;

	private static readonly _E5B0._E5B2 m__E001;

	private Mesh m__E002;

	private MeshRenderer m__E003;

	private RenderTexture m__E004;

	private Material m__E005;

	private Color m__E006;

	private float m__E007 = -1f;

	private float m__E008;

	private Vector2 m__E009;

	private float _E00A;

	static LightningController()
	{
		LightningController.m__E001 = new _E5B0._E5B2();
	}

	private void Awake()
	{
		this.m__E003 = GetComponent<MeshRenderer>();
		this.m__E005 = this.m__E003.sharedMaterial;
		this.m__E005.SetFloat(_E914._E000(96435), CloudYLevel);
		LightningLightOnClouds.SetFloat(_E914._E000(96435), CloudYLevel);
	}

	private void Start()
	{
		this.m__E000 = CloudsController.Instance.CloudLayers[0];
	}

	private void OnValidate()
	{
		if (!(CloudsController.Instance == null))
		{
		}
	}

	public void _E000(int _E000)
	{
		LightningController.m__E001.Seed = _E000;
		this.m__E007 = Time.time;
		this.m__E008 = LightningController.m__E001._E004(LightningDuration.x, LightningDuration.y);
		this.m__E006 = new Color(LightningController.m__E001._E004(0.8f, 1f), LightningController.m__E001._E004(0.7f, 1f), LightningController.m__E001._E004(0.9f, 1f));
		this.m__E009 = new Vector2(LightningController.m__E001._E004(0f - MapSize, MapSize), LightningController.m__E001._E004(0f - MapSize, MapSize));
		float magnitude = this.m__E009.magnitude;
		Vector3 vector = new Vector3(this.m__E009.x, CloudYLevel, this.m__E009.y);
		Vector3 vector2 = new Vector3(this.m__E009.x, 0f, this.m__E009.y);
		LightSource.transform.position = vector;
		Vector3 zero = Vector3.zero;
		LightSource.transform.transform.rotation = Quaternion.LookRotation(zero - vector);
		_E00A = 1f / ((zero - vector).magnitude * 0.002f + 1f);
		MonoBehaviourSingleton<BetterAudio>.Instance._E00D(vector2, SoundBank, magnitude, 1f, Mathf.Clamp(magnitude / 800f, 0.1f, 0.9f), -1f);
		List<_E8A1> list = ((!(LightningController.m__E001._E005() < 0.6f)) ? _E004(vector, CloudYLevel * UntouchingLightninigSize, MainSegmentsPow2, MainRndVal, BranchRndVal, Iterations, Probobility, BranchDirectionality, CloudYLevel * (1f - CloudWidthByYLevel * 2f), CloudAttraction, Damping) : _E006(vector, vector2, MainSegmentsPow2, MainRndVal, BranchRndVal, Iterations, Probobility, BranchDirectionality));
		if (this.m__E002 == null)
		{
			this.m__E002 = new Mesh();
		}
		_E007(this.m__E002, list);
		_E008(ref this.m__E004, this.m__E002, CloudYLevel * UntouchingLightninigSize * 1.5f, 256, this.m__E009);
		GetComponent<MeshFilter>().sharedMesh = this.m__E002;
	}

	private static _E8A1 _E001(int _E000, Vector3 _E001, Vector3 _E002, float _E003, float _E004)
	{
		_E8A1 obj = new _E8A1();
		Vector3[] array = new Vector3[_E000];
		for (int i = 0; i < _E000; i++)
		{
			array[i] = _E001;
			_E002 += LightningController.m__E001._E001() * _E003;
			_E002.Normalize();
			_E001 += _E002 * _E004;
		}
		obj.Points = array;
		obj._E003();
		obj.Strong = false;
		return obj;
	}

	private static _E8A1 _E002(int _E000, Vector3 _E001, Vector3 _E002, float _E003, float _E004, float _E005, float _E006, float _E007)
	{
		_E8A1 obj = new _E8A1();
		Vector3[] array = new Vector3[_E000];
		for (int i = 0; i < _E000; i++)
		{
			array[i] = _E001;
			_E002 += LightningController.m__E001._E001() * _E003;
			_E002.y += (_E005 - _E001.y) * _E006;
			_E002.y *= _E007;
			_E002.Normalize();
			_E001 += _E002 * _E004;
		}
		obj.Points = array;
		obj._E003();
		obj.Strong = false;
		return obj;
	}

	private static _E8A1 _E003(int _E000, Vector3 _E001, Vector3 _E002, float _E003)
	{
		int num = 2 << _E000;
		Vector3[] array = new Vector3[num + 1];
		array[0] = _E001;
		array[num] = _E002;
		for (int num2 = _E000; num2 >= 0; num2--)
		{
			int num3 = 2 << num2;
			int num4 = num / num3;
			for (int i = 0; i < num4; i++)
			{
				int num5 = i * num3;
				int num6 = num5 + num3;
				int num7 = num5 + (num3 >> 1);
				Vector3 vector = array[num6] - array[num5];
				ref Vector3 reference = ref array[num7];
				reference = array[num5] + vector * 0.5f + Vector3.Cross(vector, LightningController.m__E001._E001()) * _E003;
			}
		}
		_E8A1 obj = new _E8A1();
		obj.Points = array;
		obj._E003();
		obj.Power = 1f;
		obj.Strong = true;
		return obj;
	}

	private static List<_E8A1> _E004(Vector3 _E000, float _E001, int _E002, float _E003, float _E004, int _E005, float _E006, float _E007, float _E008, float _E009, float _E00A)
	{
		List<_E8A1> list = new List<_E8A1>();
		List<_E8A1> list2 = new List<_E8A1>();
		List<_E8A1> list3 = new List<_E8A1>();
		int num = 2 << _E002;
		float num2 = _E001 / (float)num;
		int num3 = LightningController.m__E001._E003(1, 3);
		for (int i = 0; i < num3; i++)
		{
			Vector3 vector = _E000 + new Vector3(LightningController.m__E001._E005() - 0.5f, 0f, LightningController.m__E001._E005() - 0.5f) * _E001 * 0.5f;
			Vector3 vector2 = LightningController.m__E001._E001();
			if (vector2.y > 0f)
			{
				vector2.y = 0f - vector2.y;
			}
			_E8A1 obj = LightningController._E002(num, vector, vector2, _E004 * 0.7f, num2, _E008, _E009, _E00A);
			obj.Power = 1f;
			list2.Add(obj);
		}
		for (int j = 0; j < _E005; j++)
		{
			float num4 = ((j != 0) ? 1f : 0.4f);
			foreach (_E8A1 item in list2)
			{
				float num5 = _E006 * item.Power;
				int num6 = item.Points.Length - 4;
				float val = (float)item.Points.Length * num4;
				for (int k = 1; k < num6; k++)
				{
					if (LightningController.m__E001._E005() > num5)
					{
						continue;
					}
					float val2 = LightningController.m__E001._E003(0, item.Points.Length - k);
					val2 = Math.Min(val2, val);
					if (!(val2 < 2f))
					{
						int num7 = (int)val2;
						float num8 = item.Power * ((float)num7 / (float)num6);
						if (!(num8 < 0.01f))
						{
							Vector3 vector3 = item.Points[k + 1] - item.Points[k - 1];
							vector3 = Vector3.LerpUnclamped(Vector3.Cross(vector3, LightningController.m__E001._E001()), vector3, _E007);
							_E8A1 obj2 = LightningController._E002(num7, item.Points[k], vector3, _E004, num2, _E008, _E009, _E00A);
							obj2.Power = num8;
							list3.Add(obj2);
						}
					}
				}
			}
			list.AddRange(list2);
			List<_E8A1> list4 = list2;
			list2 = list3;
			list3 = list4;
			list3.Clear();
		}
		list.AddRange(list2);
		return list;
	}

	private static List<_E8A1> _E005(Vector3 _E000, float _E001, int _E002, float _E003, float _E004, int _E005, float _E006, float _E007, float _E008, float _E009, float _E00A)
	{
		List<_E8A1> list = new List<_E8A1>();
		List<_E8A1> list2 = new List<_E8A1>();
		List<_E8A1> list3 = new List<_E8A1>();
		int num = 2 << _E002;
		float num2 = _E001 / (float)num;
		int num3 = LightningController.m__E001._E003(1, 6);
		for (int i = 0; i < num3; i++)
		{
			Vector3 vector = _E000 + new Vector3(LightningController.m__E001._E005() - 0.5f, 0f, LightningController.m__E001._E005() - 0.5f) * _E001;
			Vector3 vector2 = LightningController.m__E001._E001();
			if (vector2.y > 0f)
			{
				vector2.y = 0f - vector2.y;
			}
			_E8A1 obj = LightningController._E002(num, vector, vector2, _E004, num2, _E008, _E009, _E00A);
			obj.Power = 1f;
			list2.Add(obj);
		}
		for (int j = 0; j < _E005; j++)
		{
			foreach (_E8A1 item in list2)
			{
				float num4 = _E006 * item.Power;
				int num5 = item.Points.Length - 4;
				for (int k = 1; k < num5; k++)
				{
					if (LightningController.m__E001._E005() > num4)
					{
						continue;
					}
					float num6 = LightningController.m__E001._E003(0, item.Points.Length - k);
					if (!(num6 < 2f))
					{
						int num7 = (int)num6;
						float num8 = item.Power * ((float)num7 / (float)num5);
						if (!(num8 < 0.01f))
						{
							Vector3 vector3 = item.Points[k + 1] - item.Points[k - 1];
							vector3 = Vector3.LerpUnclamped(Vector3.Cross(vector3, LightningController.m__E001._E001()), vector3, _E007);
							_E8A1 obj2 = LightningController._E002(num7, item.Points[k], vector3, _E004, num2, _E008, _E009, _E00A);
							obj2.Power = num8;
							list3.Add(obj2);
						}
					}
				}
			}
			list.AddRange(list2);
			List<_E8A1> list4 = list2;
			list2 = list3;
			list3 = list4;
			list3.Clear();
		}
		list.AddRange(list2);
		return list;
	}

	private static List<_E8A1> _E006(Vector3 _E000, Vector3 _E001, int _E002, float _E003, float _E004, int _E005, float _E006, float _E007)
	{
		List<_E8A1> list = new List<_E8A1>();
		List<_E8A1> list2 = new List<_E8A1>();
		List<_E8A1> list3 = new List<_E8A1>();
		_E8A1 obj = LightningController._E003(_E002, _E000, _E001, _E003);
		list2.Add(obj);
		float num = obj.Ys[obj.Ys.Length - 1] - obj.Ys[0];
		float num2 = num / (float)obj.Points.Length;
		for (int i = 0; i < _E005; i++)
		{
			foreach (_E8A1 item in list2)
			{
				float num3 = _E006 * item.Power;
				int num4 = item.Points.Length - 4;
				for (int j = 1; j < num4; j++)
				{
					if (LightningController.m__E001._E005() > num3)
					{
						continue;
					}
					float num5 = LightningController.m__E001._E003(0, item.Points.Length - j);
					if (!(num5 < 2f))
					{
						int num6 = (int)num5;
						float num7 = item.Power * ((float)num6 / (float)num4);
						if (!(num7 < 0.01f))
						{
							Vector3 vector = item.Points[j + 1] - item.Points[j - 1];
							vector = Vector3.LerpUnclamped(Vector3.Cross(vector, LightningController.m__E001._E001()), vector, _E007);
							_E8A1 obj2 = LightningController._E001(num6, item.Points[j], vector, _E004, num2);
							obj2.Power = num7;
							list3.Add(obj2);
						}
					}
				}
			}
			list.AddRange(list2);
			List<_E8A1> list4 = list2;
			list2 = list3;
			list3 = list4;
			list3.Clear();
		}
		list.AddRange(list2);
		return list;
	}

	private void _E007(Mesh _E000, List<_E8A1> _E001)
	{
		int num = 0;
		int num2 = 0;
		foreach (_E8A1 item in _E001)
		{
			num += item._E000();
			num2 += item._E001();
		}
		int[] array = new int[num2];
		Vector3[] array2 = new Vector3[num];
		Vector3[] array3 = new Vector3[num];
		Vector2[] array4 = new Vector2[num];
		Vector4[] array5 = new Vector4[num];
		int num3 = 0;
		int num4 = 0;
		foreach (_E8A1 item2 in _E001)
		{
			item2._E002(num4, num3, array, array2, array3, array4, array5);
			num4 += item2._E000();
			num3 += item2._E001();
		}
		_E000.Clear();
		_E000.vertices = array2;
		_E000.normals = array3;
		_E000.uv = array4;
		_E000.triangles = array;
		_E000.tangents = array5;
		_E000.bounds = new Bounds(Vector3.zero, Vector3.one * CloudYLevel * 2f);
	}

	private void _E008(ref RenderTexture _E000, Mesh _E001, float _E002, int _E003, Vector2 _E004)
	{
		if (_E000 != null)
		{
			RenderTexture.ReleaseTemporary(_E000);
		}
		_E000 = RenderTexture.GetTemporary(_E003, _E003, 0);
		float num = 1f / _E002;
		Vector4 vector = new Vector4(num, num, 0f - _E004.x, 0f - _E004.y);
		LightningLightOnClouds.SetVector(_E914._E000(96446), vector);
		_E009(_E001, LightningLightOnClouds, _E000);
		if (CloudBlurs.Length > 0)
		{
			RenderTexture temporary = RenderTexture.GetTemporary(_E003, _E003, 0);
			float[] cloudBlurs = CloudBlurs;
			foreach (float num2 in cloudBlurs)
			{
				_E868._E000(_E000, temporary, num2, CloudBlursIntensity);
			}
			RenderTexture.ReleaseTemporary(temporary);
		}
		this.m__E000._E001(_E000, vector, new Vector4(_E004.x, 0f, _E004.y, 0f));
	}

	private static void _E009(Mesh _E000, Material _E001, RenderTexture _E002)
	{
		Graphics.SetRenderTarget(_E002);
		GL.Clear(clearDepth: false, clearColor: true, Color.black);
		_E001.SetPass(0);
		Graphics.DrawMeshNow(_E000, Matrix4x4.identity);
	}

	public void Update()
	{
		float num = this.m__E007 + this.m__E008;
		bool flag = Time.time >= num;
		CloudsController.CloudLayer cloudLayer = this.m__E000;
		bool flag2 = !flag;
		this.m__E003.enabled = flag2;
		flag2 = flag2;
		LightSource.enabled = flag2;
		cloudLayer.DrawLight = flag2;
		if (!flag)
		{
			float num2 = num - Time.time;
			float num3 = Mathf.PerlinNoise(num2 * BlinkingSpeed, LightningController.m__E001.Seed & 0x1FFF);
			Color color = this.m__E006 * Mathf.Clamp01(num3 - 0.5f);
			this.m__E000._E002(color * CloudScaterredLightIntensity, color * CloudForwardLightIntensity);
			this.m__E005.SetColor(_E914._E000(17444), color * LightningIntensity);
			LightSource.color = color;
			LightSource.intensity = LightIntensity * _E00A;
			LightSource.range = CloudYLevel * 20f;
		}
	}
}
