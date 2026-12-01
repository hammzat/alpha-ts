using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class MuzzleManager : MonoBehaviour, _E872, _E874
{
	[CompilerGenerated]
	private sealed class _E873
	{
		internal GameObject[] _E000;

		internal bool _E000(MuzzleEffect _E000)
		{
			return !this._E000.Contains(_E000.gameObject);
		}
	}

	private const string m__E000 = "Muzzle Light";

	public Material JetMaterial;

	public int AtlasXCount;

	public int AtlasYCount;

	public AnimationCurve MoveCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);

	public AnimationCurve JetLightCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);

	public float ShotLength = 0.1f;

	public bool TestPlay;

	public bool TestShoot;

	public bool TestHold;

	public float TestDebugPosition;

	public float TestDelay;

	public MuzzleLight Light;

	public SimpleSparksRenderer SparkParticleSystem;

	public ParticleSystem FumeParticleSystem;

	public ParticleSystem HeatParticleSystem;

	private MuzzleJet[] m__E001;

	private MuzzleSparks[] m__E002;

	private MuzzleFume[] m__E003;

	private MuzzleFume[] m__E004;

	private MuzzleSmoke[] m__E005;

	private HeatEmitter[] m__E006;

	private Vector2 m__E007;

	private float m__E008;

	public Transform Hierarchy;

	private float _E009;

	private GameObject[] _E00A;

	[CompilerGenerated]
	private static Func<MuzzleFume, GameObject> _E00B;

	[CompilerGenerated]
	private static Func<MuzzleEffect, GameObject> _E00C;

	[CompilerGenerated]
	private static Func<MuzzleJet, float> _E00D;

	void _E874._E2D8(Vector3 _E000, Vector3 _E001, float _E002, float _E003, float _E004, float _E005, byte _E006, byte _E007, byte _E008, byte _E009)
	{
		SparkParticleSystem._E001(_E000, _E001, _E002, _E003, _E004, _E005, _E006, _E007, _E008, _E009);
	}

	void _E872._E2D8(Vector3 _E000, Vector3 _E001, float _E002, float _E003, Color32 _E004)
	{
		FumeParticleSystem.Emit(new ParticleSystem.EmitParams
		{
			position = _E000,
			startLifetime = _E003,
			velocity = _E001,
			randomSeed = _E5B0._E005(),
			startColor = _E004,
			startSize = _E002,
			rotation = _E5B0._E009()
		}, 1);
	}

	private void Awake()
	{
	}

	public void Update()
	{
		float num = 1f - (this.m__E008 - Time.time) / ShotLength;
		_E000(num);
	}

	public void _E000(float _E000)
	{
		JetMaterial.SetVector(_E914._E000(91717), new Vector4(1f - JetLightCurve.Evaluate(_E000), MoveCurve.Evaluate(_E000), 0f, 0f));
		if (Light != null && this.m__E001 != null && this.m__E001.Length > 0 && _E009 > 0f)
		{
			Light._E000(Light.LightIntensityCurve.Evaluate(_E000));
		}
	}

	public void _E001()
	{
		if (this.m__E004 != null)
		{
			for (int i = 0; i < this.m__E004.Length; i++)
			{
				this.m__E004[i]._E000(this);
			}
		}
	}

	public void _E002()
	{
		this.m__E008 = Time.time + ShotLength;
		MuzzleJet._E000(JetMaterial, this.m__E007);
		if (this.m__E002 != null)
		{
			for (int i = 0; i < this.m__E002.Length; i++)
			{
				this.m__E002[i]._E001(this);
			}
		}
		if (this.m__E003 != null)
		{
			for (int j = 0; j < this.m__E003.Length; j++)
			{
				this.m__E003[j]._E000(this);
			}
		}
		if (this.m__E005 != null)
		{
			for (int k = 0; k < this.m__E005.Length; k++)
			{
				this.m__E005[k]._E002();
			}
		}
		if (_E009 > 0f)
		{
			Light._E001();
		}
		if (this.m__E006 != null)
		{
			for (int l = 0; l < this.m__E006.Length; l++)
			{
				this.m__E006[l]._E001();
			}
		}
	}

	public void _E003()
	{
		Transform transform = Hierarchy._E013(_E914._E000(91699));
		this.m__E004 = ((!transform) ? new MuzzleFume[0] : transform.GetComponentsInChildren<MuzzleFume>(includeInactive: false));
		GameObject[] source = this.m__E004.Select((MuzzleFume _E000) => _E000.gameObject).ToArray();
		_E00A = (from _E000 in Hierarchy.GetComponentsInChildren<MuzzleEffect>(includeInactive: true)
			where !source.Contains(_E000.gameObject)
			select _E000.gameObject).Distinct().ToArray();
		List<GameObject> list = new List<GameObject>();
		int num = 0;
		GameObject gameObject = null;
		for (int num2 = 0; num2 < _E00A.Length; num2++)
		{
			if (_E00A[num2].name == _E914._E000(55233))
			{
				gameObject = _E00A[num2];
				continue;
			}
			int num3 = _E5BB._E004(_E00A[num2].transform, Hierarchy);
			if (num < num3)
			{
				list.Clear();
				list.Add(_E00A[num2]);
				num = num3;
			}
			else if (num == num3)
			{
				list.Add(_E00A[num2]);
			}
		}
		if (gameObject != null)
		{
			list.Add(gameObject);
		}
		_E00A = list.ToArray();
		this.m__E003 = _E004<MuzzleFume>();
		this.m__E005 = _E004<MuzzleSmoke>();
		this.m__E002 = _E004<MuzzleSparks>();
		this.m__E003 = _E004<MuzzleFume>();
		this.m__E001 = _E004<MuzzleJet>();
		_E009 = this.m__E001.Sum((MuzzleJet _E000) => _E000.Chance);
		this.m__E007 = new Vector2(1f / (float)AtlasXCount, 1f / (float)AtlasYCount);
		MuzzleJet._E003(this.m__E001, Hierarchy._E013(_E914._E000(55214)) ?? Hierarchy, JetMaterial, this.m__E007);
		MuzzleJet._E000(JetMaterial, this.m__E007);
		if (HeatParticleSystem != null)
		{
			this.m__E006 = _E004<HeatEmitter>();
			for (int num4 = 0; num4 < this.m__E006.Length; num4++)
			{
				this.m__E006[num4].HeatParticleSystem = HeatParticleSystem;
			}
		}
	}

	private _E000[] _E004<_E000>() where _E000 : MonoBehaviour
	{
		List<_E000> list = new List<_E000>();
		for (int i = 0; i < _E00A.Length; i++)
		{
			_E000[] components = _E00A[i].GetComponents<_E000>();
			if (components.Length > 0)
			{
				list.AddRange(components);
			}
		}
		return list.ToArray();
	}

	internal void _E005()
	{
		Light = Hierarchy.GetComponentInChildren<MuzzleLight>();
		if (!(Light != null))
		{
			Light = new GameObject(_E914._E000(91710), typeof(MuzzleLight)).GetComponent<MuzzleLight>();
			Transform transform = _E5BB._E011(Hierarchy, _E914._E000(13871));
			Transform transform2 = ((!(transform == null)) ? transform.transform : Hierarchy);
			Light.transform.parent = transform2.parent;
			Light.transform.position = transform2.position;
			Light.transform.localPosition = new Vector3(Light.transform.localPosition.x - 0.05f, Light.transform.localPosition.y, Light.transform.localPosition.z);
		}
	}

	[CompilerGenerated]
	private static GameObject _E006(MuzzleFume _E000)
	{
		return _E000.gameObject;
	}

	[CompilerGenerated]
	private static GameObject _E007(MuzzleEffect _E000)
	{
		return _E000.gameObject;
	}

	[CompilerGenerated]
	private static float _E008(MuzzleJet _E000)
	{
		return _E000.Chance;
	}
}
