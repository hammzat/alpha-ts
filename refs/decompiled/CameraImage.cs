using UnityEngine;
using UnityEngine.UI;

[ExecuteInEditMode]
[RequireComponent(typeof(RawImage))]
public class CameraImage : MonoBehaviour
{
	public Camera targetCamera;

	private RenderTexture m__E000;

	public int TextureDepth = 16;

	public RenderTextureFormat TextureFormat;

	public RenderTextureReadWrite RenderTextureReadWrite;

	public int Antialiasing = 1;

	public int AnisoLevel;

	private int m__E001;

	private int m__E002;

	private void OnEnable()
	{
		_E001();
	}

	public void _E000(Camera _E000)
	{
		targetCamera = _E000;
		_E001();
	}

	private void _E001()
	{
		if (base.gameObject.activeInHierarchy)
		{
			_E003();
			if (targetCamera != null)
			{
				targetCamera.enabled = true;
				targetCamera.renderingPath = RenderingPath.DeferredShading;
				Rect rect = GetComponent<RectTransform>().rect;
				this.m__E001 = (int)rect.width;
				this.m__E002 = (int)rect.height;
				this.m__E000 = new RenderTexture(this.m__E001 * 2, this.m__E002 * 2, TextureDepth, TextureFormat, RenderTextureReadWrite)
				{
					antiAliasing = Antialiasing,
					anisoLevel = 4
				};
				targetCamera.targetTexture = this.m__E000;
				GetComponent<RawImage>().texture = this.m__E000;
			}
		}
	}

	public void _E002(Color32 _E000)
	{
		GetComponent<RawImage>().color = _E000;
	}

	private void _E003()
	{
		if (targetCamera != null)
		{
			targetCamera.enabled = false;
			targetCamera.targetTexture = null;
			if (this.m__E000 != null)
			{
				this.m__E000.Release();
				Object.DestroyImmediate(this.m__E000);
			}
			this.m__E000 = null;
			GetComponent<RawImage>().texture = null;
		}
	}

	private void OnDisable()
	{
		_E003();
	}

	private void Update()
	{
		Rect rect = GetComponent<RectTransform>().rect;
		int num = (int)rect.width;
		int num2 = (int)rect.height;
		if (num != this.m__E001 || num2 != this.m__E002)
		{
			_E001();
		}
	}

	public Vector2 _E004(Vector3 _E000)
	{
		Vector3 vector = targetCamera.WorldToViewportPoint(_E000);
		Vector2 size = GetComponent<RectTransform>().rect.size;
		return new Vector2(size.x * vector.x, size.y * vector.y);
	}

	private void OnDestroy()
	{
		_E003();
	}
}
