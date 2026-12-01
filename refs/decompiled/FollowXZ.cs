using UnityEngine;

public class FollowXZ : MonoBehaviour
{
	[SerializeField]
	private Transform target;

	private Transform m__E000;

	private void Start()
	{
		this.m__E000 = base.transform;
		_E000();
	}

	private void Update()
	{
		_E000();
	}

	private void _E000()
	{
		this.m__E000.position = new Vector3(target.position.x, this.m__E000.position.y, target.position.z);
	}
}
