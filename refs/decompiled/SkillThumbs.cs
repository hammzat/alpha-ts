using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

public class SkillThumbs : SkillContainer<SkillIcon>
{
	[CompilerGenerated]
	private sealed class _E809
	{
		internal _E527 _E000;

		internal SkillThumbs _E001;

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
	private SkillTooltip _tooltip;

	public void _E000(_E51A _E000, DropDownBox _E001, DropDownBox _E002)
	{
		Show(_E000, _E001, _E002, delegate(_E527 obj, SkillIcon skillIcon)
		{
			skillIcon._E002(SkillManager, obj, delegate(bool flag, PointerEventData pointerEventData)
			{
				if (flag)
				{
					_tooltip._E000(obj, pointerEventData.position);
				}
				else
				{
					_tooltip.Close();
				}
			});
		});
	}

	[CompilerGenerated]
	private void _E001(_E527 _E000, SkillIcon _E001)
	{
		_E001._E002(SkillManager, _E000, delegate(bool flag, PointerEventData pointerEventData)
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
