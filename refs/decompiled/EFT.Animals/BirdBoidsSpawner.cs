using System.Collections;
using UnityEngine;

namespace EFT.Animals;

public class BirdBoidsSpawner : MonoBehaviour
{
	[Header("Spawn")]
	[SerializeField]
	private GameObject[] _birdsPrefabs;

	[SerializeField]
	private int _count;

	[SerializeField]
	private float _spawnDelay = 5f;

	[SerializeField]
	private float _spawnRadius = 10f;

	[Header("Boids:")]
	[Header("Behaviour")]
	public float BaseSpeed = 6f;

	public float CohesionRadius = 20f;

	public float SeparationMaxSqrDistance = 25f;

	public int MinBoidsForCohesion = 2;

	public int MaxBoidsForCohesion = 5;

	[Header("Update")]
	public float CalculationVelocityInterval = 1f;

	public float UpdateDirectionInterval = 0.1f;

	[Header("Mults")]
	public float VelocityMult = 1f;

	public float SeparationMult = 1f;

	public float CohesionMult = 1f;

	public float AlignmentMult = 1f;

	[Header("Swarm Center")]
	public float SwarmSqrRadius = 400f;

	[HideInInspector]
	public Transform TransformCache;

	private void Awake()
	{
		TransformCache = base.transform;
		_E000();
	}

	[_E83E]
	public void _E000()
	{
		if (_count > 0)
		{
			_E001(_count);
		}
	}

	public void _E001(int _E000)
	{
		StartCoroutine(_E002(_E000));
	}

	private IEnumerator _E002(int _E000)
	{
		int num = 0;
		while (num < _E000)
		{
			GameObject original = _birdsPrefabs[Random.Range(0, _birdsPrefabs.Length)];
			Bird component = Object.Instantiate(original).GetComponent<Bird>();
			component.gameObject.transform.SetParent(base.transform, worldPositionStays: false);
			component.gameObject.transform.position = base.transform.position + Random.insideUnitSphere * _spawnRadius;
			BirdBoidBrain birdBoidBrain = component.gameObject.AddComponent<BirdBoidBrain>();
			birdBoidBrain._E000(this);
			num++;
			if (num >= _E000)
			{
				break;
			}
			if (_spawnDelay > 0f)
			{
				yield return new WaitForSeconds(_spawnDelay);
			}
		}
	}
}
