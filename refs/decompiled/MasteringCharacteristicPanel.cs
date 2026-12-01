public class MasteringCharacteristicPanel : CharacteristicPanel
{
	public int MaxVal = 1500;

	public override void _E2CC()
	{
		base._E2CC();
		ValueText.text = string.Format(_E914._E000(46317), ItemQuality.Base(), MaxVal);
	}
}
