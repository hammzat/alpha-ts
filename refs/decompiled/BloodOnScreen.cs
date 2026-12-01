using System;
using System.Runtime.CompilerServices;
using UnityEngine;

[DisallowMultipleComponent]
public class BloodOnScreen : MonoBehaviour
{
	public float BloodColorValue = 1f;

	public float Refraction = 0.022f;

	public int DownsamplingCount = 1;

	public float MaxBloodTime = 5f;

	public int InitialBloodDrops = 3;

	public Color BloodColor;

	public bool GenerateUniqueMaterials = true;

	public Shader BloodShader;

	public Material BlitMaterial;

	public Material FadeoutMat;

	public Material BloodDropMaterial;

	private Material m__E000;

	public string DudvPropertyName = _E914._E000(92650);

	public string BloodAmountPropertyName = _E914._E000(92625);

	public string RefractionPropertyName = _E914._E000(92613);

	public string FadeTimeProperty = _E914._E000(92593);

	public string BloodColorPropertyName = _E914._E000(92607);

	public string DropLifetimePropertyName = _E914._E000(92668);

	public int RenderTextureDimension;

	public bool DebugMode;

	private _E859 m__E001;

	private RenderTexture m__E002;

	public Vector2 StartScaleDimension = new Vector2(1.5f, 2.2f);

	public Vector2 EndScaleDimension = new Vector2(0.3f, 0.7f);

	public Vector2 DropCountRange = new Vector2(5f, 10f);

	public Vector2 MaxRayLength = new Vector2(0.15f, 0.4f);

	public Vector2 StartXdistribution = new Vector2(0f, 0.075f);

	public Vector2 StartYdistribution = new Vector2(0f, 0.075f);

	public Vector2 EndXdistribution = new Vector2(0.05f, 0.3f);

	public Vector2 EndYdistribution = new Vector2(0.05f, 0.3f);

	public Vector2 DropLifetimeDistribution = new Vector2(0.05f, 1f);

	public float OffGlassScaleMultiplier = 2.5f;

	public float OffGlassLifetimeMultiplier = 2f;

	public int OffGlassBlurPower = 30;

	private _E858 m__E003;

	public int Mode;

	[SerializeField]
	[HideInInspector]
	public float InputMinL;

	[HideInInspector]
	[SerializeField]
	public float InputMaxL = 255f;

	[HideInInspector]
	[SerializeField]
	public float InputGammaL = 1f;

	[SerializeField]
	[HideInInspector]
	public float InputMinR;

	[SerializeField]
	[HideInInspector]
	public float InputMaxR = 255f;

	[SerializeField]
	[HideInInspector]
	public float InputGammaR = 1f;

	[SerializeField]
	[HideInInspector]
	public float InputMinG;

	[SerializeField]
	[HideInInspector]
	public float InputMaxG = 255f;

	[SerializeField]
	[HideInInspector]
	public float InputGammaG = 1f;

	[HideInInspector]
	[SerializeField]
	public float InputMinB;

	[HideInInspector]
	[SerializeField]
	public float InputMaxB = 255f;

	[SerializeField]
	[HideInInspector]
	public float InputGammaB = 1f;

	[HideInInspector]
	[SerializeField]
	public float OutputMinL;

	[SerializeField]
	[HideInInspector]
	public float OutputMaxL = 255f;

	[SerializeField]
	[HideInInspector]
	public float OutputMinR;

	[SerializeField]
	[HideInInspector]
	public float OutputMaxR = 255f;

	[HideInInspector]
	[SerializeField]
	public float OutputMinG;

	[HideInInspector]
	[SerializeField]
	public float OutputMaxG = 255f;

	[HideInInspector]
	[SerializeField]
	public float OutputMinB;

	[HideInInspector]
	[SerializeField]
	public float OutputMaxB = 255f;

	private RenderTexture _E004;

	private bool _E005;

	private bool _E006;

	public void _E000(Vector3 _E000, float _E001)
	{
		if (this.m__E001 != null && !_E005)
		{
			this.m__E001._E000(_E000);
			_E005 = true;
		}
	}

	private void Awake()
	{
	}

	public void _E001(bool _E000)
	{
		_E006 = _E000;
		if (this.m__E003 != null)
		{
			this.m__E003._E004(_E000);
		}
		if (this.m__E001 != null)
		{
			this.m__E001._E001(_E000);
		}
	}

	public void Start()
	{
		this.m__E001 = new _E859(GetComponent<Camera>().aspect, RenderTextureDimension, BloodDropMaterial, DropLifetimeDistribution, OffGlassLifetimeMultiplier);
		this.m__E002 = new RenderTexture(Mathf.CeilToInt(Mathf.Pow(2f, RenderTextureDimension)), Mathf.CeilToInt(Mathf.Pow(2f, RenderTextureDimension)), 0);
		_E004 = new RenderTexture(this.m__E002.width, this.m__E002.height, 0);
		FadeoutMat.SetFloat(FadeTimeProperty, 1f);
		Graphics.Blit(this.m__E002, this.m__E002, FadeoutMat);
		FadeoutMat.SetFloat(FadeTimeProperty, Time.deltaTime / MaxBloodTime);
		_E859 obj = this.m__E001;
		obj.OnImageRendered = (Action<RenderTexture>)Delegate.Combine(obj.OnImageRendered, (Action<RenderTexture>)delegate(RenderTexture _E000)
		{
			BlitMaterial.SetTexture(_E914._E000(93753), this.m__E002);
			if (_E006)
			{
				Graphics.Blit(_E000, _E004, BlitMaterial);
				Graphics.Blit(_E004, this.m__E002);
			}
			else
			{
				RenderTexture temporary = RenderTexture.GetTemporary(this.m__E002.width, this.m__E002.height, 0);
				_E868._E000(_E000, temporary, 55f);
				Graphics.Blit(_E000, _E004, BlitMaterial);
				Graphics.Blit(_E004, this.m__E002);
				RenderTexture.ReleaseTemporary(temporary);
			}
			_E005 = false;
		});
		this.m__E003 = this.m__E001.DropPlacer;
		this.m__E001._E000 = InitialBloodDrops;
		this.m__E003._E000(StartScaleDimension, EndScaleDimension, DropCountRange, MaxRayLength, StartXdistribution, StartYdistribution, EndXdistribution, EndYdistribution, OffGlassScaleMultiplier);
		this.m__E001._E001(_E006);
		this.m__E003._E004(_E006);
		if (!SystemInfo.supportsImageEffects)
		{
			base.enabled = false;
			return;
		}
		if (BloodShader == null)
		{
			Debug.Log(_E914._E000(92587));
			base.enabled = false;
		}
		else if (!BloodShader.isSupported)
		{
			Debug.Log(BloodShader.name + _E914._E000(92553));
			base.enabled = false;
		}
		this.m__E000 = new Material(BloodShader)
		{
			hideFlags = HideFlags.HideAndDontSave
		};
	}

	protected void Update()
	{
		this.m__E001.Update();
		_E002();
	}

	private void _E002()
	{
		FadeoutMat.SetFloat(FadeTimeProperty, Time.deltaTime / MaxBloodTime);
		Graphics.Blit(this.m__E002, _E004, FadeoutMat);
		Graphics.Blit(_E004, this.m__E002);
	}

	protected void OnRenderImage(RenderTexture source, RenderTexture destanation)
	{
		this.m__E000.SetTexture(DudvPropertyName, this.m__E002);
		this.m__E000.SetFloat(RefractionPropertyName, Refraction);
		this.m__E000.SetFloat(BloodAmountPropertyName, BloodColorValue);
		this.m__E000.SetColor(BloodColorPropertyName, BloodColor);
		if (Mode == 0)
		{
			this.m__E000.SetVector(_E914._E000(93823), new Vector4(InputMinL / 255f, InputMinL / 255f, InputMinL / 255f, 1f));
			this.m__E000.SetVector(_E914._E000(93797), new Vector4(InputMaxL / 255f, InputMaxL / 255f, InputMaxL / 255f, 1f));
			this.m__E000.SetVector(_E914._E000(93779), new Vector4(InputGammaL, InputGammaL, InputGammaL, 1f));
			this.m__E000.SetVector(_E914._E000(93791), new Vector4(OutputMinL / 255f, OutputMinL / 255f, OutputMinL / 255f, 1f));
			this.m__E000.SetVector(_E914._E000(93764), new Vector4(OutputMaxL / 255f, OutputMaxL / 255f, OutputMaxL / 255f, 1f));
		}
		else
		{
			this.m__E000.SetVector(_E914._E000(93823), new Vector4(InputMinR / 255f, InputMinG / 255f, InputMinB / 255f, 1f));
			this.m__E000.SetVector(_E914._E000(93797), new Vector4(InputMaxR / 255f, InputMaxG / 255f, InputMaxB / 255f, 1f));
			this.m__E000.SetVector(_E914._E000(93779), new Vector4(InputGammaR, InputGammaG, InputGammaB, 1f));
			this.m__E000.SetVector(_E914._E000(93791), new Vector4(OutputMinR / 255f, OutputMinG / 255f, OutputMinB / 255f, 1f));
			this.m__E000.SetVector(_E914._E000(93764), new Vector4(OutputMaxR / 255f, OutputMaxG / 255f, OutputMaxB / 255f, 1f));
		}
		RenderTexture temporary = RenderTexture.GetTemporary(512, 512, 0);
		RenderTexture temporary2 = RenderTexture.GetTemporary(256, 256, 0);
		Graphics.Blit(source, temporary);
		for (int i = 0; i < DownsamplingCount; i++)
		{
			Graphics.Blit(temporary, temporary2);
			Graphics.Blit(temporary2, temporary);
		}
		this.m__E000.SetTexture(_E914._E000(93745), temporary);
		Graphics.Blit(source, destanation, this.m__E000);
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
	}

	[CompilerGenerated]
	private void _E003(RenderTexture _E000)
	{
		BlitMaterial.SetTexture(_E914._E000(93753), this.m__E002);
		if (_E006)
		{
			Graphics.Blit(_E000, _E004, BlitMaterial);
			Graphics.Blit(_E004, this.m__E002);
		}
		else
		{
			RenderTexture temporary = RenderTexture.GetTemporary(this.m__E002.width, this.m__E002.height, 0);
			_E868._E000(_E000, temporary, 55f);
			Graphics.Blit(_E000, _E004, BlitMaterial);
			Graphics.Blit(_E004, this.m__E002);
			RenderTexture.ReleaseTemporary(temporary);
		}
		_E005 = false;
	}
}
