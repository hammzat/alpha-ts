using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Utilities;
using EFT.InventoryLogic;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UGUI.WeaponModding;

public class ModdingScreenSlotView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E7DF
	{
		internal _E184 _E000;

		internal Type _E000(string _E000)
		{
			return _E2A8.TypeTable.ContainsKey(_E000) ? _E2A8.TypeTable[_E000] : ((!this._E000.ContainsKey(_E000)) ? null : _E2A8.TypeTable[this._E000[_E000]._parent]);
		}
	}

	[SerializeField]
	private Transform _filtersContainer;

	[SerializeField]
	private Image _justBorder;

	[SerializeField]
	private Image _boneIcon;

	[SerializeField]
	private RectTransform _slotCircleIcon;

	[SerializeField]
	private LineRenderer _lineRenderer;

	[SerializeField]
	private GameObject _boneNamePanel;

	[SerializeField]
	private Text _boneName;

	[SerializeField]
	private Image _boneNameBackground;

	[SerializeField]
	private Button _dropDownButton;

	[SerializeField]
	private RectTransform _tooltipHoverArea;

	[SerializeField]
	private ModdingItem _moddingItem;

	[SerializeField]
	private CanvasGroup _canvasGroup;

	public RectTransform MenuAnchor;

	private Weapon m__E000;

	private DropDownMenu m__E001;

	private _E357 m__E002;

	private bool m__E003;

	private Transform m__E004;

	private WeaponModdingScreen m__E005;

	private SimpleTooltip m__E006;

	private bool m__E007;

	public Text debugText;

	[CompilerGenerated]
	private EModClass m__E008;

	[CompilerGenerated]
	private string m__E009;

	[CompilerGenerated]
	private Slot m__E00A;

	[CompilerGenerated]
	private Color m__E00B;

	[CompilerGenerated]
	private static Func<_E24F, IEnumerable<string>> m__E00C;

	[CompilerGenerated]
	private static Func<Sprite, bool> m__E00D;

	internal EModClass _E000
	{
		[CompilerGenerated]
		get
		{
			return this.m__E008;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E008 = value;
		}
	}

	internal string _E001
	{
		[CompilerGenerated]
		get
		{
			return this.m__E009;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E009 = value;
		}
	}

	public Slot Slot
	{
		[CompilerGenerated]
		get
		{
			return this.m__E00A;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E00A = value;
		}
	}

	public Color Color
	{
		[CompilerGenerated]
		get
		{
			return this.m__E00B;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E00B = value;
		}
	}

	internal bool _E002 => this.m__E000.GetMissingVitalParts.Contains(Slot);

	protected void Start()
	{
		HoverTrigger hoverTrigger = _tooltipHoverArea.gameObject.AddComponent<HoverTrigger>();
		hoverTrigger._E000 += _E001;
		hoverTrigger._E001 += _E000;
		_dropDownButton.onClick.AddListener(_E002);
	}

	private void _E000(PointerEventData _E000)
	{
		if (this.m__E007)
		{
			this.m__E006.Close();
			return;
		}
		if (!this.m__E003)
		{
			_dropDownButton.gameObject.SetActive(value: false);
		}
		this.m__E005._E00E(_E000: true);
	}

	private void _E001(PointerEventData _E000)
	{
		if (this.m__E007)
		{
			this.m__E006._E000(_E914._E000(46876)._E000(), _E000.position, 0f);
			return;
		}
		_dropDownButton.gameObject.SetActive(value: true);
		this.m__E005._E00D(this.m__E004, Color, _E002: true);
		base.transform.SetAsLastSibling();
	}

	private void _E002()
	{
		if (!this.m__E003)
		{
			this.m__E001._E000(this, this.m__E005.Collections, this.m__E002);
		}
		else
		{
			this.m__E001._E003();
		}
	}

	public void _E003(bool _E000, SimpleTooltip _E001)
	{
		this.m__E006 = _E001;
		this.m__E007 = _E000;
		_canvasGroup.alpha = ((!this.m__E007) ? 1f : 0.3f);
		_canvasGroup.blocksRaycasts = !this.m__E007;
		_canvasGroup.interactable = !this.m__E007;
	}

	public void _E004(WeaponModdingScreen _E000, Slot _E001, Weapon _E002, DropDownMenu _E003, Transform _E004, _E357 _E005, bool _E006)
	{
		Slot = _E001;
		this.m__E001 = _E003;
		this.m__E002 = _E005;
		this.m__E004 = _E004;
		this.m__E005 = _E000;
		this.m__E000 = _E002;
		this.m__E001._E000 += this._E006;
		this.m__E001._E001 += this._E005;
		_lineRenderer.useWorldSpace = true;
		EWeaponModType eWeaponModType = EWeaponModType.mod_tactical;
		try
		{
			eWeaponModType = (EWeaponModType)(int)Enum.Parse(typeof(EWeaponModType), _E001.Id);
		}
		catch
		{
		}
		this._E000 = ((!this.m__E000.GetVitalParts.Contains(Slot)) ? ItemViewFactory._E00E(eWeaponModType) : EModClass.Master);
		bool flag = this._E000 == EModClass.Gear || this._E000 == EModClass.Master;
		_boneNamePanel.gameObject.SetActive(flag);
		if (flag)
		{
			this._E001 = ItemViewFactory._E00F(eWeaponModType)._E000().ToUpper();
			_boneName.text = this._E001;
		}
		_E00E();
		_E00D(_E001);
		_moddingItem._E000(_E001.ContainedItem, _E006);
		_E008();
		base.gameObject.SetActive(value: true);
	}

	private void _E005(ModdingScreenSlotView _E000)
	{
		if (!(_E000 != this))
		{
			_E007(_E000: false);
		}
	}

	private void _E006(ModdingScreenSlotView _E000)
	{
		_E007(_E000 == this);
		if (_E000 != this)
		{
			_dropDownButton.gameObject.SetActive(value: false);
		}
	}

	private void _E007(bool _E000)
	{
		_dropDownButton.image.sprite = Resources.Load<Sprite>((!_E000) ? _E914._E000(85917) : _E914._E000(85927));
		this.m__E003 = _E000;
	}

	private void _E008()
	{
		Color color = Color.magenta;
		switch (this._E000)
		{
		case EModClass.Functional:
			Color = ((!this._E002) ? new Color32(242, 242, 242, byte.MaxValue) : new Color32(214, 53, 53, byte.MaxValue));
			color = new Color32(87, 90, 90, byte.MaxValue);
			break;
		case EModClass.Gear:
			Color = ((!this._E002) ? new Color32(167, 249, 142, byte.MaxValue) : new Color32(214, 53, 53, byte.MaxValue));
			color = new Color32(144, 187, 127, byte.MaxValue);
			break;
		case EModClass.Master:
			Color = ((!this._E002) ? new Color32(16, 93, 165, byte.MaxValue) : new Color32(214, 53, 53, byte.MaxValue));
			color = new Color32(60, 102, 123, byte.MaxValue);
			break;
		}
		_boneNameBackground.color = ((!this._E002) ? Color.black : ((Color)new Color32(179, 27, 27, 220)));
		_boneName.color = ((!this._E002) ? Color.white : Color.black);
		_lineRenderer.SetColors(Color, Color);
		_justBorder.color = color;
		_moddingItem._E004((!this._E002) ? Color.white : ((Color)new Color32(96, 19, 19, byte.MaxValue)));
		string text = string.Empty;
		switch (this._E000)
		{
		case EModClass.Functional:
			text = ((_moddingItem._item == null) ? _E914._E000(85076) : _E914._E000(85108));
			break;
		case EModClass.Gear:
			text = ((_moddingItem._item == null) ? _E914._E000(85036) : _E914._E000(85040));
			break;
		case EModClass.Master:
			text = ((_moddingItem._item == null) ? _E914._E000(85223) : _E914._E000(84996));
			break;
		}
		_boneIcon.sprite = Resources.Load<Sprite>(_E914._E000(85214) + text);
		_boneIcon.SetNativeSize();
	}

	public void _E009(EModClass _E000)
	{
		bool flag = (_E000 & this._E000) != 0;
		base.gameObject.SetActive(flag);
		if (!flag && this.m__E003)
		{
			this.m__E001._E003();
			_dropDownButton.gameObject.SetActive(value: false);
		}
	}

	public void _E00A(Vector2 _E000)
	{
		_boneIcon.rectTransform.anchoredPosition = _E000;
		Vector3 position = this.m__E005.LineCamera.ScreenToWorldPoint(_E000);
		position.z++;
		_lineRenderer.SetPosition(0, position);
	}

	public void _E00B(Vector2 _E000)
	{
		_slotCircleIcon.anchoredPosition = _E000;
		Vector3 position = this.m__E005.LineCamera.ScreenToWorldPoint(_E000);
		position.z++;
		_lineRenderer.SetPosition(1, position);
	}

	public void _E00C(string _E000)
	{
		debugText.text = _E000;
	}

	private void _E00D(Slot _E000)
	{
		string[] source = _E000.Filters.SelectMany((_E24F obj) => obj.AcceptableNodes).ToArray();
		_E184 itemTemplates = _E049<_E25D>.Instance.ItemTemplates;
		IEnumerable<Type> source2 = source.Select((string key) => _E2A8.TypeTable.ContainsKey(key) ? _E2A8.TypeTable[key] : ((!itemTemplates.ContainsKey(key)) ? null : _E2A8.TypeTable[itemTemplates[key]._parent]));
		IEnumerable<Sprite> enumerable = (from sprite in source2.Select(ItemViewFactory._E005)
			where sprite != null
			select sprite).Distinct();
		foreach (Sprite item in enumerable)
		{
			Image image = UnityEngine.Object.Instantiate(Resources.Load<Image>(_E914._E000(48165)));
			image.transform.SetParent(_filtersContainer, worldPositionStays: false);
			image.sprite = item;
			image.SetNativeSize();
		}
	}

	private void _E00E()
	{
		for (int num = _filtersContainer.childCount - 1; num >= 0; num--)
		{
			UnityEngine.Object.DestroyImmediate(_filtersContainer.GetChild(num).gameObject);
		}
	}

	public void _E00F()
	{
		_E00E();
		this.m__E001._E000 -= _E006;
		this.m__E001._E001 -= _E005;
		base.gameObject.SetActive(value: false);
	}

	[CompilerGenerated]
	private static IEnumerable<string> _E010(_E24F _E000)
	{
		return _E000.AcceptableNodes;
	}

	[CompilerGenerated]
	private static bool _E011(Sprite _E000)
	{
		return _E000 != null;
	}
}
