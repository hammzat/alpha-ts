using System.Collections.Generic;
using UnityEngine;

namespace EFT.AssetsManager;

public class AssetPoolObject : MonoBehaviour
{
	protected bool _isInited;

	private _E126 m__E000;

	private bool m__E001;

	public List<Component> RegisteredComponentsToClean = new List<Component>();

	public List<Collider> RegisteredComponentsToDisable = new List<Collider>();

	public static void _E000(GameObject _E000)
	{
		_E002(_E000);
		if (_E000.GetComponent<AssetPoolObject>() == null)
		{
			Object.DestroyImmediate(_E000);
		}
	}

	public static void _E001(GameObject _E000)
	{
		_E002(_E000);
		if (_E000.GetComponent<AssetPoolObject>() == null)
		{
			Object.DestroyImmediate(_E000);
		}
	}

	private static void _E002(GameObject _E000)
	{
		AssetPoolObject component = _E000.GetComponent<AssetPoolObject>();
		if (component != null)
		{
			component.ReturnToPool();
		}
		AssetPoolObject[] componentsInChildren = _E000.GetComponentsInChildren<AssetPoolObject>(includeInactive: true);
		for (int num = componentsInChildren.Length - 1; num >= 0; num--)
		{
			AssetPoolObject assetPoolObject = componentsInChildren[num];
			if (component != null && assetPoolObject != component)
			{
				assetPoolObject.ReturnToPool();
			}
		}
	}

	protected virtual void ReturnToPool()
	{
		foreach (Component item in RegisteredComponentsToClean)
		{
			if (item is Rigidbody)
			{
				Object.Destroy(item);
			}
			else
			{
				Object.DestroyImmediate(item);
			}
		}
		RegisteredComponentsToClean.Clear();
		foreach (Collider item2 in RegisteredComponentsToDisable)
		{
			item2.enabled = false;
		}
		RegisteredComponentsToDisable.Clear();
		if (this.m__E000 == null && !_isInited)
		{
			base.gameObject.SetActive(value: false);
			Object.Destroy(base.gameObject);
		}
		else
		{
			_E004();
			this.m__E000._E054(this);
		}
	}

	public virtual void _E1F1<_E011>(_E129<_E011> _E000) where _E011 : AssetPoolObject
	{
		this.m__E000 = _E000;
		_isInited = true;
	}

	public void _E003<_E011>(_E129<_E011> _E000) where _E011 : AssetPoolObject
	{
		if (_E000 == this.m__E000)
		{
			this.m__E001 = true;
			Object.Destroy(base.gameObject);
		}
	}

	private void OnDestroy()
	{
		if (!this.m__E001 && this.m__E000 != null && !this.m__E000.IsCleared)
		{
			Debug.LogErrorFormat(_E914._E000(53256), this.m__E000.ToString());
		}
	}

	private void _E004()
	{
		base.transform.SetParent(null);
		base.transform.localScale = Vector3.one;
	}
}
