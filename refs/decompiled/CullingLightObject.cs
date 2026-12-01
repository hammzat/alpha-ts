using UnityEngine;

[ExecuteInEditMode]
public class CullingLightObject : CullingObject
{
	[SerializeField]
	private Light _light;

	[SerializeField]
	private float _fadeStartDistance = 50f;

	[SerializeField]
	private float _fadeEndDistance = 80f;

	[SerializeField]
	private AnimationCurve _fadeCurve = AnimationCurve.EaseInOut(0f, 1f, 1f, 0f);

	[SerializeField]
	private bool _useLightIntensityFromEditor;

	[SerializeField]
	[Range(0f, 8f)]
	private float _maxLightIntensity = 5f;

	[SerializeField]
	private bool _takeFlareParametersFromThisScript;

	private new float m__E000;

	private new bool m__E001 = true;

	private bool _E002 = true;

	private float _E003 = 1f;

	public float CurrentLightIntensity => _maxLightIntensity * _E003;

	public bool IsLightEnabled => _E002;

	public bool TakeFlareParametersFromCullingLight => _takeFlareParametersFromThisScript;

	public new void _E000(float _E000)
	{
		_E003 = _E000;
	}

	protected void Awake()
	{
		_E003 = 1f;
		_light = GetComponent<Light>();
		if (_light == null)
		{
			Debug.LogWarning(_E914._E000(95578) + base.gameObject.name + _E914._E000(95566));
			return;
		}
		if (!_useLightIntensityFromEditor)
		{
			this.m__E000 = _light.intensity;
		}
		else
		{
			this.m__E000 = _maxLightIntensity;
		}
		this.m__E001 = _light.enabled;
		CullDistance = _fadeEndDistance;
		if (_light.type == LightType.Point)
		{
			base.Radius = _light.range;
		}
	}

	public override void _E2DE()
	{
		if (_E002)
		{
			if (_light != null)
			{
				_light.enabled = true;
			}
			base._E2DE();
		}
	}

	public override void _E2DF()
	{
		if (_E002)
		{
			if (_light != null)
			{
				_light.enabled = false;
			}
			base._E2DF();
		}
	}

	protected override void Update()
	{
		base.Update();
		float num = Mathf.Sqrt(CullingManager._E003(base.Index));
		float time = Mathf.Clamp01((num - _fadeStartDistance) / (_fadeEndDistance - _fadeStartDistance));
		float num2 = _fadeCurve.Evaluate(time);
		if (_light != null)
		{
			_light.intensity = ((!CullingManager._E004() || !Mathf.Approximately(num2, 0f)) ? (this.m__E000 * num2) : this.m__E000);
			_light.intensity *= _E003;
		}
	}

	public new void _E001(bool _E000)
	{
		_E002 = _E000;
	}

	protected void OnDisable()
	{
		_E003 = 1f;
		if (_light != null)
		{
			_light.intensity = this.m__E000;
		}
	}

	protected override void OnDestroy()
	{
		_E003 = 1f;
		base.OnDestroy();
		if (_light != null)
		{
			_light.intensity = this.m__E000;
			_light.enabled = this.m__E001;
		}
	}
}
