using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class ButtonSwitcher : MonoBehaviour
{
	private GameObject m__E000;

	private IEnumerable<GameObject> m__E001;

	[CompilerGenerated]
	private static Func<Button, GameObject> _E002;

	private void Start()
	{
		this.m__E001 = from _E000 in base.transform.parent.GetComponentsInChildren<Button>()
			select _E000.gameObject.GetComponentsInChildren<Transform>(includeInactive: true)[1].gameObject;
		GetComponent<Button>().onClick.AddListener(delegate
		{
			if (this.m__E000 == null)
			{
				foreach (GameObject item in this.m__E001)
				{
					if (item.transform.parent == base.gameObject.transform)
					{
						this.m__E000 = item;
					}
				}
			}
			this.m__E000.SetActive(!this.m__E000.activeSelf);
		});
	}

	[CompilerGenerated]
	private static GameObject _E000(Button _E000)
	{
		return _E000.gameObject.GetComponentsInChildren<Transform>(includeInactive: true)[1].gameObject;
	}

	[CompilerGenerated]
	private void _E001()
	{
		if (this.m__E000 == null)
		{
			foreach (GameObject item in this.m__E001)
			{
				if (item.transform.parent == base.gameObject.transform)
				{
					this.m__E000 = item;
				}
			}
		}
		this.m__E000.SetActive(!this.m__E000.activeSelf);
	}
}
