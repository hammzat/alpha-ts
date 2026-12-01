using UnityEngine;
using XInputDotNetPure;

public class Rumble : MonoBehaviour
{
	private bool m__E000;

	private PlayerIndex m__E001;

	private GamePadState _E002;

	private GamePadState _E003;

	[SerializeField]
	private Animator _animator;

	[SerializeField]
	private float firstMotor;

	[SerializeField]
	private float secondMotor;

	private void Update()
	{
		if (!this.m__E000 || !_E003.IsConnected)
		{
			for (int i = 0; i < 4; i++)
			{
				if (GamePad.GetState((PlayerIndex)i).IsConnected)
				{
					this.m__E001 = (PlayerIndex)i;
					this.m__E000 = true;
				}
			}
		}
		_E003 = _E002;
		_E002 = GamePad.GetState(this.m__E001);
		GamePad.SetVibration(this.m__E001, firstMotor, secondMotor);
	}

	public void _E000()
	{
		_animator.SetTrigger(_E914._E000(10299));
	}

	public void _E001()
	{
		_animator.SetTrigger(_E914._E000(10277));
	}
}
