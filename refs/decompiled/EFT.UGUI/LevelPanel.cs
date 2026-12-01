using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class LevelPanel : MonoBehaviour
{
	[SerializeField]
	private Image _icon;

	[SerializeField]
	private Text _level;

	[SerializeField]
	private Text _survives;

	[SerializeField]
	private Text _kills;

	[SerializeField]
	private Text _leaveRate;

	[SerializeField]
	private Text _surviveKillRate;

	[SerializeField]
	private Text _killDeadRate;

	[SerializeField]
	private Text _online;

	public void _E000(Profile _E000)
	{
		base.gameObject.SetActive(value: true);
	}

	private void _E001()
	{
		base.gameObject.SetActive(value: false);
	}
}
