using UnityEngine.UI;

namespace EFT.UGUI;

public class UISpawnableToggle : UISpawnableButton
{
	public AnimatedToggle Toggle;

	internal new bool _E000
	{
		get
		{
			return Toggle._E000;
		}
		set
		{
			Toggle._E000 = value;
		}
	}

	internal void _E000(ToggleGroup _E000)
	{
		Toggle.group = _E000;
	}
}
