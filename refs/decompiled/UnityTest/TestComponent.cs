using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnityTest;

public class TestComponent : MonoBehaviour, _E58C, IComparable<_E58C>
{
	[Flags]
	public enum IncludedPlatforms
	{
		WindowsEditor = 1,
		OSXEditor = 2,
		WindowsPlayer = 4,
		OSXPlayer = 8,
		LinuxPlayer = 0x10,
		MetroPlayerX86 = 0x20,
		MetroPlayerX64 = 0x40,
		MetroPlayerARM = 0x80,
		WindowsWebPlayer = 0x100,
		OSXWebPlayer = 0x200,
		Android = 0x400,
		IPhonePlayer = 0x800,
		TizenPlayer = 0x1000,
		WP8Player = 0x2000,
		BB10Player = 0x4000,
		NaCl = 0x8000,
		PS3 = 0x10000,
		XBOX360 = 0x20000,
		WiiPlayer = 0x40000,
		PSP2 = 0x80000,
		PS4 = 0x100000,
		PSMPlayer = 0x200000,
		XboxOne = 0x400000
	}

	private sealed class _E58D : _E58C, IComparable<_E58C>
	{
		[CompilerGenerated]
		private GameObject _E000;

		public GameObject gameObject
		{
			[CompilerGenerated]
			get
			{
				return _E000;
			}
			[CompilerGenerated]
			private set
			{
				_E000 = value;
			}
		}

		public string Name => string.Empty;

		public int CompareTo(_E58C other)
		{
			if (other == this)
			{
				return 0;
			}
			return -1;
		}

		public void _E230(bool _E000)
		{
		}

		public bool _E231()
		{
			throw new NotImplementedException();
		}

		public _E58C _E232()
		{
			return null;
		}

		public bool _E233(string _E000)
		{
			throw new NotImplementedException();
		}

		public bool _E234()
		{
			throw new NotImplementedException();
		}

		public double _E235()
		{
			throw new NotImplementedException();
		}

		public bool _E236()
		{
			throw new NotImplementedException();
		}

		public bool _E237()
		{
			throw new NotImplementedException();
		}

		public bool _E238()
		{
			throw new NotImplementedException();
		}
	}

	[CompilerGenerated]
	private sealed class _E58F
	{
		internal string _E000;

		internal bool _E000(Type _E000)
		{
			return _E000.Name == this._E000;
		}
	}

	public static _E58C NullTestComponent = new _E58D();

	public float timeout = 5f;

	public bool ignored;

	public bool succeedAfterAllAssertionsAreExecuted;

	public bool expectException;

	public string expectedExceptionList = string.Empty;

	public bool succeedWhenExceptionIsThrown;

	public IncludedPlatforms includedPlatforms = (IncludedPlatforms)(-1);

	public string[] platformsToIgnore;

	public bool dynamic;

	public string dynamicTypeName;

	[CompilerGenerated]
	private static Func<string, bool> m__E000;

	[CompilerGenerated]
	private static Func<string, string> m__E001;

	[CompilerGenerated]
	private static Func<Assembly, IEnumerable<Type>> m__E002;

	[CompilerGenerated]
	private static Func<TestComponent, bool> m__E003;

	[CompilerGenerated]
	private static Func<TestComponent, bool> m__E004;

	public string Name => (!(base.gameObject == null)) ? base.gameObject.name : string.Empty;

	public bool _E238()
	{
		return platformsToIgnore != null && platformsToIgnore.Any((string _E000) => _E000 == Application.platform.ToString());
	}

	private static bool _E000(Type _E000, Type _E001)
	{
		return _E000.IsAssignableFrom(_E001);
	}

	public bool _E233(string _E000)
	{
		_E000 = _E000.Trim();
		if (!expectException)
		{
			return false;
		}
		if (string.IsNullOrEmpty(expectedExceptionList.Trim()))
		{
			return true;
		}
		foreach (string item in from text in expectedExceptionList.Split(',')
			select text.Trim())
		{
			if (_E000 == item)
			{
				return true;
			}
			Type type = Type.GetType(_E000) ?? _E001(_E000);
			Type type2 = Type.GetType(item) ?? _E001(item);
			if (type != null && type2 != null && TestComponent._E000(type2, type))
			{
				return true;
			}
		}
		return false;
	}

	public bool _E234()
	{
		return succeedWhenExceptionIsThrown;
	}

	public double _E235()
	{
		return timeout;
	}

	public bool _E236()
	{
		return ignored;
	}

	public bool _E237()
	{
		return succeedAfterAllAssertionsAreExecuted;
	}

	private static Type _E001(string _E000)
	{
		return AppDomain.CurrentDomain.GetAssemblies().SelectMany((Assembly assembly) => assembly.GetTypes()).FirstOrDefault((Type type) => type.Name == _E000);
	}

	public void OnValidate()
	{
		if (timeout < 0.01f)
		{
			timeout = 0.01f;
		}
	}

	public void _E230(bool _E000)
	{
		if (_E000 && dynamic)
		{
			Type type = Type.GetType(dynamicTypeName);
			MonoBehaviour monoBehaviour = base.gameObject.GetComponent(type) as MonoBehaviour;
			if (monoBehaviour != null)
			{
				UnityEngine.Object.DestroyImmediate(monoBehaviour);
			}
			base.gameObject.AddComponent(type);
		}
		if (base.gameObject.activeSelf != _E000)
		{
			base.gameObject.SetActive(_E000);
		}
	}

	public int CompareTo(_E58C obj)
	{
		if (obj == NullTestComponent)
		{
			return 1;
		}
		int num = base.gameObject.name.CompareTo(obj.gameObject.name);
		if (num == 0)
		{
			num = base.gameObject.GetInstanceID().CompareTo(obj.gameObject.GetInstanceID());
		}
		return num;
	}

	public bool _E231()
	{
		for (int i = 0; i < base.gameObject.transform.childCount; i++)
		{
			Component component = base.gameObject.transform.GetChild(i).GetComponent(typeof(TestComponent));
			if (component != null)
			{
				return true;
			}
		}
		return false;
	}

	public _E58C _E232()
	{
		Transform parent = base.gameObject.transform.parent;
		if (parent == null)
		{
			return NullTestComponent;
		}
		return parent.GetComponent<TestComponent>();
	}

	public override bool Equals(object o)
	{
		if (o is TestComponent)
		{
			return this == o as TestComponent;
		}
		return false;
	}

	public override int GetHashCode()
	{
		return base.GetHashCode();
	}

	public static TestComponent _E002(Type _E000)
	{
		GameObject gameObject = _E004(_E000.Name);
		gameObject.hideFlags |= HideFlags.DontSave;
		gameObject.SetActive(value: false);
		TestComponent component = gameObject.GetComponent<TestComponent>();
		component.dynamic = true;
		component.dynamicTypeName = _E000.AssemblyQualifiedName;
		object[] customAttributes = _E000.GetCustomAttributes(inherit: false);
		foreach (object obj in customAttributes)
		{
			if (obj is _E582._E588)
			{
				component.timeout = (obj as _E582._E588).timeout;
			}
			else if (obj is _E582._E585)
			{
				component.ignored = true;
			}
			else if (obj is _E582._E587)
			{
				component.succeedAfterAllAssertionsAreExecuted = true;
			}
			else if (obj is _E582._E583)
			{
				component.platformsToIgnore = (obj as _E582._E583).platformsToExclude;
			}
			else if (obj is _E582._E584)
			{
				_E582._E584 obj2 = obj as _E582._E584;
				component.expectException = true;
				component.expectedExceptionList = string.Join(_E914._E000(24605), obj2.exceptionTypeNames);
				component.succeedWhenExceptionIsThrown = obj2.succeedOnException;
			}
		}
		gameObject.AddComponent(_E000);
		return component;
	}

	public static GameObject _E003()
	{
		return _E004(_E914._E000(59183));
	}

	private static GameObject _E004(string _E000)
	{
		GameObject gameObject = new GameObject(_E000);
		gameObject.AddComponent<TestComponent>();
		return gameObject;
	}

	public static List<TestComponent> _E005()
	{
		IEnumerable<TestComponent> source = Resources.FindObjectsOfTypeAll(typeof(TestComponent)).Cast<TestComponent>();
		return source.ToList();
	}

	public static List<TestComponent> _E006()
	{
		return (from _E000 in _E005()
			where _E000.gameObject.transform.parent == null
			select _E000).ToList();
	}

	public static List<TestComponent> _E007()
	{
		return (from _E000 in _E005()
			where _E000.dynamic
			select _E000).ToList();
	}

	public static void _E008()
	{
		foreach (TestComponent item in _E007())
		{
			UnityEngine.Object.DestroyImmediate(item.gameObject);
		}
	}

	public static void _E009()
	{
		foreach (TestComponent item in _E005())
		{
			item._E230(_E000: false);
		}
	}

	public static bool _E00A()
	{
		return _E005().Any();
	}

	public static bool _E00B()
	{
		return _E00C(SceneManager.GetActiveScene().name).Any();
	}

	public static IEnumerable<Type> _E00C(string _E000)
	{
		Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
		foreach (Assembly assembly in assemblies)
		{
			Type[] array = null;
			try
			{
				array = assembly.GetTypes();
			}
			catch (ReflectionTypeLoadException ex)
			{
				Debug.LogError(_E914._E000(59158) + assembly.FullName);
				Exception[] loaderExceptions = ex.LoaderExceptions;
				foreach (Exception exception in loaderExceptions)
				{
					Debug.LogException(exception);
				}
			}
			if (array == null)
			{
				continue;
			}
			Type[] array2 = array;
			foreach (Type type in array2)
			{
				object[] customAttributes = type.GetCustomAttributes(typeof(_E582._E586), inherit: true);
				if (customAttributes.Length == 1)
				{
					_E582._E586 obj = customAttributes.Single() as _E582._E586;
					if (obj._E000(_E000))
					{
						yield return type;
					}
				}
			}
		}
	}

	public static bool operator ==(TestComponent a, TestComponent b)
	{
		if (object.ReferenceEquals(a, b))
		{
			return true;
		}
		if ((object)a == null || (object)b == null)
		{
			return false;
		}
		if (a.dynamic && b.dynamic)
		{
			return a.dynamicTypeName == b.dynamicTypeName;
		}
		if (a.dynamic || b.dynamic)
		{
			return false;
		}
		return a.gameObject == b.gameObject;
	}

	public static bool operator !=(TestComponent a, TestComponent b)
	{
		return !(a == b);
	}

	[CompilerGenerated]
	private static bool _E00D(string _E000)
	{
		return _E000 == Application.platform.ToString();
	}

	[CompilerGenerated]
	private static string _E00E(string _E000)
	{
		return _E000.Trim();
	}

	[CompilerGenerated]
	private static IEnumerable<Type> _E00F(Assembly _E000)
	{
		return _E000.GetTypes();
	}

	[CompilerGenerated]
	private static bool _E010(TestComponent _E000)
	{
		return _E000.gameObject.transform.parent == null;
	}

	[CompilerGenerated]
	private static bool _E011(TestComponent _E000)
	{
		return _E000.dynamic;
	}
}
