using System;
using UnityEngine;
using UnityEngine.Audio;

public abstract class BetterSource : MonoBehaviour
{
	public delegate void _E653(BetterSource _E000);

	public AudioSource source1;

	private _E653 _E000;

	public _E653 ReleaseDelegate
	{
		get
		{
			return _E000;
		}
		set
		{
			_E000 = value;
		}
	}

	public abstract bool ForceOneShot { get; set; }

	public abstract bool Loop { get; set; }

	public abstract AudioClip _E242(int _E000);

	public virtual void _E243()
	{
		if (_E000 != null)
		{
			_E000(this);
		}
	}

	public abstract void _E244(double _E000);

	public abstract void _E245(double _E000);

	public abstract void _E246();

	public abstract void _E247(float _E000);

	public abstract void _E248(AudioClip _E000, AudioClip _E001, float _E002, float _E003 = 1f);

	public abstract void _E249();

	public abstract void _E24A(float _E000);

	public abstract void _E24B(bool _E000);

	public abstract void _E24C(float _E000);

	public abstract void _E24D(AudioMixerGroup _E000);

	public abstract bool _E24E(float _E000, Action _E001 = null);

	public abstract bool _E24F(float _E000, Action _E001 = null);
}
