using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class SceneLights : MonoBehaviour
{
	public static List<Light> AllLights = new List<Light>();

	[SerializeField]
	private Light[] _lights;

	private void Awake()
	{
		if (!Application.isPlaying)
		{
			return;
		}
		Light[] lights = _lights;
		foreach (Light light in lights)
		{
			if (light != null)
			{
				AllLights.Add(light);
			}
		}
	}

	public void _E000()
	{
		_lights = (from _E000 in Object.FindObjectsOfType<Light>()
			where _E000.gameObject.scene == base.gameObject.scene
			select _E000).ToArray();
	}

	[CompilerGenerated]
	private bool _E001(Light _E000)
	{
		return _E000.gameObject.scene == base.gameObject.scene;
	}
}
