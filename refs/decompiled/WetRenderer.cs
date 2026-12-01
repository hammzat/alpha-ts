using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public class WetRenderer : MonoBehaviour
{
	public enum StencilType
	{
		Static,
		Characters,
		Hands
	}

	public Shader WetShader;

	public StencilType Stencil;

	[Range(0f, 1f)]
	public float Intensity;

	public Color DiffuseColor;

	public Color SpecColor;

	[Range(1E-05f, 0.1f)]
	public float FadeLength;

	public float Bias;

	private Material m__E000;

	private int m__E001;

	private int m__E002;

	private int m__E003;

	private int _E004;

	private int _E005;

	private Mesh _E006;

	private readonly RenderTargetIdentifier[] _E007 = new RenderTargetIdentifier[2]
	{
		BuiltinRenderTextureType.GBuffer0,
		BuiltinRenderTextureType.GBuffer1
	};

	private readonly _E8C9 _E008 = new _E8C9(_E914._E000(98076), CameraEvent.BeforeReflections);

	private void Awake()
	{
		_E006 = _E003();
		this.m__E001 = Shader.PropertyToID(_E914._E000(98052));
		this.m__E002 = Shader.PropertyToID(_E914._E000(98303));
		this.m__E003 = Shader.PropertyToID(_E914._E000(98263));
		_E004 = Shader.PropertyToID(_E914._E000(98250));
		_E005 = Shader.PropertyToID(_E914._E000(98209));
		_E008._E002();
		_E001();
	}

	[ContextMenu("Check")]
	private void _E000()
	{
		Light[] array = Object.FindObjectsOfType<Light>();
		Light[] array2 = array;
		foreach (Light light in array2)
		{
			if (light.cullingMask != -1)
			{
				Debug.Log(light.gameObject.name, light.gameObject);
			}
		}
	}

	private void Update()
	{
		Shader.SetGlobalFloat(this.m__E001, Intensity);
	}

	private void OnRenderObject()
	{
		Camera current = Camera.current;
		if ((bool)current && _E008.OnRenderObject(out var buffer))
		{
			buffer.SetRenderTarget(_E007, BuiltinRenderTextureType.CameraTarget);
			buffer.DrawMesh(_E006, Matrix4x4.identity, _E002());
		}
	}

	private void OnValidate()
	{
		_E001();
	}

	public void _E001()
	{
		Material material = _E002();
		material.SetInt(_E914._E000(92487), (int)Stencil);
		Shader.SetGlobalFloat(this.m__E001, Intensity);
		Shader.SetGlobalColor(this.m__E002, DiffuseColor);
		Shader.SetGlobalColor(this.m__E003, SpecColor);
		Shader.SetGlobalFloat(_E004, 1f / FadeLength);
		Shader.SetGlobalFloat(_E005, Bias + FadeLength);
	}

	private Material _E002()
	{
		if (this.m__E000 != null)
		{
			return this.m__E000;
		}
		this.m__E000 = new Material(WetShader);
		return this.m__E000;
	}

	private static Mesh _E003()
	{
		Vector3[] vertices = new Vector3[4]
		{
			new Vector3(-1f, -1f, -0.1f),
			new Vector3(-1f, 1f, -0.1f),
			new Vector3(1f, 1f, -0.1f),
			new Vector3(1f, -1f, -0.1f)
		};
		int[] triangles = new int[6] { 0, 2, 1, 0, 3, 2 };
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
}
