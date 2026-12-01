using System;
using System.Linq;
using UnityEngine;

namespace EFT;

public class SoundBank : ScriptableObject
{
	public float CustomLength;

	public float BaseVolume = 1f;

	public float DeltaVolume;

	public float Rolloff = 100f;

	public bool IgnoreOcclusion;

	public bool _noEnvironment;

	public BetterAudio.AudioSourceGroupType SourceType = BetterAudio.AudioSourceGroupType.Environment;

	[SerializeField]
	private float _clipLiength;

	public EnvironmentVariety[] Environments = new EnvironmentVariety[Enum.GetNames(typeof(EnvironmentManager.EnvironmentType)).Length];

	public DistanceBlendOptions BlendOptions;

	private int[] m__E000;

	private int m__E001;

	public float RandomVolume => (!(DeltaVolume > 0f)) ? BaseVolume : (BaseVolume + UnityEngine.Random.Range(0f - DeltaVolume, 0f));

	public float ClipLength
	{
		get
		{
			return (CustomLength != 0f) ? CustomLength : _clipLiength;
		}
		set
		{
			_clipLiength = value;
		}
	}

	public float[] BlendValues => BlendOptions.Values;

	public void _E000(int _E000)
	{
		if (this.m__E000 == null || this.m__E000.Length < _E000)
		{
			this.m__E000 = new int[_E000];
		}
		for (int i = 0; i < _E000; i++)
		{
			this.m__E000[i] = i;
		}
		for (int j = 0; j < _E000; j++)
		{
			int num = UnityEngine.Random.Range(0, _E000 - 1);
			int num2 = this.m__E000[num];
			this.m__E000[num] = this.m__E000[j];
			this.m__E000[j] = num2;
		}
		this.m__E001 = _E000;
	}

	public int _E001(int _E000)
	{
		if (_E000 > 1)
		{
			if (this.m__E001 < 1)
			{
				this._E000(_E000);
			}
			this.m__E001--;
			return this.m__E000[this.m__E001];
		}
		return 0;
	}

	public void _E002(ref AudioClip _E000, ref AudioClip _E001, ref float _E002, int _E003, float _E004)
	{
		EnvironmentVariety environmentVariety = Environments[(!_noEnvironment) ? _E003 : 0];
		int i = this._E001(environmentVariety[0].Length);
		if (BlendOptions == null)
		{
			_E000 = environmentVariety[0][i];
			return;
		}
		int j;
		for (j = 0; j < BlendValues.Length && !(_E004 < BlendValues[j]); j++)
		{
		}
		switch (j)
		{
		case 0:
			_E000 = environmentVariety[0][i];
			break;
		case 1:
			_E000 = environmentVariety[0][i];
			_E001 = environmentVariety[1][i];
			break;
		case 2:
			_E000 = environmentVariety[1][i];
			break;
		case 3:
			_E000 = environmentVariety[1][i];
			_E001 = environmentVariety[2][i];
			break;
		case 4:
			_E000 = environmentVariety[2][i];
			break;
		}
		if (j % 2 != 0)
		{
			_E002 = Mathf.InverseLerp(BlendValues[j], BlendValues[j - 1], _E004);
		}
		else
		{
			_E002 = 1f;
		}
	}

	public float _E003(BetterSource _E000, EnvironmentManager.EnvironmentType _E001 = EnvironmentManager.EnvironmentType.Outdoor, float _E002 = 0f, float _E003 = 1f)
	{
		AudioClip audioClip = null;
		AudioClip audioClip2 = null;
		float num = 1f;
		this._E002(ref audioClip, ref audioClip2, ref num, (int)_E001, _E002);
		if (audioClip == null && audioClip2 == null)
		{
			return 0f;
		}
		_E000._E24C(Rolloff);
		_E000._E248(audioClip, audioClip2, num, _E003);
		return Mathf.Max((!(audioClip != null)) ? 0f : audioClip.length, (!(audioClip2 != null)) ? 0f : audioClip2.length);
	}

	public float _E004(BetterSource _E000, double _E001, EnvironmentManager.EnvironmentType _E002 = EnvironmentManager.EnvironmentType.Outdoor, float _E003 = 0f, float _E004 = 1f)
	{
		AudioClip audioClip = null;
		AudioClip audioClip2 = null;
		float num = 1f;
		this._E002(ref audioClip, ref audioClip2, ref num, (int)_E002, _E003);
		if (audioClip == null && audioClip2 == null)
		{
			return 0f;
		}
		_E000._E24C(Rolloff);
		_E000._E248(audioClip, audioClip2, num, _E004);
		_E000._E244(_E001);
		return Mathf.Max((!(audioClip != null)) ? 0f : audioClip.length, (!(audioClip2 != null)) ? 0f : audioClip2.length);
	}

	public float _E005(float _E000, ref AudioClip _E001, ref AudioClip _E002, ref float _E003, EnvironmentManager.EnvironmentType _E004 = EnvironmentManager.EnvironmentType.Outdoor)
	{
		this._E002(ref _E001, ref _E002, ref _E003, (int)_E004, _E000);
		return Mathf.Max((!(_E001 != null)) ? 0f : _E001.length, (!(_E002 != null)) ? 0f : _E002.length);
	}

	internal void _E006(BetterSource _E000, float _E001)
	{
		if (_E000 == null)
		{
			return;
		}
		AudioClip audioClip = _E000._E242(1);
		if (audioClip == null)
		{
			return;
		}
		int num;
		if (Environments[0].Clips[1].Clips.Contains(audioClip))
		{
			num = 1;
		}
		else
		{
			if (!Environments[0].Clips[2].Clips.Contains(audioClip))
			{
				return;
			}
			num = 3;
		}
		_E000._E24A(Mathf.InverseLerp(BlendValues[num], BlendValues[num - 1], _E001));
	}

	private int _E007(AudioClip _E000)
	{
		for (int i = 0; i < 2; i++)
		{
			if (Environments[0].Clips[i].Clips.Contains(_E000))
			{
				return i;
			}
		}
		return -1;
	}
}
