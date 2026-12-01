using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UGUI;
using EFT.UGUI.DragAndDrop;
using UnityEngine;

public class InfoWindowInteractionButtonsPanel : UIElement
{
	[CompilerGenerated]
	private sealed class _E7A6
	{
		internal InfoWindowInteractionButton _E000;

		internal InfoWindowInteractionButtonsPanel _E001;
	}

	[CompilerGenerated]
	private sealed class _E7A7
	{
		internal Action _E000;

		internal _E7A6 _E001;

		internal InfoWindowInteractionButtonsPanel _E002;

		internal void _E000()
		{
			if (_E002._E001 != null)
			{
				_E002._E001(this._E000);
				_E001._E000._E001(_E002._E001);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _E7A8
	{
		internal EItemInfoButton _E000;

		internal bool _E000(InfoWindowInteractionButton _E000)
		{
			return _E000.InfoInteraction == this._E000;
		}
	}

	[CompilerGenerated]
	private sealed class _E7A9
	{
		internal EItemInfoButton _E000;

		internal bool _E000(InfoWindowInteractionButton _E000)
		{
			return _E000.InfoInteraction == this._E000;
		}
	}

	[SerializeField]
	private InventoryScreen _inventoryScreen;

	[SerializeField]
	private RectTransform _interactionButtonsPlaceholder;

	[SerializeField]
	private InfoWindowInteractionButton _interactionButtonTemplate;

	[SerializeField]
	private InfoWindowInteractionButton _disposeButton;

	[SerializeField]
	private InfoWindowInteractionButton _moddingButton;

	private new readonly List<InfoWindowInteractionButton> m__E000 = new List<InfoWindowInteractionButton>();

	internal new Action<Action> _E001;

	private _E7AD m__E002;

	private void Awake()
	{
		foreach (int value in Enum.GetValues(typeof(EItemInfoButton)))
		{
			if (value != 14)
			{
				bool flag = value == 7;
				InfoWindowInteractionButton infoWindowInteractionButton = ((!flag) ? UnityEngine.Object.Instantiate((value != 16) ? _interactionButtonTemplate : _disposeButton) : _moddingButton);
				infoWindowInteractionButton.name = ((EItemInfoButton)value).ToString();
				infoWindowInteractionButton._E000((EItemInfoButton)value, _interactionButtonsPlaceholder, !flag);
				this.m__E000.Add(infoWindowInteractionButton);
			}
		}
	}

	internal void _E000(ItemView _E000, _E357 _E001, _E284[] _E002, _E494 _E003, EIngameStatus _E004, _E6A5 _E005, bool _E006)
	{
		List<EItemInfoButton> getItemInteractionButtons = _E000.Item.GetItemInteractionButtons;
		this.m__E002 = new _E7AD(_E001, _E000.Item, _E000, _inventoryScreen, _E002, _E003, _E004, _E005, _E006, Close);
		base._E000();
		foreach (InfoWindowInteractionButton current in this.m__E000)
		{
			for (int i = 0; i < getItemInteractionButtons.Count; i++)
			{
				int index = i;
				EItemInfoButton eItemInfoButton = getItemInteractionButtons.ElementAt(index);
				current._E004(current.InfoInteraction == eItemInfoButton);
				if (current.InfoInteraction != eItemInfoButton)
				{
					continue;
				}
				Action action = this.m__E002.InfoInteractions[eItemInfoButton];
				if (current.InfoInteraction == EItemInfoButton.Dispose && _E004 != EIngameStatus.Gameplay)
				{
					current._E001(delegate
					{
						if (this._E001 != null)
						{
							this._E001(action);
							current._E001(this._E001);
						}
					});
				}
				else
				{
					current._E001(action);
					current._E001(this._E001);
				}
				break;
			}
		}
		this._E001();
	}

	public new void _E001()
	{
		this.m__E002._E011(_E002, _E003);
	}

	private void _E002(EItemInfoButton _E000, bool _E001)
	{
		InfoWindowInteractionButton infoWindowInteractionButton = this.m__E000.FirstOrDefault((InfoWindowInteractionButton infoWindowInteractionButton2) => infoWindowInteractionButton2.InfoInteraction == _E000);
		if (infoWindowInteractionButton != null)
		{
			infoWindowInteractionButton._E003(_E001);
		}
	}

	private void _E003(EItemInfoButton _E000, bool _E001)
	{
		InfoWindowInteractionButton infoWindowInteractionButton = this.m__E000.FirstOrDefault((InfoWindowInteractionButton infoWindowInteractionButton2) => infoWindowInteractionButton2.InfoInteraction == _E000);
		if (infoWindowInteractionButton != null)
		{
			infoWindowInteractionButton._E004(_E001);
		}
	}

	public override void Close()
	{
		base.Close();
		this.m__E002._E012();
		this._E001 = null;
		foreach (InfoWindowInteractionButton item in this.m__E000)
		{
			item._E005();
		}
	}
}
