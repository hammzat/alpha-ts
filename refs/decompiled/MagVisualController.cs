using System.Collections.Generic;
using EFT.AssetsManager;
using UnityEngine;

public class MagVisualController : AssetPoolObject
{
	private new const string m__E000 = "patron_";

	private new List<KeyValuePair<int, Transform>> m__E001;

	private _E2B6 _E002;

	private void _E000()
	{
		if (this.m__E001 != null)
		{
			return;
		}
		this.m__E001 = new List<KeyValuePair<int, Transform>>();
		List<Transform> list = _E5BB._E018(base.transform, _E914._E000(53642), _E002: false);
		foreach (Transform item in list)
		{
			string s = item.name.Replace(_E914._E000(53642), string.Empty);
			int key = int.Parse(s);
			this.m__E001.Add(new KeyValuePair<int, Transform>(key, item));
		}
	}

	public override void _E1F1<_E011>(_E129<_E011> _E000)
	{
		base._E1F1(_E000);
		this._E000();
	}

	protected override void ReturnToPool()
	{
		_E002 = null;
		base.ReturnToPool();
	}

	public void _E001(_E2B6 _E000)
	{
		_E002 = _E000;
		if (_E000.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < this.m__E001.Count; i++)
		{
			KeyValuePair<int, Transform> keyValuePair = this.m__E001[i];
			if (keyValuePair.Key > _E002.Count)
			{
				keyValuePair.Value.gameObject.SetActive(value: false);
				continue;
			}
			keyValuePair.Value.gameObject.SetActive(value: true);
			_E260 obj = _E002._E000(i);
			GameObject gameObject = _E049<_E4E2>.Instance._E00A(obj);
			AmmoPoolObject component = gameObject.GetComponent<AmmoPoolObject>();
			if (component != null)
			{
				component._E001(_E000: false);
			}
			gameObject.transform.SetParent(keyValuePair.Value);
			gameObject.transform.localPosition = Vector3.zero;
			gameObject.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
		}
	}

	private void Update()
	{
		for (int i = 0; i < this.m__E001.Count; i++)
		{
			KeyValuePair<int, Transform> keyValuePair = this.m__E001[i];
			if (keyValuePair.Key > _E002.Count && keyValuePair.Value.gameObject.activeSelf)
			{
				keyValuePair.Value.gameObject.SetActive(value: false);
			}
		}
	}
}
