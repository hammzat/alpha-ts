using BehaviourMachine;

[NodeInfo(category = "Custom EFT nodes/Behaviour node/", description = "Parent for patrol node", icon = "Patrol")]
public class Patrol : BruteForce
{
	public override Status Update()
	{
		base.Update();
		return base.status;
	}
}
