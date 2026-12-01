using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;

namespace EFT.UGUI;

public class TradersScreen : UIInputNode
{
	[CompilerGenerated]
	private sealed class _E818
	{
		internal _E6B4 _E000;

		internal Profile _E001;

		internal _E32E _E002;

		internal _E6A1 _E003;

		internal Action _E004;

		internal TradersScreen _E005;

		internal void _E000()
		{
			_E005._E2D4();
			_E005._toggles[0]._E000 = true;
			_E005.UI._E003(this._E000.LoadingStatusChanged, delegate
			{
				_E005._loader.SetActive(this._E000.Traders == null && this._E000.LoadingInProgress);
			});
			_E005.UI._E003(this._E000.TradersChanged, delegate
			{
				if (this._E000.Traders != null)
				{
					_E005._tradersList._E000(this._E000.Traders, this._E001, delegate(_E6A5 obj)
					{
						_E005.Close();
						_E005._traderScreensGroup._E000(obj, this._E001, this._E002, this._E003, this._E000, delegate
						{
							_E005._traderScreensGroup.Close();
							_E005._E001(this._E003, this._E000, this._E002, this._E001, this._E004);
						});
					});
				}
			});
		}

		internal void _E001(bool _E000)
		{
			_E005._loader.SetActive(this._E000.Traders == null && this._E000.LoadingInProgress);
		}

		internal void _E002(bool _E000)
		{
			if (this._E000.Traders == null)
			{
				return;
			}
			_E005._tradersList._E000(this._E000.Traders, this._E001, delegate(_E6A5 obj)
			{
				_E005.Close();
				_E005._traderScreensGroup._E000(obj, this._E001, this._E002, this._E003, this._E000, delegate
				{
					_E005._traderScreensGroup.Close();
					_E005._E001(this._E003, this._E000, this._E002, this._E001, this._E004);
				});
			});
		}

		internal void _E003(_E6A5 _E000)
		{
			_E005.Close();
			_E005._traderScreensGroup._E000(_E000, this._E001, this._E002, this._E003, this._E000, delegate
			{
				_E005._traderScreensGroup.Close();
				_E005._E001(this._E003, this._E000, this._E002, this._E001, this._E004);
			});
		}

		internal void _E004()
		{
			_E005._traderScreensGroup.Close();
			_E005._E001(this._E003, this._E000, this._E002, this._E001, this._E004);
		}
	}

	[SerializeField]
	private UIButtonSpawner _exitButton;

	[SerializeField]
	private UIAnimatedToggleSpawner[] _toggles;

	[SerializeField]
	private GameObject _loader;

	[SerializeField]
	private TradersList _tradersList;

	public TraderScreensGroup _traderScreensGroup;

	private new Action m__E000;

	private Action m__E001;

	[CompilerGenerated]
	private static UnityAction<bool> m__E002;

	private void Awake()
	{
		_exitButton.SpawnedObject.onClick.AddListener(delegate
		{
			this.m__E000();
		});
		UIAnimatedToggleSpawner[] toggles = _toggles;
		foreach (UIAnimatedToggleSpawner uIAnimatedToggleSpawner in toggles)
		{
			uIAnimatedToggleSpawner.SpawnedObject.onValueChanged.AddListener(delegate
			{
			});
		}
	}

	public new void _E000()
	{
		this.m__E000();
	}

	public void _E001(_E6A1 _E000, _E6B4 _E001, _E32E _E002, Profile _E003, Action _E004)
	{
		this.m__E000 = _E004;
		if ((_E001.Traders == null || _E001.Traders.TimeToUpdate) && !_E001.LoadingInProgress)
		{
			_E001._E265();
		}
		this.m__E001 = delegate
		{
			_E2D4();
			_toggles[0]._E000 = true;
			UI._E003(_E001.LoadingStatusChanged, delegate
			{
				_loader.SetActive(_E001.Traders == null && _E001.LoadingInProgress);
			});
			UI._E003(_E001.TradersChanged, delegate
			{
				if (_E001.Traders != null)
				{
					_tradersList._E000(_E001.Traders, _E003, delegate(_E6A5 obj)
					{
						Close();
						_traderScreensGroup._E000(obj, _E003, _E002, _E000, _E001, delegate
						{
							_traderScreensGroup.Close();
							this._E001(_E000, _E001, _E002, _E003, _E004);
						});
					});
				}
			});
		};
		this.m__E001();
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		if (command == ECommand.Escape)
		{
			this.m__E000();
			return ETranslateResult.BlockAll;
		}
		return ETranslateResult.Block;
	}

	protected override void TranslateAxes(ref float[] axes)
	{
		axes = null;
	}

	protected override ECursorResult ShouldLockCursor()
	{
		return ECursorResult.ShowCursor;
	}

	public override void _E2B7()
	{
		base._E2B7();
		this.m__E001();
	}

	public override void Close()
	{
		if (_tradersList.gameObject.activeSelf)
		{
			_tradersList.Close();
		}
		base.Close();
	}

	[CompilerGenerated]
	private void _E002()
	{
		this.m__E000();
	}

	[CompilerGenerated]
	private static void _E003(bool _E000)
	{
	}
}
