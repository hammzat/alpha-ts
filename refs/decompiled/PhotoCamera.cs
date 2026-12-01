using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PhotoCamera : MonoBehaviour
{
	public delegate void _E8CA(PhotoCamera _E000);

	private RenderTexture m__E000;

	private Camera m__E001;

	private bool m__E002;

	private bool _E003;

	private int _E004;

	private Vector3 _E005 = new Vector3(0f, 0f, 5f);

	private Action<Texture> _E006;

	private GameObject _E007;

	private Matrix4x4 _E008;

	private Light _E009;

	private _E8CA _E00A;

	public event _E8CA _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_E00A = (_E8CA)Delegate.Combine(_E00A, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_E00A = (_E8CA)Delegate.Remove(_E00A, value);
		}
	}

	public void Awake()
	{
		_E004 = LayerMask.NameToLayer(_E914._E000(68263));
		this.m__E001 = base.gameObject.AddComponent<Camera>();
		this.m__E001.backgroundColor = new Color(1f, 0f, 0f, 0f);
		this.m__E001.orthographic = true;
		this.m__E001.cullingMask = 1 << _E004;
		this.m__E001.enabled = false;
		_E009 = base.gameObject.AddComponent<Light>();
		_E009.type = LightType.Directional;
		_E009.color = Color.white;
		_E009.enabled = false;
		_E008 = Matrix4x4.TRS(base.transform.position + _E005, Quaternion.identity, Vector3.one);
		Debug.Log(_E008);
	}

	public void _E000(GameObject _E000, Action<Texture> _E001, int _E002, Vector2 _E003)
	{
		this.m__E001.enabled = true;
		this.m__E000 = new RenderTexture(Mathf.FloorToInt(GetComponent<Camera>().pixelWidth * 2), Mathf.FloorToInt(GetComponent<Camera>().pixelHeight * 2), 24);
		this.m__E001.targetTexture = this.m__E000;
		this.m__E001.orthographicSize = 0.5f;
		_E007 = _E000;
		_E006 = _E001;
		this.m__E002 = true;
	}

	private void OnPreCull()
	{
		if (this.m__E002)
		{
			_E009.enabled = true;
			_E001(_E007.transform);
			this.m__E002 = false;
			_E003 = true;
		}
	}

	private void _E001(Transform _E000)
	{
		foreach (Transform item in _E000)
		{
			_E001(item);
			MeshFilter component = item.gameObject.GetComponent<MeshFilter>();
			MeshRenderer component2 = item.gameObject.GetComponent<MeshRenderer>();
			if (!(component != null) || !(component2 != null))
			{
				continue;
			}
			if (component.sharedMesh.subMeshCount == 1)
			{
				Debug.Log(component.sharedMesh);
				Matrix4x4 matrix = _E008 * item.localToWorldMatrix;
				Graphics.DrawMesh(component.sharedMesh, matrix, component2.sharedMaterial, _E004, this.m__E001);
				Debug.Log(_E914._E000(68268) + item.localToWorldMatrix);
				Debug.Log(_E914._E000(68247) + _E008);
				Debug.Log(_E914._E000(68250) + _E008 * item.localToWorldMatrix);
				Debug.Log(matrix.GetColumn(3));
			}
			else
			{
				for (int i = 0; i < component.sharedMesh.subMeshCount; i++)
				{
					Debug.Log(string.Concat(component.sharedMesh, _E914._E000(68225), component.sharedMesh.subMeshCount));
					int num = ((i >= component2.sharedMaterials.Length) ? (component2.sharedMaterials.Length - 1) : i);
					Graphics.DrawMesh(_E002(component.sharedMesh.GetTriangles(i), component.sharedMesh), item.localToWorldMatrix * this.m__E001.worldToCameraMatrix * this.m__E001.projectionMatrix, component2.sharedMaterials[num], _E004, this.m__E001);
				}
			}
		}
	}

	private Mesh _E002(int[] _E000, Mesh _E001)
	{
		Mesh mesh = new Mesh();
		mesh.Clear();
		mesh.vertices = _E001.vertices;
		mesh.uv = _E001.uv;
		mesh.uv2 = _E001.uv2;
		mesh.uv2 = _E001.uv2;
		mesh.colors = _E001.colors;
		mesh.normals = _E001.normals;
		mesh.triangles = _E000;
		mesh.tangents = _E001.tangents;
		return mesh;
	}

	private void OnPostRender()
	{
		if (_E003)
		{
			_E009.enabled = false;
			_E006(this.m__E000);
			if (_E00A != null)
			{
				_E00A(this);
			}
			GetComponent<Camera>().targetTexture = null;
			GetComponent<Camera>().enabled = false;
			_E003 = false;
		}
	}
}
