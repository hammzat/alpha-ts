using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT.UGUI;

public class SkillsAndMasteringScreen : UIElement
{
	[CompilerGenerated]
	private sealed class _E80B
	{
		internal Profile _E000;

		internal _E357 _E001;

		internal SkillsAndMasteringScreen _E002;

		internal void _E000(SkillsScreen _E000)
		{
			_E000._E000(this._E000);
		}

		internal void _E001(MasteringScreen _E000)
		{
			_E000._E000(this._E000, this._E001);
		}

		internal void _E002()
		{
			this._E002.m__E000._E004();
		}
	}

	[SerializeField]
	private PlayerExperiencePanel _playerExperiencePanel;

	[SerializeField]
	private SkillsScreen _skillsScreen;

	[SerializeField]
	private MasteringScreen _masteringScreen;

	[SerializeField]
	private Tab _skillsTab;

	[SerializeField]
	private Tab _masteringTab;

	private new _E80D m__E000;

	private void Awake()
	{
		this.m__E000 = new _E80D(new Tab[2] { _skillsTab, _masteringTab }, _skillsTab);
	}

	public void _E000(Profile _E000, _E357 _E001)
	{
		base._E000();
		_playerExperiencePanel._E000(_E000.Info.Experience, 0);
		this.m__E000._E001(_skillsTab, _skillsScreen, delegate(SkillsScreen skillsScreen)
		{
			skillsScreen._E000(_E000);
		});
		this.m__E000._E001(_masteringTab, _masteringScreen, delegate(MasteringScreen masteringScreen)
		{
			masteringScreen._E000(_E000, _E001);
		});
		UI._E001(delegate
		{
			this.m__E000._E004();
		});
		this.m__E000._E002(null);
	}
}
