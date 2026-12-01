using BehaviourMachine;
using UnityEngine;

[NodeInfo(category = "Custom EFT nodes/Action node/", description = "Parent for patrol node", icon = "UnityEditor.AnimationWindow")]
public class EFTCooldown : CompositeNode
{
	public Vector2 CooldownTime;

	private float _E000;

	public override void Awake()
	{
		_E000 = Random.Range(CooldownTime.x, CooldownTime.y);
	}

	public override void Start()
	{
		_E000 = Random.Range(CooldownTime.x, CooldownTime.y);
	}

	public override Status Update()
	{
		if (_E000 < 0f)
		{
			children[0].OnTick();
		}
		else
		{
			_E000 -= Time.deltaTime;
		}
		return Status.Running;
	}

	public override void Reset()
	{
		_E000 = Random.Range(CooldownTime.x, CooldownTime.y);
	}
}
