using UnityEngine;

namespace EFT.Animals;

public class Bird : MonoBehaviour
{
	[SerializeField]
	private Animator _animator;

	[SerializeField]
	public Transform Carina;

	[SerializeField]
	private float _shaftAngleSmooth = 0.1f;

	[SerializeField]
	private float _directionChangeSensitivity = 360f;

	[SerializeField]
	private float _switchToSoarPoint = -0.05f;

	[SerializeField]
	private float _speedToFlap = 0.1f;

	[SerializeField]
	private float _directionToFlap = 1f;

	private Vector3 m__E000;

	private float _E001;

	private float _E002;

	public void _E000(Vector3 _E000, float _E001)
	{
		if (_E001 != 0f && !(_E000 == Vector3.zero))
		{
			Carina.forward = _E000;
			float target = (this.m__E000.x - _E000.x) * _directionChangeSensitivity;
			this._E001 = Mathf.SmoothDampAngle(this._E001, target, ref _E002, _shaftAngleSmooth);
			Carina.Rotate(Carina.forward, this._E001);
			float num = 1f;
			if (Carina.forward.y > _switchToSoarPoint)
			{
				_animator.SetTrigger(_E914._E000(31405));
				num = 1f + Mathf.InverseLerp(_switchToSoarPoint, 1f, Carina.forward.y) * _directionToFlap;
			}
			else
			{
				_animator.SetTrigger(_E914._E000(31382));
				num = 1f + Mathf.InverseLerp(_switchToSoarPoint, -1f, Carina.forward.y) * _directionToFlap;
			}
			_animator.SetFloat(_E914._E000(31385), num * _E001 * _speedToFlap);
			this.m__E000 = _E000;
		}
	}
}
