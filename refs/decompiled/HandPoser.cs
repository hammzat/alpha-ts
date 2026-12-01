using System;
using System.Linq;
using System.Runtime.CompilerServices;
using RootMotion.FinalIK;
using UnityEngine;

public class HandPoser : Poser
{
	private Transform[] m__E000;

	private Transform[] m__E001;

	private Transform[] m__E002;

	private float m__E003;

	private float m__E004;

	[CompilerGenerated]
	private static Func<Transform, Quaternion> m__E005;

	[CompilerGenerated]
	private static Func<Transform, Quaternion> m__E006;

	private Transform[] _E000
	{
		get
		{
			if (this.m__E000 == null)
			{
				this.m__E000 = GetComponentsInChildren<Transform>();
			}
			return this.m__E000;
		}
	}

	[ContextMenu("Save as  left")]
	private void _E000()
	{
		EFTHardSettings.Instance.LEFT_HAND_QTS = (from _E000 in GetComponentsInChildren<Transform>()
			select _E000.localRotation).ToArray();
	}

	[ContextMenu("Save as  right")]
	private void _E001()
	{
		EFTHardSettings.Instance.RIGHT_HAND_QTS = (from _E000 in GetComponentsInChildren<Transform>()
			select _E000.localRotation).ToArray();
	}

	public void _E002(Quaternion[] _E000, float _E001 = 2f)
	{
		for (int i = 0; i < this._E000.Length; i++)
		{
			Transform transform = this._E000[i];
			transform.localRotation = Quaternion.Lerp(transform.localRotation, _E000[i], _E001 * Time.deltaTime);
		}
	}

	private void OnDrawGizmosSelected()
	{
		Gizmos.color = Color.cyan;
		if (this.m__E001 != null)
		{
			for (int i = 0; i < this.m__E001.Length; i++)
			{
				Gizmos.DrawCube(this.m__E001[i].transform.position, new Vector3(0.01f, 0.01f, 0.01f));
			}
		}
		Gizmos.color = Color.red;
		if (this.m__E002 != null)
		{
			for (int j = 0; j < this.m__E002.Length; j++)
			{
				Gizmos.DrawCube(this.m__E002[j].transform.position, new Vector3(0.01f, 0.01f, 0.01f));
			}
		}
	}

	public static int _E003(Transform _E000, Transform _E001, int _E002 = 0)
	{
		if (_E000 == null || _E000 == _E001)
		{
			return _E002;
		}
		return _E003(_E000.parent, _E001, ++_E002);
	}

	public override void FixTransforms()
	{
		throw new NotImplementedException();
	}

	private void Start()
	{
		Transform[] array = this._E000;
	}

	public void _E004(Transform _E000)
	{
		this.m__E001 = _E000.GetComponentsInChildren<Transform>();
	}

	public void _E005()
	{
		this.m__E001 = null;
	}

	public void _E006(Transform _E000)
	{
		this.m__E002 = _E000.GetComponentsInChildren<Transform>();
	}

	public void _E007(Transform _E000)
	{
		this.m__E002 = null;
	}

	public void _E008(float _E000)
	{
		if (!(weight <= 0.001f))
		{
			if (this.m__E001 == null)
			{
				_E009();
				return;
			}
			this.m__E004 = Vector3.Distance(this._E000[0].transform.position, this.m__E001[0].transform.position);
			this.m__E003 = Mathf.InverseLerp(0.01f, 0.1f, this.m__E004);
			_E00A(this.m__E003);
		}
	}

	public void _E009()
	{
		if (this._E000 == null || this._E000.Length <= 0)
		{
			return;
		}
		for (int i = 1; i < this._E000.Length; i++)
		{
			if (this._E000[i] != base.transform)
			{
				Quaternion localRotation = Quaternion.Lerp(this._E000[i].localRotation, this.m__E002[i].localRotation, weight);
				this._E000[i].localRotation = localRotation;
			}
		}
	}

	public void _E00A(float _E000)
	{
		for (int i = 1; i < this._E000.Length; i++)
		{
			if (this._E000[i] != base.transform)
			{
				Quaternion b = Quaternion.Lerp(this.m__E001[i].localRotation, this.m__E002[i].localRotation, _E000);
				Quaternion localRotation = Quaternion.Lerp(this._E000[i].localRotation, b, weight);
				this._E000[i].localRotation = localRotation;
			}
		}
	}

	public override void AutoMapping()
	{
		throw new NotImplementedException();
	}

	public override void StoreDefaultState()
	{
		throw new NotImplementedException();
	}

	public void _E00B()
	{
		this.m__E001 = null;
	}

	[CompilerGenerated]
	private static Quaternion _E00C(Transform _E000)
	{
		return _E000.localRotation;
	}

	[CompilerGenerated]
	private static Quaternion _E00D(Transform _E000)
	{
		return _E000.localRotation;
	}
}
