using System;
using UnityEngine;

[ExecuteInEditMode]
[AddComponentMenu("Image Effects/SunOnGlass")]
[RequireComponent(typeof(Camera))]
public class SunOnGlass : MonoBehaviour
{
	[Serializable]
	public class SunBack
	{
		public Transform Light;

		public Texture SunTexture;

		public Color SunColor;

		public float size = 100f;

		public Transform _trans;

		private Vector3 _position;

		public void _E000(bool _E000 = false)
		{
			if (Application.isPlaying || _E000)
			{
				_trans = _E003();
				_trans.gameObject.hideFlags = HideFlags.DontSave;
				_trans.name = _E914._E000(91178);
				_trans.rotation = Light.rotation;
				_position = Light.rotation * Vector3.back * 800f;
				_trans.position = _position;
				_trans.localScale = new Vector3(size, size, 0.1f);
				Debug.LogError(_E914._E000(91152));
				Material material = new Material(Shader.Find(_E914._E000(91161)));
				material.hideFlags = HideFlags.HideAndDontSave;
				_trans.GetComponent<Renderer>().material = material;
				material.mainTexture = SunTexture;
			}
		}

		public void _E001(Vector3 _E000)
		{
			if (!(_trans == null))
			{
				_position = Light.rotation * Vector3.back * 800f;
				_trans.position = _position + _E000;
			}
		}

		public Transform _E002()
		{
			return _trans;
		}

		public Transform _E003()
		{
			GameObject gameObject = new GameObject(_E914._E000(91150), typeof(MeshFilter), typeof(MeshRenderer));
			gameObject.GetComponent<MeshFilter>().mesh = new Mesh
			{
				vertices = new Vector3[4]
				{
					new Vector3(-0.5f, -0.5f),
					new Vector3(-0.5f, 0.5f),
					new Vector3(0.5f, -0.5f),
					new Vector3(0.5f, 0.5f)
				},
				uv = new Vector2[4]
				{
					new Vector2(0f, 0f),
					new Vector2(0f, 1f),
					new Vector2(1f, 0f),
					new Vector2(1f, 1f)
				},
				triangles = new int[6] { 0, 2, 3, 3, 1, 0 }
			};
			return gameObject.transform;
		}
	}

	public float Size = 1f;

	public Transform Sun;

	public Texture ScreenTexture;

	public Shader ScreenShader;

	public Shader VisibilityCheckerShader;

	public CustomLensFlare LensFlares;

	public SunBack SunBackGround;

	public Color SunColor;

	public AnimationCurve SunCurve;

	private bool m__E000 = true;

	private bool m__E001 = true;

	private bool m__E002 = true;

	private Texture m__E003;

	private Material m__E004;

	private Material m__E005;

	private Camera m__E006;

	private Transform _E007;

	private Texture2D _E008;

	private RenderTexture _E009;

	private RenderTexture _E00A;

	private Rect _E00B;

	public int Settings
	{
		set
		{
			switch (value)
			{
			case 0:
				this.m__E000 = false;
				this.m__E001 = false;
				this.m__E002 = true;
				break;
			case 1:
				this.m__E000 = false;
				this.m__E001 = true;
				this.m__E002 = true;
				break;
			case 2:
				this.m__E000 = true;
				this.m__E001 = true;
				this.m__E002 = true;
				break;
			default:
				this.m__E000 = true;
				this.m__E001 = true;
				this.m__E002 = true;
				break;
			}
		}
	}

	public void Start()
	{
		if (!SystemInfo.supportsImageEffects || SystemInfo.graphicsShaderLevel < 30)
		{
			base.enabled = false;
			return;
		}
		if (ScreenShader == null)
		{
			Debug.Log(_E914._E000(91253));
			base.enabled = false;
		}
		this.m__E006 = GetComponent<Camera>();
		_E007 = this.m__E006.transform;
		this.m__E006.depthTextureMode |= DepthTextureMode.Depth;
		SunBackGround._E000();
		LensFlares._E000();
		this.m__E003 = _E006(SunCurve);
	}

	private void Update()
	{
		if (this.m__E002)
		{
			SunBackGround._E001(base.transform.position);
		}
	}

	private Material _E000()
	{
		if (this.m__E005 == null)
		{
			this.m__E005 = new Material(VisibilityCheckerShader);
			this.m__E005.hideFlags = HideFlags.HideAndDontSave;
		}
		return this.m__E005;
	}

	private Material _E001()
	{
		if (this.m__E004 == null)
		{
			this.m__E004 = new Material(ScreenShader);
			this.m__E004.hideFlags = HideFlags.HideAndDontSave;
			this.m__E004.SetTexture(_E914._E000(91228), ScreenTexture);
			this.m__E004.SetTexture(_E914._E000(91209), this.m__E003);
		}
		return this.m__E004;
	}

	private void OnRenderImage(RenderTexture source, RenderTexture destination)
	{
		if ((!this.m__E000 && !this.m__E001) || !_E004(-Sun.forward, out var vector))
		{
			Graphics.Blit(source, destination);
			return;
		}
		Vector4 vector2 = new Vector4(vector.x, vector.y, (float)Screen.width / (float)Screen.height, Size);
		_E002(source, destination, vector2);
		if (this.m__E000)
		{
			Material material = _E001();
			Shader.SetGlobalColor(_E914._E000(61744), _E003(SunColor));
			material.SetVector(_E914._E000(91190), vector2);
			if (Application.isEditor)
			{
				this.m__E004.SetTexture(_E914._E000(91228), ScreenTexture);
				this.m__E004.SetTexture(_E914._E000(91209), this.m__E003);
			}
			Graphics.Blit(source, destination, material);
		}
		else
		{
			Graphics.Blit(source, destination);
		}
		if (this.m__E001)
		{
			LensFlares._E001(vector);
		}
	}

	private void OnDestroy()
	{
		if (SunBackGround != null && (bool)SunBackGround._E002())
		{
			UnityEngine.Object.DestroyImmediate(SunBackGround._E002().gameObject);
		}
	}

	private void OnApplicationQuit()
	{
		if (SunBackGround._E002() != null)
		{
			UnityEngine.Object.DestroyImmediate(SunBackGround._E002().gameObject);
		}
	}

	private void _E002(RenderTexture _E000, RenderTexture _E001, Vector4 _E002)
	{
		Material material = this._E000();
		material.SetVector(_E914._E000(91190), _E002);
		if (_E009 == null)
		{
			_E009 = new RenderTexture(4, 4, 0);
		}
		if (_E00A == null)
		{
			_E00A = new RenderTexture(1, 1, 0);
			Shader.SetGlobalTexture(_E914._E000(91198), _E00A);
		}
		Graphics.Blit(_E000, _E001, material, 2);
		Graphics.Blit(_E001, _E009, material, 0);
		Graphics.Blit(_E009, _E00A, material, 1);
	}

	private static Color _E003(Color _E000)
	{
		float num = 1f / ((_E000.r + _E000.g + _E000.b) / 3f);
		_E000.a = num - 1f;
		return _E000;
	}

	private bool _E004(Vector3 _E000, out Vector2 _E001)
	{
		Vector3 position = _E007.position;
		Vector3 vector = this.m__E006.WorldToViewportPoint(position + _E000);
		_E001 = vector;
		if (vector.z < 0f)
		{
			return false;
		}
		if (!_E005(vector))
		{
			return false;
		}
		return true;
	}

	private bool _E005(Vector2 _E000)
	{
		if (_E000.x < -0.2f)
		{
			return false;
		}
		if (_E000.x > 1.2f)
		{
			return false;
		}
		if (_E000.y < -0.2f)
		{
			return false;
		}
		if (_E000.y > 1.2f)
		{
			return false;
		}
		return true;
	}

	public static Texture2D _E006(AnimationCurve _E000, int _E001 = 255)
	{
		Texture2D texture2D = new Texture2D(_E001, 1, TextureFormat.Alpha8, mipmap: false);
		texture2D.wrapMode = TextureWrapMode.Clamp;
		float num = 1f / (float)_E001;
		float num2 = 0f;
		for (int i = 0; i < _E001; i++)
		{
			float num3 = Mathf.Clamp(_E000.Evaluate(num2), 0f, 1f);
			texture2D.SetPixel(i, 0, new Color(num3, num3, num3, num3));
			num2 += num;
		}
		texture2D.Apply();
		return texture2D;
	}
}
