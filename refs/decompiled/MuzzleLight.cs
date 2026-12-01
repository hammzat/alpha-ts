using UnityEngine;

[RequireComponent(typeof(Light))]
public class MuzzleLight : MonoBehaviour
{
	[_E170(0f, 10f, -1f)]
	public Vector2 Range = new Vector2(6f, 12f);

	public Light[] Lights;

	public AnimationCurve LightIntensityCurve = AnimationCurve.Linear(0f, 1f, 1f, 0f);

	public void Start()
	{
		if (Lights == null || Lights.Length == 0)
		{
			Lights = new Light[1];
			Lights[0] = GetComponent<Light>();
			Lights[0].shadows = LightShadows.None;
		}
		Light[] lights = Lights;
		foreach (Light light in lights)
		{
			light.color = new Color(1f, 0.65f, 0.45f);
		}
		_E000(0f);
	}

	public void _E000(float _E000)
	{
		if (Lights == null || Lights.Length == 0)
		{
			return;
		}
		bool flag = _E000 > 0.001f;
		Light[] lights = Lights;
		foreach (Light light in lights)
		{
			if ((bool)light)
			{
				light.intensity = _E000 * 2f;
				light.enabled = flag;
			}
		}
	}

	internal void _E001()
	{
		float range = Random.Range(Range.x, Range.y);
		Light[] lights = Lights;
		foreach (Light light in lights)
		{
			light.range = range;
		}
	}
}
