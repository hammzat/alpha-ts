using UnityEngine;

public class HorizontalFOV : MonoBehaviour
{
	public float HorizontalFov = 90f;

	[_E83E]
	private void _E000()
	{
		Camera component = GetComponent<Camera>();
		if (component == null)
		{
			Debug.Log(_E914._E000(63656) + base.gameObject);
		}
		else
		{
			Debug.Log(_E914._E000(63620) + _E5BD._E003(HorizontalFov, component.aspect).ToString(_E914._E000(63865)));
		}
	}
}
