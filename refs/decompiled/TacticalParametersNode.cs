using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Condition node/", icon = "Tactical")]
public class TacticalParametersNode : ActionNode
{
	public float DiversionPointSearchRadius;

	public bool Sprint;

	public bool ShootOnChangePositions;

	public bool CoveringOnlyForReload;

	public bool TryThrowGrenade;

	public bool ShootCoverShootDispos;

	public bool MaxAccuracyShoot;

	public bool OnlyScoutLean;

	public bool GoToTheEnemy;

	public bool PauseWhenDisposition;

	private BotOwner _E000;

	private _E0DB _E001;

	public override void Awake()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		_E001 = _E000.TacticalParameters;
	}

	public override Status Update()
	{
		_E001.DiversionPointSearchRadius = DiversionPointSearchRadius;
		_E001.Sprint = Sprint;
		_E001.ShootOnChangePositions = ShootOnChangePositions;
		_E001.CoveringOnlyForReload = CoveringOnlyForReload;
		_E001.TryThrowGrenade = TryThrowGrenade;
		_E001.ShootCoverShootDispos = ShootCoverShootDispos;
		_E001.MaxAccuracyShoot = MaxAccuracyShoot;
		_E001.OnlyScoutLean = OnlyScoutLean;
		_E001.GoToTheEnemy = GoToTheEnemy;
		_E001.PauseWhenDisposition = PauseWhenDisposition;
		return Status.Success;
	}
}
