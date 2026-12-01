using UnityEngine;

namespace EFT.Animations;

public class PlayerSpring : MonoBehaviour
{
	public Spring HandsPosition;

	public Spring HandsRotation;

	public RecoilSpring Recoil;

	public Spring CameraRotation;

	public Spring CameraPosition;

	public Transform TrackingTransform;

	public Transform Hands;

	public Transform CameraTransform;

	public Transform Weapon;

	public Transform CameraAnimatedFP;

	public Transform CameraAnimatedTP;

	public Vector3 RotationCenter;

	public Vector3 RecoilPivot;

	public Vector3 CameraOffset;

	public void _E000(float _E000)
	{
		HandsPosition.FixedUpdate(_E000);
		HandsRotation.FixedUpdate(_E000);
		Recoil.FixedUpdate(_E000);
	}

	public void _E001(float _E000)
	{
		CameraRotation.FixedUpdate(_E000);
		CameraPosition.FixedUpdate(_E000);
	}
}
