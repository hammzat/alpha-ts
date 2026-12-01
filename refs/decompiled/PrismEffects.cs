using Prism.Utils;
using UnityEngine;

[AddComponentMenu("PRISM/Prism Effects")]
[RequireComponent(typeof(Camera))]
[ExecuteInEditMode]
public class PrismEffects : MonoBehaviour
{
	public PrismPreset currentPrismPreset;

	private bool m__E000;

	public bool isParentPrism;

	public bool isChildPrism;

	private RenderTexture m__E001;

	public Material m_Material;

	public Shader m_Shader;

	public Material m_Material2;

	public Shader m_Shader2;

	public Material m_AOMaterial;

	public Shader m_AOShader;

	public Material m_Material3;

	public Shader m_Shader3;

	private Camera m__E002;

	public bool doBigPass = true;

	public bool useSeparableBlur = true;

	public Texture2D lensDirtTexture;

	public bool useLensDirt = true;

	[Space(10f)]
	public bool useBloom;

	public bool bloomUseScreenBlend;

	public BloomType bloomType = BloomType.HDR;

	public bool debugBloomTex;

	[Range(1f, 12f)]
	public int bloomDownsample = 2;

	[Range(0f, 12f)]
	public int bloomBlurPasses = 4;

	public float bloomIntensity = 0.15f;

	[Range(-2f, 2f)]
	public float bloomThreshold = 0.01f;

	public float dirtIntensity = 1f;

	public bool useBloomStability = true;

	private RenderTexture m__E003;

	public bool useUIBlur;

	public int uiBlurGrabTextureFromPassNumber = 2;

	private RenderTexture m__E004;

	[Space(10f)]
	public bool useVignette;

	public float vignetteStart = 0.9f;

	public float vignetteEnd = 0.4f;

	public float vignetteStrength = 1f;

	public Color vignetteColor = Color.black;

	[Space(10f)]
	public bool useNightVision;

	[SerializeField]
	[Tooltip("The main color of the NV effect")]
	public Color m_NVColor = new Color(0f, 1f, 0.1724138f, 0f);

	[Tooltip("The color that the NV effect will 'bleach' towards (white = default)")]
	[SerializeField]
	public Color m_TargetBleachColor = new Color(1f, 1f, 1f, 0f);

	[Range(0f, 0.1f)]
	[Tooltip("How much base lighting does the NV effect pick up")]
	public float m_baseLightingContribution = 0.025f;

	[Tooltip("The higher this value, the more bright areas will get 'bleached out'")]
	[Range(0f, 128f)]
	public float m_LightSensitivityMultiplier = 100f;

	[Space(10f)]
	public bool useNoise;

	public Texture2D noiseTexture;

	public float noiseScale = 1f;

	public float noiseIntensity = 0.2f;

	public NoiseType noiseType = NoiseType.RandomTimeNoise;

	[Space(10f)]
	public bool useChromaticAberration;

	public AberrationType aberrationType = AberrationType.Vertical;

	[Range(0f, 1f)]
	public float chromaticDistanceOne = 0.29f;

	[Range(0f, 1f)]
	public float chromaticDistanceTwo = 0.599f;

	public float chromaticIntensity = 0.03f;

	public float chromaticBlurWidth = 1f;

	public bool useChromaticBlur;

	[Space(10f)]
	public bool useTonemap;

	public TonemapType tonemapType = TonemapType.RomB;

	public Vector3 toneValues = new Vector3(-1f, 2.72f, 0.15f);

	public Vector3 secondaryToneValues = new Vector3(0.59f, 0.14f, 0.14f);

	public bool useExposure;

	public bool debugViewExposure;

	private RenderTexture m__E005;

	public float exposureMiddleGrey = 0.12f;

	public float exposureLowerLimit = -6f;

	public float exposureUpperLimit = 6f;

	public float exposureSpeed = 6f;

	public int histWidth = 1;

	public int histHeight = 1;

	private bool m__E006 = true;

	public bool useGammaCorrection;

	public float gammaValue = 1f;

	[Space(10f)]
	public bool useDof;

	public bool dofForceEnableMedian;

	public bool useNearDofBlur;

	public bool useFullScreenBlur;

	public float dofNearFocusDistance = 15f;

	public float dofFocusPoint = 5f;

	public float dofFocusDistance = 15f;

	public float dofRadius = 0.6f;

	public float dofBokehFactor = 60f;

	public DoFSamples dofSampleAmount = DoFSamples.Medium;

	public bool dofBlurSkybox = true;

	public bool debugDofPass;

	public Transform dofFocusTransform;

	[Space(10f)]
	public bool useLut;

	public Texture2D twoDLookupTex;

	public Texture3D threeDLookupTex;

	public string basedOnTempTex = string.Empty;

	public float lutLerpAmount = 0.6f;

	public bool useSecondLut;

	public Texture2D secondaryTwoDLookupTex;

	public Texture3D secondaryThreeDLookupTex;

	public string secondaryBasedOnTempTex = string.Empty;

	public float secondaryLutLerpAmount;

	[Space(10f)]
	public bool useSharpen;

	public float sharpenAmount = 1f;

	public bool useFog;

	public bool fogAffectSkybox;

	public float fogIntensity;

	public float fogStartPoint = 50f;

	public float fogDistance = 170f;

	public Color fogColor = Color.white;

	public Color fogEndColor = Color.gray;

	public float fogHeight = 2f;

	public bool useAmbientObscurance;

	public SampleCount aoSampleCount = SampleCount.Low;

	public bool useAODistanceCutoff;

	public float aoDistanceCutoffLength = 50f;

	public float aoDistanceCutoffStart = 500f;

	public float aoIntensity = 0.7f;

	public float aoMinIntensity;

	public float aoRadius = 1f;

	public bool aoDownsample;

	public AOBlurType aoBlurType = AOBlurType.Fast;

	[Range(0f, 3f)]
	public int aoBlurIterations = 1;

	public float aoBias = 0.1f;

	public float aoBlurFilterDistance = 1.25f;

	public float aoLightingContribution = 1f;

	public bool aoShowDebug;

	public bool useRays;

	public Transform rayTransform;

	public float rayWeight = 0.58767f;

	public Color rayColor = Color.white;

	public Color rayThreshold = new Color(0.87f, 0.74f, 0.65f);

	public bool raysShowDebug;

	[Space(10f)]
	public bool advancedVignette;

	public bool advancedAO;

	public bool forceSecondChromaticPass => ((useDof && useChromaticAberration) || useChromaticBlur) && useChromaticAberration;

	public bool useMedianDoF => (useBloom || useExposure || useDof) && dofForceEnableMedian;

	private RenderTextureFormat _E000
	{
		get
		{
			if (SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.R8))
			{
				return RenderTextureFormat.R8;
			}
			return RenderTextureFormat.Default;
		}
	}

	public int aoSampleCountValue
	{
		get
		{
			return aoSampleCount switch
			{
				SampleCount.Low => 10, 
				SampleCount.Medium => 14, 
				SampleCount.High => 18, 
				_ => Mathf.Clamp((int)aoSampleCount, 1, 256), 
			};
		}
		set
		{
			aoSampleCount = (SampleCount)value;
		}
	}

	public bool UsingTerrain
	{
		get
		{
			if ((bool)Terrain.activeTerrain)
			{
				return true;
			}
			return false;
		}
	}

	public bool IsGBufferAvailable
	{
		get
		{
			RenderingPath actualRenderingPath = this.m__E002.actualRenderingPath;
			return actualRenderingPath == RenderingPath.DeferredShading;
		}
	}

	public void _E000()
	{
		this.m__E000 = true;
	}

	public Camera _E001()
	{
		if (this.m__E002 == null)
		{
			this.m__E002 = GetComponent<Camera>();
		}
		return this.m__E002;
	}

	public void _E002()
	{
		toneValues = new Vector3(-1f, 2.72f, 0.15f);
		secondaryToneValues = new Vector3(0f, 0f, 0f);
	}

	public void _E003()
	{
		toneValues = new Vector3(6.2f, 0.5f, 1.7f);
		secondaryToneValues = new Vector3(0.004f, 0.06f, 0f);
	}

	public void _E004()
	{
		toneValues = new Vector3(2.51f, 0.03f, 2.43f);
		secondaryToneValues = new Vector3(0.59f, 0.14f, 0f);
	}

	public void _E005(float _E000)
	{
		gammaValue = _E000;
	}

	public void _E006(float _E000)
	{
		chromaticIntensity = _E000;
	}

	public void _E007(float _E000)
	{
		noiseIntensity = _E000;
	}

	public void _E008(float _E000)
	{
		vignetteStrength = _E000;
	}

	public void _E009(float _E000)
	{
		lutLerpAmount = _E000;
	}

	public void _E00A(float _E000)
	{
		secondaryLutLerpAmount = _E000;
	}

	public void _E00B(PrismPreset _E000)
	{
		if (!_E000)
		{
			useBloom = false;
			useDof = false;
			useChromaticAberration = false;
			useVignette = false;
			useNoise = false;
			useTonemap = false;
			useFog = false;
			useNightVision = false;
			useExposure = false;
			useLut = false;
			useSecondLut = false;
			useGammaCorrection = false;
			useAmbientObscurance = false;
			useRays = false;
			useUIBlur = false;
			return;
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.Bloom)
		{
			useBloom = _E000.useBloom;
			bloomType = _E000.bloomType;
			bloomDownsample = _E000.bloomDownsample;
			bloomBlurPasses = _E000.bloomBlurPasses;
			bloomIntensity = _E000.bloomIntensity;
			bloomThreshold = _E000.bloomThreshold;
			useBloomStability = _E000.useBloomStability;
			bloomUseScreenBlend = _E000.bloomUseScreenBlend;
			useLensDirt = _E000.useBloomLensdirt;
			dirtIntensity = _E000.bloomLensdirtIntensity;
			lensDirtTexture = _E000.bloomLensdirtTexture;
			useFullScreenBlur = _E000.useFullScreenBlur;
			useUIBlur = _E000.useUIBlur;
			uiBlurGrabTextureFromPassNumber = _E000.uiBlurGrabTextureFromPassNumber;
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.DepthOfField)
		{
			useDof = _E000.useDoF;
			dofRadius = _E000.dofRadius;
			dofSampleAmount = _E000.dofSampleCount;
			dofBokehFactor = _E000.dofBokehFactor;
			dofFocusPoint = _E000.dofFocusPoint;
			dofFocusDistance = _E000.dofFocusDistance;
			useNearDofBlur = _E000.useNearBlur;
			dofBlurSkybox = _E000.dofBlurSkybox;
			dofNearFocusDistance = _E000.dofNearFocusDistance;
			dofForceEnableMedian = _E000.dofForceEnableMedian;
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.ChromaticAberration)
		{
			useChromaticAberration = _E000.useChromaticAb;
			aberrationType = _E000.aberrationType;
			chromaticIntensity = _E000.chromIntensity;
			chromaticDistanceOne = _E000.chromStart;
			chromaticDistanceTwo = _E000.chromEnd;
			useChromaticBlur = _E000.useChromaticBlur;
			chromaticBlurWidth = _E000.chromaticBlurWidth;
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.Vignette)
		{
			useVignette = _E000.useVignette;
			vignetteStrength = _E000.vignetteIntensity;
			vignetteEnd = _E000.vignetteEnd;
			vignetteStart = _E000.vignetteStart;
			vignetteColor = _E000.vignetteColor;
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.Noise)
		{
			useNoise = _E000.useNoise;
			noiseIntensity = _E000.noiseIntensity;
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.Tonemap)
		{
			useTonemap = _E000.useTonemap;
			tonemapType = _E000.toneType;
			toneValues = _E000.toneValues;
			secondaryToneValues = _E000.secondaryToneValues;
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.Exposure)
		{
			useExposure = _E000.useExposure;
			exposureMiddleGrey = _E000.exposureMiddleGrey;
			exposureLowerLimit = _E000.exposureLowerLimit;
			exposureUpperLimit = _E000.exposureUpperLimit;
			exposureSpeed = _E000.exposureSpeed;
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.Gamma)
		{
			useGammaCorrection = _E000.useGammaCorrection;
			gammaValue = _E000.gammaValue;
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.ColorCorrection)
		{
			useLut = _E000.useLUT;
			lutLerpAmount = _E000.lutIntensity;
			basedOnTempTex = _E000.lutPath;
			twoDLookupTex = _E000.twoDLookupTex;
			useSecondLut = _E000.useSecondLut;
			secondaryLutLerpAmount = _E000.secondaryLutLerpAmount;
			secondaryBasedOnTempTex = _E000.secondaryLutPath;
			secondaryTwoDLookupTex = _E000.secondaryTwoDLookupTex;
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.Nightvision)
		{
			useNightVision = _E000.useNV;
			m_NVColor = _E000.nvColor;
			m_TargetBleachColor = _E000.nvBleachColor;
			m_baseLightingContribution = _E000.nvLightingContrib;
			m_LightSensitivityMultiplier = _E000.nvLightSensitivity;
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.Fog)
		{
			useFog = _E000.useFog;
			fogIntensity = _E000.fogIntensity;
			fogStartPoint = _E000.fogStartPoint;
			fogDistance = _E000.fogDistance;
			fogColor = _E000.fogColor;
			fogEndColor = _E000.fogEndColor;
			fogHeight = _E000.fogHeight;
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.AmbientObscurance)
		{
			useAmbientObscurance = _E000.useAmbientObscurance;
			useAODistanceCutoff = _E000.useAODistanceCutoff;
			aoIntensity = _E000.aoIntensity;
			aoRadius = _E000.aoRadius;
			aoDistanceCutoffStart = _E000.aoDistanceCutoffStart;
			aoDownsample = _E000.aoDownsample;
			aoBlurIterations = _E000.aoBlurIterations;
			aoDistanceCutoffLength = _E000.aoDistanceCutoffLength;
			aoSampleCount = _E000.aoSampleCount;
			aoBias = _E000.aoBias;
			aoBlurFilterDistance = _E000.aoBlurFilterDistance;
			aoBlurType = _E000.aoBlurType;
			aoLightingContribution = _E000.aoLightingContribution;
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.Godrays)
		{
			useRays = _E000.useRays;
			rayWeight = _E000.rayWeight;
			rayColor = _E000.rayColor;
			rayThreshold = _E000.rayThreshold;
		}
		if (_E000.presetType == PrismPresetType.Full || !currentPrismPreset)
		{
			currentPrismPreset = _E000;
		}
		Reset();
	}

	public void _E00C(PrismPreset _E000, float _E001)
	{
		_E001 = Mathf.Clamp(_E001, 0f, 1f);
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.Bloom)
		{
			bloomDownsample = (int)Mathf.Lerp(currentPrismPreset.bloomDownsample, _E000.bloomDownsample, _E001);
			bloomBlurPasses = (int)Mathf.Lerp(currentPrismPreset.bloomBlurPasses, _E000.bloomBlurPasses, _E001);
			bloomIntensity = Mathf.Lerp(currentPrismPreset.bloomIntensity, _E000.bloomIntensity, _E001);
			bloomThreshold = Mathf.Lerp(currentPrismPreset.bloomThreshold, _E000.bloomThreshold, _E001);
			dirtIntensity = Mathf.Lerp(currentPrismPreset.bloomLensdirtIntensity, _E000.bloomLensdirtIntensity, _E001);
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.DepthOfField)
		{
			dofRadius = Mathf.Lerp(currentPrismPreset.dofRadius, _E000.dofRadius, _E001);
			dofBokehFactor = Mathf.Lerp(currentPrismPreset.dofBokehFactor, _E000.dofBokehFactor, _E001);
			dofFocusPoint = Mathf.Lerp(currentPrismPreset.dofFocusPoint, _E000.dofFocusPoint, _E001);
			dofFocusDistance = Mathf.Lerp(currentPrismPreset.dofFocusDistance, _E000.dofFocusDistance, _E001);
			dofNearFocusDistance = Mathf.Lerp(currentPrismPreset.dofNearFocusDistance, _E000.dofNearFocusDistance, _E001);
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.ChromaticAberration)
		{
			chromaticIntensity = Mathf.Lerp(currentPrismPreset.chromIntensity, _E000.chromIntensity, _E001);
			chromaticDistanceOne = Mathf.Lerp(currentPrismPreset.chromStart, _E000.chromStart, _E001);
			chromaticDistanceTwo = Mathf.Lerp(currentPrismPreset.chromEnd, _E000.chromEnd, _E001);
			chromaticBlurWidth = Mathf.Lerp(currentPrismPreset.chromaticBlurWidth, _E000.chromaticBlurWidth, _E001);
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.Vignette)
		{
			vignetteStrength = Mathf.Lerp(currentPrismPreset.vignetteIntensity, _E000.vignetteIntensity, _E001);
			vignetteEnd = Mathf.Lerp(currentPrismPreset.vignetteEnd, _E000.vignetteEnd, _E001);
			vignetteStart = Mathf.Lerp(currentPrismPreset.vignetteStart, _E000.vignetteStart, _E001);
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.Noise)
		{
			noiseIntensity = Mathf.Lerp(currentPrismPreset.noiseIntensity, _E000.noiseIntensity, _E001);
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.Tonemap)
		{
			toneValues = Vector3.Lerp(currentPrismPreset.toneValues, _E000.toneValues, _E001);
			secondaryToneValues = Vector3.Lerp(currentPrismPreset.secondaryToneValues, _E000.secondaryToneValues, _E001);
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.Exposure)
		{
			exposureMiddleGrey = Mathf.Lerp(currentPrismPreset.exposureMiddleGrey, _E000.exposureMiddleGrey, _E001);
			exposureLowerLimit = Mathf.Lerp(currentPrismPreset.exposureLowerLimit, _E000.exposureLowerLimit, _E001);
			exposureUpperLimit = Mathf.Lerp(currentPrismPreset.exposureUpperLimit, _E000.exposureUpperLimit, _E001);
			exposureSpeed = Mathf.Lerp(currentPrismPreset.exposureSpeed, _E000.exposureSpeed, _E001);
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.Gamma)
		{
			gammaValue = Mathf.Lerp(currentPrismPreset.gammaValue, _E000.gammaValue, _E001);
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.ColorCorrection)
		{
			lutLerpAmount = Mathf.Lerp(currentPrismPreset.lutIntensity, _E000.lutIntensity, _E001);
			secondaryLutLerpAmount = Mathf.Lerp(currentPrismPreset.secondaryLutLerpAmount, _E000.secondaryLutLerpAmount, _E001);
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.Fog)
		{
			fogIntensity = Mathf.Lerp(currentPrismPreset.fogIntensity, _E000.fogIntensity, _E001);
			fogStartPoint = Mathf.Lerp(currentPrismPreset.fogStartPoint, _E000.fogStartPoint, _E001);
			fogDistance = Mathf.Lerp(currentPrismPreset.fogDistance, _E000.fogDistance, _E001);
			fogColor = Color.Lerp(currentPrismPreset.fogColor, _E000.fogColor, _E001);
			fogEndColor = Color.Lerp(currentPrismPreset.fogEndColor, _E000.fogEndColor, _E001);
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.AmbientObscurance)
		{
			aoDistanceCutoffStart = Mathf.Lerp(currentPrismPreset.aoDistanceCutoffStart, _E000.aoDistanceCutoffStart, _E001);
			aoIntensity = Mathf.Lerp(currentPrismPreset.aoIntensity, _E000.aoIntensity, _E001);
			aoRadius = Mathf.Lerp(currentPrismPreset.aoRadius, _E000.aoRadius, _E001);
			aoBias = Mathf.Lerp(currentPrismPreset.aoBias, _E000.aoBias, _E001);
			aoDistanceCutoffLength = Mathf.Lerp(currentPrismPreset.aoDistanceCutoffLength, _E000.aoDistanceCutoffLength, _E001);
			aoBlurIterations = (int)Mathf.Lerp(currentPrismPreset.aoBlurIterations, _E000.aoBlurIterations, _E001);
			aoLightingContribution = (int)Mathf.Lerp(currentPrismPreset.aoLightingContribution, _E000.aoLightingContribution, _E001);
		}
		if (_E000.presetType == PrismPresetType.Full || _E000.presetType == PrismPresetType.Godrays)
		{
			rayWeight = Mathf.Lerp(currentPrismPreset.rayWeight, _E000.rayWeight, _E001);
			rayColor = Color.Lerp(currentPrismPreset.rayColor, _E000.rayColor, _E001);
			rayThreshold = Color.Lerp(currentPrismPreset.rayThreshold, _E000.rayThreshold, _E001);
		}
	}

	private void OnEnable()
	{
		this.m__E002 = GetComponent<Camera>();
		if (!m_Shader)
		{
			m_Shader = Shader.Find(_E914._E000(63912));
			if (!m_Shader)
			{
				Debug.LogError(_E914._E000(63900));
			}
		}
		if (!m_Shader2)
		{
			m_Shader2 = Shader.Find(_E914._E000(65118));
			if (!m_Shader2)
			{
				Debug.LogError(_E914._E000(65081));
			}
		}
		if (!m_Shader3)
		{
			m_Shader3 = Shader.Find(_E914._E000(65249));
			if (!m_Shader3)
			{
				Debug.LogError(_E914._E000(65245));
			}
		}
		if (!m_AOShader)
		{
			m_AOShader = Shader.Find(_E914._E000(65158));
			if (!m_AOShader)
			{
				Debug.LogError(_E914._E000(65379));
			}
		}
		if (!this.m__E005)
		{
			this.m__E005 = new RenderTexture(histWidth, histHeight, 0, RenderTextureFormat.Default);
			this.m__E005.filterMode = FilterMode.Bilinear;
			this.m__E005.generateMips = false;
		}
		if (useUIBlur)
		{
			this.m__E004 = new RenderTexture(Screen.width / bloomDownsample, Screen.height / bloomDownsample, 0, RenderTextureFormat.Default);
			this.m__E005.filterMode = FilterMode.Bilinear;
			this.m__E005.generateMips = false;
		}
		if (useDof || useFog)
		{
			this.m__E002.depthTextureMode |= DepthTextureMode.Depth;
		}
		if (useAmbientObscurance && (!IsGBufferAvailable || UsingTerrain))
		{
			this.m__E002.depthTextureMode |= DepthTextureMode.Depth;
			this.m__E002.depthTextureMode |= DepthTextureMode.DepthNormals;
		}
		this.m__E006 = true;
	}

	[ContextMenu("DontRenderDepthTexture")]
	private void _E00D()
	{
		this.m__E002.depthTextureMode = DepthTextureMode.None;
	}

	private void OnDestroy()
	{
		if ((bool)threeDLookupTex)
		{
			Object.DestroyImmediate(threeDLookupTex);
		}
		threeDLookupTex = null;
		basedOnTempTex = string.Empty;
		twoDLookupTex = null;
		if ((bool)secondaryThreeDLookupTex)
		{
			Object.DestroyImmediate(secondaryThreeDLookupTex);
		}
		secondaryThreeDLookupTex = null;
		secondaryBasedOnTempTex = string.Empty;
		secondaryTwoDLookupTex = null;
	}

	private void OnDisable()
	{
		if ((bool)m_Material)
		{
			Object.DestroyImmediate(m_Material);
			m_Material = null;
		}
		if ((bool)m_Material2)
		{
			Object.DestroyImmediate(m_Material2);
			m_Material2 = null;
		}
		if ((bool)m_Material3)
		{
			Object.DestroyImmediate(m_Material3);
			m_Material3 = null;
		}
		if ((bool)m_AOMaterial)
		{
			Object.DestroyImmediate(m_AOMaterial);
			m_AOMaterial = null;
		}
		if (m_AOShader == m_Shader || m_Shader2 == m_Shader || m_Shader3 == m_Shader)
		{
			m_AOShader = null;
			m_Shader2 = null;
			m_Shader3 = null;
		}
		if ((bool)threeDLookupTex)
		{
			Object.DestroyImmediate(threeDLookupTex);
			basedOnTempTex = string.Empty;
		}
		if ((bool)secondaryThreeDLookupTex)
		{
			Object.DestroyImmediate(secondaryThreeDLookupTex);
			secondaryBasedOnTempTex = string.Empty;
		}
		if ((bool)this.m__E005)
		{
			Object.DestroyImmediate(this.m__E005);
			this.m__E005 = null;
		}
		if ((bool)this.m__E004)
		{
			Object.DestroyImmediate(this.m__E004);
			this.m__E004 = null;
		}
	}

	private Material _E00E(Shader _E000)
	{
		if (!_E000)
		{
			return null;
		}
		Material material = new Material(_E000);
		material.hideFlags = HideFlags.HideAndDontSave;
		return material;
	}

	public void Reset()
	{
		OnDisable();
		OnEnable();
	}

	private bool _E00F()
	{
		if (m_Material == null && m_Shader != null && m_Shader.isSupported)
		{
			m_Material = _E00E(m_Shader);
		}
		if (m_Material2 == null && m_Shader2 != null && m_Shader2.isSupported)
		{
			m_Material2 = _E00E(m_Shader2);
		}
		if (m_Material3 == null && m_Shader3 != null && m_Shader3.isSupported)
		{
			m_Material3 = _E00E(m_Shader3);
		}
		if (m_AOMaterial == null && m_AOShader != null && m_AOShader.isSupported)
		{
			m_AOMaterial = _E00E(m_AOShader);
		}
		if (!m_Shader.isSupported)
		{
			Debug.LogError(_E914._E000(65314));
			base.enabled = false;
			return false;
		}
		if (!m_Shader2.isSupported)
		{
			Debug.LogError(_E914._E000(65476));
			base.enabled = false;
			return false;
		}
		if (!m_Shader3.isSupported)
		{
			Debug.LogError(_E914._E000(65421));
			m_Shader3 = m_Shader;
			useRays = false;
		}
		if (!m_AOShader.isSupported)
		{
			Debug.LogError(_E914._E000(64546));
			m_AOShader = m_Shader;
			useAmbientObscurance = false;
		}
		if (useLut && threeDLookupTex == null && (bool)twoDLookupTex)
		{
			_E020(twoDLookupTex);
			if (threeDLookupTex == null)
			{
				useLut = false;
				Debug.LogWarning(_E914._E000(64716));
			}
		}
		if (useLut && useSecondLut && secondaryThreeDLookupTex == null && (bool)secondaryTwoDLookupTex)
		{
			_E020(secondaryTwoDLookupTex, _E001: true);
			if (secondaryThreeDLookupTex == null)
			{
				useSecondLut = false;
				Debug.LogWarning(_E914._E000(64661));
			}
		}
		return true;
	}

	public void _E010()
	{
		if (m_Material == null)
		{
			return;
		}
		m_Material.shaderKeywords = null;
		m_Material2.shaderKeywords = null;
		m_AOMaterial.shaderKeywords = null;
		if (useBloom)
		{
			if (bloomType == BloomType.Simple)
			{
				Shader.DisableKeyword(_E914._E000(64850));
				Shader.EnableKeyword(_E914._E000(64834));
				m_Material2.SetFloat(_E914._E000(64823), bloomIntensity);
				m_Material2.SetFloat(_E914._E000(64807), bloomThreshold);
				m_Material.SetFloat(_E914._E000(64823), bloomIntensity);
				m_Material.SetFloat(_E914._E000(64807), bloomThreshold);
				if (!this.m__E002.hdr)
				{
					Shader.EnableKeyword(_E914._E000(64791));
				}
				else
				{
					Shader.DisableKeyword(_E914._E000(64791));
				}
			}
			else if (bloomType == BloomType.HDR)
			{
				Shader.DisableKeyword(_E914._E000(64834));
				Shader.EnableKeyword(_E914._E000(64850));
				Shader.DisableKeyword(_E914._E000(64791));
				m_Material.SetFloat(_E914._E000(64807), bloomThreshold);
				m_Material2.SetFloat(_E914._E000(64807), bloomThreshold);
				m_Material2.SetFloat(_E914._E000(64823), bloomIntensity);
				m_Material.SetFloat(_E914._E000(64823), bloomIntensity);
			}
			float value = dirtIntensity * dirtIntensity;
			m_Material.SetFloat(_E914._E000(64783), value);
			m_Material2.SetFloat(_E914._E000(64783), value);
			if (useUIBlur)
			{
				Shader.EnableKeyword(_E914._E000(65016));
			}
			else
			{
				Shader.DisableKeyword(_E914._E000(65016));
			}
		}
		else
		{
			Shader.DisableKeyword(_E914._E000(64850));
			Shader.EnableKeyword(_E914._E000(64834));
			Shader.DisableKeyword(_E914._E000(64791));
			Shader.DisableKeyword(_E914._E000(65003));
			Shader.DisableKeyword(_E914._E000(64989));
			Shader.DisableKeyword(_E914._E000(65016));
		}
		_E011();
		if (useFog)
		{
			_E013(m_Material);
		}
		else
		{
			m_Material.SetFloat(_E914._E000(64973), 0f);
		}
		if (useVignette)
		{
			m_Material.SetFloat(_E914._E000(64959), vignetteStart);
			m_Material.SetFloat(_E914._E000(64936), vignetteEnd);
			m_Material.SetFloat(_E914._E000(64923), vignetteStrength);
			m_Material.SetColor(_E914._E000(64904), vignetteColor);
		}
		else
		{
			m_Material.SetFloat(_E914._E000(64923), 0f);
		}
		if (useNightVision)
		{
			m_Material.SetVector(_E914._E000(62073), m_NVColor);
			m_Material.SetVector(_E914._E000(62048), m_TargetBleachColor);
			m_Material.SetFloat(_E914._E000(62038), m_baseLightingContribution);
			m_Material.SetFloat(_E914._E000(62028), m_LightSensitivityMultiplier);
		}
		if (useNoise)
		{
			m_Material.SetVector(_E914._E000(61992), new Vector2(noiseIntensity * 0.01f, noiseIntensity));
			m_Material.SetTexture(_E914._E000(61976), noiseTexture);
			Vector2 vector = new Vector2(0.5f - Random.value, 0.5f - Random.value);
			m_Material.SetVector(_E914._E000(61958), vector);
		}
		if (useChromaticAberration)
		{
			float num = 0f;
			float value2 = chromaticIntensity * chromaticIntensity;
			num = ((aberrationType != AberrationType.Vertical) ? 0f : 1f);
			m_Material.SetFloat(_E914._E000(62194), value2);
			m_Material2.SetFloat(_E914._E000(62194), value2);
			m_Material.SetVector(_E914._E000(62182), new Vector4(chromaticDistanceOne, chromaticDistanceTwo, num, 0f));
			m_Material2.SetVector(_E914._E000(62182), new Vector4(chromaticDistanceOne, chromaticDistanceTwo, num, 0f));
		}
		else
		{
			m_Material.SetFloat(_E914._E000(62194), 0f);
		}
		if (useTonemap)
		{
			m_Material.SetVector(_E914._E000(62165), new Vector4(toneValues.x, toneValues.y, toneValues.z, toneValues.z));
			m_Material.SetVector(_E914._E000(62145), new Vector4(secondaryToneValues.x, secondaryToneValues.y, secondaryToneValues.z, secondaryToneValues.z));
		}
		if (useGammaCorrection)
		{
			m_Material.SetFloat(_E914._E000(62132), gammaValue);
		}
		else
		{
			m_Material.SetFloat(_E914._E000(62132), 0f);
		}
		if (useDof)
		{
			_E01A(m_Material);
		}
		if (useSharpen)
		{
			m_Material2.SetFloat(_E914._E000(62141), sharpenAmount);
		}
		if (useLensDirt)
		{
			m_Material.SetTexture(_E914._E000(62126), lensDirtTexture);
			m_Material2.SetTexture(_E914._E000(62126), lensDirtTexture);
		}
		else
		{
			m_Material.SetFloat(_E914._E000(64783), 0f);
		}
		if (useExposure)
		{
			m_Material.SetFloat(_E914._E000(62101), exposureLowerLimit);
			m_Material.SetFloat(_E914._E000(62089), exposureUpperLimit);
			m_Material.SetFloat(_E914._E000(62333), exposureMiddleGrey);
			m_Material2.SetFloat(_E914._E000(62289), exposureSpeed);
			m_Material2.SetFloat(_E914._E000(62101), exposureLowerLimit);
			m_Material2.SetFloat(_E914._E000(62089), exposureUpperLimit);
			m_Material2.SetFloat(_E914._E000(62333), exposureMiddleGrey);
			Shader.EnableKeyword(_E914._E000(62274));
		}
		else
		{
			Shader.DisableKeyword(_E914._E000(62274));
		}
		Shader.DisableKeyword(_E914._E000(62263));
		Shader.DisableKeyword(_E914._E000(62251));
		if (useDof)
		{
			if (dofSampleAmount == DoFSamples.Low)
			{
				Shader.EnableKeyword(_E914._E000(62263));
			}
			else if (dofSampleAmount == DoFSamples.Medium)
			{
				Shader.EnableKeyword(_E914._E000(62251));
			}
			else
			{
				Shader.EnableKeyword(_E914._E000(62251));
				Debug.LogWarning(_E914._E000(62239));
				dofSampleAmount = DoFSamples.Medium;
			}
			if (useNearDofBlur)
			{
				Shader.EnableKeyword(_E914._E000(61563));
			}
			else
			{
				Shader.DisableKeyword(_E914._E000(61563));
			}
		}
		else
		{
			Shader.DisableKeyword(_E914._E000(61563));
			if (useFullScreenBlur)
			{
				m_Material.EnableKeyword(_E914._E000(61563));
				m_Material2.EnableKeyword(_E914._E000(61563));
			}
			else
			{
				m_Material.DisableKeyword(_E914._E000(61563));
				m_Material2.DisableKeyword(_E914._E000(61563));
			}
		}
		_E015();
		_E016();
		if (!useLut)
		{
			m_Material.DisableKeyword(_E914._E000(61549));
			m_Material.DisableKeyword(_E914._E000(61506));
		}
		else if (this.m__E002.hdr)
		{
			m_Material.EnableKeyword(_E914._E000(61506));
			m_Material.DisableKeyword(_E914._E000(61549));
		}
		else
		{
			m_Material.EnableKeyword(_E914._E000(61549));
			m_Material.DisableKeyword(_E914._E000(61506));
		}
		if (useTonemap && tonemapType == TonemapType.Filmic)
		{
			m_Material.EnableKeyword(_E914._E000(61494));
			Shader.EnableKeyword(_E914._E000(61494));
			Shader.DisableKeyword(_E914._E000(61481));
			Shader.DisableKeyword(_E914._E000(61470));
		}
		else if (useTonemap && tonemapType == TonemapType.RomB)
		{
			m_Material.EnableKeyword(_E914._E000(61481));
			Shader.EnableKeyword(_E914._E000(61481));
			Shader.DisableKeyword(_E914._E000(61494));
			Shader.DisableKeyword(_E914._E000(61470));
		}
		else if (useTonemap && tonemapType == TonemapType.ACES)
		{
			m_Material.EnableKeyword(_E914._E000(61470));
			Shader.EnableKeyword(_E914._E000(61470));
			Shader.DisableKeyword(_E914._E000(61494));
			Shader.DisableKeyword(_E914._E000(61481));
		}
		else
		{
			Shader.DisableKeyword(_E914._E000(61494));
			Shader.DisableKeyword(_E914._E000(61481));
			Shader.DisableKeyword(_E914._E000(61470));
		}
		if (useNoise)
		{
			m_Material.SetFloat(_E914._E000(61683), 1f);
		}
		else
		{
			m_Material.SetFloat(_E914._E000(61683), 0f);
		}
		if (useNightVision)
		{
			m_Material.SetFloat(_E914._E000(61690), 1f);
			Shader.EnableKeyword(_E914._E000(61675));
		}
		else
		{
			m_Material.SetFloat(_E914._E000(61690), 0f);
			Shader.DisableKeyword(_E914._E000(61675));
		}
		if (useRays)
		{
			_E012(m_Material3);
			_E012(m_Material);
		}
		else
		{
			m_Material.SetFloat(_E914._E000(61661), 0f);
		}
		if (useAmbientObscurance)
		{
			if (!IsGBufferAvailable || UsingTerrain)
			{
				this.m__E002.depthTextureMode |= DepthTextureMode.Depth;
				this.m__E002.depthTextureMode |= DepthTextureMode.DepthNormals;
			}
			m_Material.SetFloat(_E914._E000(61642), aoIntensity);
			m_Material.SetFloat(_E914._E000(61621), aoLightingContribution);
			if (useAODistanceCutoff || useDof)
			{
				m_AOMaterial.EnableKeyword(_E914._E000(61615));
			}
			else
			{
				m_AOMaterial.DisableKeyword(_E914._E000(61615));
			}
			if (IsGBufferAvailable && !UsingTerrain)
			{
				m_AOMaterial.EnableKeyword(_E914._E000(61594));
			}
			else
			{
				m_AOMaterial.DisableKeyword(_E914._E000(61594));
			}
			if (aoSampleCount == SampleCount.Low)
			{
				m_AOMaterial.EnableKeyword(_E914._E000(61578));
				m_AOMaterial.DisableKeyword(_E914._E000(61820));
				m_AOMaterial.SetInt(_E914._E000(61782), aoSampleCountValue);
			}
			else
			{
				m_AOMaterial.EnableKeyword(_E914._E000(61820));
				m_AOMaterial.DisableKeyword(_E914._E000(61578));
				m_AOMaterial.SetInt(_E914._E000(61782), aoSampleCountValue);
			}
			m_AOMaterial.SetInt(_E914._E000(61767), aoSampleCountValue);
		}
		else
		{
			m_Material.SetFloat(_E914._E000(61642), aoMinIntensity);
		}
	}

	private void _E011()
	{
		if ((useBloom && !useBloomStability) || (useBloom && !this.m__E003))
		{
			Shader.EnableKeyword(_E914._E000(64989));
			Shader.DisableKeyword(_E914._E000(65003));
		}
		else if (useBloom && useBloomStability)
		{
			Shader.EnableKeyword(_E914._E000(65003));
			Shader.DisableKeyword(_E914._E000(64989));
		}
		else
		{
			Shader.DisableKeyword(_E914._E000(65003));
			Shader.DisableKeyword(_E914._E000(64989));
		}
		if (bloomUseScreenBlend)
		{
			Shader.EnableKeyword(_E914._E000(64791));
		}
		else
		{
			Shader.DisableKeyword(_E914._E000(64791));
		}
	}

	private void _E012(Material _E000)
	{
		_E000.SetFloat(_E914._E000(61661), rayWeight);
		_E000.SetColor(_E914._E000(61744), rayColor);
		_E000.SetColor(_E914._E000(61758), rayThreshold);
		if (!rayTransform)
		{
			_E000.SetVector(_E914._E000(61736), new Vector4(base.transform.position.x, base.transform.position.y, base.transform.position.z, 1f));
			return;
		}
		Vector3 vector = this.m__E002.WorldToViewportPoint(rayTransform.position);
		_E000.SetVector(_E914._E000(61736), new Vector4(vector.x, vector.y, vector.z, rayWeight));
		if (vector.z >= 0f)
		{
			_E000.SetColor(_E914._E000(61744), rayColor);
		}
		else
		{
			_E000.SetColor(_E914._E000(61744), Color.black);
		}
	}

	private void _E013(Material _E000)
	{
		_E000.SetFloat(_E914._E000(61723), fogHeight);
		_E000.SetFloat(_E914._E000(64973), 1f);
		_E000.SetFloat(_E914._E000(61696), fogDistance);
		_E000.SetFloat(_E914._E000(61939), fogStartPoint);
		_E000.SetColor(_E914._E000(61945), fogColor);
		_E000.SetColor(_E914._E000(61927), fogEndColor);
		if (fogAffectSkybox)
		{
			_E000.SetFloat(_E914._E000(61906), 1f);
		}
		else
		{
			_E000.SetFloat(_E914._E000(61906), 0.9999999f);
		}
		_E000.SetMatrix(_E914._E000(61891), this.m__E002.cameraToWorldMatrix);
	}

	private void _E014(Material _E000)
	{
		m_Material.SetFloat(_E914._E000(61621), aoLightingContribution);
		_E000.SetFloat(_E914._E000(61642), aoIntensity);
		_E000.SetFloat(_E914._E000(61902), aoRadius);
		_E000.SetFloat(_E914._E000(61876), aoBias * 0.02f);
		_E000.SetFloat(_E914._E000(61884), (!aoDownsample) ? 1f : 0.5f);
		if (useDof)
		{
			_E000.SetFloat(_E914._E000(61869), dofFocusPoint);
			_E000.SetFloat(_E914._E000(61851), dofFocusDistance);
		}
		else
		{
			_E000.SetFloat(_E914._E000(61869), aoDistanceCutoffStart);
			_E000.SetFloat(_E914._E000(61851), aoDistanceCutoffLength);
		}
		_E000.SetMatrix(_E914._E000(61828), this.m__E002.cameraToWorldMatrix);
		Matrix4x4 projectionMatrix = this.m__E002.projectionMatrix;
		_E000.SetVector(vector: new Vector4(-2f / ((float)Screen.width * projectionMatrix[0]), -2f / ((float)Screen.height * projectionMatrix[5]), (1f - projectionMatrix[2]) / projectionMatrix[0], (1f + projectionMatrix[6]) / projectionMatrix[5]), propertyName: _E914._E000(63097));
	}

	private void _E015()
	{
		if (useLut && (bool)twoDLookupTex && (bool)threeDLookupTex)
		{
			int width = threeDLookupTex.width;
			threeDLookupTex.wrapMode = TextureWrapMode.Clamp;
			m_Material.SetFloat(_E914._E000(63077), (float)(width - 1) / (1f * (float)width));
			m_Material.SetFloat(_E914._E000(63059), 1f / (2f * (float)width));
			m_Material.SetTexture(_E914._E000(63064), threeDLookupTex);
			m_Material.SetFloat(_E914._E000(63040), lutLerpAmount);
		}
		else
		{
			m_Material.SetFloat(_E914._E000(63040), 0f);
		}
	}

	private void _E016()
	{
		if (useSecondLut && (bool)secondaryTwoDLookupTex && (bool)secondaryThreeDLookupTex)
		{
			int width = secondaryThreeDLookupTex.width;
			secondaryThreeDLookupTex.wrapMode = TextureWrapMode.Clamp;
			m_Material.SetFloat(_E914._E000(63053), (float)(width - 1) / (1f * (float)width));
			m_Material.SetFloat(_E914._E000(63037), 1f / (2f * (float)width));
			m_Material.SetTexture(_E914._E000(63020), secondaryThreeDLookupTex);
			m_Material.SetFloat(_E914._E000(63006), secondaryLutLerpAmount);
		}
		else
		{
			m_Material.SetFloat(_E914._E000(63006), 0f);
		}
	}

	public void _E017(Transform _E000)
	{
		dofFocusTransform = _E000;
	}

	public void _E018(Vector3 _E000)
	{
		dofFocusPoint = Vector3.Distance(this.m__E002.transform.position, _E000);
	}

	public void _E019()
	{
		dofFocusTransform = null;
	}

	private void _E01A(Material _E000)
	{
		if ((bool)dofFocusTransform)
		{
			_E000.SetFloat(_E914._E000(62989), Vector3.Distance(base.transform.position, dofFocusTransform.position));
		}
		else
		{
			_E000.SetFloat(_E914._E000(62989), dofFocusPoint);
		}
		_E000.SetFloat(_E914._E000(63230), dofFocusDistance);
		_E000.SetFloat(_E914._E000(63212), dofRadius);
		_E000.SetFloat(_E914._E000(63193), dofBokehFactor);
		if (useNearDofBlur)
		{
			_E000.SetFloat(_E914._E000(63174), 1f);
			_E000.SetFloat(_E914._E000(63158), dofNearFocusDistance);
		}
		else
		{
			_E000.SetFloat(_E914._E000(63174), 0f);
		}
		if (dofBlurSkybox)
		{
			_E000.SetFloat(_E914._E000(63144), 1f);
		}
		else
		{
			_E000.SetFloat(_E914._E000(63144), 0.9999999f);
		}
	}

	private void _E01B(RenderTexture _E000, RenderTextureFormat _E001)
	{
		RenderTexture renderTexture = RenderTexture.GetTemporary(_E000.width / 2, _E000.width / 2, 0, _E001);
		renderTexture.filterMode = FilterMode.Bilinear;
		Graphics.Blit(_E000, renderTexture, m_Material2, 3);
		int num = histWidth;
		while (renderTexture.height > num || renderTexture.width > num)
		{
			int num2 = renderTexture.width / 2;
			if (num2 < num)
			{
				num2 = num;
			}
			int num3 = renderTexture.height / 2;
			if (num3 < num)
			{
				num3 = num;
			}
			RenderTexture temporary = RenderTexture.GetTemporary(num2, num3, 0, _E001);
			Graphics.Blit(renderTexture, temporary, m_Material2, 2);
			RenderTexture.ReleaseTemporary(renderTexture);
			renderTexture = temporary;
		}
		this.m__E005.MarkRestoreExpected();
		int pass = 4;
		if (this.m__E006)
		{
			Graphics.Blit(renderTexture, this.m__E005);
		}
		else
		{
			Graphics.Blit(renderTexture, this.m__E005, m_Material2, pass);
		}
		m_Material.SetTexture(_E914._E000(63129), this.m__E005);
		m_Material2.SetTexture(_E914._E000(63129), this.m__E005);
		RenderTexture.ReleaseTemporary(renderTexture);
	}

	private RenderTexture _E01C(RenderTexture _E000, int _E001 = 1)
	{
		for (int i = 0; i < _E001; i++)
		{
			Vector2 vector = new Vector2(0f, 1f);
			RenderTexture temporary = RenderTexture.GetTemporary(_E000.width, _E000.height, 0, RenderTextureFormat.DefaultHDR);
			m_Material2.SetVector(_E914._E000(63118), vector);
			Graphics.Blit(_E000, temporary, m_Material2, 8);
			vector = new Vector2(1f, 0f);
			m_Material2.SetVector(_E914._E000(63118), vector);
			Graphics.Blit(temporary, _E000, m_Material2, 8);
			RenderTexture.ReleaseTemporary(temporary);
		}
		RenderTexture.ReleaseTemporary(_E000);
		return _E000;
	}

	private void Start()
	{
		if (GetComponent<SSAOMask>() == null)
		{
			base.gameObject.AddComponent<SSAOMask>();
		}
	}

	[ImageEffectTransformsToLDR]
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		bool flag = true;
		if (this.m__E000)
		{
			Graphics.Blit(source, destination);
			this.m__E000 = false;
			return;
		}
		if (!_E00F() || !flag)
		{
			Graphics.Blit(source, destination);
			return;
		}
		_E010();
		if (threeDLookupTex == null && useLut)
		{
			_E01E();
		}
		if (secondaryThreeDLookupTex == null && useSecondLut)
		{
			_E01E(_E000: true);
		}
		RenderTextureFormat renderTextureFormat = RenderTextureFormat.ARGBFloat;
		renderTextureFormat = ((!this.m__E002.hdr) ? RenderTextureFormat.Default : RenderTextureFormat.DefaultHDR);
		if (isParentPrism)
		{
			if (!this.m__E001 || this.m__E001.width != source.width || this.m__E001.height != source.height)
			{
				this.m__E001 = new RenderTexture(source.width, source.height, 16, RenderTextureFormat.RHalf, RenderTextureReadWrite.Linear);
			}
			Graphics.SetRenderTarget(this.m__E001);
			GL.Clear(clearDepth: true, clearColor: true, Color.white);
			Graphics.Blit(source, this.m__E001, m_Material3, 5);
			Shader.SetGlobalTexture(_E914._E000(63354), this.m__E001);
			if (debugDofPass)
			{
				Graphics.Blit(this.m__E001, destination, m_Material3, 6);
				return;
			}
		}
		int num = 1;
		if (aoDownsample)
		{
			num = 2;
		}
		int width = source.width / num;
		int height = source.height / num;
		int width2 = source.width / 4;
		int height2 = source.height / 4;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, this._E000, RenderTextureReadWrite.Linear);
		RenderTexture temporary2 = RenderTexture.GetTemporary(source.width, source.height, 0, renderTextureFormat);
		RenderTexture temporary3 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.Default);
		RenderTexture temporary4 = RenderTexture.GetTemporary(width2, height2, 0, RenderTextureFormat.Default);
		RenderTexture temporary5 = RenderTexture.GetTemporary(source.width / 2, source.height / 2, 0, renderTextureFormat);
		RenderTexture temporary6 = RenderTexture.GetTemporary(source.width, source.height, 0, renderTextureFormat);
		if (useAmbientObscurance)
		{
			_E014(m_AOMaterial);
			Graphics.Blit(null, temporary, m_AOMaterial, 0);
			if (aoBlurType == AOBlurType.Fast)
			{
				for (int i = 0; i < aoBlurIterations; i++)
				{
					m_AOMaterial.SetVector(_E914._E000(63474), new Vector4(-1f, 0f, 0f, 0f));
					RenderTexture temporary7 = RenderTexture.GetTemporary(width, height, 0, this._E000, RenderTextureReadWrite.Linear);
					Graphics.Blit(temporary, temporary7, m_AOMaterial, (int)aoBlurType);
					RenderTexture.ReleaseTemporary(temporary);
					m_AOMaterial.SetVector(_E914._E000(63474), new Vector4(0f, 1f, 0f, 0f));
					temporary = RenderTexture.GetTemporary(width, height, 0, this._E000, RenderTextureReadWrite.Linear);
					Graphics.Blit(temporary7, temporary, m_AOMaterial, (int)aoBlurType);
					RenderTexture.ReleaseTemporary(temporary7);
				}
			}
			else
			{
				for (int j = 0; j < aoBlurIterations; j++)
				{
					for (int k = 0; k < 2; k++)
					{
						m_AOMaterial.SetVector(_E914._E000(63474), new Vector4(-1f, 0f, 0f, 0f));
						RenderTexture temporary7 = RenderTexture.GetTemporary(width, height, 0, this._E000, RenderTextureReadWrite.Linear);
						Graphics.Blit(temporary, temporary7, m_AOMaterial, (int)(aoBlurType + k));
						RenderTexture.ReleaseTemporary(temporary);
						m_AOMaterial.SetVector(_E914._E000(63474), new Vector4(0f, 1f, 0f, 0f));
						temporary = RenderTexture.GetTemporary(width, height, 0, this._E000, RenderTextureReadWrite.Linear);
						Graphics.Blit(temporary7, temporary, m_AOMaterial, (int)(aoBlurType + k));
						RenderTexture.ReleaseTemporary(temporary7);
					}
				}
			}
			if (aoShowDebug)
			{
				Graphics.Blit(temporary, destination, m_AOMaterial, 2);
				goto IL_0e8a;
			}
			m_Material.SetTexture(_E914._E000(63484), temporary);
			if (isParentPrism)
			{
				Shader.SetGlobalFloat(_E914._E000(61642), aoIntensity);
				Shader.SetGlobalTexture(_E914._E000(63484), temporary);
			}
		}
		if (useMedianDoF)
		{
			Graphics.Blit(source, temporary5, m_Material2, 6);
			m_Material.SetTexture(_E914._E000(63313), temporary5);
			m_Material.SetFloat(_E914._E000(63323), 1f);
		}
		else
		{
			m_Material.SetTexture(_E914._E000(63313), source);
			m_Material.SetFloat(_E914._E000(63323), 0f);
		}
		if (debugDofPass && useDof)
		{
			_E01A(m_Material2);
			Graphics.Blit(source, destination, m_Material2, 9);
		}
		else
		{
			if (useExposure)
			{
				if (useMedianDoF)
				{
					_E01B(temporary5, renderTextureFormat);
				}
				else
				{
					_E01B(source, renderTextureFormat);
				}
				if (debugViewExposure)
				{
					Graphics.Blit(source, destination, m_Material2, 11);
					goto IL_0e8a;
				}
			}
			if (useBloom)
			{
				if (bloomType == BloomType.HDR)
				{
					bloomDownsample = 2;
				}
				int num2 = source.width / bloomDownsample;
				int num3 = source.height / bloomDownsample;
				RenderTexture temporary8 = RenderTexture.GetTemporary(num2, num3, 0, renderTextureFormat);
				temporary8.filterMode = FilterMode.Bilinear;
				if (useMedianDoF)
				{
					if (useBloomStability)
					{
						Graphics.Blit(temporary5, temporary8, m_Material2, 6);
					}
					else
					{
						Graphics.Blit(temporary5, temporary8, m_Material2, 6);
					}
				}
				else
				{
					Graphics.Blit(source, temporary8, m_Material2, 6);
				}
				if (useRays)
				{
					Graphics.Blit(temporary8, temporary4, m_Material2, 2);
					_E01D(temporary4);
					if (raysShowDebug)
					{
						Graphics.Blit(temporary4, destination);
						RenderTexture.ReleaseTemporary(temporary8);
						goto IL_0e8a;
					}
				}
				RenderTexture renderTexture = RenderTexture.GetTemporary(num2, num3, 0, renderTextureFormat);
				if (bloomType == BloomType.Simple)
				{
					int num4 = 0;
					Graphics.Blit(temporary8, renderTexture, m_Material2, 5);
					for (int l = 0; l < bloomBlurPasses; l++)
					{
						RenderTexture temporary9 = RenderTexture.GetTemporary(num2, num3, 0, renderTextureFormat);
						m_Material2.SetInt(_E914._E000(63303), l + num4);
						Graphics.Blit(renderTexture, temporary9, m_Material2, 7);
						if (useUIBlur && uiBlurGrabTextureFromPassNumber == l && this.m__E004.width > 0 && this.m__E004.height > 0)
						{
							Graphics.Blit(temporary9, this.m__E004);
							Shader.SetGlobalTexture(_E914._E000(63286), this.m__E004);
						}
						RenderTexture.ReleaseTemporary(renderTexture);
						renderTexture = temporary9;
					}
					m_Material.SetTexture(_E914._E000(63268), renderTexture);
					if (debugBloomTex)
					{
						m_Material3.SetFloat(_E914._E000(64807), bloomThreshold);
						m_Material3.SetFloat(_E914._E000(64823), bloomIntensity);
						Graphics.Blit(renderTexture, destination, m_Material3, 4);
						RenderTexture.ReleaseTemporary(temporary8);
						RenderTexture.ReleaseTemporary(renderTexture);
						goto IL_0e8a;
					}
					if ((bool)this.m__E003 && useBloomStability)
					{
						m_Material.SetTexture(_E914._E000(63276), this.m__E003);
					}
					if ((bool)this.m__E003)
					{
						RenderTexture.ReleaseTemporary(this.m__E003);
						this.m__E003 = null;
					}
					if (useBloomStability)
					{
						this.m__E003 = RenderTexture.GetTemporary(num2, num3, 0, renderTextureFormat);
						this.m__E003.filterMode = FilterMode.Bilinear;
						Graphics.Blit(renderTexture, this.m__E003);
					}
					RenderTexture.ReleaseTemporary(temporary8);
				}
				else if (bloomType == BloomType.HDR)
				{
					RenderTexture temporary10 = RenderTexture.GetTemporary(num2 / 2, num3 / 2, 0, renderTextureFormat);
					temporary8.filterMode = FilterMode.Bilinear;
					RenderTexture temporary11 = RenderTexture.GetTemporary(num2 / 4, num3 / 4, 0, renderTextureFormat);
					temporary8.filterMode = FilterMode.Bilinear;
					RenderTexture temporary12 = RenderTexture.GetTemporary(num2 / 8, num3 / 8, 0, renderTextureFormat);
					temporary8.filterMode = FilterMode.Bilinear;
					Graphics.Blit(source, temporary8, m_Material2, 10);
					Graphics.Blit(temporary8, temporary10, m_Material2, 2);
					Graphics.Blit(temporary10, temporary11, m_Material2, 2);
					Graphics.Blit(temporary11, temporary12, m_Material2, 6);
					temporary8 = _E01C(temporary8);
					temporary10 = _E01C(temporary10);
					temporary11 = _E01C(temporary11, 2);
					temporary12 = _E01C(temporary12, 4);
					m_Material.SetTexture(_E914._E000(63268), temporary8);
					m_Material.SetTexture(_E914._E000(63258), temporary10);
					m_Material.SetTexture(_E914._E000(63234), temporary11);
					m_Material.SetTexture(_E914._E000(63242), temporary12);
					if ((bool)this.m__E003 && useBloomStability)
					{
						m_Material.SetTexture(_E914._E000(63276), this.m__E003);
					}
					if ((bool)this.m__E003)
					{
						RenderTexture.ReleaseTemporary(this.m__E003);
						this.m__E003 = null;
					}
					if (useBloomStability)
					{
						this.m__E003 = RenderTexture.GetTemporary(num2, num3, 0, renderTextureFormat);
						this.m__E003.filterMode = FilterMode.Bilinear;
						Graphics.Blit(temporary8, this.m__E003);
					}
					if (useUIBlur && this.m__E004.width > 0 && this.m__E004.height > 0)
					{
						Graphics.Blit(temporary8, this.m__E004);
						Shader.SetGlobalTexture(_E914._E000(63286), this.m__E004);
					}
					if (debugBloomTex)
					{
						m_Material3.EnableKeyword(_E914._E000(64850));
						m_Material3.EnableKeyword(_E914._E000(64989));
						m_Material3.SetTexture(_E914._E000(63268), temporary8);
						m_Material3.SetTexture(_E914._E000(63258), temporary10);
						m_Material3.SetTexture(_E914._E000(63234), temporary11);
						m_Material3.SetTexture(_E914._E000(63242), temporary12);
						m_Material3.SetFloat(_E914._E000(64823), bloomIntensity);
						Graphics.Blit(temporary8, destination, m_Material3, 4);
						goto IL_0e8a;
					}
				}
				if (useSharpen)
				{
					Graphics.Blit(source, temporary3, m_Material, 0);
					RenderTexture temporary13 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.Default);
					Graphics.Blit(temporary3, temporary13, m_Material2, 0);
					Graphics.Blit(temporary13, destination);
					RenderTexture.ReleaseTemporary(temporary13);
				}
				else if (forceSecondChromaticPass)
				{
					Graphics.Blit(source, temporary3, m_Material, 0);
					if (useChromaticBlur)
					{
						Vector2 vector = new Vector2(0f, 1f * chromaticBlurWidth);
						RenderTexture temporary14 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.Default);
						m_Material2.SetVector(_E914._E000(63118), vector);
						Graphics.Blit(temporary3, temporary14, m_Material2, 12);
						vector = new Vector2(1f * chromaticBlurWidth, 0f);
						RenderTexture temporary15 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.Default);
						m_Material2.SetVector(_E914._E000(63118), vector);
						Graphics.Blit(temporary14, temporary15, m_Material2, 12);
						RenderTexture temporary16 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.Default);
						Graphics.Blit(temporary15, temporary16, m_Material2, 1);
						Graphics.Blit(temporary16, destination);
						RenderTexture.ReleaseTemporary(temporary14);
						RenderTexture.ReleaseTemporary(temporary15);
						RenderTexture.ReleaseTemporary(temporary16);
					}
					else
					{
						RenderTexture temporary17 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.Default);
						Graphics.Blit(temporary3, temporary17, m_Material2, 1);
						Graphics.Blit(temporary17, destination);
						RenderTexture.ReleaseTemporary(temporary17);
					}
				}
				else
				{
					Graphics.Blit(source, destination, m_Material, 0);
				}
				RenderTexture.ReleaseTemporary(renderTexture);
			}
			else
			{
				if (useRays)
				{
					int width3 = source.width / 2;
					int height3 = source.height / 2;
					RenderTexture temporary18 = RenderTexture.GetTemporary(width3, height3, 0, renderTextureFormat);
					temporary18.filterMode = FilterMode.Bilinear;
					if (useMedianDoF)
					{
						Graphics.Blit(temporary5, temporary18, m_Material2, 2);
					}
					else
					{
						Graphics.Blit(source, temporary18, m_Material2, 2);
					}
					Graphics.Blit(temporary18, temporary4, m_Material2, 2);
					_E01D(temporary4);
					if (raysShowDebug)
					{
						Graphics.Blit(temporary4, destination);
						RenderTexture.ReleaseTemporary(temporary18);
						goto IL_0e8a;
					}
					RenderTexture.ReleaseTemporary(temporary18);
				}
				if (useSharpen)
				{
					Graphics.Blit(source, temporary3, m_Material, 0);
					RenderTexture temporary19 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.Default);
					Graphics.Blit(temporary3, temporary19, m_Material2, 0);
					Graphics.Blit(temporary19, destination);
					RenderTexture.ReleaseTemporary(temporary19);
				}
				else if (forceSecondChromaticPass)
				{
					Graphics.Blit(source, temporary3, m_Material, 0);
					if (useChromaticBlur)
					{
						Vector2 vector2 = new Vector2(0f, 1f * chromaticBlurWidth);
						RenderTexture temporary20 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.Default);
						m_Material2.SetVector(_E914._E000(63118), vector2);
						Graphics.Blit(temporary3, temporary20, m_Material2, 12);
						vector2 = new Vector2(1f * chromaticBlurWidth, 0f);
						RenderTexture temporary21 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.Default);
						m_Material2.SetVector(_E914._E000(63118), vector2);
						Graphics.Blit(temporary20, temporary21, m_Material2, 12);
						RenderTexture temporary22 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.Default);
						Graphics.Blit(temporary21, temporary22, m_Material2, 1);
						Graphics.Blit(temporary22, destination);
						RenderTexture.ReleaseTemporary(temporary20);
						RenderTexture.ReleaseTemporary(temporary21);
						RenderTexture.ReleaseTemporary(temporary22);
					}
					else
					{
						RenderTexture temporary23 = RenderTexture.GetTemporary(source.width, source.height, 0, RenderTextureFormat.Default);
						Graphics.Blit(temporary3, temporary23, m_Material2, 1);
						Graphics.Blit(temporary23, destination);
						RenderTexture.ReleaseTemporary(temporary23);
					}
				}
				else
				{
					Graphics.Blit(source, destination, m_Material, 0);
				}
			}
		}
		goto IL_0e8a;
		IL_0e8a:
		RenderTexture.ReleaseTemporary(temporary4);
		RenderTexture.ReleaseTemporary(temporary3);
		RenderTexture.ReleaseTemporary(temporary2);
		RenderTexture.ReleaseTemporary(temporary5);
		RenderTexture.ReleaseTemporary(temporary6);
		RenderTexture.ReleaseTemporary(temporary);
		this.m__E006 = false;
	}

	private void _E01D(RenderTexture _E000)
	{
		RenderTexture temporary = RenderTexture.GetTemporary(_E000.width, _E000.height, 0, RenderTextureFormat.Default);
		RenderTexture temporary2 = RenderTexture.GetTemporary(_E000.width, _E000.height, 0, RenderTextureFormat.Default);
		Graphics.Blit(_E000, temporary, m_Material3, 0);
		Graphics.Blit(temporary, temporary2, m_Material3, 1);
		m_Material.SetTexture(_E914._E000(63461), temporary2);
		RenderTexture.ReleaseTemporary(temporary);
		RenderTexture.ReleaseTemporary(temporary2);
	}

	public void _E01E(bool _E000 = false)
	{
		int num = 16;
		Color[] array = new Color[num * num * num];
		float num2 = 1f / (1f * (float)num - 1f);
		for (int i = 0; i < num; i++)
		{
			for (int j = 0; j < num; j++)
			{
				for (int k = 0; k < num; k++)
				{
					ref Color reference = ref array[i + j * num + k * num * num];
					reference = new Color((float)i * 1f * num2, (float)j * 1f * num2, (float)k * 1f * num2, 1f);
				}
			}
		}
		if (!_E000)
		{
			if ((bool)threeDLookupTex)
			{
				Object.DestroyImmediate(threeDLookupTex);
			}
			threeDLookupTex = new Texture3D(num, num, num, TextureFormat.ARGB32, mipmap: false);
			threeDLookupTex.SetPixels(array);
			threeDLookupTex.Apply();
			basedOnTempTex = string.Empty;
		}
		else
		{
			if ((bool)secondaryThreeDLookupTex)
			{
				Object.DestroyImmediate(secondaryThreeDLookupTex);
			}
			secondaryThreeDLookupTex = new Texture3D(num, num, num, TextureFormat.ARGB32, mipmap: false);
			secondaryThreeDLookupTex.SetPixels(array);
			secondaryThreeDLookupTex.Apply();
			secondaryBasedOnTempTex = string.Empty;
		}
	}

	public bool _E01F(Texture2D _E000)
	{
		if (!_E000)
		{
			return false;
		}
		if (_E000.height != Mathf.FloorToInt(Mathf.Sqrt(_E000.width)))
		{
			return false;
		}
		return true;
	}

	public void _E020(Texture2D _E000, bool _E001 = false)
	{
		if ((bool)_E000)
		{
			int num = _E000.width * _E000.height;
			num = _E000.height;
			if (!_E01F(_E000))
			{
				Debug.LogWarning(_E914._E000(63440) + _E000.name + _E914._E000(63434));
				if (!_E001)
				{
					secondaryBasedOnTempTex = string.Empty;
				}
				else
				{
					basedOnTempTex = string.Empty;
				}
				return;
			}
			Color[] pixels = _E000.GetPixels();
			Color[] array = new Color[pixels.Length];
			for (int i = 0; i < num; i++)
			{
				for (int j = 0; j < num; j++)
				{
					for (int k = 0; k < num; k++)
					{
						int num2 = num - j - 1;
						ref Color reference = ref array[i + j * num + k * num * num];
						reference = pixels[k * num + i + num2 * num * num];
					}
				}
			}
			if (!_E001)
			{
				if ((bool)threeDLookupTex)
				{
					Object.DestroyImmediate(threeDLookupTex);
				}
				threeDLookupTex = new Texture3D(num, num, num, TextureFormat.ARGB32, mipmap: false);
				threeDLookupTex.SetPixels(array);
				threeDLookupTex.Apply();
				basedOnTempTex = _E000.name;
				twoDLookupTex = _E000;
			}
			else
			{
				if ((bool)secondaryThreeDLookupTex)
				{
					Object.DestroyImmediate(secondaryThreeDLookupTex);
				}
				secondaryThreeDLookupTex = new Texture3D(num, num, num, TextureFormat.ARGB32, mipmap: false);
				secondaryThreeDLookupTex.SetPixels(array);
				secondaryThreeDLookupTex.Apply();
				secondaryBasedOnTempTex = _E000.name;
				secondaryTwoDLookupTex = _E000;
			}
		}
		else
		{
			Debug.LogError(_E914._E000(63397));
			base.enabled = false;
		}
	}
}
