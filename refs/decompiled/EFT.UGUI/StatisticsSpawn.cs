using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.Counters;
using UnityEngine;

namespace EFT.UGUI;

public class StatisticsSpawn : UIElement
{
	public enum Type
	{
		Overall,
		Session
	}

	private new Type m__E000;

	[SerializeField]
	private StatGroupView _statGroupViewTemplate;

	[SerializeField]
	private Transform _statsContainer;

	private new _E833<SessionResultStatistics._E7F1, StatGroupView> m__E001;

	[CompilerGenerated]
	private static Action<SessionResultStatistics._E7F1, StatGroupView> m__E002;

	internal void _E000(Profile _E000, Type _E001)
	{
		this.m__E000 = _E001;
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(value: true);
		}
		_E535 obj = null;
		switch (this.m__E000)
		{
		case Type.Overall:
			obj = _E000.Stats.OverallCounters;
			break;
		case Type.Session:
			obj = _E000.Stats.SessionCounters;
			break;
		default:
			Debug.LogError(_E914._E000(82065) + this.m__E000);
			return;
		}
		List<SessionResultStatistics._E7F1> list = new List<SessionResultStatistics._E7F1>();
		EBodyPart eBodyPart = _E003(obj);
		SessionResultStatistics._E7F1 obj2;
		if (_E001 == Type.Overall)
		{
			obj2 = new SessionResultStatistics._E7F1();
			obj2.Caption = _E914._E000(82290)._E000();
			SessionResultStatistics._E7F1 obj3 = obj2;
			this._E001(obj3.StatItems, new Profile._E514._E515
			{
				Caption = _E914._E000(82301)._E000(),
				Type = Profile._E514.StatType.Date,
				Value = ((_E000.Info.RegistrationDate == 0) ? _E914._E000(21704) : _E031._E000(_E000.Info.RegistrationDate).ToString(_E914._E000(82284)))
			});
			this._E001(obj3.StatItems, new Profile._E514._E515
			{
				Caption = _E914._E000(82265)._E000(),
				Type = Profile._E514.StatType.Date,
				Value = ((_E000.Stats.LastSessionDate == 0) ? _E914._E000(21704) : _E031._E000(_E000.Stats.LastSessionDate).ToString(_E914._E000(82284)))
			});
			this._E001(obj3.StatItems, new Profile._E514._E515
			{
				Caption = _E914._E000(82245)._E000(),
				Type = Profile._E514.StatType.SurvivorClass,
				Value = _E005(_E000._E003())._E000()
			});
			this._E001(obj3.StatItems, new Profile._E514._E515
			{
				Caption = _E914._E000(82227)._E000(),
				Type = Profile._E514.StatType.Experience,
				Value = obj._E001(_E534.ExpKill)
			});
			this._E001(obj3.StatItems, new Profile._E514._E515
			{
				Caption = _E914._E000(82235)._E000(),
				Type = Profile._E514.StatType.Experience,
				Value = obj._E001(_E534.ExpLooting)
			});
			this._E001(obj3.StatItems, new Profile._E514._E515
			{
				Caption = _E914._E000(82211)._E000(),
				Type = Profile._E514.StatType.Experience,
				Value = obj._E001(_E534.ExpHeal)
			});
			this._E001(obj3.StatItems, new Profile._E514._E515
			{
				Caption = _E914._E000(82219)._E000(),
				Type = Profile._E514.StatType.Experience,
				Value = obj._E001(_E534.ExpExitStatus)
			});
			this._E001(obj3.StatItems, new Profile._E514._E515
			{
				Caption = _E914._E000(82192)._E000(),
				Type = Profile._E514.StatType.Number,
				Value = obj._E021(CounterTag.LongestWinStreak)
			});
			this._E001(obj3.StatItems, new Profile._E514._E515
			{
				Caption = _E914._E000(82179)._E000(),
				Type = Profile._E514.StatType.Number,
				Value = obj._E021(CounterTag.CurrentWinStreak)
			});
			if (obj3.StatItems.Count > 0)
			{
				list.Add(obj3);
			}
		}
		obj2 = new SessionResultStatistics._E7F1();
		obj2.Caption = _E914._E000(82189)._E000();
		SessionResultStatistics._E7F1 obj4 = obj2;
		this._E001(obj4.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(82415)._E000(),
			Type = Profile._E514.StatType.Litres,
			Value = (obj._E015(_E534.BloodLoss) * _E049<_E136>.Instance.experience.killing.bloodLossToLitre).ToString(_E914._E000(82389))
		});
		this._E001(obj4.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(82392)._E000(),
			Type = Profile._E514.StatType.BodyPart,
			Value = obj._E001(_E534.BodyPartsDestroyed)
		});
		this._E001(obj4.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(82378)._E000(),
			Type = Profile._E514.StatType.BodyPart,
			Value = _E002(eBodyPart)._E000()
		});
		this._E001(obj4.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(82362)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E015(_E534.Heal)
		});
		this._E001(obj4.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(82337)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.Fractures)
		});
		this._E001(obj4.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(82351)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.Contusions)
		});
		this._E001(obj4.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(82324)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.Dehydrations)
		});
		this._E001(obj4.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(82311)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.Exhaustions)
		});
		this._E001(obj4.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83571)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.UsedDrinks)
		});
		this._E001(obj4.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83576)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.UsedFoods)
		});
		this._E001(obj4.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83559)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.Medicines)
		});
		if (obj4.StatItems.Count > 0)
		{
			list.Add(obj4);
		}
		obj2 = new SessionResultStatistics._E7F1();
		obj2.Caption = _E914._E000(83538)._E000();
		SessionResultStatistics._E7F1 obj5 = obj2;
		this._E001(obj5.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83522)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = (float)obj._E001(_E534.Pedometer) / 1000f
		});
		this._E001(obj5.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83535)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.MoneyUsd)
		});
		this._E001(obj5.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83517)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.MoneyEur)
		});
		this._E001(obj5.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83475)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.MoneyRub)
		});
		this._E001(obj5.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83457)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.BodiesLooted)
		});
		this._E001(obj5.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83468)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.Triggers)
		});
		this._E001(obj5.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83711)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.SafeLooted)
		});
		this._E001(obj5.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83689)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.LockableContainers)
		});
		this._E001(obj5.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83670)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.Weapons)
		});
		this._E001(obj5.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83676)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.Ammunitions)
		});
		this._E001(obj5.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83658)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.Mods)
		});
		this._E001(obj5.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83632)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.ThrowWeapons)
		});
		this._E001(obj5.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83645)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.SpecialItems)
		});
		this._E001(obj5.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83627)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.FoodDrinks)
		});
		this._E001(obj5.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83611)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.Keys)
		});
		this._E001(obj5.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83585)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.BartItems)
		});
		this._E001(obj5.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83826)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.MobContainers)
		});
		this._E001(obj5.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83832)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.Equipments)
		});
		if (obj5.StatItems.Count > 0)
		{
			list.Add(obj5);
		}
		obj2 = new SessionResultStatistics._E7F1();
		obj2.Caption = _E914._E000(83814)._E000();
		SessionResultStatistics._E7F1 obj6 = obj2;
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83799)._E000(),
			Type = Profile._E514.StatType.Health,
			Value = obj._E001(_E534.CauseDamage)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83804)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.AmmoUsed)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83787)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.HitCount)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83762)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E021(_E534.Killed)
		});
		long num = obj._E001(_E534.AmmoUsed);
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83768)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = ((num <= 0) ? _E914._E000(26719) : string.Format(_E914._E000(83748), (float)obj._E001(_E534.AmmoReached) / (float)num))
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83731)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledLevel0010)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83738)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledLevel1030)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83712)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledLevel3050)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83726)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledLevel5070)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83956)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledLevel7099)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83938)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledLevel100)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83945)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledBear)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83927)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledUsec)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83933)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledSavage)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83913)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.HeadShots)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83895)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.LongShots)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83901)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.LongestShot)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83880)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.LongestKillStreak)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83861)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledWithKnife)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83842)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledWithPistol)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83854)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledWithSmg)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83061)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledWithShotgun)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83040)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledWithAssaultRifle)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83027)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledWithAssaultCarbine)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83038)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledWithGrenadeLauncher)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83014)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledWithMachineGun)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(83022)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledWithMarksmanRifle)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(82997)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledWithSniperRifle)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(82977)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledWithSpecialWeapon)
		});
		this._E001(obj6.StatItems, new Profile._E514._E515
		{
			Caption = _E914._E000(82991)._E000(),
			Type = Profile._E514.StatType.Number,
			Value = obj._E001(_E534.KilledWithThrowWeapon)
		});
		if (obj6.StatItems.Count > 0)
		{
			list.Add(obj6);
		}
		if (this.m__E001 != null)
		{
			this.m__E001.Dispose();
		}
		this.m__E001 = UI._E006(list, _statGroupViewTemplate, _statsContainer, delegate(SessionResultStatistics._E7F1 obj7, StatGroupView statGroupView)
		{
			statGroupView._E000(obj7);
		});
	}

	private void _E001(List<Profile._E514._E515> _E000, Profile._E514._E515 _E001)
	{
		if (this.m__E000 == Type.Overall || _E001.Value.ToString() != _E914._E000(26719))
		{
			_E000.Add(_E001);
		}
	}

	private string _E002(EBodyPart _E000)
	{
		return _E000 switch
		{
			EBodyPart.Head => _E914._E000(57413), 
			EBodyPart.Chest => _E914._E000(82970), 
			EBodyPart.Stomach => _E914._E000(82972), 
			EBodyPart.LeftArm => _E914._E000(82948), 
			EBodyPart.RightArm => _E914._E000(83186), 
			EBodyPart.LeftLeg => _E914._E000(83199), 
			EBodyPart.RightLeg => _E914._E000(83174), 
			_ => _E914._E000(83199), 
		};
	}

	public EBodyPart _E003(_E535 _E000)
	{
		if (_E000 == null)
		{
			return EBodyPart.Common;
		}
		List<EBodyPart> list = Enum.GetValues(typeof(EBodyPart)).Cast<EBodyPart>().ToList();
		List<_E535._E536> list2 = _E000._E01F(CounterTag.BodyPartDamage);
		float num = float.MaxValue;
		_E535._E536 obj = null;
		foreach (_E535._E536 item in list2)
		{
			list.Remove(_E004(item));
			float num2 = _E000._E015(item);
			if (num2 < num)
			{
				num = num2;
				obj = item;
			}
		}
		if (obj != null && list.Count == 0)
		{
			return _E004(obj);
		}
		if (list.Count > 0)
		{
			return list.FirstOrDefault();
		}
		return EBodyPart.Common;
	}

	private EBodyPart _E004(_E535._E536 _E000)
	{
		HashSet<string> hashSet = new HashSet<string>(_E000.Set);
		hashSet.Remove(CounterTag.BodyPartDamage.ToString());
		string text = hashSet.FirstOrDefault();
		if (text != null)
		{
			return (EBodyPart)(byte)Enum.Parse(typeof(EBodyPart), text);
		}
		Debug.LogError(_E914._E000(83180));
		return EBodyPart.Common;
	}

	private string _E005(Profile._E514.SurvivorClass _E000)
	{
		return _E000.ToString();
	}

	[CompilerGenerated]
	private static void _E006(SessionResultStatistics._E7F1 _E000, StatGroupView _E001)
	{
		_E001._E000(_E000);
	}
}
