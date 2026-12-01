using UnityEngine;
using UnityEngine.UI;

public class PlayerLevelPanel : MonoBehaviour
{
	[SerializeField]
	private Text _level;

	[SerializeField]
	private Image _icon;

	public void _E000(int _E000)
	{
		_level.text = string.Format(_E914._E000(85486), _E000);
		_E001(_icon, _E000);
	}

	public static void _E001(Image _E000, int _E001)
	{
		int num = ((_E001 <= 80) ? (((int)((float)_E001 / 5f) + 1) * 5) : 80);
		_E000.sprite = Resources.Load<Sprite>(_E914._E000(85463) + num);
		_E000.preserveAspect = true;
	}
}
