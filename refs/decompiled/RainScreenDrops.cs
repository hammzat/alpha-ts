using UnityEngine;

[DisallowMultipleComponent]
public class RainScreenDrops : MonoBehaviour
{
	[Space(10f)]
	private const string m__E000 = "_DudvMap";

	private const string m__E001 = "_Refraction";

	private const string _E002 = "_Intensity";

	[Header("Appearance settings")]
	[SerializeField]
	private Shader _blitShader;

	[Range(0f, 1f)]
	[SerializeField]
	private float _intensity = 1f;

	[SerializeField]
	private float _refraction = 0.1f;

	[SerializeField]
	private float _refractionWithoutGlass = 0.1f;

	[SerializeField]
	private int _downsamplingCount = 7;

	[SerializeField]
	[Header("Drops settings")]
	private AnimationCurve _dropScaleCurve;

	[SerializeField]
	private int _dropsAmount = 32;

	[SerializeField]
	private float _rainDropsDelay = 0.1f;

	[SerializeField]
	private Vector2 _dropScale = new Vector2(0.025f, 0.6f);

	[SerializeField]
	private float _dropLifetime = 25f;

	[SerializeField]
	private float _dropLifetimeWithoutGlass = 10f;

	[SerializeField]
	private bool _isDropsShouldMove;

	[SerializeField]
	private int _maxDropsAtOnce = 4;

	[SerializeField]
	private Material _dropMaterial;

	[SerializeField]
	private float _scaleMultiplierWithoutGlass = 3f;

	private Material _E003;

	public RenderTexture DuDvMap;

	private RenderTexture _E004;

	private GameObject _E005;

	private _E8A2 _E006;

	private float _E007 = 25f;

	private float _E008;

	private bool _E009;

	private DepthPhotograper _E00A;

	[HideInInspector]
	public int Mode;

	[HideInInspector]
	[SerializeField]
	public float InputMinL;

	[HideInInspector]
	[SerializeField]
	public float InputMaxL = 255f;

	[SerializeField]
	[HideInInspector]
	public float InputGammaL = 1f;

	[HideInInspector]
	[SerializeField]
	public float InputMinR;

	[SerializeField]
	[HideInInspector]
	public float InputMaxR = 255f;

	[SerializeField]
	[HideInInspector]
	public float InputGammaR = 1f;

	[SerializeField]
	[HideInInspector]
	public float InputMinG;

	[SerializeField]
	[HideInInspector]
	public float InputMaxG = 255f;

	[SerializeField]
	[HideInInspector]
	public float InputGammaG = 1f;

	[SerializeField]
	[HideInInspector]
	public float InputMinB;

	[SerializeField]
	[HideInInspector]
	public float InputMaxB = 255f;

	[SerializeField]
	[HideInInspector]
	public float InputGammaB = 1f;

	[SerializeField]
	[HideInInspector]
	public float OutputMinL;

	[SerializeField]
	[HideInInspector]
	public float OutputMaxL = 255f;

	[HideInInspector]
	[SerializeField]
	public float OutputMinR;

	[HideInInspector]
	[SerializeField]
	public float OutputMaxR = 255f;

	[SerializeField]
	[HideInInspector]
	public float OutputMinG;

	[SerializeField]
	[HideInInspector]
	public float OutputMaxG = 255f;

	[HideInInspector]
	[SerializeField]
	public float OutputMinB;

	[SerializeField]
	[HideInInspector]
	public float OutputMaxB = 255f;

	public float Intensity
	{
		get
		{
			return _intensity;
		}
		set
		{
			_intensity = Mathf.Clamp01(value);
			if (_E006 != null)
			{
				_E006.Intensity = _intensity;
			}
		}
	}

	public void _E000(bool _E000)
	{
		_E009 = _E000;
		if (_E006 != null)
		{
			_E006._E005(_E000);
		}
	}

	public void _E001(DepthPhotograper _E000)
	{
		_E8A3.IsDropsShouldMove = _isDropsShouldMove;
		_E006 = new _E8A2(_dropScaleCurve, DuDvMap, _dropsAmount, _rainDropsDelay, _dropScale, _dropLifetime, _dropLifetimeWithoutGlass, _maxDropsAtOnce, GetComponent<Camera>(), _dropMaterial, _E000, _scaleMultiplierWithoutGlass);
		_E00A = _E000;
		_E006._E005(_E009);
		_E003 = new Material(_blitShader)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
		_E003.SetTexture(_E914._E000(92650), DuDvMap);
		_E008 = _E007 + 3f;
	}

	private void OnValidate()
	{
		if (_E006 != null)
		{
			_E006._E000(_dropScaleCurve, DuDvMap, _dropsAmount, _rainDropsDelay, _dropScale, _dropLifetime, _dropLifetimeWithoutGlass, _maxDropsAtOnce, GetComponent<Camera>(), _dropMaterial, _E00A, _scaleMultiplierWithoutGlass);
			_E006._E005(_E009);
		}
	}

	private void Update()
	{
		if (_E006 != null)
		{
			if (Mathf.Abs(_intensity) < 0.1f)
			{
				_E008 += Time.deltaTime;
			}
			else
			{
				_E008 = 0f;
			}
			_E006.Update(Time.deltaTime);
		}
	}

	protected void OnRenderImage(RenderTexture source, RenderTexture destanation)
	{
		if (DuDvMap == null || _E008 > _E007 || _E006 == null || !DuDvMap.IsCreated())
		{
			Graphics.Blit(source, destanation);
			return;
		}
		_E003.SetFloat(_E914._E000(92613), (!_E009) ? _refractionWithoutGlass : _refraction);
		_E003.SetFloat(_E914._E000(62500), _intensity);
		if (Mode == 0)
		{
			_E003.SetVector(_E914._E000(93823), new Vector4(InputMinL / 255f, InputMinL / 255f, InputMinL / 255f, 1f));
			_E003.SetVector(_E914._E000(93797), new Vector4(InputMaxL / 255f, InputMaxL / 255f, InputMaxL / 255f, 1f));
			_E003.SetVector(_E914._E000(93779), new Vector4(InputGammaL, InputGammaL, InputGammaL, 1f));
			_E003.SetVector(_E914._E000(93791), new Vector4(OutputMinL / 255f, OutputMinL / 255f, OutputMinL / 255f, 1f));
			_E003.SetVector(_E914._E000(93764), new Vector4(OutputMaxL / 255f, OutputMaxL / 255f, OutputMaxL / 255f, 1f));
		}
		else
		{
			_E003.SetVector(_E914._E000(93823), new Vector4(InputMinR / 255f, InputMinG / 255f, InputMinB / 255f, 1f));
			_E003.SetVector(_E914._E000(93797), new Vector4(InputMaxR / 255f, InputMaxG / 255f, InputMaxB / 255f, 1f));
			_E003.SetVector(_E914._E000(93779), new Vector4(InputGammaR, InputGammaG, InputGammaB, 1f));
			_E003.SetVector(_E914._E000(93791), new Vector4(OutputMinR / 255f, OutputMinG / 255f, OutputMinB / 255f, 1f));
			_E003.SetVector(_E914._E000(93764), new Vector4(OutputMaxR / 255f, OutputMaxG / 255f, OutputMaxB / 255f, 1f));
		}
		RenderTexture temporary = RenderTexture.GetTemporary(512, 512, 0);
		RenderTexture temporary2 = RenderTexture.GetTemporary(256, 256, 0);
		Graphics.Blit(source, temporary);
		for (int i = 0; i < _downsamplingCount; i++)
		{
			Graphics.Blit(temporary, temporary2);
			Graphics.Blit(temporary2, temporary);
		}
		_E003.SetTexture(_E914._E000(93745), temporary);
		Graphics.Blit(source, destanation, _E003);
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
	}

	private void OnDestroy()
	{
		if (_E006 != null)
		{
			_E006._E001();
		}
	}
}
