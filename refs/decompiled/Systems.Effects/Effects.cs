using System;
using System.Collections.Generic;
using DeferredDecals;
using EFT;
using EFT.Ballistics;
using UnityEngine;

namespace Systems.Effects;

public class Effects : MonoBehaviour
{
	[Serializable]
	public class Effect
	{
		[Serializable]
		public class ParticleSys
		{
			public enum Type
			{
				Forward,
				Cone,
				Hemisphere,
				Circle,
				ConeNormalized,
				Cone60
			}

			public Emitter Particle;

			public Vector2 Distance;

			public Type RandomType;

			public int MinCount;

			public int RandomCountRange;

			public bool UseRandomScale;

			public Vector3 RandomScale;

			public void _E000(Vector3 _E000, Vector3 _E001, float _E002)
			{
				if (_E002 < Distance.x || _E002 > Distance.y)
				{
					return;
				}
				switch (RandomType)
				{
				case Type.Forward:
				{
					int num2 = ((RandomCountRange >= 1) ? _E5B0._E004(MinCount, RandomCountRange) : MinCount);
					for (int j = 0; j < num2; j++)
					{
						Vector3 vector2 = _E001;
						vector2 = ((!UseRandomScale) ? vector2 : Vector3.Scale(vector2, RandomScale));
						Particle._E2D9(_E000, vector2);
					}
					break;
				}
				case Type.Cone:
				{
					int num5 = ((RandomCountRange >= 1) ? _E5B0._E004(MinCount, RandomCountRange) : MinCount);
					for (int m = 0; m < num5; m++)
					{
						Vector3 vector5 = _E001 + _E5B0._E00A();
						vector5 = ((!UseRandomScale) ? vector5 : Vector3.Scale(vector5, RandomScale));
						Particle._E2D9(_E000, vector5);
					}
					break;
				}
				case Type.ConeNormalized:
				{
					int num4 = ((RandomCountRange >= 1) ? _E5B0._E004(MinCount, RandomCountRange) : MinCount);
					for (int l = 0; l < num4; l++)
					{
						Vector3 vector4 = Vector3.Normalize(_E001 + _E5B0._E00B());
						vector4 = ((!UseRandomScale) ? vector4 : Vector3.Scale(vector4, RandomScale));
						Particle._E2D9(_E000, vector4);
					}
					break;
				}
				case Type.Hemisphere:
				{
					int num3 = ((RandomCountRange >= 1) ? _E5B0._E004(MinCount, RandomCountRange) : MinCount);
					for (int k = 0; k < num3; k++)
					{
						Vector3 vector3 = _E5B0._E00B();
						vector3 = ((!UseRandomScale) ? vector3 : Vector3.Scale(vector3, RandomScale));
						Particle._E2D9(_E000, vector3);
					}
					break;
				}
				case Type.Circle:
				{
					int num6 = ((RandomCountRange >= 1) ? _E5B0._E004(MinCount, RandomCountRange) : MinCount);
					for (int n = 0; n < num6; n++)
					{
						Vector3 vector6 = _E5B0._E00D();
						vector6 = ((!UseRandomScale) ? vector6 : Vector3.Scale(vector6, RandomScale));
						Vector3 vector7 = _E000;
						vector7.y += 0.3f;
						Particle._E2D9(vector7, vector6);
					}
					break;
				}
				case Type.Cone60:
				{
					int num = ((RandomCountRange >= 1) ? _E5B0._E004(MinCount, RandomCountRange) : MinCount);
					for (int i = 0; i < num; i++)
					{
						Vector3 vector = _E5B0._E00C();
						vector = ((!UseRandomScale) ? vector : Vector3.Scale(vector, RandomScale));
						Particle._E2D9(_E000, vector);
					}
					break;
				}
				}
			}
		}

		public string Name;

		public MaterialType[] MaterialTypes;

		public ParticleSys[] Particles = new ParticleSys[0];

		public SoundBank Sound;

		public DecalSystem Decal;

		public bool Flash;

		public int FlareID;

		public float FlashMaxDist = 50f;

		public float FlashTime = 0.07f;

		public bool Light;

		public Color LightColor = new Color(1f, 0.83f, 0.45f, 1f);

		public float LightMaxDist = 50f;

		public float LightRange = 1.5f;

		public float LightIntensity = 5f;

		public float LightTime = 0.1f;

		public float ParticlesShift;

		public bool Wind;

		public float WindIntensity = 1f;

		public float WindRadius = 20f;

		public float WindTime = 1f;

		public float WindMaxDist = 200f;

		public bool UseDeferredDecals;

		[HideInInspector]
		public DeferredDecalRenderer DeferredDecals;

		public void _E000(Vector3 _E000, Vector3 _E001, BallisticCollider _E002, bool _E003 = true, float _E004 = 1f, bool _E005 = false)
		{
			float num = Vector3.Distance(_E6C3.Camera.transform.position, _E000);
			for (int i = 0; i < Particles.Length; i++)
			{
				Particles[i]._E000(_E000 + _E001 * ParticlesShift, _E001, num);
			}
			if (_E003 && !_E005)
			{
				if ((!UseDeferredDecals || (UseDeferredDecals && !EFTHardSettings.Instance.DEFERRED_DECALS_ENABLED)) && Decal != null)
				{
					Decal.Add(_E000, _E001);
				}
				bool flag = Name.ToLower().Contains(_E914._E000(91896));
				if (UseDeferredDecals && DeferredDecals != null && (MaterialTypes.Length > 0 || flag) && EFTHardSettings.Instance.DEFERRED_DECALS_ENABLED)
				{
					DeferredDecals._E004(_E000, _E001, _E002, flag);
				}
			}
			if (Sound != null && _E004 > 0f)
			{
				_E049<BetterAudio>.Instance._E00C(_E000, Sound, _E6C3._E00A(_E000), _E004, -1f, EnvironmentManager.Environment, _E006: true);
			}
			_E000 += _E001 * 0.05f;
			if (Light && num < LightMaxDist)
			{
				_E89C.Add(_E000, LightColor, LightRange, LightIntensity, LightTime);
			}
			if (Flash && num < FlashMaxDist)
			{
				FlareForEffects.Add(_E000, FlareID, FlashTime);
			}
			if (Wind && num < WindMaxDist)
			{
				WindPool.Add(_E000, WindRadius, WindIntensity, WindTime);
			}
		}
	}

	public DeferredDecalRenderer DeferredDecals;

	public bool UseDecalPainter;

	public TextureDecalsPainter TexDecals;

	public SoundBank[] AdditionalSoundEffects;

	public Effect[] EffectsArray;

	public Transform CurrentCameraStaticQwe;

	private Dictionary<MaterialType, Effect> m__E000;

	private Dictionary<string, Effect> m__E001;

	public void OnValidate()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		this.m__E000 = new Dictionary<MaterialType, Effect>(EffectsArray.Length, default(_E5AE<MaterialType>));
		this.m__E001 = new Dictionary<string, Effect>();
		Effect[] effectsArray = EffectsArray;
		foreach (Effect effect in effectsArray)
		{
			effect.DeferredDecals = DeferredDecals;
			MaterialType[] materialTypes = effect.MaterialTypes;
			foreach (MaterialType key in materialTypes)
			{
				if (!this.m__E000.ContainsKey(key))
				{
					this.m__E000.Add(key, effect);
				}
			}
			this.m__E001.Add(effect.Name, effect);
		}
	}

	private void Awake()
	{
		this.m__E000 = new Dictionary<MaterialType, Effect>(EffectsArray.Length, default(_E5AE<MaterialType>));
		this.m__E001 = new Dictionary<string, Effect>();
		Effect[] effectsArray = EffectsArray;
		foreach (Effect effect in effectsArray)
		{
			effect.DeferredDecals = DeferredDecals;
			MaterialType[] materialTypes = effect.MaterialTypes;
			foreach (MaterialType key in materialTypes)
			{
				if (!this.m__E000.ContainsKey(key))
				{
					this.m__E000.Add(key, effect);
				}
			}
			this.m__E001.Add(effect.Name, effect);
		}
		Dictionary<Emitter, List<Effect>> dictionary = new Dictionary<Emitter, List<Effect>>();
		Effect[] effectsArray2 = EffectsArray;
		foreach (Effect effect2 in effectsArray2)
		{
			Effect.ParticleSys[] particles = effect2.Particles;
			foreach (Effect.ParticleSys particleSys in particles)
			{
				if (!dictionary.TryGetValue(particleSys.Particle, out var value))
				{
					dictionary.Add(particleSys.Particle, value = new List<Effect>());
				}
				value.Add(effect2);
			}
		}
		string text = string.Empty;
		foreach (KeyValuePair<Emitter, List<Effect>> item in dictionary)
		{
			text = text + _E914._E000(12001) + item.Key.name + _E914._E000(91889);
			List<Effect> value2 = item.Value;
			foreach (Effect item2 in value2)
			{
				text = text + _E914._E000(91892) + item2.Name;
			}
		}
	}

	public void _E000(IEnumerable<_E457> _E000, Vector3 _E001, Vector3 _E002)
	{
		if (UseDecalPainter && TexDecals != null)
		{
			TexDecals._E004(_E000, _E001, _E002);
		}
	}

	public void _E001(Vector3 _E000, Vector3 _E001)
	{
		if (DeferredDecals != null)
		{
			DeferredDecals._E003(_E000, _E001);
		}
	}

	public void _E002(BallisticCollider _E000, Vector3 _E001, Vector3 _E002, float _E003 = 1f, bool _E004 = false)
	{
		if (this.m__E000.TryGetValue(_E000.TypeOfMaterial, out var value))
		{
			value._E000(_E001, _E002, _E000, _E003: true, _E003, _E004);
		}
		else
		{
			this.m__E000[MaterialType.None]._E000(_E001, _E002, _E000, _E003: true, _E003, _E004);
		}
	}

	public void _E003(int _E000, Vector3 _E001, Vector3 _E002)
	{
		EffectsArray[_E000]._E000(_E001, _E002, null);
	}

	public void _E004(string _E000, Vector3 _E001, Vector3 _E002)
	{
		if (this.m__E001.ContainsKey(_E000))
		{
			this.m__E001[_E000]._E000(_E001, _E002, null);
		}
	}

	public Effect _E005(MaterialType _E000)
	{
		Effect value;
		return (!this.m__E000.TryGetValue(_E000, out value)) ? null : value;
	}
}
