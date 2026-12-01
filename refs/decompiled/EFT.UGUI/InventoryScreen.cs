using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.WeaponPreview;
using EFT.InventoryLogic;
using EFT.UGUI.DragAndDrop;
using EFT.UGUI.WeaponModding;
using UnityEngine;

namespace EFT.UGUI;

public sealed class InventoryScreen : UIScreen, _E7BA
{
	public enum EInventoryTab
	{
		Unchanged,
		Overall,
		Gear,
		Health,
		Skills,
		Map,
		Notes
	}

	[CompilerGenerated]
	private sealed class _E7BB<_E000> where _E000 : Window
	{
		internal _E000 _E000;

		internal InventoryScreen _E001;

		internal void _E000()
		{
			this._E000._E2BA();
			_E001.m__E000.Remove(this._E000);
		}
	}

	[CompilerGenerated]
	private sealed class _E7BC
	{
		internal Action _E000;

		internal InventoryScreen _E001;

		internal void _E000()
		{
			this._E000();
			this._E001._messageWindow._E003();
		}

		internal void _E001()
		{
			this._E001._messageWindow._E003();
		}
	}

	[CompilerGenerated]
	private sealed class _E7BD
	{
		internal WeaponPreview _E000;

		internal InventoryScreen _E001;

		internal void _E000(InfoWindow _E000)
		{
			_E001.m__E006.Add(this._E000);
			this._E000.gameObject.SetActive(value: false);
			_E001.m__E004.Remove(_E000);
			UnityEngine.Object.Destroy(_E000.gameObject);
		}
	}

	[CompilerGenerated]
	private sealed class _E7BE
	{
		internal WeaponPreview _E000;

		internal InventoryScreen _E001;

		internal void _E000(RepairInfoWindow _E000)
		{
			_E001.m__E006.Add(this._E000);
			this._E000.gameObject.SetActive(value: false);
			_E001.m__E005.Remove(_E000);
			UnityEngine.Object.Destroy(_E000.gameObject);
		}
	}

	[CompilerGenerated]
	private sealed class _E7BF
	{
		internal _E494 _E000;

		internal Profile _E001;

		internal _E32E _E002;

		internal _E8D5 _E003;

		internal _E284[] _E004;

		internal EIngameStatus _E005;

		internal _E6A1 _E006;

		internal InventoryScreen _E007;

		internal void _E000(EInventoryTab _E000)
		{
			_E007._E2D4();
			if (_E007._playBackpackSounds)
			{
				_E049<GUISounds>.Instance._E005(new ResourceKey
				{
					path = _E914._E000(84684)
				});
			}
			_E007.m__E00B = this._E000;
			_E007.m__E00D = this._E001;
			_E007.m__E00A = this._E002;
			_E007.m__E009 = this._E003;
			_E007.m__E00C = this._E004;
			_E007._E00E = this._E005;
			_E007._E00F = this._E006;
			if (_E007._E00F != null && (_E007._E00F.Traders == null || _E007._E00F.Traders.TimeToUpdate) && !_E007._E00F.LoadingInProgress)
			{
				_E007._E00F._E265();
			}
			_E049<SplitDialog>._E000(_E007._splitDialog);
			_E007.m__E002._E001(_E007._overallTab, _E007._overallScreen, delegate(OverallScreen overallScreen)
			{
				overallScreen._E000(this._E001, _E007.m__E009);
			});
			_E007.m__E002._E001(_E007._gearTab, _E007._itemsPanel, delegate(ItemsPanel itemsPanel)
			{
				itemsPanel._E000(ItemsPanel.EItemsTab.Gear, this._E002.Inventory, this._E002, this._E004, _E007.m__E00A, this._E000, _E007, this._E001.Skills);
			});
			_E007.m__E002._E001(_E007._healthTab, _E007._itemsPanel, delegate(ItemsPanel itemsPanel)
			{
				itemsPanel._E000(ItemsPanel.EItemsTab.Health, this._E002.Inventory, this._E002, this._E004, _E007.m__E00A, this._E000, _E007, this._E001.Skills);
			});
			_E007.m__E002._E001(_E007._skillsTab, _E007._skillsAndMasteringScreen, delegate(SkillsAndMasteringScreen skillsAndMasteringScreen)
			{
				skillsAndMasteringScreen._E000(this._E001, _E007.m__E00A);
			});
			_E007.m__E002._E001(_E007._mapTab, _E007._mapScreen, delegate(MapScreen mapScreen)
			{
				mapScreen._E000(this._E002, this._E004, _E007.ContextMenu);
			});
			_E007.m__E002._E001(_E007._notesTab, _E007._notesScreen, delegate(NotesScreen notesScreen)
			{
				notesScreen.Show(this._E002, this._E001.Notes, _E007.m__E009);
			});
			_E007.m__E002._E002((_E000 != EInventoryTab.Unchanged) ? _E007.m__E003[_E000] : null);
		}

		internal void _E001(OverallScreen _E000)
		{
			_E000._E000(this._E001, _E007.m__E009);
		}

		internal void _E002(ItemsPanel _E000)
		{
			_E000._E000(ItemsPanel.EItemsTab.Gear, this._E002.Inventory, this._E002, this._E004, _E007.m__E00A, this._E000, _E007, this._E001.Skills);
		}

		internal void _E003(ItemsPanel _E000)
		{
			_E000._E000(ItemsPanel.EItemsTab.Health, this._E002.Inventory, this._E002, this._E004, _E007.m__E00A, this._E000, _E007, this._E001.Skills);
		}

		internal void _E004(SkillsAndMasteringScreen _E000)
		{
			_E000._E000(this._E001, _E007.m__E00A);
		}

		internal void _E005(MapScreen _E000)
		{
			_E000._E000(this._E002, this._E004, _E007.ContextMenu);
		}

		internal void _E006(NotesScreen _E000)
		{
			_E000.Show(this._E002, this._E001.Notes, _E007.m__E009);
		}
	}

	[SerializeField]
	private UIButtonSpawner _backButton;

	[SerializeField]
	private Tab _overallTab;

	[SerializeField]
	private Tab _gearTab;

	[SerializeField]
	private Tab _healthTab;

	[SerializeField]
	private Tab _skillsTab;

	[SerializeField]
	private Tab _mapTab;

	[SerializeField]
	private Tab _notesTab;

	[SerializeField]
	private ItemsPanel _itemsPanel;

	[SerializeField]
	private MapScreen _mapScreen;

	[SerializeField]
	private NotesScreen _notesScreen;

	[SerializeField]
	private SkillsAndMasteringScreen _skillsAndMasteringScreen;

	[SerializeField]
	private OverallScreen _overallScreen;

	[SerializeField]
	private InfoWindow _infoWindowTemplate;

	[SerializeField]
	private RepairInfoWindow _repairInfoWindowTemplate;

	[SerializeField]
	private RectTransform _infoWindowPlaceholder;

	[SerializeField]
	private GridWindow _gridWindowTemplate;

	[SerializeField]
	private Transform _windowsArea;

	[SerializeField]
	private SplitDialog _splitDialog;

	[SerializeField]
	private MessageWindow _messageWindow;

	[SerializeField]
	public WeaponModdingScreen _weaponModdingScreen;

	private new readonly List<Window> m__E000 = new List<Window>();

	public EFT.UGUI.DragAndDrop.ContextMenu ContextMenu;

	[SerializeField]
	private List<WeaponPreview> _weaponPreviewList;

	[SerializeField]
	private bool _playBackpackSounds;

	private Action<EInventoryTab> m__E001;

	private _E80D m__E002;

	private Dictionary<EInventoryTab, Tab> m__E003;

	private readonly List<InfoWindow> m__E004 = new List<InfoWindow>();

	private readonly List<RepairInfoWindow> m__E005 = new List<RepairInfoWindow>();

	private readonly List<WeaponPreview> m__E006 = new List<WeaponPreview>();

	private InfoWindow m__E007;

	private RepairInfoWindow m__E008;

	private _E8D5 m__E009;

	private _E32E m__E00A;

	private _E494 m__E00B;

	private _E284[] m__E00C;

	private Profile m__E00D;

	private EIngameStatus _E00E;

	private _E6A1 _E00F;

	private void Awake()
	{
		_backButton.SpawnedObject.onClick.AddListener(delegate
		{
			this.m__E009();
		});
		this.m__E003 = new Dictionary<EInventoryTab, Tab>
		{
			{
				EInventoryTab.Overall,
				_overallTab
			},
			{
				EInventoryTab.Gear,
				_gearTab
			},
			{
				EInventoryTab.Health,
				_healthTab
			},
			{
				EInventoryTab.Skills,
				_skillsTab
			},
			{
				EInventoryTab.Map,
				_mapTab
			},
			{
				EInventoryTab.Notes,
				_notesTab
			}
		};
		this.m__E002 = new _E80D(this.m__E003.Values.ToArray(), _gearTab);
		foreach (WeaponPreview weaponPreview in _weaponPreviewList)
		{
			this.m__E006.Add(weaponPreview);
			weaponPreview.gameObject.SetActive(value: false);
		}
	}

	public void _E000(string _E000)
	{
		this.m__E009(_E000);
	}

	public void _E001(Action<GridWindow, Action> _E000)
	{
		_E002(_gridWindowTemplate, _E000);
	}

	public void _E002<_E000>(_E000 _E000, Action<_E000, Action> _E001) where _E000 : Window
	{
		_E000 val = UnityEngine.Object.Instantiate(_E000);
		val.transform.SetParent(_windowsArea, worldPositionStays: false);
		this.m__E000.Add(val);
		_E001(val, delegate
		{
			val._E2BA();
			this.m__E000.Remove(val);
		});
	}

	public void _E2CE(ItemView _E000, Vector2 _E001)
	{
		if (!this.m__E00A.IsSearching)
		{
			Transform parent = base.transform;
			Canvas canvas = null;
			while (canvas == null)
			{
				parent = parent.parent;
				canvas = parent.GetComponent<Canvas>();
			}
			ContextMenu._E000(_E001);
			ContextMenu._E001(_E000, this.m__E00A, null, new _E284[0], _E008(Enum.GetValues(typeof(EquipmentSlot)) as EquipmentSlot[]), this.m__E00B, _E00E, this.m__E00D);
		}
		else
		{
			PreloaderUI._E005(_E914._E000(84497)._E000());
		}
	}

	public void _E2CF(Action _E000, string _E001)
	{
		if (_messageWindow.isActiveAndEnabled)
		{
			_messageWindow._E003();
		}
		if (_E00E == EIngameStatus.Gameplay)
		{
			_E000();
			return;
		}
		_messageWindow._E000(new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f), _E914._E000(47062)._E000(), _E914._E000(47041)._E000() + _E914._E000(24357) + _E001._E000() + _E914._E000(47008), delegate
		{
			_E000();
			_messageWindow._E003();
		}, delegate
		{
			_messageWindow._E003();
		}, 0f);
	}

	public void _E2CD(ItemView _E000)
	{
		if (this.m__E004.Count >= 4)
		{
			this.m__E004[0].Close();
		}
		InfoWindow infoWindow = UnityEngine.Object.Instantiate(_infoWindowTemplate);
		if (this.m__E007 != null)
		{
			Vector2 anchoredPosition = (this.m__E007.transform as RectTransform).anchoredPosition;
			(infoWindow.transform as RectTransform).anchoredPosition = new Vector2(anchoredPosition.x + 40f, anchoredPosition.y - 40f);
		}
		WeaponPreview weaponPreview = this.m__E006.FirstOrDefault();
		infoWindow.transform.SetParent(_infoWindowTemplate.transform.parent, worldPositionStays: false);
		infoWindow._E000(_E000, this.m__E00A, new _E284[0], _E008(Enum.GetValues(typeof(EquipmentSlot)) as EquipmentSlot[]), null, this.m__E00A, this.m__E00B, this.m__E00D.Skills, _E005, weaponPreview, _E00E, this, delegate(InfoWindow infoWindow2)
		{
			this.m__E006.Add(weaponPreview);
			weaponPreview.gameObject.SetActive(value: false);
			this.m__E004.Remove(infoWindow2);
			UnityEngine.Object.Destroy(infoWindow2.gameObject);
		});
		this.m__E004.Add(infoWindow);
		this.m__E006.Remove(weaponPreview);
		weaponPreview.gameObject.SetActive(value: true);
		this.m__E007 = infoWindow;
	}

	public void _E003(ItemView _E000)
	{
		if (this.m__E005.Count >= 4)
		{
			this.m__E005[0].Close();
		}
		RepairInfoWindow repairInfoWindow = UnityEngine.Object.Instantiate(_repairInfoWindowTemplate);
		if (this.m__E008 != null)
		{
			Vector2 anchoredPosition = (this.m__E008.transform as RectTransform).anchoredPosition;
			(repairInfoWindow.transform as RectTransform).anchoredPosition = new Vector2(anchoredPosition.x + 40f, anchoredPosition.y - 40f);
		}
		WeaponPreview weaponPreview = this.m__E006.FirstOrDefault();
		repairInfoWindow.transform.SetParent(_repairInfoWindowTemplate.transform.parent, worldPositionStays: false);
		repairInfoWindow._E000(_E000, this.m__E00D.Inventory, this.m__E00A, _E00F.Traders, _E00F, this.m__E00D.Skills, _E006, weaponPreview, delegate(RepairInfoWindow repairInfoWindow2)
		{
			this.m__E006.Add(weaponPreview);
			weaponPreview.gameObject.SetActive(value: false);
			this.m__E005.Remove(repairInfoWindow2);
			UnityEngine.Object.Destroy(repairInfoWindow2.gameObject);
		});
		this.m__E005.Add(repairInfoWindow);
		this.m__E006.Remove(weaponPreview);
		weaponPreview.gameObject.SetActive(value: true);
		this.m__E008 = repairInfoWindow;
	}

	public void _E004(_E2B9 _E000)
	{
		_mapScreen._E001(_E000);
	}

	private void _E005(InfoWindow _E000)
	{
		this.m__E004.Remove(_E000);
		this.m__E004.Add(_E000);
		_E000.transform.SetAsLastSibling();
	}

	private void _E006(RepairInfoWindow _E000)
	{
		this.m__E005.Remove(_E000);
		this.m__E005.Add(_E000);
		_E000.transform.SetAsLastSibling();
	}

	public void _E007(Item _E000)
	{
		if (_E00E == EIngameStatus.MainMenu)
		{
			Close();
			_weaponModdingScreen._E003(_E000, this.m__E00A, _E008(_E326.EquipmentStashList), delegate
			{
				_weaponModdingScreen._E005();
				_E009(this.m__E009, this.m__E00B, this.m__E00D, this.m__E00A, this.m__E00C, EInventoryTab.Unchanged, _E00E, _E00F);
			});
		}
	}

	private _E284[] _E008(IEnumerable<EquipmentSlot> _E000)
	{
		return _E000.Select((EquipmentSlot equipmentSlot) => this.m__E00A.Inventory.Equipment._E000(equipmentSlot).ContainedItem).OfType<_E284>().Concat(this.m__E00C)
			.ToArray();
	}

	public void _E009(_E8D5 _E000, _E494 _E001, Profile _E002, _E32E _E003, _E284[] _E004, EInventoryTab _E005, EIngameStatus _E006, _E6A1 _E007)
	{
		this.m__E001 = delegate(EInventoryTab eInventoryTab)
		{
			_E2D4();
			if (_playBackpackSounds)
			{
				_E049<GUISounds>.Instance._E005(new ResourceKey
				{
					path = _E914._E000(84684)
				});
			}
			this.m__E00B = _E001;
			this.m__E00D = _E002;
			this.m__E00A = _E003;
			this.m__E009 = _E000;
			this.m__E00C = _E004;
			_E00E = _E006;
			_E00F = _E007;
			if (_E00F != null && (_E00F.Traders == null || _E00F.Traders.TimeToUpdate) && !_E00F.LoadingInProgress)
			{
				_E00F._E265();
			}
			_E049<SplitDialog>._E000(_splitDialog);
			this.m__E002._E001(_overallTab, _overallScreen, delegate(OverallScreen overallScreen)
			{
				overallScreen._E000(_E002, this.m__E009);
			});
			this.m__E002._E001(_gearTab, _itemsPanel, delegate(ItemsPanel itemsPanel)
			{
				itemsPanel._E000(ItemsPanel.EItemsTab.Gear, _E003.Inventory, _E003, _E004, this.m__E00A, _E001, this, _E002.Skills);
			});
			this.m__E002._E001(_healthTab, _itemsPanel, delegate(ItemsPanel itemsPanel)
			{
				itemsPanel._E000(ItemsPanel.EItemsTab.Health, _E003.Inventory, _E003, _E004, this.m__E00A, _E001, this, _E002.Skills);
			});
			this.m__E002._E001(_skillsTab, _skillsAndMasteringScreen, delegate(SkillsAndMasteringScreen skillsAndMasteringScreen)
			{
				skillsAndMasteringScreen._E000(_E002, this.m__E00A);
			});
			this.m__E002._E001(_mapTab, _mapScreen, delegate(MapScreen mapScreen)
			{
				mapScreen._E000(_E003, _E004, ContextMenu);
			});
			this.m__E002._E001(_notesTab, _notesScreen, delegate(NotesScreen notesScreen)
			{
				notesScreen.Show(_E003, _E002.Notes, this.m__E009);
			});
			this.m__E002._E002((eInventoryTab != EInventoryTab.Unchanged) ? this.m__E003[eInventoryTab] : null);
		};
		this.m__E001(_E005);
	}

	public override void Close()
	{
		if (_playBackpackSounds)
		{
			_E049<GUISounds>.Instance._E005(new ResourceKey
			{
				path = _E914._E000(84729)
			});
		}
		foreach (Window item in this.m__E000)
		{
			item._E2BA();
		}
		this.m__E000.Clear();
		if (this.m__E002 != null)
		{
			this.m__E002._E004();
		}
		if (_weaponModdingScreen.gameObject.activeSelf)
		{
			_weaponModdingScreen._E005();
		}
		for (int num = this.m__E004.Count - 1; num >= 0; num--)
		{
			this.m__E004[num].Close();
		}
		for (int num2 = this.m__E005.Count - 1; num2 >= 0; num2--)
		{
			this.m__E005[num2].Close();
		}
		if (ContextMenu.gameObject.activeSelf)
		{
			ContextMenu._E00A();
		}
		if (_E049<SplitDialog>.Instantiated)
		{
			_E049<SplitDialog>.Instance._E004();
			_E049<SplitDialog>._E001(_splitDialog);
		}
		base.Close();
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		switch (command)
		{
		case ECommand.Escape:
			if (ContextMenu.gameObject.activeSelf)
			{
				ContextMenu._E00A();
			}
			else if (this.m__E004.Any())
			{
				this.m__E004[this.m__E004.Count - 1].Close();
			}
			else if (this.m__E005.Any())
			{
				this.m__E005[this.m__E005.Count - 1].Close();
			}
			else if (_E049<SplitDialog>.Instantiated && _E049<SplitDialog>.Instance.gameObject.activeSelf)
			{
				_E049<SplitDialog>.Instance._E004();
			}
			else
			{
				this.m__E009();
			}
			return ETranslateResult.BlockAll;
		case ECommand.ToggleInventory:
			this.m__E009();
			break;
		}
		return ETranslateResult.Block;
	}

	public override void _E2B7()
	{
		base._E2B7();
		this.m__E001(EInventoryTab.Unchanged);
	}

	public void _E00A()
	{
		this.m__E002._E004();
		this.m__E002._E002(_mapTab);
	}

	[CompilerGenerated]
	private void _E00B()
	{
		this.m__E009();
	}

	[CompilerGenerated]
	private void _E00C()
	{
		_weaponModdingScreen._E005();
		_E009(this.m__E009, this.m__E00B, this.m__E00D, this.m__E00A, this.m__E00C, EInventoryTab.Unchanged, _E00E, _E00F);
	}

	[CompilerGenerated]
	private Item _E00D(EquipmentSlot _E000)
	{
		return this.m__E00A.Inventory.Equipment._E000(_E000).ContainedItem;
	}
}
