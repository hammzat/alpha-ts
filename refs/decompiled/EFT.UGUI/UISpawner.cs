using System;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.UGUI;

public class UISpawner<T> : MonoBehaviour where T : MonoBehaviour
{
	[SerializeField]
	protected T _object;

	[SerializeField]
	protected string _headerCaption;

	[SerializeField]
	protected int _headerFontSize;

	private T m__E000;

	[CompilerGenerated]
	private static Func<Transform, bool> m__E001;

	public virtual T SpawnedObject
	{
		get
		{
			if (this._E000 == null)
			{
				SpawnObject();
			}
			return this._E000;
		}
	}

	protected virtual T SpawnObject()
	{
		_E001();
		this._E000 = UnityEngine.Object.Instantiate(_object);
		T spawnedObject = SpawnedObject;
		RectTransform rectTransform = spawnedObject.transform as RectTransform;
		rectTransform._E000(base.transform as RectTransform);
		_E2D6(_headerCaption, _headerFontSize, _E002: false);
		_E794 obj = _E794._E001;
		obj._E000 = (Action)Delegate.Combine(obj._E000, new Action(_E000));
		return SpawnedObject;
	}

	internal virtual void _E2D6(string _E000, int _E001, bool _E002)
	{
	}

	private void _E000()
	{
		if (this._E000 != null && base.gameObject != null)
		{
			_E2D6(_headerCaption, _headerFontSize, _E002: false);
		}
	}

	private void _E001()
	{
		if (base.gameObject == null)
		{
			return;
		}
		foreach (Transform item in from Transform _E000 in base.transform
			where _E000 != null
			select _E000)
		{
			UnityEngine.Object.DestroyImmediate(item.gameObject);
		}
	}

	private void OnDestroy()
	{
		_E794 obj = _E794._E001;
		obj._E000 = (Action)Delegate.Remove(obj._E000, new Action(_E000));
	}

	[CompilerGenerated]
	private static bool _E002(Transform _E000)
	{
		return _E000 != null;
	}
}
