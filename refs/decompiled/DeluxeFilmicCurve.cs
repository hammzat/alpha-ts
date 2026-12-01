using System;
using UnityEngine;

[Serializable]
public class DeluxeFilmicCurve
{
	[SerializeField]
	public float m_BlackPoint;

	[SerializeField]
	public float m_WhitePoint = 1f;

	[SerializeField]
	public float m_CrossOverPoint = 0.3f;

	[SerializeField]
	public float m_ToeStrength = 0.98f;

	[SerializeField]
	public float m_ShoulderStrength;

	[SerializeField]
	public float m_Highlights = 0.5f;

	public float m_k;

	public Vector4 m_ToeCoef;

	public Vector4 m_ShoulderCoef;

	public float _E000()
	{
		float highlights = m_Highlights;
		float num = 2f + (1f - highlights) * 20f;
		return num * Mathf.Exp(-2f);
	}

	public float _E001(float _E000, float _E001, float _E002, float _E003, float _E004)
	{
		float num = (1f - _E000) * (_E001 - _E002);
		float num2 = (1f - _E003) * (_E004 - _E001) + (1f - _E000) * (_E001 - _E002);
		return num / num2;
	}

	public float _E002(float _E000, float _E001, float _E002, float _E003, float _E004, float _E005, float _E006)
	{
		float num = m_ToeCoef.x * _E000;
		float num2 = m_ToeCoef.y * _E000;
		return (num + m_ToeCoef.z) / (num2 + m_ToeCoef.w);
	}

	public float _E003(float _E000, float _E001, float _E002, float _E003, float _E004, float _E005, float _E006)
	{
		float num = m_ShoulderCoef.x * _E000;
		float num2 = m_ShoulderCoef.y * _E000;
		return (num + m_ShoulderCoef.z) / (num2 + m_ShoulderCoef.w) + _E006;
	}

	public float _E004(float _E000, float _E001, float _E002, float _E003, float _E004, float _E005, float _E006)
	{
		if (_E000 <= m_CrossOverPoint)
		{
			return this._E002(_E000, _E001, _E002, _E003, _E004, _E005, _E006);
		}
		return this._E003(_E000, _E001, _E002, _E003, _E004, _E005, _E006);
	}

	public void _E005()
	{
		m_k = _E001(m_ToeStrength, m_CrossOverPoint, m_BlackPoint, m_ShoulderStrength, m_WhitePoint);
	}

	public void _E006(float _E000, float _E001, float _E002, float _E003, float _E004, float _E005)
	{
		float x = _E005 * (1f - _E000);
		float z = _E005 * (1f - _E000) * (0f - _E002);
		float y = 0f - _E000;
		float w = _E001 - (1f - _E000) * _E002;
		m_ToeCoef = new Vector4(x, y, z, w);
		float x2 = 1f - _E005;
		float z2 = (1f - _E005) * (0f - _E001);
		float w2 = (1f - _E003) * _E004 - _E001;
		m_ShoulderCoef = new Vector4(x2, _E003, z2, w2);
	}

	public void _E007()
	{
		_E005();
		_E006(m_ToeStrength, m_CrossOverPoint, m_BlackPoint, m_ShoulderStrength, m_WhitePoint, m_k);
	}
}
