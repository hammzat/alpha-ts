using System;
using System.Runtime.CompilerServices;
using EFT;
using UnityEngine;
using UnityEngine.UI;

public class TradersList : UIElement
{
	[CompilerGenerated]
	private sealed class _E816
	{
		private sealed class _E817
		{
			internal _E6A5 _E000;

			internal _E816 _E001;

			internal void _E000()
			{
				_E001._E002(this._E000);
			}
		}

		internal _E67E._E690 _E000;

		internal Profile _E001;

		internal Action<_E6A5> _E002;

		internal TradersList _E003;

		internal void _E000(bool _E000)
		{
			_E003._noTradersText.gameObject.SetActive(this._E000.Count == 0);
		}

		internal void _E001(_E6A5 _E000, TraderPanel _E001)
		{
			_E001._E000(this._E001, _E000, _E003._tooltip, delegate
			{
				_E002(_E000);
			});
		}
	}

	[SerializeField]
	private RectTransform _tradersContainer;

	[SerializeField]
	private TraderTooltip _tooltip;

	[SerializeField]
	private TraderPanel _traderPanelTemplate;

	[SerializeField]
	private Text _noTradersText;

	public void _E000(_E67E._E690 _E000, Profile _E001, Action<_E6A5> _E002)
	{
		base._E000();
		UI._E003(_E000.OnItemsChanged, delegate
		{
			_noTradersText.gameObject.SetActive(_E000.Count == 0);
		});
		UI._E000(new _E824<_E6A5, TraderPanel>(_E000, _traderPanelTemplate, _tradersContainer, delegate(_E6A5 obj, TraderPanel traderPanel)
		{
			traderPanel._E000(_E001, obj, _tooltip, delegate
			{
				_E002(obj);
			});
		}));
	}
}
