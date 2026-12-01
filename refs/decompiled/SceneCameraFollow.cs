using UnityEngine;

public class SceneCameraFollow : MonoBehaviour
{
	private void Update()
	{
	}

	private static void _E000(Camera _E000, Camera _E001)
	{
		Transform transform = _E001.transform;
		Transform transform2 = _E000.transform;
		transform2.position = transform.position;
		transform2.rotation = transform.rotation;
	}
}
