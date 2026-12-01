using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

[ExecuteInEditMode]
public class StaticManager : MonoBehaviour
{
	public _E143 TimerManager;

	private static StaticManager m__E000;

	private static bool m__E001;

	private Action m__E002 = delegate
	{
	};

	private Action m__E003 = delegate
	{
	};

	private Action m__E004 = delegate
	{
	};

	[CompilerGenerated]
	private static Action m__E005;

	[CompilerGenerated]
	private static Action m__E006;

	[CompilerGenerated]
	private static Action m__E007;

	public static StaticManager Instance
	{
		get
		{
			if (StaticManager.m__E000 == null)
			{
				StaticManager.m__E000 = UnityEngine.Object.FindObjectOfType<StaticManager>();
				if (StaticManager.m__E000 != null)
				{
					StaticManager.m__E000._E000();
				}
			}
			if (StaticManager.m__E000 == null)
			{
				StaticManager.m__E000 = new GameObject(typeof(StaticManager).ToString()).AddComponent<StaticManager>();
				UnityEngine.Object.DontDestroyOnLoad(StaticManager.m__E000.gameObject);
				if (StaticManager.m__E000 != null)
				{
					StaticManager.m__E000._E000();
				}
			}
			return StaticManager.m__E000;
		}
	}

	public event Action _E000
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E002 = (Action)Delegate.Combine(this.m__E002, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E002 = (Action)Delegate.Remove(this.m__E002, value);
		}
	}

	public event Action _E001
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E003 = (Action)Delegate.Combine(this.m__E003, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E003 = (Action)Delegate.Remove(this.m__E003, value);
		}
	}

	public event Action _E002
	{
		[MethodImpl(MethodImplOptions.Synchronized)]
		add
		{
			this.m__E004 = (Action)Delegate.Combine(this.m__E004, value);
		}
		[MethodImpl(MethodImplOptions.Synchronized)]
		remove
		{
			this.m__E004 = (Action)Delegate.Remove(this.m__E004, value);
		}
	}

	private void _E000()
	{
		if (!StaticManager.m__E001)
		{
			StaticManager.m__E001 = true;
			StaticManager.m__E000 = this;
			TimerManager = new _E143();
		}
	}

	private void Awake()
	{
		_E89C._E000();
	}

	private void OnDestroy()
	{
		StaticManager.m__E000 = null;
	}

	public Coroutine _E001(float _E000, Action _E001)
	{
		return _E003(_E002(_E000, _E001));
	}

	private static IEnumerator _E002(float _E000, Action _E001)
	{
		yield return new WaitForSeconds(_E000);
		_E001();
	}

	public static Coroutine _E003(IEnumerator _E000)
	{
		return Instance.StartCoroutine(_E000);
	}

	public static void _E004(Coroutine _E000)
	{
		if (_E000 != null)
		{
			Instance.StopCoroutine(_E000);
		}
	}

	public static void _E005(ref Coroutine _E000)
	{
		if (_E000 != null)
		{
			Instance.StopCoroutine(_E000);
			_E000 = null;
		}
	}

	public static _E000 _E006<_E000>() where _E000 : Component
	{
		return Instance.gameObject.AddComponent(typeof(_E000)) as _E000;
	}

	private void Update()
	{
		if (TimerManager != null)
		{
			TimerManager.Update();
		}
		if (this.m__E002 != null)
		{
			this.m__E002();
		}
	}

	private void LateUpdate()
	{
		if (this.m__E003 != null)
		{
			this.m__E003();
		}
	}

	private void FixedUpdate()
	{
		if (this.m__E004 != null)
		{
			this.m__E004();
		}
	}

	[CompilerGenerated]
	private static void _E007()
	{
	}

	[CompilerGenerated]
	private static void _E008()
	{
	}

	[CompilerGenerated]
	private static void _E009()
	{
	}
}
