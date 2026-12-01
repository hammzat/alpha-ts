using System;

[Flags]
public enum EModSubclass
{
	None = 0,
	Bipod = 1,
	IronSight = 2,
	Launcher = 4,
	LightLaser = 8,
	Mount = 0x10,
	MuzzleMod = 0x20,
	Railcovers = 0x40,
	SightMod = 0x80,
	TacticalCombo = 0x100
}
