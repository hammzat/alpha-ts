using System;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public class AdvancedLight : MonoBehaviour, _E86D
{
	public enum LightTypeEnum
	{
		Point,
		Directional
	}

	public enum ShadingTypeEnum
	{
		Diffuse,
		Specular,
		DiffuseAndSpecular
	}

	public Shader Shader;

	public LightTypeEnum LightType;

	public Mesh Mesh;

	public int SubMesh;

	public Transform LightPosition;

	[ColorUsage(false, true, -128f, 128f, 0.125f, 3f)]
	public Color Color;

	public float Radius;

	public ShadingTypeEnum ShadingType;

	public bool ShowDebugShapes;

	public Transform CubeControlHelper;

	public bool FullScreen;

	[HideInInspector]
	public Vector3 CubeScale = _E00A;

	[HideInInspector]
	public Vector3 CubeShift = _E00B;

	private Material m__E000;

	private Transform m__E001;

	private Transform m__E002;

	private int _E003;

	private int _E004;

	private int _E005;

	private int _E006;

	private int _E007;

	private int _E008;

	private float _E009;

	private static readonly Vector3 _E00A = Vector3.one;

	private static readonly Vector3 _E00B = Vector3.zero;

	private void _E000()
	{
		if (Shader == null)
		{
			throw new NullReferenceException(base.name + _E914._E000(90168));
		}
		if (Mesh == null)
		{
			throw new NullReferenceException(base.name + _E914._E000(90137));
		}
		if (this.m__E000 == null)
		{
			this.m__E000 = new Material(Shader);
		}
		this.m__E000.SetColor(_E914._E000(18332), Color);
		Radius = Mathf.Max(Radius, 0f);
		this.m__E000.SetFloat(_E914._E000(90356), 1f / (Radius * Radius));
		_E002(this.m__E000, ShadingType);
		_E002(this.m__E000, LightType);
		this.m__E000.SetFloat(_E914._E000(90343), FullScreen ? 1 : 0);
		this.m__E001 = base.transform;
		this.m__E002 = ((!(LightPosition != null)) ? this.m__E001 : LightPosition);
		_E003 = Shader.PropertyToID(_E914._E000(22540));
		_E004 = Shader.PropertyToID(_E914._E000(90323));
		_E005 = Shader.PropertyToID(_E914._E000(92499));
		_E006 = Shader.PropertyToID(_E914._E000(92505));
		_E007 = Shader.PropertyToID(_E914._E000(18332));
		_E008 = Shader.PropertyToID(_E914._E000(90356));
		_E001();
	}

	private void Update()
	{
		this.m__E000.SetColor(_E007, Color);
		if (_E009 != Radius)
		{
			_E009 = Radius;
			Radius = Mathf.Max(Radius, 0f);
			this.m__E000.SetFloat(_E008, 1f / (Radius * Radius));
		}
		_E001();
	}

	private void _E001()
	{
		if (CubeControlHelper != null && !FullScreen)
		{
			CubeScale = CubeControlHelper.localScale;
			CubeShift = CubeControlHelper.localPosition;
			CubeControlHelper.localRotation = Quaternion.identity;
		}
		else
		{
			CubeScale = _E00A;
			CubeShift = _E00B;
		}
		this.m__E000.SetVector(_E914._E000(90307), CubeScale);
		this.m__E000.SetVector(_E914._E000(90290), CubeShift);
	}

	public static void _E002(Material _E000, Enum _E001)
	{
		string[] names = Enum.GetNames(_E001.GetType());
		string text = _E001.ToString();
		string[] array = names;
		foreach (string text2 in array)
		{
			if (text2 == text)
			{
				_E000.EnableKeyword(text2.ToUpper());
			}
			else
			{
				_E000.DisableKeyword(text2.ToUpper());
			}
		}
	}

	private void OnValidate()
	{
		_E000();
	}

	private void Start()
	{
		_E000();
		LightManager.Add(this);
	}

	private void OnEnable()
	{
		_E000();
		LightManager.Add(this);
	}

	private void OnDisable()
	{
		LightManager._E000(this);
	}

	private void OnDestroy()
	{
		OnDisable();
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawIcon(base.transform.position, (!_E5BD.True) ? _E914._E000(90257) : _E914._E000(90273), allowScaling: true);
	}

	private void OnDrawGizmosSelected()
	{
		if (ShowDebugShapes)
		{
			Gizmos.DrawWireMesh(Mesh, SubMesh, this.m__E001.position, this.m__E001.rotation, this.m__E001.lossyScale);
			Gizmos.DrawWireSphere(this.m__E002.position, Radius);
			Gizmos.color = new Color(0f, 1f, 0f, 0.1f);
			Gizmos.DrawMesh(Mesh, SubMesh, this.m__E001.position, this.m__E001.rotation, this.m__E001.lossyScale);
			Gizmos.matrix = base.transform.localToWorldMatrix;
			Gizmos.color = Color.yellow;
			Gizmos.DrawWireCube(CubeShift, CubeScale);
		}
	}

	public void _E2D7(CommandBuffer _E000, Plane[] _E001, Camera _E002)
	{
		Bounds bounds = Mesh.bounds;
		bounds.extents = Vector3.Scale(bounds.extents, base.transform.localScale);
		bounds.center += base.transform.position;
		if (GeometryUtility.TestPlanesAABB(_E001, bounds) || FullScreen)
		{
			BlendMode blendMode = (_E002.hdr ? BlendMode.One : BlendMode.DstColor);
			BlendMode blendMode2 = (_E002.hdr ? BlendMode.One : BlendMode.Zero);
			_E000.SetGlobalFloat(_E005, (float)blendMode);
			_E000.SetGlobalFloat(_E006, (float)blendMode2);
			this.m__E000.SetVector(_E003, this.m__E002.position);
			this.m__E000.SetVector(_E004, this.m__E002.forward);
			_E000.DrawMesh(Mesh, base.transform.localToWorldMatrix, this.m__E000, SubMesh, 0);
		}
	}
}
