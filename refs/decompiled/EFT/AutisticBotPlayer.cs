using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Networking;

namespace EFT;

public sealed class AutisticBotPlayer : Player
{
	[CompilerGenerated]
	private sealed class _E445
	{
		internal AutisticBotPlayer _E000;

		internal Profile _E001;

		internal PlayerInventoryController _E000()
		{
			return new PlayerInventoryController(this._E000, this._E001);
		}

		internal _E494 _E001()
		{
			return _E493._E000(this._E000, this._E001.Health);
		}
	}

	public Action OnAnimatorMoveAction;

	[CompilerGenerated]
	private new static Action m__E000;

	public new static AutisticBotPlayer _E000(int _E000, Vector3 _E001, Quaternion _E002, string _E003, string _E004, EPointOfView _E005, Profile _E006, Func<CharacterController, _E4EB> _E007)
	{
		AutisticBotPlayer autisticBotPlayer = Player.Create<AutisticBotPlayer>(_E12F.PLAYER_BUNDLE_NAME, _E001, _E007, _E004);
		_E539 statisticsManager = new _E539(autisticBotPlayer);
		autisticBotPlayer.Init(_E000, _E002, _E003, _E005, _E006, () => new PlayerInventoryController(autisticBotPlayer, _E006), () => _E493._E000(autisticBotPlayer, _E006.Health), statisticsManager, null);
		autisticBotPlayer._handsController = EmptyHandsController._E000<EmptyHandsController>(autisticBotPlayer);
		autisticBotPlayer._handsController._E12C(1f, delegate
		{
		});
		return autisticBotPlayer;
	}

	[CompilerGenerated]
	private new static void _E001()
	{
	}

	private new void _E002()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool flag = base.OnSerialize(writer, forceAll);
		bool flag2 = default(bool);
		return flag2 | flag;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
		base.OnDeserialize(reader, initialState);
	}
}
