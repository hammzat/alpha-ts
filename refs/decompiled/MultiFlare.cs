using UnityEngine;

[ExecuteInEditMode]
public class MultiFlare : MonoBehaviour
{
	public class _E870
	{
		public Material Material;

		public Mesh Mesh;

		public Color32[] Colors;

		public Vector3[] Positions;

		public bool ColorsWasChange;

		public bool PositionsWasChange;

		public _E870(Material _E000, Mesh _E001)
		{
			Material = _E000;
			Mesh = _E001;
			if (!(Mesh == null))
			{
				Colors = _E001.colors32;
				Positions = _E001.vertices;
			}
		}

		public void Update(Matrix4x4 matrix, int layer)
		{
			if (!(Mesh == null))
			{
				if (ColorsWasChange)
				{
					Mesh.colors32 = Colors;
				}
				if (PositionsWasChange)
				{
					Mesh.vertices = Positions;
				}
				ColorsWasChange = false;
				PositionsWasChange = false;
				Graphics.DrawMesh(Mesh, matrix, Material, layer, null, 0, null, castShadows: false, receiveShadows: false);
			}
		}
	}

	public enum FlareType
	{
		Normal,
		OffScreen,
		Shit
	}

	public enum RotationType
	{
		None,
		Normal,
		Inverse
	}

	public ProFlareAtlas Atlas;

	public Material NormalMat;

	public Material ShitMat;

	public LayerMask LayerMask;

	public Space Space;

	public MultiFlareLight[] Lights = new MultiFlareLight[0];

	private Bounds m__E000 = default(Bounds);

	private _E870 m__E001;

	private _E870 m__E002;

	private void Awake()
	{
		_E000();
	}

	public void _E000()
	{
		if (!(Atlas == null))
		{
			this.m__E001 = new _E870(NormalMat, _E001(FlareType.Normal));
			this.m__E002 = new _E870(ShitMat, _E001(FlareType.Shit));
		}
	}

	private void LateUpdate()
	{
		if (this.m__E001 == null || this.m__E002 == null)
		{
			_E000();
			return;
		}
		MultiFlareLight[] lights = Lights;
		foreach (MultiFlareLight multiFlareLight in lights)
		{
			if (multiFlareLight != null)
			{
				multiFlareLight._E001(this.m__E001, this.m__E002);
			}
		}
		Matrix4x4 matrix = ((Space != Space.World) ? base.transform.localToWorldMatrix : Matrix4x4.identity);
		int value = LayerMask.value;
		this.m__E001.Update(matrix, value);
		this.m__E002.Update(matrix, value);
	}

	private Mesh _E001(FlareType _E000)
	{
		int num = 0;
		MultiFlareLight[] lights = Lights;
		foreach (MultiFlareLight multiFlareLight in lights)
		{
			if (multiFlareLight == null)
			{
				continue;
			}
			MultiFlareLight.Flare[] flares = multiFlareLight.Flares;
			foreach (MultiFlareLight.Flare flare in flares)
			{
				if (flare.Type == _E000)
				{
					num++;
				}
			}
		}
		if (num == 0)
		{
			return null;
		}
		int num2 = num << 2;
		Vector3[] array = new Vector3[num2];
		Vector4[] array2 = new Vector4[num2];
		Vector3[] array3 = new Vector3[num2];
		Vector2[] array4 = new Vector2[num2];
		Vector2[] array5 = new Vector2[num2];
		Vector2[] array6 = new Vector2[num2];
		Vector2[] array7 = new Vector2[num2];
		Color32[] array8 = new Color32[num2];
		int[] array9 = new int[num * 6];
		int k = 0;
		int num3 = 0;
		for (; k < num; k++)
		{
			int num4 = k << 2;
			array9[num3++] = num4;
			array9[num3++] = num4 + 3;
			array9[num3++] = num4 + 2;
			array9[num3++] = num4 + 2;
			array9[num3++] = num4 + 1;
			array9[num3++] = num4;
		}
		int l = 0;
		int num5 = 0;
		for (; l < Lights.Length; l++)
		{
			if (!(Lights[l] == null))
			{
				Lights[l]._E000(ref num5, _E000, Atlas, array, array2, array3, array4, array5, array6, array7, array8, Space);
			}
		}
		for (int m = 0; m < num2; m++)
		{
			array8[m].a = byte.MaxValue;
		}
		MultiFlareLight[] lights2 = Lights;
		foreach (MultiFlareLight multiFlareLight2 in lights2)
		{
			if (!(multiFlareLight2 == null))
			{
				_E002(multiFlareLight2.transform.position);
			}
		}
		Mesh mesh = new Mesh();
		mesh.vertices = array;
		mesh.normals = array3;
		mesh.tangents = array2;
		mesh.uv = array4;
		mesh.uv2 = array5;
		mesh.uv3 = array6;
		mesh.uv4 = array7;
		mesh.colors32 = array8;
		mesh.triangles = array9;
		mesh.bounds = this.m__E000;
		Mesh mesh2 = mesh;
		mesh2.MarkDynamic();
		return mesh2;
	}

	private void _E002(Vector3 _E000)
	{
		Vector3 min = this.m__E000.min;
		Vector3 max = this.m__E000.max;
		if (!(_E000.x > min.x) || !(_E000.y > min.y) || !(_E000.z > min.z) || !(_E000.x < max.x) || !(_E000.y < max.y) || !(_E000.z < max.z))
		{
			if (_E000.x < min.x)
			{
				min.x = _E000.x - 50f;
			}
			if (_E000.y < min.y)
			{
				min.y = _E000.y - 50f;
			}
			if (_E000.z < min.z)
			{
				min.z = _E000.z - 50f;
			}
			if (_E000.x > max.x)
			{
				max.x = _E000.x + 50f;
			}
			if (_E000.y > max.y)
			{
				max.y = _E000.y + 50f;
			}
			if (_E000.z > max.z)
			{
				max.z = _E000.z + 50f;
			}
			this.m__E000.SetMinMax(min, max);
		}
	}
}
