using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class HighLightMesh : MonoBehaviour
{
	public class _E869
	{
		private Mesh m__E000;

		private Transform _E001;

		private SkinnedMeshRenderer _E002;

		public _E869(Mesh _E000, Transform _E001, SkinnedMeshRenderer _E002 = null)
		{
			this.m__E000 = _E000;
			this._E001 = _E001;
			this._E002 = _E002;
			if (!(this._E002 == null))
			{
				Mesh sharedMesh = this._E002.sharedMesh;
				this.m__E000 = new Mesh
				{
					vertices = sharedMesh.vertices,
					triangles = sharedMesh.triangles,
					bindposes = sharedMesh.bindposes,
					boneWeights = sharedMesh.boneWeights
				};
			}
		}

		public void _E000()
		{
			if (!(this.m__E000 == null) && !(_E001 == null))
			{
				if (_E002 != null)
				{
					_E002.BakeMesh(this.m__E000);
				}
				Graphics.DrawMeshNow(this.m__E000, _E001.localToWorldMatrix);
			}
		}
	}

	public Shader TheShader;

	public Color Color;

	public float LineWidth;

	public bool Always;

	public Transform Target;

	private Transform m__E000;

	private float m__E001;

	private Material _E002;

	private Color _E003;

	private _E869[] _E004;

	private int _E005;

	private int _E006;

	private Material _E000
	{
		get
		{
			if (_E002 == null)
			{
				_E002 = new Material(TheShader)
				{
					hideFlags = HideFlags.HideAndDontSave
				};
				_E002.SetColor(_E914._E000(18332), Color);
			}
			return _E002;
		}
	}

	private void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
		}
		else if (TheShader == null)
		{
			string text = GetType().Name;
			Debug.Log(text + _E914._E000(90669) + text + _E914._E000(90865));
			base.enabled = false;
		}
		else if (!TheShader.isSupported)
		{
			string text2 = GetType().Name;
			Debug.Log(text2 + _E914._E000(90872) + text2 + _E914._E000(90865));
			base.enabled = false;
		}
	}

	protected void OnDisable()
	{
		if ((bool)_E002)
		{
			Object.DestroyImmediate(_E002);
		}
		_E002 = null;
		_E003 = Color.black;
		_E005 = 0;
		this.m__E000 = null;
	}

	private void OnPostRender()
	{
		Material material = this._E000;
		if (_E003 != Color)
		{
			_E003 = Color;
			material.SetColor(_E914._E000(18332), Color);
		}
		if (_E005 != GetComponent<Camera>().pixelWidth || _E006 != GetComponent<Camera>().pixelHeight || this.m__E001 != LineWidth)
		{
			_E005 = GetComponent<Camera>().pixelWidth;
			_E006 = GetComponent<Camera>().pixelHeight;
			this.m__E001 = LineWidth;
			material.SetVector(_E914._E000(90817), new Vector4(LineWidth / (float)GetComponent<Camera>().pixelWidth, LineWidth / (float)GetComponent<Camera>().pixelHeight, 0f, 0f));
		}
		if (this.m__E000 != Target)
		{
			this.m__E000 = Target;
			Renderer[] componentsInChildren = Target.GetComponentsInChildren<Renderer>(includeInactive: false);
			LinkedList<_E869> linkedList = new LinkedList<_E869>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				SkinnedMeshRenderer skinnedMeshRenderer = componentsInChildren[i] as SkinnedMeshRenderer;
				if (skinnedMeshRenderer != null && skinnedMeshRenderer.enabled)
				{
					linkedList.AddLast(new _E869(null, skinnedMeshRenderer.transform, skinnedMeshRenderer));
				}
				else if (componentsInChildren[i] is MeshRenderer && componentsInChildren[i].enabled)
				{
					linkedList.AddLast(new _E869(componentsInChildren[i].GetComponent<MeshFilter>().sharedMesh, componentsInChildren[i].transform));
				}
			}
			_E004 = new _E869[linkedList.Count];
			linkedList.CopyTo(_E004, 0);
		}
		_E000(material, 0);
		if (Always)
		{
			material.SetPass(3);
			_E001();
		}
		else
		{
			material.SetPass(1);
			_E001();
			material.SetPass(2);
			_E001();
		}
		_E000(material, 5);
		_E000(material, 6, GetComponent<Camera>().renderingPath == RenderingPath.DeferredShading);
	}

	private void _E000(Material _E000, int _E001, bool _E002 = false)
	{
		GL.PushMatrix();
		_E000.SetPass(_E001);
		GL.LoadOrtho();
		GL.Begin(7);
		if (_E002)
		{
			GL.TexCoord(new Vector3(0f, 1f));
			GL.Vertex3(0f, 1f, 0f);
			GL.TexCoord(new Vector3(0f, 0f));
			GL.Vertex3(0f, 0f, 0f);
			GL.TexCoord(new Vector3(1f, 0f));
			GL.Vertex3(1f, 0f, 0f);
			GL.TexCoord(new Vector3(1f, 1f));
			GL.Vertex3(1f, 1f, 0f);
		}
		else
		{
			GL.TexCoord(new Vector3(0f, 0f));
			GL.Vertex3(0f, 1f, 0f);
			GL.TexCoord(new Vector3(0f, 1f));
			GL.Vertex3(0f, 0f, 0f);
			GL.TexCoord(new Vector3(1f, 1f));
			GL.Vertex3(1f, 0f, 0f);
			GL.TexCoord(new Vector3(1f, 0f));
			GL.Vertex3(1f, 1f, 0f);
		}
		GL.End();
		GL.PopMatrix();
	}

	private void _E001()
	{
		if (_E004 != null)
		{
			_E869[] array = _E004;
			foreach (_E869 obj in array)
			{
				obj._E000();
			}
		}
	}
}
