using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI;
using EFT.UGUI;
using UnityEngine;

namespace EFT;

[_E0CE(-800)]
public abstract class ClientApplication : AbstractApplication<ClientApplication>
{
	protected AsyncWorker AsyncWorker;

	protected _E6A0 _backEnd;

	protected InputTree _inputTree;

	protected ConsoleScreen Console;

	public event Action _E000;

	protected override _E142 CreateLogConfigurator()
	{
		return _E5EE._E000();
	}

	protected virtual IEnumerator Start()
	{
		AsyncWorker = base.gameObject.AddComponent<AsyncWorker>();
		_E049<AsyncWorker>._E000(AsyncWorker);
		_E049<_E25F>._E000(new _E25F());
		AudioSource audioSource = base.gameObject.AddComponent<AudioSource>();
		_E049<GUISounds>._E000(base.gameObject.AddComponent<GUISounds>());
		yield return _E049<GUISounds>.Instance._E000(audioSource);
		_E77A._E000(ECursorType.Idle);
	}

	protected virtual void Init(_E16C assetsManager, InputTree inputTree, _E6A0 backEnd)
	{
		_E14A.Manager = assetsManager;
		_inputTree = inputTree;
		_backEnd = backEnd;
		UnityEngine.Object.DontDestroyOnLoad(_inputTree.gameObject);
	}

	private void LateUpdate()
	{
		if (_backEnd != null)
		{
			_backEnd._E253();
		}
		if (Input.GetKeyDown(KeyCode.BackQuote) && MonoBehaviourSingleton<CommonUI>.Instantiated && Console == null)
		{
			ShowConsole();
		}
		if (Input.GetKeyDown(KeyCode.F11) && _E000 != null)
		{
			_E000();
		}
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		if (_backEnd != null)
		{
			_backEnd._E254();
		}
	}

	protected virtual void ShowConsole()
	{
		Console = MonoBehaviourSingleton<PreloaderUI>.Instance.Console;
		Console._E006(delegate
		{
			Console._E007();
			Console = null;
		});
	}

	[CompilerGenerated]
	private void _E000()
	{
		Console._E007();
		Console = null;
	}
}
