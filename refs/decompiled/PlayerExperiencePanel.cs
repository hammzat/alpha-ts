using EFT;
using UnityEngine;
using UnityEngine.UI;

public class PlayerExperiencePanel : MonoBehaviour
{
	[SerializeField]
	private PlayerLevelPanel _currentLevel;

	[SerializeField]
	private PlayerLevelPanel _nextLevel;

	[SerializeField]
	private Text _currentExperience;

	[SerializeField]
	private Text _remainingExperience;

	[SerializeField]
	private Text _newExperience;

	[SerializeField]
	private TwoValueBar _experienceBar;

	public void _E000(int _E000, int _E001)
	{
		int num = _E000 + _E001;
		int num2 = Profile._E513._E000(num);
		int num3 = Profile._E513._E001(num2);
		int num4 = Profile._E513._E001(num2 + 1);
		int num5 = num - num3;
		_currentLevel._E000(num2);
		_nextLevel._E000(num2 + 1);
		_currentExperience.text = string.Format(_E914._E000(85278) + num5._E000(), _E914._E000(85498)._E000());
		_remainingExperience.text = string.Format(_E914._E000(85278) + (num4 - num)._E000(), _E914._E000(85473)._E000());
		_newExperience.text = _E914._E000(11168) + _E001._E000();
		int num6 = _E000 - num3;
		_experienceBar._E000(((num6 < 0) ? 0f : ((float)num6)) / (float)(num4 - num3));
		_experienceBar._E001((float)num5 / (float)(num4 - num3));
	}
}
