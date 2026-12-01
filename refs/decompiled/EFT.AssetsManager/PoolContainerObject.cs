using System.Collections.Generic;
using UnityEngine;

namespace EFT.AssetsManager;

public class PoolContainerObject : MonoBehaviour
{
	[SerializeField]
	private GameObject _originGameObject;

	public List<AssetPoolObject> PoolObjects = new List<AssetPoolObject>(20);

	public GameObject OriginGameObject
	{
		get
		{
			return _originGameObject;
		}
		set
		{
			_originGameObject = value;
			_originGameObject.transform.SetParent(base.transform);
		}
	}

	public void _E000(AssetPoolObject _E000)
	{
		PoolObjects.Add(_E000);
		_E000.transform.SetParent(base.transform);
	}

	public void _E001(AssetPoolObject _E000)
	{
		PoolObjects.Remove(_E000);
		_E000.transform.SetParent(null);
	}
}
