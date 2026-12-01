using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

public class TagBank : ScriptableObject
{
	public EPhraseTrigger Trigger;

	public SpreadGroup[] SpreadGroups = new SpreadGroup[0];

	public TaggedClip[] Clips;

	public Chain ChainEvent;

	public static int[] Sizes = new int[6] { 3, 2, 3, 2, 4, 4 };

	public int Importance;

	public float Blocker;

	public bool IgnoreTags;

	[CompilerGenerated]
	private static Func<SpreadGroup, IEnumerable<TaggedClip>> m__E000;

	public TaggedClip _E000(ETagStatus _E000 = ETagStatus.Unaware | ETagStatus.Aware | ETagStatus.Combat, ETagStatus _E001 = ETagStatus.Solo | ETagStatus.Coop, ETagStatus _E002 = ETagStatus.TargetSolo | ETagStatus.TargetMultiple, ETagStatus _E003 = ETagStatus.Healthy | ETagStatus.Injured | ETagStatus.BadlyInjured | ETagStatus.Dying, ETagStatus _E004 = ETagStatus.TargetHealthy | ETagStatus.TargetHurt | ETagStatus.TargetDying, ETagStatus _E005 = ETagStatus.Bear | ETagStatus.Usec | ETagStatus.Scav)
	{
		return this._E001((int)(_E000 | _E001 | _E002 | _E003 | _E004 | _E005));
	}

	public TaggedClip _E001(int _E000)
	{
		List<TaggedClip> list = new List<TaggedClip>();
		List<TaggedClip> list2 = new List<TaggedClip>();
		for (int i = 0; i < Clips.Length; i++)
		{
			TaggedClip taggedClip = Clips[i];
			if (IgnoreTags || _E002(taggedClip.Mask, _E000))
			{
				if (taggedClip.Exclude)
				{
					list2.Add(taggedClip);
				}
				else
				{
					list.Add(taggedClip);
				}
			}
		}
		if (list.Count == 1)
		{
			for (int j = 0; j < list2.Count; j++)
			{
				TaggedClip taggedClip2 = list2[j];
				taggedClip2.Exclude = false;
			}
		}
		else if (list.Count == 0)
		{
			for (int k = 0; k < list2.Count; k++)
			{
				TaggedClip taggedClip3 = list2[k];
				taggedClip3.Exclude = false;
			}
			list = list2;
		}
		if (list.Count == 0)
		{
			return null;
		}
		int index = UnityEngine.Random.Range(0, list.Count);
		TaggedClip taggedClip4 = list[index];
		taggedClip4.Exclude = true;
		return taggedClip4;
	}

	public void OnValidate()
	{
		Clips = SpreadGroups.SelectMany((SpreadGroup _E000) => _E000.Clips).ToArray();
	}

	public bool _E002(int _E000, int _E001)
	{
		int num = 0;
		for (int i = 0; i < Sizes.Length; i++)
		{
			int num2 = Sizes[i];
			if (i > 0)
			{
				num += Sizes[i - 1];
			}
			int num3 = _E003(_E000, num, num2);
			int num4 = _E003(_E001, num, num2);
			if (num3 != 0 && num4 != 0 && (num3 & num4) == 0)
			{
				return false;
			}
		}
		return true;
	}

	public static int _E003(int _E000, int _E001, int _E002)
	{
		return ((1 << _E002) - 1 << _E001) & _E000;
	}

	[CompilerGenerated]
	private static IEnumerable<TaggedClip> _E004(SpreadGroup _E000)
	{
		return _E000.Clips;
	}
}
