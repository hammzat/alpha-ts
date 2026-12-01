using UnityEngine;

public class Trigger : MonoBehaviour
{
	[SerializeField]
	private float _impactForceThreshold;

	private float _E000 => _impactForceThreshold * _impactForceThreshold;

	public void _E000(Vector3 _E000, float _E001)
	{
		BoxFracture[] components = base.gameObject.GetComponents<BoxFracture>();
		foreach (BoxFracture boxFracture in components)
		{
			boxFracture._E000(_E000, _E001);
		}
	}

	private void OnCollisionEnter(Collision c)
	{
		float sqrMagnitude = c.relativeVelocity.sqrMagnitude;
		if (!(sqrMagnitude < this._E000))
		{
			_E000(c.contacts[0].point, sqrMagnitude * 0.1f / this._E000);
		}
	}
}
