using UnityEngine;
using UnityEngine.UI;

public class ExperienceArticleView : UIElement
{
	[SerializeField]
	private Text _caption;

	[SerializeField]
	private Text _value;

	public void _E000(_E7EE _E000)
	{
		base._E000();
		_caption.text = _E000.Name;
		_value.text = _E000.Value._E000();
	}
}
