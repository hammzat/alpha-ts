using System;
using UnityEngine;

public class MuzzleJet : MuzzleEffect
{
	public enum EditorType
	{
		CurveDriven,
		Manually
	}

	[Serializable]
	public class Particle
	{
		public float Position;

		public float Size = 1f;

		public Vector2 RandomShift;

		public float AxisShift;
	}

	public const string MeshName = "MuzzleJetCombinedMesh";

	public Particle[] Particles;

	public EditorType Type;

	public int ParticlesCount = 3;

	public Vector3 JetBounds = new Vector3(0f, 1f, 1.5f);

	public AnimationCurve PositionDensity = new AnimationCurve(new Keyframe(0f, 0.5f), new Keyframe(1f, 0.5f));

	public AnimationCurve Sizes = new AnimationCurve(new Keyframe(0f, 0f, 1f, 1f), new Keyframe(1f, 1f, 1f, 1f));

	public AnimationCurve RandomShiftsX = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	public AnimationCurve RandomShiftsY = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	public AnimationCurve AxisShift = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(1f, 0f));

	public float SizesMult = 1f;

	public float AxisShiftMult = 1f;

	public float Chance = 1f;

	public Vector2 RandomShiftsMult = Vector2.one;

	public static void _E000(Material _E000, Vector2 _E001)
	{
		_E000.SetVector(_E914._E000(91761), new Vector4(1f + UnityEngine.Random.value, 1f + UnityEngine.Random.value, 1f + UnityEngine.Random.value, 1f + UnityEngine.Random.value) * 878788.8f);
		Vector2 normalized = new Vector2(0.5f - UnityEngine.Random.value, 0.5f - UnityEngine.Random.value).normalized;
		_E000.SetVector(_E914._E000(91773), new Vector4(normalized.x, normalized.y, 0f - normalized.y, normalized.x));
		_E000.SetVector(_E914._E000(91750), new Vector4((float)UnityEngine.Random.Range(-255, 255) * _E001.x, (float)UnityEngine.Random.Range(-255, 255) * _E001.y, 0f, 0f));
	}

	private void _E001(ref int _E000, Particle _E001, Vector3 _E002, Vector3 _E003, Vector2 _E004, Vector2 _E005, byte _E006, float _E007, Vector3[] _E008, Vector3[] _E009, Vector2[] _E00A, Vector2[] _E00B, Color32[] _E00C, Vector4[] _E00D)
	{
		int num = _E000;
		int num2 = _E000 + 1;
		int num3 = _E000 + 2;
		int num4 = _E000 + 3;
		_E000 += 4;
		Vector2 vector = new Vector2(0.5f - UnityEngine.Random.value, 0.5f - UnityEngine.Random.value).normalized * _E001.Size;
		Vector2 vector2 = new Vector2(vector.y, 0f - vector.x);
		_E00B[num] = vector;
		ref Vector2 reference = ref _E00B[num2];
		reference = -vector2;
		ref Vector2 reference2 = ref _E00B[num3];
		reference2 = -vector;
		_E00B[num4] = vector2;
		float num5 = (float)UnityEngine.Random.Range(-255, 255) * _E004.x;
		float x = _E004.x + num5;
		float num6 = (float)UnityEngine.Random.Range(-255, 255) * _E004.y;
		float y = _E004.y + num6;
		ref Vector2 reference3 = ref _E00A[num];
		reference3 = new Vector2(num5, y);
		ref Vector2 reference4 = ref _E00A[num2];
		reference4 = new Vector2(num5, num6);
		ref Vector2 reference5 = ref _E00A[num3];
		reference5 = new Vector2(x, num6);
		ref Vector2 reference6 = ref _E00A[num4];
		reference6 = new Vector2(x, y);
		float num7 = (_E001.Position - _E005.x) * _E005.y;
		ref Color32 reference7 = ref _E00C[num];
		ref Color32 reference8 = ref _E00C[num2];
		ref Color32 reference9 = ref _E00C[num3];
		ref Color32 reference10 = ref _E00C[num4];
		reference7 = (reference8 = (reference9 = (reference10 = new Color32(_E006, (byte)UnityEngine.Random.Range(127, 255), (byte)(255f * num7), (byte)(255f * Chance)))));
		ref Vector3 reference11 = ref _E008[num];
		ref Vector3 reference12 = ref _E008[num2];
		ref Vector3 reference13 = ref _E008[num3];
		ref Vector3 reference14 = ref _E008[num4];
		reference11 = (reference12 = (reference13 = (reference14 = _E003 + _E002 * _E001.Position)));
		ref Vector3 reference15 = ref _E009[num];
		ref Vector3 reference16 = ref _E009[num2];
		ref Vector3 reference17 = ref _E009[num3];
		reference15 = (reference16 = (reference17 = (_E009[num4] = _E002)));
		ref Vector4 reference18 = ref _E00D[num];
		ref Vector4 reference19 = ref _E00D[num2];
		ref Vector4 reference20 = ref _E00D[num3];
		ref Vector4 reference21 = ref _E00D[num4];
		reference18 = (reference19 = (reference20 = (reference21 = new Vector4(_E007 * num7, _E001.AxisShift, _E001.RandomShift.x, _E001.RandomShift.y))));
	}

	private void _E002(ref int _E000, Transform _E001, Vector2 _E002, Vector3[] _E003, Vector3[] _E004, Vector2[] _E005, Vector2[] _E006, Color32[] _E007, Vector4[] _E008)
	{
		Vector3 vector = ((!(_E001 == base.transform)) ? (_E5BB._E00C(_E001, base.transform) * Vector3.down) : Vector3.down);
		Vector3 vector2 = ((!(_E001 == base.transform)) ? _E5BB._E00B(_E001, base.transform) : Vector3.zero);
		float num = float.PositiveInfinity;
		float num2 = float.NegativeInfinity;
		Particle[] particles = Particles;
		foreach (Particle particle in particles)
		{
			num = Mathf.Min(num, particle.Position);
			num2 = Mathf.Max(num2, particle.Position);
		}
		Vector2 vector3 = new Vector2(num, 1f / (num2 - num));
		float num3 = JetBounds.z - JetBounds.y;
		byte b = (byte)(UnityEngine.Random.value * 255f);
		Particle[] particles2 = Particles;
		foreach (Particle particle2 in particles2)
		{
			this._E001(ref _E000, particle2, vector, vector2, _E002, vector3, b, num3, _E003, _E004, _E005, _E006, _E007, _E008);
		}
	}

	public static Transform _E003(MuzzleJet[] _E000, Transform _E001, Material _E002, Vector2 _E003)
	{
		int num = 0;
		foreach (MuzzleJet muzzleJet in _E000)
		{
			num += muzzleJet.Particles.Length;
		}
		int num2 = num << 2;
		Vector3[] array = new Vector3[num2];
		Vector3[] array2 = new Vector3[num2];
		Vector4[] array3 = new Vector4[num2];
		Vector2[] array4 = new Vector2[num2];
		Vector2[] array5 = new Vector2[num2];
		Color32[] array6 = new Color32[num2];
		int[] array7 = new int[num * 6];
		int j = 0;
		int num3 = 0;
		for (; j < num; j++)
		{
			int num4 = j << 2;
			array7[num3++] = num4;
			array7[num3++] = num4 + 1;
			array7[num3++] = num4 + 2;
			array7[num3++] = num4 + 2;
			array7[num3++] = num4 + 3;
			array7[num3++] = num4;
		}
		int k = 0;
		int num5 = 0;
		for (; k < _E000.Length; k++)
		{
			_E000[k]._E002(ref num5, _E001, _E003, array, array2, array4, array5, array6, array3);
		}
		Transform transform = _E001.FindChild(_E914._E000(91731));
		if (transform == null)
		{
			GameObject gameObject = new GameObject(_E914._E000(91731), typeof(MeshFilter), typeof(MeshRenderer));
			gameObject.hideFlags = HideFlags.DontSave;
			transform = gameObject.transform;
			transform.parent = _E001;
			transform.localPosition = Vector2.zero;
			transform.localRotation = Quaternion.identity;
			Mesh mesh = new Mesh();
			mesh.vertices = array;
			mesh.normals = array2;
			mesh.uv = array4;
			mesh.uv2 = array5;
			mesh.triangles = array7;
			mesh.colors32 = array6;
			mesh.tangents = array3;
			Mesh mesh2 = mesh;
			mesh2.MarkDynamic();
			gameObject.GetComponent<MeshFilter>().mesh = mesh2;
			gameObject.GetComponent<Renderer>().material = _E002;
		}
		else
		{
			Mesh mesh3 = transform.GetComponent<MeshFilter>().sharedMesh;
			if (mesh3 == null)
			{
				mesh3 = new Mesh();
				mesh3.MarkDynamic();
				transform.GetComponent<MeshFilter>().mesh = mesh3;
			}
			else
			{
				mesh3.Clear();
			}
			mesh3.vertices = array;
			mesh3.normals = array2;
			mesh3.uv = array4;
			mesh3.uv2 = array5;
			mesh3.triangles = array7;
			mesh3.colors32 = array6;
			mesh3.tangents = array3;
			transform.GetComponent<Renderer>().material = _E002;
		}
		return transform;
	}
}
