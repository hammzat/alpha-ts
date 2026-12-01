using System;
using EFT.UGUI.DragAndDrop;
using UnityEngine;

namespace EFT.UGUI;

public class GridWindow : Window
{
	[SerializeField]
	private GridView _gridView;

	public void _E000(_E284 _E000, _E23C _E001, _E357 _E002, Action _E003, _E7BA _E004)
	{
		base._E2C7(_E003);
		_caption.text = _E000.ShortName._E000();
		_itemType.text = string.Empty;
		_gridView._E000(_E001, _E002, null, null, _E004);
	}

	public override void _E2BA()
	{
		_gridView._E2BA();
		base._E2BA();
	}
}
