using System;
using UnityEngine;

[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/CustomGlobalFog")]
public class CustomGlobalFog : MonoBehaviour
{
	public enum BlendModes
	{
		Normal,
		Lighten,
		Screen,
		Overlay,
		SoftLight
	}

	public Shader shader;

	public BlendModes BlendMode;

	public Color FogColor;

	public float FogStrength;

	public float FogY;

	public float FogToplength;

	public float FogTopIntensity;

	public float FogMaxDistance;

	public float FogStart;

	public float DirectionDifferenceThreshold = 0.047f;

	public float FuncSoftness;

	public float FuncStart;

	private Material m__E000;

	private Mesh m__E001;

	private Material _E000
	{
		get
		{
			if (this.m__E000 == null)
			{
				this.m__E000 = new Material(shader);
				this.m__E000.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m__E000;
		}
	}

	private void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
		}
		else if (shader == null)
		{
			Debug.Log(_E914._E000(93727));
			base.enabled = false;
		}
		else if (!shader.isSupported)
		{
			base.enabled = false;
		}
	}

	private void OnEnable()
	{
		Camera component = GetComponent<Camera>();
		if (component.renderingPath != RenderingPath.DeferredShading)
		{
			component.depthTextureMode |= DepthTextureMode.DepthNormals;
		}
		this.m__E001 = _E002();
	}

	protected void OnDisable()
	{
		if ((bool)this.m__E000)
		{
			UnityEngine.Object.DestroyImmediate(this.m__E000);
		}
	}

	[ImageEffectOpaque]
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		FogToplength = Math.Max(FogToplength, 1E-13f);
		FuncStart = Math.Max(FuncStart, 1E-13f);
		Material material = this._E000;
		Camera component = GetComponent<Camera>();
		material.SetFloat(_E914._E000(93916), (float)BlendMode);
		Shader.SetGlobalMatrix(_E914._E000(93897), component.cameraToWorldMatrix);
		Shader.SetGlobalMatrix(_E914._E000(93881), component.projectionMatrix);
		Shader.SetGlobalFloat(_E914._E000(93861), FogMaxDistance);
		Shader.SetGlobalColor(_E914._E000(93868), FogColor);
		Shader.SetGlobalFloat(_E914._E000(93849), FogStrength);
		Shader.SetGlobalFloat(_E914._E000(93835), FogY);
		Shader.SetGlobalVector(_E914._E000(93836), new Vector4(FuncStart, FuncSoftness, FuncSoftness / FuncStart));
		Shader.SetGlobalVector(_E914._E000(94078), new Vector4(0f - FogToplength, 0.5f / FogToplength, FogTopIntensity, FuncSoftness * Mathf.Log(FuncSoftness / FuncStart)));
		Shader.SetGlobalFloat(_E914._E000(94061), FogStart);
		source.filterMode = FilterMode.Bilinear;
		_E001(source, destination, material);
	}

	private static void _E000(Camera _E000, out Vector3 _E001, out Vector3 _E002, out Vector3 _E003, out Vector3 _E004)
	{
		float farClipPlane = _E000.farClipPlane;
		Vector3 position = _E000.transform.position;
		_E001 = _E000.ViewportToWorldPoint(new Vector3(0f, 1f, farClipPlane)) - position;
		_E002 = _E000.ViewportToWorldPoint(new Vector3(1f, 1f, farClipPlane)) - position;
		_E003 = _E000.ViewportToWorldPoint(new Vector3(0f, 0f, farClipPlane)) - position;
		_E004 = _E000.ViewportToWorldPoint(new Vector3(1f, 0f, farClipPlane)) - position;
	}

	protected void CustomBlit(Camera cam, RenderTexture source, RenderTexture dest, Material fxMaterial, int passNr = 0)
	{
		RenderTexture.active = dest;
		fxMaterial.SetTexture(_E914._E000(20220), source);
		_E000(cam, out var v, out var v2, out var _E003, out var _E004);
		GL.PushMatrix();
		GL.LoadOrtho();
		fxMaterial.SetPass(passNr);
		GL.Begin(7);
		GL.MultiTexCoord(0, _E003);
		GL.Vertex3(0f, 0f, 0.1f);
		GL.MultiTexCoord(0, _E004);
		GL.Vertex3(1f, 0f, 0.1f);
		GL.MultiTexCoord(0, v2);
		GL.Vertex3(1f, 1f, 0.1f);
		GL.MultiTexCoord(0, v);
		GL.Vertex3(0f, 1f, 0.1f);
		GL.End();
		GL.PopMatrix();
	}

	private void _E001(RenderTexture _E000, RenderTexture _E001, Material _E002)
	{
		RenderTexture.active = _E001;
		_E002.SetTexture(_E914._E000(20220), _E000);
		_E002.SetPass(0);
		Graphics.DrawMeshNow(this.m__E001, Matrix4x4.identity);
	}

	private static Mesh _E002()
	{
		Vector3[] vertices = new Vector3[4]
		{
			new Vector3(-1f, -1f, -0.1f),
			new Vector3(-1f, 1f, -0.1f),
			new Vector3(1f, 1f, -0.1f),
			new Vector3(1f, -1f, -0.1f)
		};
		int[] triangles = new int[6] { 0, 2, 1, 0, 3, 2 };
		Mesh mesh = new Mesh();
		mesh.vertices = vertices;
		mesh.triangles = triangles;
		mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 2.1474836E+09f);
		Mesh mesh2 = mesh;
		mesh2.Optimize();
		return mesh2;
	}
}
