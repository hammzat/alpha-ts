using System;
using UnityEngine;

namespace EFT.Animations;

[Serializable]
public class AimingZone
{
	private readonly float _aimingZoneRadius;

	private readonly float _aimingSensitivity = 1f;

	private Vector2 _rotation;

	private Vector2 _cachedAimingRotation;

	public void _E000(Vector2 _E000)
	{
		_rotation = _cachedAimingRotation + _E000 * _aimingSensitivity;
		_cachedAimingRotation = ((!(_aimingZoneRadius > 0f)) ? Vector2.zero : Vector2.ClampMagnitude(_rotation, _aimingZoneRadius));
	}

	public void Reset()
	{
		_rotation = Vector2.zero;
	}

	public Vector3 _E001()
	{
		return new Vector3(_cachedAimingRotation.y, _cachedAimingRotation.x, 0f);
	}

	public Vector2 _E002()
	{
		return _rotation - _cachedAimingRotation;
	}
}
