using CW2;
using UnityEngine;

public class GarbageEmitter : MonoBehaviour
{
	public GameObject[] Garbage;

	public float Speed = 1f;

	public float Delay = 0.1f;

	public bool SaveCollider = true;

	public bool DontDesttroyComponents;

	private float m__E000;

	private void Update()
	{
		if (Input.GetMouseButton(0) && this.m__E000 < Time.time)
		{
			this.m__E000 = Time.time + Delay;
			Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
			GameObject gameObject = Garbage[Random.Range(0, Garbage.Length)];
			_E000(gameObject, ray.origin, ray.direction * Speed);
		}
	}

	private void _E000(GameObject _E000, Vector3 _E001, Vector3 _E002)
	{
		GameObject gameObject = (GameObject)Object.Instantiate(_E000, _E001, Random.rotation);
		gameObject.transform.SetParent(base.transform, worldPositionStays: true);
		if (gameObject.GetComponent<Collider>() == null)
		{
			gameObject.AddComponent<MeshCollider>().convex = true;
		}
		Rigidbody rigidbody = gameObject.AddComponent<Rigidbody>();
		rigidbody.velocity = _E002;
		rigidbody.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;
		AdditiveMeshBaker additiveMeshBaker = gameObject.AddComponent<AdditiveMeshBaker>();
		additiveMeshBaker.SaveCollider = true;
		additiveMeshBaker.DontDesttroyComponents = false;
	}
}
