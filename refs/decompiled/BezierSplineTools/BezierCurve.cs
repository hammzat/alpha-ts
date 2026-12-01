using UnityEngine;

namespace BezierSplineTools;

public class BezierCurve : MonoBehaviour
{
	public Vector3[] points;

	public Vector3 _E000(float _E000)
	{
		return base.transform.TransformPoint(_E59D._E002(points[0], points[1], points[2], points[3], _E000));
	}

	public Vector3 _E001(float _E000)
	{
		return base.transform.TransformPoint(_E59D._E003(points[0], points[1], points[2], points[3], _E000)) - base.transform.position;
	}

	public Vector3 _E002(float _E000)
	{
		return _E001(_E000).normalized;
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
	}
}
