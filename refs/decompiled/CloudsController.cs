using System;
using UnityEngine;
using UnityEngine.Rendering;

[ExecuteInEditMode]
public class CloudsController : MonoBehaviour
{
	[Serializable]
	public class CloudAutomatization
	{
		[Header("midnight(left) sunrize/sunset(center) midday(right)")]
		public Gradient CloudColor;

		public Gradient SunMultyplyer;

		public Gradient BottomReflections;

		public Gradient CloudySun;

		[Range(0f, 1f)]
		public float CloudColorOvercast;

		[Range(0f, 1f)]
		public float SunMultyplyerOvercast;

		[Range(0f, 50f)]
		public float PlanetSizeOvercast;

		public void Update(CloudLayer[] cloudLayers)
		{
			TOD_Sky instance = TOD_Sky.Instance;
			float y = instance.SunDirection.y;
			y = (y + 1f) * 0.5f;
			Color color = CloudColor.Evaluate(y);
			color *= 1f - instance.Atmosphere.Fogginess * CloudColorOvercast;
			Color color2 = SunMultyplyer.Evaluate(y);
			color2 = WeatherController.ToDController._E003(color2, 1f - TOD_Sky.Instance.Atmosphere.Fogginess);
			color2 *= 1f - instance.Atmosphere.Fogginess * SunMultyplyerOvercast;
			Color color3 = BottomReflections.Evaluate(y);
			Color color4 = CloudySun.Evaluate(y);
			float num = 3f + instance.Atmosphere.Fogginess * PlanetSizeOvercast;
			foreach (CloudLayer cloudLayer in cloudLayers)
			{
				cloudLayer._E003(_E914._E000(97311), color);
				cloudLayer._E003(_E914._E000(97291), color2);
				cloudLayer._E003(_E914._E000(97524), color3);
				cloudLayer._E003(_E914._E000(97513), color4);
				cloudLayer._E004(_E914._E000(97494), num);
			}
		}
	}

	[Serializable]
	public class CloudLayer
	{
		public bool Enabled;

		[Range(0f, 1f)]
		public float RoughnessMin;

		[Range(0f, 1f)]
		public float NoiseMapRoughness;

		[Range(-1f, 1f)]
		public float DensityShift;

		[Space(16f)]
		public float Height = 400f;

		public float Curviness = 1f;

		public float Scale = 0.1f;

		[Space(16f)]
		public float CloudPositionMultyply = 1f;

		public Vector2 CloudPositionShift;

		[Space(16f)]
		[Range(0f, 1f)]
		public float ShadowStrength;

		[HideInInspector]
		public bool DrawLight;

		private Material _cloudMaterial;

		private Material _lightMaterial;

		private Material _pointLightMaterial;

		private Material[] _materials;

		private Texture _lightMap;

		private Vector4 _matTransform;

		private Vector4 _lightPosition;

		private Color _lightIntensity;

		private Color _pointLightIntensity;

		public float Density { private get; set; }

		public float FogDensity
		{
			set
			{
				_cloudMaterial.SetFloat(_E914._E000(97474), value);
			}
		}

		public float _E000()
		{
			return Density + DensityShift;
		}

		public void _E001(Texture _E000, Vector4 _E001, Vector4 _E002)
		{
			_lightMap = _E000;
			_matTransform = _E001;
			_lightPosition = _E002;
		}

		public void _E002(Color _E000, Color _E001)
		{
			_lightIntensity = _E000;
			_pointLightIntensity = _E001;
		}

		public void _E003(string _E000, Color _E001)
		{
			_cloudMaterial.SetColor(_E000, _E001);
		}

		public void _E004(string _E000, float _E001)
		{
			_cloudMaterial.SetFloat(_E000, _E001);
		}

		public void _E005(bool _E000 = true)
		{
			if (_E000)
			{
				_cloudMaterial = UnityEngine.Object.Instantiate(Instance.CloudMaterial);
				_lightMaterial = UnityEngine.Object.Instantiate(Instance.CloudLightMaterial);
				_pointLightMaterial = UnityEngine.Object.Instantiate(Instance.CloudPointLightMaterial);
				_materials = new Material[3] { _cloudMaterial, _lightMaterial, _pointLightMaterial };
			}
			else
			{
				_cloudMaterial.CopyPropertiesFromMaterial(Instance.CloudMaterial);
			}
			Material[] materials = _materials;
			foreach (Material material in materials)
			{
				material.SetFloat(_E914._E000(97486), RoughnessMin);
				material.SetFloat(_E914._E000(97443), NoiseMapRoughness);
				material.SetFloat(_E914._E000(97435), Density + DensityShift);
				material.SetFloat(_E914._E000(97413), Curviness);
				material.SetFloat(_E914._E000(97653), Scale);
				material.SetFloat(_E914._E000(97633), Height);
			}
		}

		public WeatherController.double2 _E006(WeatherController.double2 _E000)
		{
			_E000 *= (double)CloudPositionMultyply;
			_E000 += (WeatherController.double2)CloudPositionShift;
			_E000.x %= 100.0;
			return _E000;
		}

		public void Update(int index, int layer)
		{
			if (Enabled)
			{
				Vector2 vector = _E006(Instance.CloudPosition);
				float value = Density + DensityShift;
				_cloudMaterial.SetVector(_E914._E000(97645), vector);
				_cloudMaterial.SetFloat(_E914._E000(97435), value);
				_cloudMaterial.SetFloat(_E914._E000(97630), Mathf.Lerp(0.5f, 0f, 0f - Density));
				_cloudMaterial.SetInt(_E914._E000(97587), (index != 0) ? 1 : 0);
				_cloudMaterial.renderQueue = 2520 + index;
				Graphics.DrawMesh(Instance.m__E001, Matrix4x4.identity, _cloudMaterial, layer, null, 0, null, castShadows: false, receiveShadows: false);
				if (DrawLight)
				{
					_lightMaterial.SetVector(_E914._E000(97645), vector);
					_lightMaterial.SetVector(_E914._E000(96446), _matTransform);
					_lightMaterial.SetTexture(_E914._E000(97599), _lightMap);
					_lightMaterial.SetColor(_E914._E000(17444), _lightIntensity);
					_lightMaterial.SetFloat(_E914._E000(97435), value);
					Graphics.DrawMesh(Instance.m__E001, Matrix4x4.identity, _lightMaterial, layer, null, 0, null, castShadows: false, receiveShadows: false);
					_pointLightMaterial.SetVector(_E914._E000(97645), vector);
					_pointLightMaterial.SetVector(_E914._E000(22540), _lightPosition);
					_pointLightMaterial.SetColor(_E914._E000(17444), _pointLightIntensity);
					_pointLightMaterial.SetFloat(_E914._E000(97435), value);
					Graphics.DrawMesh(Instance.m__E001, Matrix4x4.identity, _pointLightMaterial, layer, null, 0, null, castShadows: false, receiveShadows: false);
				}
			}
		}
	}

	[Serializable]
	public class CloudShadows
	{
		public Material CloudShadowMaterial;

		public int TextureSize = 512;

		public float Blur;

		public float ViewDistance = 1000f;

		public float ShadowScale = 1f;

		private Material _cloudShadowMaterial;

		private Transform _playerT;

		private Transform _lightT;

		private RenderTexture _renderTexture0;

		private RenderTexture _renderTexture1;

		private Light _light;

		public void _E000(Transform _E000, Transform _E001)
		{
			_renderTexture0 = new RenderTexture(TextureSize, TextureSize, 0, RenderTextureFormat.ARGB32);
			_renderTexture1 = new RenderTexture(TextureSize, TextureSize, 0, RenderTextureFormat.ARGB32);
			_playerT = _E000;
			_lightT = _E001;
			_light = _E001.GetComponent<Light>();
			_light.cookie = _renderTexture0;
			_light.cookieSize = ViewDistance * 2f;
			_cloudShadowMaterial = UnityEngine.Object.Instantiate(CloudShadowMaterial);
		}

		public void _E001(CloudLayer[] _E000, WeatherController.double2 _E001)
		{
			if (_playerT == null)
			{
				return;
			}
			_lightT.position = _playerT.position;
			RenderTexture active = RenderTexture.active;
			float num = Mathf.Clamp01(Mathf.Clamp01(1f - Math.Abs(_lightT.forward.y) * 20f) * 4f);
			Graphics.SetRenderTarget(_renderTexture0);
			_E868._E007(Color.white, null, BlendMode.One, BlendMode.Zero);
			if (num < 0.999999f)
			{
				_cloudShadowMaterial.SetVector(_E914._E000(90323), _lightT.forward);
				_cloudShadowMaterial.SetMatrix(_E914._E000(97573), _lightT.localToWorldMatrix);
				foreach (CloudLayer cloudLayer in _E000)
				{
					if (cloudLayer.Enabled)
					{
						_cloudShadowMaterial.SetFloat(_E914._E000(97486), cloudLayer.RoughnessMin);
						_cloudShadowMaterial.SetFloat(_E914._E000(97443), cloudLayer.NoiseMapRoughness);
						_cloudShadowMaterial.SetFloat(_E914._E000(97435), cloudLayer._E000());
						_cloudShadowMaterial.SetFloat(_E914._E000(97413), cloudLayer.Curviness);
						_cloudShadowMaterial.SetFloat(_E914._E000(97653), cloudLayer.Scale);
						_cloudShadowMaterial.SetVector(_E914._E000(97645), (Vector2)cloudLayer._E006(_E001));
						_cloudShadowMaterial.SetFloat(_E914._E000(97554), ShadowScale / cloudLayer.Height);
						_cloudShadowMaterial.SetFloat(_E914._E000(97565), cloudLayer.ShadowStrength);
						_E868._E00A(_cloudShadowMaterial, null);
					}
				}
			}
			if (num > 1E-07f)
			{
				float num2 = 1f;
				foreach (CloudLayer cloudLayer2 in _E000)
				{
					if (cloudLayer2.Enabled)
					{
						num2 *= (0.5f - cloudLayer2._E000() * 0.5f) * (1f - cloudLayer2.ShadowStrength);
					}
				}
				float num3 = num2 * num;
				float num4 = 1f - num;
				_E868._E005(_renderTexture0, new Color(num3, num3, num3, num3), new Color(num4, num4, num4, num4), _renderTexture1);
				Graphics.Blit(_renderTexture1, _renderTexture0);
			}
			if (Blur > 0f)
			{
				_E868._E000(_renderTexture0, _renderTexture1, Blur);
			}
			RenderTexture.active = active;
		}
	}

	public static CloudsController Instance;

	public Mesh Icosphere;

	public Material CloudMaterial;

	public Material CloudShadowMaterial;

	public Material CloudLightMaterial;

	public Material CloudPointLightMaterial;

	public float FogDensityMultyplier = 1f;

	public CloudLayer[] CloudLayers;

	public CloudShadows Shadows;

	public CloudAutomatization Automatization;

	public WeatherController.double2 CloudPosition;

	private float m__E000;

	private Mesh m__E001;

	private bool _E002;

	public float FogDensity
	{
		set
		{
			value *= FogDensityMultyplier;
			CloudLayer[] cloudLayers = CloudLayers;
			foreach (CloudLayer cloudLayer in cloudLayers)
			{
				cloudLayer.FogDensity = value;
			}
		}
	}

	public float Density
	{
		get
		{
			return this.m__E000;
		}
		set
		{
			this.m__E000 = value;
			CloudLayer[] cloudLayers = CloudLayers;
			foreach (CloudLayer cloudLayer in cloudLayers)
			{
				cloudLayer.Density = value;
			}
		}
	}

	private void Awake()
	{
		Instance = this;
	}

	private void OnValidate()
	{
		if (base.gameObject.activeInHierarchy)
		{
			Instance = this;
			if (!_E002)
			{
				Start();
				_E002 = true;
			}
		}
	}

	public void _E000()
	{
		Start();
	}

	private void Start()
	{
		this.m__E001 = UnityEngine.Object.Instantiate(Icosphere);
		this.m__E001.bounds = new Bounds(Vector3.zero, Vector3.one * 12000000f);
		CloudLayer[] cloudLayers = CloudLayers;
		foreach (CloudLayer cloudLayer in cloudLayers)
		{
			cloudLayer._E005();
		}
	}

	public void _E001(Transform _E000)
	{
		Shadows._E000(_E000, TOD_Sky.Instance.Components.LightTransform);
	}

	private void Update()
	{
		Automatization.Update(CloudLayers);
		int layer = base.gameObject.layer;
		for (int i = 0; i < CloudLayers.Length; i++)
		{
			CloudLayers[i].Update(i, layer);
		}
		Shadows._E001(CloudLayers, CloudPosition);
	}
}
