using System;
using UnityEngine;

[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class UltimateBloom : MonoBehaviour
{
	public enum BloomQualityPreset
	{
		Optimized,
		Standard,
		HighVisuals,
		Custom
	}

	public enum BloomSamplingQuality
	{
		VerySmallKernel,
		SmallKernel,
		MediumKernel,
		LargeKernel,
		LargerKernel,
		VeryLargeKernel
	}

	public enum BloomScreenBlendMode
	{
		Screen,
		Add
	}

	public enum HDRBloomMode
	{
		Auto,
		On,
		Off
	}

	public enum BlurSampleCount
	{
		Nine,
		Seventeen,
		Thirteen,
		TwentyThree,
		TwentySeven,
		ThrirtyOne,
		NineCurve,
		FourSimple
	}

	public enum FlareRendering
	{
		Sharp,
		Blurred,
		MoreBlurred
	}

	public enum SimpleSampleCount
	{
		Four,
		Nine,
		FourCurve,
		ThirteenTemporal,
		ThirteenTemporalCurve
	}

	public enum FlareType
	{
		Single,
		Double
	}

	public enum BloomIntensityManagement
	{
		FilmicCurve,
		Threshold
	}

	private enum FlareStripeType
	{
		Anamorphic,
		Star,
		DiagonalUpright,
		DiagonalUpleft
	}

	public enum AnamorphicDirection
	{
		Horizontal,
		Vertical
	}

	public enum BokehFlareQuality
	{
		Low,
		Medium,
		High,
		VeryHigh
	}

	public enum BlendMode
	{
		ADD,
		SCREEN
	}

	public enum SamplingMode
	{
		Fixed,
		HeightRelative
	}

	public enum FlareBlurQuality
	{
		Fast,
		Normal,
		High
	}

	public enum FlarePresets
	{
		ChoosePreset,
		GhostFast,
		Ghost1,
		Ghost2,
		Ghost3,
		Bokeh1,
		Bokeh2,
		Bokeh3
	}

	private delegate void _E5E3(RenderTexture _E000, RenderTexture _E001, float _E002, float _E003, RenderTexture _E004, BlurSampleCount _E005, Color _E006, float _E007);

	public float m_SamplingMinHeight = 400f;

	public float[] m_ResSamplingPixelCount = new float[6];

	public SamplingMode m_SamplingMode;

	public BlendMode m_BlendMode;

	public float m_ScreenMaxIntensity;

	public BloomQualityPreset m_QualityPreset;

	public HDRBloomMode m_HDR;

	public BloomScreenBlendMode m_ScreenBlendMode = BloomScreenBlendMode.Add;

	public float m_BloomIntensity = 1f;

	public float m_BloomThreshhold = 0.5f;

	public Color m_BloomThreshholdColor = Color.white;

	public int m_DownscaleCount = 5;

	public BloomIntensityManagement m_IntensityManagement;

	public float[] m_BloomIntensities;

	public Color[] m_BloomColors;

	public bool[] m_BloomUsages;

	[SerializeField]
	public DeluxeFilmicCurve m_BloomCurve = new DeluxeFilmicCurve();

	private int m__E000 = 5;

	public bool m_UseLensFlare;

	public float m_FlareTreshold = 0.8f;

	public float m_FlareIntensity = 0.25f;

	public Color m_FlareTint0 = new Color(0.5372549f, 0.32156864f, 0f);

	public Color m_FlareTint1 = new Color(0f, 21f / 85f, 42f / 85f);

	public Color m_FlareTint2 = new Color(24f / 85f, 0.5921569f, 0f);

	public Color m_FlareTint3 = new Color(38f / 85f, 7f / 51f, 0f);

	public Color m_FlareTint4 = new Color(0.47843137f, 0.34509805f, 0f);

	public Color m_FlareTint5 = new Color(0.5372549f, 0.2784314f, 0f);

	public Color m_FlareTint6 = new Color(0.38039216f, 0.54509807f, 0f);

	public Color m_FlareTint7 = new Color(8f / 51f, 0.5568628f, 0f);

	public float m_FlareGlobalScale = 1f;

	public Vector4 m_FlareScales = new Vector4(1f, 0.6f, 0.5f, 0.4f);

	public Vector4 m_FlareScalesNear = new Vector4(1f, 0.8f, 0.6f, 0.5f);

	public Texture2D m_FlareMask;

	public FlareRendering m_FlareRendering = FlareRendering.Blurred;

	public FlareType m_FlareType = FlareType.Double;

	public Texture2D m_FlareShape;

	public FlareBlurQuality m_FlareBlurQuality = FlareBlurQuality.High;

	private _E5E1 m__E001;

	private Mesh[] m__E002;

	public bool m_UseBokehFlare;

	public float m_BokehScale = 0.4f;

	public BokehFlareQuality m_BokehFlareQuality = BokehFlareQuality.Medium;

	public bool m_UseAnamorphicFlare;

	public float m_AnamorphicFlareTreshold = 0.8f;

	public float m_AnamorphicFlareIntensity = 1f;

	public int m_AnamorphicDownscaleCount = 3;

	public int m_AnamorphicBlurPass = 2;

	private int m__E003;

	private RenderTexture[] m__E004;

	public float[] m_AnamorphicBloomIntensities;

	public Color[] m_AnamorphicBloomColors;

	public bool[] m_AnamorphicBloomUsages;

	public bool m_AnamorphicSmallVerticalBlur = true;

	public AnamorphicDirection m_AnamorphicDirection;

	public float m_AnamorphicScale = 3f;

	public bool m_UseStarFlare;

	public float m_StarFlareTreshol = 0.8f;

	public float m_StarFlareIntensity = 1f;

	public float m_StarScale = 2f;

	public int m_StarDownscaleCount = 3;

	public int m_StarBlurPass = 2;

	private int m__E005;

	private RenderTexture[] m__E006;

	public float[] m_StarBloomIntensities;

	public Color[] m_StarBloomColors;

	public bool[] m_StarBloomUsages;

	public bool m_UseLensDust;

	public float m_DustIntensity = 1f;

	public Texture2D m_DustTexture;

	public float m_DirtLightIntensity = 5f;

	public BloomSamplingQuality m_DownsamplingQuality;

	public BloomSamplingQuality m_UpsamplingQuality;

	public bool m_TemporalStableDownsampling = true;

	public bool m_InvertImage;

	private Material m__E007;

	private Shader m__E008;

	private Material m__E009;

	private Shader m__E00A;

	private Material m__E00B;

	private Shader m__E00C;

	private Material m__E00D;

	private Shader m__E00E;

	private Material m__E00F;

	private Shader m__E010;

	private Material m__E011;

	private Shader m__E012;

	private Material m__E013;

	private Shader m__E014;

	public bool m_DirectDownSample;

	public bool m_DirectUpsample;

	public bool m_UiShowBloomScales;

	public bool m_UiShowAnamorphicBloomScales;

	public bool m_UiShowStarBloomScales;

	public bool m_UiShowHeightSampling;

	public bool m_UiShowBloomSettings;

	public bool m_UiShowSampling;

	public bool m_UiShowIntensity;

	public bool m_UiShowOptimizations;

	public bool m_UiShowLensDirt;

	public bool m_UiShowLensFlare;

	public bool m_UiShowAnamorphic;

	public bool m_UiShowStar;

	private RenderTexture[] m__E015;

	private RenderTexture[] m__E016;

	private RenderTextureFormat m__E017;

	private bool[] m__E018;

	private RenderTexture _E019;

	private void _E000(Material _E000)
	{
		if ((bool)_E000)
		{
			UnityEngine.Object.DestroyImmediate(_E000);
			_E000 = null;
		}
	}

	private void _E001(ref Material _E000, ref Shader _E001, string _E002)
	{
		if (!(_E001 != null))
		{
			_E001 = Shader.Find(_E002);
			if (_E001 == null)
			{
				Debug.LogError(_E914._E000(62673) + _E002);
			}
			else if (!_E001.isSupported)
			{
				Debug.LogError(_E914._E000(62662) + _E002 + _E914._E000(62654));
			}
			else
			{
				_E000 = _E003(_E001);
			}
		}
	}

	public void _E002()
	{
		int num = 8;
		if (m_BloomIntensities == null || m_BloomIntensities.Length < num)
		{
			m_BloomIntensities = new float[num];
			for (int i = 0; i < 8; i++)
			{
				m_BloomIntensities[i] = 1f;
			}
		}
		if (m_BloomColors == null || m_BloomColors.Length < num)
		{
			m_BloomColors = new Color[num];
			for (int j = 0; j < 8; j++)
			{
				ref Color reference = ref m_BloomColors[j];
				reference = Color.white;
			}
		}
		if (m_BloomUsages == null || m_BloomUsages.Length < num)
		{
			m_BloomUsages = new bool[num];
			for (int k = 0; k < 8; k++)
			{
				m_BloomUsages[k] = true;
			}
		}
		if (m_AnamorphicBloomIntensities == null || m_AnamorphicBloomIntensities.Length < num)
		{
			m_AnamorphicBloomIntensities = new float[num];
			for (int l = 0; l < 8; l++)
			{
				m_AnamorphicBloomIntensities[l] = 1f;
			}
		}
		if (m_AnamorphicBloomColors == null || m_AnamorphicBloomColors.Length < num)
		{
			m_AnamorphicBloomColors = new Color[num];
			for (int m = 0; m < 8; m++)
			{
				ref Color reference2 = ref m_AnamorphicBloomColors[m];
				reference2 = Color.white;
			}
		}
		if (m_AnamorphicBloomUsages == null || m_AnamorphicBloomUsages.Length < num)
		{
			m_AnamorphicBloomUsages = new bool[num];
			for (int n = 0; n < 8; n++)
			{
				m_AnamorphicBloomUsages[n] = true;
			}
		}
		if (m_StarBloomIntensities == null || m_StarBloomIntensities.Length < num)
		{
			m_StarBloomIntensities = new float[num];
			for (int num2 = 0; num2 < 8; num2++)
			{
				m_StarBloomIntensities[num2] = 1f;
			}
		}
		if (m_StarBloomColors == null || m_StarBloomColors.Length < num)
		{
			m_StarBloomColors = new Color[num];
			for (int num3 = 0; num3 < 8; num3++)
			{
				ref Color reference3 = ref m_StarBloomColors[num3];
				reference3 = Color.white;
			}
		}
		if (m_StarBloomUsages == null || m_StarBloomUsages.Length < num)
		{
			m_StarBloomUsages = new bool[num];
			for (int num4 = 0; num4 < 8; num4++)
			{
				m_StarBloomUsages[num4] = true;
			}
		}
		if (this.m__E001 == null && m_FlareShape != null && m_UseBokehFlare)
		{
			if (this.m__E001 != null)
			{
				this.m__E001._E002(ref this.m__E002);
			}
			this.m__E001 = new _E5E1();
		}
		if (this.m__E009 == null)
		{
			this.m__E015 = new RenderTexture[_E005()];
			this.m__E016 = new RenderTexture[m_DownscaleCount];
			this.m__E004 = new RenderTexture[m_AnamorphicDownscaleCount];
			this.m__E006 = new RenderTexture[m_StarDownscaleCount];
		}
		string text = ((m_FlareType != FlareType.Single) ? _E914._E000(62825) : _E914._E000(62605));
		_E001(ref this.m__E007, ref this.m__E008, text);
		_E001(ref this.m__E009, ref this.m__E00A, _E914._E000(62789));
		_E001(ref this.m__E00D, ref this.m__E00E, _E914._E000(62780));
		_E001(ref this.m__E00F, ref this.m__E010, _E914._E000(62749));
		_E001(ref this.m__E011, ref this.m__E012, _E914._E000(62971));
		_E001(ref this.m__E013, ref this.m__E014, _E914._E000(62928));
		bool flag = m_UseLensDust || m_UseLensFlare || m_UseAnamorphicFlare || m_UseStarFlare;
		string text2 = _E914._E000(62926);
		if (flag)
		{
			text2 = _E914._E000(62889);
		}
		_E001(ref this.m__E00B, ref this.m__E00C, text2);
	}

	private Material _E003(Shader _E000)
	{
		if (!_E000)
		{
			return null;
		}
		Material material = new Material(_E000);
		material.hideFlags = HideFlags.HideAndDontSave;
		return material;
	}

	private void OnDisable()
	{
		_E004();
		if (this.m__E001 != null)
		{
			this.m__E001._E002(ref this.m__E002);
			this.m__E001 = null;
		}
	}

	public void _E004()
	{
		_E000(this.m__E007);
		this.m__E007 = null;
		this.m__E008 = null;
		_E000(this.m__E009);
		this.m__E009 = null;
		this.m__E00A = null;
		_E000(this.m__E00B);
		this.m__E00B = null;
		this.m__E00C = null;
		_E000(this.m__E00D);
		this.m__E00D = null;
		this.m__E00E = null;
		_E000(this.m__E013);
		this.m__E013 = null;
		this.m__E014 = null;
		_E000(this.m__E00F);
		this.m__E00F = null;
		this.m__E010 = null;
		_E000(this.m__E011);
		this.m__E011 = null;
		this.m__E012 = null;
	}

	private int _E005()
	{
		int a = Mathf.Max(m_DownscaleCount, m_UseAnamorphicFlare ? m_AnamorphicDownscaleCount : 0);
		a = Mathf.Max(a, m_UseLensFlare ? (_E007() + 1) : 0);
		return Mathf.Max(a, m_UseStarFlare ? m_StarDownscaleCount : 0);
	}

	private void _E006()
	{
		if (this.m__E018 == null)
		{
			this.m__E018 = new bool[this.m__E015.Length];
		}
		if (this.m__E018.Length != this.m__E015.Length)
		{
			this.m__E018 = new bool[this.m__E015.Length];
		}
		for (int i = 0; i < this.m__E018.Length; i++)
		{
			this.m__E018[i] = false;
		}
		for (int j = 0; j < this.m__E018.Length; j++)
		{
			this.m__E018[j] = m_BloomUsages[j] || this.m__E018[j];
		}
		if (m_UseAnamorphicFlare)
		{
			for (int k = 0; k < this.m__E018.Length; k++)
			{
				this.m__E018[k] = m_AnamorphicBloomUsages[k] || this.m__E018[k];
			}
		}
		if (m_UseStarFlare)
		{
			for (int l = 0; l < this.m__E018.Length; l++)
			{
				this.m__E018[l] = m_StarBloomUsages[l] || this.m__E018[l];
			}
		}
	}

	private int _E007()
	{
		if (m_UseBokehFlare && m_FlareShape != null)
		{
			if (m_BokehFlareQuality == BokehFlareQuality.VeryHigh)
			{
				return 1;
			}
			if (m_BokehFlareQuality == BokehFlareQuality.High)
			{
				return 2;
			}
			if (m_BokehFlareQuality == BokehFlareQuality.Medium)
			{
				return 3;
			}
			if (m_BokehFlareQuality == BokehFlareQuality.Low)
			{
				return 4;
			}
		}
		return 0;
	}

	private BlurSampleCount _E008()
	{
		if (m_SamplingMode == SamplingMode.Fixed)
		{
			BlurSampleCount result = BlurSampleCount.ThrirtyOne;
			if (m_UpsamplingQuality == BloomSamplingQuality.VerySmallKernel)
			{
				result = BlurSampleCount.Nine;
			}
			else if (m_UpsamplingQuality == BloomSamplingQuality.SmallKernel)
			{
				result = BlurSampleCount.Thirteen;
			}
			else if (m_UpsamplingQuality == BloomSamplingQuality.MediumKernel)
			{
				result = BlurSampleCount.Seventeen;
			}
			else if (m_UpsamplingQuality == BloomSamplingQuality.LargeKernel)
			{
				result = BlurSampleCount.TwentyThree;
			}
			else if (m_UpsamplingQuality == BloomSamplingQuality.LargerKernel)
			{
				result = BlurSampleCount.TwentySeven;
			}
			return result;
		}
		float num = Screen.height;
		int num2 = 0;
		float num3 = float.MaxValue;
		for (int i = 0; i < m_ResSamplingPixelCount.Length; i++)
		{
			float num4 = Math.Abs(num - m_ResSamplingPixelCount[i]);
			if (num4 < num3)
			{
				num3 = num4;
				num2 = i;
			}
		}
		return num2 switch
		{
			0 => BlurSampleCount.Nine, 
			1 => BlurSampleCount.Thirteen, 
			2 => BlurSampleCount.Seventeen, 
			3 => BlurSampleCount.TwentyThree, 
			4 => BlurSampleCount.TwentySeven, 
			_ => BlurSampleCount.ThrirtyOne, 
		};
	}

	public void _E009()
	{
		float num = m_SamplingMinHeight;
		float num2 = 9f;
		for (int i = 0; i < m_ResSamplingPixelCount.Length; i++)
		{
			m_ResSamplingPixelCount[i] = num;
			float num3 = num2 + 4f;
			float num4 = num3 / num2;
			num *= num4;
			num2 = num3;
		}
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		bool flag = false;
		flag = ((m_HDR != HDRBloomMode.Auto) ? (m_HDR == HDRBloomMode.On) : (source.format == RenderTextureFormat.ARGBHalf && GetComponent<Camera>().hdr));
		this.m__E017 = ((!flag) ? RenderTextureFormat.Default : RenderTextureFormat.ARGBHalf);
		if (this.m__E015 != null && this.m__E015.Length != _E005())
		{
			OnDisable();
		}
		if (this.m__E000 != m_DownscaleCount || this.m__E003 != m_AnamorphicDownscaleCount || this.m__E005 != m_StarDownscaleCount)
		{
			OnDisable();
		}
		this.m__E000 = m_DownscaleCount;
		this.m__E003 = m_AnamorphicDownscaleCount;
		this.m__E005 = m_StarDownscaleCount;
		_E002();
		if (m_DirectDownSample || m_DirectUpsample)
		{
			_E006();
		}
		bool flag2 = false;
		if (m_SamplingMode == SamplingMode.HeightRelative)
		{
			_E009();
		}
		RenderTexture temporary = RenderTexture.GetTemporary(source.width, source.height, 0, this.m__E017);
		temporary.filterMode = FilterMode.Bilinear;
		if (m_IntensityManagement == BloomIntensityManagement.Threshold)
		{
			_E00F(source, temporary, m_BloomThreshhold * m_BloomThreshholdColor);
		}
		else
		{
			m_BloomCurve._E007();
			Graphics.Blit(source, temporary);
		}
		if (m_IntensityManagement == BloomIntensityManagement.Threshold)
		{
			_E00E(temporary, this.m__E015, null, flag);
		}
		else
		{
			_E00E(temporary, this.m__E015, m_BloomCurve, flag);
		}
		BlurSampleCount blurSampleCount = _E008();
		_E00D(this.m__E015, this.m__E016, source.width, source.height, blurSampleCount);
		Texture texture = Texture2D.blackTexture;
		RenderTexture renderTexture = null;
		if (m_UseLensFlare)
		{
			int num = _E007();
			int num2 = source.width / (int)Mathf.Pow(2f, num);
			int num3 = source.height / (int)Mathf.Pow(2f, num);
			if (m_FlareShape != null && m_UseBokehFlare)
			{
				float num4 = 15f;
				if (m_BokehFlareQuality == BokehFlareQuality.Medium)
				{
					num4 *= 2f;
				}
				if (m_BokehFlareQuality == BokehFlareQuality.High)
				{
					num4 *= 4f;
				}
				if (m_BokehFlareQuality == BokehFlareQuality.VeryHigh)
				{
					num4 *= 8f;
				}
				num4 *= m_BokehScale;
				this.m__E001._E004(this.m__E013);
				this.m__E001._E000(num2, num3, 1f / (float)num2 * num4, 1f / (float)num3 * num4, ref this.m__E002);
				this.m__E001._E003(m_FlareShape);
				renderTexture = RenderTexture.GetTemporary(source.width / 4, source.height / 4, 0, this.m__E017);
				int num5 = num;
				RenderTexture temporary2 = RenderTexture.GetTemporary(source.width / (int)Mathf.Pow(2f, num5 + 1), source.height / (int)Mathf.Pow(2f, num5 + 1), 0, this.m__E017);
				_E00F(this.m__E015[num], temporary2, m_FlareTreshold * Vector4.one);
				this.m__E001._E005(temporary2, renderTexture, (!m_UseBokehFlare) ? m_FlareIntensity : 1f, ref this.m__E002);
				RenderTexture.ReleaseTemporary(temporary2);
				RenderTexture temporary3 = RenderTexture.GetTemporary(renderTexture.width, renderTexture.height, 0, this.m__E017);
				this.m__E00F.SetTexture(_E914._E000(35443), m_FlareMask);
				Graphics.Blit(renderTexture, temporary3, this.m__E00F, 0);
				RenderTexture.ReleaseTemporary(renderTexture);
				renderTexture = null;
				_E00C(temporary3, source, ref texture);
				RenderTexture.ReleaseTemporary(temporary3);
			}
			else
			{
				int num6 = _E007();
				RenderTexture renderTexture2 = this.m__E015[num6];
				RenderTexture temporary4 = RenderTexture.GetTemporary(renderTexture2.width, renderTexture2.height, 0, this.m__E017);
				_E010(this.m__E015[num6], temporary4, m_FlareTreshold * Vector4.one, m_FlareMask);
				_E00C(temporary4, source, ref texture);
				RenderTexture.ReleaseTemporary(temporary4);
			}
		}
		if (!m_UseLensFlare && this.m__E001 != null)
		{
			this.m__E001._E002(ref this.m__E002);
		}
		if (m_UseAnamorphicFlare)
		{
			RenderTexture renderTexture3 = _E00B(this.m__E015, blurSampleCount, source.width, source.height, FlareStripeType.Anamorphic);
			if (renderTexture3 != null)
			{
				if (m_UseLensFlare)
				{
					_E015(renderTexture3, (RenderTexture)texture, 1f);
					RenderTexture.ReleaseTemporary(renderTexture3);
				}
				else
				{
					texture = renderTexture3;
				}
			}
		}
		if (m_UseStarFlare)
		{
			RenderTexture renderTexture4 = null;
			if (m_StarBlurPass == 1)
			{
				renderTexture4 = _E00B(this.m__E015, blurSampleCount, source.width, source.height, FlareStripeType.Star);
				if (renderTexture4 != null)
				{
					if (m_UseLensFlare || m_UseAnamorphicFlare)
					{
						_E015(renderTexture4, (RenderTexture)texture, m_StarFlareIntensity);
					}
					else
					{
						texture = RenderTexture.GetTemporary(source.width, source.height, 0, this.m__E017);
						_E016(renderTexture4, (RenderTexture)texture, m_StarFlareIntensity);
					}
					RenderTexture.ReleaseTemporary(renderTexture4);
				}
			}
			else if (m_UseLensFlare || m_UseAnamorphicFlare)
			{
				renderTexture4 = _E00B(this.m__E015, blurSampleCount, source.width, source.height, FlareStripeType.DiagonalUpright);
				if (renderTexture4 != null)
				{
					_E015(renderTexture4, (RenderTexture)texture, m_StarFlareIntensity);
					RenderTexture.ReleaseTemporary(renderTexture4);
					renderTexture4 = _E00B(this.m__E015, blurSampleCount, source.width, source.height, FlareStripeType.DiagonalUpleft);
					_E015(renderTexture4, (RenderTexture)texture, m_StarFlareIntensity);
					RenderTexture.ReleaseTemporary(renderTexture4);
				}
			}
			else
			{
				renderTexture4 = _E00B(this.m__E015, blurSampleCount, source.width, source.height, FlareStripeType.DiagonalUpleft);
				if (renderTexture4 != null)
				{
					RenderTexture renderTexture5 = _E00B(this.m__E015, blurSampleCount, source.width, source.height, FlareStripeType.DiagonalUpright);
					_E017(renderTexture5, renderTexture4, m_StarFlareIntensity, m_StarFlareIntensity);
					RenderTexture.ReleaseTemporary(renderTexture5);
					texture = renderTexture4;
				}
			}
		}
		if (m_DirectDownSample)
		{
			for (int i = 0; i < this.m__E015.Length; i++)
			{
				if (this.m__E018[i])
				{
					RenderTexture.ReleaseTemporary(this.m__E015[i]);
				}
			}
		}
		else
		{
			for (int j = 0; j < this.m__E015.Length; j++)
			{
				RenderTexture.ReleaseTemporary(this.m__E015[j]);
			}
		}
		this.m__E00B.SetFloat(_E914._E000(62500), m_BloomIntensity);
		this.m__E00B.SetFloat(_E914._E000(35450), m_FlareIntensity);
		this.m__E00B.SetTexture(_E914._E000(22781), source);
		this.m__E00B.SetTexture(_E914._E000(35434), texture);
		this.m__E00B.SetTexture(_E914._E000(35412), (!m_UseLensDust) ? Texture2D.whiteTexture : m_DustTexture);
		this.m__E00B.SetTexture(_E914._E000(35403), temporary);
		if (m_UseLensDust)
		{
			this.m__E00B.SetFloat(_E914._E000(64783), m_DustIntensity);
			this.m__E00B.SetFloat(_E914._E000(35380), m_DirtLightIntensity);
		}
		else
		{
			this.m__E00B.SetFloat(_E914._E000(64783), 1f);
			this.m__E00B.SetFloat(_E914._E000(35380), 0f);
		}
		if (m_BlendMode == BlendMode.SCREEN)
		{
			this.m__E00B.SetFloat(_E914._E000(35368), m_ScreenMaxIntensity);
		}
		if (m_InvertImage)
		{
			Graphics.Blit(_E019, destination, this.m__E00B, 1);
		}
		else
		{
			Graphics.Blit(_E019, destination, this.m__E00B, 0);
		}
		for (int k = 0; k < this.m__E016.Length; k++)
		{
			if (this.m__E016[k] != null)
			{
				RenderTexture.ReleaseTemporary(this.m__E016[k]);
			}
		}
		if (flag2)
		{
			Graphics.Blit(renderTexture, destination);
		}
		if ((m_UseLensFlare || m_UseAnamorphicFlare || m_UseStarFlare) && texture != null && texture is RenderTexture)
		{
			RenderTexture.ReleaseTemporary((RenderTexture)texture);
		}
		RenderTexture.ReleaseTemporary(temporary);
		if (m_FlareShape != null && m_UseBokehFlare && renderTexture != null)
		{
			RenderTexture.ReleaseTemporary(renderTexture);
		}
	}

	private RenderTexture _E00A(RenderTexture[] _E000, BlurSampleCount _E001, int _E002, int _E003)
	{
		for (int num = this.m__E006.Length - 1; num >= 0; num--)
		{
			this.m__E006[num] = RenderTexture.GetTemporary(_E002 / (int)Mathf.Pow(2f, num), _E003 / (int)Mathf.Pow(2f, num), 0, this.m__E017);
			this.m__E006[num].filterMode = FilterMode.Bilinear;
			float num2 = 1f / (float)_E000[num].width;
			float num3 = 1f / (float)_E000[num].height;
			if (num < m_StarDownscaleCount - 1)
			{
				_E013(_E000[num], this.m__E006[num], num2 * m_StarScale, num3 * m_StarScale, this.m__E006[num + 1], _E001, Color.white, 1f);
			}
			else
			{
				_E013(_E000[num], this.m__E006[num], num2 * m_StarScale, num3 * m_StarScale, null, _E001, Color.white, 1f);
			}
		}
		for (int i = 1; i < this.m__E006.Length; i++)
		{
			if (this.m__E006[i] != null)
			{
				RenderTexture.ReleaseTemporary(this.m__E006[i]);
			}
		}
		return this.m__E006[0];
	}

	private RenderTexture _E00B(RenderTexture[] _E000, BlurSampleCount _E001, int _E002, int _E003, FlareStripeType _E004)
	{
		RenderTexture[] array = this.m__E004;
		bool[] array2 = m_AnamorphicBloomUsages;
		float[] array3 = m_AnamorphicBloomIntensities;
		Color[] array4 = m_AnamorphicBloomColors;
		bool flag = m_AnamorphicSmallVerticalBlur;
		float num = m_AnamorphicBlurPass;
		float num2 = m_AnamorphicScale;
		float num3 = m_AnamorphicFlareIntensity;
		float num4 = 1f;
		float num5 = 0f;
		if (m_AnamorphicDirection == AnamorphicDirection.Vertical)
		{
			num4 = 0f;
			num5 = 1f;
		}
		if (_E004 != FlareStripeType.Anamorphic)
		{
			array = this.m__E006;
			array2 = m_StarBloomUsages;
			array3 = m_StarBloomIntensities;
			array4 = m_StarBloomColors;
			flag = false;
			num = m_StarBlurPass;
			num2 = m_StarScale;
			num3 = m_StarFlareIntensity;
			num5 = ((_E004 != FlareStripeType.DiagonalUpleft) ? 1f : (-1f));
		}
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = null;
		}
		RenderTexture renderTexture = null;
		for (int num6 = array.Length - 1; num6 >= 0; num6--)
		{
			if ((!(_E000[num6] == null) || !m_DirectUpsample) && (array2[num6] || !m_DirectUpsample))
			{
				array[num6] = RenderTexture.GetTemporary(_E002 / (int)Mathf.Pow(2f, num6), _E003 / (int)Mathf.Pow(2f, num6), 0, this.m__E017);
				array[num6].filterMode = FilterMode.Bilinear;
				float num7 = 1f / (float)array[num6].width;
				float num8 = 1f / (float)array[num6].height;
				RenderTexture renderTexture2 = _E000[num6];
				RenderTexture renderTexture3 = array[num6];
				if (!array2[num6])
				{
					if (renderTexture != null)
					{
						if (flag)
						{
							_E012(renderTexture, renderTexture3, (m_AnamorphicDirection != AnamorphicDirection.Vertical) ? 0f : num7, (m_AnamorphicDirection != AnamorphicDirection.Horizontal) ? 0f : num8, null, BlurSampleCount.FourSimple, Color.white, 1f);
						}
						else
						{
							Graphics.Blit(renderTexture, renderTexture3);
						}
					}
					else
					{
						Graphics.Blit(Texture2D.blackTexture, renderTexture3);
					}
					renderTexture = array[num6];
				}
				else
				{
					RenderTexture renderTexture4 = null;
					if (flag && renderTexture != null)
					{
						renderTexture4 = RenderTexture.GetTemporary(renderTexture3.width, renderTexture3.height, 0, this.m__E017);
						_E012(renderTexture, renderTexture4, (m_AnamorphicDirection != AnamorphicDirection.Vertical) ? 0f : num7, (m_AnamorphicDirection != AnamorphicDirection.Horizontal) ? 0f : num8, null, BlurSampleCount.FourSimple, Color.white, 1f);
						renderTexture = renderTexture4;
					}
					if (num == 1f)
					{
						if (_E004 != FlareStripeType.Anamorphic)
						{
							_E013(renderTexture2, renderTexture3, num7 * num2 * num4, num8 * num2 * num5, renderTexture, _E001, array4[num6], array3[num6] * num3);
						}
						else
						{
							_E012(renderTexture2, renderTexture3, num7 * num2 * num4, num8 * num2 * num5, renderTexture, _E001, array4[num6], array3[num6] * num3);
						}
					}
					else
					{
						RenderTexture temporary = RenderTexture.GetTemporary(renderTexture3.width, renderTexture3.height, 0, this.m__E017);
						bool flag2 = false;
						for (int j = 0; (float)j < num; j++)
						{
							RenderTexture renderTexture5 = (((float)j != num - 1f) ? null : renderTexture);
							if (j == 0)
							{
								if (_E004 != FlareStripeType.Anamorphic)
								{
									_E013(renderTexture2, temporary, num7 * num2 * num4, num8 * num2 * num5, renderTexture5, _E001, array4[num6], array3[num6] * num3);
								}
								else
								{
									_E012(renderTexture2, temporary, num7 * num2 * num4, num8 * num2 * num5, renderTexture5, _E001, array4[num6], array3[num6] * num3);
								}
								continue;
							}
							num7 = 1f / (float)renderTexture3.width;
							num8 = 1f / (float)renderTexture3.height;
							if (j % 2 == 1)
							{
								if (_E004 != FlareStripeType.Anamorphic)
								{
									_E013(temporary, renderTexture3, num7 * num2 * num4 * 1.5f, num8 * num2 * num5 * 1.5f, renderTexture5, _E001, array4[num6], array3[num6] * num3);
								}
								else
								{
									_E012(temporary, renderTexture3, num7 * num2 * num4 * 1.5f, num8 * num2 * num5 * 1.5f, renderTexture5, _E001, array4[num6], array3[num6] * num3);
								}
								flag2 = false;
							}
							else
							{
								if (_E004 != FlareStripeType.Anamorphic)
								{
									_E013(renderTexture3, temporary, num7 * num2 * num4 * 1.5f, num8 * num2 * num5 * 1.5f, renderTexture5, _E001, array4[num6], array3[num6] * num3);
								}
								else
								{
									_E012(renderTexture3, temporary, num7 * num2 * num4 * 1.5f, num8 * num2 * num5 * 1.5f, renderTexture5, _E001, array4[num6], array3[num6] * num3);
								}
								flag2 = true;
							}
						}
						if (flag2)
						{
							Graphics.Blit(temporary, renderTexture3);
						}
						if (renderTexture4 != null)
						{
							RenderTexture.ReleaseTemporary(renderTexture4);
						}
						RenderTexture.ReleaseTemporary(temporary);
					}
					renderTexture = array[num6];
				}
			}
		}
		RenderTexture renderTexture6 = null;
		for (int k = 0; k < array.Length; k++)
		{
			if (array[k] != null)
			{
				if (renderTexture6 == null)
				{
					renderTexture6 = array[k];
				}
				else
				{
					RenderTexture.ReleaseTemporary(array[k]);
				}
			}
		}
		return renderTexture6;
	}

	private void _E00C(RenderTexture _E000, RenderTexture _E001, ref Texture _E002)
	{
		_E002 = RenderTexture.GetTemporary(_E001.width, _E001.height, 0, this.m__E017);
		_E002.filterMode = FilterMode.Bilinear;
		this.m__E007.SetVector(_E914._E000(35356), m_FlareScales * m_FlareGlobalScale);
		this.m__E007.SetVector(_E914._E000(35343), m_FlareScalesNear * m_FlareGlobalScale);
		this.m__E007.SetVector(_E914._E000(35582), m_FlareTint0);
		this.m__E007.SetVector(_E914._E000(35562), m_FlareTint1);
		this.m__E007.SetVector(_E914._E000(35542), m_FlareTint2);
		this.m__E007.SetVector(_E914._E000(35522), m_FlareTint3);
		this.m__E007.SetVector(_E914._E000(35534), m_FlareTint4);
		this.m__E007.SetVector(_E914._E000(35514), m_FlareTint5);
		this.m__E007.SetVector(_E914._E000(35494), m_FlareTint6);
		this.m__E007.SetVector(_E914._E000(35474), m_FlareTint7);
		this.m__E007.SetFloat(_E914._E000(62500), m_FlareIntensity);
		if (m_FlareRendering == FlareRendering.Sharp)
		{
			RenderTexture temporary = RenderTexture.GetTemporary(_E001.width / 2, _E001.height / 2, 0, this.m__E017);
			temporary.filterMode = FilterMode.Bilinear;
			_E011(_E000, temporary, 1f / (float)_E000.width, 1f / (float)_E000.height, SimpleSampleCount.Four);
			Graphics.Blit(temporary, (RenderTexture)_E002, this.m__E007, 0);
			RenderTexture.ReleaseTemporary(temporary);
		}
		else if (m_FlareBlurQuality == FlareBlurQuality.Fast)
		{
			RenderTexture temporary2 = RenderTexture.GetTemporary(_E000.width / 2, _E000.height / 2, 0, this.m__E017);
			temporary2.filterMode = FilterMode.Bilinear;
			RenderTexture temporary3 = RenderTexture.GetTemporary(_E000.width / 4, _E000.height / 4, 0, this.m__E017);
			temporary3.filterMode = FilterMode.Bilinear;
			Graphics.Blit(_E000, temporary2, this.m__E007, 0);
			if (m_FlareRendering == FlareRendering.Blurred)
			{
				_E014(temporary2, temporary3, 1f / (float)temporary2.width, 1f / (float)temporary2.height, null, BlurSampleCount.Thirteen, Color.white, 1f);
				_E011(temporary3, (RenderTexture)_E002, 1f / (float)temporary3.width, 1f / (float)temporary3.height, SimpleSampleCount.Four);
			}
			else if (m_FlareRendering == FlareRendering.MoreBlurred)
			{
				_E014(temporary2, temporary3, 1f / (float)temporary2.width, 1f / (float)temporary2.height, null, BlurSampleCount.ThrirtyOne, Color.white, 1f);
				_E011(temporary3, (RenderTexture)_E002, 1f / (float)temporary3.width, 1f / (float)temporary3.height, SimpleSampleCount.Four);
			}
			RenderTexture.ReleaseTemporary(temporary2);
			RenderTexture.ReleaseTemporary(temporary3);
		}
		else if (m_FlareBlurQuality == FlareBlurQuality.Normal)
		{
			RenderTexture temporary4 = RenderTexture.GetTemporary(_E000.width / 2, _E000.height / 2, 0, this.m__E017);
			temporary4.filterMode = FilterMode.Bilinear;
			RenderTexture temporary5 = RenderTexture.GetTemporary(_E000.width / 4, _E000.height / 4, 0, this.m__E017);
			temporary5.filterMode = FilterMode.Bilinear;
			RenderTexture temporary6 = RenderTexture.GetTemporary(_E000.width / 4, _E000.height / 4, 0, this.m__E017);
			temporary6.filterMode = FilterMode.Bilinear;
			_E011(_E000, temporary4, 1f / (float)_E000.width, 1f / (float)_E000.height, SimpleSampleCount.Four);
			_E011(temporary4, temporary5, 1f / (float)temporary4.width, 1f / (float)temporary4.height, SimpleSampleCount.Four);
			Graphics.Blit(temporary5, temporary6, this.m__E007, 0);
			if (m_FlareRendering == FlareRendering.Blurred)
			{
				_E014(temporary6, temporary5, 1f / (float)temporary5.width, 1f / (float)temporary5.height, null, BlurSampleCount.Thirteen, Color.white, 1f);
				_E011(temporary5, (RenderTexture)_E002, 1f / (float)temporary5.width, 1f / (float)temporary5.height, SimpleSampleCount.Four);
			}
			else if (m_FlareRendering == FlareRendering.MoreBlurred)
			{
				_E014(temporary6, temporary5, 1f / (float)temporary5.width, 1f / (float)temporary5.height, null, BlurSampleCount.ThrirtyOne, Color.white, 1f);
				_E011(temporary5, (RenderTexture)_E002, 1f / (float)temporary5.width, 1f / (float)temporary5.height, SimpleSampleCount.Four);
			}
			RenderTexture.ReleaseTemporary(temporary4);
			RenderTexture.ReleaseTemporary(temporary5);
			RenderTexture.ReleaseTemporary(temporary6);
		}
		else if (m_FlareBlurQuality == FlareBlurQuality.High)
		{
			RenderTexture temporary7 = RenderTexture.GetTemporary(_E000.width / 2, _E000.height / 2, 0, this.m__E017);
			temporary7.filterMode = FilterMode.Bilinear;
			RenderTexture temporary8 = RenderTexture.GetTemporary(temporary7.width / 2, temporary7.height / 2, 0, this.m__E017);
			temporary8.filterMode = FilterMode.Bilinear;
			RenderTexture temporary9 = RenderTexture.GetTemporary(temporary8.width / 2, temporary8.height / 2, 0, this.m__E017);
			temporary9.filterMode = FilterMode.Bilinear;
			RenderTexture temporary10 = RenderTexture.GetTemporary(temporary8.width / 2, temporary8.height / 2, 0, this.m__E017);
			temporary10.filterMode = FilterMode.Bilinear;
			_E011(_E000, temporary7, 1f / (float)_E000.width, 1f / (float)_E000.height, SimpleSampleCount.Four);
			_E011(temporary7, temporary8, 1f / (float)temporary7.width, 1f / (float)temporary7.height, SimpleSampleCount.Four);
			_E011(temporary8, temporary9, 1f / (float)temporary8.width, 1f / (float)temporary8.height, SimpleSampleCount.Four);
			Graphics.Blit(temporary9, temporary10, this.m__E007, 0);
			if (m_FlareRendering == FlareRendering.Blurred)
			{
				_E014(temporary10, temporary9, 1f / (float)temporary9.width, 1f / (float)temporary9.height, null, BlurSampleCount.Thirteen, Color.white, 1f);
				_E011(temporary9, (RenderTexture)_E002, 1f / (float)temporary9.width, 1f / (float)temporary9.height, SimpleSampleCount.Four);
			}
			else if (m_FlareRendering == FlareRendering.MoreBlurred)
			{
				_E014(temporary10, temporary9, 1f / (float)temporary9.width, 1f / (float)temporary9.height, null, BlurSampleCount.ThrirtyOne, Color.white, 1f);
				_E011(temporary9, (RenderTexture)_E002, 1f / (float)temporary9.width, 1f / (float)temporary9.height, SimpleSampleCount.Four);
			}
			RenderTexture.ReleaseTemporary(temporary7);
			RenderTexture.ReleaseTemporary(temporary8);
			RenderTexture.ReleaseTemporary(temporary9);
			RenderTexture.ReleaseTemporary(temporary10);
		}
	}

	private void _E00D(RenderTexture[] _E000, RenderTexture[] _E001, int _E002, int _E003, BlurSampleCount _E004)
	{
		RenderTexture renderTexture = null;
		for (int i = 0; i < this.m__E016.Length; i++)
		{
			this.m__E016[i] = null;
		}
		for (int num = _E001.Length - 1; num >= 0; num--)
		{
			if (m_BloomUsages[num] || !m_DirectUpsample)
			{
				this.m__E016[num] = RenderTexture.GetTemporary(_E002 / (int)Mathf.Pow(2f, num), _E003 / (int)Mathf.Pow(2f, num), 0, this.m__E017);
				this.m__E016[num].filterMode = FilterMode.Bilinear;
			}
			float num2 = 1f;
			if (m_BloomUsages[num])
			{
				float num3 = 1f / (float)_E000[num].width;
				float num4 = 1f / (float)_E000[num].height;
				_E014(this.m__E015[num], this.m__E016[num], num3 * num2, num4, renderTexture, _E004, m_BloomColors[num], m_BloomIntensities[num]);
			}
			else if (num < m_DownscaleCount - 1)
			{
				if (!m_DirectUpsample)
				{
					_E011(renderTexture, this.m__E016[num], 1f / (float)this.m__E016[num].width, 1f / (float)this.m__E016[num].height, SimpleSampleCount.Four);
				}
			}
			else
			{
				Graphics.Blit(Texture2D.blackTexture, this.m__E016[num]);
			}
			if (m_BloomUsages[num] || !m_DirectUpsample)
			{
				renderTexture = this.m__E016[num];
			}
		}
		_E019 = renderTexture;
	}

	private void _E00E(RenderTexture _E000, RenderTexture[] _E001, DeluxeFilmicCurve _E002, bool _E003)
	{
		int num = _E001.Length;
		RenderTexture renderTexture = _E000;
		bool flag = false;
		for (int i = 0; i < num; i++)
		{
			if (m_DirectDownSample && !this.m__E018[i])
			{
				continue;
			}
			_E001[i] = RenderTexture.GetTemporary(_E000.width / (int)Mathf.Pow(2f, i + 1), _E000.height / (int)Mathf.Pow(2f, i + 1), 0, this.m__E017);
			_E001[i].filterMode = FilterMode.Bilinear;
			RenderTexture renderTexture2 = _E001[i];
			float num2 = 1f;
			float num3 = 1f / (float)renderTexture.width;
			float num4 = 1f / (float)renderTexture.height;
			if (_E002 != null && !flag)
			{
				_E002._E005();
				this.m__E009.SetFloat(_E914._E000(35486), _E002._E000());
				this.m__E009.SetFloat(_E914._E000(35471), _E002.m_k);
				this.m__E009.SetFloat(_E914._E000(35468), _E002.m_CrossOverPoint);
				this.m__E009.SetVector(_E914._E000(35705), _E002.m_ToeCoef);
				this.m__E009.SetVector(_E914._E000(35708), _E002.m_ShoulderCoef);
				float value = ((!_E003) ? 1f : 2f);
				this.m__E009.SetFloat(_E914._E000(35690), value);
				num3 = 1f / (float)renderTexture.width;
				num4 = 1f / (float)renderTexture.height;
				if (m_TemporalStableDownsampling)
				{
					_E011(renderTexture, renderTexture2, num3 * num2, num4 * num2, SimpleSampleCount.ThirteenTemporalCurve);
				}
				else
				{
					_E011(renderTexture, renderTexture2, num3 * num2, num4 * num2, SimpleSampleCount.FourCurve);
				}
				flag = true;
			}
			else if (m_TemporalStableDownsampling)
			{
				_E011(renderTexture, renderTexture2, num3 * num2, num4 * num2, SimpleSampleCount.ThirteenTemporal);
			}
			else
			{
				_E011(renderTexture, renderTexture2, num3 * num2, num4 * num2, SimpleSampleCount.Four);
			}
			renderTexture = _E001[i];
		}
	}

	private void _E00F(RenderTexture _E000, RenderTexture _E001, Vector4 _E002)
	{
		this.m__E00D.SetTexture(_E914._E000(35443), Texture2D.whiteTexture);
		this.m__E00D.SetVector(_E914._E000(35664), _E002);
		Graphics.Blit(_E000, _E001, this.m__E00D, 0);
	}

	private void _E010(RenderTexture _E000, RenderTexture _E001, Vector4 _E002, Texture _E003)
	{
		this.m__E00D.SetTexture(_E914._E000(35443), _E003);
		this.m__E00D.SetVector(_E914._E000(35664), _E002);
		Graphics.Blit(_E000, _E001, this.m__E00D, 0);
	}

	private void _E011(RenderTexture _E000, RenderTexture _E001, float _E002, float _E003, SimpleSampleCount _E004)
	{
		this.m__E009.SetVector(_E914._E000(35676), new Vector4(_E002, _E003, 0f, 0f));
		switch (_E004)
		{
		case SimpleSampleCount.Four:
			Graphics.Blit(_E000, _E001, this.m__E009, 0);
			break;
		case SimpleSampleCount.Nine:
			Graphics.Blit(_E000, _E001, this.m__E009, 1);
			break;
		case SimpleSampleCount.FourCurve:
			Graphics.Blit(_E000, _E001, this.m__E009, 5);
			break;
		case SimpleSampleCount.ThirteenTemporal:
			Graphics.Blit(_E000, _E001, this.m__E009, 11);
			break;
		case SimpleSampleCount.ThirteenTemporalCurve:
			Graphics.Blit(_E000, _E001, this.m__E009, 12);
			break;
		}
	}

	private void _E012(RenderTexture _E000, RenderTexture _E001, float _E002, float _E003, RenderTexture _E004, BlurSampleCount _E005, Color _E006, float _E007)
	{
		int pass = 2;
		if (_E005 == BlurSampleCount.Seventeen)
		{
			pass = 3;
		}
		if (_E005 == BlurSampleCount.Nine)
		{
			pass = 4;
		}
		if (_E005 == BlurSampleCount.NineCurve)
		{
			pass = 6;
		}
		if (_E005 == BlurSampleCount.FourSimple)
		{
			pass = 7;
		}
		if (_E005 == BlurSampleCount.Thirteen)
		{
			pass = 8;
		}
		if (_E005 == BlurSampleCount.TwentyThree)
		{
			pass = 9;
		}
		if (_E005 == BlurSampleCount.TwentySeven)
		{
			pass = 10;
		}
		Texture texture = null;
		texture = ((!(_E004 == null)) ? ((Texture)_E004) : ((Texture)Texture2D.blackTexture));
		this.m__E009.SetTexture(_E914._E000(35412), texture);
		this.m__E009.SetVector(_E914._E000(35676), new Vector4(_E002, _E003, 0f, 0f));
		this.m__E009.SetVector(_E914._E000(35663), _E006);
		this.m__E009.SetFloat(_E914._E000(62500), _E007);
		Graphics.Blit(_E000, _E001, this.m__E009, pass);
	}

	private void _E013(RenderTexture _E000, RenderTexture _E001, float _E002, float _E003, RenderTexture _E004, BlurSampleCount _E005, Color _E006, float _E007)
	{
		RenderTexture temporary = RenderTexture.GetTemporary(_E001.width, _E001.height, _E001.depth, _E001.format);
		temporary.filterMode = FilterMode.Bilinear;
		int pass = 2;
		if (_E005 == BlurSampleCount.Seventeen)
		{
			pass = 3;
		}
		if (_E005 == BlurSampleCount.Nine)
		{
			pass = 4;
		}
		if (_E005 == BlurSampleCount.NineCurve)
		{
			pass = 6;
		}
		if (_E005 == BlurSampleCount.FourSimple)
		{
			pass = 7;
		}
		if (_E005 == BlurSampleCount.Thirteen)
		{
			pass = 8;
		}
		if (_E005 == BlurSampleCount.TwentyThree)
		{
			pass = 9;
		}
		if (_E005 == BlurSampleCount.TwentySeven)
		{
			pass = 10;
		}
		Texture texture = null;
		texture = ((!(_E004 == null)) ? ((Texture)_E004) : ((Texture)Texture2D.blackTexture));
		this.m__E009.SetTexture(_E914._E000(35412), texture);
		this.m__E009.SetVector(_E914._E000(35676), new Vector4(_E002, _E003, 0f, 0f));
		this.m__E009.SetVector(_E914._E000(35663), _E006);
		this.m__E009.SetFloat(_E914._E000(62500), _E007);
		Graphics.Blit(_E000, temporary, this.m__E009, pass);
		texture = temporary;
		this.m__E009.SetTexture(_E914._E000(35412), texture);
		this.m__E009.SetVector(_E914._E000(35676), new Vector4(0f - _E002, _E003, 0f, 0f));
		this.m__E009.SetVector(_E914._E000(35663), _E006);
		this.m__E009.SetFloat(_E914._E000(62500), _E007);
		Graphics.Blit(_E000, _E001, this.m__E009, pass);
		RenderTexture.ReleaseTemporary(temporary);
	}

	private void _E014(RenderTexture _E000, RenderTexture _E001, float _E002, float _E003, RenderTexture _E004, BlurSampleCount _E005, Color _E006, float _E007)
	{
		RenderTexture temporary = RenderTexture.GetTemporary(_E001.width, _E001.height, _E001.depth, _E001.format);
		temporary.filterMode = FilterMode.Bilinear;
		int pass = 2;
		if (_E005 == BlurSampleCount.Seventeen)
		{
			pass = 3;
		}
		if (_E005 == BlurSampleCount.Nine)
		{
			pass = 4;
		}
		if (_E005 == BlurSampleCount.NineCurve)
		{
			pass = 6;
		}
		if (_E005 == BlurSampleCount.FourSimple)
		{
			pass = 7;
		}
		if (_E005 == BlurSampleCount.Thirteen)
		{
			pass = 8;
		}
		if (_E005 == BlurSampleCount.TwentyThree)
		{
			pass = 9;
		}
		if (_E005 == BlurSampleCount.TwentySeven)
		{
			pass = 10;
		}
		this.m__E009.SetTexture(_E914._E000(35412), Texture2D.blackTexture);
		this.m__E009.SetVector(_E914._E000(35676), new Vector4(0f, _E003, 0f, 0f));
		this.m__E009.SetVector(_E914._E000(35663), _E006);
		this.m__E009.SetFloat(_E914._E000(62500), _E007);
		Graphics.Blit(_E000, temporary, this.m__E009, pass);
		Texture texture = null;
		texture = ((!(_E004 == null)) ? ((Texture)_E004) : ((Texture)Texture2D.blackTexture));
		this.m__E009.SetTexture(_E914._E000(35412), texture);
		this.m__E009.SetVector(_E914._E000(35676), new Vector4(_E002, 0f, 1f / (float)_E001.width, 1f / (float)_E001.height));
		this.m__E009.SetVector(_E914._E000(35663), Color.white);
		this.m__E009.SetFloat(_E914._E000(62500), 1f);
		Graphics.Blit(temporary, _E001, this.m__E009, pass);
		RenderTexture.ReleaseTemporary(temporary);
	}

	private void _E015(RenderTexture _E000, RenderTexture _E001, float _E002)
	{
		RenderTexture temporary = RenderTexture.GetTemporary(_E000.width, _E000.height, _E000.depth, _E000.format);
		Graphics.Blit(_E001, temporary);
		this.m__E011.SetTexture(_E914._E000(22781), temporary);
		this.m__E011.SetFloat(_E914._E000(62500), _E002);
		Graphics.Blit(_E000, _E001, this.m__E011, 0);
		RenderTexture.ReleaseTemporary(temporary);
	}

	private void _E016(RenderTexture _E000, RenderTexture _E001, float _E002)
	{
		this.m__E011.SetFloat(_E914._E000(62500), _E002);
		Graphics.Blit(_E000, _E001, this.m__E011, 2);
	}

	private void _E017(RenderTexture _E000, RenderTexture _E001, float _E002, float _E003)
	{
		RenderTexture temporary = RenderTexture.GetTemporary(_E000.width, _E000.height, _E000.depth, _E000.format);
		Graphics.Blit(_E001, temporary);
		this.m__E011.SetTexture(_E914._E000(22781), temporary);
		this.m__E011.SetFloat(_E914._E000(35633), _E002);
		this.m__E011.SetFloat(_E914._E000(35645), _E003);
		Graphics.Blit(_E000, _E001, this.m__E011, 1);
		RenderTexture.ReleaseTemporary(temporary);
	}

	public void _E018(float _E000, float _E001, float _E002, float _E003)
	{
		m_BloomCurve.m_ToeStrength = -1f * _E001;
		m_BloomCurve.m_ShoulderStrength = _E002;
		m_BloomCurve.m_Highlights = _E003;
		m_BloomCurve.m_CrossOverPoint = _E000;
		m_BloomCurve._E007();
	}
}
