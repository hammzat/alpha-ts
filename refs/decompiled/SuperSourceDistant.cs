using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Audio;

public class SuperSourceDistant : BetterSource
{
	private const float m__E000 = 340.29f;

	private AudioSource m__E001;

	public float Distance;

	public float SpatialBlend = 1f;

	private Queue<_E652> _E002 = new Queue<_E652>();

	private double _E003;

	private double _E004;

	[CompilerGenerated]
	private bool _E005;

	public override bool ForceOneShot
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
			this.m__E001.loop = loop;
			audioSource.loop = loop;
		}
	}

	public override void _E244(double _E000)
	{
		throw new NotImplementedException();
	}

	public override void _E245(double _E000)
	{
		throw new NotImplementedException();
	}

	public override AudioClip _E242(int _E000)
	{
		return (_E000 != 0) ? this.m__E001.clip : source1.clip;
	}

	private void Start()
	{
		_E246();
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
			this.m__E001 = base.gameObject.AddComponent<AudioSource>();
			this.m__E001.spatialBlend = source1.spatialBlend;
			this.m__E001.spread = source1.spread;
			this.m__E001.rolloffMode = source1.rolloffMode;
			this.m__E001.maxDistance = source1.maxDistance;
			this.m__E001.minDistance = source1.minDistance;
			this.m__E001.outputAudioMixerGroup = source1.outputAudioMixerGroup;
		}
	}

	public override void _E247(float _E000)
	{
		AudioSource audioSource = source1;
		this.m__E001.pitch = _E000;
		audioSource.pitch = _E000;
	}

	public override void _E248(AudioClip _E000, AudioClip _E001, float _E002, float _E003 = 1f)
	{
		float delay = Distance / 340.29f;
		source1.enabled = true;
		source1.clip = _E000;
		source1.volume = _E002 * _E003;
		source1.spatialBlend = SpatialBlend;
		source1.PlayDelayed(delay);
		this.m__E001.clip = _E001;
		if (!(_E001 == null))
		{
			this.m__E001.enabled = true;
			this.m__E001.clip = _E001;
			this.m__E001.volume = (1f - _E002) * _E003;
			this.m__E001.spatialBlend = SpatialBlend;
			this.m__E001.PlayDelayed(delay);
			Distance = 0f;
			SpatialBlend = 1f;
		}
	}

	public override void _E249()
	{
		Loop = false;
		AudioSource audioSource = source1;
		AudioClip clip = null;
		this.m__E001.clip = clip;
		audioSource.clip = clip;
	}

	public override void _E24A(float _E000)
	{
		source1.volume = _E000;
		this.m__E001.volume = 1f - _E000;
	}

	public override void _E24B(bool _E000)
	{
		AudioSource audioSource = source1;
		bool flag = _E000;
		this.m__E001.enabled = flag;
		audioSource.enabled = flag;
	}

	public override void _E24C(float _E000)
	{
		AudioSource audioSource = source1;
		this.m__E001.maxDistance = _E000;
		audioSource.maxDistance = _E000;
	}

	public override void _E24D(AudioMixerGroup _E000)
	{
		AudioSource audioSource = source1;
		this.m__E001.outputAudioMixerGroup = _E000;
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

	public void _E000(AudioClip _E000, AudioClip _E001, float _E002, float _E003, float _E004)
	{
		this._E002.Clear();
		if (_E000 != source1.clip)
		{
			this._E003 = 0.0;
		}
	}

	public void _E001(float _E000)
	{
		_E003 = (_E004 += _E000);
		source1.SetScheduledEndTime(_E004);
		this.m__E001.SetScheduledEndTime(_E004);
	}

	public void Update()
	{
		double dspTime = AudioSettings.dspTime;
		if (!(_E003 > dspTime))
		{
			_E652 obj = _E002.Dequeue();
			if (obj != null)
			{
				AudioSource audioSource = source1;
				bool loop = true;
				this.m__E001.loop = loop;
				audioSource.loop = loop;
				source1.enabled = true;
				source1.clip = obj.Clip1;
				source1.volume = obj.Balance;
				source1.PlayScheduled(obj.Start);
				this.m__E001.enabled = true;
				this.m__E001.clip = obj.Clip2;
				this.m__E001.volume = 1f - obj.Balance;
				this.m__E001.PlayScheduled(obj.Start);
				source1.SetScheduledEndTime(obj.End);
				this.m__E001.SetScheduledEndTime(obj.End);
				_E004 = obj.End;
				_E003 = _E004;
			}
		}
	}
}
