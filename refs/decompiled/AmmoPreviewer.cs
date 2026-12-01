using UnityEngine;
using UnityEngine.UI;

public class AmmoPreviewer : MonoBehaviour
{
	[SerializeField]
	private Color _idlingColor;

	[SerializeField]
	private Color _selectColor;

	[SerializeField]
	private Image _ammoIcon;

	[SerializeField]
	private Image _background;

	[SerializeField]
	private Image _border;

	[SerializeField]
	private Text _itemName;

	public void _E000()
	{
		_background.color = _selectColor;
		_border.gameObject.SetActive(value: true);
	}

	public void _E001()
	{
		_background.color = _idlingColor;
		_border.gameObject.SetActive(value: false);
	}

	public void _E002(Sprite _E000)
	{
		_ammoIcon.sprite = _E000;
	}

	public void _E003()
	{
		_ammoIcon.transform.Rotate(0f, 0f, 90f);
		_ammoIcon.SetNativeSize();
	}

	public void _E004(string _E000)
	{
		_itemName.text = _E000;
	}
}
