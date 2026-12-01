using UnityEngine;

namespace DynamicLoadingKit;

[AddComponentMenu("Dynamic Loading Kit/CharacterControl/Player Mover FPS Input Controller")]
[RequireComponent(typeof(PlayerMoverCharacterMotor))]
public class PlayerMoverFPSInputController : MonoBehaviour
{
	private PlayerMoverCharacterMotor _E000;

	private void Awake()
	{
		_E000 = base.gameObject.GetComponent<PlayerMoverCharacterMotor>();
	}

	private void Update()
	{
		Vector3 vector = new Vector3(Input.GetAxis(_E914._E000(17900)), 0f, Input.GetAxis(_E914._E000(17893)));
		if (vector != Vector3.zero)
		{
			float magnitude = vector.magnitude;
			vector /= magnitude;
			magnitude = Mathf.Min(1f, magnitude);
			magnitude *= magnitude;
			vector *= magnitude;
		}
		_E000.inputMoveDirection = base.transform.rotation * vector;
		_E000.inputJump = Input.GetButton(_E914._E000(17809));
	}
}
