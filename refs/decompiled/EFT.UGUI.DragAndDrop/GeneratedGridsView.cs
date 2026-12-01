using System;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.UGUI.DragAndDrop;

public class GeneratedGridsView : ContainedGridsView
{
	[SerializeField]
	private GridView _gridViewTemplate;

	private new GridView[] m__E000;

	public override void _E2B8(_E284 _E000, _E357 _E001, _E356 _E002, FilterPanel _E003, _E7BA _E004)
	{
		this.m__E000 = Array.ConvertAll(_E000.Grids, delegate
		{
			GridView gridView = UnityEngine.Object.Instantiate(_gridViewTemplate);
			gridView.transform.SetParent(base.transform, worldPositionStays: false);
			return gridView;
		});
		base._E000(_E000, this.m__E000, _E001, _E002, _E003, _E004);
	}

	public override void _E2B9()
	{
		base._E2B9();
		GridView[] array = this.m__E000;
		foreach (GridView gridView in array)
		{
			UnityEngine.Object.DestroyImmediate(gridView.gameObject);
		}
		this.m__E000 = null;
	}

	[CompilerGenerated]
	private new GridView _E000(_E23C _E000)
	{
		GridView gridView = UnityEngine.Object.Instantiate(_gridViewTemplate);
		gridView.transform.SetParent(base.transform, worldPositionStays: false);
		return gridView;
	}
}
