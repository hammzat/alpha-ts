using EFT.InventoryLogic;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class ItemWideView : MonoBehaviour
{
	[SerializeField]
	private Text _name;

	[SerializeField]
	private Text _count;

	[SerializeField]
	private Image _image;

	public void _E000(Item _E000)
	{
		if (_E000 == null)
		{
			Debug.LogError(_E914._E000(87847));
			return;
		}
		Sprite sprite = ItemViewFactory._E003(_E000).Sprite;
		_image.gameObject.SetActive(sprite != null);
		_image.sprite = sprite;
		_name.text = _E000.Name._E000();
		if (_E000.StackObjectsCount > 1)
		{
			Text text = _name;
			string text2 = text.text;
			text.text = text2 + _E914._E000(7270) + _E000.StackObjectsCount + _E914._E000(7275);
		}
		if (_E000.StackObjectsCount > 1)
		{
			_count.text = _E000.StackObjectsCount.ToString();
		}
		else
		{
			_count.text = string.Empty;
		}
	}
}
