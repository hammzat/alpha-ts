using BehaviourMachine;
using EFT;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "", icon = "CheckPlace")]
public class TakeInPlaceForChecking : ActionNode
{
	private BotOwner _E000;

	private Transform _E001;

	private Vector3 _E002 = Vector3.up;

	private bool _E003;

	public override void Awake()
	{
		_E000 = base.owner.root.transform.parent.GetComponent<BotOwner>();
		_E001 = _E000.WeaponRoot;
	}

	public override void Start()
	{
		_E003 = false;
	}

	public override Status Update()
	{
		_E112 currentPlaceForCheck = _E000.Memory.CurrentPlaceForCheck;
		if (currentPlaceForCheck == null)
		{
			return Status.Success;
		}
		Vector3 position = currentPlaceForCheck.Position;
		Vector3 vector = position + _E002 - _E001.position;
		if (!Physics.Raycast(_E001.position, vector, vector.magnitude, _E5B4.HighPolyWithTerrainMask))
		{
			if (Vector3.Dot(-_E001.up, vector) > 0.8f)
			{
				_E000.BotsGroup.PlacesForCheck.Remove(currentPlaceForCheck);
				_E003 = false;
				return Status.Success;
			}
			_E000._E01C(position + _E002, 0.1f);
			return Status.Running;
		}
		if (!_E003)
		{
			_E000._E01A(position);
			_E003 = true;
		}
		return Status.Running;
	}
}
