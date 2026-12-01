using UnityEngine;
using UnityEngine.UI;

public class BotGroupInfo : MonoBehaviour
{
	private _E103 m__E000;

	public Text field;

	public _E103 Group => this.m__E000;

	public void _E000(_E103 _E000)
	{
		this.m__E000 = _E000;
	}

	public void _E001()
	{
		field.text = this.m__E000._E000();
	}
}
