using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Networking;

namespace EFT;

internal abstract class AbstractSession : NetworkBehaviour
{
	internal const short _E000 = 147;

	[CompilerGenerated]
	private NetworkConnection m__E001;

	[CompilerGenerated]
	private string _E002;

	internal static NetworkHash128 _E000 => NetworkHash128.Parse(_E914._E000(29374));

	public NetworkConnection Connection
	{
		[CompilerGenerated]
		get
		{
			return this.m__E001;
		}
		[CompilerGenerated]
		protected set
		{
			this.m__E001 = value;
		}
	}

	public string ProfileId
	{
		[CompilerGenerated]
		get
		{
			return _E002;
		}
		[CompilerGenerated]
		private set
		{
			_E002 = value;
		}
	}

	protected static _E000 _E000<_E000>(Transform _E000, string _E001, string _E002) where _E000 : AbstractSession
	{
		GameObject gameObject = new GameObject();
		gameObject.name = _E001;
		GameObject gameObject2 = gameObject;
		gameObject2.transform.parent = _E000;
		_E000 result = gameObject2.AddComponent<_E000>();
		result.ProfileId = _E002;
		return result;
	}

	private void _E001()
	{
	}

	public override bool OnSerialize(NetworkWriter writer, bool forceAll)
	{
		bool result = default(bool);
		return result;
	}

	public override void OnDeserialize(NetworkReader reader, bool initialState)
	{
	}
}
