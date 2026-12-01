using UnityEngine;
using UnityStandardAssets.Water;

[RequireComponent(typeof(WaterBase))]
[ExecuteInEditMode]
public class WaterController : MonoBehaviour
{
	public Color WaterColor;

	public Color SpecularColor;

	[Range(0f, 500f)]
	public float Shininess;

	private WaterBase _E000;

	private void Update()
	{
		if (!_E000)
		{
			_E000 = (WaterBase)base.gameObject.GetComponent(typeof(WaterBase));
		}
		if (_E000 == null)
		{
			return;
		}
		TOD_Sky instance = TOD_Sky.Instance;
		if (!(instance == null))
		{
			Vector3 sunDirection = instance.SunDirection;
			Color sunLightColor = instance.SunLightColor;
			float num = Mathf.Clamp01(sunDirection.y * 4f);
			Material sharedMaterial = _E000.sharedMaterial;
			if (!(sharedMaterial == null))
			{
				Color color = sunLightColor * WaterColor * num;
				color.a = WaterColor.a;
				sharedMaterial.SetColor(_E914._E000(95134), color);
				sharedMaterial.SetVector(_E914._E000(95115), -sunDirection);
				sharedMaterial.SetColor(_E914._E000(94324), SpecularColor * sunLightColor);
				sharedMaterial.SetFloat(_E914._E000(94309), Shininess);
			}
		}
	}
}
