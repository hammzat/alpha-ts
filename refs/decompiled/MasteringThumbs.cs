using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MasteringThumbs : MasteringContainer<MasteringIcon>
{
	[CompilerGenerated]
	private sealed class _E802
	{
		internal KeyValuePair<string, _E528> _E000;

		internal MasteringThumbs _E001;

		internal void _E000(bool _E000, PointerEventData _E001)
		{
			if (_E000)
			{
				this._E001._tooltip._E000(this._E000, _E001.position);
			}
			else
			{
				this._E001._tooltip.Close();
			}
		}
	}

	[SerializeField]
	private MasteringTooltip _tooltip;

	public void _E000(_E51A _E000, DropDownBox _E001, DropDownBox _E002, InputField _E003, _E357 _E004)
	{
		Show(_E000, _E001, _E002, _E003, _E004, delegate(KeyValuePair<string, _E528> keyValuePair, MasteringIcon masteringIcon)
		{
			masteringIcon._E000(SkillManager, keyValuePair, delegate(bool flag, PointerEventData pointerEventData)
			{
				if (flag)
				{
					_tooltip._E000(keyValuePair, pointerEventData.position);
				}
				else
				{
					_tooltip.Close();
				}
			});
		});
	}

	[CompilerGenerated]
	private void _E001(KeyValuePair<string, _E528> _E000, MasteringIcon _E001)
	{
		_E001._E000(SkillManager, _E000, delegate(bool flag, PointerEventData pointerEventData)
		{
			if (flag)
			{
				_tooltip._E000(_E000, pointerEventData.position);
			}
			else
			{
				_tooltip.Close();
			}
		});
	}
}
