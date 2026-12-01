namespace EFT.InventoryLogic;

public class WeaponTemplate : _E283
{
	public Weapon.EReloadMode ReloadMode;

	public string weapClass;

	public string weapUseType;

	public Weapon.EFireMode[] weapFireType;

	public string ammoCaliber;

	public object[] weapAmmoTypes;

	public float Durability;

	public float MaxDurability;

	public float RepairComplexity;

	public float OperatingResource;

	public float RecoilForceUp;

	public float RecoilForceBack;

	public float Convergence;

	public int RecoilAngle;

	public int RecolDispersion;

	public float Ergonomics;

	public float Velocity;

	public int durabSpawnMin;

	public int durabSpawnMax;

	public int bFirerate;

	public int bEffDist;

	public int bHearDist;

	public bool isBoltCatch;

	public string defMagType;

	public float CameraRecoil;

	public float AimPlane;

	public Slot[] Chambers;

	public float CenterOfImpact;

	public int DeviationMax;

	public int DeviationCurve;
}
