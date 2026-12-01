using UnityEngine;
using UnityEngine.UI;

public class RepairWarningStatus : UIElement
{
	[SerializeField]
	private Text _label;

	public void _E000(string _E000)
	{
		base._E000();
		_label.text = _E000;
	}

	public override void Close()
	{
		base.Close();
		Object.Destroy(base.gameObject);
	}
}
