using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Decision-making node/", description = "Decision-making parent", icon = "EnemyWeapon")]
public class EnemyWeaponType : CompositeNode
{
	private _E0D7 _E000;

	public override void Start()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>().Memory;
	}

	public override Status Update()
	{
		if (_E000.GoalEnemy != null)
		{
			_E44B person = _E000.GoalEnemy.Person;
			if (person.Weapon != null)
			{
				if (person.Weapon is _E2EF || person.Weapon is _E2F1 || person.Weapon is _E303 || person.Weapon is _E305 || person.Weapon is _E317 || person.Weapon is _E319)
				{
					children[0].OnTick();
				}
				else if (person.Weapon is _E30D)
				{
					children[1].OnTick();
				}
				else if (person.Weapon is _E311)
				{
					children[2].OnTick();
				}
			}
		}
		return Status.Success;
	}
}
