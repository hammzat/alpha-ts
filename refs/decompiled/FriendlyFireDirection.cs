using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "Parent for patrol node", icon = "FriendlyFire")]
public class FriendlyFireDirection : ActionNode
{
	public float DangerDistance;

	private BotOwner _E000;

	public override void Awake()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override Status Update()
	{
		for (int i = 0; i < _E000.BotsGroup.AllyCount; i++)
		{
			if (_E000.BotsGroup._E002(i).HealthController.IsAlive && _E000.Memory.GoalEnemy != null)
			{
				Vector3 position = _E000.GetPlayer.WeaponRoot.position;
				Vector3 enemyWeaponRootLastPos = _E000.Memory.GoalEnemy.EnemyWeaponRootLastPos;
				Vector3 lhs = enemyWeaponRootLastPos - position;
				Vector3 rhs = _E000.BotsGroup._E002(i).Transform.position - position;
				if (Physics.Linecast(position, enemyWeaponRootLastPos, out var _, _E5B4.HighPolyWithTerrainMask))
				{
					return Status.Failure;
				}
				if (Vector3.Dot(lhs, rhs) < 0f)
				{
					return Status.Failure;
				}
				float magnitude = Vector3.Cross(lhs, rhs).magnitude;
				float num = magnitude / lhs.magnitude;
				float num2 = Mathf.Clamp(rhs.magnitude / 20f, 1f, 5f);
				if (num < DangerDistance * num2)
				{
					return Status.Success;
				}
			}
		}
		return Status.Failure;
	}
}
