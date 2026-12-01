using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class RaidReadyList : UIElement
{
	[CompilerGenerated]
	private sealed class _E7CE
	{
		internal string _E000;

		internal RaidReadyList _E001;

		internal void _E000(_E7CD _E000, RaidReadyPlayerPanel _E001)
		{
			_E001._E000(_E000, this._E000);
			if (_E000._id == this._E000)
			{
				_E001.transform.SetAsFirstSibling();
			}
			if (this._E001.PlayerPanels.ContainsKey(_E000._id))
			{
				this._E001.PlayerPanels.Remove(_E000._id);
			}
			this._E001.PlayerPanels.Add(_E000._id, _E001);
		}
	}

	[SerializeField]
	private RectTransform _grouReadyPlayersContainer;

	[SerializeField]
	private RaidReadyPlayerPanel _playerPanelTemplate;

	public Dictionary<string, RaidReadyPlayerPanel> PlayerPanels = new Dictionary<string, RaidReadyPlayerPanel>();

	public void _E000(_E81F<_E7CD> _E000, string _E001)
	{
		base._E000();
		UI._E000(new _E824<_E7CD, RaidReadyPlayerPanel>(_E000, _playerPanelTemplate, _grouReadyPlayersContainer, delegate(_E7CD obj, RaidReadyPlayerPanel raidReadyPlayerPanel)
		{
			raidReadyPlayerPanel._E000(obj, _E001);
			if (obj._id == _E001)
			{
				raidReadyPlayerPanel.transform.SetAsFirstSibling();
			}
			if (PlayerPanels.ContainsKey(obj._id))
			{
				PlayerPanels.Remove(obj._id);
			}
			PlayerPanels.Add(obj._id, raidReadyPlayerPanel);
		}));
	}
}
