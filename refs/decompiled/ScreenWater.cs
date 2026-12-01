using System.Runtime.CompilerServices;
using UnityEngine;

[RequireComponent(typeof(Camera))]
[AddComponentMenu("Image Effects/ScreenWater")]
[DisallowMultipleComponent]
[ExecuteInEditMode]
public class ScreenWater : MonoBehaviour
{
	public Shader shaderRGB;

	public float _distortionCooldownTime = 2f;

	public Texture2D WaterFlows;

	public Texture2D WaterMask;

	public Texture2D WetScreen;

	public float Speed = 0.5f;

	public float InitialIntensity = 0.1f;

	private Material m__E000;

	private Transform m__E001;

	private DepthPhotograper _E002;

	private float _E003;

	private bool _E004;

	[CompilerGenerated]
	private float _E005;

	public float Intensity
	{
		[CompilerGenerated]
		get
		{
			return _E005;
		}
		[CompilerGenerated]
		set
		{
			_E005 = value;
		}
	}

	protected Material material
	{
		get
		{
			if (this.m__E000 == null)
			{
				this.m__E000 = new Material(shaderRGB);
				this.m__E000.hideFlags = HideFlags.HideAndDontSave;
			}
			return this.m__E000;
		}
	}

	protected void Start()
	{
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
		}
		else if (shaderRGB == null)
		{
			Debug.Log(_E914._E000(96691));
			base.enabled = false;
		}
		else if (!shaderRGB.isSupported)
		{
			base.enabled = false;
		}
	}

	public void _E000(Camera _E000, DepthPhotograper _E001)
	{
		this.m__E001 = _E000.transform;
		_E002 = _E001;
	}

	protected void OnDisable()
	{
		if ((bool)this.m__E000)
		{
			Object.DestroyImmediate(this.m__E000);
		}
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if (Intensity < Mathf.Epsilon || _E002 == null || this.m__E001 == null || !_E004)
		{
			Graphics.Blit(source, destination);
			return;
		}
		float num = _E002._E004(this.m__E001.position).y - this.m__E001.position.y;
		if (num >= 0f)
		{
			_E003 -= Time.deltaTime / _distortionCooldownTime;
		}
		else
		{
			_E003 += Time.deltaTime / _distortionCooldownTime;
		}
		_E003 = Mathf.Clamp01(_E003);
		Material material = this.material;
		material.SetTexture(_E914._E000(96650), WaterFlows);
		material.SetTexture(_E914._E000(97907), WaterMask);
		material.SetTexture(_E914._E000(97909), WetScreen);
		material.SetFloat(_E914._E000(97918), Speed);
		material.SetFloat(_E914._E000(97895), InitialIntensity * Intensity * _E003);
		Graphics.Blit(source, destination, material);
	}

	public void _E001(bool _E000)
	{
		_E004 = _E000;
	}
}
