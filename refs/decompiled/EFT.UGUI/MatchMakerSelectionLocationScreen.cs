using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class MatchMakerSelectionLocationScreen : UIScreen
{
	[CompilerGenerated]
	private sealed class _E7D0
	{
		private sealed class _E7D1
		{
			private sealed class _E7D2
			{
				internal _E18C._E18D _E000;

				internal _E7D0 _E001;

				internal _E7D1 _E002;

				internal void _E000()
				{
					GameSettings.Instance.Local._E000(this._E000.Id);
					if (this._E000.Id == _E914._E000(60923))
					{
						_E001._E004._conditions._E000(new DateTime(2016, 8, 4, 15, 28, 0), EWeatherType.ClearDay);
					}
					else if (this._E000.Id == _E914._E000(85878) || this._E000.Id == _E914._E000(85887) || this._E000.Id == _E914._E000(85863))
					{
						_E001._E004._conditions._E001(_E001._E002, _E5DE._E000(_E001._E003));
					}
					else
					{
						_E001._E004._conditions._E001(null, EWeatherType.None);
					}
					_E001._E004.SelectedLocation = this._E000;
					_E001._E004._infoPanel._E000(this._E000, _E001._E004._E004.Info.Level);
				}
			}

			internal float _E000;

			internal _E7D0 _E001;

			internal void _E000(_E18C._E18D _E000, LocationButton _E001)
			{
				_E7D0 obj = this._E001;
				_E001._E000(_E000, this._E000, _E000 == this._E001._E000, this._E001._E004._E004.Info.Level, _E004: false, _E005: false, delegate
				{
					GameSettings.Instance.Local._E000(_E000.Id);
					if (_E000.Id == _E914._E000(60923))
					{
						obj._E004._conditions._E000(new DateTime(2016, 8, 4, 15, 28, 0), EWeatherType.ClearDay);
					}
					else if (_E000.Id == _E914._E000(85878) || _E000.Id == _E914._E000(85887) || _E000.Id == _E914._E000(85863))
					{
						obj._E004._conditions._E001(obj._E002, _E5DE._E000(obj._E003));
					}
					else
					{
						obj._E004._conditions._E001(null, EWeatherType.None);
					}
					obj._E004.SelectedLocation = _E000;
					obj._E004._infoPanel._E000(_E000, obj._E004._E004.Info.Level);
				});
			}

			internal _E912<_E18C._E18D, _E18C._E18D> _E001(_E18C._E194 _E000)
			{
				return new _E912<_E18C._E18D, _E18C._E18D>(this._E001._E001.locations[_E000.Source.Substring(_E914._E000(12007).Length)], this._E001._E001.locations[_E000.Destination.Substring(_E914._E000(12007).Length)]);
			}

			internal void _E002(_E912<_E18C._E18D, _E18C._E18D> _E000, LocationPath _E001)
			{
				_E001._E000(_E000.Source, _E000.Destination, this._E000);
			}
		}

		internal _E18C._E18D _E000;

		internal _E18C _E001;

		internal _E6A1 _E002;

		internal _E5DC _E003;

		internal MatchMakerSelectionLocationScreen _E004;

		private static Func<_E18C._E18D, bool> _E005;

		private static Func<_E912<_E18C._E18D, _E18C._E18D>, bool> _E006;

		internal void _E000()
		{
			this._E004.m__E000();
		}

		internal void _E001()
		{
			this._E004._E001();
		}

		internal void _E002()
		{
			this._E004._E2D4();
			this._E004.SelectedLocation = this._E000;
			this._E004._infoPanel.gameObject.SetActive(this._E004.SelectedLocation != null);
			this._E004._acceptButton.gameObject.SetActive(this._E004.SelectedLocation != null);
			if (this._E004.SelectedLocation == null)
			{
				this._E004._conditions._E001(null, EWeatherType.None);
			}
			float num = this._E004._mapTransform.rect.size.x / 799f;
			this._E004.UI._E006(this._E001.locations.Values.Where((_E18C._E18D _E000) => _E000.Enabled), this._E004._locationButtonTemplate, this._E004._locationButtonsContainer, delegate(_E18C._E18D _E000, LocationButton _E001)
			{
				_E7D0 obj = this;
				_E001._E000(_E000, num, _E000 == this._E000, this._E004._E004.Info.Level, _E004: false, _E005: false, delegate
				{
					GameSettings.Instance.Local._E000(_E000.Id);
					if (_E000.Id == _E914._E000(60923))
					{
						obj._E004._conditions._E000(new DateTime(2016, 8, 4, 15, 28, 0), EWeatherType.ClearDay);
					}
					else if (_E000.Id == _E914._E000(85878) || _E000.Id == _E914._E000(85887) || _E000.Id == _E914._E000(85863))
					{
						obj._E004._conditions._E001(obj._E002, _E5DE._E000(obj._E003));
					}
					else
					{
						obj._E004._conditions._E001(null, EWeatherType.None);
					}
					obj._E004.SelectedLocation = _E000;
					obj._E004._infoPanel._E000(_E000, obj._E004._E004.Info.Level);
				});
			});
			IEnumerable<_E912<_E18C._E18D, _E18C._E18D>> source = this._E001.paths.Select((_E18C._E194 _E000) => new _E912<_E18C._E18D, _E18C._E18D>(this._E001.locations[_E000.Source.Substring(_E914._E000(12007).Length)], this._E001.locations[_E000.Destination.Substring(_E914._E000(12007).Length)]));
			this._E004.UI._E006(source.Where((_E912<_E18C._E18D, _E18C._E18D> _E000) => _E000.Source.Enabled && _E000.Destination.Enabled), this._E004._locationPathTemplate, this._E004._locationButtonsContainer, delegate(_E912<_E18C._E18D, _E18C._E18D> _E000, LocationPath _E001)
			{
				_E001._E000(_E000.Source, _E000.Destination, num);
			});
		}

		private static bool _E003(_E18C._E18D _E000)
		{
			return _E000.Enabled;
		}

		private static bool _E004(_E912<_E18C._E18D, _E18C._E18D> _E000)
		{
			return _E000.Source.Enabled && _E000.Destination.Enabled;
		}
	}

	[SerializeField]
	private UIButtonSpawner _acceptButton;

	[SerializeField]
	private UIButtonSpawner _backButton;

	[SerializeField]
	private LocationInfoPanel _infoPanel;

	[SerializeField]
	private LocationButton _locationButtonTemplate;

	[SerializeField]
	private Transform _locationButtonsContainer;

	[SerializeField]
	private LocationConditionsPanel _conditions;

	[SerializeField]
	private Image _map;

	[SerializeField]
	private LocationPath _locationPathTemplate;

	[SerializeField]
	private Toggle _pmPhase;

	[SerializeField]
	private Toggle _amPhase;

	[SerializeField]
	private RectTransform _mapTransform;

	private new Action m__E000;

	private Action _E001;

	private Action _E002;

	private _E18C._E18D[] _E003;

	public _E18C._E18D _selectedLocation;

	private Profile _E004;

	public _E18C._E18D SelectedLocation
	{
		get
		{
			return _selectedLocation;
		}
		private set
		{
			_selectedLocation = value;
			_acceptButton.gameObject.SetActive(value == null || (!value.Locked && _E004.Info.Level >= _selectedLocation.RequiredPlayerLevel));
		}
	}

	public bool IsPm => _pmPhase.isOn;

	public void _E000(_E6A1 _E000, _E18C._E18D _E001, Action _E002, Action _E003)
	{
		_E004 = _E000.Profile;
		_E5DC weather = _E000.Weather;
		_E18C locationSettings = _E000.LocationSettings;
		this.m__E000 = _E002;
		this._E001 = _E003;
		_acceptButton.SpawnedObject.onClick.AddListener(delegate
		{
			this.m__E000();
		});
		_backButton.SpawnedObject.onClick.AddListener(delegate
		{
			this._E001();
		});
		this._E002 = delegate
		{
			_E2D4();
			SelectedLocation = _E001;
			_infoPanel.gameObject.SetActive(SelectedLocation != null);
			_acceptButton.gameObject.SetActive(SelectedLocation != null);
			if (SelectedLocation == null)
			{
				_conditions._E001(null, EWeatherType.None);
			}
			float num = _mapTransform.rect.size.x / 799f;
			UI._E006(locationSettings.locations.Values.Where((_E18C._E18D obj) => obj.Enabled), _locationButtonTemplate, _locationButtonsContainer, delegate(_E18C._E18D obj, LocationButton locationButton)
			{
				locationButton._E000(obj, num, obj == _E001, _E004.Info.Level, _E004: false, _E005: false, delegate
				{
					GameSettings.Instance.Local._E000(obj.Id);
					if (obj.Id == _E914._E000(60923))
					{
						_conditions._E000(new DateTime(2016, 8, 4, 15, 28, 0), EWeatherType.ClearDay);
					}
					else if (obj.Id == _E914._E000(85878) || obj.Id == _E914._E000(85887) || obj.Id == _E914._E000(85863))
					{
						_conditions._E001(_E000, _E5DE._E000(weather));
					}
					else
					{
						_conditions._E001(null, EWeatherType.None);
					}
					SelectedLocation = obj;
					_infoPanel._E000(obj, _E004.Info.Level);
				});
			});
			IEnumerable<_E912<_E18C._E18D, _E18C._E18D>> source = locationSettings.paths.Select((_E18C._E194 obj) => new _E912<_E18C._E18D, _E18C._E18D>(locationSettings.locations[obj.Source.Substring(_E914._E000(12007).Length)], locationSettings.locations[obj.Destination.Substring(_E914._E000(12007).Length)]));
			UI._E006(source.Where((_E912<_E18C._E18D, _E18C._E18D> obj) => obj.Source.Enabled && obj.Destination.Enabled), _locationPathTemplate, _locationButtonsContainer, delegate(_E912<_E18C._E18D, _E18C._E18D> obj, LocationPath locationPath)
			{
				locationPath._E000(obj.Source, obj.Destination, num);
			});
		};
		this._E002();
	}

	public override void Close()
	{
		base.Close();
		_acceptButton.SpawnedObject.onClick.RemoveAllListeners();
		_backButton.SpawnedObject.onClick.RemoveAllListeners();
	}

	public override void _E2B7()
	{
		base._E2B7();
		_E002();
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		if (command == ECommand.Escape)
		{
			_E001();
			return ETranslateResult.BlockAll;
		}
		return ETranslateResult.Block;
	}
}
