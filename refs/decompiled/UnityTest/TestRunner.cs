using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UnityTest;

[Serializable]
public class TestRunner : MonoBehaviour
{
	private enum TestState
	{
		Running,
		Success,
		Failure,
		Exception,
		Timeout,
		Ignored
	}

	[CompilerGenerated]
	private sealed class _E592 : IEnumerator, IDisposable, IEnumerator<object>
	{
		internal AssertionComponent[] _E000;

		internal int _E001;

		internal object _E002;

		internal TestRunner _E003;

		private static Func<AssertionComponent, bool> _E004;

		private static Func<AssertionComponent, bool> _E005;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return _E002;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return _E002;
			}
		}

		public bool MoveNext()
		{
			uint num = (uint)this._E001;
			this._E001 = -1;
			switch (num)
			{
			case 0u:
				_E003.TestRunnerCallback._E22A(Application.platform.ToString(), _E003.m_TestComponents);
				goto case 1u;
			case 1u:
				if (!_E003.m_TestsProvider._E005() && _E003.currentTest == null)
				{
					_E003._E005();
					break;
				}
				if (_E003.currentTest == null)
				{
					_E003._E008();
				}
				if (_E003.currentTest != null)
				{
					if (_E003.m_TestState == TestState.Running)
					{
						if (_E003.currentTest._E237())
						{
							this._E000 = _E003.currentTest.gameObject.GetComponentsInChildren<AssertionComponent>().Where(_E000).ToArray();
							if (this._E000.Any() && this._E000.All(_E001))
							{
								_E582._E001(_E003.currentTest.gameObject);
								_E003.m_TestState = TestState.Success;
							}
						}
						if (_E003.currentTest != null && (double)Time.time > _E003.m_StartTime + _E003.currentTest._E235())
						{
							_E003.m_TestState = TestState.Timeout;
						}
					}
					switch (_E003.m_TestState)
					{
					case TestState.Success:
						_E003._E004(_E914._E000(58386));
						_E003._E009(TestResult.ResultType.Success);
						break;
					case TestState.Failure:
						_E003._E004(_E914._E000(58878));
						_E003._E009(TestResult.ResultType.Failed);
						break;
					case TestState.Exception:
						_E003._E004(_E914._E000(58839));
						_E003._E009(TestResult.ResultType.FailedException);
						break;
					case TestState.Timeout:
						_E003._E004(_E914._E000(58809));
						_E003._E009(TestResult.ResultType.Timeout);
						break;
					case TestState.Ignored:
						_E003._E004(_E914._E000(58769));
						_E003._E009(TestResult.ResultType.Ignored);
						break;
					}
				}
				_E002 = null;
				this._E001 = 1;
				return true;
			}
			return false;
		}

		[DebuggerHidden]
		public void Dispose()
		{
			this._E001 = -1;
		}

		[DebuggerHidden]
		public void Reset()
		{
			throw new NotSupportedException();
		}

		private static bool _E000(AssertionComponent _E000)
		{
			return _E000.enabled;
		}

		private static bool _E001(AssertionComponent _E000)
		{
			return _E000.checksPerformed > 0;
		}
	}

	[CompilerGenerated]
	private sealed class _E593
	{
		internal TestComponent _E000;

		internal bool _E000(Component _E000)
		{
			return _E000 != this._E000;
		}
	}

	private const string k_Prefix = "IntegrationTest";

	private const string k_StartedMessage = "IntegrationTest Started";

	private const string k_FinishedMessage = "IntegrationTest Finished";

	private const string k_TimeoutMessage = "IntegrationTest Timeout";

	private const string k_FailedMessage = "IntegrationTest Failed";

	private const string k_FailedExceptionMessage = "IntegrationTest Failed with exception";

	private const string k_IgnoredMessage = "IntegrationTest Ignored";

	private const string k_InterruptedMessage = "IntegrationTest Run interrupted";

	private static int TestSceneNumber = 0;

	private static readonly _E590 k_ResultRenderer = new _E590();

	public TestComponent currentTest;

	private List<TestResult> m_ResultList = new List<TestResult>();

	private List<TestComponent> m_TestComponents;

	private double m_StartTime;

	private bool m_ReadyToRun;

	private string m_TestMessages;

	private string m_Stacktrace;

	private TestState m_TestState;

	private _E595 m_Configurator;

	public _E594 TestRunnerCallback = new _E594();

	private _E58A m_TestsProvider;

	public bool isInitializedByRunner
	{
		get
		{
			if (Application.isEditor && !_E00C())
			{
				return true;
			}
			return false;
		}
	}

	public void Awake()
	{
		m_Configurator = new _E595();
		if (!isInitializedByRunner)
		{
			TestComponent._E009();
		}
	}

	public void Start()
	{
		if (isInitializedByRunner)
		{
			return;
		}
		if (m_Configurator.sendResultsOverNetwork)
		{
			_E581 obj = m_Configurator._E006();
			if (obj != null)
			{
				TestRunnerCallback.Add(obj);
			}
		}
		TestComponent._E008();
		IEnumerable<Type> enumerable = TestComponent._E00C(SceneManager.GetActiveScene().name);
		foreach (Type item in enumerable)
		{
			TestComponent._E002(item);
		}
		List<TestComponent> list = TestComponent._E005();
		_E000(list, enumerable.Select((Type _E000) => _E000.AssemblyQualifiedName).ToList());
	}

	public void _E000(List<TestComponent> _E000, List<string> _E001)
	{
		Application.logMessageReceived += _E002;
		foreach (string item in _E001)
		{
			Type type = Type.GetType(item);
			if (type == null)
			{
				continue;
			}
			MonoBehaviour[] array = Resources.FindObjectsOfTypeAll(type) as MonoBehaviour[];
			if (array.Length == 0)
			{
				UnityEngine.Debug.LogWarning(string.Concat(type, _E914._E000(59322)));
				continue;
			}
			if (array.Length > 1)
			{
				UnityEngine.Debug.LogWarning(_E914._E000(59308) + item);
			}
			_E000.Add(array.First().GetComponent<TestComponent>());
		}
		m_TestComponents = TestRunner._E001(_E000).ToList();
		m_ResultList = m_TestComponents.Select((TestComponent testComponent) => new TestResult(testComponent)).ToList();
		m_TestsProvider = new _E58A(((IEnumerable<TestResult>)m_ResultList).Select((Func<TestResult, _E58C>)((TestResult testResult) => testResult.TestComponent)));
		m_ReadyToRun = true;
	}

	private static IEnumerable<TestComponent> _E001(IEnumerable<TestComponent> _E000)
	{
		HashSet<TestComponent> hashSet = new HashSet<TestComponent>();
		TestComponent current;
		foreach (TestComponent item in _E000)
		{
			current = item;
			if (current._E231())
			{
				TestComponent[] array = (from component in current.gameObject.GetComponentsInChildren(typeof(TestComponent), includeInactive: true)
					where component != current
					select component).Cast<TestComponent>().ToArray();
				TestComponent[] array2 = array;
				foreach (TestComponent testComponent in array2)
				{
					if (!testComponent._E231())
					{
						hashSet.Add(testComponent);
					}
				}
			}
			else
			{
				hashSet.Add(current);
			}
		}
		return hashSet;
	}

	public void Update()
	{
		if (m_ReadyToRun && Time.frameCount > 1)
		{
			m_ReadyToRun = false;
			StartCoroutine(_E914._E000(59277));
		}
	}

	public void OnDestroy()
	{
		if (currentTest != null)
		{
			TestResult testResult = m_ResultList.Single((TestResult _E000) => _E000.TestComponent == currentTest);
			testResult.messages += _E914._E000(58488);
			_E004(_E914._E000(58458));
			_E009(TestResult.ResultType.Failed);
		}
		if (currentTest != null || (m_TestsProvider != null && m_TestsProvider._E005()))
		{
			List<_E58C> source = m_TestsProvider._E006();
			TestRunnerCallback._E22F(source.ToList());
		}
		Application.logMessageReceived -= _E002;
	}

	private void _E002(string _E000, string _E001, LogType _E002)
	{
		if (!_E000.StartsWith(_E914._E000(58426)) && !_E000.StartsWith(_E914._E000(58386)))
		{
			string text = _E000;
			if (text.StartsWith(_E914._E000(58377)))
			{
				text = text.Substring(_E914._E000(58377).Length + 1);
			}
			if (currentTest != null && text.EndsWith(_E914._E000(22355) + currentTest.name + ')'))
			{
				text = text.Substring(0, text.LastIndexOf('('));
			}
			m_TestMessages = m_TestMessages + text + _E914._E000(12001);
		}
		switch (_E002)
		{
		case LogType.Exception:
		{
			string text2 = _E000.Substring(0, _E000.IndexOf(':'));
			if (currentTest != null && currentTest._E233(text2))
			{
				m_TestMessages = m_TestMessages + text2 + _E914._E000(58617);
				if (currentTest._E234())
				{
					m_TestState = TestState.Success;
				}
			}
			else
			{
				m_TestState = TestState.Exception;
				m_Stacktrace = _E001;
			}
			break;
		}
		case LogType.Error:
		case LogType.Assert:
			m_TestState = TestState.Failure;
			m_Stacktrace = _E001;
			break;
		case LogType.Log:
			if (m_TestState == TestState.Running && _E000.StartsWith(_E914._E000(59018)))
			{
				m_TestState = TestState.Success;
			}
			if (_E000.StartsWith(_E914._E000(59261)))
			{
				m_TestState = TestState.Failure;
			}
			break;
		case LogType.Warning:
			break;
		}
	}

	public IEnumerator _E003()
	{
		TestRunnerCallback._E22A(Application.platform.ToString(), m_TestComponents);
		while (m_TestsProvider._E005() || !(currentTest == null))
		{
			if (currentTest == null)
			{
				_E008();
			}
			if (currentTest != null)
			{
				if (m_TestState == TestState.Running)
				{
					if (currentTest._E237())
					{
						AssertionComponent[] source = ((IEnumerable<AssertionComponent>)currentTest.gameObject.GetComponentsInChildren<AssertionComponent>()).Where((Func<AssertionComponent, bool>)(object)_E592._E000).ToArray();
						if (source.Any() && ((IEnumerable<AssertionComponent>)source).All((Func<AssertionComponent, bool>)_E592._E001))
						{
							_E582._E001(currentTest.gameObject);
							m_TestState = TestState.Success;
						}
					}
					if (currentTest != null && (double)Time.time > m_StartTime + currentTest._E235())
					{
						m_TestState = TestState.Timeout;
					}
				}
				switch (m_TestState)
				{
				case TestState.Success:
					_E004(_E914._E000(58386));
					_E009(TestResult.ResultType.Success);
					break;
				case TestState.Failure:
					_E004(_E914._E000(58878));
					_E009(TestResult.ResultType.Failed);
					break;
				case TestState.Exception:
					_E004(_E914._E000(58839));
					_E009(TestResult.ResultType.FailedException);
					break;
				case TestState.Timeout:
					_E004(_E914._E000(58809));
					_E009(TestResult.ResultType.Timeout);
					break;
				case TestState.Ignored:
					_E004(_E914._E000(58769));
					_E009(TestResult.ResultType.Ignored);
					break;
				}
			}
			yield return null;
		}
		_E005();
	}

	private void _E004(string _E000)
	{
		if (currentTest != null)
		{
			UnityEngine.Debug.Log(_E000 + _E914._E000(7270) + currentTest.Name + _E914._E000(7275), currentTest.gameObject);
		}
		else
		{
			UnityEngine.Debug.Log(_E000);
		}
	}

	private void _E005()
	{
		_E006();
		TestRunnerCallback._E22B(m_ResultList);
		_E007();
	}

	private void _E006()
	{
		string empty = string.Empty;
		empty = empty + _E914._E000(58602) + m_ResultList.Count((TestResult _E000) => _E000.IsSuccess);
		if (m_ResultList.Any((TestResult _E000) => _E000.IsFailure))
		{
			empty = empty + _E914._E000(58577) + m_ResultList.Count((TestResult _E000) => _E000.IsFailure);
			UnityEngine.Debug.Log(_E914._E000(58591) + string.Join(_E914._E000(26671), (from _E000 in m_ResultList
				where _E000.IsFailure
				select _E000.Name).ToArray()));
		}
		if (m_ResultList.Any((TestResult _E000) => _E000.IsIgnored))
		{
			empty = empty + _E914._E000(58568) + m_ResultList.Count((TestResult _E000) => _E000.IsIgnored);
			UnityEngine.Debug.Log(_E914._E000(58549) + string.Join(_E914._E000(26671), (from _E000 in m_ResultList
				where _E000.IsIgnored
				select _E000.Name).ToArray()));
		}
		UnityEngine.Debug.Log(empty);
	}

	private void _E007()
	{
		if (isInitializedByRunner)
		{
			return;
		}
		TestSceneNumber++;
		string text = m_Configurator._E000(TestSceneNumber);
		if (text != null)
		{
			SceneManager.LoadScene(Path.GetFileNameWithoutExtension(text));
			return;
		}
		TestRunnerCallback._E22C();
		k_ResultRenderer._E000();
		if (m_Configurator.isBatchRun && m_Configurator.sendResultsOverNetwork)
		{
			Application.Quit();
		}
	}

	public void OnGUI()
	{
		k_ResultRenderer._E002();
	}

	private void _E008()
	{
		m_TestMessages = string.Empty;
		m_Stacktrace = string.Empty;
		m_TestState = TestState.Running;
		m_StartTime = Time.time;
		currentTest = m_TestsProvider._E001() as TestComponent;
		TestResult testResult = m_ResultList.Single((TestResult _E000) => _E000.TestComponent == currentTest);
		if (currentTest != null && currentTest._E238())
		{
			m_TestState = TestState.Ignored;
			UnityEngine.Debug.Log(currentTest.gameObject.name + _E914._E000(58533));
		}
		if (currentTest != null && currentTest._E236() && (!isInitializedByRunner || m_ResultList.Count != 1))
		{
			m_TestState = TestState.Ignored;
		}
		_E004(_E914._E000(58426));
		TestRunnerCallback._E22D(testResult);
	}

	private void _E009(TestResult.ResultType _E000)
	{
		m_TestsProvider._E002(currentTest);
		TestResult testResult = m_ResultList.Single((TestResult testResult2) => testResult2.GameObject == currentTest.gameObject);
		testResult.resultType = _E000;
		testResult.duration = (double)Time.time - m_StartTime;
		testResult.messages = m_TestMessages;
		testResult.stacktrace = m_Stacktrace;
		TestRunnerCallback._E22E(testResult);
		currentTest = null;
		if (!testResult.IsSuccess && testResult.Executed && !testResult.IsIgnored)
		{
			k_ResultRenderer._E001(SceneManager.GetActiveScene().name, testResult);
		}
	}

	public static TestRunner _E00A()
	{
		TestRunner result = null;
		UnityEngine.Object[] array = Resources.FindObjectsOfTypeAll(typeof(TestRunner));
		if (array.Count() <= 1)
		{
			result = (array.Any() ? (array.Single() as TestRunner) : _E00B().GetComponent<TestRunner>());
		}
		else
		{
			UnityEngine.Object[] array2 = array;
			foreach (UnityEngine.Object obj in array2)
			{
				UnityEngine.Object.DestroyImmediate(((TestRunner)obj).gameObject);
			}
		}
		return result;
	}

	private static GameObject _E00B()
	{
		GameObject gameObject = new GameObject(_E914._E000(58503));
		gameObject.AddComponent<TestRunner>();
		UnityEngine.Debug.Log(_E914._E000(58508));
		return gameObject;
	}

	private static bool _E00C()
	{
		Type type = Type.GetType(_E914._E000(58720), throwOnError: false);
		if (type == null)
		{
			return false;
		}
		PropertyInfo property = type.GetProperty(_E914._E000(58866));
		return (bool)property.GetValue(null, null);
	}

	[CompilerGenerated]
	private static string _E00D(Type _E000)
	{
		return _E000.AssemblyQualifiedName;
	}

	[CompilerGenerated]
	private static TestResult _E00E(TestComponent _E000)
	{
		return new TestResult(_E000);
	}

	[CompilerGenerated]
	private static _E58C _E00F(TestResult _E000)
	{
		return _E000.TestComponent;
	}

	[CompilerGenerated]
	private bool _E010(TestResult _E000)
	{
		return _E000.TestComponent == currentTest;
	}

	[CompilerGenerated]
	private static bool _E011(TestResult _E000)
	{
		return _E000.IsSuccess;
	}

	[CompilerGenerated]
	private static bool _E012(TestResult _E000)
	{
		return _E000.IsFailure;
	}

	[CompilerGenerated]
	private static bool _E013(TestResult _E000)
	{
		return _E000.IsFailure;
	}

	[CompilerGenerated]
	private static bool _E014(TestResult _E000)
	{
		return _E000.IsFailure;
	}

	[CompilerGenerated]
	private static string _E015(TestResult _E000)
	{
		return _E000.Name;
	}

	[CompilerGenerated]
	private static bool _E016(TestResult _E000)
	{
		return _E000.IsIgnored;
	}

	[CompilerGenerated]
	private static bool _E017(TestResult _E000)
	{
		return _E000.IsIgnored;
	}

	[CompilerGenerated]
	private static bool _E018(TestResult _E000)
	{
		return _E000.IsIgnored;
	}

	[CompilerGenerated]
	private static string _E019(TestResult _E000)
	{
		return _E000.Name;
	}

	[CompilerGenerated]
	private bool _E01A(TestResult _E000)
	{
		return _E000.TestComponent == currentTest;
	}

	[CompilerGenerated]
	private bool _E01B(TestResult _E000)
	{
		return _E000.GameObject == currentTest.gameObject;
	}
}
