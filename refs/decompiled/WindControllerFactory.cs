using UnityEngine;

public class WindControllerFactory : MonoBehaviour
{
	[SerializeField]
	private WindController.WiresController _wire;

	[SerializeField]
	private Vector3 _wind = Vector3.zero;

	[SerializeField]
	private float _windMagnitude = 1f;

	private void Start()
	{
		Shader.DisableKeyword(_E914._E000(97690));
	}

	private void Update()
	{
		_wire.Update(_wind, _windMagnitude);
	}
}
