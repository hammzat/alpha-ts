using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SkillClassIcon : MonoBehaviour
{
	[SerializeField]
	private Image _background;

	[SerializeField]
	private Text _symbol;

	private static readonly Dictionary<ESkillClass, Color> m__E000;

	private static readonly Dictionary<ESkillClass, string> _E001;

	static SkillClassIcon()
	{
		SkillClassIcon.m__E000 = new Dictionary<ESkillClass, Color>
		{
			{
				ESkillClass.Physical,
				new Color32(103, 177, 184, byte.MaxValue)
			},
			{
				ESkillClass.Combat,
				new Color32(184, 87, 57, byte.MaxValue)
			},
			{
				ESkillClass.Mental,
				new Color32(220, 215, 185, byte.MaxValue)
			},
			{
				ESkillClass.Special,
				new Color32(184, 156, 71, byte.MaxValue)
			},
			{
				ESkillClass.Practical,
				new Color32(175, 220, 169, byte.MaxValue)
			}
		};
		_E001 = new Dictionary<ESkillClass, string>
		{
			{
				ESkillClass.Physical,
				_E914._E000(86611)
			},
			{
				ESkillClass.Combat,
				_E914._E000(86608)
			},
			{
				ESkillClass.Mental,
				_E914._E000(48564)
			},
			{
				ESkillClass.Special,
				_E914._E000(86614)
			},
			{
				ESkillClass.Practical,
				_E914._E000(86612)
			}
		};
	}

	public void _E000(ESkillClass _E000)
	{
		_background.color = SkillClassIcon.m__E000[_E000];
		_symbol.text = _E001[_E000];
	}
}
