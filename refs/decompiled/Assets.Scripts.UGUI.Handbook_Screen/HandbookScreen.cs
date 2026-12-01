using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using EFT.UGUI;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UGUI.Handbook_Screen;

public class HandbookScreen : UIScreen
{
	public class _E79D
	{
		public string Name;

		public _E79D[] Children;

		public Sprite Icon;

		public int Depth;

		public string Id;

		public string ParentId;
	}

	public class _E79E : _E79D
	{
		public Item Item;
	}

	[CompilerGenerated]
	private sealed class _E79F
	{
		internal string _E000;

		internal bool _E000(_E79D _E000)
		{
			return _E000.Name.IndexOf(this._E000, StringComparison.OrdinalIgnoreCase) >= 0;
		}
	}

	[CompilerGenerated]
	private sealed class _E7A0
	{
		internal bool _E000;

		internal string _E001;

		internal bool _E000(_E79D _E000)
		{
			return (this._E000 && _E000.ParentId == _E001) || !this._E000;
		}
	}

	[CompilerGenerated]
	private sealed class _E7A1
	{
		internal string _E000;

		internal int _E001;

		internal bool _E000(KeyValuePair<string, ItemTemplate> _E000)
		{
			return _E000.Value._parent == this._E000;
		}

		internal _E79D _E001(KeyValuePair<string, ItemTemplate> _E000)
		{
			return (_E000.Value._type != NodeType.Item) ? new _E79D
			{
				Name = _E000.Value._name,
				Children = _E003(_E000.Value._id, this._E001 + 1),
				Icon = ((this._E001 != 0) ? null : ItemViewFactory._E012(_E2A8.TypeTable[_E000.Value._id])),
				Depth = this._E001,
				Id = _E000.Value._id,
				ParentId = _E000.Value._parent
			} : new _E79E
			{
				Name = _E000.Value.ShortName,
				Children = null,
				Item = _E049<_E25D>.Instance._E003(_E000.Key),
				Depth = this._E001
			};
		}
	}

	[CompilerGenerated]
	private sealed class _E7A2
	{
		internal string _E000;

		internal bool _E000(Sprite _E000)
		{
			return _E000.name.IndexOf(this._E000, StringComparison.OrdinalIgnoreCase) >= 0;
		}
	}

	[SerializeField]
	private Transform _categoryListContent;

	[SerializeField]
	private Text _rootButtonText;

	[SerializeField]
	private Button _textButton;

	[SerializeField]
	private Transform _textButtonsRoot;

	[SerializeField]
	private Image _rootImage;

	[SerializeField]
	private UIButtonSpawner _backButton;

	[SerializeField]
	private CategoryListElement _categoryListElement;

	[SerializeField]
	private Entity _entity;

	[SerializeField]
	private InputField _searchInputField;

	[SerializeField]
	private Sprite[] _categoriesIcons;

	[SerializeField]
	private Sprite[] _itemSubcategoriesIcons;

	private new Action m__E000;

	private static readonly List<_E79D> m__E001;

	[CompilerGenerated]
	private static Action<_E79D, CategoryListElement> m__E002;

	[CompilerGenerated]
	private static Func<_E79D, bool> m__E003;

	[CompilerGenerated]
	private static Func<_E79D, int> m__E004;

	static HandbookScreen()
	{
		HandbookScreen.m__E001 = new List<_E79D>();
	}

	private void Awake()
	{
		_searchInputField.onEndEdit.AddListener(_E001);
		_backButton.SpawnedObject.onClick.AddListener(delegate
		{
			_entity.Reset(clearEntitybuttons: true);
			this.m__E000();
		});
	}

	public void _E000(Action _E000)
	{
		_E2D4();
		this.m__E000 = _E000;
		_E79D[] array = new _E79D[7]
		{
			new _E79D
			{
				Name = _E914._E000(45487),
				Children = null,
				Icon = _E004(_E914._E000(45456))
			},
			new _E79D
			{
				Name = _E914._E000(45465),
				Children = null,
				Icon = _E004(_E914._E000(45447))
			},
			new _E79D
			{
				Name = _E914._E000(45453),
				Children = null,
				Icon = _E004(_E914._E000(45453))
			},
			new _E79D
			{
				Name = _E914._E000(46713),
				Children = null,
				Icon = _E004(_E914._E000(46713))
			},
			new _E79D
			{
				Name = _E914._E000(46690),
				Children = _E003(_E2A8.BackwardTypeTable[typeof(Item)], 0),
				Icon = _E004(_E914._E000(46690)),
				Id = _E2A8.BackwardTypeTable[typeof(Item)]
			},
			new _E79D
			{
				Name = _E914._E000(46692),
				Children = null,
				Icon = _E004(_E914._E000(46692))
			},
			new _E79D
			{
				Name = _E914._E000(46674),
				Children = null,
				Icon = _E004(_E914._E000(46674))
			}
		};
		UI._E006(array, _categoryListElement, _categoryListContent, delegate(_E79D obj, CategoryListElement _E001)
		{
			_E001._E000(obj);
		});
	}

	private void _E001(string _E000)
	{
		if (!string.IsNullOrEmpty(_E000))
		{
			_E79D obj = new _E79D();
			obj.Name = _E914._E000(46682);
			obj.Children = (from obj3 in HandbookScreen.m__E001
				where obj3.Depth > 0
				where obj3.Name.IndexOf(_E000, StringComparison.OrdinalIgnoreCase) >= 0
				select obj3).ToArray();
			_E79D obj2 = obj;
			_entity._E000(obj2, obj2.Name);
		}
	}

	internal static int _E002(string _E000, _E79D[] _E001, bool _E002 = false)
	{
		int num = 0;
		if (_E001 != null)
		{
			num += _E001.Where((_E79D obj) => (_E002 && obj.ParentId == _E000) || !_E002).Sum((_E79D obj) => (obj.Children == null) ? 1 : HandbookScreen._E002(obj.Id, obj.Children));
		}
		return num;
	}

	private static _E79D[] _E003(string _E000, int _E001)
	{
		_E79D[] array = (from keyValuePair in _E049<_E25D>.Instance.ItemTemplates
			where keyValuePair.Value._parent == _E000
			select (keyValuePair.Value._type != NodeType.Item) ? new _E79D
			{
				Name = keyValuePair.Value._name,
				Children = _E003(keyValuePair.Value._id, _E001 + 1),
				Icon = ((_E001 != 0) ? null : ItemViewFactory._E012(_E2A8.TypeTable[keyValuePair.Value._id])),
				Depth = _E001,
				Id = keyValuePair.Value._id,
				ParentId = keyValuePair.Value._parent
			} : new _E79E
			{
				Name = keyValuePair.Value.ShortName,
				Children = null,
				Item = _E049<_E25D>.Instance._E003(keyValuePair.Key),
				Depth = _E001
			}).ToArray();
		HandbookScreen.m__E001.AddRange(array);
		return array;
	}

	private Sprite _E004(string _E000)
	{
		using (IEnumerator<Sprite> enumerator = _categoriesIcons.Where((Sprite sprite) => sprite.name.IndexOf(_E000, StringComparison.OrdinalIgnoreCase) >= 0).GetEnumerator())
		{
			if (enumerator.MoveNext())
			{
				return enumerator.Current;
			}
		}
		Debug.LogError(_E914._E000(46658) + _E000 + _E914._E000(46655));
		return null;
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		if (command == ECommand.Escape)
		{
			Close();
			return ETranslateResult.BlockAll;
		}
		return ETranslateResult.Block;
	}

	[CompilerGenerated]
	private void _E005()
	{
		_entity.Reset(clearEntitybuttons: true);
		this.m__E000();
	}

	[CompilerGenerated]
	private static void _E006(_E79D _E000, CategoryListElement _E001)
	{
		_E001._E000(_E000);
	}

	[CompilerGenerated]
	private static bool _E007(_E79D _E000)
	{
		return _E000.Depth > 0;
	}

	[CompilerGenerated]
	private static int _E008(_E79D _E000)
	{
		return (_E000.Children == null) ? 1 : _E002(_E000.Id, _E000.Children);
	}
}
