using UnityEngine;

namespace EFT.UGUI.DragAndDrop;

public class TemplatedGridsView : ContainedGridsView
{
	[SerializeField]
	private GridView[] _presetGridViews;

	public override void _E2B8(_E284 _E000, _E357 _E001, _E356 _E002, FilterPanel _E003, _E7BA _E004)
	{
		base._E000(_E000, _presetGridViews, _E001, _E002, _E003, _E004);
	}
}
