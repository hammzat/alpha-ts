using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Behaviour node/", description = "Parent for fight nodes", icon = "FightState")]
public class FightState : CompositeNode
{
	private int _E000;

	private BotOwner _E001;

	public override void Start()
	{
		_E001 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override Status Update()
	{
		if (_E001.Memory.EnemyInfos.Count == 0 && _E001.Memory.GoalTarget == null)
		{
			return Status.Failure;
		}
		if (_E000 >= children.Length)
		{
			_E000 = 0;
		}
		while (_E000 < children.Length)
		{
			children[_E000].OnTick();
			Status status = children[_E000].status;
			if (status == Status.Running)
			{
				break;
			}
			_E000++;
		}
		return Status.Running;
	}
}
