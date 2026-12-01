using UnityEngine;
using UnityEngine.UI;

public class BuffPanel : BuffThumb
{
	[SerializeField]
	private BuffIcon _icon;

	[SerializeField]
	private Text _description;

	public void _E000(_E527 _E000, _E51A._E51E _E001)
	{
		((UIElement)this)._E000();
		_skill = _E000;
		_buff = _E001;
		_icon._E002(_E001, _E000);
		UI._E000(_icon);
	}

	public new void _E001()
	{
		bool flag = _buff.BuffType != _E51A.EBuffType.Simple && _skill.IsEliteLevel;
		_description.text = ((!flag) ? string.Empty : _E914._E000(89374)) + BuffIcon._E001(_buff);
		_icon._E003();
	}
}
