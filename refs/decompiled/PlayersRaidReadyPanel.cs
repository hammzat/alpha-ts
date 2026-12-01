using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.UGUI;
using UnityEngine;
using UnityEngine.UI;

public class PlayersRaidReadyPanel : UIElement
{
	[CompilerGenerated]
	private sealed class _E7C5
	{
		internal string _E000;

		internal bool _E000(_E7CD _E000)
		{
			return _E000._id == this._E000;
		}
	}

	[CompilerGenerated]
	private sealed class _E7C6
	{
		internal Action _E000;

		internal Action _E001;

		internal PlayersRaidReadyPanel _E002;

		internal void _E000()
		{
			this._E000();
			_E002._messageWindow._E003();
		}

		internal void _E001()
		{
			if (this._E001 != null)
			{
				this._E001();
			}
			_E002._messageWindow._E003();
		}
	}

	[CompilerGenerated]
	private sealed class _E7C7
	{
		internal string _E000;

		internal void _E000(string _E000)
		{
			if (string.IsNullOrEmpty(_E000))
			{
				Debug.Log(_E914._E000(84069) + this._E000);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _E7C8
	{
		internal string _E000;

		internal void _E000(string _E000)
		{
			if (string.IsNullOrEmpty(_E000))
			{
				Debug.Log(_E914._E000(84038) + this._E000);
			}
		}
	}

	[CompilerGenerated]
	private sealed class _E7C9
	{
		internal string _E000;

		internal PlayersRaidReadyPanel _E001;

		private static Func<_E7CD, string> m__E002;

		internal bool _E000(_E187._E18A _E000)
		{
			return !this._E001.m__E001.GroupPlayers.Select((_E7CD obj) => obj._id).Contains(this._E001.m__E003);
		}

		internal void _E001()
		{
			this._E001._E007(this._E000);
		}

		internal void _E002()
		{
			this._E001._E008(this._E000);
		}

		internal bool _E003(KeyValuePair<string, RaidReadyPlayerPanel> _E000)
		{
			return _E000.Key != this._E001.m__E003;
		}

		private static string _E004(_E7CD _E000)
		{
			return _E000._id;
		}
	}

	private new const float m__E000 = 3f;

	[SerializeField]
	private Button _updateListButton;

	[SerializeField]
	private RaidReadyList _raidReadyList;

	[SerializeField]
	private GroupPlayersList _groupPlayersList;

	[SerializeField]
	private InputField _inputField;

	[SerializeField]
	private RaidPlayerContextMenu _contextMenu;

	[SerializeField]
	private MessageWindow _messageWindow;

	private new _E6A1 m__E001;

	private string m__E002;

	private string m__E003;

	private DateTime m__E004;

	private Action<_E187._E18B> m__E005;

	private Action<EMatchingType> m__E006;

	[CompilerGenerated]
	private string m__E007;

	[CompilerGenerated]
	private static Func<KeyValuePair<string, RaidReadyPlayerPanel>, bool> m__E008;

	[CompilerGenerated]
	private static _E8D5 m__E009;

	[CompilerGenerated]
	private static Func<KeyValuePair<string, RaidReadyPlayerPanel>, bool> m__E00A;

	[CompilerGenerated]
	private static Func<_E187._E18A, string> m__E00B;

	public string GroupId
	{
		[CompilerGenerated]
		get
		{
			return this.m__E007;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E007 = value;
		}
	}

	private void Awake()
	{
		_inputField.onValueChanged.AddListener(_E005);
		_updateListButton.onClick.AddListener(_E003);
	}

	public void _E000(_E6A1 _E000, string _E001, string _E002, Action<EMatchingType> _E003, Action<_E187._E18B> _E004)
	{
		base._E000();
		this.m__E001 = _E000;
		this.m__E002 = _E002;
		this.m__E003 = _E001;
		this.m__E005 = _E004;
		this.m__E006 = _E003;
		GroupId = string.Empty;
		this._E003();
		_raidReadyList._E000(this.m__E001.RaidReadyPlayers, _E001);
		_groupPlayersList._E000(this.m__E001.GroupPlayers, this.m__E001.Groups, _E001);
	}

	private void Update()
	{
		_E002();
	}

	public void _E001(_E7CD _E000, Vector2 _E001)
	{
		_contextMenu._E000(_E001, this, this.m__E001, this.m__E002, this.m__E003, _E000);
	}

	private void _E002()
	{
		if (this.m__E001 != null)
		{
			DateTime utcNow = DateTime.UtcNow;
			DateTime dateTime = this.m__E004.AddSeconds(3.0);
			if (!(utcNow < dateTime) && !(utcNow == this.m__E004))
			{
				_E003();
			}
		}
	}

	private void _E003()
	{
		this.m__E004 = DateTime.UtcNow;
		this.m__E001._E274(this.m__E002, delegate
		{
			bool flag = false;
			string text = string.Empty;
			string text2 = string.Empty;
			foreach (_E187._E18A item in this.m__E001.RaidStatus.invite.Where((_E187._E18A obj2) => !this.m__E001.GroupPlayers.Select((_E7CD obj3) => obj3._id).Contains(this.m__E003)))
			{
				if (item.to == this.m__E003)
				{
					text2 = item.profile.Info.Nickname;
					text = item.from;
					flag = true;
					break;
				}
			}
			string text3 = _E914._E000(84915)._E000();
			if (flag)
			{
				if (!_messageWindow.isActiveAndEnabled)
				{
					_E006(text2 + _E914._E000(24357) + text3, delegate
					{
						_E007(text);
					}, delegate
					{
						_E008(text);
					});
				}
			}
			else if (_messageWindow.isActiveAndEnabled && _messageWindow.Description.Contains(text3))
			{
				PreloaderUI._E006(_E914._E000(84891)._E000());
				_messageWindow._E003();
			}
			foreach (KeyValuePair<string, RaidReadyPlayerPanel> item2 in from keyValuePair in _raidReadyList.PlayerPanels
				where keyValuePair.Value != null
				where keyValuePair.Key != this.m__E003
				select keyValuePair)
			{
				item2.Value._E002(this.m__E001.RaidStatus.invite.Select((_E187._E18A obj2) => obj2.to).Contains(item2.Key));
			}
			_E187._E18B obj = _E7CA._E000(this.m__E001, this.m__E003);
			GroupId = obj._id;
			if (obj.status == _E914._E000(84094) && obj.owner != this.m__E003)
			{
				this.m__E005(obj);
			}
			if (string.IsNullOrEmpty(obj._id))
			{
				this.m__E006(EMatchingType.Single);
			}
			else if (obj.owner == this.m__E003)
			{
				this.m__E006(EMatchingType.GroupLeader);
			}
			else if (obj.owner != this.m__E003)
			{
				this.m__E006(EMatchingType.GroupPlayer);
			}
		});
	}

	private string _E004(string _E000)
	{
		_E7CD obj = this.m__E001.RaidReadyPlayers.FirstOrDefault((_E7CD obj2) => obj2._id == _E000);
		return (obj == null) ? string.Empty : obj.Info.Nickname;
	}

	private void _E005(string _E000)
	{
		foreach (KeyValuePair<string, RaidReadyPlayerPanel> item in _raidReadyList.PlayerPanels.Where((KeyValuePair<string, RaidReadyPlayerPanel> keyValuePair) => keyValuePair.Value != null))
		{
			if (_E004(item.Key).IndexOf(_E000, StringComparison.OrdinalIgnoreCase) >= 0)
			{
				item.Value._E000();
			}
			else
			{
				item.Value._E001();
			}
		}
	}

	public void _E006(string _E000, Action _E001, Action _E002 = null)
	{
		if (_messageWindow.isActiveAndEnabled)
		{
			_messageWindow._E003();
		}
		_messageWindow._E000(new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f), _E914._E000(47062)._E000(), _E000, delegate
		{
			_E001();
			_messageWindow._E003();
		}, delegate
		{
			if (_E002 != null)
			{
				_E002();
			}
			_messageWindow._E003();
		}, 0f);
	}

	private void _E007(string _E000)
	{
		this.m__E001._E26B(_E000, delegate(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				Debug.Log(_E914._E000(84069) + _E000);
			}
		});
	}

	private void _E008(string _E000)
	{
		this.m__E001._E26C(_E000, delegate(string value)
		{
			if (string.IsNullOrEmpty(value))
			{
				Debug.Log(_E914._E000(84038) + _E000);
			}
		});
	}

	private void OnApplicationQuit()
	{
		Close();
	}

	public override void Close()
	{
		_raidReadyList.Close();
		_groupPlayersList.Close();
		_contextMenu.Close();
		base.Close();
	}

	public void _E009()
	{
		if (this.m__E001 != null)
		{
			this.m__E001._E270(delegate
			{
			});
		}
	}

	[CompilerGenerated]
	private void _E00A(string _E000)
	{
		bool flag = false;
		string text = string.Empty;
		string text2 = string.Empty;
		foreach (_E187._E18A item in this.m__E001.RaidStatus.invite.Where((_E187._E18A obj2) => !this.m__E001.GroupPlayers.Select((_E7CD obj3) => obj3._id).Contains(this.m__E003)))
		{
			if (item.to == this.m__E003)
			{
				text2 = item.profile.Info.Nickname;
				text = item.from;
				flag = true;
				break;
			}
		}
		string text3 = _E914._E000(84915)._E000();
		if (flag)
		{
			if (!_messageWindow.isActiveAndEnabled)
			{
				_E006(text2 + _E914._E000(24357) + text3, delegate
				{
					_E007(text);
				}, delegate
				{
					_E008(text);
				});
			}
		}
		else if (_messageWindow.isActiveAndEnabled && _messageWindow.Description.Contains(text3))
		{
			PreloaderUI._E006(_E914._E000(84891)._E000());
			_messageWindow._E003();
		}
		foreach (KeyValuePair<string, RaidReadyPlayerPanel> item2 in from keyValuePair in _raidReadyList.PlayerPanels
			where keyValuePair.Value != null
			where keyValuePair.Key != this.m__E003
			select keyValuePair)
		{
			item2.Value._E002(this.m__E001.RaidStatus.invite.Select((_E187._E18A obj2) => obj2.to).Contains(item2.Key));
		}
		_E187._E18B obj = _E7CA._E000(this.m__E001, this.m__E003);
		GroupId = obj._id;
		if (obj.status == _E914._E000(84094) && obj.owner != this.m__E003)
		{
			this.m__E005(obj);
		}
		if (string.IsNullOrEmpty(obj._id))
		{
			this.m__E006(EMatchingType.Single);
		}
		else if (obj.owner == this.m__E003)
		{
			this.m__E006(EMatchingType.GroupLeader);
		}
		else if (obj.owner != this.m__E003)
		{
			this.m__E006(EMatchingType.GroupPlayer);
		}
	}

	[CompilerGenerated]
	private static bool _E00B(KeyValuePair<string, RaidReadyPlayerPanel> _E000)
	{
		return _E000.Value != null;
	}

	[CompilerGenerated]
	private static void _E00C(string _E000)
	{
	}

	[CompilerGenerated]
	private static bool _E00D(KeyValuePair<string, RaidReadyPlayerPanel> _E000)
	{
		return _E000.Value != null;
	}

	[CompilerGenerated]
	private static string _E00E(_E187._E18A _E000)
	{
		return _E000.to;
	}
}
