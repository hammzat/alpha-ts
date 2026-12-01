using UnityEngine;

public class SwitchOfCameraEffects : MonoBehaviour
{
	private void Update()
	{
		if (!(_E6C3.Camera != null))
		{
			return;
		}
		BloomAndLensFlares[] components = _E6C3.Camera.GetComponents<BloomAndLensFlares>();
		for (int i = 0; i < components.Length; i++)
		{
			if (components[i].enabled)
			{
				components[i].enabled = false;
			}
		}
	}
}
