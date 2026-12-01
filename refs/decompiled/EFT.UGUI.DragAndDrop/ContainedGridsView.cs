using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace EFT.UGUI.DragAndDrop;

public abstract class ContainedGridsView : MonoBehaviour
{
	public GridView[] GridViews;

	internal List<ItemView> _E000
	{
		get
		{
			List<ItemView> list = new List<ItemView>();
			GridView[] gridViews = GridViews;
			foreach (GridView gridView in gridViews)
			{
				list.AddRange(gridView._E000);
			}
			return list;
		}
	}

	public abstract void _E2B8(_E284 _E000, _E357 _E001, _E356 _E002, FilterPanel _E003, _E7BA _E004);

	public void _E000(_E284 _E000, GridView[] _E001, _E357 _E002, _E356 _E003, FilterPanel _E004, _E7BA _E005)
	{
		if (_E000 != null)
		{
			base.gameObject.SetActive(value: true);
			GridViews = _E001;
			_E23C[] array = _E000.Containers.OfType<_E23C>().ToArray();
			for (int i = 0; i < _E001.Length && i < array.Length; i++)
			{
				_E001[i]._E000(array[i], _E002, _E003, _E004, _E005);
			}
		}
	}

	public virtual void _E2B9()
	{
		GridView[] gridViews = GridViews;
		foreach (GridView gridView in gridViews)
		{
			gridView._E2BA();
		}
		base.gameObject.SetActive(value: false);
	}
}
