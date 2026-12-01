using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Networking;

namespace EFT.Development;

internal class DevelopClientSession : AbstractDevelopSession
{
	private new _E6F1 m__E000;

	private bool m__E001;

	private new NetworkInstanceId m__E002;

	private new GameObject m__E003;

	[CompilerGenerated]
	private new NetworkClient m__E004;

	[CompilerGenerated]
	private new GameStatus m__E005;

	[CompilerGenerated]
	private new float m__E006;

	[CompilerGenerated]
	private new ExitStatus? m__E007;

	[CompilerGenerated]
	private new bool m__E008;

	internal new NetworkClient _E000
	{
		[CompilerGenerated]
		get
		{
			return this.m__E004;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E004 = value;
		}
	}

	public GameStatus GameStatus
	{
		[CompilerGenerated]
		get
		{
			return this.m__E005;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E005 = value;
		}
	}

	public float StopTime
	{
		[CompilerGenerated]
		get
		{
			return this.m__E006;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E006 = value;
		}
	}

	public ExitStatus? ExitStatus
	{
		[CompilerGenerated]
		get
		{
			return this.m__E007;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E007 = value;
		}
	}

	public bool CanRespawn
	{
		[CompilerGenerated]
		get
		{
			return this.m__E008;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E008 = value;
		}
	}

	internal new static DevelopClientSession _E000(Transform _E000, NetworkClient _E001, _E6F1 _E002, string _E003, bool _E004)
	{
		string text = string.Format(_E914._E000(41548), _E003);
		DevelopClientSession developClientSession = AbstractDevelopSession._E000<DevelopClientSession>(_E000, text, _E003);
		developClientSession._E000 = _E001;
		developClientSession.m__E000 = _E002;
		developClientSession.m__E001 = _E004;
		return developClientSession;
	}

	public void _E001(NetworkConnection _E000)
	{
		base.Connection = _E000;
		_E003();
	}

	public void _E002(NetworkConnection _E000)
	{
		base.Connection = null;
		if (!ExitStatus.HasValue)
		{
			GameStatus = GameStatus.Stopped;
			this.m__E000._E2A1();
		}
	}

	private void _E003()
	{
		this._E000.RegisterHandler(147, _E004);
		_E11B obj = new _E11B();
		obj._E000 = base.ProfileId;
		obj._E001 = this.m__E001;
		_E11B msg = obj;
		base.Connection.Send(147, msg);
	}

	private void _E004(NetworkMessage _E000)
	{
		this._E000.UnregisterHandler(147);
		_E11C obj = _E000.ReadMessage<_E11C>();
		this.m__E002 = obj._E000;
		CanRespawn = obj._E004;
		byte b = obj._E001;
		string[] array = obj._E003;
		string text = obj._E002;
		this.m__E000._E298(b, array, text, _E005);
	}

	private new void _E005()
	{
		ClientScene.RegisterSpawnHandler(AbstractSession._E000, _E006, _E007);
		ClientScene.RegisterSpawnHandler(World._E000, _E008, _E009);
		ClientScene.RegisterSpawnHandler(Player.NetworkTypeId, _E00A, _E00D);
		ClientScene.Ready(base.Connection);
	}

	public override void OnStartAuthority()
	{
		Debug.Log(_E914._E000(41511));
		GameStatus = GameStatus.Started;
		if (this.m__E001 || this.m__E003 != null)
		{
			_E006();
		}
		else
		{
			((AbstractDevelopSession)this)._E005();
		}
	}

	private GameObject _E006(Vector3 _E000, NetworkHash128 _E001)
	{
		Debug.Log(_E914._E000(41492));
		return base.gameObject;
	}

	private void _E007(GameObject _E000)
	{
		Debug.Log(_E914._E000(41479));
		this.m__E000._E2A0();
	}

	private static GameObject _E008(Vector3 _E000, NetworkHash128 _E001)
	{
		return World._E000().gameObject;
	}

	private static void _E009(GameObject _E000)
	{
		World._E001();
	}

	private GameObject _E00A(Vector3 _E000, NetworkHash128 _E001)
	{
		return (!this.m__E002._E004()) ? _E00C(_E000) : _E00B(_E000);
	}

	private GameObject _E00B(Vector3 _E000)
	{
		Debug.Log(_E914._E000(41723));
		NetworkInstanceId networkInstanceId = _E575._E005();
		this.m__E003 = this.m__E000._E299(_E000, networkInstanceId);
		if (GameStatus == GameStatus.Started)
		{
			_E006();
		}
		return this.m__E003;
	}

	private GameObject _E00C(Vector3 _E000)
	{
		Debug.Log(_E914._E000(41705));
		NetworkInstanceId networkInstanceId = _E575._E005();
		return this.m__E000._E29B(_E000, networkInstanceId);
	}

	private void _E00D(GameObject _E000)
	{
		if (object.ReferenceEquals(this.m__E003, _E000))
		{
			this.m__E000._E29A(_E000);
		}
		else
		{
			this.m__E000._E29C(_E000);
		}
	}

	protected override void _E045()
	{
		this.m__E000._E29D();
	}

	protected override void _E046(uint _E000)
	{
		this.m__E002 = new NetworkInstanceId(_E000);
		this.m__E000._E29E();
	}

	public void _E00E()
	{
		_E007();
	}

	protected override void _E047(ExitStatus _E000)
	{
		StopTime = Time.time;
		ExitStatus = _E000;
		this.m__E000._E29F();
	}

	public void _E00F()
	{
	}

	private void _E010()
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
