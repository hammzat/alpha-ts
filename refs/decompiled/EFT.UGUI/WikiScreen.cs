using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Comfort.Common;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class WikiScreen : MonoBehaviour
{
	private enum EWikiMenu
	{
		Loot,
		Locations,
		Persons,
		World
	}

	[CompilerGenerated]
	private sealed class _E837
	{
		internal Type _E000;

		internal bool _E000(ItemTemplate _E000)
		{
			return _E000.GetType() == this._E000;
		}
	}

	[CompilerGenerated]
	private sealed class _E838
	{
		internal Type _E000;

		internal WikiScreen _E001;

		internal bool _E000(ItemTemplate _E000)
		{
			return _E000.GetType().BaseType == this._E000;
		}
	}

	[CompilerGenerated]
	private sealed class _E839
	{
		internal Type _E000;

		internal WikiScreen _E001;

		internal void _E000()
		{
			_E001._E008(this._E000);
		}
	}

	[SerializeField]
	private Dropdown _dropDown;

	[SerializeField]
	private GameObject[] _panels = new GameObject[4];

	[SerializeField]
	private Button _backButton;

	[SerializeField]
	private Button _baseWeapons;

	[SerializeField]
	private Button _baseWeaponParts;

	[SerializeField]
	private Button _weaponMods;

	[SerializeField]
	private Button _food;

	[SerializeField]
	private Button _meds;

	[SerializeField]
	private Button _ammo;

	[SerializeField]
	private Button _equipment;

	[SerializeField]
	private Button _all;

	[SerializeField]
	private Button _city;

	[SerializeField]
	private Button _suburb;

	[SerializeField]
	private Button _junction;

	[SerializeField]
	private Button _customs;

	[SerializeField]
	private Button _plant;

	[SerializeField]
	private Button _forest;

	[SerializeField]
	private Button _village;

	[SerializeField]
	private Button _purifying;

	[SerializeField]
	private Button _preport;

	[SerializeField]
	private Button _port;

	[SerializeField]
	private Button _preview;

	[SerializeField]
	private Button _tarkov;

	[SerializeField]
	private Text _searchPanel;

	[SerializeField]
	private Button _searchRequestButton;

	[SerializeField]
	private GameObject _tabPanel;

	[SerializeField]
	private GameObject _listPanel;

	[SerializeField]
	private GameObject _sortPanel;

	[SerializeField]
	private GameObject _itemViewLayout;

	[SerializeField]
	private Button _itemTabViewLayout;

	[SerializeField]
	private GameObject _itemSortViewLayout;

	[SerializeField]
	private GameObject _personViewLayout;

	private Action m__E000;

	private List<ItemTemplate> m__E001;

	private _E6A5[] m__E002;

	private _E6B4 m__E003;

	private EWikiMenu m__E004;

	[CompilerGenerated]
	private static Func<ItemTemplate, Type> m__E005;

	private void Awake()
	{
		_backButton.onClick.AddListener(delegate
		{
			this.m__E000();
		});
		_baseWeapons.onClick.AddListener(delegate
		{
			_E003(typeof(WeaponTemplate));
		});
		_baseWeaponParts.onClick.AddListener(delegate
		{
			_E003(typeof(_E2BA));
		});
		_weaponMods.onClick.AddListener(delegate
		{
			_E003(typeof(ModTemplate));
		});
		_food.onClick.AddListener(delegate
		{
			_E003(typeof(_E28C));
		});
		_meds.onClick.AddListener(delegate
		{
			_E003(typeof(_E2BE));
		});
		_ammo.onClick.AddListener(delegate
		{
			_E003(typeof(AmmoTemplate));
		});
		_equipment.onClick.AddListener(delegate
		{
			_E003(typeof(_E287));
		});
		_all.onClick.AddListener(delegate
		{
			_E003(null);
		});
		_dropDown.onValueChanged.AddListener(_E004);
	}

	public void _E000(_E6B4 _E000, _E18C _E001, Action _E002)
	{
		this.m__E003 = _E000;
		this.m__E001 = _E049<_E25D>.Instance.ItemTemplates.Values.ToList();
		this.m__E003._E266(delegate(Result<_E6A5[]> result)
		{
			if (result.Succeed)
			{
				this.m__E002 = result.Value;
			}
		});
		this.m__E000 = _E002;
		base.gameObject.SetActive(value: true);
		_E004(0);
	}

	public void _E001()
	{
		base.gameObject.SetActive(value: false);
	}

	public void _E002()
	{
		this.m__E000();
		_E001();
	}

	private void _E003(Type _E000)
	{
		_E00A(_E000);
		_E008(_E000);
	}

	private void _E004(int _E000)
	{
		_panels[(int)this.m__E004].SetActive(value: false);
		_panels[_E000].SetActive(value: true);
		_E009();
		_tabPanel.SetActive(value: false);
		switch ((EWikiMenu)_E000)
		{
		case EWikiMenu.Loot:
			_E008(null);
			break;
		case EWikiMenu.Locations:
			_E005();
			break;
		case EWikiMenu.Persons:
			_E006();
			break;
		case EWikiMenu.World:
			_E007();
			break;
		}
		this.m__E004 = (EWikiMenu)_E000;
	}

	private void _E005()
	{
	}

	private void _E006()
	{
		_E6A5[] array = this.m__E002;
		foreach (_E6A5 obj in array)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(_personViewLayout);
			gameObject.transform.SetParent(_listPanel.transform, worldPositionStays: false);
			gameObject.GetComponentInChildren<Text>().text = obj.Info.FullName._E000();
		}
	}

	private void _E007()
	{
	}

	private void _E008(Type _E000)
	{
		_E009();
		IEnumerable<ItemTemplate> enumerable2;
		if (_E000 == null)
		{
			IEnumerable<ItemTemplate> enumerable = this.m__E001;
			enumerable2 = enumerable;
		}
		else
		{
			enumerable2 = this.m__E001.Where((ItemTemplate itemTemplate) => itemTemplate.GetType() == _E000);
		}
		IEnumerable<ItemTemplate> enumerable3 = enumerable2;
		foreach (ItemTemplate item in enumerable3)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(_itemViewLayout);
			gameObject.transform.SetParent(_listPanel.transform, worldPositionStays: false);
			gameObject.GetComponentInChildren<Text>().text = item.Description;
		}
	}

	private void _E009()
	{
		LayoutElement[] componentsInChildren = _listPanel.GetComponentsInChildren<LayoutElement>();
		foreach (LayoutElement layoutElement in componentsInChildren)
		{
			UnityEngine.Object.DestroyImmediate(layoutElement.gameObject);
		}
	}

	private void _E00A(Type _E000)
	{
		_tabPanel.SetActive(value: true);
		IEnumerable<Type> enumerable = (from itemTemplate in this.m__E001
			where itemTemplate.GetType().BaseType == _E000
			select itemTemplate.GetType()).Distinct();
		Button[] componentsInChildren = _tabPanel.GetComponentsInChildren<Button>();
		foreach (Button button in componentsInChildren)
		{
			UnityEngine.Object.DestroyImmediate(button.gameObject);
		}
		foreach (Type item in enumerable)
		{
			Button button2 = UnityEngine.Object.Instantiate(_itemTabViewLayout);
			button2.transform.SetParent(_tabPanel.transform, worldPositionStays: false);
			button2.GetComponentInChildren<Text>().text = item.ToString().Substring(item.ToString().LastIndexOf('.') + 1);
			Type type = item;
			button2.onClick.AddListener(delegate
			{
				_E008(type);
			});
		}
	}

	[CompilerGenerated]
	private void _E00B()
	{
		this.m__E000();
	}

	[CompilerGenerated]
	private void _E00C()
	{
		_E003(typeof(WeaponTemplate));
	}

	[CompilerGenerated]
	private void _E00D()
	{
		_E003(typeof(_E2BA));
	}

	[CompilerGenerated]
	private void _E00E()
	{
		_E003(typeof(ModTemplate));
	}

	[CompilerGenerated]
	private void _E00F()
	{
		_E003(typeof(_E28C));
	}

	[CompilerGenerated]
	private void _E010()
	{
		_E003(typeof(_E2BE));
	}

	[CompilerGenerated]
	private void _E011()
	{
		_E003(typeof(AmmoTemplate));
	}

	[CompilerGenerated]
	private void _E012()
	{
		_E003(typeof(_E287));
	}

	[CompilerGenerated]
	private void _E013()
	{
		_E003(null);
	}

	[CompilerGenerated]
	private void _E014(Result<_E6A5[]> _E000)
	{
		if (_E000.Succeed)
		{
			this.m__E002 = _E000.Value;
		}
	}

	[CompilerGenerated]
	private static Type _E015(ItemTemplate _E000)
	{
		return _E000.GetType();
	}
}
