using System.Collections.Generic;
using UnityEngine;

public class ConvexHull : MonoBehaviour
{
	private static List<_E894> m__E000;

	private static List<_E894> m__E001;

	private static List<_E894> _E002;

	public static int[] _E000(Vector3[] _E000)
	{
		if (_E000.Length < 3)
		{
			return null;
		}
		_E894.Points = _E000;
		_E894 obj = new _E894(0, 1, 2);
		Vector3 vector = _E001(_E000, 3, obj);
		if (obj._E001(vector))
		{
			obj._E002();
		}
		_E894 obj2 = new _E894(3, obj.I0, obj.I1);
		if (obj2._E001(vector))
		{
			obj2._E002();
		}
		_E894 obj3 = new _E894(3, obj.I1, obj.I2);
		if (obj3._E001(vector))
		{
			obj3._E002();
		}
		_E894 obj4 = new _E894(3, obj.I2, obj.I0);
		if (obj4._E001(vector))
		{
			obj4._E002();
		}
		List<_E894> list = new List<_E894>();
		list.Add(obj);
		list.Add(obj2);
		list.Add(obj3);
		list.Add(obj4);
		ConvexHull.m__E000 = list;
		ConvexHull.m__E001 = new List<_E894>(_E000.Length);
		_E002 = new List<_E894>(_E000.Length);
		for (int i = 4; i < _E000.Length; i++)
		{
			Vector3 vector2 = _E000[i];
			ConvexHull.m__E001.Clear();
			for (int j = 0; j < ConvexHull.m__E000.Count; j++)
			{
				if (ConvexHull.m__E000[j]._E001(vector2))
				{
					ConvexHull.m__E001.Add(ConvexHull.m__E000[j]);
				}
			}
			if (ConvexHull.m__E001.Count == 0)
			{
				continue;
			}
			for (int k = 0; k < ConvexHull.m__E001.Count; k++)
			{
				ConvexHull.m__E000.Remove(ConvexHull.m__E001[k]);
			}
			if (ConvexHull.m__E001.Count == 1)
			{
				_E894 obj5 = ConvexHull.m__E001[0];
				ConvexHull.m__E000.Add(new _E894(i, obj5.I0, obj5.I1));
				ConvexHull.m__E000.Add(new _E894(i, obj5.I1, obj5.I2));
				ConvexHull.m__E000.Add(new _E894(i, obj5.I2, obj5.I0));
				continue;
			}
			if (ConvexHull.m__E001.Count > 2000)
			{
				Debug.LogWarning(_E914._E000(91388) + ConvexHull.m__E001.Count + _E914._E000(91353));
				return new int[0];
			}
			_E002.Clear();
			for (int l = 0; l < ConvexHull.m__E001.Count; l++)
			{
				_E002.Add(new _E894(i, ConvexHull.m__E001[l].I0, ConvexHull.m__E001[l].I1));
				_E002.Add(new _E894(i, ConvexHull.m__E001[l].I1, ConvexHull.m__E001[l].I2));
				_E002.Add(new _E894(i, ConvexHull.m__E001[l].I2, ConvexHull.m__E001[l].I0));
			}
			if (_E002.Count > 8000)
			{
				Debug.LogWarning(_E914._E000(91314) + _E002.Count + _E914._E000(91353));
				return new int[0];
			}
			for (int m = 0; m < _E002.Count; m++)
			{
				_E894 obj6 = _E002[m];
				for (int n = 0; n < _E002.Count; n++)
				{
					if (obj6 != _E002[n] && obj6._E001(_E002[n].Centroid))
					{
						obj6 = null;
						break;
					}
				}
				if (obj6 != null)
				{
					ConvexHull.m__E000.Add(obj6);
				}
			}
		}
		int[] array = new int[ConvexHull.m__E000.Count * 3];
		int num = 0;
		for (int num2 = 0; num2 < ConvexHull.m__E000.Count; num2++)
		{
			int[] array2 = array;
			int num3 = num;
			int num4 = 1;
			int num5 = num3 + num4;
			int i2 = ConvexHull.m__E000[num2].I0;
			array2[num3] = i2;
			int[] array3 = array;
			int num6 = num5;
			int num7 = 1;
			int num8 = num6 + num7;
			int i3 = ConvexHull.m__E000[num2].I1;
			array3[num6] = i3;
			int[] array4 = array;
			int num9 = num8;
			int num10 = 1;
			num = num9 + num10;
			int i4 = ConvexHull.m__E000[num2].I2;
			array4[num9] = i4;
		}
		return array;
	}

	private static Vector3 _E001(Vector3[] _E000, int _E001, _E894 _E002)
	{
		return (_E000[_E001] + _E000[_E002.I0] + _E000[_E002.I1] + _E000[_E002.I2]) / 4f;
	}
}
