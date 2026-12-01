using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BuffIcon : BuffThumb, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField]
	private Image _icon;

	[SerializeField]
	private SimpleTooltip _tooltip;

	[SerializeField]
	private Image _background;

	[SerializeField]
	private Sprite _normalBackgroundSprite;

	[SerializeField]
	private Sprite _eliteBackgroundSprite;

	private new static readonly Dictionary<EBuffId, string> m__E000;

	static BuffIcon()
	{
		BuffIcon.m__E000 = new Dictionary<EBuffId, string>
		{
			{
				EBuffId.EnduranceBuffEnduranceInc,
				_E914._E000(88902)
			},
			{
				EBuffId.EnduranceBuffJumpCostRed,
				_E914._E000(88877)
			},
			{
				EBuffId.EnduranceBuffBreathTimeInc,
				_E914._E000(88840)
			},
			{
				EBuffId.EnduranceBuffRestorationTimeRed,
				_E914._E000(88902)
			},
			{
				EBuffId.EnduranceBreathElite,
				_E914._E000(88902)
			},
			{
				EBuffId.StrengthBuffLiftWeightInc,
				_E914._E000(89065)
			},
			{
				EBuffId.StrengthBuffSprintSpeedInc,
				_E914._E000(89035)
			},
			{
				EBuffId.StrengthBuffJumpHeightInc,
				_E914._E000(88877)
			},
			{
				EBuffId.StrengthBuffThrowDistanceInc,
				_E914._E000(88997)
			},
			{
				EBuffId.StrengthBuffMeleePowerInc,
				_E914._E000(88966)
			},
			{
				EBuffId.StrengthBuffElite,
				_E914._E000(88161)
			},
			{
				EBuffId.StrengthBuffMeleeCrits,
				_E914._E000(88139)
			},
			{
				EBuffId.VitalityBuffBleedChanceRed,
				_E914._E000(88102)
			},
			{
				EBuffId.VitalityBuffSurviobilityInc,
				_E914._E000(88065)
			},
			{
				EBuffId.VitalityBuffRegeneration,
				_E914._E000(88316)
			},
			{
				EBuffId.VitalityBuffBleedStop,
				_E914._E000(88102)
			},
			{
				EBuffId.HealthBreakChanceRed,
				_E914._E000(88266)
			},
			{
				EBuffId.HealthOfflineRegenerationInc,
				_E914._E000(88316)
			},
			{
				EBuffId.HealthEnergy,
				_E914._E000(88231)
			},
			{
				EBuffId.HealthHydration,
				_E914._E000(88195)
			},
			{
				EBuffId.HealthEliteAbsorbDamage,
				_E914._E000(88440)
			},
			{
				EBuffId.HealthElitePosion,
				_E914._E000(88440)
			},
			{
				EBuffId.StressPainChance,
				_E914._E000(88405)
			},
			{
				EBuffId.StressTremor,
				_E914._E000(88381)
			},
			{
				EBuffId.StressBerserk,
				_E914._E000(88324)
			},
			{
				EBuffId.MetabolismRatioPlus,
				_E914._E000(88529)
			},
			{
				EBuffId.MetabolismEnergyExpenses,
				_E914._E000(88499)
			},
			{
				EBuffId.MetabolismPhysicsForget,
				_E914._E000(88479)
			},
			{
				EBuffId.MetabolismEliteBuffNoDyhydration,
				_E914._E000(88479)
			},
			{
				EBuffId.MetabolismEliteNoForget,
				_E914._E000(88479)
			},
			{
				EBuffId.PerceptionHearing,
				_E914._E000(89720)
			},
			{
				EBuffId.PerceptionFov,
				_E914._E000(89684)
			},
			{
				EBuffId.PerceptionLootDot,
				_E914._E000(89658)
			},
			{
				EBuffId.PerceptionmEliteNoIdea,
				_E914._E000(89684)
			},
			{
				EBuffId.IntellectLearningSpeed,
				_E914._E000(89627)
			},
			{
				EBuffId.IntellectWeaponMaintance,
				_E914._E000(89845)
			},
			{
				EBuffId.IntellectEliteNaturalLearner,
				_E914._E000(89627)
			},
			{
				EBuffId.IntellectEliteAmmoCounter,
				_E914._E000(89813)
			},
			{
				EBuffId.IntellectEliteContainerScope,
				_E914._E000(89778)
			},
			{
				EBuffId.AttentionLootSpeed,
				_E914._E000(89774)
			},
			{
				EBuffId.AttentionRareLoot,
				_E914._E000(89774)
			},
			{
				EBuffId.AttentionEliteLuckySearch,
				_E914._E000(89757)
			},
			{
				EBuffId.AttentionEliteExtraLootExp,
				_E914._E000(89974)
			},
			{
				EBuffId.CharismaBuff1,
				_E914._E000(89964)
			},
			{
				EBuffId.CharismaBuff2,
				_E914._E000(89964)
			},
			{
				EBuffId.CharismaEliteBuff1,
				_E914._E000(89929)
			},
			{
				EBuffId.CharismaEliteBuff2,
				_E914._E000(89896)
			},
			{
				EBuffId.MemoryMentalForget1,
				_E914._E000(90099)
			},
			{
				EBuffId.MemoryMentalForget2,
				_E914._E000(90099)
			},
			{
				EBuffId.MemoryEliteMentalNoDegradation,
				_E914._E000(90089)
			},
			{
				EBuffId.WeaponAccBuff,
				_E914._E000(90048)
			},
			{
				EBuffId.WeaponRecoilBuff,
				_E914._E000(90043)
			},
			{
				EBuffId.WeaponReloadBuff,
				_E914._E000(90024)
			},
			{
				EBuffId.DrawMasterSpeed,
				_E914._E000(90013)
			},
			{
				EBuffId.DrawMasterElite,
				_E914._E000(89191)
			},
			{
				EBuffId.AimMasterElite,
				_E914._E000(89158)
			},
			{
				EBuffId.AimMasterWiggle,
				_E914._E000(89126)
			},
			{
				EBuffId.AimMasterSpeed,
				_E914._E000(89126)
			},
			{
				EBuffId.RecoilControlImprove,
				_E914._E000(89093)
			},
			{
				EBuffId.RecoilControlElite,
				_E914._E000(89093)
			},
			{
				EBuffId.CovertMovementSoundVolume,
				_E914._E000(89317)
			},
			{
				EBuffId.CovertMovementSoundRadius,
				_E914._E000(89289)
			},
			{
				EBuffId.ProneMovementSpeed,
				_E914._E000(89261)
			},
			{
				EBuffId.ProneMovementVolume,
				_E914._E000(89458)
			},
			{
				EBuffId.ProneMovementElite,
				_E914._E000(89431)
			}
		};
	}

	private static Sprite _E000(_E51A._E51E _E000)
	{
		if (_E000.Id == EBuffId.None)
		{
			return null;
		}
		string value;
		return (!BuffIcon.m__E000.TryGetValue(_E000.Id, out value)) ? null : Resources.Load<Sprite>(_E914._E000(89403) + value);
	}

	public static string _E001(_E51A._E51E _E000)
	{
		string text = _E000.Id.ToString()._E000().Replace(_E914._E000(10953), _E914._E000(89385))
			.Replace(_E914._E000(10959), _E914._E000(45905));
		return text.Contains(_E914._E000(89369)) ? string.Format(text, _E000._E213()) : text;
	}

	public void _E002(_E51A._E51E _E000, _E527 _E001)
	{
		_buff = _E000;
		_skill = _E001;
		_icon.sprite = BuffIcon._E000(_E000);
		_E003();
	}

	public void _E003()
	{
		bool isEliteLevel = _skill.IsEliteLevel;
		bool flag = _buff.BuffType != _E51A.EBuffType.Simple && isEliteLevel;
		_background.sprite = ((!flag) ? _normalBackgroundSprite : _eliteBackgroundSprite);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		bool flag = _buff.BuffType != _E51A.EBuffType.Simple && _skill.IsEliteLevel;
		_tooltip._E000(((!flag) ? string.Empty : _E914._E000(89374)) + _E001(_buff), eventData.position, 0f);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_tooltip.Close();
	}
}
