using UnityEngine;

[ExecuteInEditMode]
public class CameraViewporter : MonoBehaviour
{
	public Camera targetCamera;

	private Canvas m__E000;

	private RectTransform m__E001;

	private void OnEnable()
	{
		this.m__E001 = GetComponent<RectTransform>();
		this.m__E000 = GetComponentInParent<Canvas>();
		targetCamera.enabled = true;
	}

	private void OnDisable()
	{
		if (targetCamera != null)
		{
			targetCamera.enabled = false;
		}
	}

	private void Update()
	{
		_E000();
	}

	private void _E000()
	{
		if (this.m__E001 != null && this.m__E000 != null)
		{
			if (this.m__E000.renderMode == RenderMode.ScreenSpaceOverlay)
			{
				Vector3 vector = base.transform.TransformPoint(this.m__E001.rect.min);
				Vector3 vector2 = base.transform.TransformPoint(this.m__E001.rect.max);
				Vector2 vector3 = new Vector2(vector.x / (float)Screen.width, vector.y / (float)Screen.height);
				Vector2 vector4 = new Vector2(vector2.x / (float)Screen.width, vector2.y / (float)Screen.height);
				targetCamera.rect = new Rect(vector3.x, vector3.y, (vector4 - vector3).x, (vector4 - vector3).y);
			}
			else if (this.m__E000.renderMode == RenderMode.ScreenSpaceCamera)
			{
				Vector3 position = base.transform.TransformPoint(this.m__E001.rect.min);
				Vector3 position2 = base.transform.TransformPoint(this.m__E001.rect.max);
				Vector3 vector5 = this.m__E000.worldCamera.WorldToViewportPoint(position);
				Vector3 vector6 = this.m__E000.worldCamera.WorldToViewportPoint(position2);
				targetCamera.rect = new Rect(vector5.x, vector5.y, (vector6 - vector5).x, (vector6 - vector5).y);
			}
		}
	}

	public Vector2 _E001(Vector3 _E000)
	{
		Vector3 vector = targetCamera.WorldToViewportPoint(_E000);
		Vector2 size = this.m__E001.rect.size;
		return new Vector2(size.x * vector.x, size.y * vector.y);
	}
}
