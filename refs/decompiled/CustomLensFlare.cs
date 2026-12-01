using System;
using UnityEngine;

[Serializable]
public class CustomLensFlare
{
	[Serializable]
	public class Element
	{
		public float Position;

		public float Size;

		public float Rotation;

		public Color Color;

		public int X;

		public int Y;

		public int Width;

		public int Heigth;

		private Vector3[] _texCoords;

		private Vector2 _halfSize;

		private float _screenAspect;

		public void _E000(Vector2 _E000, float _E001)
		{
			float x = (float)X * _E000.x;
			float y = (float)Y * _E000.y;
			float x2 = (float)(X + Width) * _E000.x;
			float y2 = (float)(Y + Heigth) * _E000.y;
			_texCoords = new Vector3[4]
			{
				new Vector3(x, y, 0f),
				new Vector3(x, y2, 0f),
				new Vector3(x2, y2, 0f),
				new Vector3(x2, y, 0f)
			};
			_screenAspect = _E001;
			_halfSize = new Vector2(1f, _E001) * Size * 0.5f;
		}

		public void _E001(Vector2 _E000, float _E001, float _E002)
		{
			GL.Color(Color * _E002);
			if (Rotation == 0f)
			{
				GL.TexCoord(_texCoords[0]);
				GL.Vertex3(_E000.x - _halfSize.x, _E000.y - _halfSize.y, 0f);
				GL.TexCoord(_texCoords[1]);
				GL.Vertex3(_E000.x - _halfSize.x, _E000.y + _halfSize.y, 0f);
				GL.TexCoord(_texCoords[2]);
				GL.Vertex3(_E000.x + _halfSize.x, _E000.y + _halfSize.y, 0f);
				GL.TexCoord(_texCoords[3]);
				GL.Vertex3(_E000.x + _halfSize.x, _E000.y - _halfSize.y, 0f);
			}
			else
			{
				float f = _E001 * Rotation;
				float num = Mathf.Cos(f);
				float num2 = Mathf.Sin(f);
				float num3 = (num - num2) * _halfSize.x;
				float num4 = (num + num2) * _halfSize.x;
				float num5 = num3 * _screenAspect;
				float num6 = num4 * _screenAspect;
				GL.TexCoord(_texCoords[0]);
				GL.Vertex3(_E000.x - num3, _E000.y - num6, 0f);
				GL.TexCoord(_texCoords[1]);
				GL.Vertex3(_E000.x - num4, _E000.y + num5, 0f);
				GL.TexCoord(_texCoords[2]);
				GL.Vertex3(_E000.x + num3, _E000.y + num6, 0f);
				GL.TexCoord(_texCoords[3]);
				GL.Vertex3(_E000.x + num4, _E000.y - num5, 0f);
			}
		}
	}

	public Material FlareMaterial;

	public int GridSize = 64;

	public Element[] Elements;

	private Vector2 _center;

	public void _E000()
	{
		if (!(FlareMaterial == null) && Elements.Length != 0)
		{
			Vector2 vector = new Vector2((float)GridSize / (float)FlareMaterial.mainTexture.width, (float)GridSize / (float)FlareMaterial.mainTexture.height);
			float num = (float)Screen.width / (float)Screen.height;
			_center = new Vector2(0.5f, 0.5f);
			Element[] elements = Elements;
			foreach (Element element in elements)
			{
				element._E000(vector, num);
			}
		}
	}

	public void _E001(Vector2 _E000)
	{
		if (!(FlareMaterial == null) && Elements.Length != 0)
		{
			Vector2 vector = _center - _E000;
			float magnitude = vector.magnitude;
			float num = 1f - magnitude * 0.65f;
			magnitude = Mathf.Sqrt(magnitude * 0.333333f);
			GL.PushMatrix();
			FlareMaterial.SetPass(0);
			GL.LoadOrtho();
			GL.Begin(7);
			Element[] elements = Elements;
			foreach (Element element in elements)
			{
				Vector2 vector2 = _center + vector * element.Position;
				element._E001(vector2, magnitude, num);
			}
			GL.End();
			GL.PopMatrix();
		}
	}
}
