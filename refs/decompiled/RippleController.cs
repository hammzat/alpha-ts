using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
public class RippleController : MonoBehaviour
{
	[Serializable]
	public class Cycle
	{
		public float CucleSpeed = 0.4f;

		[_E170(0.0001f, 1f, -1f)]
		public Vector2 CucleLengthRelationMinMax = new Vector2(0.01f, 1f);

		[_E170(0f, 1f, -1f)]
		public Vector2 IntensityMinMax = new Vector2(0f, 0.1f);

		private float _time;

		private float _lastCucleLengthRelation = 1f;

		public Vector4 Update(float dt, float intensity)
		{
			_time += dt * CucleSpeed;
			float num = 1f / Mathf.Lerp(CucleLengthRelationMinMax.x, CucleLengthRelationMinMax.y, intensity);
			_time = _E000(_time, _lastCucleLengthRelation, num);
			_lastCucleLengthRelation = num;
			return new Vector4(_time, _lastCucleLengthRelation, Mathf.InverseLerp(IntensityMinMax.x, IntensityMinMax.y, intensity));
		}

		private static float _E000(float _E000, float _E001, float _E002)
		{
			return _E000 * (_E002 / _E001);
		}
	}

	public Texture2D RippleTexture;

	[Header("Water Ripples")]
	public Cycle WaterCucle;

	public int RippleWaveCount = 3;

	public float RippleWaveFreq = 3f;

	[Header("Environment Ripples")]
	public Cycle EnvironmentCucle;

	[Range(0f, 1f)]
	public float WetDropsSpecular = 0.576f;

	[Range(0f, 1f)]
	public float WetDropsGlossness = 0.553f;

	[Range(0f, 1f)]
	public float WetDropsAlbedo = 0.248f;

	[Range(0f, 1f)]
	public float WetDropsNormal = 1f;

	[Range(0f, 3f)]
	public float RippleFakeLightIntensity = 0.4f;

	[Range(0f, 5f)]
	public float RainIntensityRippleScale = 2f;

	[SerializeField]
	private float _weaponRippleTexScale = 8f;

	[SerializeField]
	private bool _forceTriplanar = true;

	[SerializeField]
	private bool _useFakeRippleLight = true;

	[CompilerGenerated]
	private float _E000;

	[CompilerGenerated]
	private static float _E001;

	public float Intensity
	{
		[CompilerGenerated]
		get
		{
			return _E000;
		}
		[CompilerGenerated]
		set
		{
			_E000 = value;
		}
	}

	public static float WeaponRippleTexScale
	{
		[CompilerGenerated]
		get
		{
			return _E001;
		}
		[CompilerGenerated]
		private set
		{
			_E001 = value;
		}
	}

	private void Start()
	{
		if (_forceTriplanar)
		{
			Shader.EnableKeyword(_E914._E000(97903));
		}
		else
		{
			Shader.DisableKeyword(_E914._E000(97903));
		}
		if (_useFakeRippleLight)
		{
			Shader.EnableKeyword(_E914._E000(97877));
		}
		else
		{
			Shader.DisableKeyword(_E914._E000(97877));
		}
	}

	private void Update()
	{
		float deltaTime = Time.deltaTime;
		WeaponRippleTexScale = _weaponRippleTexScale;
		Vector4 vec = WaterCucle.Update(deltaTime, Intensity);
		Shader.SetGlobalVector(_E914._E000(97861), vec);
		Shader.SetGlobalVector(_E914._E000(97851), new Vector4(RippleWaveCount, RippleWaveFreq));
		Vector4 vec2 = EnvironmentCucle.Update(deltaTime, Intensity);
		Shader.SetGlobalVector(_E914._E000(97832), vec2);
		Shader.SetGlobalTexture(_E914._E000(97792), RippleTexture);
		Shader.SetGlobalFloat(_E914._E000(98033), WetDropsSpecular);
		Shader.SetGlobalFloat(_E914._E000(98016), WetDropsGlossness);
		Shader.SetGlobalFloat(_E914._E000(98006), WetDropsAlbedo);
		Shader.SetGlobalFloat(_E914._E000(97991), WetDropsNormal);
		Shader.SetGlobalFloat(_E914._E000(97968), RippleFakeLightIntensity);
		Shader.SetGlobalFloat(_E914._E000(97966), RainIntensityRippleScale);
		if (TOD_Sky.Instance != null)
		{
			Shader.SetGlobalVector(_E914._E000(97924), -TOD_Sky.Instance.SunDirection);
		}
	}
}
