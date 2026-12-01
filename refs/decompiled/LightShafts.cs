using System;
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Light))]
public class LightShafts : MonoBehaviour
{
	public LightShaftsShadowmapMode m_ShadowmapMode;

	private LightShaftsShadowmapMode m__E000;

	public Camera[] m_Cameras;

	public Camera m_CurrentCamera;

	private bool m__E001 = true;

	public Vector3 m_Size = new Vector3(10f, 10f, 20f);

	public float m_SpotNear = 0.1f;

	public float m_SpotFar = 1f;

	public LayerMask m_CullingMask = -1;

	public LayerMask m_ColorFilterMask = 0;

	public float m_Brightness = 5f;

	public float m_BrightnessColored = 5f;

	public float m_Extinction = 0.5f;

	public float m_MinDistFromCamera;

	public int m_ShadowmapRes = 1024;

	private Camera m__E002;

	private RenderTexture m__E003;

	public Shader m_DepthShader;

	private RenderTexture m__E004;

	public Shader m_ColorFilterShader;

	public bool m_Colored;

	public float m_ColorBalance = 1f;

	public int m_EpipolarLines = 256;

	public int m_EpipolarSamples = 512;

	private RenderTexture m__E005;

	private RenderTexture m__E006;

	public Shader m_CoordShader;

	private Material m__E007;

	private Camera m__E008;

	private RenderTexture m__E009;

	public Shader m_DepthBreaksShader;

	private Material m__E00A;

	private RenderTexture m__E00B;

	private Material m__E00C;

	public Shader m_RaymarchShader;

	private RenderTexture m__E00D;

	public Shader m_InterpolateAlongRaysShader;

	private Material m__E00E;

	private RenderTexture m__E00F;

	public Shader m_SamplePositionsShader;

	private Material m__E010;

	private bool m__E011;

	public Shader m_FinalInterpolationShader;

	private Material m__E012;

	public float m_DepthThreshold = 0.5f;

	public int m_InterpolationStep = 32;

	public bool m_ShowSamples;

	public bool m_ShowInterpolatedSamples;

	public float m_ShowSamplesBackgroundFade = 0.8f;

	public bool m_AttenuationCurveOn;

	public AnimationCurve m_AttenuationCurve;

	private Texture2D m__E013;

	private Light m__E014;

	private LightType m__E015 = LightType.Directional;

	private bool m__E016;

	private bool m__E017;

	private Mesh m__E018;

	private float m__E019 = -1f;

	private float m__E01A = -1f;

	private float m__E01B = -1f;

	private float m__E01C = -1f;

	public bool directional => this.m__E015 == LightType.Directional;

	public bool spot => this.m__E015 == LightType.Spot;

	private void _E000()
	{
		if (!this.m__E013)
		{
			this.m__E013 = new Texture2D(256, 1, TextureFormat.ARGB32, mipmap: false, linear: true);
			this.m__E013.wrapMode = TextureWrapMode.Clamp;
			this.m__E013.hideFlags = HideFlags.HideAndDontSave;
			if (m_AttenuationCurve == null || m_AttenuationCurve.length == 0)
			{
				m_AttenuationCurve = new AnimationCurve(new Keyframe(0f, 1f), new Keyframe(1f, 1f));
			}
			if ((bool)this.m__E013)
			{
				_E001();
			}
		}
	}

	public void _E001()
	{
		_E000();
		if (m_AttenuationCurve != null)
		{
			for (int i = 0; i < 256; i++)
			{
				float num = Mathf.Clamp(m_AttenuationCurve.Evaluate((float)i / 255f), 0f, 1f);
				this.m__E013.SetPixel(i, 0, new Color(num, num, num, num));
			}
			this.m__E013.Apply();
		}
	}

	private void _E002(ref RenderTexture _E000, int _E001, int _E002, int _E003, RenderTextureFormat _E004, bool _E005 = true)
	{
		if (_E005)
		{
			_E000 = RenderTexture.GetTemporary(_E001, _E002, _E003, _E004);
			return;
		}
		if (_E000 != null)
		{
			if (_E000.width == _E001 && _E000.height == _E002 && _E000.depth == _E003 && _E000.format == _E004)
			{
				return;
			}
			_E000.Release();
			UnityEngine.Object.DestroyImmediate(_E000);
		}
		_E000 = new RenderTexture(_E001, _E002, _E003, _E004);
		_E000.hideFlags = HideFlags.HideAndDontSave;
	}

	private void _E003()
	{
		bool flag = m_ShadowmapMode == LightShaftsShadowmapMode.Dynamic;
		if (flag && m_ShadowmapMode != this.m__E000)
		{
			if ((bool)this.m__E003)
			{
				this.m__E003.Release();
			}
			if ((bool)this.m__E004)
			{
				this.m__E004.Release();
			}
		}
		_E002(ref this.m__E003, m_ShadowmapRes, m_ShadowmapRes, 24, RenderTextureFormat.RFloat, flag);
		this.m__E003.filterMode = FilterMode.Point;
		this.m__E003.wrapMode = TextureWrapMode.Clamp;
		if (m_Colored)
		{
			_E002(ref this.m__E004, m_ShadowmapRes, m_ShadowmapRes, 0, RenderTextureFormat.ARGB32, flag);
		}
		this.m__E000 = m_ShadowmapMode;
	}

	private void _E004()
	{
		if (m_ShadowmapMode != LightShaftsShadowmapMode.Static)
		{
			RenderTexture.ReleaseTemporary(this.m__E003);
			RenderTexture.ReleaseTemporary(this.m__E004);
		}
	}

	private void _E005()
	{
		m_EpipolarLines = ((m_EpipolarLines >= 8) ? m_EpipolarLines : 8);
		m_EpipolarSamples = ((m_EpipolarSamples >= 4) ? m_EpipolarSamples : 4);
		_E002(ref this.m__E005, m_EpipolarSamples, m_EpipolarLines, 0, RenderTextureFormat.RGFloat);
		this.m__E005.filterMode = FilterMode.Point;
		_E002(ref this.m__E006, m_EpipolarSamples, m_EpipolarLines, 0, RenderTextureFormat.RFloat);
		this.m__E006.filterMode = FilterMode.Point;
		_E002(ref this.m__E009, m_EpipolarSamples, m_EpipolarLines, 0, (!this.m__E016) ? RenderTextureFormat.RGFloat : RenderTextureFormat.RGInt);
		this.m__E009.filterMode = FilterMode.Point;
		_E002(ref this.m__E00B, m_EpipolarSamples, m_EpipolarLines, 24, RenderTextureFormat.ARGBFloat);
		this.m__E00B.filterMode = FilterMode.Point;
		_E002(ref this.m__E00D, m_EpipolarSamples, m_EpipolarLines, 0, RenderTextureFormat.ARGBFloat);
		this.m__E00D.filterMode = FilterMode.Point;
	}

	private void _E006(ref Material _E000, Shader _E001)
	{
		if (!_E000 && (bool)_E001)
		{
			_E000 = new Material(_E001);
			_E000.hideFlags = HideFlags.HideAndDontSave;
		}
	}

	private void _E007()
	{
		_E006(ref this.m__E012, m_FinalInterpolationShader);
		_E006(ref this.m__E007, m_CoordShader);
		_E006(ref this.m__E010, m_SamplePositionsShader);
		_E006(ref this.m__E00C, m_RaymarchShader);
		_E006(ref this.m__E00A, m_DepthBreaksShader);
		_E006(ref this.m__E00E, m_InterpolateAlongRaysShader);
	}

	private void _E008()
	{
		if (!this.m__E018)
		{
			this.m__E018 = new Mesh();
			this.m__E018.hideFlags = HideFlags.HideAndDontSave;
		}
		Light light = this.m__E014;
		if (this.m__E019 != m_SpotNear || this.m__E01A != m_SpotFar || this.m__E01B != light.spotAngle || this.m__E01C != light.range)
		{
			float num = light.range * m_SpotFar;
			float num2 = light.range * m_SpotNear;
			float num3 = Mathf.Tan(light.spotAngle * ((float)Math.PI / 180f) * 0.5f);
			float num4 = num * num3;
			float num5 = num2 * num3;
			Vector3[] array = ((this.m__E018.vertices == null || this.m__E018.vertices.Length != 8) ? new Vector3[8] : this.m__E018.vertices);
			ref Vector3 reference = ref array[0];
			reference = new Vector3(0f - num4, 0f - num4, num);
			ref Vector3 reference2 = ref array[1];
			reference2 = new Vector3(num4, 0f - num4, num);
			ref Vector3 reference3 = ref array[2];
			reference3 = new Vector3(num4, num4, num);
			ref Vector3 reference4 = ref array[3];
			reference4 = new Vector3(0f - num4, num4, num);
			ref Vector3 reference5 = ref array[4];
			reference5 = new Vector3(0f - num5, 0f - num5, num2);
			ref Vector3 reference6 = ref array[5];
			reference6 = new Vector3(num5, 0f - num5, num2);
			ref Vector3 reference7 = ref array[6];
			reference7 = new Vector3(num5, num5, num2);
			ref Vector3 reference8 = ref array[7];
			reference8 = new Vector3(0f - num5, num5, num2);
			this.m__E018.vertices = array;
			if (this.m__E018.GetTopology(0) != MeshTopology.Triangles || this.m__E018.triangles == null || this.m__E018.triangles.Length != 36)
			{
				int[] triangles = new int[36]
				{
					0, 1, 2, 0, 2, 3, 6, 5, 4, 7,
					6, 4, 3, 2, 6, 3, 6, 7, 2, 1,
					5, 2, 5, 6, 0, 3, 7, 0, 7, 4,
					5, 1, 0, 5, 0, 4
				};
				this.m__E018.triangles = triangles;
			}
			this.m__E019 = m_SpotNear;
			this.m__E01A = m_SpotFar;
			this.m__E01B = light.spotAngle;
			this.m__E01C = light.range;
		}
	}

	public void _E009()
	{
		if (this.m__E014 == null)
		{
			this.m__E014 = GetComponent<Light>();
		}
		this.m__E015 = this.m__E014.type;
	}

	private bool _E00A(Shader _E000)
	{
		if (!_E000.isSupported)
		{
			Debug.LogError(_E914._E000(18004) + _E000.name + _E914._E000(17990));
			return false;
		}
		return true;
	}

	public bool _E00B()
	{
		this.m__E016 = SystemInfo.graphicsShaderLevel >= 50;
		this.m__E017 = SystemInfo.graphicsShaderLevel >= 30;
		this.m__E017 &= SystemInfo.supportsRenderTextures;
		this.m__E017 &= SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RGFloat);
		this.m__E017 &= SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.RFloat);
		if (!this.m__E017)
		{
			Debug.LogError(_E914._E000(17956));
		}
		bool flag = _E00A(m_DepthShader) && _E00A(m_ColorFilterShader) && _E00A(m_CoordShader) && _E00A(m_DepthBreaksShader) && _E00A(m_RaymarchShader) && _E00A(m_InterpolateAlongRaysShader) && _E00A(m_FinalInterpolationShader);
		if (!flag)
		{
			Debug.LogError(_E914._E000(18100));
		}
		this.m__E017 &= flag;
		this.m__E011 = m_SamplePositionsShader.isSupported;
		return this.m__E017;
	}

	private void _E00C()
	{
		_E009();
		_E007();
		_E005();
		_E000();
		_E008();
	}

	private void _E00D()
	{
		_E004();
		RenderTexture.ReleaseTemporary(this.m__E005);
		RenderTexture.ReleaseTemporary(this.m__E006);
		RenderTexture.ReleaseTemporary(this.m__E009);
		RenderTexture.ReleaseTemporary(this.m__E00B);
		RenderTexture.ReleaseTemporary(this.m__E00D);
	}

	private Bounds _E00E()
	{
		if (directional)
		{
			return new Bounds(new Vector3(0f, 0f, m_Size.z * 0.5f), m_Size);
		}
		Light light = this.m__E014;
		Vector3 center = new Vector3(0f, 0f, light.range * (m_SpotFar + m_SpotNear) * 0.5f);
		float z = (m_SpotFar - m_SpotNear) * light.range;
		float num = Mathf.Tan(light.spotAngle * ((float)Math.PI / 180f) * 0.5f) * m_SpotFar * light.range * 2f;
		return new Bounds(center, new Vector3(num, num, z));
	}

	private Matrix4x4 _E00F()
	{
		Bounds bounds = _E00E();
		Transform transform = base.transform;
		return Matrix4x4.TRS(transform.position + transform.forward * bounds.center.z, transform.rotation, bounds.size);
	}

	private float _E010()
	{
		return (0f - m_SpotNear) / (m_SpotFar - m_SpotNear) - 0.5f;
	}

	private void OnDrawGizmosSelected()
	{
		_E009();
		Gizmos.color = Color.yellow;
		if (directional)
		{
			Gizmos.matrix = _E00F();
			Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
		}
		else if (spot)
		{
			Transform transform = base.transform;
			Light light = this.m__E014;
			Gizmos.matrix = Matrix4x4.TRS(transform.position, transform.rotation, Vector3.one);
			Gizmos.DrawFrustum(transform.position, light.spotAngle, light.range * m_SpotFar, light.range * m_SpotNear, 1f);
		}
	}

	private void _E011(Vector4 _E000)
	{
		for (int i = 0; i < 4; i++)
		{
			if ((i != 0 || !(_E000.y > 1f)) && (i != 1 || !(_E000.x > 1f)) && (i != 2 || !(_E000.y < -1f)) && (i != 3 || !(_E000.x < -1f)))
			{
				float num = (float)i / 2f - 1f;
				float y = num + 0.5f;
				GL.Begin(7);
				GL.Vertex3(-1f, num, 0f);
				GL.Vertex3(1f, num, 0f);
				GL.Vertex3(1f, y, 0f);
				GL.Vertex3(-1f, y, 0f);
				GL.End();
			}
		}
	}

	private void _E012()
	{
		GL.Begin(7);
		GL.TexCoord2(0f, 0f);
		GL.Vertex3(-1f, -1f, 0f);
		GL.TexCoord2(0f, 1f);
		GL.Vertex3(-1f, 1f, 0f);
		GL.TexCoord2(1f, 1f);
		GL.Vertex3(1f, 1f, 0f);
		GL.TexCoord2(1f, 0f);
		GL.Vertex3(1f, -1f, 0f);
		GL.End();
	}

	private void _E013()
	{
		Graphics.DrawMeshNow(this.m__E018, base.transform.position, base.transform.rotation);
	}

	private Vector4 _E014()
	{
		Vector3 position = base.transform.position;
		if (directional)
		{
			position = m_CurrentCamera.transform.position + base.transform.forward;
		}
		Vector3 vector = m_CurrentCamera.WorldToViewportPoint(position);
		return new Vector4(vector.x * 2f - 1f, vector.y * 2f - 1f, 0f, 0f);
	}

	private bool _E015()
	{
		Matrix4x4 worldToProjectionMatrix = m_CurrentCamera.projectionMatrix * m_CurrentCamera.worldToCameraMatrix * base.transform.localToWorldMatrix;
		return GeometryUtility.TestPlanesAABB(GeometryUtility.CalculateFrustumPlanes(worldToProjectionMatrix), _E00E());
	}

	private bool _E016()
	{
		Vector3[] vertices = this.m__E018.vertices;
		float num = m_CurrentCamera.nearClipPlane - 0.001f;
		Transform transform = base.transform;
		for (int i = 0; i < vertices.Length; i++)
		{
			float z = m_CurrentCamera.WorldToViewportPoint(transform.TransformPoint(vertices[i])).z;
			if (z < num)
			{
				return true;
			}
		}
		return false;
	}

	private void _E017(bool _E000, string _E001, string _E002)
	{
		Shader.EnableKeyword((!_E000) ? _E002 : _E001);
		Shader.DisableKeyword((!_E000) ? _E001 : _E002);
	}

	public void _E018()
	{
		this.m__E001 = true;
	}

	private void _E019(out Matrix4x4 _E000, out Vector3 _E001)
	{
		float farClipPlane = m_CurrentCamera.farClipPlane;
		Vector3 position = m_CurrentCamera.transform.position;
		Matrix4x4 inverse = _E00F().inverse;
		Vector2[] array = new Vector2[4]
		{
			new Vector2(0f, 0f),
			new Vector2(1f, 0f),
			new Vector2(1f, 1f),
			new Vector2(0f, 1f)
		};
		_E000 = default(Matrix4x4);
		for (int i = 0; i < 4; i++)
		{
			Vector3 v = m_CurrentCamera.ViewportToWorldPoint(new Vector3(array[i].x, array[i].y, farClipPlane)) - position;
			v = inverse.MultiplyVector(v);
			_E000.SetRow(i, v);
		}
		_E001 = inverse.MultiplyPoint3x4(position);
	}

	private void _E01A(Material _E000)
	{
		_E019(out var matrix, out var vector);
		_E000.SetVector(_E914._E000(18054), vector);
		_E000.SetMatrix(_E914._E000(18294), matrix);
		_E000.SetFloat(_E914._E000(18273), _E010());
	}

	private float _E01B()
	{
		return m_DepthThreshold / m_CurrentCamera.farClipPlane;
	}

	private bool _E01C()
	{
		if (m_Cameras == null)
		{
			return false;
		}
		Camera[] cameras = m_Cameras;
		foreach (Camera camera in cameras)
		{
			if (camera == m_CurrentCamera)
			{
				return true;
			}
		}
		return false;
	}

	public void _E01D()
	{
		if (m_Cameras == null)
		{
			return;
		}
		Camera[] cameras = m_Cameras;
		foreach (Camera camera in cameras)
		{
			if ((bool)camera)
			{
				camera.depthTextureMode |= DepthTextureMode.Depth;
			}
		}
	}

	public void Start()
	{
		_E00B();
		if (m_Cameras == null || m_Cameras.Length == 0)
		{
			m_Cameras = new Camera[1] { Camera.main };
		}
		_E01D();
	}

	private void OnEnable()
	{
		m_Cameras[0] = _E6C3.Camera;
	}

	private void _E01E()
	{
		if (m_ShadowmapMode != LightShaftsShadowmapMode.Static || this.m__E001)
		{
			_E003();
			if (this.m__E002 == null)
			{
				GameObject gameObject = new GameObject(_E914._E000(18284));
				gameObject.AddComponent(typeof(Camera));
				this.m__E002 = gameObject.GetComponent<Camera>();
				gameObject.hideFlags = HideFlags.HideAndDontSave;
				this.m__E002.enabled = false;
				this.m__E002.clearFlags = CameraClearFlags.Color;
			}
			Transform transform = this.m__E002.transform;
			transform.position = base.transform.position;
			transform.rotation = base.transform.rotation;
			if (directional)
			{
				this.m__E002.orthographic = true;
				this.m__E002.nearClipPlane = 0f;
				this.m__E002.farClipPlane = m_Size.z;
				this.m__E002.orthographicSize = m_Size.y * 0.5f;
				this.m__E002.aspect = m_Size.x / m_Size.y;
			}
			else
			{
				this.m__E002.orthographic = false;
				this.m__E002.nearClipPlane = m_SpotNear * this.m__E014.range;
				this.m__E002.farClipPlane = m_SpotFar * this.m__E014.range;
				this.m__E002.fieldOfView = this.m__E014.spotAngle;
				this.m__E002.aspect = 1f;
			}
			this.m__E002.renderingPath = RenderingPath.Forward;
			this.m__E002.targetTexture = this.m__E003;
			this.m__E002.cullingMask = m_CullingMask;
			this.m__E002.backgroundColor = Color.white;
			this.m__E002.RenderWithShader(m_DepthShader, _E914._E000(18767));
			if (m_Colored)
			{
				this.m__E002.targetTexture = this.m__E004;
				this.m__E002.cullingMask = m_ColorFilterMask;
				this.m__E002.backgroundColor = new Color(m_ColorBalance, m_ColorBalance, m_ColorBalance);
				this.m__E002.RenderWithShader(m_ColorFilterShader, string.Empty);
			}
			this.m__E001 = false;
		}
	}

	private void _E01F(int _E000, int _E001, Vector4 _E002)
	{
		_E01A(this.m__E007);
		RenderBuffer[] colorBuffers = new RenderBuffer[2]
		{
			this.m__E005.colorBuffer,
			this.m__E006.colorBuffer
		};
		Graphics.SetRenderTarget(colorBuffers, this.m__E006.depthBuffer);
		this.m__E007.SetVector(_E914._E000(18271), _E002);
		this.m__E007.SetVector(_E914._E000(18245), new Vector4(this.m__E005.width, this.m__E005.height, 1f / (float)this.m__E005.width, 1f / (float)this.m__E005.height));
		this.m__E007.SetVector(_E914._E000(18224), new Vector4(_E000, _E001, 1f / (float)_E000, 1f / (float)_E001));
		this.m__E007.SetPass(0);
		_E012();
	}

	private void _E020(Vector4 _E000)
	{
		Graphics.SetRenderTarget(this.m__E009.colorBuffer, this.m__E00B.depthBuffer);
		if (!this.m__E016 && (Application.platform == RuntimePlatform.WindowsEditor || Application.platform == RuntimePlatform.WindowsPlayer))
		{
			this.m__E00A.SetPass(1);
			_E012();
		}
		else
		{
			GL.Clear(clearDepth: true, clearColor: true, new Color(0f, 0f, 0f, 1f));
		}
		this.m__E00A.SetFloat(_E914._E000(18210), m_InterpolationStep);
		this.m__E00A.SetFloat(_E914._E000(18199), _E01B());
		this.m__E00A.SetTexture(_E914._E000(18183), this.m__E006);
		this.m__E00A.SetVector(_E914._E000(18189), new Vector4(this.m__E006.width, this.m__E006.height, 1f / (float)this.m__E006.width, 1f / (float)this.m__E006.height));
		this.m__E00A.SetPass(0);
		_E011(_E000);
	}

	private void _E021(Vector4 _E000)
	{
		Graphics.SetRenderTarget(this.m__E00D);
		this.m__E00E.SetFloat(_E914._E000(18210), m_InterpolationStep);
		this.m__E00E.SetTexture(_E914._E000(18429), this.m__E009);
		this.m__E00E.SetTexture(_E914._E000(18387), this.m__E00B);
		this.m__E00E.SetVector(_E914._E000(18375), new Vector4(this.m__E00B.width, this.m__E00B.height, 1f / (float)this.m__E00B.width, 1f / (float)this.m__E00B.height));
		this.m__E00E.SetPass(0);
		_E011(_E000);
	}

	private void _E022(int _E000, int _E001, Vector4 _E002)
	{
		this._E002(ref this.m__E00F, _E000, _E001, 0, RenderTextureFormat.ARGB32, _E005: false);
		this.m__E00F.enableRandomWrite = true;
		this.m__E00F.filterMode = FilterMode.Point;
		Graphics.SetRenderTarget(this.m__E00F);
		GL.Clear(clearDepth: false, clearColor: true, new Color(0f, 0f, 0f, 1f));
		Graphics.ClearRandomWriteTargets();
		Graphics.SetRandomWriteTarget(1, this.m__E00F);
		Graphics.SetRenderTarget(this.m__E00B);
		this.m__E010.SetVector(_E914._E000(18365), new Vector4(_E000 - 1, _E001 - 1, 0f, 0f));
		this.m__E010.SetVector(_E914._E000(18245), new Vector4(this.m__E005.width, this.m__E005.height, 0f, 0f));
		this.m__E010.SetTexture(_E914._E000(18351), this.m__E005);
		this.m__E010.SetTexture(_E914._E000(18429), this.m__E009);
		if (m_ShowInterpolatedSamples)
		{
			this.m__E010.SetFloat(_E914._E000(18320), 1f);
			this.m__E010.SetVector(_E914._E000(18332), new Vector4(0.4f, 0.4f, 0f, 0f));
			this.m__E010.SetPass(0);
			_E012();
		}
		this.m__E010.SetFloat(_E914._E000(18320), 0f);
		this.m__E010.SetVector(_E914._E000(18332), new Vector4(1f, 0f, 0f, 0f));
		this.m__E010.SetPass(0);
		_E011(_E002);
		Graphics.ClearRandomWriteTargets();
	}

	private void _E023(int _E000, int _E001, Vector4 _E002)
	{
		bool flag = m_ShowSamples && this.m__E016 && this.m__E011;
		_E017(flag, _E914._E000(18309), _E914._E000(17525));
		if (flag)
		{
			_E022(_E000, _E001, _E002);
		}
		this.m__E012.SetFloat(_E914._E000(17508), m_ShowSamplesBackgroundFade);
	}

	private void _E024(int _E000, int _E001, Vector4 _E002)
	{
		_E01A(this.m__E00C);
		int width = this.m__E003.width;
		int height = this.m__E003.height;
		Graphics.SetRenderTarget(this.m__E00B.colorBuffer, this.m__E00B.depthBuffer);
		GL.Clear(clearDepth: false, clearColor: true, new Color(0f, 0f, 0f, 1f));
		this.m__E00C.SetTexture(_E914._E000(18351), this.m__E005);
		this.m__E00C.SetTexture(_E914._E000(18429), this.m__E009);
		this.m__E00C.SetTexture(_E914._E000(17473), this.m__E003);
		float num = ((!m_Colored) ? m_Brightness : (m_BrightnessColored / m_ColorBalance));
		num *= this.m__E014.intensity;
		this.m__E00C.SetFloat(_E914._E000(16603), num);
		this.m__E00C.SetFloat(_E914._E000(17486), 0f - m_Extinction);
		this.m__E00C.SetVector(_E914._E000(17466), new Vector4(width, height, 1f / (float)width, 1f / (float)height));
		this.m__E00C.SetVector(_E914._E000(18224), new Vector4(_E000, _E001, 1f / (float)_E000, 1f / (float)_E001));
		this.m__E00C.SetVector(_E914._E000(17444), this.m__E014.color.linear);
		this.m__E00C.SetFloat(_E914._E000(17424), m_MinDistFromCamera);
		_E017(m_Colored, _E914._E000(17413), _E914._E000(17650));
		this.m__E00C.SetTexture(_E914._E000(17662), this.m__E004);
		_E017(m_AttenuationCurveOn, _E914._E000(17641), _E914._E000(17628));
		this.m__E00C.SetTexture(_E914._E000(17590), this.m__E013);
		Texture cookie = this.m__E014.cookie;
		_E017(cookie != null, _E914._E000(17577), _E914._E000(17563));
		if (cookie != null)
		{
			this.m__E00C.SetTexture(_E914._E000(17540), cookie);
		}
		this.m__E00C.SetPass(0);
		_E011(_E002);
	}

	public void OnRenderObject()
	{
		m_CurrentCamera = Camera.current;
		if (this.m__E017 && _E01C() && _E015())
		{
			RenderBuffer activeDepthBuffer = Graphics.activeDepthBuffer;
			RenderBuffer activeColorBuffer = Graphics.activeColorBuffer;
			_E00C();
			Vector4 vector = _E014();
			bool flag = vector.x >= -1f && vector.x <= 1f && vector.y >= -1f && vector.y <= 1f;
			_E017(flag, _E914._E000(17548), _E914._E000(17788));
			int width = Screen.width;
			int height = Screen.height;
			_E01E();
			_E017(directional, _E914._E000(17747), _E914._E000(17728));
			_E01F(width, height, vector);
			_E020(vector);
			_E024(width, height, vector);
			_E021(vector);
			_E023(width, height, vector);
			_E01A(this.m__E012);
			this.m__E012.SetTexture(_E914._E000(18429), this.m__E009);
			this.m__E012.SetTexture(_E914._E000(18183), this.m__E006);
			this.m__E012.SetTexture(_E914._E000(17473), this.m__E003);
			this.m__E012.SetTexture(_E914._E000(18351), this.m__E005);
			this.m__E012.SetTexture(_E914._E000(17740), this.m__E00F);
			this.m__E012.SetTexture(_E914._E000(17699), this.m__E00D);
			this.m__E012.SetVector(_E914._E000(18245), new Vector4(this.m__E005.width, this.m__E005.height, 1f / (float)this.m__E005.width, 1f / (float)this.m__E005.height));
			this.m__E012.SetVector(_E914._E000(18224), new Vector4(width, height, 1f / (float)width, 1f / (float)height));
			this.m__E012.SetVector(_E914._E000(18271), vector);
			this.m__E012.SetFloat(_E914._E000(18199), _E01B());
			bool flag2 = directional || _E016();
			this.m__E012.SetFloat(_E914._E000(17682), (!flag2) ? 2 : 8);
			_E017(flag2, _E914._E000(17691), _E914._E000(17671));
			Graphics.SetRenderTarget(activeColorBuffer, activeDepthBuffer);
			this.m__E012.SetPass(0);
			if (flag2)
			{
				_E012();
			}
			else
			{
				_E013();
			}
			_E00D();
		}
	}
}
