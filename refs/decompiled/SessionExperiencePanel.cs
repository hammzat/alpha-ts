using System.Collections;
using EFT;
using UnityEngine;

public class SessionExperiencePanel : MonoBehaviour
{
	[SerializeField]
	private PlayerExperiencePanel _playerExperiencePanel;

	private int m__E000;

	public void _E000(Profile _E000, int _E001)
	{
		this.m__E000 = _E000.Info.Experience;
		StartCoroutine(this._E001(_E001));
	}

	private IEnumerator _E001(int _E000)
	{
		for (int i = 0; i < _E000; i += 4)
		{
			_playerExperiencePanel._E000(this.m__E000, i);
			yield return null;
		}
		_playerExperiencePanel._E000(this.m__E000, _E000);
	}
}
