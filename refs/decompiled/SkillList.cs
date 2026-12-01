using System.Runtime.CompilerServices;

public class SkillList : SkillContainer<SkillPanel>
{
	public void _E000(_E51A _E000, DropDownBox _E001, DropDownBox _E002)
	{
		Show(_E000, _E001, _E002, delegate(_E527 obj, SkillPanel skillPanel)
		{
			skillPanel._E000(SkillManager, obj);
		});
	}

	[CompilerGenerated]
	private void _E001(_E527 _E000, SkillPanel _E001)
	{
		_E001._E000(SkillManager, _E000);
	}
}
