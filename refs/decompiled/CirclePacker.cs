using UnityEngine;

public class CirclePacker : MonoBehaviour
{
	public class _E85A
	{
		public Vector2 Pos;

		public float Radius;

		public float Alpha;
	}

	public bool Generate;

	public int Seed;

	public int Count = 16;

	[_E170(0f, 1f, -1f)]
	public Vector2 Radius;

	[Range(0.8f, 1.2f)]
	public float TuneSize = 1f;

	[Range(1f, 255f)]
	public int Iterations;

	[Range(0f, 1f)]
	public float AlphaRandomness = 1f;

	public int TextureSize = 128;

	public bool FadeMips;

	[_E170(0f, 1f, -1f)]
	public Vector2 FadeMinMax;

	public Material Material;

	public Material ViewMaterial;

	public bool ExportTexture;

	private RenderTexture m__E000;

	private _E85A[] m__E001;

	private void OnValidate()
	{
		if (Generate)
		{
			Random.seed = Seed;
			Vector2 vector = Radius / Mathf.Sqrt(Count);
			this.m__E001 = new _E85A[Count];
			for (int i = 0; i < this.m__E001.Length; i++)
			{
				this.m__E001[i] = new _E85A();
				this.m__E001[i].Pos = new Vector2(Random.value, Random.value);
				this.m__E001[i].Radius = Random.Range(vector.x, vector.y);
			}
			_E000(this.m__E001, Iterations);
			_E003(this.m__E001, 1f);
			if (this.m__E000 == null || TextureSize != this.m__E000.width)
			{
				this.m__E000 = new RenderTexture(TextureSize, TextureSize, 0, RenderTextureFormat.ARGB32)
				{
					wrapMode = TextureWrapMode.Repeat
				};
			}
		}
		if (this.m__E001 != null)
		{
			Graphics.SetRenderTarget(this.m__E000);
			GL.Clear(clearDepth: true, clearColor: true, new Color(0f, 0f, 0f, 0f));
			_E004(this.m__E001, Material, 0, TuneSize);
			ViewMaterial.mainTexture = this.m__E000;
		}
		if (ExportTexture)
		{
			Texture2D texture2D = _E006(this.m__E000, FadeMips);
			if (FadeMips)
			{
				_E007(texture2D, FadeMinMax.x, FadeMinMax.y);
			}
			_E008(texture2D, FadeMips);
			ExportTexture = false;
		}
	}

	private static void _E000(_E85A[] _E000, int _E001)
	{
		for (int i = 0; i < _E001; i++)
		{
			foreach (_E85A obj in _E000)
			{
				foreach (_E85A obj2 in _E000)
				{
					if (obj != obj2)
					{
						Vector2 vector = obj2.Pos - obj.Pos;
						vector = _E002(vector);
						float num = obj.Radius + obj2.Radius;
						float num2 = vector.x * vector.x + vector.y * vector.y;
						if (num2 < num * num * 1.02f)
						{
							Vector2 normalized = vector.normalized;
							normalized *= (num - Mathf.Sqrt(num2)) * 0.5f;
							obj2.Pos += normalized;
							obj.Pos -= normalized;
							obj2.Pos = CirclePacker._E001(obj2.Pos);
							obj.Pos = CirclePacker._E001(obj.Pos);
						}
					}
				}
			}
		}
	}

	private static Vector2 _E001(Vector2 _E000)
	{
		if (_E000.x < 0f)
		{
			_E000.x++;
		}
		if (_E000.y < 0f)
		{
			_E000.y++;
		}
		if (_E000.x > 1f)
		{
			_E000.x--;
		}
		if (_E000.y > 1f)
		{
			_E000.y--;
		}
		return _E000;
	}

	private static Vector2 _E002(Vector2 _E000)
	{
		if (_E000.x < -0.5f)
		{
			_E000.x++;
		}
		if (_E000.y < -0.5f)
		{
			_E000.y++;
		}
		if (_E000.x > 0.5f)
		{
			_E000.x--;
		}
		if (_E000.y > 0.5f)
		{
			_E000.y--;
		}
		return _E000;
	}

	private static void _E003(_E85A[] _E000, float _E001)
	{
		float[] array = new float[_E000.Length];
		float num = 1f / (float)array.Length;
		float num2 = num * 0.5f;
		float num3 = num2 * _E001;
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = num2 + (float)i * num + Random.Range(0f - num3, num3);
		}
		for (int j = 0; j < array.Length; j++)
		{
			int num4 = Random.Range(0, array.Length - 1);
			if (j != num4)
			{
				float num5 = array[j];
				array[j] = array[num4];
				array[num4] = num5;
			}
		}
		for (int k = 0; k < _E000.Length; k++)
		{
			_E000[k].Alpha = array[k];
		}
	}

	private static void _E004(_E85A[] _E000, Material _E001, int _E002, float _E003)
	{
		_E001.SetPass(_E002);
		_E001.SetFloat(_E914._E000(93914), _E003);
		GL.Begin(7);
		Vector2 vector = default(Vector2);
		foreach (_E85A obj in _E000)
		{
			Vector2 pos = obj.Pos;
			vector.x = ((!(pos.x < 0.5f)) ? (-1f) : 1f);
			vector.y = ((!(pos.y < 0.5f)) ? (-1f) : 1f);
			GL.Color(new Color(0f, 0f, 0f, obj.Alpha));
			_E005(pos, obj.Radius);
			_E005(pos + new Vector2(0f, vector.y), obj.Radius);
			_E005(pos + new Vector2(vector.x, 0f), obj.Radius);
			_E005(pos + new Vector2(vector.x, vector.y), obj.Radius);
		}
		GL.End();
	}

	private static void _E005(Vector2 _E000, float _E001)
	{
		_E000 = _E000 * 2f - Vector2.one;
		_E001 *= 2f;
		Vector2 vector = new Vector2(_E000.x - _E001, _E000.y - _E001);
		Vector2 vector2 = new Vector2(_E000.x + _E001, _E000.y + _E001);
		GL.TexCoord2(0f, 0f);
		GL.Vertex3(vector.x, vector.y, 0f);
		GL.TexCoord2(0f, 1f);
		GL.Vertex3(vector.x, vector2.y, 0f);
		GL.TexCoord2(1f, 1f);
		GL.Vertex3(vector2.x, vector2.y, 0f);
		GL.TexCoord2(1f, 0f);
		GL.Vertex3(vector2.x, vector.y, 0f);
	}

	private static Texture2D _E006(RenderTexture _E000, bool _E001)
	{
		RenderTexture.active = _E000;
		Texture2D texture2D = new Texture2D(_E000.width, _E000.height, TextureFormat.ARGB32, _E001);
		texture2D.ReadPixels(new Rect(0f, 0f, _E000.width, _E000.height), 0, 0, _E001);
		texture2D.Apply(_E001, makeNoLongerReadable: false);
		return texture2D;
	}

	private static void _E007(Texture2D _E000, float _E001, float _E002)
	{
		int mipmapCount = _E000.mipmapCount;
		for (int i = 0; i < mipmapCount; i++)
		{
			float value = (float)i / (float)(mipmapCount - 1);
			Color32[] pixels = _E000.GetPixels32(i);
			float num = Mathf.InverseLerp(_E002, _E001, value);
			for (int j = 0; j < pixels.Length; j++)
			{
				pixels[j].r = (byte)((float)(int)pixels[j].r * num);
			}
			_E000.SetPixels32(pixels, i);
		}
		_E000.Apply(updateMipmaps: false);
	}

	private static void _E008(Texture2D _E000, bool _E001)
	{
	}
}
