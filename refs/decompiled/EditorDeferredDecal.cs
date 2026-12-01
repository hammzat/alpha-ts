using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
public class EditorDeferredDecal : MonoBehaviour
{
	[HideInInspector]
	public Vector2 LowerLeftPixel = Vector2.zero;

	[HideInInspector]
	public Vector2 UpperRightPixel = Vector2.zero;

	[SerializeField]
	public Material _material;

	[SerializeField]
	private int _decalQueue;

	[Range(-1f, 1f)]
	[SerializeField]
	private float _normalClip = 0.8f;

	[SerializeField]
	private float _normalAlphaFadeoff = 10f;

	[Range(0f, 1f)]
	[SerializeField]
	private float _edgeClip;

	[SerializeField]
	private float _edgeAlphaFadeoff = 1f;

	[SerializeField]
	private float _cullDistance = 80f;

	private Matrix4x4 m__E000 = Matrix4x4.identity;

	private Vector3 m__E001 = Vector3.zero;

	private float m__E002;

	private Action<EditorDeferredDecal> m__E003;

	private Action m__E004;

	private Vector3 m__E005;

	private Quaternion m__E006;

	private Vector3 m__E007;

	private static int[] m__E008;

	private static Vector3[] _E009;

	private readonly Vector4[] _E00A = new Vector4[24];

	private readonly Vector2[] _E00B = new Vector2[24];

	private readonly Vector2[] _E00C = new Vector2[24];

	private Mesh _E00D;

	private static Action<EditorDeferredDecal> _E00E;

	private static Action<EditorDeferredDecal> _E00F;

	[CompilerGenerated]
	private int _E010;

	[CompilerGenerated]
	private Texture2D _E011;

	[CompilerGenerated]
	private float _E012;

	[CompilerGenerated]
	private int _E013;

	public int DecalQueue => _decalQueue;

	public Material DecalMaterial
	{
		get
		{
			return _material;
		}
		private set
		{
			_material = value;
		}
	}

	public Mesh DecalMesh => _E00D;

	public Matrix4x4 ModelMatrix => this.m__E000;

	public Vector3 DecalPosition => this.m__E001;

	public Vector3 Position => base.transform.position;

	public float CullDistanceSqr => this.m__E002;

	public int CullingGroupSphereIndex
	{
		[CompilerGenerated]
		get
		{
			return _E010;
		}
		[CompilerGenerated]
		private set
		{
			_E010 = value;
		}
	}

	public Texture2D Tex
	{
		[CompilerGenerated]
		get
		{
			return _E011;
		}
		[CompilerGenerated]
		private set
		{
			_E011 = value;
		}
	}

	public float SphereRadii
	{
		[CompilerGenerated]
		get
		{
			return _E012;
		}
		[CompilerGenerated]
		private set
		{
			_E012 = value;
		}
	}

	public int Index
	{
		[CompilerGenerated]
		get
		{
			return _E013;
		}
		[CompilerGenerated]
		private set
		{
			_E013 = value;
		}
	}

	public static event Action<EditorDeferredDecal> _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_E00E = (Action<EditorDeferredDecal>)Delegate.Combine(_E00E, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_E00E = (Action<EditorDeferredDecal>)Delegate.Remove(_E00E, value);
		}
	}

	public static event Action<EditorDeferredDecal> _E001
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_E00F = (Action<EditorDeferredDecal>)Delegate.Combine(_E00F, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_E00F = (Action<EditorDeferredDecal>)Delegate.Remove(_E00F, value);
		}
	}

	static EditorDeferredDecal()
	{
		EditorDeferredDecal.m__E008 = new int[36]
		{
			3, 1, 0, 3, 2, 1, 7, 5, 4, 7,
			6, 5, 11, 9, 8, 11, 10, 9, 15, 13,
			12, 15, 14, 13, 19, 17, 16, 19, 18, 17,
			23, 21, 20, 23, 22, 21
		};
		_E009 = new Vector3[24]
		{
			new Vector3(-0.5f, -0.5f, 0.5f),
			new Vector3(0.5f, -0.5f, 0.5f),
			new Vector3(0.5f, -0.5f, -0.5f),
			new Vector3(-0.5f, -0.5f, -0.5f),
			new Vector3(-0.5f, 0.5f, -0.5f),
			new Vector3(-0.5f, 0.5f, 0.5f),
			new Vector3(-0.5f, -0.5f, 0.5f),
			new Vector3(-0.5f, -0.5f, -0.5f),
			new Vector3(-0.5f, 0.5f, 0.5f),
			new Vector3(0.5f, 0.5f, 0.5f),
			new Vector3(0.5f, -0.5f, 0.5f),
			new Vector3(-0.5f, -0.5f, 0.5f),
			new Vector3(0.5f, 0.5f, -0.5f),
			new Vector3(-0.5f, 0.5f, -0.5f),
			new Vector3(-0.5f, -0.5f, -0.5f),
			new Vector3(0.5f, -0.5f, -0.5f),
			new Vector3(0.5f, 0.5f, 0.5f),
			new Vector3(0.5f, 0.5f, -0.5f),
			new Vector3(0.5f, -0.5f, -0.5f),
			new Vector3(0.5f, -0.5f, 0.5f),
			new Vector3(-0.5f, 0.5f, -0.5f),
			new Vector3(0.5f, 0.5f, -0.5f),
			new Vector3(0.5f, 0.5f, 0.5f),
			new Vector3(-0.5f, 0.5f, 0.5f)
		};
	}

	private void OnEnable()
	{
		Start();
	}

	public void Start()
	{
		this.m__E002 = _cullDistance * _cullDistance;
		if (_E00E != null)
		{
			_E00E(this);
		}
		if (_E00D == null)
		{
			_E000();
			this.m__E000 = base.transform.localToWorldMatrix;
			this.m__E001 = base.transform.position;
		}
		if ((double)(UpperRightPixel - LowerLeftPixel).sqrMagnitude < 0.0001)
		{
			UpperRightPixel = new Vector2(Tex.width - 1, Tex.height - 1);
			LowerLeftPixel = Vector2.zero;
		}
	}

	private void _E000()
	{
		_E00D = new Mesh();
		_E00D.vertices = _E009;
		_E00D.triangles = EditorDeferredDecal.m__E008;
		_E001(_E00A);
		_E00D.tangents = _E00A;
		_E002(_E00B);
		_E00D.uv = _E00B;
		_E003(_E00C);
		_E00D.uv2 = _E00C;
	}

	private void _E001(Vector4[] _E000)
	{
		Tex = _material.GetTexture(_E914._E000(20220)) as Texture2D;
		int width = Tex.width;
		int height = Tex.height;
		Vector4 vector = new Vector4(LowerLeftPixel.x / (float)width, LowerLeftPixel.y / (float)height, UpperRightPixel.x / (float)width, UpperRightPixel.y / (float)height);
		for (int i = 0; i < 24; i++)
		{
			_E000[i] = vector;
		}
	}

	private void _E002(Vector2[] _E000)
	{
		Vector2 vector = new Vector2(_normalClip, _normalAlphaFadeoff);
		for (int i = 0; i < 24; i++)
		{
			_E000[i] = vector;
		}
	}

	private void _E003(Vector2[] _E000)
	{
		Vector2 vector = new Vector2(_edgeClip * 0.5f, _edgeAlphaFadeoff);
		for (int i = 0; i < 24; i++)
		{
			_E000[i] = vector;
		}
	}

	public void _E004(Action<EditorDeferredDecal> _E000, Action _E001, int _E002)
	{
		SphereRadii = Mathf.Sqrt(Vector3.Dot(base.transform.lossyScale, base.transform.lossyScale)) * 0.5f;
		Index = _E002;
	}

	public void _E005()
	{
	}

	private void OnDisable()
	{
		if (_E00F != null)
		{
			_E00F(this);
		}
	}

	private void OnDestroy()
	{
	}

	private void OnDrawGizmosSelected()
	{
		Matrix4x4 matrix = Gizmos.matrix;
		Gizmos.matrix = base.transform.localToWorldMatrix;
		Gizmos.color = new Color(0f, 0.8f, 0.3f, 0.1f);
		Gizmos.DrawCube(Vector3.zero, Vector3.one);
		Gizmos.matrix = matrix;
	}

	private void OnDrawGizmos()
	{
		Gizmos.DrawIcon(base.transform.position, _E914._E000(93218));
	}

	[ContextMenu("ManualRegister")]
	private void _E006()
	{
		if (_E00E != null)
		{
			_E00E(this);
		}
	}

	[ContextMenu("CheckMesh")]
	private void _E007()
	{
		GameObject gameObject = new GameObject(_E914._E000(93225));
		gameObject.transform.position = base.transform.position;
		gameObject.transform.rotation = base.transform.rotation;
		Material material = new Material(Shader.Find(_E914._E000(47199)));
		material.hideFlags = HideFlags.HideAndDontSave;
		MeshFilter meshFilter = gameObject.AddComponent<MeshFilter>();
		meshFilter.sharedMesh = _E00D;
		MeshRenderer meshRenderer = gameObject.AddComponent<MeshRenderer>();
		meshRenderer.sharedMaterial = material;
		gameObject.transform.parent = base.gameObject.transform;
	}

	public static void _E008(Vector3[] _E000)
	{
		Vector3 vector = -Vector3.right - Vector3.up + Vector3.forward;
		Vector3 vector2 = Vector3.right - Vector3.up + Vector3.forward;
		Vector3 vector3 = Vector3.right - Vector3.up - Vector3.forward;
		Vector3 vector4 = -Vector3.right - Vector3.up - Vector3.forward;
		Vector3 vector5 = -Vector3.right + Vector3.up + Vector3.forward;
		Vector3 vector6 = Vector3.right + Vector3.up + Vector3.forward;
		Vector3 vector7 = Vector3.right + Vector3.up - Vector3.forward;
		Vector3 vector8 = -Vector3.right + Vector3.up - Vector3.forward;
		_E000[0] = vector;
		_E000[1] = vector2;
		_E000[2] = vector3;
		_E000[3] = vector4;
		_E000[4] = vector8;
		_E000[5] = vector5;
		_E000[6] = vector;
		_E000[7] = vector4;
		_E000[8] = vector5;
		_E000[9] = vector6;
		_E000[10] = vector2;
		_E000[11] = vector;
		_E000[12] = vector7;
		_E000[13] = vector8;
		_E000[14] = vector4;
		_E000[15] = vector3;
		_E000[16] = vector6;
		_E000[17] = vector7;
		_E000[18] = vector3;
		_E000[19] = vector2;
		_E000[20] = vector8;
		_E000[21] = vector7;
		_E000[22] = vector6;
		_E000[23] = vector5;
	}
}
