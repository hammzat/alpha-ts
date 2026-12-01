using System.Net;
using System.Net.Security;
using System.Runtime.CompilerServices;
using System.Security.Cryptography.X509Certificates;
using UnityEngine;

namespace EFT;

[_E0CE(-800)]
public abstract class AbstractApplication<T> : MonoBehaviour where T : AbstractApplication<T>
{
	[CompilerGenerated]
	private bool m__E000;

	[CompilerGenerated]
	private static RemoteCertificateValidationCallback m__E001;

	public bool Destroyed
	{
		[CompilerGenerated]
		get
		{
			return this._E000;
		}
		[CompilerGenerated]
		private set
		{
			this._E000 = value;
		}
	}

	public virtual void Awake()
	{
		if (_E049<T>.Instantiated)
		{
			Debug.LogWarning(_E914._E000(31569));
			Object.DestroyObject(base.gameObject);
			return;
		}
		ServicePointManager.ServerCertificateValidationCallback = (object _E000, X509Certificate _E001, X509Chain _E002, SslPolicyErrors _E003) => true;
		_E000();
		_E049<_E142>._E000(CreateLogConfigurator());
		Object.DontDestroyOnLoad(this);
		_E049<T>._E000((T)this);
	}

	protected abstract _E142 CreateLogConfigurator();

	private static void _E000()
	{
		LoggerMode loggerMode = LoggerMode.Add;
		float num = 10f;
		num = -1f;
		_E049<_E1E8>._E000(_E1E8._E000(loggerMode, num));
	}

	public virtual void OnDestroy()
	{
		if (_E049<T>._E002((T)this))
		{
			_E049<_E1E8>._E001(_E049<_E1E8>.Instance);
			_E049<_E142>.Instance._E001();
			_E049<_E142>._E001(_E049<_E142>.Instance);
			Destroy();
		}
	}

	protected virtual void Destroy()
	{
		Destroyed = true;
	}

	[CompilerGenerated]
	private static bool _E001(object _E000, X509Certificate _E001, X509Chain _E002, SslPolicyErrors _E003)
	{
		return true;
	}
}
