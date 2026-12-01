using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

public class WetSurfaces : MonoBehaviour
{
	[SerializeField]
	private Material _material;

	[SerializeField]
	private DepthPhotograper _depthPhotograper;

	[SerializeField]
	[Range(0f, 1f)]
	private float _intensity = 1f;

	private Camera m__E000;

	private MeshRenderer m__E001;

	private MeshFilter m__E002;

	private Material _E003;

	private bool _E004;

	public float Intensity
	{
		get
		{
			return _intensity;
		}
		set
		{
			_intensity = Mathf.Clamp01(value);
		}
	}

	private void Awake()
	{
		this.m__E002 = base.gameObject.AddComponent<MeshFilter>();
		this.m__E000 = Camera.main;
		this.m__E001 = base.gameObject.AddComponent<MeshRenderer>();
		this.m__E001.enabled = false;
		this.m__E001.shadowCastingMode = ShadowCastingMode.Off;
		this.m__E001.receiveShadows = false;
		this.m__E002.sharedMesh = _E001();
		_E003 = _material;
		this.m__E001.sharedMaterial = _E003;
		DepthPhotograper._E000 += delegate
		{
			_E004 = true;
		};
	}

	private void Update()
	{
		if (_E004)
		{
			if (!(Math.Abs(_intensity) > Mathf.Epsilon))
			{
				this.m__E001.enabled = false;
				return;
			}
			this.m__E001.enabled = true;
			_E000();
		}
	}

	private void _E000()
	{
		_E003.SetFloat(_E914._E000(62500), _intensity);
		float nearClipPlane = this.m__E000.nearClipPlane;
		float farClipPlane = this.m__E000.farClipPlane;
		float fieldOfView = this.m__E000.fieldOfView;
		float aspect = this.m__E000.aspect;
		Vector3 position = this.m__E000.transform.position;
		Vector3 forward = this.m__E000.transform.forward;
		Vector3 right = this.m__E000.transform.right;
		Vector3 up = this.m__E000.transform.up;
		Matrix4x4 identity = Matrix4x4.identity;
		float num = fieldOfView * 0.5f;
		Vector3 vector = right * nearClipPlane * Mathf.Tan(num * ((float)Math.PI / 180f)) * aspect;
		Vector3 vector2 = up * nearClipPlane * Mathf.Tan(num * ((float)Math.PI / 180f));
		Vector3 vector3 = forward * nearClipPlane - vector + vector2;
		float num2 = vector3.magnitude * farClipPlane / nearClipPlane;
		vector3.Normalize();
		vector3 *= num2;
		Vector3 vector4 = forward * nearClipPlane + vector + vector2;
		vector4.Normalize();
		vector4 *= num2;
		Vector3 vector5 = forward * nearClipPlane + vector - vector2;
		vector5.Normalize();
		vector5 *= num2;
		Vector3 vector6 = forward * nearClipPlane - vector - vector2;
		vector6.Normalize();
		vector6 *= num2;
		identity.SetRow(0, vector3);
		identity.SetRow(1, vector4);
		identity.SetRow(2, vector5);
		identity.SetRow(3, vector6);
		_E003.SetMatrix(_E914._E000(98084), identity);
		_E003.SetVector(_E914._E000(98068), position);
	}

	private Mesh _E001()
	{
		Vector3[] vertices = new Vector3[4]
		{
			new Vector3(-1f, -1f),
			new Vector3(-1f, 1f),
			new Vector3(1f, 1f),
			new Vector3(1f, -1f)
		};
		int[] triangles = new int[6] { 0, 1, 2, 0, 2, 3 };
		Vector2[] uv = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(3f, 0f),
			new Vector2(2f, 0f),
			new Vector2(1f, 0f)
		};
		Mesh mesh = new Mesh();
		mesh.vertices = vertices;
		mesh.uv = uv;
		mesh.triangles = triangles;
		Bounds bounds = new Bounds(Vector3.zero, Vector3.one * 2.1474836E+09f);
		mesh.bounds = bounds;
		mesh.Optimize();
		return mesh;
	}

	[CompilerGenerated]
	private void _E002()
	{
		_E004 = true;
	}
}
