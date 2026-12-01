using System;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class VoxelAmbientTest : MonoBehaviour
{
	private class _E86B
	{
		private int m__E000;

		private int m__E001;

		private int m__E002;

		private int m__E003;

		public _E86B(int _E000, int _E001, int _E002)
		{
			this.m__E000 = _E000;
			this.m__E001 = _E001;
			this.m__E002 = _E002;
			this.m__E003 = this.m__E000 * this.m__E001;
		}

		public bool[] _E000(Transform _E000)
		{
			bool[] array = new bool[this.m__E000 * this.m__E001 * this.m__E002];
			Vector3 b = new Vector3(1f / (float)this.m__E000, 1f / (float)this.m__E001, 1f / (float)this.m__E002);
			Vector3 lossyScale = _E000.lossyScale;
			Vector3 halfExtents = new Vector3(lossyScale.x / (float)this.m__E000, lossyScale.y / (float)this.m__E001, lossyScale.z / (float)this.m__E002) * 0.5f;
			Quaternion rotation = _E000.rotation;
			int i = 0;
			int num = 0;
			for (; i < this.m__E002; i++)
			{
				for (int j = 0; j < this.m__E001; j++)
				{
					int num2 = 0;
					while (num2 < this.m__E000)
					{
						Vector3 position = Vector3.Scale(new Vector3((float)num2 + 0.5f, (float)j + 0.5f, (float)i + 0.5f), b);
						Vector3 center = _E000.TransformPoint(position);
						array[num] = Physics.CheckBox(center, halfExtents, rotation);
						num2++;
						num++;
					}
				}
			}
			return array;
		}

		public LinkedList<int> _E001(bool[] _E000)
		{
			int num = this.m__E000 - 1;
			int num2 = this.m__E001 - 1;
			int num3 = this.m__E002 - 1;
			HashSet<int> hashSet = new HashSet<int>();
			for (int i = 0; i < this.m__E000; i++)
			{
				for (int j = 0; j < this.m__E002; j++)
				{
					for (int num4 = num2; num4 >= 0; num4--)
					{
						int num5 = _E006(i, num4, j);
						if (_E000[num5])
						{
							break;
						}
						hashSet.Add(num5);
					}
				}
			}
			for (int k = 0; k < this.m__E000; k++)
			{
				for (int l = 0; l < this.m__E001; l++)
				{
					int num6 = _E006(k, l, 0);
					int num7 = _E006(k, l, num3);
					if (!_E000[num6])
					{
						hashSet.Add(num6);
					}
					if (!_E000[num7])
					{
						hashSet.Add(num7);
					}
				}
			}
			for (int m = 0; m < this.m__E000; m++)
			{
				for (int n = 0; n < this.m__E002; n++)
				{
					int num8 = _E006(m, 0, n);
					int num9 = _E006(m, num2, n);
					if (!_E000[num8])
					{
						hashSet.Add(num8);
					}
					if (!_E000[num9])
					{
						hashSet.Add(num9);
					}
				}
			}
			for (int num10 = 0; num10 < this.m__E001; num10++)
			{
				for (int num11 = 0; num11 < this.m__E002; num11++)
				{
					int num12 = _E006(0, num10, num11);
					int num13 = _E006(num, num10, num11);
					if (!_E000[num12])
					{
						hashSet.Add(num12);
					}
					if (!_E000[num13])
					{
						hashSet.Add(num13);
					}
				}
			}
			return new LinkedList<int>(hashSet);
		}

		public float[] _E002(bool[] _E000, LinkedList<int> _E001, int[][] _E002, float[] _E003)
		{
			int num = this.m__E000 - 1;
			int num2 = this.m__E001 - 1;
			int num3 = this.m__E002 - 1;
			float[] array = new float[_E000.Length];
			bool[] array2 = new bool[_E000.Length];
			foreach (int item in _E001)
			{
				array[item] = 1f;
				array2[item] = true;
			}
			List<int> list = new List<int>(26);
			for (LinkedListNode<int> first = _E001.First; first != null; first = _E001.First)
			{
				int value = first.Value;
				_E001.Remove(first);
				_E007(value, out var num4, out var num5, out var num6);
				int num7 = ((num4 == 0) ? (-1) : ((num4 == num) ? 1 : 666));
				int num8 = ((num5 == 0) ? (-1) : ((num5 == num2) ? 1 : 666));
				int num9 = ((num6 == 0) ? (-1) : ((num6 == num3) ? 1 : 666));
				float num10 = 0f;
				list.Clear();
				for (int i = 0; i < 26; i++)
				{
					int[] array3 = _E002[i];
					if (array3[0] == num7 || array3[1] == num8 || array3[2] == num9)
					{
						continue;
					}
					int num11 = _E006(num4 + array3[0], num5 + array3[1], num6 + array3[2]);
					if (!_E000[num11])
					{
						if (!array2[num11])
						{
							array2[num11] = true;
							list.Add(num11);
						}
						else
						{
							num10 = Math.Max(num10, array[num11] * (1f - _E003[i]));
						}
					}
				}
				if (num10 > 0.0001f)
				{
					foreach (int item2 in list)
					{
						_E001.AddLast(item2);
					}
					array[value] = num10;
				}
			}
			return array;
		}

		public Color[] _E003(float[] _E000, int[][] _E001, Vector3[] _E002, float _E003)
		{
			Color[] array = new Color[this.m__E000 * this.m__E001 * this.m__E002];
			int num = this.m__E000 - 1;
			int num2 = this.m__E001 - 1;
			int num3 = this.m__E002 - 1;
			for (int i = 0; i < _E000.Length; i++)
			{
				_E007(i, out var num4, out var num5, out var num6);
				int num7 = ((num4 == 0) ? (-1) : ((num4 == num) ? 1 : 666));
				int num8 = ((num5 == 0) ? (-1) : ((num5 == num2) ? 1 : 666));
				int num9 = ((num6 == 0) ? (-1) : ((num6 == num3) ? 1 : 666));
				float num10 = _E000[i];
				int num11 = 0;
				Vector3 vector = default(Vector3);
				for (int j = 0; j < 26; j++)
				{
					int[] array2 = _E001[j];
					if (array2[0] != num7 && array2[1] != num8 && array2[2] != num9)
					{
						int num12 = _E006(num4 + array2[0], num5 + array2[1], num6 + array2[2]);
						float num13 = _E000[num12];
						float num14 = num13 - num10;
						num14 = ((!(num14 > 0f)) ? (0f - Mathf.Sqrt(0f - num14)) : Mathf.Sqrt(num14));
						vector += _E002[j] * num14;
						num11++;
					}
				}
				vector /= (float)num11;
				vector *= _E003;
				ref Color reference = ref array[i];
				reference = new Color(vector.x * 0.5f + 0.5f, vector.y * 0.5f + 0.5f, vector.z * 0.5f + 0.5f, num10);
			}
			return array;
		}

		public Color[] _E004(Color[] _E000, int _E001)
		{
			if (_E001 < 1)
			{
				return _E000;
			}
			Color[] array = new Color[this.m__E000 * this.m__E001 * this.m__E002];
			int i = 0;
			int num = 0;
			for (; i < this.m__E002; i++)
			{
				for (int j = 0; j < this.m__E001; j++)
				{
					int num2 = 0;
					while (num2 < this.m__E000)
					{
						Color color = _E000[num];
						int num3 = 1;
						for (int k = 1; k < _E001; k++)
						{
							int num4 = num2 + k;
							if (num4 >= this.m__E000)
							{
								break;
							}
							color += _E000[_E006(num4, j, i)];
							num3++;
						}
						for (int l = 1; l < _E001; l++)
						{
							int num5 = num2 - l;
							if (num5 < 0)
							{
								break;
							}
							color += _E000[_E006(num5, j, i)];
							num3++;
						}
						ref Color reference = ref array[num];
						reference = color / num3;
						num2++;
						num++;
					}
				}
			}
			int m = 0;
			int num6 = 0;
			for (; m < this.m__E002; m++)
			{
				for (int n = 0; n < this.m__E001; n++)
				{
					int num7 = 0;
					while (num7 < this.m__E000)
					{
						Color color2 = array[num6];
						int num8 = 1;
						for (int num9 = 1; num9 < _E001; num9++)
						{
							int num10 = n + num9;
							if (num10 >= this.m__E001)
							{
								break;
							}
							color2 += array[_E006(num7, num10, m)];
							num8++;
						}
						for (int num11 = 1; num11 < _E001; num11++)
						{
							int num12 = n - num11;
							if (num12 < 0)
							{
								break;
							}
							color2 += array[_E006(num7, num12, m)];
							num8++;
						}
						ref Color reference2 = ref _E000[num6];
						reference2 = color2 / num8;
						num7++;
						num6++;
					}
				}
			}
			int num13 = 0;
			int num14 = 0;
			for (; num13 < this.m__E002; num13++)
			{
				for (int num15 = 0; num15 < this.m__E001; num15++)
				{
					int num16 = 0;
					while (num16 < this.m__E000)
					{
						Color color3 = _E000[num14];
						int num17 = 1;
						for (int num18 = 1; num18 < _E001; num18++)
						{
							int num19 = num13 + num18;
							if (num19 >= this.m__E002)
							{
								break;
							}
							color3 += _E000[_E006(num16, num15, num19)];
							num17++;
						}
						for (int num20 = 1; num20 < _E001; num20++)
						{
							int num21 = num13 - num20;
							if (num21 < 0)
							{
								break;
							}
							color3 += _E000[_E006(num16, num15, num21)];
							num17++;
						}
						ref Color reference3 = ref array[num14];
						reference3 = color3 / num17;
						num16++;
						num14++;
					}
				}
			}
			return array;
		}

		public Color[] _E005(Color[] _E000, int _E001, out _E86B _E002)
		{
			_E002 = new _E86B(this.m__E000 >> _E001, this.m__E001 >> _E001, this.m__E002 >> _E001);
			if (_E001 < 1)
			{
				return _E000;
			}
			Color[] array = new Color[_E002.m__E000 * _E002.m__E001 * _E002.m__E002];
			int i = 0;
			int num = 0;
			for (; i < this.m__E002; i++)
			{
				for (int j = 0; j < this.m__E001; j++)
				{
					int num2 = 0;
					while (num2 < this.m__E000)
					{
						int num3 = _E002._E006(num2 >> _E001, j >> _E001, i >> _E001);
						Color color = array[num3];
						color += _E000[num];
						array[num3] = color;
						num2++;
						num++;
					}
				}
			}
			float num4 = 1f / Mathf.Pow(1 << _E001, 3f);
			for (int k = 0; k < array.Length; k++)
			{
				array[k] *= num4;
			}
			return array;
		}

		private int _E006(int _E000, int _E001, int _E002)
		{
			return _E000 + this.m__E000 * _E001 + this.m__E003 * _E002;
		}

		private void _E007(int _E000, out int _E001, out int _E002, out int _E003)
		{
			_E003 = Math.DivRem(_E000, this.m__E003, out var result);
			_E002 = Math.DivRem(result, this.m__E000, out result);
			_E001 = result;
		}

		public Texture3D _E008(Color[] _E000)
		{
			Texture3D texture3D = new Texture3D(this.m__E000, this.m__E001, this.m__E002, TextureFormat.ARGB32, mipmap: false);
			texture3D.SetPixels(_E000);
			texture3D.Apply(updateMipmaps: false);
			return texture3D;
		}
	}

	public int PixelsX;

	public int PixelsY;

	public int PixelsZ;

	[Space]
	public int Upsample;

	[Space]
	public float LightRange = 1f;

	public float NormalsContrast = 1f;

	public float WallLightness;

	[Space]
	public Transform GridPosition;

	public Material Material;

	public Texture3D Tex;

	public Vector4 DebugVec;

	public bool DebugDrawGrid;

	private void OnEnable()
	{
		_E86B obj = new _E86B(PixelsX << Upsample, PixelsY << Upsample, PixelsZ << Upsample);
		bool[] array = obj._E000(GridPosition);
		LinkedList<int> linkedList = obj._E001(array);
		_E001(LightRange, out var array2, out var _E002, out var _E003);
		float[] array3 = obj._E002(array, linkedList, array2, _E002);
		Color[] array4 = obj._E003(array3, array2, _E003, NormalsContrast);
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i])
			{
				array4[i].a = WallLightness;
			}
		}
		array4 = obj._E005(array4, Upsample, out var _E0022);
		Texture3D texture3D = _E0022._E008(array4);
		if (Material != null)
		{
			Material.SetTexture(_E914._E000(20220), texture3D);
		}
		Tex = texture3D;
	}

	private void OnValidate()
	{
	}

	private void OnDrawGizmosSelected()
	{
		if (DebugDrawGrid)
		{
			Gizmos.matrix = GridPosition.localToWorldMatrix;
			Vector3 vector = new Vector3(1f / (float)PixelsX, 1f / (float)PixelsY, 1f / (float)PixelsZ);
			Vector3 vector2 = vector * 0.5f;
			for (int i = 0; i < PixelsX; i += 2)
			{
				Vector3 center = new Vector3((float)i * vector.x + vector2.x, 0.5f, 0.5f);
				Gizmos.DrawWireCube(center, new Vector3(vector.x, 1f, 1f));
			}
			for (int j = 0; j < PixelsY; j += 2)
			{
				Vector3 center2 = new Vector3(0.5f, (float)j * vector.y + vector2.y, 0.5f);
				Gizmos.DrawWireCube(center2, new Vector3(1f, vector.y, 1f));
			}
			for (int k = 0; k < PixelsZ; k += 2)
			{
				Vector3 center3 = new Vector3(0.5f, 0.5f, (float)k * vector.z + vector2.z);
				Gizmos.DrawWireCube(center3, new Vector3(1f, 1f, vector.z));
			}
		}
	}

	private bool[] _E000()
	{
		if (GridPosition == null)
		{
			return null;
		}
		bool[] array = new bool[PixelsX * PixelsY * PixelsZ];
		Vector3 b = new Vector3(1f / (float)PixelsX, 1f / (float)PixelsY, 1f / (float)PixelsZ);
		Vector3 lossyScale = GridPosition.lossyScale;
		Vector3 halfExtents = new Vector3(lossyScale.x / (float)PixelsX, lossyScale.y / (float)PixelsY, lossyScale.z / (float)PixelsZ) * 0.5f;
		Quaternion rotation = GridPosition.rotation;
		int i = 0;
		int num = 0;
		for (; i < PixelsZ; i++)
		{
			for (int j = 0; j < PixelsY; j++)
			{
				int num2 = 0;
				while (num2 < PixelsX)
				{
					Vector3 position = Vector3.Scale(new Vector3((float)num2 + 0.5f, (float)j + 0.5f, (float)i + 0.5f), b);
					Vector3 center = GridPosition.TransformPoint(position);
					array[num] = Physics.CheckBox(center, halfExtents, rotation);
					num2++;
					num++;
				}
			}
		}
		return array;
	}

	private void _E001(float _E000, out int[][] _E001, out float[] _E002, out Vector3[] _E003)
	{
		_E001 = new int[26][];
		_E002 = new float[26];
		_E003 = new Vector3[26];
		if (GridPosition == null)
		{
			return;
		}
		Vector3 lossyScale = GridPosition.lossyScale;
		int i = -1;
		int num = 0;
		for (; i <= 1; i++)
		{
			for (int j = -1; j <= 1; j++)
			{
				for (int k = -1; k <= 1; k++)
				{
					if (i != 0 || j != 0 || k != 0)
					{
						_E001[num] = new int[3] { i, j, k };
						Vector3 vector = Vector3.Scale(new Vector3(i, j, k), lossyScale);
						_E002[num] = vector.magnitude / _E000;
						float magnitude = vector.magnitude;
						ref Vector3 reference = ref _E003[num];
						reference = vector / (magnitude * magnitude);
						num++;
					}
				}
			}
		}
	}
}
