using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Image Effects/CandelaSSRR")]
[RequireComponent(typeof(Camera))]
public class CandelaSSRR : MonoBehaviour
{
	[Range(0.1f, 40f)]
	[HideInInspector]
	public float GlobalScale = 7.5f;

	[Range(1f, 120f)]
	[HideInInspector]
	public int maxGlobalStep = 85;

	[HideInInspector]
	[Range(1f, 40f)]
	public int maxFineStep = 12;

	[HideInInspector]
	[Range(0f, 0.001f)]
	public float bias = 0.0065f;

	[Range(0f, 10f)]
	[HideInInspector]
	public float fadePower = 0.3f;

	[HideInInspector]
	[Range(1f, 10f)]
	public float fresfade = 4.3f;

	[HideInInspector]
	[Range(0.001f, 1.5f)]
	public float fresrange = 0.55f;

	[Range(0f, 1f)]
	[HideInInspector]
	public float maxDepthCull = 1f;

	[Range(0f, 1f)]
	[HideInInspector]
	public float reflectionMultiply = 1f;

	[HideInInspector]
	[Range(0f, 1f)]
	public float ToksvigPower = 0.14f;

	[Range(0f, 1f)]
	[HideInInspector]
	public float ContactBlurPower = 0.4f;

	[HideInInspector]
	[Range(0f, 10f)]
	public float GlobalBlurRadius = 0.8f;

	[HideInInspector]
	[Range(0f, 8f)]
	public float DistanceBlurRadius = 0.8f;

	[Range(0f, 10f)]
	[HideInInspector]
	public float DistanceBlurStart = 3.5f;

	[HideInInspector]
	[Range(0f, 1f)]
	public float GrazeBlurPower;

	[HideInInspector]
	public bool BlurQualityHigh = true;

	[HideInInspector]
	[Range(1f, 5f)]
	public int HQ_BlurIterations = 2;

	[HideInInspector]
	public float HQ_DepthSensetivity = 1.15f;

	[HideInInspector]
	public float HQ_NormalsSensetivity = 1.07f;

	[HideInInspector]
	public float DebugScreenFade;

	[HideInInspector]
	[Range(0f, 10f)]
	public float ScreenFadePower = 9.47f;

	[Range(0f, 3f)]
	[HideInInspector]
	public float ScreenFadeSpread;

	[HideInInspector]
	[Range(0f, 4f)]
	public float ScreenFadeEdge = 0.03f;

	[HideInInspector]
	public float UseEdgeTexture;

	[HideInInspector]
	public Texture2D EdgeFadeTexture;

	[HideInInspector]
	public float SSRRcomposeMode = 1f;

	[HideInInspector]
	public bool HDRreflections = true;

	[HideInInspector]
	public bool UseCustomDepth;

	[HideInInspector]
	public bool InvertRoughness;

	[HideInInspector]
	public bool UseLayerMask;

	public LayerMask cullingmask = 0;

	[HideInInspector]
	public bool renderCustomColorMap;

	[HideInInspector]
	public float alphaBiasControlSSRR = 1f;

	[HideInInspector]
	public bool enableSkyReflections = true;

	[HideInInspector]
	public int convolutionMode = 2;

	[HideInInspector]
	public float convolutionSamples = 8f;

	[HideInInspector]
	public int qualityWidth = 1024;

	[HideInInspector]
	public int qualityHeight = 1024;

	[HideInInspector]
	public int qualityIndex = 2;

	public bool UseSourceSize;

	[HideInInspector]
	public Camera attachedCamera;

	private Shader m__E000;

	private Shader m__E001;

	private Camera _E002;

	private Material _E003;

	private Material _E004;

	private Material _E005;

	private RenderTexture _E006;

	private RenderTexture _E007;

	private RenderTexture _E008;

	private RenderTexture _E009;

	private Material _E00A;

	private Material _E00B;

	private bool _E00C;

	private static void _E000(Material _E000)
	{
		if ((bool)_E000)
		{
			Object.DestroyImmediate(_E000);
			_E000 = null;
		}
	}

	private static Material _E001(string _E000)
	{
		if (string.IsNullOrEmpty(_E000))
		{
			return null;
		}
		Material material = new Material(Shader.Find(_E000));
		material.hideFlags = HideFlags.HideAndDontSave;
		return material;
	}

	private void Awake()
	{
		this.m__E000 = Shader.Find(_E914._E000(23674));
		this.m__E001 = Shader.Find(_E914._E000(23635));
		_E00C = SystemInfo.graphicsDeviceVersion.IndexOf(_E914._E000(19024)) > -1;
	}

	private void OnEnable()
	{
		if (!_E002)
		{
			GameObject gameObject = new GameObject(_E914._E000(23625), typeof(Camera));
			gameObject.hideFlags = HideFlags.HideAndDontSave;
			_E002 = gameObject.GetComponent<Camera>();
			_E002.CopyFrom(GetComponent<Camera>());
			_E002.clearFlags = CameraClearFlags.Color;
			_E002.renderingPath = RenderingPath.Forward;
			_E002.backgroundColor = new Color(0f, 0f, 0f, 0f);
			_E002.enabled = false;
		}
		_E003 = new Material(Shader.Find(_E914._E000(23604)));
		_E003.hideFlags = HideFlags.HideAndDontSave;
		_E00A = new Material(Shader.Find(_E914._E000(23599)));
		_E00A.hideFlags = HideFlags.HideAndDontSave;
		_E005 = new Material(Shader.Find(_E914._E000(23553)));
		_E005.hideFlags = HideFlags.HideAndDontSave;
		_E004 = new Material(Shader.Find(_E914._E000(23794)));
		_E004.hideFlags = HideFlags.HideAndDontSave;
		if (_E00B == null)
		{
			_E00B = _E001(_E914._E000(23778));
		}
	}

	private void OnPreRender()
	{
		if (GetComponent<Camera>().renderingPath == RenderingPath.DeferredLighting)
		{
			attachedCamera = GetComponent<Camera>();
			attachedCamera.depthTextureMode |= DepthTextureMode.Depth;
			attachedCamera.depthTextureMode |= DepthTextureMode.DepthNormals;
		}
		if ((bool)_E002)
		{
			_E002.CopyFrom(GetComponent<Camera>());
			_E002.renderingPath = RenderingPath.Forward;
			_E002.clearFlags = CameraClearFlags.Color;
			if (GetComponent<Camera>().renderingPath == RenderingPath.Forward)
			{
				attachedCamera = GetComponent<Camera>();
				attachedCamera.depthTextureMode |= DepthTextureMode.Depth;
				attachedCamera.depthTextureMode |= DepthTextureMode.DepthNormals;
				_E002.backgroundColor = new Color(1f, 1f, 1f, 1f);
				RenderTexture temporary = RenderTexture.GetTemporary(Screen.width, Screen.height, 16, RenderTextureFormat.RFloat);
				temporary.filterMode = FilterMode.Point;
				_E002.targetTexture = temporary;
				_E002.RenderWithShader(this.m__E000, string.Empty);
				temporary.SetGlobalShaderProperty(_E914._E000(23762));
				RenderTexture.ReleaseTemporary(temporary);
				_E002.backgroundColor = new Color(0f, 0f, 0f, 0f);
				_E002.renderingPath = RenderingPath.Forward;
				RenderTexture temporary2 = RenderTexture.GetTemporary(Screen.width, Screen.height, 16, RenderTextureFormat.ARGB32);
				_E002.targetTexture = temporary2;
				_E002.RenderWithShader(this.m__E001, string.Empty);
				temporary2.SetGlobalShaderProperty(_E914._E000(23746));
				RenderTexture.ReleaseTemporary(temporary2);
			}
		}
	}

	private void OnDisable()
	{
		Object.DestroyImmediate(_E002);
		_E000(_E003);
		_E000(_E00A);
		_E000(_E004);
		_E000(_E00B);
		_E000(_E005);
		Object.DestroyImmediate(_E006);
		_E006 = null;
		Object.DestroyImmediate(_E007);
		_E007 = null;
		Object.DestroyImmediate(_E008);
		_E008 = null;
		Object.DestroyImmediate(_E009);
		_E009 = null;
	}

	[ImageEffectOpaque]
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		int width = qualityWidth;
		int height = qualityHeight;
		if (UseSourceSize)
		{
			width = source.width;
			height = source.height;
		}
		RenderTextureFormat format = RenderTextureFormat.ARGB32;
		if (HDRreflections)
		{
			format = RenderTextureFormat.ARGBFloat;
		}
		if (_E006 == null || _E006.width != width || _E006.height != height)
		{
			Object.DestroyImmediate(_E006);
			_E006 = new RenderTexture(width, height, 0, format);
			_E006.hideFlags = HideFlags.HideAndDontSave;
			_E006.wrapMode = TextureWrapMode.Clamp;
		}
		int num = 1;
		if (_E007 == null || _E007.width != width / num || _E007.height != height / num)
		{
			Object.DestroyImmediate(_E007);
			_E007 = new RenderTexture(width / num, height / num, 0, format);
			_E007.hideFlags = HideFlags.HideAndDontSave;
			_E007.wrapMode = TextureWrapMode.Clamp;
		}
		if (_E008 == null || _E008.width != width / num || _E008.height != height / num)
		{
			Object.DestroyImmediate(_E008);
			_E008 = new RenderTexture(width / num, height / num, 0, format);
			_E008.hideFlags = HideFlags.HideAndDontSave;
			_E008.wrapMode = TextureWrapMode.Clamp;
		}
		if (_E009 == null || _E009.width != width || _E009.height != height)
		{
			Object.DestroyImmediate(_E009);
			_E009 = new RenderTexture(width, height, 0, RenderTextureFormat.ARGBHalf);
			_E009.hideFlags = HideFlags.HideAndDontSave;
			_E009.wrapMode = TextureWrapMode.Clamp;
		}
		_E00A.SetFloat(_E914._E000(23732), width);
		_E003.SetFloat(_E914._E000(23740), GlobalScale);
		_E003.SetFloat(_E914._E000(23699), bias);
		_E003.SetFloat(_E914._E000(23701), maxGlobalStep);
		_E003.SetFloat(_E914._E000(23708), maxFineStep);
		_E003.SetFloat(_E914._E000(23695), maxDepthCull);
		_E003.SetFloat(_E914._E000(23929), fadePower);
		_E00A.SetFloat(_E914._E000(23929), fadePower);
		_E00A.SetFloat(_E914._E000(23910), fresfade);
		_E00A.SetFloat(_E914._E000(23916), fresrange);
		Matrix4x4 projectionMatrix = GetComponent<Camera>().projectionMatrix;
		if (_E00C)
		{
			for (int i = 0; i < 4; i++)
			{
				projectionMatrix[2, i] = projectionMatrix[2, i] * 0.5f + projectionMatrix[3, i] * 0.5f;
			}
		}
		Matrix4x4 inverse = (projectionMatrix * GetComponent<Camera>().worldToCameraMatrix).inverse;
		Shader.SetGlobalMatrix(_E914._E000(23897), inverse);
		Shader.SetGlobalFloat(_E914._E000(23885), DistanceBlurRadius);
		Shader.SetGlobalFloat(_E914._E000(23841), GrazeBlurPower);
		Shader.SetGlobalFloat(_E914._E000(23825), DistanceBlurStart);
		Shader.SetGlobalFloat(_E914._E000(23814), SSRRcomposeMode);
		Shader.SetGlobalFloat(_E914._E000(24053), (QualitySettings.antiAliasing <= 0 || GetComponent<Camera>().renderingPath != RenderingPath.Forward) ? 0f : 1f);
		_E003.SetMatrix(_E914._E000(24040), projectionMatrix);
		_E003.SetMatrix(_E914._E000(24020), projectionMatrix.inverse);
		_E003.SetMatrix(_E914._E000(24005), GetComponent<Camera>().worldToCameraMatrix.inverse.transpose);
		_E003.SetMatrix(_E914._E000(23985), GetComponent<Camera>().cameraToWorldMatrix);
		_E00A.SetMatrix(_E914._E000(23985), GetComponent<Camera>().cameraToWorldMatrix);
		_E005.SetMatrix(_E914._E000(23985), GetComponent<Camera>().cameraToWorldMatrix);
		_E00A.SetMatrix(_E914._E000(23897), inverse);
		float value = 0f;
		if (enableSkyReflections)
		{
			value = 1f;
		}
		_E003.SetFloat(_E914._E000(23999), value);
		_E00A.SetVector(_E914._E000(23979), new Vector4(DebugScreenFade, ScreenFadePower, ScreenFadeSpread, ScreenFadeEdge));
		_E00A.SetFloat(_E914._E000(23967), UseEdgeTexture);
		_E00A.SetTexture(_E914._E000(23951), EdgeFadeTexture);
		_E00A.SetFloat(_E914._E000(21118), reflectionMultiply);
		_E00A.SetFloat(_E914._E000(21074), convolutionSamples);
		_E005.SetFloat(_E914._E000(21062), ToksvigPower);
		float value2 = 0f;
		float value3 = 0f;
		float value4 = 0f;
		if (GetComponent<Camera>().renderingPath == RenderingPath.Forward)
		{
			value2 = 1f;
		}
		_E00A.SetFloat(_E914._E000(21040), value2);
		_E003.SetFloat(_E914._E000(21040), value2);
		_E005.SetFloat(_E914._E000(21040), value2);
		_E00B.SetFloat(_E914._E000(21040), value2);
		if (GetComponent<Camera>().renderingPath == RenderingPath.DeferredLighting)
		{
			value3 = 1f;
		}
		_E00A.SetFloat(_E914._E000(21029), value3);
		_E003.SetFloat(_E914._E000(21029), value3);
		_E005.SetFloat(_E914._E000(21029), value3);
		_E00B.SetFloat(_E914._E000(21029), value3);
		if (GetComponent<Camera>().renderingPath == RenderingPath.DeferredShading)
		{
			value4 = 1f;
		}
		_E00A.SetFloat(_E914._E000(21017), value4);
		_E003.SetFloat(_E914._E000(21017), value4);
		_E005.SetFloat(_E914._E000(21017), value4);
		_E00B.SetFloat(_E914._E000(21017), value4);
		Graphics.Blit(source, _E006, _E003, 0);
		Graphics.Blit(_E006, _E007, _E004);
		Graphics.Blit(source, _E009, _E005);
		_E00B.SetTexture(_E914._E000(21003), _E009);
		_E00B.SetFloat(_E914._E000(21232), ContactBlurPower);
		_E00B.SetFloat(_E914._E000(23929), fadePower);
		float value5 = 1.3f;
		_E00B.SetFloat(_E914._E000(21222), value5);
		Graphics.Blit(_E007, _E008, _E00B, 0);
		Graphics.Blit(_E008, _E007, _E00B, 1);
		value5 = 0.3f;
		_E00B.SetFloat(_E914._E000(21222), value5);
		Graphics.Blit(_E007, _E008, _E00B, 0);
		Graphics.Blit(_E008, _E007, _E00B, 1);
		_E00A.SetTexture(_E914._E000(21003), _E009);
		_E00A.SetTexture(_E914._E000(21230), _E007);
		Graphics.Blit(source, destination, _E00A);
	}
}
