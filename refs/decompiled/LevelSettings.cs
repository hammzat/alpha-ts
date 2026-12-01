using UnityEngine;
using UnityEngine.Rendering;

[AddComponentMenu("Scripts/Game/Components/LevelSettings")]
public class LevelSettings : MonoBehaviour
{
	public bool USE;

	public bool TodInUse;

	public Camera CameraPrefab;

	public Material skybox;

	[Header("Ambient")]
	public AmbientMode AmbientMode;

	public Color SkyColor;

	public Color EquatorColor = new Color(0.6039216f, 54f / 85f, 0.6509804f);

	public Color GroundColor = new Color(0.6039216f, 54f / 85f, 0.6509804f);

	public float AmbientIntensity;

	public bool IsRainyMap;

	public Texture2D RainDistort;

	public Texture2D RainMask;

	[Header("Fog")]
	public bool fog;

	public Color fogColor;

	public float fogDensity;

	public float fogEndDistance;

	public FogMode fogMode;

	public float fogStartDistance;

	private Color m__E000;

	private float m__E001;

	private bool _E002;

	private Color _E003;

	private float _E004;

	private float _E005;

	private FogMode _E006;

	private float _E007;

	private float _E008;

	private Material _E009;

	[Header("Sun")]
	public Color SunColor = new Color32(byte.MaxValue, 209, 145, byte.MaxValue);

	public float SunScratchesIntensity = 6f;

	public float SunShaftsIntensity = 0.2f;

	public float SunShaftsDensity = 0.15f;

	public bool SunLensFlares = true;

	public bool SunBackGroung = true;

	public float LyingWater;

	[Range(0f, 1f)]
	public float DirectionLightShadowForUnshadowedShaders;

	private void Awake()
	{
		if (USE)
		{
			_E000();
		}
		_E049<LevelSettings>._E000(this);
	}

	public void OnDestroy()
	{
		_E049<LevelSettings>._E001(this);
	}

	private void OnValidate()
	{
		if (USE)
		{
			_E000();
		}
	}

	public void _E000()
	{
		if (TodInUse)
		{
			RenderSettings.fog = false;
			RenderSettings.skybox = null;
			return;
		}
		RenderSettings.ambientMode = AmbientMode;
		RenderSettings.ambientEquatorColor = EquatorColor;
		RenderSettings.ambientGroundColor = GroundColor;
		RenderSettings.ambientSkyColor = SkyColor;
		RenderSettings.ambientLight = SkyColor;
		RenderSettings.ambientIntensity = AmbientIntensity;
		RenderSettings.fog = fog;
		RenderSettings.fogColor = fogColor;
		RenderSettings.fogDensity = fogDensity;
		RenderSettings.fogEndDistance = fogEndDistance;
		RenderSettings.fogMode = fogMode;
		RenderSettings.fogStartDistance = fogStartDistance;
		RenderSettings.skybox = skybox;
		Shader.SetGlobalFloat(_E914._E000(44985), DirectionLightShadowForUnshadowedShaders);
		Shader.SetGlobalFloat(_E914._E000(44947), LyingWater);
	}

	public void _E001()
	{
		AmbientMode = RenderSettings.ambientMode;
		EquatorColor = RenderSettings.ambientEquatorColor;
		GroundColor = RenderSettings.ambientGroundColor;
		SkyColor = RenderSettings.ambientSkyColor;
		if (AmbientMode == AmbientMode.Flat)
		{
			SkyColor = RenderSettings.ambientLight;
		}
		AmbientIntensity = RenderSettings.ambientIntensity;
		fog = RenderSettings.fog;
		fogColor = RenderSettings.fogColor;
		fogDensity = RenderSettings.fogDensity;
		fogEndDistance = RenderSettings.fogEndDistance;
		fogMode = RenderSettings.fogMode;
		fogStartDistance = RenderSettings.fogStartDistance;
		skybox = RenderSettings.skybox;
	}
}
