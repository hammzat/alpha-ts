using System.Linq;
using BehaviourMachine;
using EFT;
using EFT.InventoryLogic;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "", icon = "LightSwitch")]
public class SwitchLight : ActionNode
{
	public bool Enable;

	private BotOwner _E000;

	private _E28B[] _E001;

	private bool _E002;

	public override void Awake()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
	}

	public override void Start()
	{
		Mod[] getMods = _E000.Weapon.GetMods;
		_E001 = getMods.OfType<_E28B>().ToArray();
		_E28B[] array = _E001;
		foreach (_E28B obj in array)
		{
			_E002 = obj.IsActive;
		}
		if ((Enable && !_E002) || (!Enable && _E002))
		{
			_E000._E01F(_E002 = Enable);
		}
	}

	public override Status Update()
	{
		return Status.Success;
	}
}
