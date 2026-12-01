using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class DepthPhotograper : MonoBehaviour
{
	private const int m__E000 = 1200;

	[SerializeField]
	private bool _replaceShaders;

	[SerializeField]
	private bool _renderDepthOnDemandMode = true;

	private Transform m__E001;

	[SerializeField]
	private int _worldUnitsInTexture = 2500;

	[SerializeField]
	private PowOfTwoDimensions _depthTextureDimension = PowOfTwoDimensions._4096;

	[SerializeField]
	private Vector2 _mapYMinMax = new Vector2(-100f, 120f);

	[SerializeField]
	private LayerMask _depthCullingMask = -1;

	[SerializeField]
	private float _yBias;

	[SerializeField]
	private FilterMode _filterMode;

	private float[] m__E002;

	private GameObject m__E003;

	private Transform m__E004;

	private Camera _E005;

	private Vector3 _E006;

	private Vector2 _E007;

	private float _E008;

	private float _E009;

	private float _E00A;

	private Vector3 _E00B;

	private RenderTexture _E00C;

	private Texture2D _E00D;

	private RenderTexture _E00E;

	private bool _E00F;

	private static Action _E010;

	[CompilerGenerated]
	private float _E011;

	public float DepthError
	{
		[CompilerGenerated]
		get
		{
			return _E011;
		}
		[CompilerGenerated]
		private set
		{
			_E011 = value;
		}
	}

	public static event Action _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			_E010 = (Action)Delegate.Combine(_E010, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			_E010 = (Action)Delegate.Remove(_E010, value);
		}
	}

	public void _E000(Camera _E000)
	{
		if ((bool)this)
		{
			if (this.m__E004 == null)
			{
				Awake();
			}
			this.m__E001 = _E000.transform;
			if (_E000.name.Contains(_E914._E000(92532)) && !_E00F)
			{
				_E003(this.m__E001.position);
				_E00F = true;
			}
		}
	}

	private void Awake()
	{
		if (!(this.m__E004 != null))
		{
			this.m__E002 = new float[(int)_depthTextureDimension * (int)_depthTextureDimension];
			_E008 = _mapYMinMax.y - _mapYMinMax.x;
			_E00C = new RenderTexture((int)_depthTextureDimension, (int)_depthTextureDimension, 24);
			_E00C.format = RenderTextureFormat.Depth;
			_E00C.wrapMode = TextureWrapMode.Clamp;
			_E00C.filterMode = _filterMode;
			_E00E = new RenderTexture((int)_depthTextureDimension, (int)_depthTextureDimension, 24);
			_E00E.wrapMode = TextureWrapMode.Clamp;
			_E00D = new Texture2D((int)_depthTextureDimension, (int)_depthTextureDimension);
			_E00D.wrapMode = TextureWrapMode.Clamp;
			_E00D.filterMode = _filterMode;
			DepthError = (float)_depthTextureDimension / (float)_worldUnitsInTexture;
			_E001();
			Shader.SetGlobalVector(vec: new Vector3(1f / (float)_worldUnitsInTexture, 1f / _E008, 1f / (float)_worldUnitsInTexture), propertyName: _E914._E000(97404));
		}
	}

	private void _E001()
	{
		this.m__E003 = new GameObject(_E914._E000(97386), typeof(Camera));
		if (this.m__E003 == null)
		{
			Debug.LogWarning(_E914._E000(97361) + base.gameObject.name);
			base.enabled = false;
			return;
		}
		this.m__E004 = this.m__E003.transform;
		_E005 = this.m__E003.GetComponent<Camera>();
		_E005.orthographic = true;
		_E005.orthographicSize = _worldUnitsInTexture / 2;
		_E005.aspect = 1f;
		_E005.nearClipPlane = 0f;
		_E005.farClipPlane = _E008;
		this.m__E004.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
		_E005.useOcclusionCulling = false;
		_E005.clearFlags = CameraClearFlags.Color;
		_E005.renderingPath = RenderingPath.Forward;
		_E005.depthTextureMode = DepthTextureMode.Depth;
		_E005.targetTexture = _E00C;
		_E005.cullingMask = _depthCullingMask;
		Shader shader = Shader.Find(_E914._E000(97335));
		if (shader != null && _replaceShaders)
		{
			_E005.SetReplacementShader(shader, string.Empty);
		}
		if (_renderDepthOnDemandMode)
		{
			this.m__E003.SetActive(value: false);
		}
	}

	[ContextMenu("UpdateDepthMap")]
	private void _E002()
	{
		if (!(this.m__E001 == null))
		{
			_E003(this.m__E001.position);
		}
	}

	private void _E003(Vector3 _E000)
	{
		Terrain[] array = UnityEngine.Object.FindObjectsOfType<Terrain>();
		this.m__E004.position = new Vector3(_E000.x, _mapYMinMax.y, _E000.z);
		Material material = new Material(Shader.Find(_E914._E000(97335)));
		foreach (WeatherObstacle obstacle in WeatherObstacle.Obstacles)
		{
			Graphics.DrawMesh(obstacle.Mesh, Matrix4x4.identity, material, LayerMask.NameToLayer(_E914._E000(4812)));
		}
		Terrain[] array2 = array;
		foreach (Terrain terrain in array2)
		{
			terrain.drawTreesAndFoliage = false;
		}
		if (_renderDepthOnDemandMode)
		{
			_E005.Render();
		}
		Terrain[] array3 = array;
		foreach (Terrain terrain2 in array3)
		{
			terrain2.drawTreesAndFoliage = true;
		}
		RenderTexture active = RenderTexture.active;
		Graphics.Blit(_E005.targetTexture, _E00E);
		RenderTexture.active = _E00E;
		_E00D.ReadPixels(new Rect(0f, 0f, (float)_depthTextureDimension, (float)_depthTextureDimension), 0, 0);
		_E00D.Apply();
		RenderTexture.active = active;
		Color[] pixels = _E00D.GetPixels();
		for (int k = 0; k < pixels.Length; k++)
		{
			this.m__E002[k] = pixels[k].r;
		}
		_E007 = new Vector2(_E000.x, _E000.z);
		float num = (float)_worldUnitsInTexture / 2f;
		_E006 = _E000 - new Vector3(num, 0f, num);
		_E00B = new Vector3(_E000.x - (float)_worldUnitsInTexture / 2f, _mapYMinMax.x + _yBias, _E000.z - (float)_worldUnitsInTexture / 2f);
		Shader.SetGlobalVector(_E914._E000(97314), _E00B);
		Shader.SetGlobalTexture(_E914._E000(97320), _E005.targetTexture);
		if (_E010 != null)
		{
			_E010();
		}
	}

	public Vector3 _E004(Vector3 _E000, bool _E001 = false)
	{
		Vector3 vector = _E000 - _E006;
		Vector2 vector2 = new Vector2(vector.x, vector.z);
		Vector2 vector3 = new Vector2(Mathf.Clamp01(vector2.x / (float)_worldUnitsInTexture) * (float)(_depthTextureDimension - 1), Mathf.Clamp01(vector2.y / (float)_worldUnitsInTexture) * (float)(_depthTextureDimension - 1));
		int num = Mathf.RoundToInt(vector3.x);
		int num2 = Mathf.RoundToInt(vector3.y);
		int num3 = num + num2 * (int)_depthTextureDimension;
		float y = (1f - this.m__E002[num3]) * _E008 + _E00B.y;
		Vector3 vector4 = Vector3.zero;
		if (_E001)
		{
			vector4 = new Vector3(UnityEngine.Random.Range(0f - DepthError, DepthError), 0f, UnityEngine.Random.Range(0f - DepthError, DepthError));
		}
		return new Vector3(_E000.x, y, _E000.z) + vector4;
	}

	private void Update()
	{
		if (!(this.m__E001 == null))
		{
			Vector2 vector = new Vector2(this.m__E001.position.x, this.m__E001.position.z);
			if ((vector - _E007).sqrMagnitude > 1440000f)
			{
				_E003(this.m__E001.position);
			}
		}
	}

	private void OnDestroy()
	{
		if (_E005 != null)
		{
			UnityEngine.Object.Destroy(_E005);
		}
	}
}
