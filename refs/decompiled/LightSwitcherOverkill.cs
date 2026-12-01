using System.Collections.Generic;
using UnityEngine;

public class LightSwitcherOverkill : CameraLightSwitcher
{
	private readonly List<Light> _E000 = new List<Light>();

	protected override void OnPreCull()
	{
		_E000.Clear();
		for (int i = 0; i < SceneLights.AllLights.Count; i++)
		{
			Light light = SceneLights.AllLights[i];
			if (light != null && light.enabled)
			{
				_E000.Add(light);
				light.enabled = false;
			}
		}
		base.OnPreCull();
	}

	protected override void OnPostRender()
	{
		foreach (Light item in _E000)
		{
			item.enabled = true;
		}
		base.OnPostRender();
	}
}
