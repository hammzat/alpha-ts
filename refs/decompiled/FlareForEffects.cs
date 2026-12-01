using System.Collections.Generic;
using UnityEngine;

public class FlareForEffects : MonoBehaviour
{
	private class _E86E
	{
		public Mesh ScreenMesh;

		public Mesh ShitMesh;
	}

	private class _E86F
	{
		public int FlareID;

		public Vector3 Position;

		private float m__E000;

		public float Energy;

		public _E86F(Vector3 _E000, int _E001, float _E002)
		{
			Position = _E000;
			FlareID = _E001;
			Energy = 1f;
			this.m__E000 = 1f / _E002;
		}

		public bool _E000(float _E000)
		{
			Energy -= this.m__E000 * _E000;
			return Energy < 0f;
		}
	}

	public MultiFlare MultiFlareObject;

	private _E86E[] m__E000;

	private static LinkedList<_E86F> m__E001;

	private Material _E002;

	private Material _E003;

	private float _E004;

	private float _E005;

	static FlareForEffects()
	{
		FlareForEffects.m__E001 = new LinkedList<_E86F>();
	}

	public void Awake()
	{
		bool active = Application.isEditor && !Application.isPlaying;
		MultiFlareObject.gameObject.SetActive(active);
		_E002 = Object.Instantiate(MultiFlareObject.NormalMat);
		_E003 = Object.Instantiate(MultiFlareObject.ShitMat);
		_E004 = _E002.GetFloat(_E914._E000(62500));
		_E005 = _E003.GetFloat(_E914._E000(62500));
		_E000();
	}

	private void _E000()
	{
		MultiFlareLight[] lights = MultiFlareObject.Lights;
		this.m__E000 = new _E86E[lights.Length];
		for (int i = 0; i < this.m__E000.Length; i++)
		{
			MultiFlareLight multiFlareLight = lights[i];
			_E86E obj = new _E86E();
			obj.ScreenMesh = _E001(multiFlareLight, MultiFlare.FlareType.Normal);
			obj.ShitMesh = _E001(multiFlareLight, MultiFlare.FlareType.Shit);
			_E86E obj2 = obj;
			this.m__E000[i] = obj2;
		}
	}

	private void LateUpdate()
	{
		if (FlareForEffects.m__E001.Count == 0)
		{
			return;
		}
		float deltaTime = Time.deltaTime;
		LinkedListNode<_E86F> linkedListNode = FlareForEffects.m__E001.First;
		while (linkedListNode != null)
		{
			_E86F value = linkedListNode.Value;
			if (value._E000(deltaTime))
			{
				LinkedListNode<_E86F> node = linkedListNode;
				linkedListNode = linkedListNode.Next;
				FlareForEffects.m__E001.Remove(node);
			}
			else
			{
				linkedListNode = linkedListNode.Next;
			}
		}
	}

	private void OnRenderObject()
	{
		if (FlareForEffects.m__E001.Count == 0)
		{
			return;
		}
		for (LinkedListNode<_E86F> linkedListNode = FlareForEffects.m__E001.First; linkedListNode != null; linkedListNode = linkedListNode.Next)
		{
			_E86F value = linkedListNode.Value;
			_E86E obj = this.m__E000[value.FlareID];
			if (obj.ScreenMesh != null)
			{
				_E002.SetFloat(_E914._E000(62500), _E004 * value.Energy);
				_E002.SetPass(0);
				Graphics.DrawMeshNow(obj.ScreenMesh, value.Position, Quaternion.identity);
			}
			if (obj.ShitMesh != null)
			{
				_E003.SetFloat(_E914._E000(62500), _E005 * value.Energy);
				_E003.SetPass(0);
				Graphics.DrawMeshNow(obj.ShitMesh, value.Position, Quaternion.identity);
			}
		}
	}

	public static void Add(Vector3 pos, int flareID, float time)
	{
		FlareForEffects.m__E001.AddLast(new _E86F(pos, flareID, time));
	}

	private Mesh _E001(MultiFlareLight _E000, MultiFlare.FlareType _E001)
	{
		int num = 0;
		MultiFlareLight.Flare[] flares = _E000.Flares;
		foreach (MultiFlareLight.Flare flare in flares)
		{
			if (flare.Type == _E001)
			{
				num++;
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
		int j = 0;
		int num3 = 0;
		for (; j < num; j++)
		{
			int num4 = j << 2;
			array9[num3++] = num4;
			array9[num3++] = num4 + 3;
			array9[num3++] = num4 + 2;
			array9[num3++] = num4 + 2;
			array9[num3++] = num4 + 1;
			array9[num3++] = num4;
		}
		int num5 = 0;
		_E000._E000(ref num5, _E001, MultiFlareObject.Atlas, array, array2, array3, array4, array5, array6, array7, array8);
		for (int k = 0; k < num2; k++)
		{
			array8[k].a = byte.MaxValue;
			ref Vector3 reference = ref array[k];
			reference = Vector3.zero;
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
		mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 0.1f);
		return mesh;
	}
}
