using System;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.UI;

public class SkillsScreen : UIElement
{
	[CompilerGenerated]
	private sealed class _E80C
	{
		internal Profile _E000;

		internal SkillsScreen _E001;

		internal void _E000(Action _E000)
		{
			this._E000.Skills._E000 += _E000;
		}

		internal void _E001(Action _E000)
		{
			this._E000.Skills._E000 -= _E000;
		}

		internal void _E002()
		{
			int extraSkillsPoints = this._E000.Skills.ExtraSkillsPoints;
			this._E001._skillPoints.text = ((extraSkillsPoints <= 0) ? string.Empty : string.Format(_E914._E000(87897), extraSkillsPoints, (extraSkillsPoints != 1) ? _E914._E000(87858) : string.Empty));
		}

		internal void _E003(SkillList _E000)
		{
			_E000._E000(this._E000.Skills, this._E001._sortMethod, this._E001._filterMethod);
		}

		internal void _E004(SkillThumbs _E000)
		{
			_E000._E000(this._E000.Skills, this._E001._sortMethod, this._E001._filterMethod);
		}

		internal void _E005()
		{
			this._E001.m__E000._E004();
		}
	}

	[SerializeField]
	private Text _skillPoints;

	[SerializeField]
	private SkillList _skillList;

	[SerializeField]
	private SkillThumbs _skillThumbs;

	[SerializeField]
	private DropDownBox _sortMethod;

	[SerializeField]
	private DropDownBox _filterMethod;

	[SerializeField]
	private Tab _listTab;

	[SerializeField]
	private Tab _thumbsTab;

	private new _E80D m__E000;

	private void Awake()
	{
		this.m__E000 = new _E80D(new Tab[2] { _listTab, _thumbsTab }, _listTab);
	}

	public void _E000(Profile _E000)
	{
		base._E000();
		_sortMethod._E001();
		_filterMethod._E001();
		_sortMethod._E002(new string[3]
		{
			_E914._E000(29596)._E000(),
			_E914._E000(89530)._E000(),
			_E914._E000(89509)._E000()
		});
		_sortMethod._E2D1(0f);
		_filterMethod._E002(new string[1] { _E914._E000(89489)._E000() }.Concat(Enum.GetNames(typeof(ESkillClass))._E001()).ToArray());
		_filterMethod._E2D1(0f);
		UI._E005(delegate(Action value)
		{
			_E000.Skills._E000 += value;
		}, delegate(Action value)
		{
			_E000.Skills._E000 -= value;
		}, delegate
		{
			int extraSkillsPoints = _E000.Skills.ExtraSkillsPoints;
			_skillPoints.text = ((extraSkillsPoints <= 0) ? string.Empty : string.Format(_E914._E000(87897), extraSkillsPoints, (extraSkillsPoints != 1) ? _E914._E000(87858) : string.Empty));
		});
		this.m__E000._E001(_listTab, _skillList, delegate(SkillList skillList)
		{
			skillList._E000(_E000.Skills, _sortMethod, _filterMethod);
		});
		this.m__E000._E001(_thumbsTab, _skillThumbs, delegate(SkillThumbs skillThumbs)
		{
			skillThumbs._E000(_E000.Skills, _sortMethod, _filterMethod);
		});
		UI._E001(delegate
		{
			this.m__E000._E004();
		});
		this.m__E000._E002(null);
	}

	public override void Close()
	{
		base.Close();
		_sortMethod._E004();
		_filterMethod._E004();
	}
}
