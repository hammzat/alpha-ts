using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UGUI.Handbook_Screen;

public class SubcategoryListElement : MonoBehaviour
{
	[SerializeField]
	private Text _subcategoryName;

	[SerializeField]
	private Image _subcategoryIcon;

	[SerializeField]
	private Toggle _toggle;

	[SerializeField]
	private ToggleGroup _toggleGroup;

	[SerializeField]
	private GameObject _openMarker;

	[SerializeField]
	private GameObject _closeMarker;

	[SerializeField]
	private Color _activeColor;

	[SerializeField]
	private Color _defaultColor;

	[SerializeField]
	private Entity _entity;

	private HandbookScreen._E79D m__E000;

	[CompilerGenerated]
	private string m__E001;

	private string _E000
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

	private void OnDisable()
	{
		_toggle.isOn = false;
	}

	public void _E000(HandbookScreen._E79D _E000, Transform _E001)
	{
		if (_E000.Children != null && _E000.Children.Length > 0)
		{
			this.m__E000 = _E000;
		}
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(value: true);
		}
		base.transform.SetParent(_E001, worldPositionStays: false);
		base.gameObject.name = _E000.Name;
		this._E000 = _E000.Name;
		_subcategoryName.text = this._E000 + _E914._E000(7270) + HandbookScreen._E002(_E000.Id, _E000.Children) + _E914._E000(7275);
		if (_E000.Icon != null)
		{
			_subcategoryIcon.sprite = _E000.Icon;
			_subcategoryIcon.SetNativeSize();
		}
		_toggle.group = _toggleGroup;
		_toggle.onValueChanged.AddListener(delegate(bool flag)
		{
			if (flag)
			{
				this._E001();
				_openMarker.SetActive(value: true);
				_closeMarker.SetActive(value: false);
				_subcategoryName.color = _activeColor;
			}
			else
			{
				_openMarker.SetActive(value: false);
				_closeMarker.SetActive(value: true);
				_subcategoryName.color = _defaultColor;
			}
		});
	}

	private void _E001()
	{
		_entity._E000(this.m__E000, this._E000);
	}

	[CompilerGenerated]
	private void _E002(bool _E000)
	{
		if (_E000)
		{
			_E001();
			_openMarker.SetActive(value: true);
			_closeMarker.SetActive(value: false);
			_subcategoryName.color = _activeColor;
		}
		else
		{
			_openMarker.SetActive(value: false);
			_closeMarker.SetActive(value: true);
			_subcategoryName.color = _defaultColor;
		}
	}
}
