using System;
using System.Collections.Generic;
using UnityEngine;

namespace BezierSplineTools;

public class BezierSpline : MonoBehaviour
{
	[SerializeField]
	private Vector3[] points;

	[SerializeField]
	private BezierControlPointMode[] modes;

	[SerializeField]
	private bool loop;

	private List<float> m__E000 = new List<float>();

	private float m__E001;

	public bool Loop
	{
		get
		{
			return loop;
		}
		set
		{
			loop = value;
			if (value)
			{
				modes[modes.Length - 1] = modes[0];
				_E001(0, points[0]);
			}
		}
	}

	public int ControlPointCount => points.Length;

	public int CurveCount => (points.Length - 1) / 3;

	public Vector3 _E000(int _E000)
	{
		return points[_E000];
	}

	public void _E001(int _E000, Vector3 _E001)
	{
		if (_E000 % 3 == 0)
		{
			Vector3 vector = _E001 - points[_E000];
			if (loop)
			{
				if (_E000 == 0)
				{
					points[1] += vector;
					points[points.Length - 2] += vector;
					points[points.Length - 1] = _E001;
				}
				else if (_E000 == points.Length - 1)
				{
					points[0] = _E001;
					points[1] += vector;
					points[_E000 - 1] += vector;
				}
				else
				{
					points[_E000 - 1] += vector;
					points[_E000 + 1] += vector;
				}
			}
			else
			{
				if (_E000 > 0)
				{
					points[_E000 - 1] += vector;
				}
				if (_E000 + 1 < points.Length)
				{
					points[_E000 + 1] += vector;
				}
			}
		}
		points[_E000] = _E001;
		_E004(_E000);
	}

	public BezierControlPointMode _E002(int _E000)
	{
		return modes[(_E000 + 1) / 3];
	}

	public void _E003(int _E000, BezierControlPointMode _E001)
	{
		int num = (_E000 + 1) / 3;
		modes[num] = _E001;
		if (loop)
		{
			if (num == 0)
			{
				modes[modes.Length - 1] = _E001;
			}
			else if (num == modes.Length - 1)
			{
				modes[0] = _E001;
			}
		}
		_E004(_E000);
	}

	private void _E004(int _E000)
	{
		int num = (_E000 + 1) / 3;
		BezierControlPointMode bezierControlPointMode = modes[num];
		if (bezierControlPointMode == BezierControlPointMode.Free || (!loop && (num == 0 || num == modes.Length - 1)))
		{
			return;
		}
		int num2 = num * 3;
		int num3;
		int num4;
		if (_E000 <= num2)
		{
			num3 = num2 - 1;
			if (num3 < 0)
			{
				num3 = points.Length - 2;
			}
			num4 = num2 + 1;
			if (num4 >= points.Length)
			{
				num4 = 1;
			}
		}
		else
		{
			num3 = num2 + 1;
			if (num3 >= points.Length)
			{
				num3 = 1;
			}
			num4 = num2 - 1;
			if (num4 < 0)
			{
				num4 = points.Length - 2;
			}
		}
		Vector3 vector = points[num2];
		Vector3 vector2 = vector - points[num3];
		if (bezierControlPointMode == BezierControlPointMode.Aligned)
		{
			vector2 = vector2.normalized * Vector3.Distance(vector, points[num4]);
		}
		ref Vector3 reference = ref points[num4];
		reference = vector + vector2;
	}

	public Vector3 _E005(float _E000)
	{
		int num;
		if (_E000 >= 1f)
		{
			_E000 = 1f;
			num = points.Length - 4;
		}
		else
		{
			_E000 = Mathf.Clamp01(_E000) * (float)CurveCount;
			num = (int)_E000;
			_E000 -= (float)num;
			num *= 3;
		}
		return base.transform.TransformPoint(_E59D._E002(points[num], points[num + 1], points[num + 2], points[num + 3], _E000));
	}

	public Vector3 _E006(float _E000)
	{
		int num;
		if (_E000 >= 1f)
		{
			_E000 = 1f;
			num = points.Length - 4;
		}
		else
		{
			_E000 = Mathf.Clamp01(_E000) * (float)CurveCount;
			num = (int)_E000;
			_E000 -= (float)num;
			num *= 3;
		}
		return base.transform.TransformPoint(_E59D._E003(points[num], points[num + 1], points[num + 2], points[num + 3], _E000)) - base.transform.position;
	}

	public Vector3 _E007(float _E000)
	{
		return _E006(_E000).normalized;
	}

	public void _E008()
	{
		Vector3 vector = points[points.Length - 1];
		Array.Resize(ref points, points.Length + 3);
		vector.x++;
		points[points.Length - 3] = vector;
		vector.x++;
		points[points.Length - 2] = vector;
		vector.x++;
		points[points.Length - 1] = vector;
		Array.Resize(ref modes, modes.Length + 1);
		modes[modes.Length - 1] = modes[modes.Length - 2];
		_E004(points.Length - 4);
		if (loop)
		{
			ref Vector3 reference = ref points[points.Length - 1];
			reference = points[0];
			modes[modes.Length - 1] = modes[0];
			_E004(0);
		}
	}

	public void Reset()
	{
		points = new Vector3[4]
		{
			new Vector3(1f, 0f, 0f),
			new Vector3(2f, 0f, 0f),
			new Vector3(3f, 0f, 0f),
			new Vector3(4f, 0f, 0f)
		};
		modes = new BezierControlPointMode[2];
	}

	private float _E009(int _E000, float _E001, ref float _E002)
	{
		float num = 0f;
		float num2 = 0f;
		Vector3 a = _E00B(_E000, num2);
		do
		{
			num2 += _E002;
			if (num2 > 1f)
			{
				num2 = 1f;
			}
			Vector3 vector = _E00B(_E000, num2);
			float num3 = Vector3.Distance(a, vector);
			if (num3 > _E001)
			{
				num2 -= _E002;
				_E002 *= _E001 / num3;
			}
			else
			{
				num += num3;
				a = vector;
			}
		}
		while (num2 < 1f);
		return num;
	}

	public float _E00A(float _E000)
	{
		float num = 0f;
		float num2 = 0.1f;
		for (int i = 0; i < CurveCount; i++)
		{
			num += _E009(i, _E000, ref num2);
		}
		return num;
	}

	private Vector3 _E00B(int _E000, float _E001)
	{
		_E000 *= 3;
		return base.transform.TransformPoint(_E59D._E002(points[_E000], points[_E000 + 1], points[_E000 + 2], points[_E000 + 3], _E001));
	}

	public void _E00C(float _E000)
	{
		this.m__E001 = 0f;
		this.m__E000.Clear();
		float num = 0.1f;
		for (int i = 0; i < CurveCount; i++)
		{
			float num2 = _E009(i, _E000, ref num);
			this.m__E000.Add(num2);
			this.m__E001 += num2;
		}
	}

	public float _E00D()
	{
		return this.m__E001;
	}

	private void _E00E(float _E000, out int _E001, out float _E002)
	{
		_E000 = Mathf.Clamp01(_E000);
		float num = this.m__E001 * _E000;
		float num2 = 0f;
		_E002 = 0f;
		_E001 = CurveCount - 1;
		for (int i = 0; i < CurveCount; i++)
		{
			float num3 = this.m__E000[i];
			num2 += num3;
			if (num2 >= num)
			{
				_E001 = i;
				_E002 = ((!(num3 > 0f)) ? 0f : (1f - (num2 - num) / num3));
				break;
			}
		}
	}

	public Vector3 _E00F(float _E000)
	{
		_E00E(_E000, out var num, out var num2);
		num *= 3;
		return base.transform.TransformPoint(_E59D._E002(points[num], points[num + 1], points[num + 2], points[num + 3], num2));
	}

	public Vector3 _E010(float _E000)
	{
		_E00E(_E000, out var num, out var num2);
		num *= 3;
		return base.transform.TransformPoint(_E59D._E003(points[num], points[num + 1], points[num + 2], points[num + 3], num2)) - base.transform.position;
	}

	public Vector3 _E011(float _E000)
	{
		return _E010(_E000).normalized;
	}
}
