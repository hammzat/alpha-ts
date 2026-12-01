using UnityEngine;
using UnityEngine.Rendering;

[DisallowMultipleComponent]
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class SSAOMask : MonoBehaviour
{
	[SerializeField]
	private Shader _maskShader;

	private static Mesh m__E000;

	private static readonly Matrix4x4 m__E001;

	private Camera _E002;

	private CameraEvent _E003 = CameraEvent.BeforeLighting;

	private CommandBuffer _E004;

	private RenderTexture _E005;

	private Material _E006;

	private int _E007;

	private int _E008;

	static SSAOMask()
	{
		SSAOMask.m__E001 = Matrix4x4.identity;
	}

	private void Awake()
	{
		if (SSAOMask.m__E000 == null)
		{
			SSAOMask.m__E000 = _E001();
		}
		if (_maskShader == null)
		{
			_maskShader = Shader.Find(_E914._E000(91802));
		}
		_E004 = new CommandBuffer();
		_E004.name = _E914._E000(91786);
		_E002 = GetComponent<Camera>();
		_E002.AddCommandBuffer(_E003, _E004);
		_E006 = new Material(_maskShader);
		_E000();
	}

	private void _E000()
	{
		_E004.Clear();
		_E005 = new RenderTexture(_E002.pixelWidth, _E002.pixelHeight, 24);
		_E004.SetRenderTarget(_E005, BuiltinRenderTextureType.CurrentActive);
		_E004.ClearRenderTarget(clearDepth: false, clearColor: true, Color.white);
		_E004.DrawMesh(SSAOMask.m__E000, SSAOMask.m__E001, _E006);
		Shader.SetGlobalTexture(_E914._E000(92016), _E005);
	}

	private void OnPreCull()
	{
		if (_E002 != null && (_E002.pixelHeight != _E007 || _E002.pixelWidth != _E008))
		{
			_E007 = _E002.pixelHeight;
			_E008 = _E002.pixelWidth;
			_E005 = new RenderTexture(_E008, _E007, 0);
			_E000();
		}
	}

	private void OnDestroy()
	{
		if (_E004 != null)
		{
			_E002.RemoveCommandBuffer(_E003, _E004);
		}
	}

	public static Mesh _E001()
	{
		float z = 0.1f;
		Vector3[] vertices = new Vector3[4]
		{
			new Vector3(-1f, -1f, z),
			new Vector3(1f, -1f, z),
			new Vector3(-1f, 1f, z),
			new Vector3(1f, 1f, z)
		};
		Vector2[] uv = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(0f, 1f),
			new Vector2(1f, 1f)
		};
		int[] triangles = new int[6] { 0, 1, 3, 3, 2, 0 };
		Mesh mesh = new Mesh();
		mesh.vertices = vertices;
		mesh.uv = uv;
		mesh.triangles = triangles;
		Mesh mesh2 = mesh;
		mesh2.RecalculateBounds();
		mesh2.name = _E914._E000(92420);
		return mesh2;
	}
}
