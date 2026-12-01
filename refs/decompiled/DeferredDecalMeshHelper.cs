using System;
using DeferredDecals;
using UnityEngine;

public class DeferredDecalMeshHelper : MonoBehaviour
{
	public const int VertsInCube = 24;

	public const int TrigsInCube = 36;

	public const int CubeSides = 6;

	public static void _E000(int[] _E000)
	{
		int num = _E000.Length / 36;
		if (_E000.Length % 36 != 0)
		{
			throw new Exception(_E914._E000(94144) + _E000.Length + _E914._E000(94133) + 36 + _E914._E000(58909));
		}
		for (int i = 0; i < num; i++)
		{
			int num2 = i * 24;
			for (int j = 0; j < 6; j++)
			{
				int num3 = i * 6 * 6 + j * 6;
				int num4 = 4 * j + num2;
				_E000[num3] = num4 + 3;
				_E000[num3 + 1] = num4;
				_E000[num3 + 2] = num4 + 1;
				_E000[num3 + 3] = num4 + 3;
				_E000[num3 + 4] = num4 + 1;
				_E000[num3 + 5] = num4 + 2;
			}
		}
	}

	public static Vector4[] _E001(Vector4[] _E000, DeferredDecalRenderer.SingleDecal _E001)
	{
		int num = UnityEngine.Random.Range(0, _E001.TileSheetColumns);
		int num2 = UnityEngine.Random.Range(0, _E001.TileSheetRows);
		Vector4 vector = new Vector4((float)num2 * _E001.TileUSize, (float)num * _E001.TileVSize, (float)num2 * _E001.TileUSize + _E001.TileUSize, (float)num * _E001.TileVSize + _E001.TileVSize);
		return _E000._E00A(vector);
	}

	public static Vector3[] _E002(Vector3[] _E000, Vector3 _E001, Vector3 _E002, Vector3 _E003, Vector3 _E004, Vector3 _E005)
	{
		Vector3 vector = _E001 - _E003 * _E002.x - _E004 * _E002.y + _E005 * _E002.z;
		Vector3 vector2 = _E001 + _E003 * _E002.x - _E004 * _E002.y + _E005 * _E002.z;
		Vector3 vector3 = _E001 + _E003 * _E002.x - _E004 * _E002.y - _E005 * _E002.z;
		Vector3 vector4 = _E001 - _E003 * _E002.x - _E004 * _E002.y - _E005 * _E002.z;
		Vector3 vector5 = _E001 - _E003 * _E002.x + _E004 * _E002.y + _E005 * _E002.z;
		Vector3 vector6 = _E001 + _E003 * _E002.x + _E004 * _E002.y + _E005 * _E002.z;
		Vector3 vector7 = _E001 + _E003 * _E002.x + _E004 * _E002.y - _E005 * _E002.z;
		Vector3 vector8 = _E001 - _E003 * _E002.x + _E004 * _E002.y - _E005 * _E002.z;
		_E000[0] = vector;
		_E000[1] = vector2;
		_E000[2] = vector3;
		_E000[3] = vector4;
		_E000[4] = vector8;
		_E000[5] = vector5;
		_E000[6] = vector;
		_E000[7] = vector4;
		_E000[8] = vector5;
		_E000[9] = vector6;
		_E000[10] = vector2;
		_E000[11] = vector;
		_E000[12] = vector7;
		_E000[13] = vector8;
		_E000[14] = vector4;
		_E000[15] = vector3;
		_E000[16] = vector6;
		_E000[17] = vector7;
		_E000[18] = vector3;
		_E000[19] = vector2;
		_E000[20] = vector8;
		_E000[21] = vector7;
		_E000[22] = vector6;
		_E000[23] = vector5;
		return _E000;
	}
}
