using System;
using JsonType;

namespace EFT.InventoryLogic;

[Serializable]
public class AmmoTemplate : _E2DE
{
	public string ammoType;

	public int Damage;

	public int ammoAccr;

	public int ammoRec;

	public int ammoDist;

	public int buckshotBullets;

	public int PenetrationPower = 40;

	public int ammoHear;

	public string ammoSfx;

	public float MisfireChance;

	public int MinFragmentsCount = 2;

	public int MaxFragmentsCount = 3;

	public int ammoShiftChance;

	public string casingName;

	public float casingEjectPower;

	public float casingMass;

	public string casingSounds;

	public int ProjectileCount = 1;

	public float InitialSpeed = 700f;

	public float PenetrationChance = 0.2f;

	public float RicochetChance = 0.1f;

	public float FragmentationChance = 0.03f;

	public float BallisticCoeficient = 1f;

	public float Deterioration = 1f;

	public float SpeedRetardation;

	public bool Tracer;

	public TaxonomyColor TracerColor;

	public float TracerDistance;
}
