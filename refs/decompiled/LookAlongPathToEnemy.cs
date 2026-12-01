using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "Parent for fight nodes", icon = "Looking")]
public class LookAlongPathToEnemy : ActionNode
{
	private BotOwner _E000;

	private NavMeshPath _E001 = new NavMeshPath();

	public override void Awake()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override void Start()
	{
		_E0FF obj = _E000.Memory._E002(_E000.GetPlayer.Position);
		if (obj != null)
		{
			NavMesh.CalculatePath(_E000.GetPlayer.Position, obj.EnemyLastPosition, -1, _E001);
		}
	}

	public override Status Update()
	{
		if (_E001.status != NavMeshPathStatus.PathComplete)
		{
			return Status.Success;
		}
		Vector3[] corners = _E001.corners;
		if (corners.Length > 1)
		{
			_E000._E01C(_E001.corners[1], 0.5f);
		}
		return Status.Success;
	}

	public override void ResetStatus()
	{
		_E001.ClearCorners();
		base.ResetStatus();
	}
}
