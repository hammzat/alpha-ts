using UnityEngine;

[AddComponentMenu("Time of Day/Camera Main Script")]
[ExecuteInEditMode]
[RequireComponent(typeof(Camera))]
public class TOD_Camera : MonoBehaviour
{
	public TOD_Sky sky;

	public bool DomePosToCamera = true;

	public Vector3 DomePosOffset = Vector3.zero;

	public bool DomeScaleToFarClip = true;

	public float DomeScaleFactor = 0.95f;

	private Camera m__E000;

	private Transform m__E001;

	public bool HDR => (bool)this.m__E000 && this.m__E000.hdr;

	protected void OnValidate()
	{
		DomeScaleFactor = Mathf.Clamp(DomeScaleFactor, 0.01f, 1f);
	}

	protected void OnEnable()
	{
		this.m__E000 = GetComponent<Camera>();
		this.m__E001 = GetComponent<Transform>();
		if (!sky)
		{
			sky = Object.FindObjectOfType(typeof(TOD_Sky)) as TOD_Sky;
		}
	}

	protected void Update()
	{
		if ((bool)sky && sky.Initialized)
		{
			sky.Components.Camera = this;
			if (this.m__E000.clearFlags == CameraClearFlags.Skybox)
			{
				Debug.LogWarning(_E914._E000(17812), this.m__E000);
				this.m__E000.clearFlags = CameraClearFlags.Color;
			}
		}
	}

	protected void OnPreCull()
	{
		if ((bool)sky && sky.Initialized)
		{
			if (DomeScaleToFarClip)
			{
				_E000();
			}
			if (DomePosToCamera)
			{
				_E001();
			}
		}
	}

	public void _E000()
	{
		float num = DomeScaleFactor * this.m__E000.farClipPlane;
		Vector3 localScale = new Vector3(num, num, num);
		sky.Components.DomeTransform.localScale = localScale;
	}

	public void _E001()
	{
		Vector3 position = this.m__E001.position + this.m__E001.rotation * DomePosOffset;
		sky.Components.DomeTransform.position = position;
	}
}
