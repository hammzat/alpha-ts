using System;
using System.Collections.Generic;
using System.Linq;
using AmplifyMotion;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Serialization;

[AddComponentMenu("")]
[RequireComponent(typeof(Camera))]
public class AmplifyMotionEffectBase : MonoBehaviour
{
	private const CameraEvent m__E000 = CameraEvent.BeforeImageEffectsOpaque;

	private const CameraEvent m__E001 = CameraEvent.BeforeImageEffectsOpaque;

	[Header("Motion Blur")]
	public Quality QualityLevel = Quality.Standard;

	public int QualitySteps = 1;

	public float MotionScale = 3f;

	public float CameraMotionMult = 1f;

	public float MinVelocity = 1f;

	public float MaxVelocity = 10f;

	public float DepthThreshold = 0.01f;

	public bool Noise;

	[Header("Camera")]
	public Camera[] OverlayCameras = new Camera[0];

	public LayerMask CullingMask = -1;

	[Header("Objects")]
	public bool AutoRegisterObjs = true;

	public float MinResetDeltaDist = 1000f;

	[NonSerialized]
	public float MinResetDeltaDistSqr;

	public int ResetFrameDelay = 1;

	[Header("Low-Level")]
	[FormerlySerializedAs("workerThreads")]
	public int WorkerThreads;

	public bool SystemThreadPool;

	public bool ForceCPUOnly;

	public bool DebugMode;

	private Camera m__E002;

	private bool m__E003 = true;

	private int m__E004;

	private int m__E005;

	private RenderTexture m__E006;

	private Material m__E007;

	private Material m__E008;

	private Material m__E009;

	private Material m__E00A;

	private Material m__E00B;

	private Material m__E00C;

	private Material m__E00D;

	private Material m__E00E;

	private Material m__E00F;

	private Dictionary<Camera, AmplifyMotionCamera> m__E010 = new Dictionary<Camera, AmplifyMotionCamera>();

	internal Camera[] _E011;

	internal AmplifyMotionCamera[] _E012;

	internal bool _E013 = true;

	private AmplifyMotionPostProcess m__E014;

	private int m__E015 = 1;

	private float m__E016;

	private float m__E017;

	private float m__E018;

	private float m__E019;

	private Quality m__E01A;

	private AmplifyMotionCamera m__E01B;

	private _E00E m__E01C;

	public static Dictionary<GameObject, AmplifyMotionObjectBase> m_activeObjects = new Dictionary<GameObject, AmplifyMotionObjectBase>();

	public static Dictionary<Camera, AmplifyMotionCamera> m_activeCameras = new Dictionary<Camera, AmplifyMotionCamera>();

	private static bool m__E01D;

	private bool m__E01E;

	private CommandBuffer m__E01F;

	private CommandBuffer m__E020;

	private static bool m__E021;

	private static AmplifyMotionEffectBase m__E022;

	[Obsolete("workerThreads is deprecated, please use WorkerThreads instead.")]
	public int workerThreads
	{
		get
		{
			return WorkerThreads;
		}
		set
		{
			WorkerThreads = value;
		}
	}

	internal Material _E000 => this.m__E00B;

	internal Material _E001 => this.m__E008;

	internal Material _E002 => this.m__E009;

	internal Material _E003 => this.m__E00A;

	internal RenderTexture _E004 => this.m__E006;

	public Dictionary<Camera, AmplifyMotionCamera> LinkedCameras => this.m__E010;

	internal float _E005 => this.m__E018;

	internal float _E006 => this.m__E019;

	public AmplifyMotionCamera BaseCamera => this.m__E01B;

	internal _E00E _E007 => this.m__E01C;

	public static bool IsD3D => AmplifyMotionEffectBase.m__E01D;

	public bool CanUseGPU => this.m__E01E;

	public static bool IgnoreMotionScaleWarning => AmplifyMotionEffectBase.m__E021;

	public static AmplifyMotionEffectBase FirstInstance => AmplifyMotionEffectBase.m__E022;

	public static AmplifyMotionEffectBase Instance => AmplifyMotionEffectBase.m__E022;

	static AmplifyMotionEffectBase()
	{
		AmplifyMotionEffectBase.m__E01D = false;
		AmplifyMotionEffectBase.m__E021 = false;
		AmplifyMotionEffectBase.m__E022 = null;
	}

	private void Awake()
	{
		if (AmplifyMotionEffectBase.m__E022 == null)
		{
			AmplifyMotionEffectBase.m__E022 = this;
		}
		AmplifyMotionEffectBase.m__E01D = SystemInfo.graphicsDeviceVersion.StartsWith(_E914._E000(19024));
		this.m__E015 = 1;
		this.m__E004 = (this.m__E005 = 0);
		if (ForceCPUOnly)
		{
			this.m__E01E = false;
			return;
		}
		bool supportsRenderTextures = SystemInfo.supportsRenderTextures;
		bool flag = SystemInfo.graphicsShaderLevel >= 30;
		bool flag2 = SystemInfo.SupportsTextureFormat(TextureFormat.RHalf);
		bool flag3 = SystemInfo.SupportsTextureFormat(TextureFormat.RGHalf);
		bool flag4 = SystemInfo.SupportsTextureFormat(TextureFormat.RGBAHalf);
		bool flag5 = SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBFloat);
		this.m__E01E = supportsRenderTextures && flag && flag2 && flag3 && flag4 && flag5;
	}

	internal void _E000()
	{
		this.m__E015 = 1;
	}

	internal int _E001(GameObject _E000)
	{
		if (_E000.isStatic)
		{
			return 0;
		}
		this.m__E015++;
		if (this.m__E015 > 254)
		{
			this.m__E015 = 1;
		}
		return this.m__E015;
	}

	private void _E002(ref Material _E000)
	{
		if (_E000 != null)
		{
			UnityEngine.Object.DestroyImmediate(_E000);
			_E000 = null;
		}
	}

	private bool _E003(Material _E000, string _E001)
	{
		bool result = true;
		if (_E000 == null || _E000.shader == null)
		{
			Debug.LogWarning(_E914._E000(19039) + _E001 + _E914._E000(19007));
			result = false;
		}
		else if (!_E000.shader.isSupported)
		{
			Debug.LogWarning(_E914._E000(18981) + _E001 + _E914._E000(18964));
			result = false;
		}
		return result;
	}

	private void _E004()
	{
		_E002(ref this.m__E007);
		_E002(ref this.m__E008);
		_E002(ref this.m__E009);
		_E002(ref this.m__E00A);
		_E002(ref this.m__E00B);
		_E002(ref this.m__E00C);
		_E002(ref this.m__E00D);
		_E002(ref this.m__E00E);
		_E002(ref this.m__E00F);
	}

	private bool _E005()
	{
		_E004();
		int num = ((SystemInfo.graphicsShaderLevel < 30) ? 2 : 3);
		string text = _E914._E000(19197) + num;
		string text2 = _E914._E000(19138);
		string text3 = _E914._E000(19111);
		string text4 = _E914._E000(19082);
		string text5 = _E914._E000(19311);
		string text6 = _E914._E000(19253);
		string text7 = _E914._E000(19223);
		string text8 = _E914._E000(19440);
		string text9 = _E914._E000(19436);
		try
		{
			this.m__E007 = new Material(Shader.Find(text))
			{
				hideFlags = HideFlags.DontSave
			};
			this.m__E008 = new Material(Shader.Find(text2))
			{
				hideFlags = HideFlags.DontSave
			};
			this.m__E009 = new Material(Shader.Find(text3))
			{
				hideFlags = HideFlags.DontSave
			};
			this.m__E00A = new Material(Shader.Find(text4))
			{
				hideFlags = HideFlags.DontSave
			};
			this.m__E00B = new Material(Shader.Find(text5))
			{
				hideFlags = HideFlags.DontSave
			};
			this.m__E00C = new Material(Shader.Find(text6))
			{
				hideFlags = HideFlags.DontSave
			};
			this.m__E00D = new Material(Shader.Find(text7))
			{
				hideFlags = HideFlags.DontSave
			};
			this.m__E00E = new Material(Shader.Find(text8))
			{
				hideFlags = HideFlags.DontSave
			};
			this.m__E00F = new Material(Shader.Find(text9))
			{
				hideFlags = HideFlags.DontSave
			};
		}
		catch (Exception)
		{
		}
		return _E003(this.m__E007, text) && _E003(this.m__E008, text2) && _E003(this.m__E009, text3) && _E003(this.m__E00A, text4) && _E003(this.m__E00B, text5) && _E003(this.m__E00C, text6) && _E003(this.m__E00D, text7) && _E003(this.m__E00E, text8) && _E003(this.m__E00F, text9);
	}

	private RenderTexture _E006(string _E000, int _E001, RenderTextureFormat _E002, RenderTextureReadWrite _E003, FilterMode _E004)
	{
		RenderTexture renderTexture = new RenderTexture(this.m__E004, this.m__E005, _E001, _E002, _E003);
		renderTexture.hideFlags = HideFlags.DontSave;
		renderTexture.name = _E000;
		renderTexture.wrapMode = TextureWrapMode.Clamp;
		renderTexture.filterMode = _E004;
		renderTexture.Create();
		return renderTexture;
	}

	private void _E007(ref RenderTexture _E000)
	{
		if (_E000 != null)
		{
			RenderTexture.active = null;
			_E000.Release();
			UnityEngine.Object.DestroyImmediate(_E000);
			_E000 = null;
		}
	}

	private void _E008(ref Texture _E000)
	{
		if (_E000 != null)
		{
			UnityEngine.Object.DestroyImmediate(_E000);
			_E000 = null;
		}
	}

	private void _E009()
	{
		RenderTexture.active = null;
		_E007(ref this.m__E006);
	}

	private void _E00A(bool _E000)
	{
		int num = Mathf.Max(Mathf.FloorToInt((float)this.m__E002.pixelWidth + 0.5f), 1);
		int num2 = Mathf.Max(Mathf.FloorToInt((float)this.m__E002.pixelHeight + 0.5f), 1);
		if (QualityLevel == Quality.Mobile)
		{
			num /= 2;
			num2 /= 2;
		}
		if (this.m__E004 != num || this.m__E005 != num2)
		{
			this.m__E004 = num;
			this.m__E005 = num2;
			_E009();
		}
		if (this.m__E006 == null)
		{
			this.m__E006 = _E006(_E914._E000(19400), 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear, FilterMode.Point);
		}
	}

	public bool _E00B()
	{
		if (!SystemInfo.supportsImageEffects || !SystemInfo.supportsRenderTextures)
		{
			Debug.LogError(_E914._E000(19391));
			return false;
		}
		return true;
	}

	private void _E00C()
	{
		if (WorkerThreads <= 0)
		{
			WorkerThreads = Mathf.Max(Environment.ProcessorCount / 2, 1);
		}
		this.m__E01C = new _E00E();
		this.m__E01C._E000(WorkerThreads, SystemThreadPool);
	}

	private void _E00D()
	{
		if (this.m__E01C != null)
		{
			this.m__E01C._E001();
			this.m__E01C = null;
		}
	}

	private void _E00E()
	{
		_E00F();
		this.m__E01F = new CommandBuffer();
		this.m__E01F.name = _E914._E000(18500);
		this.m__E002.AddCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.m__E01F);
		this.m__E020 = new CommandBuffer();
		this.m__E020.name = _E914._E000(18495);
		this.m__E002.AddCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.m__E020);
	}

	private void _E00F()
	{
		if (this.m__E01F != null)
		{
			this.m__E002.RemoveCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.m__E01F);
			this.m__E01F.Release();
			this.m__E01F = null;
		}
		if (this.m__E020 != null)
		{
			this.m__E002.RemoveCommandBuffer(CameraEvent.BeforeImageEffectsOpaque, this.m__E020);
			this.m__E020.Release();
			this.m__E020 = null;
		}
	}

	private void OnEnable()
	{
		this.m__E002 = GetComponent<Camera>();
		if (!_E00B())
		{
			base.enabled = false;
			return;
		}
		_E00C();
		this.m__E003 = true;
		if (!_E005())
		{
			Debug.LogError(_E914._E000(18453));
			base.enabled = false;
			return;
		}
		if (AutoRegisterObjs)
		{
			_E016();
		}
		_E012();
		_E00E();
		_E00A(_E000: true);
		this.m__E010.TryGetValue(this.m__E002, out this.m__E01B);
		if (this.m__E01B == null)
		{
			Debug.LogError(_E914._E000(18584));
			base.enabled = false;
			return;
		}
		if (this.m__E014 != null)
		{
			this.m__E014.enabled = true;
		}
		this.m__E01A = QualityLevel;
	}

	private void OnDisable()
	{
		if (this.m__E014 != null)
		{
			this.m__E014.enabled = false;
		}
		_E00F();
		_E00D();
	}

	private void Start()
	{
		_E025();
	}

	internal void _E010(Camera _E000)
	{
		this.m__E010.Remove(_E000);
	}

	private void OnDestroy()
	{
		AmplifyMotionCamera[] array = this.m__E010.Values.ToArray();
		AmplifyMotionCamera[] array2 = array;
		foreach (AmplifyMotionCamera amplifyMotionCamera in array2)
		{
			if (amplifyMotionCamera != null && amplifyMotionCamera.gameObject != base.gameObject)
			{
				Camera component = amplifyMotionCamera.GetComponent<Camera>();
				if (component != null)
				{
					component.targetTexture = null;
				}
				UnityEngine.Object.DestroyImmediate(amplifyMotionCamera);
			}
		}
		_E009();
		_E004();
	}

	private GameObject _E011(GameObject _E000, string _E001)
	{
		GameObject gameObject = null;
		if (_E000.name == _E001)
		{
			gameObject = _E000;
		}
		else
		{
			foreach (Transform item in _E000.transform)
			{
				gameObject = _E011(item.gameObject, _E001);
				if (gameObject != null)
				{
					break;
				}
			}
		}
		return gameObject;
	}

	private void _E012()
	{
		List<Camera> list = new List<Camera>(OverlayCameras.Length);
		for (int i = 0; i < OverlayCameras.Length; i++)
		{
			if (OverlayCameras[i] != null)
			{
				list.Add(OverlayCameras[i]);
			}
		}
		Camera[] array = new Camera[list.Count + 1];
		array[0] = this.m__E002;
		for (int j = 0; j < list.Count; j++)
		{
			array[j + 1] = list[j];
		}
		this.m__E010.Clear();
		for (int k = 0; k < array.Length; k++)
		{
			Camera camera = array[k];
			if (!this.m__E010.ContainsKey(camera))
			{
				AmplifyMotionCamera amplifyMotionCamera = camera.gameObject.GetComponent<AmplifyMotionCamera>();
				if (amplifyMotionCamera != null)
				{
					amplifyMotionCamera.enabled = false;
					amplifyMotionCamera.enabled = true;
				}
				else
				{
					amplifyMotionCamera = camera.gameObject.AddComponent<AmplifyMotionCamera>();
				}
				amplifyMotionCamera._E003(this, k > 0);
				this.m__E010.Add(camera, amplifyMotionCamera);
				this._E013 = true;
			}
		}
	}

	public void _E013()
	{
		_E012();
	}

	internal static void _E014(AmplifyMotionCamera _E000)
	{
		if (!m_activeCameras.ContainsValue(_E000))
		{
			m_activeCameras.Add(_E000.GetComponent<Camera>(), _E000);
		}
		foreach (AmplifyMotionObjectBase value in m_activeObjects.Values)
		{
			value._E000(_E000);
		}
	}

	internal static void _E015(AmplifyMotionCamera _E000)
	{
		foreach (AmplifyMotionObjectBase value in m_activeObjects.Values)
		{
			value._E001(_E000);
		}
		m_activeCameras.Remove(_E000.GetComponent<Camera>());
	}

	public void _E016()
	{
		GameObject[] array = UnityEngine.Object.FindObjectsOfType(typeof(GameObject)) as GameObject[];
		for (int i = 0; i < array.Length; i++)
		{
			if (!m_activeObjects.ContainsKey(array[i]))
			{
				_E01B(array[i], _E001: true);
			}
		}
	}

	internal static void _E017(AmplifyMotionObjectBase _E000)
	{
		m_activeObjects.Add(_E000.gameObject, _E000);
		foreach (AmplifyMotionCamera value in m_activeCameras.Values)
		{
			_E000._E000(value);
		}
	}

	internal static void _E018(AmplifyMotionObjectBase _E000)
	{
		foreach (AmplifyMotionCamera value in m_activeCameras.Values)
		{
			_E000._E001(value);
		}
		m_activeObjects.Remove(_E000.gameObject);
	}

	internal static bool _E019(Material[] _E000)
	{
		foreach (Material material in _E000)
		{
			if (material != null)
			{
				string text = material.GetTag(_E914._E000(18767), searchFallbacks: false);
				if (text == _E914._E000(18740) || text == _E914._E000(18749))
				{
					return !material.IsKeywordEnabled(_E914._E000(18707)) && !material.IsKeywordEnabled(_E914._E000(18716));
				}
			}
		}
		return false;
	}

	internal static bool _E01A(GameObject _E000, bool _E001)
	{
		if (_E000.isStatic)
		{
			return false;
		}
		Renderer component = _E000.GetComponent<Renderer>();
		if (component == null || component.sharedMaterials == null || component.isPartOfStaticBatch)
		{
			return false;
		}
		if (!component.enabled)
		{
			return false;
		}
		if (component.shadowCastingMode == ShadowCastingMode.ShadowsOnly)
		{
			return false;
		}
		if (component.GetType() == typeof(SpriteRenderer))
		{
			return false;
		}
		if (!_E019(component.sharedMaterials))
		{
			return false;
		}
		Type type = component.GetType();
		if (type == typeof(MeshRenderer) || type == typeof(SkinnedMeshRenderer))
		{
			return true;
		}
		if (type == typeof(ParticleSystemRenderer) && !_E001)
		{
			ParticleSystemRenderMode renderMode = (component as ParticleSystemRenderer).renderMode;
			return renderMode == ParticleSystemRenderMode.Mesh || renderMode == ParticleSystemRenderMode.Billboard;
		}
		return false;
	}

	internal static void _E01B(GameObject _E000, bool _E001)
	{
		if (_E01A(_E000, _E001) && _E000.GetComponent<AmplifyMotionObjectBase>() == null)
		{
			AmplifyMotionObjectBase._E000 = false;
			_E000.AddComponent<AmplifyMotionObjectBase>();
			AmplifyMotionObjectBase._E000 = true;
		}
	}

	internal static void _E01C(GameObject _E000)
	{
		AmplifyMotionObjectBase component = _E000.GetComponent<AmplifyMotionObjectBase>();
		if (component != null)
		{
			UnityEngine.Object.Destroy(component);
		}
	}

	public void _E01D(GameObject _E000)
	{
		if (!m_activeObjects.ContainsKey(_E000))
		{
			_E01B(_E000, _E001: false);
		}
	}

	public static void _E01E(GameObject _E000)
	{
		if (!m_activeObjects.ContainsKey(_E000))
		{
			_E01B(_E000, _E001: false);
		}
	}

	public void _E01F(GameObject _E000)
	{
		if (!m_activeObjects.ContainsKey(_E000))
		{
			_E01B(_E000, _E001: false);
		}
		foreach (Transform item in _E000.transform)
		{
			_E01F(item.gameObject);
		}
	}

	public static void _E020(GameObject _E000)
	{
		if (!m_activeObjects.ContainsKey(_E000))
		{
			_E01B(_E000, _E001: false);
		}
		foreach (Transform item in _E000.transform)
		{
			_E020(item.gameObject);
		}
	}

	public void _E021(GameObject _E000)
	{
		if (m_activeObjects.ContainsKey(_E000))
		{
			_E01C(_E000);
		}
	}

	public static void _E022(GameObject _E000)
	{
		if (m_activeObjects.ContainsKey(_E000))
		{
			_E01C(_E000);
		}
	}

	public void _E023(GameObject _E000)
	{
		if (m_activeObjects.ContainsKey(_E000))
		{
			_E01C(_E000);
		}
		foreach (Transform item in _E000.transform)
		{
			_E023(item.gameObject);
		}
	}

	public static void _E024(GameObject _E000)
	{
		if (m_activeObjects.ContainsKey(_E000))
		{
			_E01C(_E000);
		}
		foreach (Transform item in _E000.transform)
		{
			_E024(item.gameObject);
		}
	}

	private void _E025()
	{
		Camera camera = null;
		float num = float.MinValue;
		if (this._E013)
		{
			_E029();
		}
		for (int i = 0; i < this._E011.Length; i++)
		{
			if (this._E011[i] != null && this._E011[i].isActiveAndEnabled && this._E011[i].depth > num)
			{
				camera = this._E011[i];
				num = this._E011[i].depth;
			}
		}
		if (this.m__E014 != null && this.m__E014.gameObject != camera.gameObject)
		{
			UnityEngine.Object.DestroyImmediate(this.m__E014);
			this.m__E014 = null;
		}
		if (!(this.m__E014 == null) || !(camera != null) || !(camera != this.m__E002))
		{
			return;
		}
		AmplifyMotionPostProcess[] components = base.gameObject.GetComponents<AmplifyMotionPostProcess>();
		if (components != null && components.Length > 0)
		{
			for (int j = 0; j < components.Length; j++)
			{
				UnityEngine.Object.DestroyImmediate(components[j]);
			}
		}
		this.m__E014 = camera.gameObject.AddComponent<AmplifyMotionPostProcess>();
		this.m__E014.Instance = this;
	}

	private void LateUpdate()
	{
		if (this.m__E01B.AutoStep)
		{
			float num = ((!Application.isPlaying) ? Time.fixedDeltaTime : Time.unscaledDeltaTime);
			float fixedDeltaTime = Time.fixedDeltaTime;
			this.m__E016 = ((!(num > float.Epsilon)) ? this.m__E016 : num);
			this.m__E017 = ((!(num > float.Epsilon)) ? this.m__E017 : fixedDeltaTime);
		}
		QualitySteps = Mathf.Clamp(QualitySteps, 0, 16);
		MotionScale = Mathf.Max(MotionScale, 0f);
		MinVelocity = Mathf.Min(MinVelocity, MaxVelocity);
		DepthThreshold = Mathf.Max(DepthThreshold, 0f);
		MinResetDeltaDist = Mathf.Max(MinResetDeltaDist, 0f);
		MinResetDeltaDistSqr = MinResetDeltaDist * MinResetDeltaDist;
		ResetFrameDelay = Mathf.Max(ResetFrameDelay, 0);
		_E025();
	}

	public void _E026()
	{
		foreach (AmplifyMotionCamera value in this.m__E010.Values)
		{
			value._E007();
		}
	}

	public void _E027()
	{
		foreach (AmplifyMotionCamera value in this.m__E010.Values)
		{
			value._E008();
		}
	}

	public void _E028(float _E000)
	{
		this.m__E016 = _E000;
		this.m__E017 = _E000;
		foreach (AmplifyMotionCamera value in this.m__E010.Values)
		{
			value._E009();
		}
	}

	private void _E029()
	{
		Dictionary<Camera, AmplifyMotionCamera>.KeyCollection keys = this.m__E010.Keys;
		Dictionary<Camera, AmplifyMotionCamera>.ValueCollection values = this.m__E010.Values;
		if (this._E011 == null || keys.Count != this._E011.Length)
		{
			this._E011 = new Camera[keys.Count];
		}
		if (this._E012 == null || values.Count != this._E012.Length)
		{
			this._E012 = new AmplifyMotionCamera[values.Count];
		}
		keys.CopyTo(this._E011, 0);
		values.CopyTo(this._E012, 0);
		this._E013 = false;
	}

	private void FixedUpdate()
	{
		if (!this.m__E002.enabled)
		{
			return;
		}
		if (this._E013)
		{
			_E029();
		}
		this.m__E020.Clear();
		for (int i = 0; i < this._E012.Length; i++)
		{
			if (this._E012[i] != null && this._E012[i].isActiveAndEnabled)
			{
				this._E012[i]._E00B(this, this.m__E020);
			}
		}
	}

	private void OnPreRender()
	{
		if (!this.m__E002.enabled || (Time.frameCount != 1 && !(Mathf.Abs(Time.unscaledDeltaTime) > float.Epsilon)))
		{
			return;
		}
		if (this._E013)
		{
			_E029();
		}
		this.m__E01F.Clear();
		for (int i = 0; i < this._E012.Length; i++)
		{
			if (this._E012[i] != null && this._E012[i].isActiveAndEnabled)
			{
				this._E012[i]._E00C(this, this.m__E01F);
			}
		}
	}

	private void OnPostRender()
	{
		bool flag = QualityLevel != this.m__E01A;
		this.m__E01A = QualityLevel;
		_E00A(flag);
		_E000();
		bool flag2 = CameraMotionMult > float.Epsilon;
		bool flag3 = !flag2 || this.m__E003;
		float num = ((!(DepthThreshold > float.Epsilon)) ? float.MaxValue : (1f / DepthThreshold));
		this.m__E018 = ((!(this.m__E016 >= float.Epsilon)) ? 0f : (MotionScale * (1f / this.m__E016)));
		this.m__E019 = ((!(this.m__E017 >= float.Epsilon)) ? 0f : (MotionScale * (1f / this.m__E017)));
		float num2 = (this.m__E003 ? 0f : this.m__E018);
		float num3 = (this.m__E003 ? 0f : this.m__E019);
		Shader.SetGlobalFloat(_E914._E000(18935), MinVelocity);
		Shader.SetGlobalFloat(_E914._E000(18918), MaxVelocity);
		Shader.SetGlobalFloat(_E914._E000(18901), 1f / (MaxVelocity - MinVelocity));
		Shader.SetGlobalVector(_E914._E000(18894), new Vector2(DepthThreshold, num));
		this.m__E006.DiscardContents();
		this.m__E01B._E00E(this.m__E006, flag3, num);
		for (int i = 0; i < this._E012.Length; i++)
		{
			AmplifyMotionCamera amplifyMotionCamera = this._E012[i];
			if (amplifyMotionCamera != null && amplifyMotionCamera.Overlay && amplifyMotionCamera.isActiveAndEnabled)
			{
				amplifyMotionCamera._E00E(this.m__E006, flag3, num);
				amplifyMotionCamera._E00F(num2, num3, QualityLevel);
			}
		}
		if (flag2)
		{
			float num4 = ((!(this.m__E016 >= float.Epsilon)) ? 0f : (MotionScale * CameraMotionMult * (1f / this.m__E016)));
			float num5 = (this.m__E003 ? 0f : num4);
			this.m__E006.DiscardContents();
			this.m__E01B._E00D(this.m__E006, num5);
		}
		this.m__E01B._E00F(num2, num3, QualityLevel);
		for (int j = 0; j < this._E012.Length; j++)
		{
			AmplifyMotionCamera amplifyMotionCamera2 = this._E012[j];
			if (amplifyMotionCamera2 != null && amplifyMotionCamera2.Overlay && amplifyMotionCamera2.isActiveAndEnabled)
			{
				amplifyMotionCamera2._E00F(num2, num3, QualityLevel);
			}
		}
		this.m__E003 = false;
	}

	private void _E02A(RenderTexture _E000, RenderTexture _E001, Vector4 _E002)
	{
		bool flag = QualityLevel == Quality.Mobile;
		int pass = (int)(QualityLevel + (Noise ? 4 : 0));
		RenderTexture renderTexture = null;
		if (flag)
		{
			renderTexture = RenderTexture.GetTemporary(this.m__E004, this.m__E005, 0, RenderTextureFormat.ARGB32);
			renderTexture.name = _E914._E000(18850);
			renderTexture.wrapMode = TextureWrapMode.Clamp;
			renderTexture.filterMode = FilterMode.Point;
		}
		RenderTexture temporary = RenderTexture.GetTemporary(this.m__E004, this.m__E005, 0, _E000.format);
		temporary.name = _E914._E000(18861);
		temporary.wrapMode = TextureWrapMode.Clamp;
		temporary.filterMode = FilterMode.Point;
		temporary.DiscardContents();
		this.m__E00C.SetTexture(_E914._E000(18845), this.m__E006);
		_E000.filterMode = FilterMode.Point;
		Graphics.Blit(_E000, temporary, this.m__E00C, 0);
		this.m__E007.SetTexture(_E914._E000(18845), this.m__E006);
		if (flag)
		{
			Graphics.Blit(null, renderTexture, this.m__E00E, 0);
			this.m__E007.SetTexture(_E914._E000(18826), renderTexture);
		}
		if (QualitySteps > 1)
		{
			RenderTexture temporary2 = RenderTexture.GetTemporary(this.m__E004, this.m__E005, 0, _E000.format);
			temporary2.name = _E914._E000(20080);
			temporary2.filterMode = FilterMode.Point;
			float num = 1f / (float)QualitySteps;
			float num2 = 1f;
			RenderTexture renderTexture2 = temporary;
			RenderTexture renderTexture3 = temporary2;
			for (int i = 0; i < QualitySteps; i++)
			{
				if (renderTexture3 != _E001)
				{
					renderTexture3.DiscardContents();
				}
				this.m__E007.SetVector(_E914._E000(20071), _E002 * num2);
				Graphics.Blit(renderTexture2, renderTexture3, this.m__E007, pass);
				if (i < QualitySteps - 2)
				{
					RenderTexture renderTexture4 = renderTexture3;
					renderTexture3 = renderTexture2;
					renderTexture2 = renderTexture4;
				}
				else
				{
					renderTexture2 = renderTexture3;
					renderTexture3 = _E001;
				}
				num2 -= num;
			}
			RenderTexture.ReleaseTemporary(temporary2);
		}
		else
		{
			this.m__E007.SetVector(_E914._E000(20071), _E002);
			Graphics.Blit(temporary, _E001, this.m__E007, pass);
		}
		if (flag)
		{
			this.m__E00C.SetTexture(_E914._E000(18845), this.m__E006);
			Graphics.Blit(_E000, _E001, this.m__E00C, 1);
		}
		RenderTexture.ReleaseTemporary(temporary);
		if (renderTexture != null)
		{
			RenderTexture.ReleaseTemporary(renderTexture);
		}
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (this.m__E014 == null)
		{
			_E02B(source, destination);
		}
		else
		{
			Graphics.Blit(source, destination);
		}
	}

	public void _E02B(RenderTexture _E000, RenderTexture _E001)
	{
		Vector4 zero = Vector4.zero;
		zero.x = MaxVelocity / 1000f;
		zero.y = MaxVelocity / 1000f;
		RenderTexture renderTexture = null;
		if (QualitySettings.antiAliasing > 1)
		{
			renderTexture = RenderTexture.GetTemporary(this.m__E004, this.m__E005, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);
			renderTexture.name = _E914._E000(20049);
			renderTexture.filterMode = FilterMode.Point;
			this.m__E00D.SetTexture(_E914._E000(18845), this.m__E006);
			Graphics.Blit(this.m__E006, renderTexture, this.m__E00D, 0);
			this.m__E00D.SetTexture(_E914._E000(18845), renderTexture);
			Graphics.Blit(renderTexture, this.m__E006, this.m__E00D, 1);
		}
		if (DebugMode)
		{
			this.m__E00F.SetTexture(_E914._E000(18845), this.m__E006);
			Graphics.Blit(_E000, _E001, this.m__E00F);
		}
		else
		{
			_E02A(_E000, _E001, zero);
		}
		if (renderTexture != null)
		{
			RenderTexture.ReleaseTemporary(renderTexture);
		}
	}
}
