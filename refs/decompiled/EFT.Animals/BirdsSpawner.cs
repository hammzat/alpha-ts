using System.Collections;
using BezierSplineTools;
using UnityEngine;

namespace EFT.Animals;

public class BirdsSpawner : MonoBehaviour
{
	[SerializeField]
	private BezierSpline[] _paths;

	[SerializeField]
	private GameObject[] _birdsPrefabs;

	[SerializeField]
	private int _count;

	[SerializeField]
	private float _spawnDelay = 5f;

	private void Awake()
	{
		_E000();
	}

	public void _E000()
	{
		if (_count > 0)
		{
			_E001(_count);
		}
	}

	public void _E001(int _E000)
	{
		if (_paths.Length == 0 || _birdsPrefabs.Length == 0)
		{
			Debug.LogError(_E914._E000(31369));
		}
		else
		{
			StartCoroutine(_E002(_E000));
		}
	}

	private IEnumerator _E002(int _E000)
	{
		int num = 0;
		while (num < _E000)
		{
			BezierSpline[] paths = _paths;
			foreach (BezierSpline bezierSpline in paths)
			{
				GameObject original = _birdsPrefabs[Random.Range(0, _birdsPrefabs.Length)];
				Bird component = Object.Instantiate(original).GetComponent<Bird>();
				component.gameObject.transform.SetParent(base.transform, worldPositionStays: false);
				BirdCurveBrain birdCurveBrain = component.gameObject.AddComponent<BirdCurveBrain>();
				birdCurveBrain._E000(bezierSpline);
				num++;
				if (num >= _E000)
				{
					yield break;
				}
			}
			yield return new WaitForSeconds(_spawnDelay);
		}
	}
}
