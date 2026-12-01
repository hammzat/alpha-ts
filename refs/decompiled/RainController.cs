using System.Runtime.CompilerServices;
using UnityEngine;

public class RainController : MonoBehaviour
{
	public enum ERainIntensity
	{
		None,
		Low,
		Med,
		High
	}

	[SerializeField]
	private DepthPhotograper _depthPhotograper;

	[SerializeField]
	private RainSplashController _rainSplashController;

	[SerializeField]
	private RainFallDrops _rainFallDrops;

	[SerializeField]
	private WetRenderer _wetRenderer;

	[SerializeField]
	private RippleController _rippleController;

	[SerializeField]
	private Vector2 _fallingVectorTst;

	[Range(0f, 1f)]
	[SerializeField]
	private float _intensityDebug;

	[Range(0f, 1f)]
	[SerializeField]
	private float _wetIntensity;

	[_E170(0f, 1f, -1f)]
	public Vector2 PuddleWaterLevel = new Vector2(0f, 0.95f);

	private RainScreenDrops m__E000;

	private ScreenWater m__E001;

	private static Vector3 m__E002;

	private readonly _E5B9 m__E003 = new _E5B9(64);

	private static float _E004;

	private Transform _E005;

	[CompilerGenerated]
	private static bool _E006;

	public static float Intensity => _E004;

	public static ERainIntensity IntensityType
	{
		get
		{
			if (Intensity > 0.7f)
			{
				return ERainIntensity.High;
			}
			if (Intensity > 0.2f)
			{
				return ERainIntensity.Med;
			}
			if (Intensity > 0.01f)
			{
				return ERainIntensity.Low;
			}
			return ERainIntensity.None;
		}
	}

	public static bool IsCameraUnderRain
	{
		[CompilerGenerated]
		get
		{
			return _E006;
		}
		[CompilerGenerated]
		private set
		{
			_E006 = value;
		}
	}

	public float WetIntensity
	{
		get
		{
			return _wetIntensity;
		}
		set
		{
			_wetIntensity = value;
		}
	}

	public static Vector3 FallingVectorV3 => RainController.m__E002;

	public Vector2 FallingVector
	{
		get
		{
			return new Vector2(RainController.m__E002.x, RainController.m__E002.z);
		}
		set
		{
			this.m__E003._E001(value);
			value = this.m__E003.Average;
			RainController.m__E002 = new Vector3(value.x, _rainFallDrops.FallingVector.y, value.y);
		}
	}

	private bool _E000()
	{
		if (_E005 == null || _depthPhotograper == null)
		{
			return false;
		}
		float num = _depthPhotograper._E004(_E005.position).y - _E005.position.y;
		return num < 0f;
	}

	private void Awake()
	{
		_E6C3._E001 += _E001;
		_rainFallDrops._E000();
	}

	private void OnDestroy()
	{
		_E6C3._E001 -= _E001;
	}

	private void _E001()
	{
		Camera camera = _E6C3.Camera;
		_E005 = camera.transform;
		_depthPhotograper._E000(camera);
		_rainSplashController._E000(camera);
		this.m__E000 = camera.GetComponent<RainScreenDrops>();
		if (this.m__E000 != null)
		{
			this.m__E000._E001(_depthPhotograper);
		}
		this.m__E001 = camera.GetComponent<ScreenWater>();
		if (this.m__E001 != null)
		{
			this.m__E001._E000(camera, _depthPhotograper);
		}
	}

	private void Update()
	{
		IsCameraUnderRain = _E000();
	}

	public void _E002(float _E000)
	{
		Shader.SetGlobalFloat(_E914._E000(44947), Mathf.LerpUnclamped(PuddleWaterLevel.x, PuddleWaterLevel.y, _E000));
	}

	public void _E003(float _E000)
	{
		Shader.SetGlobalFloat(_E914._E000(96515), _E004);
		_rainSplashController.Intensity = _E000;
		_rainFallDrops.Intensity = _E000;
		_rippleController.Intensity = _E000;
		_wetRenderer.Intensity = _E000;
		_E004 = _E000;
		if (this.m__E000 != null)
		{
			this.m__E000.Intensity = _E000;
		}
		if (this.m__E001 != null)
		{
			this.m__E001.Intensity = _E000;
		}
		if (Mathf.Abs(_E004) < Mathf.Epsilon)
		{
			Shader.DisableKeyword(_E914._E000(96524));
		}
		else
		{
			Shader.EnableKeyword(_E914._E000(96524));
		}
	}
}
