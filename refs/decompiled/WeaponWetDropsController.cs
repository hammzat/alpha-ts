using System;
using UnityEngine;

[Obsolete]
public class WeaponWetDropsController : WeaponCubeMapper
{
	[SerializeField]
	private Shader _shaderToReplace;

	[SerializeField]
	private float _refraction = 0.2f;

	[SerializeField]
	private Texture2D _refractionMap;

	[SerializeField]
	private Texture2D _mask;

	public void Init(Texture2D rainDistort, Texture2D rainMask)
	{
		_refractionMap = rainDistort;
		_mask = rainMask;
		Invoke("InternalInit", 1f);
		_E000();
	}

	private void InternalInit()
	{
		if (_shaderToReplace == null)
		{
			_shaderToReplace = Shader.Find("Rain/Bumped Specular SMap Wet");
		}
		Renderer[] componentsInChildren = base.transform.parent.GetComponentsInChildren<Renderer>(includeInactive: true);
		foreach (Renderer renderer in componentsInChildren)
		{
			if (!(renderer.name != "MuzzleJetCombinedMesh"))
			{
				continue;
			}
			Material[] materials = renderer.materials;
			foreach (Material material in materials)
			{
				if (material.shader.name == _weaponShaderNameToReplace)
				{
					material.shader = _shaderToReplace;
					material.SetFloat("_Refr", _refraction);
					material.SetFloat("_Lerp", 1f);
					material.SetTexture("_DropsMap", _refractionMap);
					material.SetTexture("_Noise", _mask);
				}
			}
		}
	}
}
