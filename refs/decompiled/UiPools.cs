using System.Collections;
using System.Collections.Generic;
using EFT.UGUI.DragAndDrop;
using UnityEngine;

public class UiPools : MonoBehaviourSingleton<UiPools>
{
	private readonly string[] m__E000 = new string[4]
	{
		_E914._E000(3960),
		_E914._E000(3935),
		_E914._E000(3902),
		_E914._E000(3847)
	};

	private Dictionary<string, _E128<ItemView>> m__E001;

	public IEnumerator _E000()
	{
		this.m__E001 = new Dictionary<string, _E128<ItemView>>();
		string[] array = this.m__E000;
		foreach (string text in array)
		{
			ResourceRequest resourceRequest = Resources.LoadAsync<ItemView>(text);
			yield return resourceRequest;
			_E128<ItemView> obj = new _E128<ItemView>(Object.Instantiate((ItemView)resourceRequest.asset), 50);
			yield return obj._E056()._E008();
			obj.ParentObject.transform.SetParent(base.transform, worldPositionStays: false);
			this.m__E001[text] = obj;
		}
	}

	public _E000 _E001<_E000>(string _E000)
	{
		if (this.m__E001 == null)
		{
			Debug.LogError(_E914._E000(4075));
			return default(_E000);
		}
		return this.m__E001[_E000]._E055().GetComponent<_E000>();
	}

	public override void OnDestroy()
	{
		if (this.m__E001 == null)
		{
			return;
		}
		foreach (_E128<ItemView> value in this.m__E001.Values)
		{
			value._E058();
		}
		base.OnDestroy();
	}
}
