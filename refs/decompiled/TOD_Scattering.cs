using System;
using UnityEngine;

[AddComponentMenu("Time of Day/Camera Scattering")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class TOD_Scattering : TOD_ImageEffect
{
	public bool Lighten;

	public Shader ScatteringShader;

	public Texture2D DitheringTexture;

	[Range(0f, 0.2f)]
	public float GlobalDensity = 0.001f;

	[Range(0f, 1f)]
	public float HeightFalloff = 0.001f;

	[Range(0.95f, 1f)]
	public float SunrizeGlow = 0.95f;

	public float ZeroLevel;

	private Material _E000;

	protected void OnEnable()
	{
		if (!ScatteringShader)
		{
			ScatteringShader = Shader.Find(_E914._E000(24363));
		}
		_E000 = CreateMaterial(ScatteringShader);
	}

	protected void OnDisable()
	{
		if ((bool)_E000)
		{
			UnityEngine.Object.DestroyImmediate(_E000);
		}
	}

	protected void OnPreCull()
	{
	}

	protected void OnPostRender()
	{
	}

	[ImageEffectOpaque]
	protected void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (!CheckSupport(needDepth: true, needHdr: true))
		{
			Graphics.Blit(source, destination);
			return;
		}
		sky.Components.Scattering = this;
		float nearClipPlane = cam.nearClipPlane;
		float farClipPlane = cam.farClipPlane;
		float fieldOfView = cam.fieldOfView;
		float aspect = cam.aspect;
		Vector3 position = cam.transform.position;
		Vector3 forward = cam.transform.forward;
		Vector3 right = cam.transform.right;
		Vector3 up = cam.transform.up;
		Matrix4x4 identity = Matrix4x4.identity;
		float num = fieldOfView * 0.5f;
		Vector3 vector = right * nearClipPlane * Mathf.Tan(num * ((float)Math.PI / 180f)) * aspect;
		Vector3 vector2 = up * nearClipPlane * Mathf.Tan(num * ((float)Math.PI / 180f));
		Vector3 vector3 = forward * nearClipPlane - vector + vector2;
		float num2 = vector3.magnitude * farClipPlane / nearClipPlane;
		vector3.Normalize();
		vector3 *= num2;
		Vector3 vector4 = forward * nearClipPlane + vector + vector2;
		vector4.Normalize();
		vector4 *= num2;
		Vector3 vector5 = forward * nearClipPlane + vector - vector2;
		vector5.Normalize();
		vector5 *= num2;
		Vector3 vector6 = forward * nearClipPlane - vector - vector2;
		vector6.Normalize();
		vector6 *= num2;
		identity.SetRow(0, vector3);
		identity.SetRow(1, vector4);
		identity.SetRow(2, vector5);
		identity.SetRow(3, vector6);
		_E000.SetMatrix(_E914._E000(24325), identity);
		_E000.SetTexture(_E914._E000(24571), DitheringTexture);
		Shader.SetGlobalVector(_E914._E000(16536), new Vector4(HeightFalloff, position.y - ZeroLevel, GlobalDensity, 0f));
		_E000.SetFloat(_E914._E000(24553), SunrizeGlow);
		if (Lighten)
		{
			_E000.EnableKeyword(_E914._E000(24532));
		}
		else
		{
			_E000.DisableKeyword(_E914._E000(24532));
		}
		CustomBlit(source, destination, _E000);
	}
}
