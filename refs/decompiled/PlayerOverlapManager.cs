using UnityEngine;

public class PlayerOverlapManager : MonoBehaviour
{
	public PlayerCollider CameraCollider;

	public void Awake()
	{
		CameraCollider.gameObject.SetActive(value: false);
	}

	public void _E000()
	{
		CameraCollider.gameObject.SetActive(value: true);
		_E5BB._E01A(CameraCollider.gameObject, LayerMask.NameToLayer(_E914._E000(54666)));
	}

	public Vector3 _E001()
	{
		return new Vector3(CameraCollider.Offset.x, 0f, CameraCollider.Offset.z);
	}

	public Vector3 _E002()
	{
		return CameraCollider.Offset;
	}

	public void _E003()
	{
		CameraCollider.gameObject.SetActive(value: false);
	}
}
