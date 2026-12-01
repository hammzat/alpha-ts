using UnityEngine;

public class ParticleGroup : MonoBehaviour
{
	private Vector3[] m__E000;

	private Vector3[] m__E001;

	private float[] _E002;

	private MeshRenderer _E003;

	private MeshFilter _E004;

	private void Awake()
	{
		_E000();
	}

	private void OnDrawGizmos()
	{
		_E000();
	}

	private void _E000()
	{
		if (_E003 == null)
		{
			_E003 = GetComponent<MeshRenderer>() ?? base.gameObject.AddComponent<MeshRenderer>();
		}
		if (_E004 == null)
		{
			_E004 = GetComponent<MeshFilter>() ?? base.gameObject.AddComponent<MeshFilter>();
		}
		if (this.m__E000 == null || this.m__E000.Length != base.transform.childCount)
		{
			this.m__E000 = new Vector3[base.transform.childCount];
			this.m__E001 = new Vector3[base.transform.childCount];
			_E002 = new float[base.transform.childCount];
		}
		int num = 0;
		bool flag = false;
		foreach (Transform item in base.transform)
		{
			if (this.m__E000[num] != item.localPosition || this.m__E001[num] != item.localScale || _E002[num] != item.eulerAngles.x)
			{
				ref Vector3 reference = ref this.m__E000[num];
				reference = item.localPosition;
				ref Vector3 reference2 = ref this.m__E001[num];
				reference2 = item.localScale;
				_E002[num] = item.eulerAngles.x;
				flag = true;
			}
			num++;
		}
		if (flag)
		{
			_E004.mesh = _E001();
		}
	}

	private Mesh _E001()
	{
		int num = this.m__E000.Length;
		int num2 = num << 2;
		Vector3[] array = new Vector3[num2];
		Vector2[] array2 = new Vector2[num2];
		Vector2[] array3 = new Vector2[num2];
		int[] array4 = new int[num * 6];
		int i = 0;
		int num3 = 0;
		for (; i < num; i++)
		{
			int num4 = i << 2;
			array4[num3++] = num4;
			array4[num3++] = num4 + 1;
			array4[num3++] = num4 + 2;
			array4[num3++] = num4 + 2;
			array4[num3++] = num4 + 3;
			array4[num3++] = num4;
		}
		int j = 0;
		int num5 = 0;
		for (; j < num; j++)
		{
			int num6 = num5++;
			int num7 = num5++;
			int num8 = num5++;
			int num9 = num5++;
			ref Vector2 reference = ref array2[num6];
			reference = new Vector2(0f, 1f);
			ref Vector2 reference2 = ref array2[num7];
			reference2 = new Vector2(0f, 0f);
			ref Vector2 reference3 = ref array2[num8];
			reference3 = new Vector2(1f, 0f);
			ref Vector2 reference4 = ref array2[num9];
			reference4 = new Vector2(1f, 1f);
			Vector2 vector = this.m__E001[j];
			float f = _E002[j];
			float num10 = Mathf.Cos(f);
			float num11 = Mathf.Sin(f);
			float num12 = vector.x * num10;
			float num13 = vector.y * (0f - num11);
			float num14 = vector.x * num11;
			float num15 = vector.y * num10;
			ref Vector2 reference5 = ref array3[num6];
			reference5 = new Vector2(0f - num12 - num13, 0f - num14 - num15);
			ref Vector2 reference6 = ref array3[num7];
			reference6 = new Vector2(0f - num12 + num13, 0f - num14 + num15);
			ref Vector2 reference7 = ref array3[num8];
			reference7 = new Vector2(num12 + num13, num14 + num15);
			ref Vector2 reference8 = ref array3[num9];
			reference8 = new Vector2(num12 - num13, num14 - num15);
			ref Vector3 reference9 = ref array[num6];
			ref Vector3 reference10 = ref array[num7];
			ref Vector3 reference11 = ref array[num8];
			ref Vector3 reference12 = ref array[num9];
			reference9 = (reference10 = (reference11 = (reference12 = this.m__E000[j])));
		}
		Mesh mesh = new Mesh();
		mesh.vertices = array;
		mesh.uv = array2;
		mesh.uv2 = array3;
		mesh.triangles = array4;
		return mesh;
	}
}
