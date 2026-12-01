using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Decision-making node/", description = "Decision-making parent", icon = "DistanceToEnemy")]
public class DistanceToEnemy : CompositeNode
{
	private BotOwner _E000;

	public override void Start()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override Status Update()
	{
		_E0FF goalEnemy = _E000.Memory.GoalEnemy;
		if (goalEnemy == null)
		{
			return Status.Error;
		}
		float magnitude = (goalEnemy.EnemyLastPosition - _E000.GetPlayer.Position).magnitude;
		if (magnitude >= 80f)
		{
			children[2].OnTick();
		}
		if (magnitude >= 40f && magnitude < 80f)
		{
			children[1].OnTick();
		}
		if (magnitude >= 0f && magnitude < 40f)
		{
			children[0].OnTick();
		}
		return Status.Success;
	}
}
