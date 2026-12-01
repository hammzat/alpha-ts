using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class EnvironmentManager : MonoBehaviour
{
	public enum EnvironmentType
	{
		Outdoor,
		Indoor
	}

	private static float m__E000;

	private static bool m__E001;

	private static float m__E002;

	public static EnvironmentType Environment;

	public EnvironmentType FormerEnvironment;

	public AudioSource OutdoorSource;

	public AudioSource OutdoorMixSource;

	public AudioSource IndoorSource;

	public AudioSource Rain1;

	public AudioSource Rain2;

	public bool WeatherIsStatic;

	private Coroutine m__E003;

	private static float _E004;

	private static EnvironmentType _E005;

	public float NightBlendStart = 0.1f;

	public float NightBlendEnd;

	private AudioSource _E006;

	private RainController.ERainIntensity _E007;

	private static bool _E008;

	[Header("Rain")]
	public AudioClip[] OutdoorRainClips;

	public AudioClip[] IndoorRainClips;

	private static Action _E009;

	[CompilerGenerated]
	private static Collider _E00A;

	[CompilerGenerated]
	private static float _E00B;

	[CompilerGenerated]
	private static float _E00C;

	[CompilerGenerated]
	private static Color _E00D;

	[CompilerGenerated]
	private static float _E00E;

	public static Collider PlayerCollider
	{
		[CompilerGenerated]
		get
		{
			return _E00A;
		}
		[CompilerGenerated]
		set
		{
			_E00A = value;
		}
	}

	public static float Daylight
	{
		[CompilerGenerated]
		get
		{
			return _E00B;
		}
		[CompilerGenerated]
		private set
		{
			_E00B = value;
		}
	}

	public static float HarmonicsDaylight
	{
		[CompilerGenerated]
		get
		{
			return _E00C;
		}
		[CompilerGenerated]
		private set
		{
			_E00C = value;
		}
	}

	public static Color IndorColor
	{
		[CompilerGenerated]
		get
		{
			return _E00D;
		}
		[CompilerGenerated]
		private set
		{
			_E00D = value;
		}
	}

	public static float SsaoIntensity
	{
		[CompilerGenerated]
		get
		{
			return _E00E;
		}
		[CompilerGenerated]
		private set
		{
			_E00E = value;
		}
	}

	public static event Action _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_E009 = (Action)Delegate.Combine(_E009, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_E009 = (Action)Delegate.Remove(_E009, value);
		}
	}

	static EnvironmentManager()
	{
		EnvironmentManager.m__E000 = 0.25f;
		_E004 = 1f;
		_E008 = true;
	}

	public static void _E000(bool _E000, float _E001, Color _E002, float _E003, float _E004, bool _E005)
	{
		EnvironmentManager.m__E001 = _E000;
		EnvironmentManager.m__E000 = _E003;
		EnvironmentType environmentType = (_E000 ? EnvironmentType.Indoor : EnvironmentType.Outdoor);
		if (_E000)
		{
			EnvironmentManager._E004 = _E001;
		}
		_E008 = _E005;
		IndorColor = _E002;
		SsaoIntensity = _E004;
		if (EnvironmentManager._E005 != environmentType)
		{
			Environment = environmentType;
			if (_E049<BetterAudio>.Instantiated)
			{
				_E049<BetterAudio>.Instance._E001(environmentType);
			}
			EnvironmentManager._E005 = environmentType;
			if (_E009 != null)
			{
				_E009();
			}
		}
	}

	public void Awake()
	{
		Environment = FormerEnvironment;
		if (_E049<BetterAudio>.Instantiated)
		{
			_E049<BetterAudio>.Instance._E001(Environment);
		}
		if (!WeatherIsStatic)
		{
			_E006 = Rain1;
			StartCoroutine(_E002(30f));
			_E009 = (Action)Delegate.Combine(_E009, new Action(_E001));
		}
	}

	public void _E001()
	{
		if (RainController.IntensityType != RainController.ERainIntensity.None)
		{
			if (this.m__E003 != null)
			{
				StopCoroutine(this.m__E003);
			}
			this.m__E003 = StartCoroutine(_E003((int)RainController.IntensityType, 1f));
		}
	}

	public IEnumerator _E002(float _E000)
	{
		if (OutdoorSource == null)
		{
			Debug.Log(_E914._E000(39838));
			yield break;
		}
		while (true)
		{
			float num = ((!(WeatherController.Instance == null)) ? WeatherController.Instance.SunHeight : 1f);
			OutdoorSource.enabled = num > NightBlendEnd;
			OutdoorMixSource.enabled = num < NightBlendStart;
			if (num > NightBlendEnd && num < NightBlendStart)
			{
				float num2 = Mathf.InverseLerp(NightBlendStart, NightBlendEnd, num);
				OutdoorSource.volume = 1f - num2;
				OutdoorMixSource.volume = num2;
			}
			RainController.ERainIntensity intensityType = RainController.IntensityType;
			if (intensityType != _E007)
			{
				if (this.m__E003 != null)
				{
					StopCoroutine(this.m__E003);
				}
				this.m__E003 = StartCoroutine(_E003((int)RainController.IntensityType, 0.33f));
				_E007 = intensityType;
			}
			yield return new WaitForSeconds(60f / _E000);
		}
	}

	private IEnumerator _E003(int _E000, float _E001)
	{
		bool flag = false;
		AudioSource audioSource = ((!(_E006 == Rain1)) ? Rain1 : Rain2);
		audioSource.clip = ((Environment != EnvironmentType.Outdoor) ? IndoorRainClips[_E000] : OutdoorRainClips[_E000]);
		if (audioSource.clip != null)
		{
			audioSource.Play();
		}
		float num = 0f;
		while (!flag)
		{
			if (_E006.clip != null)
			{
				_E006.volume = 1f - num;
			}
			if (audioSource.clip != null)
			{
				audioSource.volume = num;
			}
			num += Time.deltaTime * _E001;
			if (num >= 1f)
			{
				_E006.Stop();
				_E006 = audioSource;
				flag = true;
			}
			yield return null;
		}
		this.m__E003 = null;
	}

	private void Update()
	{
		float num = Time.deltaTime / EnvironmentManager.m__E000;
		Daylight += ((!EnvironmentManager.m__E001) ? (0f - num) : num);
		Daylight = Mathf.Clamp(Daylight, EnvironmentManager.m__E002, _E004);
		if (_E008)
		{
			HarmonicsDaylight = Daylight;
		}
	}

	private void OnDisable()
	{
		Reset();
	}

	private void OnDestroy()
	{
		Reset();
		_E009 = (Action)Delegate.Remove(_E009, new Action(_E001));
	}

	private static void Reset()
	{
		EnvironmentManager.m__E001 = false;
		Daylight = 0f;
		PlayerCollider = null;
	}
}
