using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UGUI.Handbook_Screen;

public class CategoryListElement : UIElement
{
	[SerializeField]
	private Color _activeColor;

	[SerializeField]
	private Image _categoryIcon;

	[SerializeField]
	private Text _categoryName;

	[SerializeField]
	private GameObject _closeMarker;

	[SerializeField]
	private Color _defaultColor;

	[SerializeField]
	private Entity _entity;

	[SerializeField]
	private GameObject _openMarker;

	[SerializeField]
	private Transform _subcategoriesPlaceholder;

	[SerializeField]
	private SubcategoryListElement _subcategoryListElement;

	[SerializeField]
	private Transform _temporaryStorageRoot;

	[SerializeField]
	private Toggle _toggle;

	[SerializeField]
	private ToggleGroup _toggleGroup;

	[CompilerGenerated]
	private new Transform m__E000;

	[CompilerGenerated]
	private new bool m__E001;

	private new Transform _E000
	{
		[CompilerGenerated]
		get
		{
			return this.m__E000;
		}
		[CompilerGenerated]
		set
		{
			this.m__E000 = value;
		}
	}

	private new bool _E001
	{
		[CompilerGenerated]
		get
		{
			return this.m__E001;
		}
		[CompilerGenerated]
		set
		{
			this.m__E001 = value;
		}
	}

	public void _E000(HandbookScreen._E79D _E000)
	{
		base._E000();
		base.gameObject.name = _E000.Name;
		_categoryName.text = _E000.Name + _E914._E000(7270) + HandbookScreen._E002(_E000.Id, _E000.Children) + _E914._E000(7275);
		_categoryIcon.sprite = _E000.Icon;
		_categoryIcon.SetNativeSize();
		_toggle.group = _toggleGroup;
		_toggle.onValueChanged.AddListener(delegate(bool flag)
		{
			if (flag)
			{
				_E001();
			}
			else
			{
				_E002();
			}
		});
		GameObject gameObject = new GameObject(_E000.ToString());
		gameObject.transform.SetParent(_temporaryStorageRoot);
		this._E000 = gameObject.transform;
		if (_E000.Children != null && _E000.Children.Length > 0)
		{
			HandbookScreen._E79D[] children = _E000.Children;
			foreach (HandbookScreen._E79D obj in children)
			{
				SubcategoryListElement subcategoryListElement = Object.Instantiate(_subcategoryListElement);
				subcategoryListElement._E000(obj, _subcategoriesPlaceholder);
				subcategoryListElement.gameObject.SetActive(value: false);
			}
		}
	}

	private new void _E001()
	{
		if (this._E001)
		{
			_E002();
			return;
		}
		foreach (Transform item in _subcategoriesPlaceholder)
		{
			item.gameObject.SetActive(value: true);
		}
		_openMarker.SetActive(value: true);
		_closeMarker.SetActive(value: false);
		this._E001 = true;
		_categoryName.color = _activeColor;
		_entity.Reset(clearEntitybuttons: true);
	}

	private void _E002()
	{
		foreach (Transform item in _subcategoriesPlaceholder)
		{
			item.gameObject.SetActive(value: false);
			_entity.gameObject.SetActive(value: false);
		}
		_openMarker.SetActive(value: false);
		_closeMarker.SetActive(value: true);
		this._E001 = false;
		_categoryName.color = _defaultColor;
	}

	[CompilerGenerated]
	private void _E003(bool _E000)
	{
		if (_E000)
		{
			_E001();
		}
		else
		{
			_E002();
		}
	}
}
