using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

namespace AmplifyMotion;

[Serializable]
internal abstract class MotionState
{
	protected struct _E002
	{
		public Material material;

		public MaterialPropertyBlock propertyBlock;

		public bool coverage;

		public bool cutoff;
	}

	protected struct _E003
	{
		public float m00;

		public float m01;

		public float m02;

		public float m03;

		public float m10;

		public float m11;

		public float m12;

		public float m13;

		public float m20;

		public float m21;

		public float m22;

		public float m23;

		public Vector4 _E000(int _E000)
		{
			return _E000 switch
			{
				0 => new Vector4(m00, m01, m02, m03), 
				1 => new Vector4(m10, m11, m12, m13), 
				2 => new Vector4(m20, m21, m22, m23), 
				_ => new Vector4(0f, 0f, 0f, 1f), 
			};
		}

		public static implicit operator _E003(Matrix4x4 from)
		{
			return new _E003
			{
				m00 = from.m00,
				m01 = from.m01,
				m02 = from.m02,
				m03 = from.m03,
				m10 = from.m10,
				m11 = from.m11,
				m12 = from.m12,
				m13 = from.m13,
				m20 = from.m20,
				m21 = from.m21,
				m22 = from.m22,
				m23 = from.m23
			};
		}

		public static implicit operator Matrix4x4(_E003 from)
		{
			Matrix4x4 result = default(Matrix4x4);
			result.m00 = from.m00;
			result.m01 = from.m01;
			result.m02 = from.m02;
			result.m03 = from.m03;
			result.m10 = from.m10;
			result.m11 = from.m11;
			result.m12 = from.m12;
			result.m13 = from.m13;
			result.m20 = from.m20;
			result.m21 = from.m21;
			result.m22 = from.m22;
			result.m23 = from.m23;
			result.m30 = (result.m31 = (result.m32 = 0f));
			result.m33 = 1f;
			return result;
		}

		public static _E003 operator *(_E003 a, _E003 b)
		{
			return new _E003
			{
				m00 = a.m00 * b.m00 + a.m01 * b.m10 + a.m02 * b.m20,
				m01 = a.m00 * b.m01 + a.m01 * b.m11 + a.m02 * b.m21,
				m02 = a.m00 * b.m02 + a.m01 * b.m12 + a.m02 * b.m22,
				m03 = a.m00 * b.m03 + a.m01 * b.m13 + a.m02 * b.m23 + a.m03,
				m10 = a.m10 * b.m00 + a.m11 * b.m10 + a.m12 * b.m20,
				m11 = a.m10 * b.m01 + a.m11 * b.m11 + a.m12 * b.m21,
				m12 = a.m10 * b.m02 + a.m11 * b.m12 + a.m12 * b.m22,
				m13 = a.m10 * b.m03 + a.m11 * b.m13 + a.m12 * b.m23 + a.m13,
				m20 = a.m20 * b.m00 + a.m21 * b.m10 + a.m22 * b.m20,
				m21 = a.m20 * b.m01 + a.m21 * b.m11 + a.m22 * b.m21,
				m22 = a.m20 * b.m02 + a.m21 * b.m12 + a.m22 * b.m22,
				m23 = a.m20 * b.m03 + a.m21 * b.m13 + a.m22 * b.m23 + a.m23
			};
		}
	}

	public const int AsyncUpdateTimeout = 100;

	protected bool m_error;

	protected bool m_initialized;

	protected Transform m_transform;

	protected AmplifyMotionCamera m_owner;

	protected AmplifyMotionObjectBase m_obj;

	private static HashSet<Material> m_materialWarnings = new HashSet<Material>();

	public AmplifyMotionCamera Owner => m_owner;

	public bool Initialized => m_initialized;

	public bool Error => m_error;

	public MotionState(AmplifyMotionCamera _E000, AmplifyMotionObjectBase _E001)
	{
		m_error = false;
		m_initialized = false;
		m_owner = _E000;
		m_obj = _E001;
		m_transform = _E001.transform;
	}

	internal virtual void _E010()
	{
		m_initialized = true;
	}

	internal virtual void _E011()
	{
	}

	internal virtual void _E012()
	{
	}

	internal abstract void _E013(CommandBuffer _E000, bool _E001);

	internal virtual void _E014(Camera _E000, CommandBuffer _E001, float _E002, Quality _E003)
	{
	}

	internal virtual void _E00A()
	{
	}

	protected _E002[] _E000(Material[] _E000)
	{
		_E002[] array = new _E002[_E000.Length];
		for (int i = 0; i < _E000.Length; i++)
		{
			array[i].material = _E000[i];
			bool flag = _E000[i].GetTag(_E914._E000(18767), searchFallbacks: false) == _E914._E000(18749) || _E000[i].IsKeywordEnabled(_E914._E000(20210));
			array[i].propertyBlock = new MaterialPropertyBlock();
			array[i].coverage = _E000[i].HasProperty(_E914._E000(20220)) && flag;
			array[i].cutoff = _E000[i].HasProperty(_E914._E000(20203));
			if (flag && !array[i].coverage && !m_materialWarnings.Contains(array[i].material))
			{
				Debug.LogWarning(_E914._E000(20179) + array[i].material.name + _E914._E000(20158) + array[i].material.shader.name + _E914._E000(20130));
				m_materialWarnings.Add(array[i].material);
			}
		}
		return array;
	}

	protected static bool _E001(_E003 _E000, _E003 _E001)
	{
		if (Vector4.SqrMagnitude(new Vector4(_E000.m00 - _E001.m00, _E000.m01 - _E001.m01, _E000.m02 - _E001.m02, _E000.m03 - _E001.m03)) > 0f)
		{
			return true;
		}
		if (Vector4.SqrMagnitude(new Vector4(_E000.m10 - _E001.m10, _E000.m11 - _E001.m11, _E000.m12 - _E001.m12, _E000.m13 - _E001.m13)) > 0f)
		{
			return true;
		}
		if (Vector4.SqrMagnitude(new Vector4(_E000.m20 - _E001.m20, _E000.m21 - _E001.m21, _E000.m22 - _E001.m22, _E000.m23 - _E001.m23)) > 0f)
		{
			return true;
		}
		return false;
	}

	protected static void _E002(ref Vector3 _E000, ref _E003 _E001, Vector4 _E002)
	{
		_E000.x = _E001.m00 * _E002.x + _E001.m01 * _E002.y + _E001.m02 * _E002.z + _E001.m03;
		_E000.y = _E001.m10 * _E002.x + _E001.m11 * _E002.y + _E001.m12 * _E002.z + _E001.m13;
		_E000.z = _E001.m20 * _E002.x + _E001.m21 * _E002.y + _E001.m22 * _E002.z + _E001.m23;
	}

	protected static void _E003(ref Vector3 _E000, ref _E003 _E001, Vector4 _E002)
	{
		_E000.x = _E001.m00 * _E002.x + _E001.m01 * _E002.y + _E001.m02 * _E002.z + _E001.m03 * _E002.w;
		_E000.y = _E001.m10 * _E002.x + _E001.m11 * _E002.y + _E001.m12 * _E002.z + _E001.m13 * _E002.w;
		_E000.z = _E001.m20 * _E002.x + _E001.m21 * _E002.y + _E001.m22 * _E002.z + _E001.m23 * _E002.w;
	}

	protected static void _E004(ref Vector3 _E000, ref _E003 _E001, Vector4 _E002)
	{
		_E000.x += _E001.m00 * _E002.x + _E001.m01 * _E002.y + _E001.m02 * _E002.z + _E001.m03 * _E002.w;
		_E000.y += _E001.m10 * _E002.x + _E001.m11 * _E002.y + _E001.m12 * _E002.z + _E001.m13 * _E002.w;
		_E000.z += _E001.m20 * _E002.x + _E001.m21 * _E002.y + _E001.m22 * _E002.z + _E001.m23 * _E002.w;
	}
}
