using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

[_E0CE(19000)]
[ExecuteInEditMode]
public class AmbientLight : MonoBehaviour
{
	private class _E86A
	{
		public CommandBuffer CbStencil;

		public CommandBuffer CbAmbient;

		public RenderTexture Texture;

		public bool HDR;

		public bool WasRendering;
	}

	[Serializable]
	public class CullingSettings
	{
		public float Distance = 100f;

		public float FadeLength = 5f;

		private float _maxSqrtDistance;

		private float _minSqrtDistance;

		private float _invSqrtDistRange;

		public void Update()
		{
			_maxSqrtDistance = Distance * Distance;
			_minSqrtDistance = (Distance - FadeLength) * (Distance - FadeLength);
			_invSqrtDistRange = 1f / (_minSqrtDistance - _maxSqrtDistance);
		}

		public bool _E000(float _E000, out float _E001)
		{
			if (_E000 > _maxSqrtDistance)
			{
				_E001 = 0f;
				return false;
			}
			if (_E000 < _minSqrtDistance)
			{
				_E001 = 1f;
				return true;
			}
			_E001 = (_E000 - _maxSqrtDistance) * _invSqrtDistRange;
			return true;
		}
	}

	private readonly Dictionary<Camera, _E86A> m__E000 = new Dictionary<Camera, _E86A>();

	public static readonly HashSet<AnalSource> AnalSources = new HashSet<AnalSource>();

	[_E83F("Use method SetSH to set spherical harmonics")]
	public Shader DepthWriteShader;

	public Shader ClearStencilShader;

	public Shader WriteStencilShader;

	public Shader ScreenAmbientShader;

	public Shader AnalSourceShader;

	[Space]
	public float AmbientBlur;

	[Header("Reflections")]
	public float ReflectionIntensity;

	public float RenderDelay = 0.05f;

	public int QubemapResolution = 128;

	public LayerMask CullingMask;

	[Range(0f, 1f)]
	public float ReflectionBottomShade;

	public AnimationCurve _reflectionWettingFunc = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

	private Material m__E001;

	private Material m__E002;

	private Material m__E003;

	private Material m__E004;

	private Material m__E005;

	private static Mesh m__E006;

	private static Mesh m__E007;

	private static readonly Matrix4x4 m__E008;

	private static int m__E009;

	private static int m__E00A;

	private static int m__E00B;

	private static int m__E00C;

	private static int[] _E00D;

	private static int[] _E00E;

	private static int _E00F;

	private readonly List<UnityEngine.Object> _E010 = new List<UnityEngine.Object>();

	private RenderTexture _E011;

	private int _E012 = -1;

	private Camera _E013;

	private float _E014;

	private RenderTexture _E000
	{
		get
		{
			if (_E011 != null)
			{
				return _E011;
			}
			_E011 = new RenderTexture(QubemapResolution, QubemapResolution, 0, RenderTextureFormat.ARGBHalf)
			{
				isCubemap = true,
				useMipMap = true
			};
			_E011.hideFlags = HideFlags.DontSave;
			_E011.generateMips = true;
			Shader.SetGlobalTexture(_E914._E000(90825), _E011);
			return _E011;
		}
	}

	static AmbientLight()
	{
		AmbientLight.m__E008 = Matrix4x4.identity;
	}

	public void _E000(float _E000)
	{
		ReflectionIntensity = _E000;
		float num = _reflectionWettingFunc.Evaluate(RainController.Intensity);
		this.m__E004.SetFloat(_E914._E000(90784), ReflectionIntensity * num);
	}

	public void LateUpdate()
	{
		foreach (KeyValuePair<Camera, _E86A> item in this.m__E000)
		{
			if (!item.Value.WasRendering || !item.Key)
			{
				_E010.Add(item.Key);
				continue;
			}
			item.Value.WasRendering = false;
			_E001(item.Value, item.Key);
		}
		if (_E010.Count > 0)
		{
			foreach (UnityEngine.Object item2 in _E010)
			{
				Camera camera = item2 as Camera;
				if (!(camera == null))
				{
					_E86A obj = this.m__E000[camera];
					this.m__E000.Remove(camera);
					camera.RemoveCommandBuffer(CameraEvent.BeforeLighting, obj.CbAmbient);
					camera.RemoveCommandBuffer(CameraEvent.AfterLighting, obj.CbStencil);
					obj.CbAmbient.Dispose();
					obj.CbStencil.Dispose();
					obj.Texture.Release();
				}
			}
			_E010.Clear();
		}
		if (_E014 < Time.realtimeSinceStartup || RenderDelay == 0f)
		{
			if (_E013 == null)
			{
				_E013 = GetComponent<Camera>();
				if (_E013 == null)
				{
					_E013 = base.gameObject.AddComponent<Camera>();
				}
				_E013.clearFlags = CameraClearFlags.Color;
				_E013.backgroundColor = new Color(0f, 0f, 0f, 1f);
				_E013.renderingPath = RenderingPath.VertexLit;
				_E013.nearClipPlane = 0.1f;
				_E013.farClipPlane = 0.2f;
				_E013.useOcclusionCulling = false;
				_E013.hdr = true;
				_E013.enabled = false;
				_E013.targetTexture = this._E000;
				_E013.cullingMask = CullingMask;
			}
			if (_E012 < 0)
			{
				_E013.RenderToCubemap(this._E000, 63);
			}
			else
			{
				if (_E012 == 6)
				{
					_E012 = 0;
				}
				_E013.RenderToCubemap(this._E000, 1 << _E012);
			}
			Shader.SetGlobalTexture(_E914._E000(90825), this._E000);
			_E014 = Time.realtimeSinceStartup + RenderDelay;
			_E012++;
		}
		if (WeatherController.Instance != null)
		{
			_E007(WeatherController.Instance.TimeOfDayController.SH);
			float num = _reflectionWettingFunc.Evaluate(RainController.Intensity);
			this.m__E004.SetFloat(_E914._E000(90784), ReflectionIntensity * num);
		}
	}

	public void OnRenderObject()
	{
		Camera current = Camera.current;
		if ((bool)current && !(current == _E013))
		{
			if (!AmbientLight.m__E006)
			{
				AmbientLight.m__E006 = _E00A();
				AmbientLight.m__E007 = _E00C();
			}
			if (!this.m__E000.TryGetValue(current, out var value))
			{
				_E86A obj = new _E86A();
				obj.CbStencil = _E8C9._E001(current, CameraEvent.BeforeLighting, _E914._E000(90779));
				obj.CbAmbient = _E8C9._E001(current, CameraEvent.AfterLighting, _E914._E000(90756));
				obj.Texture = _E005(current.pixelWidth, current.pixelHeight);
				value = obj;
				_E002(value, current);
				this.m__E000.Add(current, value);
			}
			if (value.Texture.width != current.pixelWidth || value.Texture.height != current.pixelHeight)
			{
				value.Texture.Release();
				value.Texture = _E005(current.pixelWidth, current.pixelHeight);
				_E002(value, current);
			}
			value.WasRendering = true;
			if (value.HDR != current.hdr)
			{
				value.HDR = current.hdr;
				_E002(value, current);
			}
		}
	}

	private void _E001(_E86A _E000, Camera _E001)
	{
		CommandBuffer cbStencil = _E000.CbStencil;
		cbStencil.Clear();
		cbStencil.Blit(BuiltinRenderTextureType.GBuffer0, _E000.Texture, this.m__E001);
		cbStencil.SetRenderTarget(_E000.Texture);
		cbStencil.SetGlobalTexture(_E914._E000(90997), _E000.Texture);
		cbStencil.ClearRenderTarget(clearDepth: false, clearColor: true, new Color(0f, 0f, 0f, 0f));
		cbStencil.SetGlobalTexture(_E914._E000(90997), _E000.Texture);
		Vector3 position = _E001.transform.position;
		Plane[] array = GeometryUtility.CalculateFrustumPlanes(_E001);
		_E003(cbStencil, position, array);
		_E004(cbStencil, position, array);
	}

	private void _E002(_E86A _E000, Camera _E001)
	{
		if (this.m__E004 == null)
		{
			Debug.Log(_E914._E000(90982));
		}
		CommandBuffer cbAmbient = _E000.CbAmbient;
		cbAmbient.Clear();
		BlendMode blendMode = (_E001.hdr ? BlendMode.One : BlendMode.DstColor);
		BlendMode blendMode2 = (_E001.hdr ? BlendMode.One : BlendMode.Zero);
		cbAmbient.SetGlobalFloat(AmbientLight.m__E00B, (float)blendMode);
		cbAmbient.SetGlobalFloat(AmbientLight.m__E00C, (float)blendMode2);
		cbAmbient.SetRenderTarget(BuiltinRenderTextureType.CurrentActive, BuiltinRenderTextureType.CurrentActive);
		cbAmbient.DrawMesh(AmbientLight.m__E006, Matrix4x4.identity, this.m__E004, 0, 0);
	}

	private void _E003(CommandBuffer _E000, Vector3 _E001, Plane[] _E002)
	{
		foreach (StencilShadow @object in StencilShadow.Objects)
		{
			if (!@object || !@object.gameObject || !@object.isActiveAndEnabled)
			{
				_E010.Add(@object);
				continue;
			}
			if (!@object.Mesh)
			{
				@object.Awake();
			}
			Mesh mesh = @object.Mesh;
			Bounds bounds = mesh.bounds;
			if (GeometryUtility.TestPlanesAABB(_E002, bounds) && @object.Culling._E000((bounds.center - _E001).sqrMagnitude, out var num))
			{
				_E000.DrawMesh(AmbientLight.m__E006, AmbientLight.m__E008, this.m__E002);
				_E000.DrawMesh(mesh, AmbientLight.m__E008, this.m__E003, 0, 0);
				_E000.DrawMesh(mesh, AmbientLight.m__E008, this.m__E003, 0, 1);
				_E000.SetGlobalColor(_E914._E000(90975), @object.Ambient * num);
				_E000.DrawMesh(AmbientLight.m__E006, AmbientLight.m__E008, this.m__E003, 0, 2);
			}
		}
		if (_E010.Count <= 0)
		{
			return;
		}
		foreach (UnityEngine.Object item in _E010)
		{
			StencilShadow stencilShadow = item as StencilShadow;
			if (stencilShadow != null)
			{
				StencilShadow.Objects.Remove(stencilShadow);
			}
		}
		_E010.Clear();
	}

	private void _E004(CommandBuffer _E000, Vector3 _E001, Plane[] _E002)
	{
		foreach (AnalSource analSource in AnalSources)
		{
			if (GeometryUtility.TestPlanesAABB(_E002, analSource.Bounds) && analSource.Culling._E000((analSource.Bounds.center - _E001).sqrMagnitude, out var value))
			{
				bool flag = analSource.Bounds.Contains(_E001);
				CullMode cullMode = (flag ? CullMode.Front : CullMode.Back);
				CompareFunction compareFunction = ((!flag) ? CompareFunction.Less : CompareFunction.Greater);
				_E000.SetGlobalFloat(AmbientLight.m__E009, (float)cullMode);
				_E000.SetGlobalFloat(AmbientLight.m__E00A, (float)compareFunction);
				analSource.MaterialPropertyBlock.SetFloat(_E914._E000(90930), value);
				_E000.DrawMesh(AmbientLight.m__E007, analSource.LocalToWorldMatrix, this.m__E005, 0, analSource.ShaderPath, analSource.MaterialPropertyBlock);
			}
		}
	}

	private static RenderTexture _E005(int _E000, int _E001)
	{
		RenderTexture renderTexture = new RenderTexture(_E000, _E001, 24, RenderTextureFormat.ARGB32);
		renderTexture.filterMode = FilterMode.Point;
		return renderTexture;
	}

	[_E83E]
	private void _E006()
	{
		_E014 = 0f;
		this.m__E001 = new Material(DepthWriteShader);
		this.m__E002 = new Material(ClearStencilShader);
		this.m__E003 = new Material(WriteStencilShader);
		this.m__E004 = new Material(ScreenAmbientShader);
		this.m__E005 = new Material(AnalSourceShader);
		AmbientLight.m__E009 = Shader.PropertyToID(_E914._E000(90941));
		AmbientLight.m__E00A = Shader.PropertyToID(_E914._E000(17682));
		AmbientLight.m__E00B = Shader.PropertyToID(_E914._E000(92499));
		AmbientLight.m__E00C = Shader.PropertyToID(_E914._E000(92505));
		_E00D = new int[3]
		{
			Shader.PropertyToID(_E914._E000(92466)),
			Shader.PropertyToID(_E914._E000(92468)),
			Shader.PropertyToID(_E914._E000(92478))
		};
		_E00E = new int[3]
		{
			Shader.PropertyToID(_E914._E000(92448)),
			Shader.PropertyToID(_E914._E000(92458)),
			Shader.PropertyToID(_E914._E000(92460))
		};
		_E00F = Shader.PropertyToID(_E914._E000(92438));
		this.m__E004.SetFloat(_E914._E000(92441), 1f / AmbientBlur);
		float num = _reflectionWettingFunc.Evaluate(RainController.Intensity);
		this.m__E004.SetFloat(_E914._E000(90784), ReflectionIntensity * num);
		Shader.SetGlobalFloat(_E914._E000(90919), 2f - ReflectionBottomShade);
		foreach (KeyValuePair<Camera, _E86A> item in this.m__E000)
		{
			if ((bool)item.Key)
			{
				_E002(item.Value, item.Key);
			}
		}
	}

	private void OnValidate()
	{
		_E006();
	}

	private void Start()
	{
		_E006();
	}

	private void OnEnable()
	{
		_E006();
	}

	private void OnDisable()
	{
		foreach (KeyValuePair<Camera, _E86A> item in this.m__E000)
		{
			item.Value.CbAmbient.Clear();
			item.Value.CbStencil.Clear();
			item.Value.Texture.Release();
		}
		this.m__E000.Clear();
	}

	public void _E007(SphericalHarmonicsL2 _E000)
	{
		Shader.SetGlobalVector(_E00F, new Vector4(_E000[0, 8], _E000[1, 8], _E000[2, 8], 1f));
		for (int i = 0; i < 3; i++)
		{
			Shader.SetGlobalVector(_E00D[i], new Vector4(_E000[i, 3], _E000[i, 1], _E000[i, 2], _E000[i, 0] - _E000[i, 6]));
			Shader.SetGlobalVector(_E00E[i], new Vector4(_E000[i, 4], _E000[i, 5], _E000[i, 6] * 3f, _E000[i, 7]));
		}
		Color color = _E008(_E000);
		Shader.SetGlobalVector(_E914._E000(90904), new Vector3(color.r, color.g, color.b));
	}

	public Color _E008(SphericalHarmonicsL2 _E000)
	{
		Color result = default(Color);
		for (int i = 0; i < 3; i++)
		{
			result[i] = _E000[i, 1] + (_E000[i, 0] - _E000[i, 6]);
		}
		result += new Color(0f - _E000[0, 8], 0f - _E000[1, 8], 0f - _E000[2, 8]);
		if (QualitySettings.activeColorSpace != ColorSpace.Gamma)
		{
			result = new Color(Mathf.LinearToGammaSpace(result.r), Mathf.LinearToGammaSpace(result.g), Mathf.LinearToGammaSpace(result.b));
		}
		return result;
	}

	public Color _E009(SphericalHarmonicsL2 _E000, Vector3 _E001)
	{
		Vector4 b = new Vector4(_E001.x, _E001.y, _E001.z, 1f);
		Vector3 zero = Vector3.zero;
		for (int i = 0; i < 3; i++)
		{
			zero[i] = Vector4.Dot(new Vector4(_E000[i, 3], _E000[i, 1], _E000[i, 2], _E000[i, 0] - _E000[i, 6]), b);
		}
		Vector4 b2 = new Vector4(b.x * b.y, b.y * b.z, b.z * b.z, b.z * b.x);
		Vector3 zero2 = Vector3.zero;
		for (int j = 0; j < 3; j++)
		{
			zero2[j] = Vector4.Dot(new Vector4(_E000[j, 4], _E000[j, 5], _E000[j, 6] * 3f, _E000[j, 7]), b2);
		}
		float num = b.x * b.x - b.y * b.y;
		Vector3 vector = new Vector3(_E000[0, 8], _E000[1, 8], _E000[2, 8]) * num;
		Vector3 vector2 = zero + zero2 + vector;
		return new Color(vector2.x, vector2.y, vector2.z);
	}

	public static Mesh _E00A()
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

	private static Mesh _E00B()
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

	private static Mesh _E00C()
	{
		float num = 1f;
		Vector3[] vertices = new Vector3[8]
		{
			new Vector3(num, num, 0f - num),
			new Vector3(0f - num, num, 0f - num),
			new Vector3(0f - num, num, num),
			new Vector3(num, num, num),
			new Vector3(num, 0f - num, 0f - num),
			new Vector3(0f - num, 0f - num, 0f - num),
			new Vector3(0f - num, 0f - num, num),
			new Vector3(num, 0f - num, num)
		};
		int[] array = new int[36]
		{
			0, 1, 2, 0, 2, 3, 0, 4, 5, 0,
			5, 1, 1, 5, 6, 1, 6, 2, 2, 6,
			7, 2, 7, 3, 3, 7, 4, 3, 4, 0,
			4, 7, 6, 4, 6, 5
		};
		int[] array2 = new int[array.Length * 0];
		for (int i = 0; i < 0; i++)
		{
			for (int j = 0; j < array.Length; j++)
			{
				int num2 = i * array.Length + j;
				array2[num2] = array[j];
			}
		}
		Mesh mesh = new Mesh();
		mesh.vertices = vertices;
		mesh.triangles = array;
		Mesh mesh2 = mesh;
		mesh2.RecalculateBounds();
		mesh2.name = _E914._E000(90891);
		return mesh2;
	}
}
