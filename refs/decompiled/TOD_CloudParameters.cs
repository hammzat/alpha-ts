using System;
using UnityEngine;

[Serializable]
public class TOD_CloudParameters
{
	[Tooltip("Density of the clouds.")]
	[_E019(0f, 1f)]
	public float Density = 1f;

	[_E017(0f)]
	[Tooltip("Sharpness of the clouds.")]
	public float Sharpness = 3f;

	[_E017(0f)]
	[Tooltip("Brightness of the clouds.")]
	public float Brightness = 1f;

	[Tooltip("Number of billboard clouds to instantiate at start.\nBillboard clouds are not visible in edit mode.")]
	[_E017(0f)]
	public int Billboards;

	[_E019(0f, 1f)]
	[Tooltip("Opacity of the cloud shadows.")]
	public float ShadowStrength;

	[Tooltip("Scale of the first cloud layer.")]
	public Vector2 Scale1 = new Vector2(3f, 3f);

	[Tooltip("Scale of the second cloud layer.")]
	public Vector2 Scale2 = new Vector2(7f, 7f);
}
