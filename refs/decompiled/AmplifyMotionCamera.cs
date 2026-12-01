using System.Collections.Generic;
using AmplifyMotion;
using UnityEngine;
using UnityEngine.Rendering;

[AddComponentMenu("")]
[RequireComponent(typeof(Camera))]
public class AmplifyMotionCamera : MonoBehaviour
{
	private const CameraEvent m_renderCBEvent = CameraEvent.BeforeImageEffects;

	internal AmplifyMotionEffectBase Instance;

	internal Matrix4x4 PrevViewProjMatrix;

	internal Matrix4x4 ViewProjMatrix;

	internal Matrix4x4 InvViewProjMatrix;

	internal Matrix4x4 PrevViewProjMatrixRT;

	internal Matrix4x4 ViewProjMatrixRT;

	internal Transform Transform;

	private bool m_linked;

	private bool m_initialized;

	private bool m_starting = true;

	private bool m_autoStep = true;

	private bool m_step;

	private bool m_overlay;

	private Camera m_camera;

	private int m_prevFrameCount;

	private HashSet<AmplifyMotionObjectBase> m_affectedObjectsTable = new HashSet<AmplifyMotionObjectBase>();

	private AmplifyMotionObjectBase[] m_affectedObjects;

	private bool m_affectedObjectsChanged = true;

	private CommandBuffer m_renderCB;

	public bool Initialized => m_initialized;

	public bool AutoStep => m_autoStep;

	public bool Overlay => m_overlay;

	public Camera Camera => m_camera;

	public void _E000(AmplifyMotionObjectBase _E000)
	{
		m_affectedObjectsTable.Add(_E000);
		m_affectedObjectsChanged = true;
	}

	public void _E001(AmplifyMotionObjectBase _E000)
	{
		m_affectedObjectsTable.Remove(_E000);
		m_affectedObjectsChanged = true;
	}

	private void _E002()
	{
		if (m_affectedObjects == null || m_affectedObjectsTable.Count != m_affectedObjects.Length)
		{
			m_affectedObjects = new AmplifyMotionObjectBase[m_affectedObjectsTable.Count];
		}
		m_affectedObjectsTable.CopyTo(m_affectedObjects);
		m_affectedObjectsChanged = false;
	}

	public void _E003(AmplifyMotionEffectBase _E000, bool _E001)
	{
		Instance = _E000;
		m_camera = GetComponent<Camera>();
		m_camera.depthTextureMode |= DepthTextureMode.Depth;
		_E005();
		m_overlay = _E001;
		m_linked = true;
	}

	public void _E004()
	{
		m_step = false;
		_E00A();
		m_initialized = true;
	}

	private void _E005()
	{
		_E006();
		m_renderCB = new CommandBuffer();
		m_renderCB.name = _E914._E000(20034);
		m_camera.AddCommandBuffer(CameraEvent.BeforeImageEffects, m_renderCB);
	}

	private void _E006()
	{
		if (m_renderCB != null)
		{
			m_camera.RemoveCommandBuffer(CameraEvent.BeforeImageEffects, m_renderCB);
			m_renderCB.Release();
			m_renderCB = null;
		}
	}

	private void Awake()
	{
		Transform = base.transform;
	}

	private void OnEnable()
	{
		AmplifyMotionEffectBase._E014(this);
	}

	private void OnDisable()
	{
		m_initialized = false;
		_E006();
		AmplifyMotionEffectBase._E015(this);
	}

	private void OnDestroy()
	{
		if (Instance != null)
		{
			Instance._E010(m_camera);
		}
	}

	public void _E007()
	{
		if (m_autoStep)
		{
			m_autoStep = false;
			m_step = true;
		}
	}

	public void _E008()
	{
		m_autoStep = true;
	}

	public void _E009()
	{
		m_step = true;
	}

	private void Update()
	{
		if (m_linked && Instance.isActiveAndEnabled)
		{
			if (!m_initialized)
			{
				_E004();
			}
			if ((m_camera.depthTextureMode & DepthTextureMode.Depth) == 0)
			{
				m_camera.depthTextureMode |= DepthTextureMode.Depth;
			}
		}
	}

	private void _E00A()
	{
		if (!m_starting)
		{
			PrevViewProjMatrix = ViewProjMatrix;
			PrevViewProjMatrixRT = ViewProjMatrixRT;
		}
		Matrix4x4 worldToCameraMatrix = m_camera.worldToCameraMatrix;
		Matrix4x4 gPUProjectionMatrix = GL.GetGPUProjectionMatrix(m_camera.projectionMatrix, renderIntoTexture: false);
		ViewProjMatrix = gPUProjectionMatrix * worldToCameraMatrix;
		InvViewProjMatrix = Matrix4x4.Inverse(ViewProjMatrix);
		Matrix4x4 gPUProjectionMatrix2 = GL.GetGPUProjectionMatrix(m_camera.projectionMatrix, renderIntoTexture: true);
		ViewProjMatrixRT = gPUProjectionMatrix2 * worldToCameraMatrix;
		if (m_starting)
		{
			PrevViewProjMatrix = ViewProjMatrix;
			PrevViewProjMatrixRT = ViewProjMatrixRT;
		}
	}

	public void _E00B(AmplifyMotionEffectBase _E000, CommandBuffer _E001)
	{
		if (!m_initialized)
		{
			_E004();
		}
		if (m_affectedObjectsChanged)
		{
			_E002();
		}
		for (int i = 0; i < m_affectedObjects.Length; i++)
		{
			if (m_affectedObjects[i]._E000)
			{
				m_affectedObjects[i]._E008(_E000, m_camera, _E001, m_starting);
			}
		}
	}

	public void _E00C(AmplifyMotionEffectBase _E000, CommandBuffer _E001)
	{
		if (!m_initialized)
		{
			_E004();
		}
		if (Time.frameCount <= m_prevFrameCount || (!m_autoStep && !m_step))
		{
			return;
		}
		_E00A();
		if (m_affectedObjectsChanged)
		{
			_E002();
		}
		for (int i = 0; i < m_affectedObjects.Length; i++)
		{
			if (!m_affectedObjects[i]._E000)
			{
				m_affectedObjects[i]._E008(_E000, m_camera, _E001, m_starting);
			}
		}
		m_starting = false;
		m_step = false;
		m_prevFrameCount = Time.frameCount;
	}

	public void _E00D(RenderTexture _E000, float _E001)
	{
		m_renderCB.SetGlobalMatrix(_E914._E000(20021), PrevViewProjMatrix * InvViewProjMatrix);
		m_renderCB.SetGlobalFloat(_E914._E000(20014), _E001);
		RenderTexture rt = null;
		m_renderCB.Blit(new RenderTargetIdentifier(rt), _E000, Instance._E000);
	}

	public void _E00E(RenderTexture _E000, bool _E001, float _E002)
	{
		m_renderCB.Clear();
		m_renderCB.SetGlobalFloat(_E914._E000(18935), Instance.MinVelocity);
		m_renderCB.SetGlobalFloat(_E914._E000(18918), Instance.MaxVelocity);
		m_renderCB.SetGlobalFloat(_E914._E000(18901), 1f / (Instance.MaxVelocity - Instance.MinVelocity));
		m_renderCB.SetGlobalVector(_E914._E000(18894), new Vector2(Instance.DepthThreshold, _E002));
		m_renderCB.SetRenderTarget(_E000);
		m_renderCB.ClearRenderTarget(clearDepth: true, _E001, Color.black);
	}

	public void _E00F(float _E000, float _E001, Quality _E002)
	{
		if (!m_initialized)
		{
			_E004();
		}
		float nearClipPlane = m_camera.nearClipPlane;
		float farClipPlane = m_camera.farClipPlane;
		Vector4 value = default(Vector4);
		if (AmplifyMotionEffectBase.IsD3D)
		{
			value.x = 1f - farClipPlane / nearClipPlane;
			value.y = farClipPlane / nearClipPlane;
		}
		else
		{
			value.x = (1f - farClipPlane / nearClipPlane) / 2f;
			value.y = (1f + farClipPlane / nearClipPlane) / 2f;
		}
		value.z = value.x / farClipPlane;
		value.w = value.y / farClipPlane;
		m_renderCB.SetGlobalVector(_E914._E000(19997), value);
		if (m_affectedObjectsChanged)
		{
			this._E002();
		}
		for (int i = 0; i < m_affectedObjects.Length; i++)
		{
			if ((m_camera.cullingMask & (1 << m_affectedObjects[i].gameObject.layer)) != 0)
			{
				m_affectedObjects[i]._E009(m_camera, m_renderCB, (!m_affectedObjects[i]._E000) ? _E000 : _E001, _E002);
			}
		}
	}
}
