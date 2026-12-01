using UnityEngine;

[ExecuteInEditMode]
public class CanvasPixelPerfect : MonoBehaviour
{
	private void Start()
	{
	}

	private void _E000()
	{
		Canvas component = GetComponent<Canvas>();
		if (!(component != null))
		{
			return;
		}
		Camera worldCamera = component.worldCamera;
		if (worldCamera != null)
		{
			component.pixelPerfect = true;
			worldCamera.orthographic = true;
			float y = ((RectTransform)base.transform).sizeDelta.y;
			if (y > 0f)
			{
				worldCamera.orthographicSize = y * 0.5f;
			}
		}
	}
}
