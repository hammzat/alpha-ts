using UnityEngine;

public class PlayerCollider : MonoBehaviour
{
	public Rigidbody _rigidbody;

	public Vector3 PivotPoint;

	public bool Overlaps;

	public Vector3 Offset;

	public float Depenetration = 5f;

	public float Backspeed = 15f;

	private void Awake()
	{
		_E000();
	}

	[ContextMenu("Set depenetration")]
	private void _E000()
	{
		_rigidbody.maxDepenetrationVelocity = Depenetration;
	}

	private void FixedUpdate()
	{
		Vector3 vector = base.transform.parent.TransformPoint(PivotPoint);
		Offset = _rigidbody.transform.position - vector;
		_rigidbody.MovePosition(Vector3.Lerp(_rigidbody.transform.position, vector, Time.fixedDeltaTime * Backspeed));
		_rigidbody.velocity = Vector3.zero;
	}
}
