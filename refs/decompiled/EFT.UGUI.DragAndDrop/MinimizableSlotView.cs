using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UGUI.DragAndDrop;

public class MinimizableSlotView : SearchableSlotView
{
	[SerializeField]
	private MinimizeButton _minimizeButton;

	protected override void Start()
	{
		base.Start();
		_minimizeButton._E000(delegate(bool _E000)
		{
			if (_E000)
			{
				SearchableItemView._E003();
			}
			else
			{
				SearchableItemView._E002();
			}
		});
	}

	public override void _E2C7(Slot _E000, _E357 _E001, _E356 _E002, _E7BA _E003, _E51A _E004 = null)
	{
		base._E2C7(_E000, _E001, _E002, _E003, _E004);
		_minimizeButton.gameObject.SetActive(base.Slot.ContainedItem != null);
		if (!(_E000.Id == _E914._E000(48253)))
		{
			Sprite sprite = Resources.Load<Sprite>(_E914._E000(48229) + _E000.Id);
			if (sprite == null)
			{
				Debug.LogWarning(_E914._E000(48218) + _E000.Id + _E914._E000(48220));
			}
			else
			{
				slotBackImage.sprite = sprite;
			}
		}
	}

	public override void _E2BA()
	{
		base._E2BA();
		_minimizeButton.gameObject.SetActive(value: false);
	}

	public override void _E2C4(ItemView _E000)
	{
		_minimizeButton.gameObject.SetActive(value: false);
		base._E2C4(_E000);
	}

	public override void _E2C5(ItemView _E000)
	{
		_minimizeButton.gameObject.SetActive(value: true);
		base._E2C5(_E000);
	}

	protected override void OnAddToSlot(Item item, CommandStatus status)
	{
		base.OnAddToSlot(item, status);
		if (status == CommandStatus.Succeed)
		{
			_minimizeButton.gameObject.SetActive(value: true);
			_minimizeButton._E002();
		}
	}

	protected override void OnRemoveFromSlot(Item item, CommandStatus status)
	{
		base.OnRemoveFromSlot(item, status);
		_minimizeButton.gameObject.SetActive(value: false);
	}

	protected override void OnSearch(_E33E args)
	{
		base.OnSearch(args);
		if (args.Item == base.Slot.ContainedItem)
		{
			if (args.Active)
			{
				_minimizeButton.enabled = false;
			}
			else
			{
				_minimizeButton.enabled = true;
			}
		}
	}

	protected override void DragCancelledInternal()
	{
		if (!_minimizeButton.IsClosed)
		{
			SearchableItemView._E002();
		}
	}

	[CompilerGenerated]
	private new void _E000(bool _E000)
	{
		if (_E000)
		{
			SearchableItemView._E003();
		}
		else
		{
			SearchableItemView._E002();
		}
	}
}
