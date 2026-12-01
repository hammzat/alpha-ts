using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.Networking;

public class ReplayPlayer : Player
{
	[CompilerGenerated]
	private sealed class _E754
	{
		internal ReplayPlayer _E000;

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

	[CompilerGenerated]
	private new static Action m__E000;

	public override EPointOfView PointOfView
	{
		get
		{
			return base.PointOfView;
		}
		set
		{
			if (value != base.PointOfView)
			{
				base.PointOfView = value;
				PlayerCameraController component = GetComponent<PlayerCameraController>();
				if (component != null)
				{
					component._E005();
				}
				if ((bool)FpHandsMesh)
				{
					FpHandsMesh.enabled = value == EPointOfView.FirstPerson;
				}
			}
		}
	}

	public new static ReplayPlayer _E000(int _E000, Vector3 _E001, Quaternion _E002, string _E003, string _E004, EPointOfView _E005, Profile _E006)
	{
		ReplayPlayer replayPlayer = Player.Create<ReplayPlayer>(_E12F.PLAYER_BUNDLE_NAME, _E001, null, _E004);
		_E539 statisticsManager = new _E539(replayPlayer);
		replayPlayer.Init(_E000, _E002, _E003, _E005, _E006, () => new PlayerInventoryController(replayPlayer, _E006), () => _E493._E000(replayPlayer, _E006.Health), statisticsManager, null);
		replayPlayer._handsController = EmptyHandsController._E000<EmptyHandsController>(replayPlayer);
		replayPlayer._handsController._E12C(1f, delegate
		{
		});
		return replayPlayer;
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
