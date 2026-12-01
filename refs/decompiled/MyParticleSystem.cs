using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class MyParticleSystem : MonoBehaviour
{
	public string Name;

	public ParticleSystem System;

	private int _initialPoolSize = 15;

	private Transform _parent;

	private int _maxPoolSize = 60;

	private List<ParticlePoolItem> _usedSystems = new List<ParticlePoolItem>();

	private Queue<ParticlePoolItem> _freeSystems = new Queue<ParticlePoolItem>();

	private int _poolSize;

	public int InitialPoolSize
	{
		get
		{
			return _initialPoolSize;
		}
		set
		{
			_initialPoolSize = Mathf.Max(0, value);
		}
	}

	public int MaxPoolSize
	{
		get
		{
			return _maxPoolSize;
		}
		set
		{
			_maxPoolSize = Mathf.Max(InitialPoolSize, value);
		}
	}

	public void Start()
	{
		_parent = base.transform;
		for (int i = 0; i < InitialPoolSize; i++)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(System.gameObject);
			gameObject.transform.parent = _parent;
			ParticlePoolItem particlePoolItem = gameObject.AddComponent<ParticlePoolItem>();
			particlePoolItem._E000(_E000);
			_freeSystems.Enqueue(particlePoolItem);
			_poolSize++;
		}
	}

	private void _E000(ParticlePoolItem _E000)
	{
		_usedSystems.Remove(_E000);
		_freeSystems.Enqueue(_E000);
	}

	public void _E001(Vector3 _E000, Vector3 _E001)
	{
		if (_freeSystems.Count != 0)
		{
			ParticlePoolItem particlePoolItem = _freeSystems.Dequeue();
			_usedSystems.Add(particlePoolItem);
			particlePoolItem._E001(_E000, _E001);
		}
		else if (_poolSize < MaxPoolSize)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(System.gameObject);
			gameObject.transform.parent = _parent;
			ParticlePoolItem particlePoolItem = gameObject.AddComponent<ParticlePoolItem>();
			particlePoolItem._E000(this._E000);
			_usedSystems.Add(particlePoolItem);
			particlePoolItem._E001(_E000, _E001);
			_poolSize++;
		}
		else
		{
			ParticlePoolItem particlePoolItem = _usedSystems[0];
			_usedSystems.RemoveAt(0);
			particlePoolItem._E002();
			particlePoolItem._E001(_E000, _E001);
			_usedSystems.Add(particlePoolItem);
		}
	}
}
