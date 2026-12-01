using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class FracturePointsPlacer : MonoBehaviour
{
	[CompilerGenerated]
	private static Comparison<Vector3> m__E000;

	public static void _E000(Transform _E000, Vector3 _E001, Vector3[] _E002)
	{
		Vector3 vector = _E000.InverseTransformPoint(_E001);
		float num = 0.5f;
		float num2 = 0.02f;
		_E002[0] = vector;
		ref Vector3 reference = ref _E002[1];
		reference = new Vector3(0f - num, 0f - num);
		ref Vector3 reference2 = ref _E002[2];
		reference2 = new Vector3(0f - num, num);
		ref Vector3 reference3 = ref _E002[3];
		reference3 = new Vector3(num, 0f - num);
		ref Vector3 reference4 = ref _E002[4];
		reference4 = new Vector3(num, num);
		for (int i = 5; i < _E002.Length; i++)
		{
			Vector3 vector2 = UnityEngine.Random.insideUnitCircle;
			vector2 *= num2;
			vector2.x += UnityEngine.Random.value * num2 * 0.001f;
			vector2.y += UnityEngine.Random.value * num2 * 0.001f;
			vector2 += vector;
			if (Mathf.Abs(vector2.x) > num)
			{
				vector2.x %= num;
			}
			if (Mathf.Abs(vector2.y) > num)
			{
				vector2.y %= num;
			}
			if (Mathf.Abs(vector2.z) > num)
			{
				vector2.z %= num;
			}
			if (i % UnityEngine.Random.Range(3, 5) == 0)
			{
				num2 *= 2f;
			}
			_E002[i] = vector2;
		}
		Array.Sort(_E002, (Vector3 vector3, Vector3 vector4) => vector3.y.CompareTo(vector4.y));
		for (int num3 = 0; num3 < _E002.Length; num3++)
		{
			ref Vector3 reference5 = ref _E002[num3];
			reference5 = _E000.TransformPoint(_E002[num3]);
		}
	}

	[CompilerGenerated]
	private static int _E001(Vector3 _E000, Vector3 _E001)
	{
		return _E000.y.CompareTo(_E001.y);
	}
}
