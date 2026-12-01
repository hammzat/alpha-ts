using UnityEngine;

public class CameraFly : MonoBehaviour
{
	[SerializeField]
	private float speed = 30f;

	[SerializeField]
	private string forward_backward_axis = _E914._E000(17893);

	[SerializeField]
	private string left_right_axis = _E914._E000(17900);

	private void Update()
	{
		float axis = Input.GetAxis(forward_backward_axis);
		float axis2 = Input.GetAxis(left_right_axis);
		Vector3 vector = base.transform.forward * axis;
		Vector3 vector2 = base.transform.right * axis2;
		base.transform.position += (vector + vector2) * speed * Time.deltaTime;
	}
}
