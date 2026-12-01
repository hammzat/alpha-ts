using System;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UGUI;

public class Window : UIInputNode
{
	[SerializeField]
	private GameObject _captionPanel;

	[SerializeField]
	protected Text _caption;

	[SerializeField]
	protected Text _itemType;

	[SerializeField]
	private Button _closeButton;

	protected Action OnClosed;

	protected virtual void Awake()
	{
		DragTrigger dragTrigger = _captionPanel.AddComponent<DragTrigger>();
		dragTrigger._E000 += delegate(PointerEventData _E000)
		{
			base.transform.localPosition = base.transform.localPosition + (Vector3)_E000.delta;
		};
		dragTrigger._E001 += delegate
		{
			base.transform.SetAsLastSibling();
		};
		_captionPanel.AddComponent<ClickTrigger>()._E000 += delegate
		{
			base.transform.SetAsLastSibling();
		};
		_closeButton.onClick.AddListener(delegate
		{
			OnClosed();
		});
	}

	public virtual void _E2C7(Action _E000)
	{
		OnClosed = _E000;
		base.gameObject.SetActive(value: true);
	}

	public virtual void _E2BA()
	{
		base.gameObject.SetActive(value: false);
		UnityEngine.Object.DestroyImmediate(base.gameObject);
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		if (command == ECommand.Escape)
		{
			_E2BA();
			return ETranslateResult.Block;
		}
		return ETranslateResult.Ignore;
	}

	protected override void TranslateAxes(ref float[] axes)
	{
	}

	protected override ECursorResult ShouldLockCursor()
	{
		return ECursorResult.ShowCursor;
	}

	[CompilerGenerated]
	private void _E000(PointerEventData _E000)
	{
		base.transform.localPosition = base.transform.localPosition + (Vector3)_E000.delta;
	}

	[CompilerGenerated]
	private void _E001(PointerEventData _E000)
	{
		base.transform.SetAsLastSibling();
	}

	[CompilerGenerated]
	private void _E002(PointerEventData _E000)
	{
		base.transform.SetAsLastSibling();
	}

	[CompilerGenerated]
	private void _E003()
	{
		OnClosed();
	}
}
