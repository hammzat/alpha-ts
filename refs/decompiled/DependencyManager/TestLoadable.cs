using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace DependencyManager;

public class TestLoadable : MonoBehaviour, _E01C
{
	[CompilerGenerated]
	private sealed class _E023
	{
		internal Button _E000;

		internal TestLoadable _E001;

		internal void _E000()
		{
			_E001.m__E002[this._E000]._E001();
			UnityEngine.Object.Destroy(this._E000.gameObject);
		}
	}

	[SerializeField]
	private Button _loadButton;

	[SerializeField]
	private Image _mainImage;

	[SerializeField]
	private Text _refCountLabel;

	[SerializeField]
	private Transform _tokensContainer;

	[SerializeField]
	private Button _tokenTemplate;

	private readonly _E5C5 m__E000 = new _E5C5();

	private LoadState m__E001 = LoadState.Unloaded;

	public TestLoadable[] Dependencies;

	public Action<TestLoadable> OnClicked;

	public Action<TestLoadable> OnRightClicked;

	private readonly Dictionary<Button, _E01F<TestLoadable>._E020> m__E002 = new Dictionary<Button, _E01F<TestLoadable>._E020>();

	[CompilerGenerated]
	private static Func<TestLoadable, string> m__E003;

	public LoadState LoadState => this.m__E001;

	public _E5C5 ChangedEvent => this.m__E000;

	public string Key => base.name;

	public IEnumerable<string> DependencyKeys => Dependencies.Select((TestLoadable _E000) => _E000.Key);

	private void Awake()
	{
		_E000();
		_loadButton.onClick.AddListener(delegate
		{
			OnClicked(this);
		});
	}

	private void _E000()
	{
		switch (this.m__E001)
		{
		case LoadState.Loaded:
			_mainImage.color = Color.green;
			break;
		case LoadState.Loading:
			_mainImage.color = Color.yellow;
			break;
		case LoadState.Unloaded:
			_mainImage.color = Color.red;
			break;
		}
	}

	public void _E001(_E01F<TestLoadable>._E020 _E000)
	{
		Button button = UnityEngine.Object.Instantiate(_tokenTemplate);
		this.m__E002[button] = _E000;
		button.gameObject.SetActive(value: true);
		button.transform.SetParent(_tokensContainer, worldPositionStays: false);
		button.onClick.AddListener(delegate
		{
			this.m__E002[button]._E001();
			UnityEngine.Object.Destroy(button.gameObject);
		});
	}

	public void _E006()
	{
		StartCoroutine(_E002());
	}

	public IEnumerator _E002()
	{
		Debug.Log(_E914._E000(20736) + base.name);
		this.m__E001 = LoadState.Loading;
		_E000();
		yield return new WaitForSeconds(10f);
		this.m__E001 = LoadState.Loaded;
		_E000();
		ChangedEvent._E005();
	}

	public void _E007()
	{
		this.m__E001 = LoadState.Unloaded;
		_E000();
		ChangedEvent._E005();
	}

	public void _E003(int _E000)
	{
		_refCountLabel.text = _E000.ToString();
	}

	[CompilerGenerated]
	private static string _E004(TestLoadable _E000)
	{
		return _E000.Key;
	}

	[CompilerGenerated]
	private void _E005()
	{
		OnClicked(this);
	}
}
