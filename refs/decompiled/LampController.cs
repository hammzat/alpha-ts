using System;
using System.Collections.Generic;
using Systems.Effects;
using UnityEngine;

[ExecuteInEditMode]
public class LampController : Turnable
{
	private class _E232
	{
		private int m__E000;

		private int _E001 = -1;

		private float _E002;

		public _E232(int _E000)
		{
			this.m__E000 = _E000;
		}

		public bool _E000(float _E000, float _E001, float _E002)
		{
			_E000 *= _E001;
			int num = (int)_E000;
			float num2 = _E000 - (float)num;
			if (this._E001 != num)
			{
				this._E001 = num;
				this._E002 = (float)(_E5B0._E002(num ^ this.m__E000) & 0xFF) * 0.003921569f;
				this._E002 = 0.5f + (this._E002 - 0.5f) * _E002;
			}
			if (num2 > this._E002)
			{
				this._E002 = float.MaxValue;
				return true;
			}
			return false;
		}
	}

	[Serializable]
	public class MaterialColor
	{
		public Renderer Renderer;

		public int MaterialId;

		public string ParemeterName;

		[ColorUsage(true, true, 0f, 8f, 0.125f, 3f)]
		public Color ColorOn;

		[ColorUsage(true, true, 0f, 8f, 0.125f, 3f)]
		public Color ColorOff;

		public Material GetMaterial => Renderer.materials[MaterialId];
	}

	public enum BehaviourEnum
	{
		Normal
	}

	public AudioSource AudioSource;

	[Space(32f)]
	public Light[] Lights;

	public AdvancedLight[] CustomLights;

	public MaterialColor[] Materials;

	public GameObject[] OnObjects;

	public GameObject[] OffObjects;

	public GameObject[] DestroyedObjects;

	[Header("Audio")]
	public int Rolloff = 60;

	public AudioClip TurnOffClip;

	public AudioClip TurnedOnClipStart;

	public AudioClip TurnedOnClipLoop;

	private new float m__E000;

	public float PitchRandom;

	[Space(32f)]
	public Vector2 TurnedOnLengthMinMax;

	public Vector2 TurnedOffLengthMinMax;

	public float FadeInPower;

	public float FadeOutPower;

	[Space(32f)]
	public bool Blinking;

	public float BlinkingFreq;

	public float SingleBlinkLength;

	[Range(0f, 1f)]
	public float Randomness;

	[Space(32f)]
	public float FlickeringFreq;

	public float TurningOnFlickering;

	public float TurningOffFlickering;

	public float TurnedOnFlickering;

	private float m__E001;

	private float m__E002;

	private float m__E003;

	private float m__E004;

	[Space(32f)]
	public bool OnAtStart;

	private int m__E005;

	private bool m__E006;

	private float m__E007;

	private float _E008;

	private _E232 _E009;

	private float _E00A;

	private float[] _E00B;

	private Color[] _E00C;

	private List<CullingLightObject> _E00D;

	private float _E00E;

	private float _E00F;

	[Header("Flick Audio")]
	public AudioClip[] TurnOnClips;

	public float FlickHighTreshold = 0.8f;

	public float FlickLowTreshold = 0.35f;

	private bool _E010 = true;

	public Vector2 FlickVolume = new Vector2(0.3f, 0.7f);

	[Header("Damage")]
	public string SparksEffect = _E914._E000(10380);

	public Vector2 SparksFreq = new Vector2(2f, 3f);

	public string DestroyEffect = _E914._E000(10614);

	public float IntactTime;

	[Range(0f, 1f)]
	public float JointBreakProbability;

	private Rigidbody _E011;

	private bool _E012;

	private float _E013;

	public Transform SparksEmmiterTransform;

	public Transform DestroyEffectPivot;

	public Vector3 EffectDirection;

	public void Awake()
	{
		base._E000();
		if (AudioSource != null)
		{
			AudioSource.maxDistance = Rolloff;
		}
		Joint componentInChildren = GetComponentInChildren<Joint>();
		ConfigurableJoint configurableJoint = componentInChildren as ConfigurableJoint;
		if (configurableJoint != null)
		{
			configurableJoint.projectionMode = JointProjectionMode.PositionAndRotation;
		}
		if (componentInChildren != null)
		{
			componentInChildren.enablePreprocessing = false;
			_E011 = componentInChildren.gameObject.GetComponent<Rigidbody>();
			if (_E011 != null)
			{
				_E011.maxDepenetrationVelocity = 10f;
			}
		}
		this.m__E005 = (int)Mathf.Repeat(base.transform.position.x + base.transform.position.y * 10f + base.transform.position.z * 100f, 1000f);
		_E009 = new _E232(this.m__E005);
		if (AudioSource != null)
		{
			AudioSource.pitch = 1f + ((float)this.m__E005 / 1000f - 0.5f) * PitchRandom;
		}
		_E00B = new float[Lights.Length];
		_E00D = new List<CullingLightObject>(Lights.Length);
		for (int i = 0; i < Lights.Length; i++)
		{
			_E00B[i] = Lights[i].intensity;
			CullingLightObject component = Lights[i].GetComponent<CullingLightObject>();
			if (component != null)
			{
				_E00D.Add(component);
			}
		}
		_E00C = new Color[CustomLights.Length];
		for (int j = 0; j < CustomLights.Length; j++)
		{
			ref Color reference = ref _E00C[j];
			reference = CustomLights[j].Color;
		}
		_E004(LampState == State.TurningOn || LampState == State.On);
	}

	[ContextMenu("TurnOn")]
	private new void _E000()
	{
		_E0BD(State.On);
		if (!Application.isPlaying)
		{
			_E004(_E000: true);
		}
	}

	[ContextMenu("TurnOff")]
	private void _E001()
	{
		_E0BD(State.Off);
		if (!Application.isPlaying)
		{
			_E004(_E000: false);
		}
	}

	[ContextMenu("Destroy")]
	private void _E002()
	{
		_E0BD(State.Destroyed);
	}

	[ContextMenu("Damage")]
	private void _E003()
	{
		_E0BC(1f);
	}

	public override void _E0BC(float _E000)
	{
		this.m__E002 = TurnedOnFlickering;
		this.m__E003 = _E000 * IntactTime / 2f + IntactTime / 2f;
		this.m__E004 = 0f;
		this.m__E001 = (TurnedOnFlickering = 8f * (0.5f + _E000));
		if (UnityEngine.Random.Range(0f, 1f) < JointBreakProbability * _E000)
		{
			if (_E011 != null)
			{
				_E011.isKinematic = false;
			}
			_E012 = true;
		}
	}

	public override void _E0BD(State _E000)
	{
		switch (_E000)
		{
		case State.On:
			_E00E = UnityEngine.Random.Range(TurnedOnLengthMinMax.x, TurnedOnLengthMinMax.y);
			this.m__E007 = Time.time + _E00E;
			break;
		case State.Off:
			_E00F = UnityEngine.Random.Range(TurnedOffLengthMinMax.x, TurnedOffLengthMinMax.y);
			this.m__E007 = Time.time + _E00F;
			break;
		default:
			_E00F = 0f;
			this.m__E007 = Time.time;
			break;
		}
		switch (_E000)
		{
		case State.On:
			LampState = State.TurningOn;
			_E005(TurnedOnClipStart);
			break;
		case State.Off:
			LampState = State.TurningOff;
			break;
		case State.Destroyed:
			LampState = State.Destroyed;
			_E006(_E000: false, _E001: true);
			if (_E049<Effects>.Instantiated)
			{
				_E049<Effects>.Instance._E004(DestroyEffect, (!(DestroyEffectPivot == null)) ? DestroyEffectPivot.position : base.transform.position, (!(DestroyEffectPivot == null)) ? DestroyEffectPivot.TransformDirection(EffectDirection) : base.transform.TransformDirection(EffectDirection));
			}
			if (AudioSource != null)
			{
				AudioSource.Stop();
			}
			break;
		default:
			throw new ArgumentOutOfRangeException(_E914._E000(10617), _E000, null);
		}
	}

	private void _E004(bool _E000)
	{
		this.m__E007 = float.MaxValue;
		LampState = ((!_E000) ? State.Off : State.On);
		_E0BD(LampState);
		this.m__E007 = Time.time;
	}

	private void Update()
	{
		float num = 0f;
		float num2 = 1f;
		bool flag = this.m__E006;
		float time = Time.time;
		if (LampState == State.TurningOn)
		{
			if (Blinking)
			{
				if (_E009._E000(time, BlinkingFreq, Randomness))
				{
					flag = true;
					_E008 = time + SingleBlinkLength;
				}
				else if (time > _E008)
				{
					flag = false;
					_E008 = float.MaxValue;
				}
			}
			else
			{
				flag = true;
			}
			num = TurningOnFlickering;
			num2 = Mathf.Pow(1f - (this.m__E007 - time) / _E00E, FadeInPower);
			if (this.m__E007 < time)
			{
				LampState = State.On;
				this.m__E007 = float.MaxValue;
				_E005(TurnedOnClipLoop, _E001: true);
				flag = true;
			}
		}
		else if (LampState == State.TurningOff)
		{
			num = TurningOffFlickering;
			num2 = Mathf.Pow((this.m__E007 - time) / _E00F, FadeOutPower);
			if (this.m__E007 < time)
			{
				LampState = State.Off;
				this.m__E007 = float.MaxValue;
				if (TurnOffClip != null)
				{
					_E005(TurnOffClip);
				}
				else if (AudioSource != null)
				{
					AudioSource.Stop();
				}
				flag = false;
			}
		}
		else if (LampState == State.On)
		{
			if (this.m__E004 < 1f)
			{
				TurnedOnFlickering = Mathf.Lerp(this.m__E001, this.m__E002, this.m__E004);
				this.m__E004 += Time.deltaTime / this.m__E003;
			}
			else
			{
				TurnedOnFlickering = this.m__E002;
			}
			num = TurnedOnFlickering;
		}
		else if (LampState == State.Destroyed)
		{
			return;
		}
		if (num > 0f)
		{
			num2 += (Mathf.PerlinNoise(time * FlickeringFreq, this.m__E005) - 0.5f) * num;
		}
		_E006(flag);
		if (flag)
		{
			_E007(num2);
		}
		if (AudioSource != null && AudioSource.isPlaying && this.m__E000 < Time.time)
		{
			float num3 = _E6C3._E00A(base.transform.position);
			this.m__E000 = Time.time + 0.5f;
			if (num3 < (float)Rolloff && _E049<BetterAudio>.Instantiated)
			{
				AudioSource.outputAudioMixerGroup = _E049<BetterAudio>.Instance._E00A(base.transform.position, num3);
			}
		}
		if (this.m__E006 && _E012 && _E013 < Time.time)
		{
			if (_E049<Effects>.Instantiated)
			{
				_E049<Effects>.Instance._E004(SparksEffect, (!(SparksEmmiterTransform == null)) ? SparksEmmiterTransform.position : base.transform.position, Vector3.down);
			}
			_E013 = Time.time + UnityEngine.Random.Range(SparksFreq.x, SparksFreq.y);
		}
	}

	private void _E005(AudioClip _E000, bool _E001 = false)
	{
		if (_E000 == null)
		{
			return;
		}
		if (_E049<BetterAudio>.Instantiated && !_E001)
		{
			_E049<BetterAudio>.Instance._E00B(base.transform.position, _E000, _E6C3._E00A(base.transform.position), BetterAudio.AudioSourceGroupType.Impacts, Rolloff, UnityEngine.Random.Range(FlickVolume.x, FlickVolume.y), _E006: true);
		}
		else if (!(AudioSource == null))
		{
			AudioSource.loop = _E001;
			if (!(AudioSource.clip == _E000) || !AudioSource.isPlaying)
			{
				AudioSource.clip = _E000;
				AudioSource.Play();
			}
		}
	}

	private void _E006(bool _E000, bool _E001 = false)
	{
		if (_E000 == this.m__E006 && !_E001)
		{
			return;
		}
		this.m__E006 = _E000;
		Light[] lights = Lights;
		foreach (Light light in lights)
		{
			light.enabled = _E000;
		}
		foreach (CullingLightObject item in _E00D)
		{
			item._E001(_E000);
		}
		AdvancedLight[] customLights = CustomLights;
		foreach (AdvancedLight advancedLight in customLights)
		{
			advancedLight.enabled = _E000;
		}
		if (Application.isPlaying)
		{
			MaterialColor[] materials = Materials;
			foreach (MaterialColor materialColor in materials)
			{
				materialColor.GetMaterial.SetColor(materialColor.ParemeterName, (!_E000) ? materialColor.ColorOff : materialColor.ColorOn);
			}
		}
		GameObject[] onObjects = OnObjects;
		foreach (GameObject gameObject in onObjects)
		{
			gameObject.SetActive(value: false);
		}
		GameObject[] offObjects = OffObjects;
		foreach (GameObject gameObject2 in offObjects)
		{
			gameObject2.SetActive(value: false);
		}
		GameObject[] destroyedObjects = DestroyedObjects;
		foreach (GameObject gameObject3 in destroyedObjects)
		{
			gameObject3.SetActive(value: false);
		}
		GameObject[] array = ((LampState == State.Destroyed) ? DestroyedObjects : ((!this.m__E006) ? OffObjects : OnObjects));
		GameObject[] array2 = array;
		foreach (GameObject gameObject4 in array2)
		{
			gameObject4.SetActive(value: true);
		}
	}

	private void _E007(float _E000)
	{
		if (_E000 == _E00A)
		{
			return;
		}
		if (!_E010)
		{
			_E010 = _E000 < FlickLowTreshold;
		}
		else if (_E000 > FlickHighTreshold)
		{
			_E010 = false;
			if (TurnOnClips.Length > 0)
			{
				if (_E049<BetterAudio>.Instantiated)
				{
					_E049<BetterAudio>.Instance._E00B(base.transform.position, TurnOnClips[UnityEngine.Random.Range(0, TurnOnClips.Length)], _E6C3._E00A(base.transform.position), BetterAudio.AudioSourceGroupType.Impacts, Rolloff, UnityEngine.Random.Range(FlickVolume.x, FlickVolume.y), _E006: true);
				}
				else
				{
					AudioSource.pitch = 1f + UnityEngine.Random.Range(0f - PitchRandom, PitchRandom);
					AudioSource.PlayOneShot(TurnOnClips[UnityEngine.Random.Range(0, TurnOnClips.Length)], UnityEngine.Random.Range(FlickVolume.x, FlickVolume.y));
				}
			}
		}
		_E00A = _E000;
		for (int i = 0; i < Lights.Length; i++)
		{
			Lights[i].intensity = _E00B[i] * _E000;
		}
		for (int j = 0; j < _E00D.Count; j++)
		{
			_E00D[j]._E000(_E000);
		}
		for (int k = 0; k < CustomLights.Length; k++)
		{
			CustomLights[k].Color = _E00C[k] * _E000;
		}
		if (Application.isPlaying)
		{
			MaterialColor[] materials = Materials;
			foreach (MaterialColor materialColor in materials)
			{
				materialColor.GetMaterial.SetColor(materialColor.ParemeterName, Color.Lerp(materialColor.ColorOff, materialColor.ColorOn, _E000));
			}
		}
	}
}
