using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.WeaponPreview;
using EFT.UGUI;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UGUI.Handbook_Screen;

public class Entity : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E79B
	{
		internal int _E000;

		internal Entity _E001;

		internal void _E000()
		{
			_E001._E002(this._E000);
		}
	}

	[SerializeField]
	private GameObject _previewPanel;

	[SerializeField]
	private Assets.Scripts.UGUI.WeaponPreview.WeaponPreview _weaponPreview;

	[SerializeField]
	private ItemInfoWindowLabels _itemLabels;

	[SerializeField]
	private Transform _entityListContent;

	[SerializeField]
	private EntityListElement _entityListElement;

	[SerializeField]
	private Text _subcategoryName;

	[SerializeField]
	private Image _subcategoryImage;

	[SerializeField]
	private Button _subcategoryButton;

	[SerializeField]
	private EntityTextButton _textButton;

	[SerializeField]
	private Transform _textButtonRoot;

	[SerializeField]
	private ScrollRect _scrollRect;

	private readonly List<EntityTextButton> m__E000 = new List<EntityTextButton>();

	[CompilerGenerated]
	private List<EntityListElement> m__E001;

	[CompilerGenerated]
	private HandbookScreen._E79D m__E002;

	[CompilerGenerated]
	private HandbookScreen._E79D m__E003;

	private List<EntityListElement> _E000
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

	private HandbookScreen._E79D _E001
	{
		[CompilerGenerated]
		get
		{
			return this.m__E002;
		}
		[CompilerGenerated]
		set
		{
			this.m__E002 = value;
		}
	}

	private HandbookScreen._E79D _E002
	{
		[CompilerGenerated]
		get
		{
			return this.m__E003;
		}
		[CompilerGenerated]
		set
		{
			this.m__E003 = value;
		}
	}

	public void _E000(HandbookScreen._E79D _E000, string _E001)
	{
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(value: true);
		}
		_itemLabels._E000(_weaponPreview);
		_subcategoryName.text = _E001;
		this._E002 = _E000;
		Reset(clearEntitybuttons: true);
		this._E001(_E000);
	}

	private void _E001(HandbookScreen._E79D _E000)
	{
		this._E000 = new List<EntityListElement>();
		if (_E000 != null)
		{
			this._E001 = _E000;
			if (this._E001.Icon != null)
			{
				_subcategoryImage.sprite = this._E001.Icon;
				_subcategoryImage.SetNativeSize();
			}
		}
		foreach (Transform item in _entityListContent)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
		if (!_subcategoryButton.gameObject.activeSelf)
		{
			_subcategoryButton.gameObject.SetActive(value: true);
		}
		_subcategoryButton.onClick.RemoveAllListeners();
		_subcategoryButton.onClick.AddListener(delegate
		{
			Reset(clearEntitybuttons: true);
			_E001(this._E002);
		});
		if (this._E001 == null || this._E001.Children.Length <= 0)
		{
			return;
		}
		for (int num = 0; num < this._E001.Children.Length; num++)
		{
			EntityListElement entityListElement = UnityEngine.Object.Instantiate(_entityListElement);
			entityListElement._E000(this._E001.Children[num], _entityListContent);
			int num2 = num;
			entityListElement._E000 = (Action)Delegate.Combine(entityListElement._E000, (Action)delegate
			{
				_E002(num2);
			});
			this._E000.Add(entityListElement);
		}
	}

	private void _E002(int _E000)
	{
		if (_E000 >= 0 && _E000 < this._E001.Children.Length)
		{
			if (this._E001.Children[_E000] is HandbookScreen._E79E obj)
			{
				if (!_previewPanel.activeSelf)
				{
					_previewPanel.gameObject.SetActive(value: true);
				}
				_weaponPreview._E000(obj.Item);
				_itemLabels._E001(obj.Item.Name._E000());
				_itemLabels._E002(obj.Item.GetType().Name);
				_itemLabels._E003(obj.Item.Description._E000());
				_itemLabels._E004(obj.Item.GetTruncatedWeight + _E914._E000(45551));
			}
			else
			{
				_E001(this._E001.Children[_E000]);
				_E003(this._E001);
			}
		}
		else
		{
			Debug.LogError(_E914._E000(45523) + _E000 + _E914._E000(45472) + this._E001.Children.Length);
		}
	}

	private void _E003(HandbookScreen._E79D _E000)
	{
		EntityTextButton entityTextButton = UnityEngine.Object.Instantiate(_textButton);
		entityTextButton._E000(_E000, _textButtonRoot);
		entityTextButton._E000 = (Action<EntityTextButton, HandbookScreen._E79D>)Delegate.Combine(entityTextButton._E000, new Action<EntityTextButton, HandbookScreen._E79D>(_E004));
		this.m__E000.Add(entityTextButton);
	}

	internal void _E004(EntityTextButton _E000, HandbookScreen._E79D _E001)
	{
		if (_E001 == this._E001)
		{
			return;
		}
		int num = 0;
		for (int i = 0; i < this.m__E000.Count; i++)
		{
			if (!(_E000 != this.m__E000[i]))
			{
				num = i;
				break;
			}
		}
		for (int num2 = this.m__E000.Count - 1; num2 > 0; num2--)
		{
			if (num2 > num)
			{
				UnityEngine.Object.Destroy(this.m__E000[num2].gameObject);
				this.m__E000.RemoveAt(num2);
			}
		}
		Reset(clearEntitybuttons: false);
		this._E001(_E001);
	}

	private void OnDisable()
	{
		Reset(clearEntitybuttons: true);
	}

	public void Reset(bool clearEntitybuttons)
	{
		_scrollRect.horizontalNormalizedPosition = 0f;
		_scrollRect.verticalNormalizedPosition = 0f;
		_previewPanel.gameObject.SetActive(value: false);
		this._E001 = null;
		if (this._E000 != null && this._E000.Count > 0)
		{
			foreach (EntityListElement item in this._E000)
			{
				item._E000 = null;
			}
			this._E000 = null;
		}
		if (!clearEntitybuttons)
		{
			return;
		}
		foreach (EntityTextButton item2 in this.m__E000)
		{
			UnityEngine.Object.Destroy(item2.gameObject);
		}
		this.m__E000.Clear();
	}

	[CompilerGenerated]
	private void _E005()
	{
		Reset(clearEntitybuttons: true);
		_E001(this._E002);
	}
}
