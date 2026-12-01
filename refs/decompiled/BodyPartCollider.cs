using EFT;
using EFT.Ballistics;

public class BodyPartCollider : BallisticCollider
{
	public _E495 Health;

	public EBodyPart BodyPartType;

	public override void Awake()
	{
		base.TypeOfMaterial = MaterialType.Body;
		base.Awake();
	}

	public override void _E085(_E4DC _E000)
	{
		Health._E122(_E000, BodyPartType);
	}

	public new void _E000(_E4DC _E000)
	{
		Health._E123(_E000, BodyPartType);
	}
}
