using System.Collections.Generic;
using UnityEngine;

[_E0CE(-700)]
public sealed class EnhancedInput : MonoBehaviour
{
	private readonly Dictionary<KeyCode, _E224> m__E000 = new Dictionary<KeyCode, _E224>();

	public void _E000(IEnumerable<KeyCode> _E000)
	{
		this.m__E000.Clear();
		foreach (KeyCode item in _E000)
		{
			this.m__E000[item] = new _E224(item, 1f);
		}
	}

	public void Update()
	{
		foreach (KeyValuePair<KeyCode, _E224> item in this.m__E000)
		{
			item.Value.Update();
		}
	}

	public bool _E001(KeyCode _E000)
	{
		_E224 value;
		return (!this.m__E000.TryGetValue(_E000, out value)) ? Input.GetKeyDown(_E000) : value._E0B8()._E002();
	}

	public bool _E002(KeyCode _E000)
	{
		_E224 value;
		return (!this.m__E000.TryGetValue(_E000, out value)) ? Input.GetKey(_E000) : value._E0B8()._E004();
	}

	public bool _E003(KeyCode _E000)
	{
		_E224 value;
		return (!this.m__E000.TryGetValue(_E000, out value)) ? Input.GetKeyUp(_E000) : value._E0B8()._E003();
	}
}
