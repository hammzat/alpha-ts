using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityStandardAssets.ImageEffects;

public class EffectsController : MonoBehaviour
{
	private abstract class _E87A
	{
		[CompilerGenerated]
		private sealed class _E87B
		{
			internal _E474 _E000;

			internal bool _E000(_E474 _E000)
			{
				return _E000.GetType() == this._E000.GetType();
			}
		}

		public List<_E474> ActiveEffects = new List<_E474>();

		public Type[] ValidTypes;

		public float MaxEffectValue;

		protected EffectsController _E000;

		public virtual void _E2DA(_E474 _E000)
		{
			Type[] validTypes = ValidTypes;
			foreach (Type type in validTypes)
			{
				if (_E000.GetType() == type)
				{
					ActiveEffects.Add(_E000);
					_E2DD(_E000: true);
				}
			}
		}

		public virtual void _E2DB(_E474 _E000)
		{
			Type[] validTypes = ValidTypes;
			foreach (Type type in validTypes)
			{
				if (_E000.GetType() == type)
				{
					ActiveEffects.RemoveAll((_E474 obj) => obj.GetType() == _E000.GetType());
					if (ActiveEffects.Count == 0)
					{
						_E2DD(_E000: false);
					}
				}
			}
		}

		protected float _E000()
		{
			float num = 0f;
			for (int i = 0; i < ActiveEffects.Count; i++)
			{
				num += ActiveEffects[i].CurrentAmount;
			}
			return num;
		}

		public abstract void _E2DC();

		public abstract void _E2DD(bool _E000);
	}

	private sealed class _E87C : _E87A
	{
		public CC_FastVignette Effect;

		public _E87C(EffectsController _E000, CC_FastVignette _E001, float _E002, params Type[] _E003)
		{
			base._E000 = _E000;
			MaxEffectValue = _E002;
			Effect = _E001;
			ValidTypes = _E003;
		}

		public override void _E2DC()
		{
			float value = _E000();
			Effect.darkness = Mathf.Clamp01(value) * MaxEffectValue * base._E000.FastVineteFlicker.Evaluate(Time.realtimeSinceStartup);
		}

		public override void _E2DD(bool _E000)
		{
			Effect.enabled = _E000;
		}
	}

	private sealed class _E87D : _E87A
	{
		public CC_DoubleVision Effect;

		public _E87D(EffectsController _E000, CC_DoubleVision _E001, float _E002, params Type[] _E003)
		{
			base._E000 = _E000;
			MaxEffectValue = _E002;
			Effect = _E001;
			ValidTypes = _E003;
		}

		public override void _E2DC()
		{
			float value = _E000();
			Effect.amount = Mathf.Clamp01(value) * MaxEffectValue;
		}

		public override void _E2DD(bool _E000)
		{
			Effect.enabled = _E000;
		}
	}

	private sealed class _E87E : _E87A
	{
		public CC_HueFocus Effect;

		public _E87E(EffectsController _E000, CC_HueFocus _E001, float _E002, params Type[] _E003)
		{
			base._E000 = _E000;
			MaxEffectValue = _E002;
			Effect = _E001;
			ValidTypes = _E003;
		}

		public override void _E2DC()
		{
			float value = _E000();
			Effect.amount = Mathf.Clamp01(value) * MaxEffectValue;
		}

		public override void _E2DD(bool _E000)
		{
			Effect.enabled = _E000;
		}
	}

	private sealed class _E87F : _E87A
	{
		public CC_RadialBlur Effect;

		public _E87F(EffectsController _E000, CC_RadialBlur _E001, float _E002, params Type[] _E003)
		{
			base._E000 = _E000;
			MaxEffectValue = _E002;
			Effect = _E001;
			ValidTypes = _E003;
		}

		public override void _E2DC()
		{
			float value = _E000();
			Effect.amount = Mathf.Clamp01(value) * MaxEffectValue;
		}

		public override void _E2DD(bool _E000)
		{
			Effect.enabled = _E000;
		}
	}

	private sealed class _E880 : _E87A
	{
		[CompilerGenerated]
		private sealed class _E881
		{
			internal _E474 _E000;

			internal bool _E000(_E474 _E000)
			{
				return _E000.GetType() == this._E000.GetType();
			}

			internal bool _E001(_E474 _E000)
			{
				return _E000.GetType() == this._E000.GetType();
			}
		}

		public CC_Sharpen Effect;

		private new float m__E000;

		private float _E001;

		[CompilerGenerated]
		private static Predicate<_E474> _E002;

		public _E880(EffectsController _E000, CC_Sharpen _E001, float _E002, float _E003, params Type[] _E004)
		{
			base._E000 = _E000;
			MaxEffectValue = _E002;
			Effect = _E001;
			ValidTypes = _E004;
			this.m__E000 = _E003;
		}

		public override void _E2DA(_E474 _E000)
		{
			if (_E000 == null || _E000 is _E45F.MedEffect)
			{
				return;
			}
			if (_E000 is _E45F.Healer && (_E000 as _E45F.Healer).MedItem != null && (_E000 as _E45F.Healer).MedItem.hpResourceRate > 0f)
			{
				_E001 = 0f;
				ActiveEffects.Add(_E000);
				_E2DD(_E000: true);
				return;
			}
			Type[] validTypes = ValidTypes;
			foreach (Type type in validTypes)
			{
				if (_E000.GetType() == type && !(_E000 is _E45F.Healer))
				{
					_E001 = 0f;
					ActiveEffects.Add(_E000);
					_E2DD(_E000: true);
				}
			}
		}

		public override void _E2DB(_E474 _E000)
		{
			if (_E000 is _E45F.MedEffect)
			{
				return;
			}
			if (_E000 is _E45F.Healer && (_E000 as _E45F.Healer).MedItem != null && (_E000 as _E45F.Healer).MedItem.hpResourceRate > 0f)
			{
				ActiveEffects.RemoveAll((_E474 obj) => obj.GetType() == _E000.GetType());
				if (ActiveEffects.Count == 0)
				{
					_E2DD(_E000: false);
				}
				return;
			}
			Type[] validTypes = ValidTypes;
			foreach (Type type in validTypes)
			{
				if (_E000.GetType() == type && !(_E000 is _E45F.Healer))
				{
					ActiveEffects.RemoveAll((_E474 obj) => obj.GetType() == _E000.GetType());
					if (ActiveEffects.Count == 0)
					{
						_E2DD(_E000: false);
					}
				}
			}
		}

		public override void _E2DC()
		{
			float value = _E000();
			Effect.strength = Mathf.Clamp01(value) * MaxEffectValue * Mathf.Clamp01(1f - _E001);
			_E001 += Time.deltaTime / this.m__E000;
			if (_E001 >= 1f)
			{
				ActiveEffects.RemoveAll((_E474 _E000) => _E000 is PainHealer);
				if (ActiveEffects.Count == 0)
				{
					_E2DD(_E000: false);
				}
			}
		}

		public override void _E2DD(bool _E000)
		{
			Effect.enabled = _E000;
		}

		[CompilerGenerated]
		private new static bool _E000(_E474 _E000)
		{
			return _E000 is PainHealer;
		}
	}

	private sealed class _E882 : _E87A
	{
		[CompilerGenerated]
		private sealed class _E883
		{
			internal _E474 _E000;

			internal bool _E000(_E474 _E000)
			{
				return _E000.GetType() == this._E000.GetType();
			}

			internal bool _E001(_E474 _E000)
			{
				return _E000.GetType() == this._E000.GetType();
			}
		}

		public DesaturateEffect Effect;

		private new Dictionary<Type, float> _E000 = new Dictionary<Type, float>
		{
			{
				typeof(_E45F.Healer),
				0.2f
			},
			{
				typeof(_E45F.Exhaustion),
				0.6f
			},
			{
				typeof(Pain),
				0.75f
			}
		};

		private float _E001 = 0.3f;

		public _E882(EffectsController _E000, DesaturateEffect _E001, float _E002, params Type[] _E003)
		{
			base._E000 = _E000;
			MaxEffectValue = _E002;
			Effect = _E001;
			ValidTypes = _E003;
		}

		public override void _E2DA(_E474 _E000)
		{
			if (_E000 == null || _E000 is _E45F.MedEffect)
			{
				return;
			}
			if (_E000 is _E45F.Healer && (_E000 as _E45F.Healer).MedItem != null && (_E000 as _E45F.Healer).MedItem.hpResourceRate > 0f)
			{
				ActiveEffects.Add(_E000);
				_E2DD(_E000: true);
			}
			else
			{
				Type[] validTypes = ValidTypes;
				foreach (Type type in validTypes)
				{
					if (_E000.GetType() == type && !(_E000 is _E45F.Healer))
					{
						ActiveEffects.Add(_E000);
					}
				}
			}
			MaxEffectValue = 0f;
			foreach (_E474 activeEffect in ActiveEffects)
			{
				if (MaxEffectValue <= this._E000[activeEffect.GetType()])
				{
					MaxEffectValue = this._E000[activeEffect.GetType()];
				}
			}
			if (Math.Abs(MaxEffectValue) < 0.0001f)
			{
				MaxEffectValue = _E001;
			}
		}

		public override void _E2DB(_E474 _E000)
		{
			if (_E000 == null || _E000 is _E45F.MedEffect)
			{
				return;
			}
			if (_E000 is _E45F.Healer && (_E000 as _E45F.Healer).MedItem != null && (_E000 as _E45F.Healer).MedItem.hpResourceRate > 0f)
			{
				ActiveEffects.RemoveAll((_E474 obj) => obj.GetType() == _E000.GetType());
				if (ActiveEffects.Count == 0)
				{
					_E2DD(_E000: false);
				}
			}
			else
			{
				Type[] validTypes = ValidTypes;
				foreach (Type type in validTypes)
				{
					if (_E000.GetType() == type && !(_E000 is _E45F.Healer))
					{
						ActiveEffects.RemoveAll((_E474 obj) => obj.GetType() == _E000.GetType());
					}
				}
			}
			MaxEffectValue = 0f;
			foreach (_E474 activeEffect in ActiveEffects)
			{
				if (MaxEffectValue <= this._E000[activeEffect.GetType()])
				{
					MaxEffectValue = this._E000[activeEffect.GetType()];
				}
			}
			if (Math.Abs(MaxEffectValue) < 0.0001f)
			{
				MaxEffectValue = _E001;
			}
		}

		public override void _E2DC()
		{
			float num = _E000();
			if (ActiveEffects.Count == 0)
			{
				Effect.desaturateAmount = Mathf.Lerp(Effect.desaturateAmount, _E001, Mathf.Clamp((Effect.desaturateAmount - _E001) * Time.deltaTime, 0.01f, 0.015f));
			}
			else
			{
				Effect.desaturateAmount = Mathf.MoveTowards(Effect.desaturateAmount, MaxEffectValue, num * Time.deltaTime);
			}
		}

		public override void _E2DD(bool _E000)
		{
		}
	}

	private sealed class _E884 : _E87A
	{
		public CC_Blend Effect;

		public _E884(EffectsController _E000, CC_Blend _E001, float _E002, params Type[] _E003)
		{
			base._E000 = _E000;
			MaxEffectValue = _E002;
			Effect = _E001;
			ValidTypes = _E003;
		}

		public override void _E2DC()
		{
			float value = _E000();
			Effect.amount = Mathf.Clamp01(value) * MaxEffectValue;
		}

		public override void _E2DD(bool _E000)
		{
			Effect.enabled = _E000;
		}
	}

	private sealed class _E885 : _E87A
	{
		public CC_Wiggle Effect;

		private new float _E000;

		private float _E001;

		private Dictionary<Type, float> _E002 = new Dictionary<Type, float>
		{
			{
				typeof(_E45F.Contusion),
				1f
			},
			{
				typeof(LowEdgeHealth),
				0.4f
			}
		};

		private Dictionary<Type, float> _E003 = new Dictionary<Type, float>
		{
			{
				typeof(_E45F.Contusion),
				12f
			},
			{
				typeof(LowEdgeHealth),
				5f
			}
		};

		public _E885(EffectsController _E000, CC_Wiggle _E001, float _E002, params Type[] _E003)
		{
			base._E000 = _E000;
			MaxEffectValue = _E002;
			Effect = _E001;
			ValidTypes = _E003;
		}

		public override void _E2DA(_E474 _E000)
		{
			Type[] validTypes = ValidTypes;
			foreach (Type type in validTypes)
			{
				if (_E000.GetType() == type)
				{
					ActiveEffects.Add(_E000);
					_E2DD(_E000: true);
				}
			}
			this._E000 = 0f;
			_E001 = 0f;
			foreach (_E474 activeEffect in ActiveEffects)
			{
				if (this._E000 <= _E002[activeEffect.GetType()])
				{
					this._E000 = _E002[activeEffect.GetType()];
				}
				if (_E001 <= _E003[activeEffect.GetType()])
				{
					_E001 = _E003[activeEffect.GetType()];
				}
			}
		}

		public override void _E2DB(_E474 _E000)
		{
			base._E2DB(_E000);
			this._E000 = 0f;
			_E001 = 0f;
			foreach (_E474 activeEffect in ActiveEffects)
			{
				if (this._E000 <= _E002[activeEffect.GetType()])
				{
					this._E000 = _E002[activeEffect.GetType()];
				}
				if (_E001 <= _E003[activeEffect.GetType()])
				{
					_E001 = _E003[activeEffect.GetType()];
				}
			}
		}

		public override void _E2DC()
		{
			float value = _E000();
			Effect.speed = Mathf.Clamp01(value) * _E000;
			Effect.scale = Mathf.Clamp01(value) * _E001;
		}

		public override void _E2DD(bool _E000)
		{
			Effect.enabled = _E000;
		}
	}

	private sealed class _E886 : _E87A
	{
		[CompilerGenerated]
		private sealed class _E887
		{
			internal _E474 _E000;

			internal bool _E000(_E474 _E000)
			{
				return _E000.GetType() == this._E000.GetType();
			}
		}

		public MotionBlur Effect;

		private new Dictionary<Type, float> _E000 = new Dictionary<Type, float>
		{
			{
				typeof(_E45F.Contusion),
				0.8f
			},
			{
				typeof(LowEdgeHealth),
				0.3f
			}
		};

		private float _E001;

		public _E886(EffectsController _E000, MotionBlur _E001, float _E002, params Type[] _E003)
		{
			base._E000 = _E000;
			MaxEffectValue = _E002;
			Effect = _E001;
			ValidTypes = _E003;
		}

		public override void _E2DC()
		{
			float value = _E000();
			MaxEffectValue = Mathf.Lerp(MaxEffectValue, _E001, Time.deltaTime);
			Effect.blurAmount = Mathf.Clamp01(value) * MaxEffectValue;
		}

		public override void _E2DA(_E474 _E000)
		{
			Type[] validTypes = ValidTypes;
			foreach (Type type in validTypes)
			{
				if (_E000.GetType() == type)
				{
					ActiveEffects.Add(_E000);
					_E2DD(_E000: true);
				}
			}
			_E001 = 0f;
			foreach (_E474 activeEffect in ActiveEffects)
			{
				if (_E001 <= this._E000[activeEffect.GetType()])
				{
					_E001 = this._E000[activeEffect.GetType()];
				}
			}
		}

		public override void _E2DB(_E474 _E000)
		{
			Type[] validTypes = ValidTypes;
			foreach (Type type in validTypes)
			{
				if (_E000.GetType() == type)
				{
					ActiveEffects.RemoveAll((_E474 obj) => obj.GetType() == _E000.GetType());
					if (ActiveEffects.Count == 0)
					{
						_E2DD(_E000: false);
					}
				}
			}
			_E001 = 0f;
			foreach (_E474 activeEffect in ActiveEffects)
			{
				if (_E001 <= this._E000[activeEffect.GetType()])
				{
					_E001 = this._E000[activeEffect.GetType()];
				}
			}
		}

		public override void _E2DD(bool _E000)
		{
			Effect.enabled = _E000;
		}
	}

	private sealed class _E888 : _E87A
	{
		public BloomAndLensFlares Effect;

		public _E888(EffectsController _E000, BloomAndLensFlares _E001, float _E002, params Type[] _E003)
		{
			base._E000 = _E000;
			MaxEffectValue = _E002;
			Effect = _E001;
			ValidTypes = _E003;
		}

		public override void _E2DC()
		{
			Effect.bloomIntensity = Mathf.MoveTowards(Effect.bloomIntensity, base._E000.MinBloom, Time.deltaTime);
			if (ActiveEffects.Count == 0)
			{
				Effect.bloomIntensity = Mathf.MoveTowards(Effect.bloomIntensity, base._E000.MaxBloom, Time.deltaTime * 3f);
			}
		}

		public override void _E2DD(bool _E000)
		{
		}
	}

	public Player _player;

	[SerializeField]
	private GameObject _effectsPrefab;

	[SerializeField]
	public AnimationCurve FastVineteFlicker;

	[SerializeField]
	[Range(0f, 30f)]
	public float MedKitEffectDuration = 15f;

	private CC_FastVignette m__E000;

	private CC_DoubleVision m__E001;

	private CC_HueFocus m__E002;

	private CC_RadialBlur m__E003;

	private CC_Sharpen m__E004;

	private CC_Blend m__E005;

	private CC_Blend m__E006;

	private CC_Wiggle m__E007;

	private DesaturateEffect _E008;

	private MotionBlur _E009;

	private BloomAndLensFlares _E00A;

	private BloodOnScreen _E00B;

	private FastBlur _E00C;

	private readonly List<_E87A> _E00D = new List<_E87A>();

	private bool _E00E;

	private float _E00F;

	private float _E010;

	private float _E011;

	private float _E012;

	private float _E013;

	private float _E014;

	private float _E015;

	public float MaxBloom;

	public float MinBloom = 0.77f;

	private DeathFade _E016;

	[CompilerGenerated]
	private static Func<EBodyPart, bool> _E017;

	private void _E000()
	{
		EffectsCurveData component = _effectsPrefab.GetComponent<EffectsCurveData>();
		if (component != null)
		{
			FastVineteFlicker = component.FastVineteFlicker;
		}
		else
		{
			Debug.LogError(_E914._E000(91846));
		}
		FastVineteFlicker.postWrapMode = WrapMode.Loop;
		_E008 = GetComponent<DesaturateEffect>();
		_E00A = GetComponent<BloomAndLensFlares>();
		_E00B = GetComponent<BloodOnScreen>();
		_E00C = GetComponent<FastBlur>();
		_E016 = GetComponent<DeathFade>();
		if (_E016 != null)
		{
			_E016.enabled = false;
		}
		MaxBloom = _E00A.bloomIntensity;
		DepthOfField component2 = _effectsPrefab.GetComponent<DepthOfField>();
		if (base.gameObject.GetComponent<DepthOfField>() == null)
		{
			base.gameObject._E001(component2);
			_E6C3.DoF = base.gameObject.GetComponent<DepthOfField>();
		}
		CC_FastVignette component3 = _effectsPrefab.GetComponent<CC_FastVignette>();
		this.m__E000 = base.gameObject.GetComponent<CC_FastVignette>() ?? base.gameObject._E001(component3);
		this.m__E000.sharpness = component3.sharpness;
		this.m__E000.center = component3.center;
		this.m__E000.shader = component3.shader;
		_E012 = component3.darkness;
		this.m__E000.enabled = false;
		CC_DoubleVision component4 = _effectsPrefab.GetComponent<CC_DoubleVision>();
		this.m__E001 = base.gameObject.GetComponent<CC_DoubleVision>() ?? base.gameObject._E001(component4);
		this.m__E001.shader = component4.shader;
		this.m__E001.enabled = false;
		this.m__E001.displace = component4.displace;
		_E011 = component4.amount;
		CC_HueFocus component5 = _effectsPrefab.GetComponent<CC_HueFocus>();
		this.m__E002 = base.gameObject.GetComponent<CC_HueFocus>() ?? base.gameObject._E001(component5);
		this.m__E002.hue = component5.hue;
		this.m__E002.range = component5.range;
		this.m__E002.boost = component5.boost;
		this.m__E002.shader = component5.shader;
		this.m__E002.enabled = false;
		CC_RadialBlur component6 = _effectsPrefab.GetComponent<CC_RadialBlur>();
		this.m__E003 = base.gameObject.GetComponent<CC_RadialBlur>() ?? base.gameObject._E001(component6);
		this.m__E003.shader = component6.shader;
		this.m__E003.enabled = false;
		this.m__E003.quality = component6.quality;
		this.m__E003.center = component6.center;
		_E00F = component6.amount;
		CC_Blend cC_Blend = _effectsPrefab.GetComponents<CC_Blend>()[0];
		this.m__E006 = base.gameObject._E001(cC_Blend);
		this.m__E006.shader = cC_Blend.shader;
		this.m__E006.enabled = false;
		_E010 = cC_Blend.amount;
		CC_Blend cC_Blend2 = _effectsPrefab.GetComponents<CC_Blend>()[1];
		this.m__E005 = base.gameObject._E001(cC_Blend2);
		this.m__E005.shader = cC_Blend2.shader;
		this.m__E005.enabled = false;
		_E010 = cC_Blend2.amount;
		CC_Wiggle component7 = _effectsPrefab.GetComponent<CC_Wiggle>();
		this.m__E007 = base.gameObject.GetComponent<CC_Wiggle>() ?? base.gameObject._E001(component7);
		this.m__E007.shader = component7.shader;
		this.m__E007.enabled = false;
		_E013 = component7.scale;
		MotionBlur component8 = _effectsPrefab.GetComponent<MotionBlur>();
		_E009 = base.gameObject.GetComponent<MotionBlur>() ?? base.gameObject._E001(component8);
		_E009.shader = component8.shader;
		_E009.enabled = false;
		_E014 = component8.blurAmount;
		CC_Sharpen component9 = _effectsPrefab.GetComponent<CC_Sharpen>();
		this.m__E004 = base.gameObject.GetComponent<CC_Sharpen>() ?? base.gameObject._E001(component9);
		this.m__E004.shader = component9.shader;
		this.m__E004.enabled = false;
		_E015 = component9.strength;
		_E00E = true;
		_E00D.Add(new _E880(this, this.m__E004, _E015, MedKitEffectDuration, typeof(_E45F.Healer), typeof(PainHealer)));
		_E00D.Add(new _E882(this, _E008, 1f, typeof(_E45F.Healer), typeof(_E45F.Exhaustion), typeof(Pain)));
		_E00D.Add(new _E87F(this, this.m__E003, _E00F, typeof(_E45F.Dehydration)));
		_E00D.Add(new _E884(this, this.m__E006, _E010, typeof(_E45F.Bloodloss)));
		_E00D.Add(new _E884(this, this.m__E005, _E010, typeof(LowEdgeHealth)));
		_E00D.Add(new _E87D(this, this.m__E001, _E011, typeof(_E45F.Contusion)));
		_E00D.Add(new _E87C(this, this.m__E000, _E012, typeof(_E45F.Exhaustion)));
		_E00D.Add(new _E885(this, this.m__E007, _E013, typeof(_E45F.Contusion), typeof(LowEdgeHealth)));
		_E00D.Add(new _E886(this, _E009, _E014, typeof(_E45F.Contusion), typeof(LowEdgeHealth)));
		_E00D.Add(new _E888(this, _E00A, _E00A.bloomIntensity, typeof(_E45F.Contusion)));
	}

	public void _E001()
	{
		if (!_E00E)
		{
			_E000();
		}
		IEnumerable<_E476> enumerable = ((EBodyPart[])Enum.GetValues(typeof(EBodyPart))).Where((EBodyPart _E000) => _E000 != EBodyPart.Common).SelectMany((EBodyPart _E000) => _player.HealthController._E1B4(_E000));
		foreach (_E476 item in enumerable)
		{
			foreach (_E87A item2 in _E00D)
			{
				item2._E2DA(item);
			}
		}
		_player.HealthController._E01C += _E004;
		_player.HealthController._E01D += _E005;
		_player.HealthController._E014 += _E002;
		_player.HealthController._E019 += _E003;
	}

	private void _E002(EBodyPart _E000, float _E001, _E45F.EDamageType _E002, List<_E476> _E003)
	{
		if (base.enabled && base.gameObject.activeInHierarchy && _E002 != _E45F.EDamageType.Bloodloss && _E002 != _E45F.EDamageType.SelfState && _E002 != _E45F.EDamageType.Undefined)
		{
			Vector3 onUnitSphere = UnityEngine.Random.onUnitSphere;
			Vector3 direction = new Vector3(onUnitSphere.x, 0f, onUnitSphere.z);
			direction = base.transform.InverseTransformDirection(direction).normalized;
			_E00B.enabled = true;
			_E00C.enabled = true;
			_E00B._E000(direction, _E001);
			_E00C._E000(_E001 * 5f);
			if (_E002 != _E45F.EDamageType.Bloodloss)
			{
				_player.ProceduralWeaponAnimation.ForceReact._E000(-onUnitSphere, _E001);
			}
		}
	}

	private void _E003(_E494 _E000)
	{
		if (base.enabled && base.gameObject.activeInHierarchy)
		{
			_E016.enabled = true;
			_E016._E000();
			_E00C.enabled = true;
			_E00C._E001();
		}
	}

	private void OnDisable()
	{
		foreach (_E87A item in _E00D)
		{
			item.ActiveEffects.Clear();
		}
	}

	private void OnDestroy()
	{
		if (!(_player == null))
		{
			_player.HealthController._E01C -= _E004;
			_player.HealthController._E01D -= _E005;
			_player.HealthController._E014 -= _E002;
			_player.HealthController._E019 -= _E003;
		}
	}

	private void _E004(_E474 _E000)
	{
		foreach (_E87A item in _E00D)
		{
			item._E2DA(_E000);
		}
	}

	private void _E005(_E474 _E000)
	{
		foreach (_E87A item in _E00D)
		{
			item._E2DB(_E000);
		}
	}

	private void Update()
	{
		for (int i = 0; i < _E00D.Count; i++)
		{
			_E00D[i]._E2DC();
		}
	}

	[CompilerGenerated]
	private static bool _E006(EBodyPart _E000)
	{
		return _E000 != EBodyPart.Common;
	}

	[CompilerGenerated]
	private IEnumerable<_E476> _E007(EBodyPart _E000)
	{
		return _player.HealthController._E1B4(_E000);
	}
}
