using System;
using UnityEngine;

public class UIElement : MonoBehaviour, IDisposable, _E826
{
	protected _E82B UI = new _E82B();

	public void Dispose()
	{
		Close();
	}

	public virtual void _E2B7()
	{
		_E000();
	}

	public virtual void Close()
	{
		UI.Dispose();
		_E001();
	}

	public void _E000()
	{
		base.gameObject.SetActive(value: true);
	}

	public void _E001()
	{
		base.gameObject.SetActive(value: false);
	}
}
