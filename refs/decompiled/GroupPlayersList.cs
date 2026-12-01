using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class GroupPlayersList : UIElement
{
	[CompilerGenerated]
	private sealed class _E7C1
	{
		private sealed class _E7C2
		{
			internal _E7CD _E000;

			internal _E7C1 _E001;

			internal bool _E000(_E7C3 _E000)
			{
				return _E000.Players.Any((_E7CD obj) => obj._id == this._E000._id);
			}

			internal bool _E001(_E7CD _E000)
			{
				return _E000._id == this._E000._id;
			}
		}

		internal _E81F<_E7CD> _E000;

		internal string _E001;

		internal List<_E7C3> _E002;

		internal GroupPlayersList _E003;

		internal void _E000(bool _E000)
		{
			_E003._groupMembersCountLabel.text = this._E000.Count.ToString();
		}

		internal void _E001(_E7CD _E000, GroupPlayerPanel _E001)
		{
			if (_E000._id == this._E001)
			{
				_E001.transform.SetAsFirstSibling();
			}
			_E001._E000(_E000, this._E001, _E002.FirstOrDefault((_E7C3 obj) => obj.Players.Any((_E7CD obj2) => obj2._id == _E000._id)));
		}
	}

	[SerializeField]
	private RectTransform _groupPlayersContainer;

	[SerializeField]
	private GroupPlayerPanel _groupPlayerPanelTemplate;

	[SerializeField]
	private Text _groupMembersCountLabel;

	public void _E000(_E81F<_E7CD> _E000, List<_E7C3> _E001, string _E002)
	{
		base._E000();
		UI._E003(_E000.OnItemsChanged, delegate
		{
			_groupMembersCountLabel.text = _E000.Count.ToString();
		});
		UI._E000(new _E824<_E7CD, GroupPlayerPanel>(_E000, _groupPlayerPanelTemplate, _groupPlayersContainer, delegate(_E7CD obj, GroupPlayerPanel groupPlayerPanel)
		{
			if (obj._id == _E002)
			{
				groupPlayerPanel.transform.SetAsFirstSibling();
			}
			groupPlayerPanel._E000(obj, _E002, _E001.FirstOrDefault((_E7C3 obj2) => obj2.Players.Any((_E7CD obj3) => obj3._id == obj._id)));
		}));
	}
}
