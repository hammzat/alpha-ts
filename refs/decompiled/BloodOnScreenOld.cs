using System;
using System.Collections.Generic;
using UnityEngine;

[Obsolete]
public sealed class BloodOnScreenOld : Posteffect
{
	[Serializable]
	public struct BloodData
	{
		public Texture DuDv;

		public Texture Blood;
	}

	[SerializeField]
	[Header("Blood")]
	private BloodData[] _bloodData;

	[SerializeField]
	private string _dudvPropertyName = _E914._E000(92650);

	[SerializeField]
	private string _bloodPropertyName = _E914._E000(93729);

	[SerializeField]
	private string _bloodAmountPropertyName = _E914._E000(92625);

	[SerializeField]
	private string _cutoutPropertyName = _E914._E000(93743);

	[SerializeField]
	[Range(0f, 1f)]
	private float _cutout;

	[SerializeField]
	[Range(0f, 1f)]
	private float _bloodTextureAmount = 0.5f;

	[Header("Refraction")]
	[Range(0f, 1f)]
	[SerializeField]
	private float _refraction = 0.022f;

	[SerializeField]
	private string _refractionPropertyName = _E914._E000(92613);

	[SerializeField]
	[Range(0f, 4f)]
	[Header("Downsampling")]
	private int _downsampling = 4;

	[HideInInspector]
	[Header("Color corection")]
	[SerializeField]
	public int Mode;

	[HideInInspector]
	[SerializeField]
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

	[HideInInspector]
	[SerializeField]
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

	[SerializeField]
	[HideInInspector]
	public float InputMaxB = 255f;

	[HideInInspector]
	[SerializeField]
	public float InputGammaB = 1f;

	[SerializeField]
	[HideInInspector]
	public float OutputMinL;

	[SerializeField]
	[HideInInspector]
	public float OutputMaxL = 255f;

	[SerializeField]
	[HideInInspector]
	public float OutputMinR;

	[HideInInspector]
	[SerializeField]
	public float OutputMaxR = 255f;

	[SerializeField]
	[HideInInspector]
	public float OutputMinG;

	[HideInInspector]
	[SerializeField]
	public float OutputMaxG = 255f;

	[SerializeField]
	[HideInInspector]
	public float OutputMinB;

	[HideInInspector]
	[SerializeField]
	public float OutputMaxB = 255f;

	private Dictionary<int, BloodData> m__E000;

	public float Cutout
	{
		get
		{
			return _cutout;
		}
		set
		{
			_cutout = Mathf.Clamp01(value);
		}
	}

	public int TextureSetsAmount => _bloodData.Length;

	protected override void Start()
	{
		base.Start();
		this.m__E000 = new Dictionary<int, BloodData>(_bloodData.Length);
		for (int i = 0; i < _bloodData.Length; i++)
		{
			this.m__E000.Add(i, _bloodData[i]);
		}
		_E000(0);
	}

	public void _E000(int _E000)
	{
		if (this.m__E000 == null)
		{
			this.m__E000 = new Dictionary<int, BloodData>(_bloodData.Length);
			for (int i = 0; i < _bloodData.Length; i++)
			{
				this.m__E000.Add(i, _bloodData[i]);
			}
		}
		_E000 = Mathf.Clamp(_E000, 0, this.m__E000.Count - 1);
		EffectMaterial.SetTexture(_dudvPropertyName, this.m__E000[_E000].DuDv);
		EffectMaterial.SetTexture(_bloodPropertyName, this.m__E000[_E000].Blood);
	}

	protected override void OnRenderImage(RenderTexture source, RenderTexture destanation)
	{
		if (Math.Abs(base.EffectAmount) < Mathf.Epsilon)
		{
			Graphics.Blit(source, destanation);
			return;
		}
		EffectMaterial.SetFloat(_refractionPropertyName, _refraction);
		EffectMaterial.SetFloat(EffectValueName, base.EffectAmount);
		EffectMaterial.SetFloat(_bloodAmountPropertyName, _bloodTextureAmount);
		EffectMaterial.SetFloat(_cutoutPropertyName, Cutout);
		if (Mode == 0)
		{
			EffectMaterial.SetVector(_E914._E000(93823), new Vector4(InputMinL / 255f, InputMinL / 255f, InputMinL / 255f, 1f));
			EffectMaterial.SetVector(_E914._E000(93797), new Vector4(InputMaxL / 255f, InputMaxL / 255f, InputMaxL / 255f, 1f));
			EffectMaterial.SetVector(_E914._E000(93779), new Vector4(InputGammaL, InputGammaL, InputGammaL, 1f));
			EffectMaterial.SetVector(_E914._E000(93791), new Vector4(OutputMinL / 255f, OutputMinL / 255f, OutputMinL / 255f, 1f));
			EffectMaterial.SetVector(_E914._E000(93764), new Vector4(OutputMaxL / 255f, OutputMaxL / 255f, OutputMaxL / 255f, 1f));
		}
		else
		{
			EffectMaterial.SetVector(_E914._E000(93823), new Vector4(InputMinR / 255f, InputMinG / 255f, InputMinB / 255f, 1f));
			EffectMaterial.SetVector(_E914._E000(93797), new Vector4(InputMaxR / 255f, InputMaxG / 255f, InputMaxB / 255f, 1f));
			EffectMaterial.SetVector(_E914._E000(93779), new Vector4(InputGammaR, InputGammaG, InputGammaB, 1f));
			EffectMaterial.SetVector(_E914._E000(93791), new Vector4(OutputMinR / 255f, OutputMinG / 255f, OutputMinB / 255f, 1f));
			EffectMaterial.SetVector(_E914._E000(93764), new Vector4(OutputMaxR / 255f, OutputMaxG / 255f, OutputMaxB / 255f, 1f));
		}
		RenderTexture temporary = RenderTexture.GetTemporary(512, 512, 0);
		RenderTexture temporary2 = RenderTexture.GetTemporary(256, 256, 0);
		Graphics.Blit(source, temporary);
		for (int i = 0; i < _downsampling; i++)
		{
			Graphics.Blit(temporary, temporary2);
			Graphics.Blit(temporary2, temporary);
		}
		EffectMaterial.SetTexture(_E914._E000(93745), temporary);
		Graphics.Blit(source, destanation, EffectMaterial);
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
	}
}
