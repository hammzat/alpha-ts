using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(MeshRenderer))]
[ExecuteInEditMode]
public class LocalDustParticlesParent : MonoBehaviour
{
	public LocalDustParticles[] Childs;

	public float TimeSpeed;

	public float Size;

	public int QuadTileSetSide = 2;

	public float UvTilePadding;

	private Material m__E000;

	private static Vector2 m__E001;

	private Vector3 m__E002 = new Vector3(41.234f, 50.43f, 60.753f);

	public bool Regenerate;

	private float m__E003;

	[CompilerGenerated]
	private static Func<LocalDustParticles, bool> m__E004;

	private void Awake()
	{
		_E001();
	}

	private void OnValidate()
	{
		_E000();
		if (Regenerate)
		{
			Regenerate = false;
			_E001();
		}
	}

	private void _E000()
	{
		QuadTileSetSide = Mathf.Max(1, QuadTileSetSide);
		Size = Mathf.Max(0f, Size);
	}

	public void _E001()
	{
		_E000();
		QuadTileSetSide = Mathf.Max(1, QuadTileSetSide);
		Size = Mathf.Max(0f, Size);
		this.m__E000 = GetComponent<Renderer>().sharedMaterial;
		LocalDustParticlesParent.m__E001 = new Vector2(Size, Size);
		Vector2[][] array = _E005(QuadTileSetSide, QuadTileSetSide, UvTilePadding);
		Childs = _E006(Childs, (LocalDustParticles _E000) => !_E000);
		if (Childs.Length == 0)
		{
			return;
		}
		int num = 0;
		LocalDustParticles[] childs = Childs;
		foreach (LocalDustParticles localDustParticles in childs)
		{
			num += localDustParticles.Count;
		}
		Vector3[] array2 = new Vector3[num << 2];
		Vector4[] array3 = new Vector4[num << 2];
		Vector2[] array4 = new Vector2[num << 2];
		Vector2[] array5 = new Vector2[num << 2];
		Color32[] array6 = new Color32[num << 2];
		int[] array7 = new int[num * 6];
		int num3 = 0;
		Bounds bounds = new Bounds(Childs[0].transform.position, Vector3.zero);
		LocalDustParticles[] childs2 = Childs;
		foreach (LocalDustParticles localDustParticles2 in childs2)
		{
			Transform transform = localDustParticles2.transform;
			Matrix4x4 localToWorldMatrix = transform.localToWorldMatrix;
			float sideSpeed = localDustParticles2.SideSpeed;
			Bounds bounds2 = new Bounds(transform.position, transform.localScale * (1.5f + sideSpeed));
			bounds.Encapsulate(bounds2);
			int count = localDustParticles2.Count;
			Vector2[][] array8 = _E004(LocalDustParticlesParent.m__E001, 6, localDustParticles2.SizeRandomness);
			Color32[] array9 = _E003(localDustParticles2.ParticlesColor, 16, localDustParticles2.AlphaRandomness);
			for (int num5 = 0; num5 < count; num5++)
			{
				_E002(num3++, array7, array2, array4, array5, array3, array6, localToWorldMatrix, sideSpeed, array, array8, array9);
			}
		}
		base.transform.position = Vector3.zero;
		Mesh mesh = new Mesh();
		mesh.vertices = array2;
		mesh.triangles = array7;
		mesh.uv = array4;
		mesh.uv2 = array5;
		mesh.tangents = array3;
		mesh.colors32 = array6;
		mesh.bounds = bounds;
		Mesh mesh2 = mesh;
		GetComponent<MeshFilter>().mesh = mesh2;
	}

	private static void _E002(int _E000, int[] _E001, Vector3[] _E002, Vector2[] _E003, Vector2[] _E004, Vector4[] _E005, Color32[] _E006, Matrix4x4 _E007, float _E008, Vector2[][] _E009, Vector2[][] _E00A, Color32[] _E00B)
	{
		int num = _E000 << 2;
		int num2 = num++;
		int num3 = num++;
		int num4 = num++;
		int num5 = num;
		int num6 = _E000 * 6;
		_E001[num6++] = num2;
		_E001[num6++] = num3;
		_E001[num6++] = num5;
		_E001[num6++] = num5;
		_E001[num6++] = num4;
		_E001[num6] = num2;
		Vector3 vector = _E007.MultiplyPoint(new Vector3(UnityEngine.Random.value - 0.5f, UnityEngine.Random.value - 0.5f, UnityEngine.Random.value - 0.5f));
		ref Vector3 reference = ref _E002[num2];
		ref Vector3 reference2 = ref _E002[num3];
		ref Vector3 reference3 = ref _E002[num4];
		reference = (reference2 = (reference3 = (_E002[num5] = vector)));
		ref Vector4 reference4 = ref _E005[num2];
		ref Vector4 reference5 = ref _E005[num3];
		ref Vector4 reference6 = ref _E005[num4];
		ref Vector4 reference7 = ref _E005[num5];
		reference4 = (reference5 = (reference6 = (reference7 = new Vector4(UnityEngine.Random.value * 3f, UnityEngine.Random.value * 3f, UnityEngine.Random.value * 3f, (0.1f + UnityEngine.Random.value * 0.2f) * _E008))));
		ref Color32 reference8 = ref _E006[num2];
		ref Color32 reference9 = ref _E006[num3];
		ref Color32 reference10 = ref _E006[num4];
		ref Color32 reference11 = ref _E006[num5];
		reference8 = (reference9 = (reference10 = (reference11 = _E00B[UnityEngine.Random.Range(0, _E00B.Length - 1)])));
		Vector2[] array = _E009[UnityEngine.Random.Range(0, _E009.Length - 1)];
		ref Vector2 reference12 = ref _E003[num2];
		reference12 = array[0];
		ref Vector2 reference13 = ref _E003[num3];
		reference13 = array[1];
		ref Vector2 reference14 = ref _E003[num4];
		reference14 = array[2];
		ref Vector2 reference15 = ref _E003[num5];
		reference15 = array[3];
		Vector2[] array2 = _E00A[UnityEngine.Random.Range(0, _E00A.Length - 1)];
		ref Vector2 reference16 = ref _E004[num2];
		reference16 = array2[0];
		ref Vector2 reference17 = ref _E004[num3];
		reference17 = array2[1];
		ref Vector2 reference18 = ref _E004[num4];
		reference18 = array2[2];
		ref Vector2 reference19 = ref _E004[num5];
		reference19 = array2[3];
	}

	private static Color32[] _E003(Color _E000, int _E001, float _E002)
	{
		float min = _E000.a - _E002;
		float max = _E000.a + _E002;
		Color32[] array = new Color32[_E001];
		for (int i = 0; i < _E001; i++)
		{
			_E000.a = UnityEngine.Random.Range(min, max);
			ref Color32 reference = ref array[i];
			reference = _E000;
		}
		return array;
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.white;
		Bounds bounds = GetComponent<MeshFilter>().sharedMesh.bounds;
		Gizmos.DrawWireCube(bounds.center, bounds.size);
	}

	private void OnDrawGizmos()
	{
		float num = (Time.realtimeSinceStartup - this.m__E003) * TimeSpeed;
		this.m__E003 = Time.realtimeSinceStartup;
		float num2 = 0.5f * num;
		this.m__E002 += new Vector3(num, num, num);
		this.m__E002 += new Vector3(1f + Mathf.PerlinNoise(this.m__E002.y, 0.5f), 1f + Mathf.PerlinNoise(this.m__E002.z, 743f), 1f + Mathf.PerlinNoise(this.m__E002.x, -424f)) * num2;
		this.m__E000.SetVector(_E914._E000(93464), new Vector4(this.m__E002.x, this.m__E002.y, this.m__E002.z, 0f));
	}

	private void Update()
	{
		float num = Time.deltaTime * TimeSpeed;
		float num2 = 0.5f * num;
		this.m__E002 += new Vector3(num, num, num);
		this.m__E002 += new Vector3(1f + Mathf.PerlinNoise(this.m__E002.y, 0.5f), 1f + Mathf.PerlinNoise(this.m__E002.z, 743f), 1f + Mathf.PerlinNoise(this.m__E002.x, -424f)) * num2;
		this.m__E000.SetVector(_E914._E000(93464), new Vector4(this.m__E002.x, this.m__E002.y, this.m__E002.z, 0f));
	}

	private static Vector2[][] _E004(Vector2 _E000, int _E001, float _E002)
	{
		Vector2[][] array = new Vector2[_E001][];
		float num = (float)Math.PI * 2f / (float)_E001;
		float num2 = 0f;
		for (int i = 0; i < _E001; i++)
		{
			float num3 = UnityEngine.Random.Range(1f - _E002, 1f + _E002);
			Vector2 vector = new Vector2(Mathf.Sin(num2), Mathf.Cos(num2));
			vector.x *= _E000.x * num3;
			vector.y *= _E000.y * num3;
			Vector2 vector2 = new Vector2(vector.y, 0f - vector.x);
			num2 += num;
			array[i] = new Vector2[4]
			{
				vector,
				-vector2,
				vector2,
				-vector
			};
		}
		return array;
	}

	private static Vector2[][] _E005(int _E000, int _E001, float _E002 = 0f)
	{
		int num = _E000 * _E001;
		Vector2[][] array = new Vector2[num][];
		float num2 = 1f / (float)_E000;
		float num3 = 1f / (float)_E001;
		float num4 = _E002 * num2;
		float num5 = (1f - _E002) * num2;
		float num6 = _E002 * num3;
		float num7 = (1f - _E002) * num3;
		int num8 = 0;
		for (int i = 0; i < _E000; i++)
		{
			for (int j = 0; j < _E001; j++)
			{
				Vector2[] array2 = new Vector2[4];
				float x = (float)i * num2 + num4;
				float x2 = (float)i * num2 + num5;
				float y = (float)j * num3 + num6;
				float y2 = (float)j * num3 + num7;
				ref Vector2 reference = ref array2[0];
				reference = new Vector2(x, y);
				ref Vector2 reference2 = ref array2[1];
				reference2 = new Vector2(x, y2);
				ref Vector2 reference3 = ref array2[2];
				reference3 = new Vector2(x2, y);
				ref Vector2 reference4 = ref array2[3];
				reference4 = new Vector2(x2, y2);
				array[num8++] = array2;
			}
		}
		return array;
	}

	private static _E000[] _E006<_E000>(_E000[] _E000, Func<_E000, bool> _E001)
	{
		LinkedList<_E000> linkedList = new LinkedList<_E000>(_E000);
		for (LinkedListNode<_E000> linkedListNode = linkedList.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			if (_E001(linkedListNode.Value))
			{
				linkedList.Remove(linkedListNode);
			}
		}
		_E000 = new _E000[linkedList.Count];
		linkedList.CopyTo(_E000, 0);
		return _E000;
	}

	private static Texture2D[] _E007(Texture3D _E000)
	{
		Color[] pixels = _E000.GetPixels();
		int width = _E000.width;
		int height = _E000.height;
		int depth = _E000.depth;
		Texture2D[] array = new Texture2D[depth];
		for (int i = 0; i < array.Length; i++)
		{
			Color[] array2 = new Color[width * height];
			int num = array2.Length * i;
			for (int j = 0; j < array2.Length; j++)
			{
				ref Color reference = ref array2[j];
				reference = pixels[j + num];
			}
			array[i] = new Texture2D(width, height, TextureFormat.Alpha8, mipmap: false);
			array[i].SetPixels(array2);
			array[i].Apply();
		}
		return array;
	}

	private static Texture3D _E008(Texture2D[] _E000)
	{
		int width = _E000[0].width;
		int num = width * width;
		int num2 = _E000.Length;
		Color[] array = new Color[num * num2];
		for (int i = 0; i < num2; i++)
		{
			Color[] pixels = _E000[i].GetPixels();
			int num3 = i * num;
			for (int j = 0; j < num; j++)
			{
				ref Color reference = ref array[num3 + j];
				reference = pixels[j];
			}
		}
		Texture3D texture3D = new Texture3D(width, width, num2, TextureFormat.Alpha8, mipmap: false);
		texture3D.SetPixels(array);
		texture3D.Apply();
		return texture3D;
	}

	private static Texture2D _E009(Texture2D _E000, int _E001, int _E002, float _E003, float _E004, float _E005, float _E006)
	{
		Texture2D texture2D = new Texture2D(_E001, _E002, _E000.format, mipmap: false);
		float num = _E004 / (float)_E002;
		float num2 = _E003 / (float)_E001;
		float num3 = (1f - _E004) * 0.5f + _E006;
		float num4 = (1f - _E003) * 0.5f + _E005;
		float num5 = num3;
		for (int i = 0; i < _E002; i++)
		{
			float num6 = num4;
			for (int j = 0; j < _E001; j++)
			{
				Color pixelBilinear = _E000.GetPixelBilinear(num6, num5);
				texture2D.SetPixel(j, i, pixelBilinear);
				num6 += num2;
			}
			num5 += num;
		}
		texture2D.Apply();
		return texture2D;
	}

	private static void _E00A(Texture2D[] _E000, int _E001, int _E002)
	{
		float num = 1f / (float)_E000.Length;
		float num2 = 0f;
		for (int i = 0; i < _E000.Length; i++)
		{
			float num3 = Mathf.Lerp(0.16f, 1f, num2);
			_E000[i] = _E009(_E000[i], _E001, _E002, num3, num3, 0.065f, -0.015f);
			num2 += num;
		}
	}

	[CompilerGenerated]
	private static bool _E00B(LocalDustParticles _E000)
	{
		return !_E000;
	}
}
