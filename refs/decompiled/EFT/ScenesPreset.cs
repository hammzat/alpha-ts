using System;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT;

public class ScenesPreset : ScriptableObject
{
	public string ActiveSceneName;

	public ResourceKey[] ScenesResourceKeys;

	public ScenesPreset[] ChildPresets;

	[CompilerGenerated]
	private static Func<ScenesPreset, int> m__E000;

	public int _E000()
	{
		return ScenesResourceKeys.Length + ChildPresets.Sum((ScenesPreset _E000) => _E000._E000());
	}

	[CompilerGenerated]
	private static int _E001(ScenesPreset _E000)
	{
		return _E000._E000();
	}
}
