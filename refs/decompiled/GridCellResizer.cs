using UnityEngine;
using UnityEngine.UI;

public class GridCellResizer : MonoBehaviour
{
	private GridLayoutGroup _E000;

	public bool stretchWidth;

	public bool stretchHeight;

	public void OnEnable()
	{
		_E000 = GetComponent<GridLayoutGroup>();
	}

	public void Update()
	{
		if (_E000 != null && (stretchWidth || stretchHeight))
		{
			_E000.cellSize = new Vector2((!stretchWidth) ? _E000.cellSize.x : ((RectTransform)base.transform).rect.width, (!stretchHeight) ? _E000.cellSize.y : ((RectTransform)base.transform).rect.height);
		}
	}
}
