using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine.UI;

public class MasteringList : MasteringContainer<MasteringPanel>
{
	public void _E000(_E51A _E000, DropDownBox _E001, DropDownBox _E002, InputField _E003, _E357 _E004)
	{
		Show(_E000, _E001, _E002, _E003, _E004, delegate(KeyValuePair<string, _E528> keyValuePair, MasteringPanel masteringPanel)
		{
			masteringPanel._E000(SkillManager, keyValuePair);
		});
	}

	[CompilerGenerated]
	private void _E001(KeyValuePair<string, _E528> _E000, MasteringPanel _E001)
	{
		_E001._E000(SkillManager, _E000);
	}
}
