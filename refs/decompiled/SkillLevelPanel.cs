using UnityEngine;
using UnityEngine.UI;

public class SkillLevelPanel : MonoBehaviour
{
	[SerializeField]
	private GameObject _eliteIcon;

	[SerializeField]
	private Text _level;

	public void _E000(_E527 _E000)
	{
		bool isEliteLevel = _E000.IsEliteLevel;
		_eliteIcon.SetActive(isEliteLevel);
		_level.gameObject.SetActive(!isEliteLevel);
		_level.text = _E000.Level.ToString();
	}
}
