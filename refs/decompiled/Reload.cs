using System.Runtime.CompilerServices;
using BehaviourMachine;
using EFT;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "Parent for fight nodes", icon = "Reload")]
public class Reload : ActionNode
{
	private BotOwner m__E000;

	private Status _E001;

	private bool _E002;

	public override void Awake()
	{
		this.m__E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		_E001 = Status.Running;
	}

	public override Status Update()
	{
		if (_E002 || this.m__E000.ShootController == null)
		{
			return Status.Running;
		}
		this.m__E000.BotDebugState.CurrentAction = _E914._E000(25833);
		if (this.m__E000._E00E(out var obj))
		{
			_E002 = true;
			this.m__E000._E010(delegate
			{
				_E002 = false;
				_E001 = Status.Success;
			});
			if (_E001 == Status.Success)
			{
				_E001 = Status.Ready;
				return Status.Success;
			}
			return _E001;
		}
		if (obj == null)
		{
			return _E001 = Status.Failure;
		}
		return _E001 = Status.Running;
	}

	[CompilerGenerated]
	private void _E000(string _E000)
	{
		_E002 = false;
		_E001 = Status.Success;
	}
}
