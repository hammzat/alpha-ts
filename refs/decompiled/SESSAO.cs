using UnityEngine;

[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/Sonic Ether/SESSAO")]
[ExecuteInEditMode]
public class SESSAO : MonoBehaviour
{
	private Material m__E000;

	public bool visualizeSSAO;

	private Texture2D m__E001;

	private Texture2D m__E002;

	private bool m__E003;

	[Range(0.02f, 5f)]
	public float radius = 1f;

	[Range(-0.2f, 0.5f)]
	public float bias = 0.1f;

	[Range(0.1f, 3f)]
	public float bilateralDepthTolerance = 0.2f;

	[Range(1f, 5f)]
	public float zThickness = 2.35f;

	[Range(0.5f, 5f)]
	public float occlusionIntensity = 1.3f;

	[Range(1f, 6f)]
	public float sampleDistributionCurve = 1.15f;

	[Range(0f, 1f)]
	public float colorBleedAmount = 1f;

	[Range(0.1f, 3f)]
	public float brightnessThreshold;

	public float drawDistance = 500f;

	public float drawDistanceFadeSize = 1f;

	public bool reduceSelfBleeding = true;

	public bool useDownsampling;

	public bool halfSampling;

	public bool preserveDetails;

	[HideInInspector]
	public Camera attachedCamera;

	private object m__E004;

	private void _E000()
	{
		if (this.m__E004 == null)
		{
			_E001();
		}
	}

	private void _E001()
	{
		this.m__E003 = false;
		Shader shader = Shader.Find(_E914._E000(93123));
		if (!shader)
		{
			this.m__E003 = true;
			return;
		}
		this.m__E000 = new Material(shader);
		attachedCamera = GetComponent<Camera>();
		attachedCamera.depthTextureMode |= DepthTextureMode.Depth;
		attachedCamera.depthTextureMode |= DepthTextureMode.DepthNormals;
		_E004();
		_E003();
		this.m__E004 = new object();
	}

	private void _E002()
	{
		Object.DestroyImmediate(this.m__E000);
		this.m__E004 = null;
	}

	private void _E003()
	{
		this.m__E002 = new Texture2D(3, 3, TextureFormat.Alpha8, mipmap: false);
		this.m__E002.filterMode = FilterMode.Point;
		float[] array = new float[9] { 8f, 1f, 6f, 3f, 0f, 4f, 7f, 2f, 5f };
		for (int i = 0; i < 9; i++)
		{
			Color color = new Color(0f, 0f, 0f, array[i] / 9f);
			int x = i % 3;
			int y = Mathf.FloorToInt((float)i / 3f);
			this.m__E002.SetPixel(x, y, color);
		}
		this.m__E002.Apply();
		this.m__E002.hideFlags = HideFlags.HideAndDontSave;
	}

	private void _E004()
	{
		this.m__E001 = new Texture2D(5, 5, TextureFormat.Alpha8, mipmap: false);
		this.m__E001.filterMode = FilterMode.Point;
		float[] array = new float[25]
		{
			12f, 1f, 10f, 3f, 20f, 5f, 18f, 7f, 16f, 9f,
			24f, 2f, 11f, 6f, 22f, 15f, 8f, 0f, 13f, 19f,
			4f, 21f, 14f, 23f, 17f
		};
		for (int i = 0; i < 25; i++)
		{
			Color color = new Color(0f, 0f, 0f, array[i] / 25f);
			int x = i % 5;
			int y = Mathf.FloorToInt((float)i / 5f);
			this.m__E001.SetPixel(x, y, color);
		}
		this.m__E001.Apply();
		this.m__E001.hideFlags = HideFlags.HideAndDontSave;
	}

	private void Start()
	{
		_E000();
	}

	private void OnEnable()
	{
		_E000();
	}

	private void OnDisable()
	{
		_E002();
	}

	private void Update()
	{
		drawDistance = Mathf.Max(0f, drawDistance);
		drawDistanceFadeSize = Mathf.Max(0.001f, drawDistanceFadeSize);
		bilateralDepthTolerance = Mathf.Max(1E-06f, bilateralDepthTolerance);
	}

	[ImageEffectOpaque]
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		_E000();
		if (this.m__E003)
		{
			Graphics.Blit(source, destination);
			return;
		}
		this.m__E000.hideFlags = HideFlags.HideAndDontSave;
		this.m__E000.SetTexture(_E914._E000(93133), (!preserveDetails) ? this.m__E001 : this.m__E002);
		this.m__E000.SetInt(_E914._E000(93118), preserveDetails ? 1 : 0);
		this.m__E000.SetMatrix(_E914._E000(93102), GetComponent<Camera>().projectionMatrix.inverse);
		RenderTexture temporary = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGBHalf);
		RenderTexture temporary2 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.ARGBHalf);
		RenderTexture temporary3 = RenderTexture.GetTemporary(source.width / 4, source.height / 4, 0, source.format);
		temporary3.wrapMode = TextureWrapMode.Clamp;
		temporary3.filterMode = FilterMode.Bilinear;
		Graphics.Blit(source, temporary3);
		this.m__E000.SetTexture(_E914._E000(93062), temporary3);
		RenderTexture renderTexture = null;
		this.m__E000.SetFloat(_E914._E000(92276), radius);
		this.m__E000.SetFloat(_E914._E000(92285), bias);
		this.m__E000.SetFloat(_E914._E000(92256), bilateralDepthTolerance);
		this.m__E000.SetFloat(_E914._E000(92241), zThickness);
		float value = occlusionIntensity;
		if (Application.isPlaying)
		{
			value = Mathf.Lerp(occlusionIntensity, EnvironmentManager.SsaoIntensity, EnvironmentManager.Daylight);
		}
		this.m__E000.SetFloat(_E914._E000(92254), value);
		this.m__E000.SetFloat(_E914._E000(92228), sampleDistributionCurve);
		this.m__E000.SetFloat(_E914._E000(92220), colorBleedAmount);
		this.m__E000.SetFloat(_E914._E000(92179), drawDistance);
		this.m__E000.SetFloat(_E914._E000(92190), drawDistanceFadeSize);
		this.m__E000.SetFloat(_E914._E000(92401), (!reduceSelfBleeding) ? 0f : 1f);
		this.m__E000.SetFloat(_E914._E000(92390), brightnessThreshold);
		this.m__E000.SetInt(_E914._E000(92378), halfSampling ? 1 : 0);
		this.m__E000.SetInt(_E914._E000(92357), attachedCamera.orthographic ? 1 : 0);
		if (useDownsampling)
		{
			renderTexture = RenderTexture.GetTemporary(source.width / 2, source.height / 2, 0, RenderTextureFormat.ARGBHalf);
			renderTexture.filterMode = FilterMode.Bilinear;
			this.m__E000.SetInt(_E914._E000(92336), 1);
			Graphics.Blit(source, renderTexture, this.m__E000, (colorBleedAmount <= 0.0001f) ? 1 : 0);
		}
		else
		{
			this.m__E000.SetInt(_E914._E000(92336), 0);
			Graphics.Blit(source, temporary, this.m__E000, (colorBleedAmount <= 0.0001f) ? 1 : 0);
		}
		RenderTexture.ReleaseTemporary(temporary3);
		this.m__E000.SetFloat(_E914._E000(92351), 0.1f);
		int pass = ((!attachedCamera.orthographic) ? 2 : 6);
		if (attachedCamera.orthographic)
		{
			this.m__E000.SetFloat(_E914._E000(92332), attachedCamera.nearClipPlane);
			this.m__E000.SetFloat(_E914._E000(92311), attachedCamera.farClipPlane);
		}
		if (useDownsampling)
		{
			this.m__E000.SetVector(_E914._E000(92315), new Vector2(2f, 0f));
			Graphics.Blit(renderTexture, temporary2, this.m__E000, pass);
			RenderTexture.ReleaseTemporary(renderTexture);
			this.m__E000.SetVector(_E914._E000(92315), new Vector2(0f, 2f));
			Graphics.Blit(temporary2, temporary, this.m__E000, pass);
			this.m__E000.SetVector(_E914._E000(92315), new Vector2(2f, 0f));
			Graphics.Blit(temporary, temporary2, this.m__E000, pass);
			this.m__E000.SetVector(_E914._E000(92315), new Vector2(0f, 2f));
			Graphics.Blit(temporary2, temporary, this.m__E000, pass);
		}
		else
		{
			this.m__E000.SetVector(_E914._E000(92315), new Vector2(1f, 0f));
			Graphics.Blit(temporary, temporary2, this.m__E000, pass);
			this.m__E000.SetVector(_E914._E000(92315), new Vector2(0f, 1f));
			Graphics.Blit(temporary2, temporary, this.m__E000, pass);
			this.m__E000.SetVector(_E914._E000(92315), new Vector2(1f, 0f));
			Graphics.Blit(temporary, temporary2, this.m__E000, pass);
			this.m__E000.SetVector(_E914._E000(92315), new Vector2(0f, 1f));
			Graphics.Blit(temporary2, temporary, this.m__E000, pass);
		}
		RenderTexture.ReleaseTemporary(temporary2);
		this.m__E000.SetTexture(_E914._E000(92316), temporary);
		if (!visualizeSSAO)
		{
			Graphics.Blit(source, destination, this.m__E000, 3);
		}
		else
		{
			Graphics.Blit(source, destination, this.m__E000, 5);
		}
		RenderTexture.ReleaseTemporary(temporary);
	}
}
