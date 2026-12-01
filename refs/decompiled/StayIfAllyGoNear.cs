using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "", icon = "StayIfAllyGo")]
public class StayIfAllyGoNear : ActionNode
{
	public const float MIN_DIST_ALLY_SQR = 0.1f;

	private BotOwner m__E000;

	private Transform _E001;

	private bool _E002;

	public override void Awake()
	{
		this.m__E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		_E001 = this.m__E000.Transform;
	}

	public override void Start()
	{
	}

	public override Status Update()
	{
		_E000();
		return Status.Success;
	}

	private void _E000()
	{
		_E103 botsGroup = this.m__E000.BotsGroup;
		Vector3 position = _E001.position;
		for (int i = 0; i < botsGroup.MembersCount; i++)
		{
			BotOwner botOwner = botsGroup._E001(i);
			if (!(botOwner == this.m__E000))
			{
				Vector3 position2 = botOwner.Transform.position;
				float sqrMagnitude = (position - position2).sqrMagnitude;
				if (sqrMagnitude < 0.1f && botOwner.MovePriority >= this.m__E000.MovePriority)
				{
					_E002 = true;
					this.m__E000._E019();
					break;
				}
				if (_E002)
				{
					this.m__E000._E017();
				}
			}
		}
	}
}
