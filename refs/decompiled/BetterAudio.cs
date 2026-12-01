using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.Audio;

public sealed class BetterAudio : MonoBehaviourSingleton<BetterAudio>
{
	public enum AudioSourceGroupType
	{
		Gunshots,
		Weaponry,
		Impacts,
		Character,
		Environment,
		Collisions,
		Speech,
		Distant,
		EnvironmentMulti
	}

	public interface _E64C
	{
		float DeltaPitch { get; set; }

		float SpatialBlend { get; set; }

		bool Corpuscalar { get; set; }

		AudioMixerGroup MixerGroup { get; set; }

		string DebugName { get; set; }

		BetterSource _E241();
	}

	public class _E64D<_E000> : _E64C where _E000 : BetterSource
	{
		private Stack<_E000> m__E000 = new Stack<_E000>();

		public int Index;

		[CompilerGenerated]
		private float m__E001;

		[CompilerGenerated]
		private bool _E002;

		[CompilerGenerated]
		private float _E003;

		[CompilerGenerated]
		private AudioMixerGroup _E004;

		[CompilerGenerated]
		private string _E005;

		public float DeltaPitch
		{
			[CompilerGenerated]
			get
			{
				return this._E001;
			}
			[CompilerGenerated]
			set
			{
				this._E001 = value;
			}
		}

		public bool Corpuscalar
		{
			[CompilerGenerated]
			get
			{
				return _E002;
			}
			[CompilerGenerated]
			set
			{
				_E002 = value;
			}
		}

		public float SpatialBlend
		{
			[CompilerGenerated]
			get
			{
				return _E003;
			}
			[CompilerGenerated]
			set
			{
				_E003 = value;
			}
		}

		public AudioMixerGroup MixerGroup
		{
			[CompilerGenerated]
			get
			{
				return _E004;
			}
			[CompilerGenerated]
			set
			{
				_E004 = value;
			}
		}

		public string DebugName
		{
			[CompilerGenerated]
			get
			{
				return _E005;
			}
			[CompilerGenerated]
			set
			{
				_E005 = value;
			}
		}

		public _E64D(int _E000, AudioMixerGroup _E001, float _E002 = 0.015f, float _E003 = 1f)
		{
			SpatialBlend = _E003;
			MixerGroup = _E001;
			DebugName = string.Format(_E914._E000(39761), MixerGroup.name);
			for (int i = 0; i < _E000; i++)
			{
				_E000 t = this._E000();
				this._E000.Push(t);
			}
		}

		public _E000 _E000()
		{
			GameObject gameObject = new GameObject(DebugName + ++Index, typeof(AudioSource));
			AudioSource component = gameObject.GetComponent<AudioSource>();
			component.rolloffMode = AudioRolloffMode.Custom;
			component.SetCustomCurve(AudioSourceCurveType.CustomRolloff, EFTHardSettings.Instance.SoundRolloff);
			component.spatialBlend = SpatialBlend;
			component.SetCustomCurve(AudioSourceCurveType.Spread, EFTHardSettings.Instance.SpreadCurve);
			component.outputAudioMixerGroup = MixerGroup;
			_E000 result = gameObject.AddComponent<_E000>();
			result._E246();
			result.enabled = false;
			result.transform.parent = _E049<BetterAudio>.Instance.transform;
			result._E247(1f);
			return result;
		}

		public BetterSource _E241()
		{
			_E000 result = ((this._E000.Count != 0) ? this._E000.Pop() : this._E000());
			result.ReleaseDelegate = _E001;
			return result;
		}

		private void _E001(BetterSource _E000)
		{
			if (!(_E000 == null) && _E049<BetterAudio>.Instantiated)
			{
				_E000.transform.parent = _E049<BetterAudio>.Instance.transform;
				this._E000.Push(_E000 as _E000);
			}
		}
	}

	public class _E64E<_E000> : _E64C where _E000 : BetterSource
	{
		private _E000 m__E000;

		private _E000 _E001;

		private _E000 _E002;

		[CompilerGenerated]
		private float _E003;

		[CompilerGenerated]
		private float _E004;

		[CompilerGenerated]
		private bool _E005;

		[CompilerGenerated]
		private AudioMixerGroup _E006;

		[CompilerGenerated]
		private string _E007;

		public float DeltaPitch
		{
			[CompilerGenerated]
			get
			{
				return _E003;
			}
			[CompilerGenerated]
			set
			{
				_E003 = value;
			}
		}

		public float SpatialBlend
		{
			[CompilerGenerated]
			get
			{
				return _E004;
			}
			[CompilerGenerated]
			set
			{
				_E004 = value;
			}
		}

		public bool Corpuscalar
		{
			[CompilerGenerated]
			get
			{
				return _E005;
			}
			[CompilerGenerated]
			set
			{
				_E005 = value;
			}
		}

		public AudioMixerGroup MixerGroup
		{
			[CompilerGenerated]
			get
			{
				return _E006;
			}
			[CompilerGenerated]
			set
			{
				_E006 = value;
			}
		}

		public string DebugName
		{
			[CompilerGenerated]
			get
			{
				return _E007;
			}
			[CompilerGenerated]
			set
			{
				_E007 = value;
			}
		}

		public _E64E(AudioMixerGroup _E000, float _E001 = 0.015f, float _E002 = 1f)
		{
			SpatialBlend = _E002;
			MixerGroup = _E000;
			DebugName = string.Format(_E914._E000(39761), MixerGroup.name);
			this._E000 = this._E000();
			this._E001 = this._E000();
		}

		public BetterSource _E241()
		{
			_E002 = ((!(_E002 == this._E000)) ? this._E000 : _E001);
			return _E002;
		}

		private _E000 _E000()
		{
			GameObject gameObject = new GameObject(DebugName, typeof(AudioSource));
			AudioSource component = gameObject.GetComponent<AudioSource>();
			component.rolloffMode = AudioRolloffMode.Custom;
			component.SetCustomCurve(AudioSourceCurveType.CustomRolloff, EFTHardSettings.Instance.SoundRolloff);
			component.spatialBlend = SpatialBlend;
			component.SetCustomCurve(AudioSourceCurveType.Spread, EFTHardSettings.Instance.SpreadCurve);
			component.outputAudioMixerGroup = MixerGroup;
			_E000 result = gameObject.AddComponent<_E000>();
			result._E246();
			result.enabled = false;
			result._E247(1f);
			result.ForceOneShot = true;
			result.transform.parent = _E049<BetterAudio>.Instance.transform;
			return result;
		}
	}

	internal readonly _E850 _E000 = new _E850();

	private List<_E651> m__E001 = new List<_E651>();

	public _E64C[] SourceGroups;

	public AudioMixer Master;

	public AudioMixerSnapshot[] Snapshots;

	public AudioMixerGroup GunshotOccludedMixerGroup;

	public AudioMixerGroup SimpleOccludedMixerGroup;

	public AudioMixerGroup GunshotMixerGroup;

	public AudioMixerGroup VeryStandartMixerGroup;

	private float m__E002;

	private float m__E003;

	public int OcclusionMask;

	public _E651 _E000(AudioSourceGroupType _E000)
	{
		_E64D<SuperSource> obj = SourceGroups[(int)_E000] as _E64D<SuperSource>;
		_E651 obj2 = new _E651(new SuperSource[2]
		{
			obj._E241() as SuperSource,
			obj._E241() as SuperSource
		});
		this.m__E001.Add(obj2);
		return obj2;
	}

	public void _E001(EnvironmentManager.EnvironmentType _E000)
	{
		float num = ((_E000 == EnvironmentManager.EnvironmentType.Indoor) ? 1 : 0);
		Master.TransitionToSnapshots(Snapshots, new float[2]
		{
			1f - num,
			num
		}, 0.25f);
	}

	public void _E002(_E651 _E000)
	{
		SuperSource[] audioSources = _E000.AudioSources;
		foreach (SuperSource superSource in audioSources)
		{
			superSource._E243();
		}
		this.m__E001.Remove(_E000);
	}

	public void _E003()
	{
		StartCoroutine(_E006());
	}

	public override void Awake()
	{
		Debug.Log(_E914._E000(39777));
	}

	public void Update()
	{
		this._E000.Update();
		for (int i = 0; i < this.m__E001.Count; i++)
		{
			this.m__E001[i].Update();
		}
	}

	public void _E004(float _E000 = 2f, AudioClip _E001 = null)
	{
		bool flag = this.m__E003 < Time.time;
		_E000 = Mathf.Clamp(_E000, 7f, 11f);
		this.m__E002 = _E000 * 3f;
		this.m__E003 = this.m__E002 + Time.time;
		if (!flag)
		{
			StaticManager._E003(_E005(_E001));
		}
	}

	public IEnumerator _E005(AudioClip _E000)
	{
		BetterSource betterSource = _E010(AudioSourceGroupType.Speech);
		AudioMixerGroup outputAudioMixerGroup = betterSource.source1.outputAudioMixerGroup;
		betterSource.source1.enabled = true;
		betterSource.source1.outputAudioMixerGroup = null;
		betterSource.source1.spatialBlend = 0f;
		betterSource.source1.clip = _E000;
		betterSource.source1.loop = true;
		betterSource.source1.Play();
		while (Time.time < this.m__E003)
		{
			float num = 1f - (this.m__E003 - Time.time) / this.m__E002;
			float value = EFTHardSettings.Instance.TinnitusLowpas.Evaluate(3f * num);
			float value2 = EFTHardSettings.Instance.MainChannelLevel.Evaluate(3f * num);
			betterSource.source1.volume = EFTHardSettings.Instance.TinnitusSound.Evaluate(num);
			Master.SetFloat(_E914._E000(39765), value);
			Master.SetFloat(_E914._E000(39772), value2);
			yield return null;
		}
		betterSource.source1.loop = false;
		Master.SetFloat(_E914._E000(39772), 0f);
		Master.SetFloat(_E914._E000(39765), -80f);
		betterSource.source1.outputAudioMixerGroup = outputAudioMixerGroup;
		betterSource.source1.Stop();
		betterSource._E243();
		yield return null;
	}

	public IEnumerator _E006()
	{
		Master = Resources.Load<AudioMixer>(_E914._E000(60827));
		Snapshots = new AudioMixerSnapshot[2]
		{
			Master.FindSnapshot(_E914._E000(39753)),
			Master.FindSnapshot(_E914._E000(39756))
		};
		SourceGroups = new _E64C[Enum.GetValues(typeof(AudioSourceGroupType)).Length];
		SourceGroups[0] = new _E64D<SuperSource>(4, _E007(_E914._E000(39733)), 0.015f, 1f);
		SourceGroups[1] = new _E64D<SimpleSource>(3, _E007(_E914._E000(39740)), 0.015f, 1f);
		SourceGroups[2] = new _E64E<SimpleSource>(_E007(_E914._E000(39740)), 0.015f, 1f);
		SourceGroups[3] = new _E64E<SimpleSource>(_E007(_E914._E000(39740)), 0.015f, 1f);
		SourceGroups[4] = new _E64E<SimpleSource>(_E007(_E914._E000(39740)), 0.015f, 1f);
		SourceGroups[5] = new _E64E<SimpleSource>(_E007(_E914._E000(39740)), 0.015f, 1f);
		SourceGroups[6] = new _E64D<SimpleSource>(4, _E007(_E914._E000(39699)), 0.015f, 1f);
		SourceGroups[7] = new _E64D<SuperSourceDistant>(2, _E007(_E914._E000(39740)), 0.015f, 1f);
		SourceGroups[8] = new _E64D<SimpleSource>(4, _E007(_E914._E000(39740)), 0.015f, 1f);
		GunshotOccludedMixerGroup = _E007(_E914._E000(39711));
		GunshotMixerGroup = _E007(_E914._E000(39689));
		VeryStandartMixerGroup = _E007(_E914._E000(39740));
		SimpleOccludedMixerGroup = _E007(_E914._E000(39931));
		OcclusionMask = LayerMask.GetMask(_E914._E000(3620));
		yield break;
	}

	public AudioMixerGroup _E007(string _E000)
	{
		return Master.FindMatchingGroups(_E000).First();
	}

	public bool _E008(Vector3 _E000, Vector3 _E001, float _E002)
	{
		return Physics.Raycast(_E000, _E001 - _E000, _E002, OcclusionMask);
	}

	public AudioMixerGroup _E009(Vector3 _E000, float _E001 = 0f)
	{
		return (!_E008(_E000, _E6C3.Camera.transform.position, (!(_E001 > 0f)) ? Vector3.Distance(_E000, _E6C3.Camera.transform.position) : _E001)) ? GunshotMixerGroup : GunshotOccludedMixerGroup;
	}

	public AudioMixerGroup _E00A(Vector3 _E000, float _E001 = 0f)
	{
		if (_E6C3.Camera == null)
		{
			return SimpleOccludedMixerGroup;
		}
		return (!_E008(_E000, _E6C3.Camera.transform.position, (!(_E001 > 0f)) ? Vector3.Distance(_E000, _E6C3.Camera.transform.position) : _E001)) ? VeryStandartMixerGroup : SimpleOccludedMixerGroup;
	}

	public BetterSource _E00B(Vector3 _E000, AudioClip _E001, float _E002, AudioSourceGroupType _E003, int _E004, float _E005 = 1f, bool _E006 = false)
	{
		if (_E002 > (float)_E004)
		{
			return null;
		}
		_E64C obj = SourceGroups[(int)_E003];
		BetterSource betterSource = obj._E241();
		if (obj.DeltaPitch > 0f)
		{
			betterSource._E247(1f + UnityEngine.Random.Range(0f - obj.DeltaPitch, obj.DeltaPitch));
		}
		betterSource._E24C(_E004);
		betterSource.transform.position = _E000;
		AudioMixerGroup audioMixerGroup = ((!_E006) ? GunshotMixerGroup : _E00A(_E000, _E002));
		betterSource._E24D(audioMixerGroup);
		betterSource._E248(_E001, null, 1f, _E005);
		if (!betterSource.ForceOneShot)
		{
			this._E000.Add(Time.time + _E001.length, betterSource._E243);
		}
		return betterSource;
	}

	public void _E00C(Vector3 _E000, SoundBank _E001, float _E002, float _E003 = 1f, float _E004 = -1f, EnvironmentManager.EnvironmentType _E005 = EnvironmentManager.EnvironmentType.Outdoor, bool _E006 = false)
	{
		if (_E002 > _E001.Rolloff)
		{
			return;
		}
		_E64C obj = SourceGroups[(int)_E001.SourceType];
		AudioClip audioClip = null;
		AudioClip audioClip2 = null;
		float num = 1f;
		float num2 = _E001._E005((!(_E004 < 0f)) ? _E004 : _E002, ref audioClip, ref audioClip2, ref num, _E005);
		if (!(num2 <= 0f))
		{
			BetterSource betterSource = obj._E241();
			betterSource._E24C(_E001.Rolloff);
			if (obj.DeltaPitch > 0f)
			{
				betterSource._E247(1f + UnityEngine.Random.Range(0f - obj.DeltaPitch, obj.DeltaPitch));
			}
			betterSource.transform.position = _E000;
			_E006 &= !_E001.IgnoreOcclusion;
			AudioMixerGroup audioMixerGroup = ((!_E006) ? GunshotMixerGroup : _E00A(_E000, _E002));
			betterSource._E24D(audioMixerGroup);
			betterSource._E248(audioClip, audioClip2, num, _E003 * _E001.RandomVolume);
			if (!betterSource.ForceOneShot)
			{
				this._E000.Add(Time.time + num2, betterSource._E243);
			}
		}
	}

	public void _E00D(Vector3 _E000, SoundBank _E001, float _E002, float _E003 = 1f, float _E004 = 1f, float _E005 = -1f, EnvironmentManager.EnvironmentType _E006 = EnvironmentManager.EnvironmentType.Outdoor)
	{
		if (_E002 > _E001.Rolloff)
		{
			return;
		}
		_E64C obj = SourceGroups[(int)_E001.SourceType];
		AudioClip audioClip = null;
		AudioClip audioClip2 = null;
		float num = 1f;
		float num2 = _E001._E005((!(_E005 < 0f)) ? _E005 : _E002, ref audioClip, ref audioClip2, ref num, _E006);
		if (!(num2 <= 0f))
		{
			BetterSource betterSource = obj._E241();
			betterSource._E24C(_E001.Rolloff);
			if (obj.DeltaPitch > 0f)
			{
				betterSource._E247(1f + UnityEngine.Random.Range(0f - obj.DeltaPitch, obj.DeltaPitch));
			}
			betterSource.transform.position = _E000;
			SuperSourceDistant superSourceDistant = betterSource as SuperSourceDistant;
			if (superSourceDistant != null)
			{
				superSourceDistant.Distance = _E002;
				superSourceDistant.SpatialBlend = _E004;
			}
			betterSource._E248(audioClip, audioClip2, num, _E003 * _E001.RandomVolume);
			this._E000.Add(Time.time + num2, betterSource._E243);
		}
	}

	public BetterSource _E00E(SoundBank _E000)
	{
		return _E010(_E000.SourceType);
	}

	public void _E00F(BetterSource _E000, float _E001)
	{
		this._E000.Add(_E001, _E000._E243);
	}

	public BetterSource _E010(AudioSourceGroupType _E000)
	{
		return SourceGroups[(int)_E000]._E241();
	}
}
