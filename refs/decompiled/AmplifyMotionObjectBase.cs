using System;
using System.Collections.Generic;
using AmplifyMotion;
using UnityEngine;
using UnityEngine.Rendering;

[AddComponentMenu("")]
public class AmplifyMotionObjectBase : MonoBehaviour
{
	public enum MinMaxCurveState
	{
		Scalar,
		Curve,
		TwoCurves,
		TwoScalars
	}

	internal static bool _E000;

	[SerializeField]
	private bool m_applyToChildren = AmplifyMotionObjectBase._E000;

	private ObjectType m__E001;

	private Dictionary<Camera, MotionState> m__E002 = new Dictionary<Camera, MotionState>();

	private bool m__E003;

	private int m__E004;

	private Vector3 m__E005 = Vector3.zero;

	private int m__E006 = -1;

	internal bool _E000 => this.m__E003;

	internal int _E001 => this.m__E004;

	public ObjectType Type => this.m__E001;

	static AmplifyMotionObjectBase()
	{
		AmplifyMotionObjectBase._E000 = true;
	}

	internal void _E000(AmplifyMotionCamera _E000)
	{
		Camera component = _E000.GetComponent<Camera>();
		if ((component.cullingMask & (1 << base.gameObject.layer)) != 0 && !this.m__E002.ContainsKey(component))
		{
			MotionState motionState = null;
			motionState = this.m__E001 switch
			{
				ObjectType.Solid => new _E00D(_E000, this), 
				ObjectType.Skinned => new _E00C(_E000, this), 
				ObjectType.Cloth => new _E009(_E000, this), 
				ObjectType.Particle => new _E00A(_E000, this), 
				_ => throw new Exception(_E914._E000(20106)), 
			};
			_E000._E000(this);
			this.m__E002.Add(component, motionState);
		}
	}

	internal void _E001(AmplifyMotionCamera _E000)
	{
		Camera component = _E000.GetComponent<Camera>();
		if (this.m__E002.TryGetValue(component, out var value))
		{
			_E000._E001(this);
			if (this.m__E002.TryGetValue(component, out value))
			{
				value._E011();
			}
			this.m__E002.Remove(component);
		}
	}

	private bool _E002()
	{
		Renderer component = GetComponent<Renderer>();
		if (AmplifyMotionEffectBase._E01A(base.gameObject, _E001: false))
		{
			ParticleSystem component2 = GetComponent<ParticleSystem>();
			if (component2 != null)
			{
				this.m__E001 = ObjectType.Particle;
				AmplifyMotionEffectBase._E017(this);
			}
			else if (component != null)
			{
				if (component.GetType() == typeof(MeshRenderer))
				{
					this.m__E001 = ObjectType.Solid;
				}
				else if (component.GetType() == typeof(SkinnedMeshRenderer))
				{
					if (GetComponent<Cloth>() != null)
					{
						this.m__E001 = ObjectType.Cloth;
					}
					else
					{
						this.m__E001 = ObjectType.Skinned;
					}
				}
				AmplifyMotionEffectBase._E017(this);
			}
		}
		return component != null;
	}

	private void OnEnable()
	{
		bool flag = _E002();
		if (flag)
		{
			if (this.m__E001 == ObjectType.Cloth)
			{
				this.m__E003 = false;
			}
			else if (this.m__E001 == ObjectType.Solid)
			{
				Rigidbody component = GetComponent<Rigidbody>();
				if (component != null && component.interpolation == RigidbodyInterpolation.None && !component.isKinematic)
				{
					this.m__E003 = true;
				}
			}
		}
		if (m_applyToChildren)
		{
			foreach (Transform item in base.gameObject.transform)
			{
				AmplifyMotionEffectBase._E020(item.gameObject);
			}
		}
		if (!flag)
		{
			base.enabled = false;
		}
	}

	private void OnDisable()
	{
		AmplifyMotionEffectBase._E018(this);
	}

	private void _E003()
	{
		Dictionary<Camera, MotionState>.Enumerator enumerator = this.m__E002.GetEnumerator();
		while (enumerator.MoveNext())
		{
			MotionState value = enumerator.Current.Value;
			if (value.Owner.Initialized && !value.Error && !value.Initialized)
			{
				value._E010();
			}
		}
	}

	private void Start()
	{
		if (AmplifyMotionEffectBase.Instance != null)
		{
			_E003();
		}
		this.m__E005 = base.transform.position;
	}

	private void Update()
	{
		if (AmplifyMotionEffectBase.Instance != null)
		{
			_E003();
		}
	}

	private static void _E004(Transform _E000, AmplifyMotionObjectBase _E001, int _E002)
	{
		if (_E001 != null)
		{
			_E001.m__E006 = _E002;
		}
		foreach (Transform item in _E000)
		{
			_E004(item, item.GetComponent<AmplifyMotionObjectBase>(), _E002);
		}
	}

	public void _E005()
	{
		_E004(base.transform, this, Time.frameCount);
	}

	public void _E006(int _E000)
	{
		_E004(base.transform, this, _E000);
	}

	private void _E007(AmplifyMotionEffectBase _E000)
	{
		if (Vector3.SqrMagnitude(base.transform.position - this.m__E005) > _E000.MinResetDeltaDistSqr)
		{
			_E004(base.transform, this, Time.frameCount + _E000.ResetFrameDelay);
		}
	}

	internal void _E008(AmplifyMotionEffectBase _E000, Camera _E001, CommandBuffer _E002, bool _E003)
	{
		if (this.m__E002.TryGetValue(_E001, out var value) && !value.Error)
		{
			_E007(_E000);
			bool flag = this.m__E006 > 0 && Time.frameCount >= this.m__E006;
			value._E013(_E002, _E003 || flag);
		}
		this.m__E005 = base.transform.position;
	}

	internal void _E009(Camera _E000, CommandBuffer _E001, float _E002, Quality _E003)
	{
		if (this.m__E002.TryGetValue(_E000, out var value) && !value.Error)
		{
			value._E014(_E000, _E001, _E002, _E003);
			if (this.m__E006 > 0 && Time.frameCount >= this.m__E006)
			{
				this.m__E006 = -1;
			}
		}
	}
}
