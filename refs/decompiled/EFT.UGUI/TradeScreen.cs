using System;
using UnityEngine;

namespace EFT.UGUI;

public class TradeScreen : MonoBehaviour
{
	private Action m__E000;

	public void _E000(Action _E000)
	{
		this.m__E000 = _E000;
		base.gameObject.SetActive(value: true);
	}

	public void _E001()
	{
		this.m__E000();
	}

	public void _E002()
	{
		base.gameObject.SetActive(value: false);
	}
}
