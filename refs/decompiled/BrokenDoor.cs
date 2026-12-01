using System.Collections;
using UnityEngine;

public class BrokenDoor : MonoBehaviour
{
	public Rigidbody[] Splinters;

	public Vector3 ExplosionCenter;

	public ParticleSystem VFX;

	[Header("Turned ON when breaking door")]
	public GameObject[] On;

	[Header("Turned OFF when breaking door")]
	public GameObject[] Off;

	public Collider[] IgnoreColliders;

	public void OnDrawGizmos()
	{
		Gizmos.color = Color.red;
		Gizmos.DrawCube(base.transform.parent.InverseTransformPoint(ExplosionCenter), Vector3.one * 0.2f);
	}

	public void _E000()
	{
		Rigidbody[] splinters = Splinters;
		foreach (Rigidbody rigidbody in splinters)
		{
			Collider[] ignoreColliders = IgnoreColliders;
			foreach (Collider collider in ignoreColliders)
			{
				Physics.IgnoreCollision(rigidbody.GetComponentInChildren<Collider>(), collider);
			}
		}
	}

	public void _E001(Vector3 _E000)
	{
		GameObject[] off = Off;
		foreach (GameObject gameObject in off)
		{
			gameObject.SetActive(value: false);
		}
		GameObject[] array = On;
		foreach (GameObject gameObject2 in array)
		{
			gameObject2.SetActive(value: true);
		}
		base.gameObject.SetActive(value: true);
		Vector3 vector = base.transform.parent.InverseTransformPoint(ExplosionCenter);
		Vector3 vector2 = base.transform.parent.InverseTransformPoint(new Vector3(0f - ExplosionCenter.x, ExplosionCenter.y, ExplosionCenter.z));
		Vector3 explosionPosition = ((!(Vector3.Distance(vector2, _E000) > Vector3.Distance(vector, _E000))) ? vector2 : vector);
		VFX.Play(withChildren: true);
		Rigidbody[] splinters = Splinters;
		foreach (Rigidbody rigidbody in splinters)
		{
			if (!(rigidbody == null))
			{
				rigidbody.isKinematic = false;
				rigidbody.AddExplosionForce(0.66f, explosionPosition, 1f, 0.3f, ForceMode.Impulse);
			}
		}
		StartCoroutine(_E002());
	}

	private IEnumerator _E002()
	{
		int num = 0;
		do
		{
			yield return new WaitForSeconds(1f);
			num = 0;
			Rigidbody[] splinters = Splinters;
			foreach (Rigidbody rigidbody in splinters)
			{
				if (!(rigidbody == null))
				{
					if (rigidbody.IsSleeping())
					{
						Object.Destroy(rigidbody);
					}
					else
					{
						num++;
					}
				}
			}
		}
		while (num > 0);
	}
}
