using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Audio;

public class SuperSource : BetterSource
{
	public AudioSource source2;

	[CompilerGenerated]
	private bool _E000;

	public override bool ForceOneShot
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

	public override bool Loop
	{
		get
		{
			return source1.loop;
		}
		set
		{
			AudioSource audioSource = source1;
			bool loop = value;
			source2.loop = loop;
			audioSource.loop = loop;
		}
	}

	public override AudioClip _E242(int _E000)
	{
		return (_E000 != 0) ? source2.clip : source1.clip;
	}

	private void Start()
	{
		_E246();
	}

	public override void _E24D(AudioMixerGroup _E000)
	{
		AudioSource audioSource = source1;
		source2.outputAudioMixerGroup = _E000;
		audioSource.outputAudioMixerGroup = _E000;
	}

	public override bool _E24E(float _E000, Action _E001 = null)
	{
		throw new NotImplementedException();
	}

	public override bool _E24F(float _E000, Action _E001 = null)
	{
		throw new NotImplementedException();
	}

	public override void _E243()
	{
		base._E243();
		_E24B(_E000: false);
		_E247(1f);
	}

	public override void _E246()
	{
		if (!(source1 != null))
		{
			source1 = GetComponent<AudioSource>();
			source2 = base.gameObject.AddComponent<AudioSource>();
			source2.spatialBlend = source1.spatialBlend;
			source2.spread = source1.spread;
			source2.rolloffMode = source1.rolloffMode;
			source2.SetCustomCurve(AudioSourceCurveType.CustomRolloff, source1.GetCustomCurve(AudioSourceCurveType.CustomRolloff));
			source2.maxDistance = source1.maxDistance;
			source2.minDistance = source1.minDistance;
			source2.outputAudioMixerGroup = source1.outputAudioMixerGroup;
		}
	}

	public override void _E244(double _E000)
	{
		source1.PlayScheduled(_E000);
		source2.PlayScheduled(_E000);
	}

	public override void _E245(double _E000)
	{
		source1.SetScheduledEndTime(_E000);
		source2.SetScheduledEndTime(_E000);
	}

	public override void _E247(float _E000)
	{
		AudioSource audioSource = source1;
		source2.pitch = _E000;
		audioSource.pitch = _E000;
	}

	public override void _E248(AudioClip _E000, AudioClip _E001, float _E002, float _E003 = 1f)
	{
		source1.enabled = true;
		source1.clip = _E000;
		source1.volume = _E002 * _E003;
		source1.Play();
		source2.clip = _E001;
		if (!(_E001 == null))
		{
			source2.enabled = true;
			source2.clip = _E001;
			source2.volume = (1f - _E002) * _E003;
			source2.Play();
		}
	}

	public override void _E249()
	{
		Loop = false;
		AudioSource audioSource = source1;
		AudioClip clip = null;
		source2.clip = clip;
		audioSource.clip = clip;
	}

	public override void _E24A(float _E000)
	{
		source1.volume = _E000;
		source2.volume = 1f - _E000;
	}

	public override void _E24B(bool _E000)
	{
		AudioSource audioSource = source1;
		bool flag = _E000;
		source2.enabled = flag;
		audioSource.enabled = flag;
	}

	public override void _E24C(float _E000)
	{
		AudioSource audioSource = source1;
		source2.maxDistance = _E000;
		audioSource.maxDistance = _E000;
	}
}
