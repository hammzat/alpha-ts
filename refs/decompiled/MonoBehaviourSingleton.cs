using UnityEngine;

public class MonoBehaviourSingleton<T> : MonoBehaviour where T : MonoBehaviourSingleton<T>
{
	public static T Instance => _E049<T>.Instance;

	public static bool Instantiated => _E049<T>.Instantiated;

	public virtual void Awake()
	{
		_E049<T>._E000((T)this);
	}

	public virtual void OnDestroy()
	{
		_E049<T>._E002((T)this);
	}
}
