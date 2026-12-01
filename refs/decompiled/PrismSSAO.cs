using Prism.Utils;
using UnityEngine;

[RequireComponent(typeof(Camera))]
[AddComponentMenu("PRISM/Prism Effects SSAO")]
[ExecuteInEditMode]
public class PrismSSAO : MonoBehaviour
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

	public Texture2D lensDirtTexture;

	public bool useLensDirt = true;

	private bool m__E003 = true;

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

	[Space(10f)]
	public bool advancedVignette;

	public bool advancedAO;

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

	public Camera _E000()
	{
		if (this.m__E002 == null)
		{
			this.m__E002 = GetComponent<Camera>();
		}
		return this.m__E002;
	}

	public void _E001(PrismPreset _E000)
	{
		if (!_E000)
		{
			useAmbientObscurance = true;
			return;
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
		Reset();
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
		this.m__E002.depthTextureMode |= DepthTextureMode.Depth;
		if (useAmbientObscurance && (!IsGBufferAvailable || UsingTerrain))
		{
			this.m__E002.depthTextureMode |= DepthTextureMode.Depth;
			this.m__E002.depthTextureMode |= DepthTextureMode.DepthNormals;
		}
		this.m__E003 = true;
	}

	[ContextMenu("DontRenderDepthTexture")]
	private void _E002()
	{
		this.m__E002.depthTextureMode = DepthTextureMode.None;
	}

	private void OnDestroy()
	{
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

	public void Reset()
	{
		OnDisable();
		OnEnable();
	}

	private bool _E004()
	{
		if (m_Material == null && m_Shader != null && m_Shader.isSupported)
		{
			m_Material = _E003(m_Shader);
		}
		if (m_Material2 == null && m_Shader2 != null && m_Shader2.isSupported)
		{
			m_Material2 = _E003(m_Shader2);
		}
		if (m_Material3 == null && m_Shader3 != null && m_Shader3.isSupported)
		{
			m_Material3 = _E003(m_Shader3);
		}
		if (m_AOMaterial == null && m_AOShader != null && m_AOShader.isSupported)
		{
			m_AOMaterial = _E003(m_AOShader);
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
		}
		if (!m_AOShader.isSupported)
		{
			Debug.LogError(_E914._E000(64546));
			m_AOShader = m_Shader;
			useAmbientObscurance = false;
		}
		return true;
	}

	public void _E005()
	{
		if (m_Material == null)
		{
			return;
		}
		m_Material.shaderKeywords = null;
		m_Material2.shaderKeywords = null;
		m_AOMaterial.shaderKeywords = null;
		m_Material.SetFloat(_E914._E000(64973), 0f);
		m_Material.SetFloat(_E914._E000(64923), 0f);
		m_Material.SetFloat(_E914._E000(62194), 0f);
		m_Material.SetFloat(_E914._E000(62132), 0f);
		m_Material.SetFloat(_E914._E000(64783), 0f);
		Shader.DisableKeyword(_E914._E000(62274));
		m_Material.SetFloat(_E914._E000(63040), 0f);
		m_Material.SetFloat(_E914._E000(63006), 0f);
		m_Material.DisableKeyword(_E914._E000(61549));
		m_Material.DisableKeyword(_E914._E000(61506));
		Shader.DisableKeyword(_E914._E000(61494));
		Shader.DisableKeyword(_E914._E000(61481));
		Shader.DisableKeyword(_E914._E000(61470));
		m_Material.SetFloat(_E914._E000(61683), 0f);
		m_Material.SetFloat(_E914._E000(61690), 0f);
		Shader.DisableKeyword(_E914._E000(61675));
		m_Material.SetFloat(_E914._E000(61661), 0f);
		if (useAmbientObscurance)
		{
			if (!IsGBufferAvailable || UsingTerrain)
			{
				this.m__E002.depthTextureMode |= DepthTextureMode.Depth;
				this.m__E002.depthTextureMode |= DepthTextureMode.DepthNormals;
			}
			m_Material.SetFloat(_E914._E000(61642), aoIntensity);
			m_Material.SetFloat(_E914._E000(61621), aoLightingContribution);
			if (useAODistanceCutoff)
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

	private void _E006(Material _E000)
	{
		m_Material.SetFloat(_E914._E000(61621), aoLightingContribution);
		_E000.SetFloat(_E914._E000(61642), aoIntensity);
		_E000.SetFloat(_E914._E000(61902), aoRadius);
		_E000.SetFloat(_E914._E000(61876), aoBias * 0.02f);
		_E000.SetFloat(_E914._E000(61884), (!aoDownsample) ? 1f : 0.5f);
		_E000.SetFloat(_E914._E000(61869), aoDistanceCutoffStart);
		_E000.SetFloat(_E914._E000(61851), aoDistanceCutoffLength);
		_E000.SetMatrix(_E914._E000(61828), this.m__E002.cameraToWorldMatrix);
		Matrix4x4 projectionMatrix = this.m__E002.projectionMatrix;
		_E000.SetVector(vector: new Vector4(-2f / ((float)Screen.width * projectionMatrix[0]), -2f / ((float)Screen.height * projectionMatrix[5]), (1f - projectionMatrix[2]) / projectionMatrix[0], (1f + projectionMatrix[6]) / projectionMatrix[5]), propertyName: _E914._E000(63097));
	}

	private void Start()
	{
		if (GetComponent<SSAOMask>() == null)
		{
			base.gameObject.AddComponent<SSAOMask>();
		}
	}

	[ImageEffectOpaque]
	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		bool flag = true;
		if (this.m__E000)
		{
			Graphics.Blit(source, destination);
			this.m__E000 = false;
			return;
		}
		if (!_E004() || !flag)
		{
			Graphics.Blit(source, destination);
			return;
		}
		_E005();
		int num = 1;
		if (aoDownsample)
		{
			num = 2;
		}
		int width = source.width / num;
		int height = source.height / num;
		RenderTexture temporary = RenderTexture.GetTemporary(width, height, 0, this._E000, RenderTextureReadWrite.Linear);
		_E006(m_AOMaterial);
		Graphics.Blit(null, temporary, m_AOMaterial, 0);
		if (aoBlurType == AOBlurType.Fast)
		{
			for (int i = 0; i < aoBlurIterations; i++)
			{
				m_AOMaterial.SetVector(_E914._E000(63474), new Vector4(-1f, 0f, 0f, 0f));
				RenderTexture temporary2 = RenderTexture.GetTemporary(width, height, 0, this._E000, RenderTextureReadWrite.Linear);
				Graphics.Blit(temporary, temporary2, m_AOMaterial, (int)aoBlurType);
				RenderTexture.ReleaseTemporary(temporary);
				m_AOMaterial.SetVector(_E914._E000(63474), new Vector4(0f, 1f, 0f, 0f));
				temporary = RenderTexture.GetTemporary(width, height, 0, this._E000, RenderTextureReadWrite.Linear);
				Graphics.Blit(temporary2, temporary, m_AOMaterial, (int)aoBlurType);
				RenderTexture.ReleaseTemporary(temporary2);
			}
		}
		else
		{
			for (int j = 0; j < aoBlurIterations; j++)
			{
				for (int k = 0; k < 2; k++)
				{
					m_AOMaterial.SetVector(_E914._E000(63474), new Vector4(-1f, 0f, 0f, 0f));
					RenderTexture temporary2 = RenderTexture.GetTemporary(width, height, 0, this._E000, RenderTextureReadWrite.Linear);
					Graphics.Blit(temporary, temporary2, m_AOMaterial, (int)(aoBlurType + k));
					RenderTexture.ReleaseTemporary(temporary);
					m_AOMaterial.SetVector(_E914._E000(63474), new Vector4(0f, 1f, 0f, 0f));
					temporary = RenderTexture.GetTemporary(width, height, 0, this._E000, RenderTextureReadWrite.Linear);
					Graphics.Blit(temporary2, temporary, m_AOMaterial, (int)(aoBlurType + k));
					RenderTexture.ReleaseTemporary(temporary2);
				}
			}
		}
		if (aoShowDebug)
		{
			Graphics.Blit(temporary, destination, m_AOMaterial, 2);
		}
		else
		{
			m_Material.SetTexture(_E914._E000(63484), temporary);
			if (isParentPrism)
			{
				Shader.SetGlobalFloat(_E914._E000(61642), aoIntensity);
				Shader.SetGlobalTexture(_E914._E000(63484), temporary);
			}
			Graphics.Blit(source, destination, m_Material, 0);
		}
		RenderTexture.ReleaseTemporary(temporary);
		this.m__E003 = false;
	}
}
