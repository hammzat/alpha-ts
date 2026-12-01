public class BuffThumb : UIElement
{
	protected _E51A._E51E _buff;

	protected _E527 _skill;

	public new void _E000()
	{
		base.gameObject.SetActive((_skill.Level != 0 && _buff.BuffType != _E51A.EBuffType.Elite) || _skill.IsEliteLevel);
	}
}
