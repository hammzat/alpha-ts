using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Audio;

public class SimpleSource : BetterSource
{
	[CompilerGenerated]
	private sealed class _E657
	{
		internal Action _E000;

		internal SimpleSource _E001;

		internal void _E000()
		{
			_E001._E002 = false;
			if (this._E000 != null)
			{
				this._E000();
			}
		}
	}

	[CompilerGenerated]
	private sealed class _E658
	{
		internal Action _E000;

		internal SimpleSource _E001;

		internal void _E000()
		{
			_E001._E003 = false;
			if (this._E000 != null)
			{
				this._E000();
			}
		}
	}

	private float m__E000;

	private IEnumerator m__E001;

	private bool _E002;

	private bool _E003;

	[CompilerGenerated]
	private bool _E004;

	public override bool ForceOneShot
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

	public override bool Loop
	{
		get
		{
			return source1.loop;
		}
		set
		{
			source1.loop = value;
		}
	}

	public override void _E246()
	{
		if (!(source1 != null))
		{
			source1 = GetComponent<AudioSource>();
		}
	}

	public override AudioClip _E242(int _E000)
	{
		return source1.clip;
	}

	public override void _E243()
	{
		base._E243();
		_E24B(_E000: false);
		_E247(1f);
	}

	public override void _E24D(AudioMixerGroup _E000)
	{
		source1.outputAudioMixerGroup = _E000;
	}

	public override void _E244(double _E000)
	{
		throw new NotImplementedException();
	}

	public override void _E245(double _E000)
	{
		throw new NotImplementedException();
	}

	public override void _E247(float _E000)
	{
		source1.pitch = _E000;
	}

	public override void _E248(AudioClip _E000, AudioClip _E001, float _E002, float _E003 = 1f)
	{
		this.m__E000 = _E003;
		source1.volume = this.m__E000;
		source1.enabled = true;
		if (_E001 != null || ForceOneShot)
		{
			source1.PlayOneShot(_E000, _E002);
			if (_E001 != null)
			{
				source1.PlayOneShot(_E001, 1f - _E002);
			}
		}
		else
		{
			source1.clip = _E000;
			source1.Play();
		}
	}

	public override void _E249()
	{
		Loop = false;
		source1.clip = null;
	}

	public override void _E24A(float _E000)
	{
		Debug.LogWarning(string.Format(_E914._E000(38949)));
	}

	public override void _E24B(bool _E000)
	{
		source1.enabled = _E000;
	}

	public override void _E24C(float _E000)
	{
		source1.maxDistance = _E000;
	}

	public override bool _E24E(float _E000, Action _E001 = null)
	{
		if (source1 == null)
		{
			Debug.LogError(_E914._E000(39163));
			return false;
		}
		if (_E002 || Mathf.Approximately(source1.volume, 0f))
		{
			return false;
		}
		this._E000();
		_E002 = true;
		this.m__E001 = this._E001(this.m__E000, 0f, _E000, delegate
		{
			_E002 = false;
			if (_E001 != null)
			{
				_E001();
			}
		});
		StartCoroutine(this.m__E001);
		return true;
	}

	public override bool _E24F(float _E000, Action _E001 = null)
	{
		if (_E003 || Mathf.Approximately(source1.volume, this.m__E000))
		{
			return false;
		}
		this._E000();
		_E003 = true;
		this.m__E001 = this._E001(0f, this.m__E000, _E000, delegate
		{
			_E003 = false;
			if (_E001 != null)
			{
				_E001();
			}
		});
		StartCoroutine(this.m__E001);
		return true;
	}

	private void _E000()
	{
		if (this.m__E001 != null)
		{
			StopCoroutine(this.m__E001);
		}
		_E002 = false;
		_E003 = false;
	}

	private IEnumerator _E001(float _E000, float _E001, float _E002, Action _E003 = null)
	{
		float num = 0f;
		float num2 = 0f;
		while (num2 <= 1f)
		{
			num2 = num / _E002;
			source1.volume = Mathf.Lerp(_E000, _E001, num2);
			yield return null;
			num += Time.deltaTime;
		}
		_E003?.Invoke();
		this.m__E001 = null;
	}
}
