using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.UGUI.DragAndDrop;
using UnityEngine;

public class RaidPlayerContextMenu : UIElement
{
	[CompilerGenerated]
	private sealed class _E78F
	{
		internal PlayersRaidReadyPanel _E000;
	}

	[CompilerGenerated]
	private sealed class _E790
	{
		internal ERaidPlayerButton _E000;

		internal Action _E001;

		internal _E78F _E002;

		internal void _E000()
		{
			if (this._E000 == ERaidPlayerButton.LeaveGroup || this._E000 == ERaidPlayerButton.DisbandGroup || this._E000 == ERaidPlayerButton.RemovePlayer || this._E000 == ERaidPlayerButton.TransferLeadership)
			{
				_E002._E000._E006(string.Concat(this._E000, _E914._E000(45147))._E000(), _E001);
			}
			else
			{
				_E001();
			}
		}
	}

	[CompilerGenerated]
	private sealed class _E791
	{
		internal ERaidPlayerButton _E000;

		internal bool _E000(KeyValuePair<ContextMenuButton, ERaidPlayerButton> _E000)
		{
			return _E000.Value == this._E000;
		}
	}

	[SerializeField]
	private RectTransform _placeholder;

	[SerializeField]
	private RectTransform _buttonsContainer;

	[SerializeField]
	private ContextMenuButton _buttonTemplate;

	private new readonly Dictionary<ContextMenuButton, ERaidPlayerButton> m__E000 = new Dictionary<ContextMenuButton, ERaidPlayerButton>();

	private new _E7CA m__E001;

	public void _E000(Vector2 _E000, PlayersRaidReadyPanel _E001, _E6A1 _E002, string _E003, string _E004, _E7CD _E005)
	{
		base.gameObject.SetActive(value: true);
		this._E003();
		base.transform.localPosition = _E000;
		this._E005();
		ERaidPlayerButton[] array = (ERaidPlayerButton[])Enum.GetValues(typeof(ERaidPlayerButton));
		this.m__E001 = new _E7CA(_E002, _E003, _E004, _E005);
		for (int i = 0; i < array.Length; i++)
		{
			int num = i;
			ERaidPlayerButton eRaidPlayerButton = array[num];
			Action action = this.m__E001.InfoInteractions[eRaidPlayerButton];
			this._E001(eRaidPlayerButton.ToString(), delegate
			{
				if (eRaidPlayerButton == ERaidPlayerButton.LeaveGroup || eRaidPlayerButton == ERaidPlayerButton.DisbandGroup || eRaidPlayerButton == ERaidPlayerButton.RemovePlayer || eRaidPlayerButton == ERaidPlayerButton.TransferLeadership)
				{
					_E001._E006(string.Concat(eRaidPlayerButton, _E914._E000(45147))._E000(), action);
				}
				else
				{
					action();
				}
			}, array[num]);
		}
		this.m__E001._E00E(this._E002);
	}

	public void _E001(string _E000, Action _E001, ERaidPlayerButton _E002)
	{
		ContextMenuButton contextMenuButton = UnityEngine.Object.Instantiate(_buttonTemplate);
		contextMenuButton.gameObject.SetActive(value: true);
		contextMenuButton.transform.SetParent(_buttonsContainer, worldPositionStays: false);
		contextMenuButton._E000(_E000, null, _E001, _E003: false);
		this.m__E000.Add(contextMenuButton, _E002);
	}

	private void _E002(ERaidPlayerButton _E000, bool _E001)
	{
		KeyValuePair<ContextMenuButton, ERaidPlayerButton> keyValuePair = this.m__E000.FirstOrDefault((KeyValuePair<ContextMenuButton, ERaidPlayerButton> keyValuePair2) => keyValuePair2.Value == _E000);
		if (keyValuePair.Key != null)
		{
			keyValuePair.Key.gameObject.SetActive(_E001);
		}
	}

	private void Update()
	{
		if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1) || Input.GetMouseButtonUp(2))
		{
			_E004();
		}
	}

	private void _E003()
	{
		foreach (KeyValuePair<ContextMenuButton, ERaidPlayerButton> item in this.m__E000)
		{
			UnityEngine.Object.DestroyImmediate(item.Key.gameObject);
		}
		this.m__E000.Clear();
	}

	public void _E004()
	{
		if (this.m__E001 != null)
		{
			this.m__E001._E00F();
		}
		base.gameObject.SetActive(value: false);
	}

	private void _E005()
	{
		StaticManager.Instance._E001(0f, delegate
		{
			base.transform._E004(_placeholder);
		});
	}

	[CompilerGenerated]
	private void _E006()
	{
		base.transform._E004(_placeholder);
	}
}
