using System;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class GasLamp : Turnable
{
	public enum FlickerSounds
	{
		Flicker1,
		Flicker2,
		Flicker3,
		Flicker4
	}

	private struct _E6F9
	{
		public Light Light;

		public float OriginalIntensity;
	}

	private struct _E6FA
	{
		public MultiFlareLight Light;

		public float OriginalAlpha;
	}

	[SerializeField]
	private AudioSource _audioSource;

	[SerializeField]
	private float _intensity;

	private new float m__E000;

	private _E6F9[] m__E001;

	private _E6FA[] m__E002;

	[CompilerGenerated]
	private static Func<Light, _E6F9> _E003;

	[CompilerGenerated]
	private static Func<MultiFlareLight, _E6FA> _E004;

	private void Awake()
	{
		this.m__E001 = (from _E000 in GetComponentsInChildren<Light>()
			select new _E6F9
			{
				Light = _E000,
				OriginalIntensity = _E000.intensity
			}).ToArray();
		this.m__E002 = (from _E000 in GetComponentsInChildren<MultiFlareLight>()
			select new _E6FA
			{
				Light = _E000,
				OriginalAlpha = _E000.Alpha
			}).ToArray();
		_intensity = 1f;
		this.m__E000 = 1f;
	}

	private void Update()
	{
		if (Math.Abs(_intensity - this.m__E000) > 0.01f)
		{
			_E6F9[] array = this.m__E001;
			for (int i = 0; i < array.Length; i++)
			{
				_E6F9 obj = array[i];
				obj.Light.intensity = obj.OriginalIntensity * _intensity;
			}
			_E6FA[] array2 = this.m__E002;
			for (int j = 0; j < array2.Length; j++)
			{
				_E6FA obj2 = array2[j];
				obj2.Light.Alpha = 0.7f * _intensity;
			}
			this.m__E000 = _intensity;
		}
	}

	public void _E000(AudioClip _E000)
	{
		if (!(_audioSource == null))
		{
			_audioSource.clip = _E000;
			_audioSource.Play();
		}
	}

	public override void _E0BD(State _E000)
	{
		GetComponent<Animator>().SetBool(_E914._E000(41328), _E000 == State.On);
	}

	[CompilerGenerated]
	private static _E6F9 _E001(Light _E000)
	{
		return new _E6F9
		{
			Light = _E000,
			OriginalIntensity = _E000.intensity
		};
	}

	[CompilerGenerated]
	private static _E6FA _E002(MultiFlareLight _E000)
	{
		return new _E6FA
		{
			Light = _E000,
			OriginalAlpha = _E000.Alpha
		};
	}
}
