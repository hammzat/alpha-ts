using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace DependencyManager;

public class SystemTester : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E021
	{
		internal TestLoadable _E000;

		internal SystemTester _E001;

		internal void _E000(TestLoadable _E000)
		{
			this._E000._E001(_E001.System._E001(_E000.gameObject.name));
		}
	}

	[SerializeField]
	private Button _collectButton;

	public _E01F<TestLoadable> System = new _E01F<TestLoadable>();

	private TestLoadable[] m__E000;

	private void Start()
	{
		_collectButton.onClick.AddListener(delegate
		{
			System._E008();
		});
		this.m__E000 = Object.FindObjectsOfType<TestLoadable>();
		System._E000(this.m__E000, null);
		TestLoadable[] array = this.m__E000;
		foreach (TestLoadable testLoadable in array)
		{
			TestLoadable testLoadable2 = testLoadable;
			testLoadable2.OnClicked = delegate(TestLoadable _E000)
			{
				testLoadable2._E001(System._E001(_E000.gameObject.name));
			};
		}
	}

	private void Update()
	{
		TestLoadable[] array = this.m__E000;
		foreach (TestLoadable testLoadable in array)
		{
			testLoadable._E003(System.Nodes[testLoadable.Key].RefCount);
		}
	}

	[CompilerGenerated]
	private void _E000()
	{
		System._E008();
	}
}
