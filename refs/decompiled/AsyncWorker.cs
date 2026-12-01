using System;
using System.Runtime.CompilerServices;
using UnityEngine;

public class AsyncWorker : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E596<_E000>
	{
		private sealed class _E597
		{
			internal _E000 _E000;

			internal _E596<_E000> _E001;

			internal void _E000()
			{
				_E001._E001(this._E000);
			}
		}

		internal string _E000;

		internal Action<_E000> _E001;

		internal Action _E000()
		{
			_E000 obj = default(_E000);
			try
			{
				obj = this._E000._E001<_E000>();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				Debug.LogError(string.Concat(_E914._E000(64047), typeof(_E000), _E914._E000(64021), this._E000));
			}
			return delegate
			{
				_E001(obj);
			};
		}
	}

	[CompilerGenerated]
	private sealed class _E598<_E000>
	{
		private sealed class _E599
		{
			internal _E000 _E000;

			internal _E598<_E000> _E001;

			internal void _E000()
			{
				_E001._E001(this._E000);
			}
		}

		internal _E07F _E000;

		internal Action<_E000> _E001;

		internal Action _E000()
		{
			_E000 obj = default(_E000);
			try
			{
				obj = this._E000._E002<_E000>();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				Debug.LogError(string.Concat(_E914._E000(64047), typeof(_E000), _E914._E000(64006)));
			}
			return delegate
			{
				_E001(obj);
			};
		}
	}

	private readonly _E59A m__E000 = new _E59A();

	private void Start()
	{
		this.m__E000._E002();
	}

	private void Update()
	{
		this.m__E000._E003();
	}

	private void OnDestroy()
	{
		this.m__E000._E004();
	}

	public void _E000(Func<Action> _E000)
	{
		this.m__E000._E000(_E000);
	}

	public void _E001(Func<bool> _E000)
	{
		this.m__E000._E001(_E000);
	}

	public void _E002<_E000>(string _E000, Action<_E000> _E001)
	{
		this.m__E000._E000(delegate
		{
			_E000 obj = default(_E000);
			try
			{
				obj = _E000._E001<_E000>();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				Debug.LogError(string.Concat(_E914._E000(64047), typeof(_E000), _E914._E000(64021), _E000));
			}
			return delegate
			{
				_E001(obj);
			};
		});
	}

	public void _E003<_E000>(_E07F _E000, Action<_E000> _E001)
	{
		this.m__E000._E000(delegate
		{
			_E000 obj = default(_E000);
			try
			{
				obj = _E000._E002<_E000>();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				Debug.LogError(string.Concat(_E914._E000(64047), typeof(_E000), _E914._E000(64006)));
			}
			return delegate
			{
				_E001(obj);
			};
		});
	}
}
