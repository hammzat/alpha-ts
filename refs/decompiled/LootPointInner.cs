using System;
using JsonType;
using UnityEngine;

[Serializable]
public class LootPointInner
{
	[HideInInspector]
	public string Id;

	public bool Enabled;

	public bool IsStatic;

	public bool IsContainer;

	public ELootRarity Rarity;

	[HideInInspector]
	public string[] FilterInclusive;

	[HideInInspector]
	public string[] FilterExclusive;

	[HideInInspector]
	public _E432 Position;

	[HideInInspector]
	public _E432 Rotation;
}
