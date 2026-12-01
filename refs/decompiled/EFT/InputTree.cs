using System.Runtime.CompilerServices;
using UnityEngine;

namespace EFT;

[RequireComponent(typeof(InputManager))]
public sealed class InputTree : InputNodeAbstract, _E228
{
	[CompilerGenerated]
	private InputManager _E000;

	public InputManager InputManager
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

	private void Awake()
	{
		InputManager = base.gameObject.GetComponent<InputManager>();
		InputManager.TranslateDelegate = TranslateInput;
	}

	public void Add(InputNode node)
	{
		_children.Add(node);
	}

	public void _E0BA(InputNode _E000)
	{
		_children.Remove(_E000);
	}

	public bool _E0BB(InputNode _E000)
	{
		return _children.Contains(_E000);
	}
}
