using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.UI;

public class MasteringScreen : UIElement
{
	[CompilerGenerated]
	private sealed class _E800
	{
		internal Profile _E000;

		internal _E357 _E001;

		internal MasteringScreen _E002;

		internal void _E000(MasteringList _E000)
		{
			_E000._E000(this._E000.Skills, this._E002._sortMethod, this._E002._filterMethod, this._E002._searchWeaponInputField, this._E001);
		}

		internal void _E001(MasteringThumbs _E000)
		{
			_E000._E000(this._E000.Skills, this._E002._sortMethod, this._E002._filterMethod, this._E002._searchWeaponInputField, this._E001);
		}

		internal void _E002()
		{
			this._E002.m__E001._E004();
		}
	}

	[CompilerGenerated]
	private sealed class _E801
	{
		internal int _E000;

		internal bool _E000(KeyValuePair<string, _E528> _E000)
		{
			return _E002(_E000.Key) == GetItemTemplates.ElementAt(this._E000 - 1);
		}
	}

	[SerializeField]
	private MasteringList _masteringList;

	[SerializeField]
	private MasteringThumbs _masteringThumbs;

	[SerializeField]
	private DropDownBox _sortMethod;

	[SerializeField]
	private DropDownBox _filterMethod;

	[SerializeField]
	private InputField _searchWeaponInputField;

	[SerializeField]
	private Tab _listTab;

	[SerializeField]
	private Tab _thumbsTab;

	private new static List<string> m__E000;

	private new _E80D m__E001;

	[CompilerGenerated]
	private static Func<string, string> m__E002;

	public static List<string> GetItemTemplates => MasteringScreen.m__E000.Select((string _E000) => _E002(_E000)).Distinct().ToList();

	static MasteringScreen()
	{
		MasteringScreen.m__E000 = new List<string>();
	}

	private void Awake()
	{
		this.m__E001 = new _E80D(new Tab[2] { _listTab, _thumbsTab }, _listTab);
	}

	public void _E000(Profile _E000, _E357 _E001)
	{
		base._E000();
		MasteringScreen.m__E000 = new List<string>(_E000.Skills.Mastering.Keys);
		_sortMethod._E001();
		_filterMethod._E001();
		_sortMethod._E002(new string[3]
		{
			_E914._E000(29596)._E000(),
			_E914._E000(89530)._E000(),
			_E914._E000(89509)._E000()
		});
		_sortMethod._E2D1(0f);
		string[] array = new string[1] { _E914._E000(89489)._E000() }.Concat(GetItemTemplates).ToArray();
		for (int i = 0; i < array.Length; i++)
		{
			ref string reference = ref array[i];
			string text = reference;
			reference = text + _E914._E000(7270) + MasteringScreen._E001(_E000.Skills, i) + _E914._E000(7275);
		}
		_filterMethod._E002(array);
		_filterMethod._E2D1(0f);
		this.m__E001._E001(_listTab, _masteringList, delegate(MasteringList masteringList)
		{
			masteringList._E000(_E000.Skills, _sortMethod, _filterMethod, _searchWeaponInputField, _E001);
		});
		this.m__E001._E001(_thumbsTab, _masteringThumbs, delegate(MasteringThumbs masteringThumbs)
		{
			masteringThumbs._E000(_E000.Skills, _sortMethod, _filterMethod, _searchWeaponInputField, _E001);
		});
		UI._E001(delegate
		{
			this.m__E001._E004();
		});
		this.m__E001._E002(null);
	}

	public static int _E001(_E51A _E000, int _E001)
	{
		if (_E001 == 0)
		{
			return MasteringScreen.m__E000.Count;
		}
		return _E000.Mastering.Count((KeyValuePair<string, _E528> keyValuePair) => _E002(keyValuePair.Key) == GetItemTemplates.ElementAt(_E001 - 1));
	}

	public static string _E002(string _E000)
	{
		_E184 itemTemplates = _E049<_E25D>.Instance.ItemTemplates;
		ItemTemplate itemTemplate = itemTemplates[_E000];
		ItemTemplate itemTemplate2 = itemTemplates[itemTemplate._parent];
		return (itemTemplate2._id + _E914._E000(1105))._E000();
	}

	[CompilerGenerated]
	private static string _E003(string _E000)
	{
		return _E002(_E000);
	}
}
