using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Utilities;
using Assets.Scripts.UGUI.WeaponPreview;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UGUI.WeaponModding;

public class WeaponModdingScreen : UIInputNode
{
	[CompilerGenerated]
	private sealed class _E7E0
	{
		internal Weapon _E000;

		internal WeaponModdingScreen _E001;

		internal void _E000(string _E000)
		{
			if (this._E000 != null)
			{
				_E001._E007(this._E000);
				_E001._E002();
				_E001._E00F();
			}
		}
	}

	[CompilerGenerated]
	private sealed class _E7E1
	{
		internal Item _E000;

		internal float _E000()
		{
			return this._E000.GetTotalWeight;
		}

		internal string _E001()
		{
			return this._E000.GetTruncatedWeight;
		}
	}

	[CompilerGenerated]
	private sealed class _E7E2
	{
		internal Vector2 _E000;

		internal Vector2 _E000(Vector2 _E000)
		{
			return _E000 - this._E000;
		}
	}

	[SerializeField]
	private CameraViewporter _viewporter;

	[SerializeField]
	private RectTransform _slotsContainer;

	[SerializeField]
	private RectTransform _ellipseRect;

	[SerializeField]
	private WeaponPreview _weaponPreview;

	private new readonly Dictionary<Transform, ModdingScreenSlotView> m__E000 = new Dictionary<Transform, ModdingScreenSlotView>();

	[SerializeField]
	private DropDownMenu _menu;

	[SerializeField]
	private Toggle[] _modClassToggles;

	[SerializeField]
	private HighLightMesh _meshHighlighter;

	[SerializeField]
	private Text _weaponName;

	[SerializeField]
	private UIButtonSpawner _saveButton;

	[SerializeField]
	private GameObject _warningPanel;

	[SerializeField]
	private LocalizedText _warningLabel;

	[SerializeField]
	private Button _infoButton;

	[SerializeField]
	private Button _charPanelButton;

	[SerializeField]
	private CharacteristicPanel _charPanelTemplate;

	[SerializeField]
	private CharacteristicPanel _charDurability;

	[SerializeField]
	private CharacteristicPanel _charWeight;

	[SerializeField]
	private CompactCharacteristicPanel _compactCharTemplate;

	[SerializeField]
	private Transform _characteristicsPanel;

	[SerializeField]
	private Transform _infoButtonPanel;

	[SerializeField]
	private Transform _charPanelContainer;

	[SerializeField]
	private Transform _compactPanelContainer;

	[SerializeField]
	private SimpleTooltip _tooltip;

	public Camera LineCamera;

	private readonly _E214 m__E001 = new _E214();

	private Item m__E002;

	private _E357 m__E003;

	private _E355 m__E004;

	private Slot[] m__E005;

	private bool m__E006;

	private Transform[] m__E007;

	private EModClass m__E008;

	private Action m__E009;

	private Vector2 m__E00A;

	private bool m__E00B;

	public static _E23C _huiGrid;

	private Light[] m__E00C;

	[CompilerGenerated]
	private _E284[] m__E00D;

	[CompilerGenerated]
	private static Func<Light, bool> m__E00E;

	[CompilerGenerated]
	private static Func<_E353, bool> m__E00F;

	[CompilerGenerated]
	private static Func<_E353, bool> m__E010;

	[CompilerGenerated]
	private static Action<_E353, CharacteristicPanel> m__E011;

	[CompilerGenerated]
	private static Action<_E353, CompactCharacteristicPanel> m__E012;

	[CompilerGenerated]
	private static Func<Slot, bool> m__E013;

	[CompilerGenerated]
	private static Comparison<KeyValuePair<float, ModdingScreenSlotView>> m__E014;

	public _E284[] Collections
	{
		[CompilerGenerated]
		get
		{
			return this.m__E00D;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E00D = value;
		}
	}

	public void Start()
	{
		_saveButton.SpawnedObject.onClick.AddListener(delegate
		{
			this.m__E009();
		});
		DragTrigger dragTrigger = _viewporter.gameObject.AddComponent<DragTrigger>();
		dragTrigger._E000 += delegate(PointerEventData _E000)
		{
			_weaponPreview._E006(_E000.delta.x, _E000.delta.y);
			_E00F();
		};
		dragTrigger._E001 += delegate
		{
			this.m__E006 = true;
		};
		dragTrigger._E002 += delegate
		{
			this.m__E006 = false;
		};
		Toggle[] modClassToggles = _modClassToggles;
		foreach (Toggle toggle in modClassToggles)
		{
			toggle.onValueChanged.AddListener(delegate
			{
				_E002();
				_E00F();
			});
		}
		_E000(_infoButton);
		_E000(_charPanelButton);
		_E001(_characteristicsPanel.gameObject);
		_E001(_infoButtonPanel.gameObject);
	}

	private void _E000(Button _E000)
	{
		_E000.onClick.AddListener(delegate
		{
			_infoButtonPanel.gameObject.SetActive(!_infoButtonPanel.gameObject.activeSelf);
			_characteristicsPanel.gameObject.SetActive(!_characteristicsPanel.gameObject.activeSelf);
		});
	}

	private void _E001(GameObject _E000)
	{
		_E000.gameObject.AddComponent<DragTrigger>()._E000 += delegate(PointerEventData pointerEventData)
		{
			_infoButtonPanel.transform.localPosition = _infoButtonPanel.transform.localPosition + (Vector3)pointerEventData.delta;
			_characteristicsPanel.transform.localPosition = _characteristicsPanel.transform.localPosition + (Vector3)pointerEventData.delta;
		};
	}

	private void _E002()
	{
		this.m__E008 = (EModClass)((_modClassToggles[0].isOn ? 2 : 0) | (_modClassToggles[1].isOn ? 1 : 0) | (_modClassToggles[2].isOn ? 4 : 0));
		if (this.m__E000 == null)
		{
			return;
		}
		foreach (ModdingScreenSlotView value in this.m__E000.Values)
		{
			value._E009(this.m__E008);
		}
	}

	public void _E003(Item _E000, _E357 _E001, _E284[] _E002, Action _E003)
	{
		Collections = _E002;
		this.m__E00C = (from light2 in UnityEngine.Object.FindObjectsOfType<Light>().Except(GetComponentsInChildren<Light>(includeInactive: true))
			where light2.enabled
			select light2).ToArray();
		Light[] array = this.m__E00C;
		foreach (Light light in array)
		{
			light.enabled = false;
		}
		base.gameObject.SetActive(value: true);
		this.m__E009 = _E003;
		this.m__E003 = _E001;
		this.m__E004 = _E000.Parent._E000();
		this.m__E002 = _E000;
		this.m__E004._E008 += _E009;
		this.m__E004._E009 += _E00A;
		_weaponName.text = _E000.Name._E000();
		Weapon weapon = _E000 as Weapon;
		if (weapon != null)
		{
			_E006(weapon);
		}
		_weaponPreview._E000(_E000, delegate
		{
			if (weapon != null)
			{
				_E007(weapon);
				this._E002();
				_E00F();
			}
		});
		_weaponPreview._E005(-1f);
		_E00B();
		_E004(this.m__E002);
	}

	protected void AddViewList<TItem, TView>(IEnumerable<TItem> items, TView template, Transform container, Action<TItem, TView> showAction) where TView : UIElement
	{
		foreach (TItem item in items)
		{
			TView arg = UnityEngine.Object.Instantiate(template);
			arg.transform.SetParent(container, worldPositionStays: false);
			showAction(item, arg);
		}
	}

	private void _E004(Item _E000)
	{
		_E000._E0CD();
		List<_E353> items = this.m__E002.Qualities.Where((_E353 obj3) => obj3.DisplayType == EQualityDisplayType.FullBar).ToList();
		List<_E353> items2 = this.m__E002.Qualities.Where((_E353 obj3) => obj3.DisplayType == EQualityDisplayType.Compact).ToList();
		AddViewList(items, _charPanelTemplate, _charPanelContainer, delegate(_E353 obj3, CharacteristicPanel _E001)
		{
			_E001._E000(obj3);
		});
		AddViewList(items2, _compactCharTemplate, _charPanelContainer, delegate(_E353 obj3, CompactCharacteristicPanel _E001)
		{
			_E001._E000(obj3);
		});
		_charDurability._E000(_E000.Qualities.ElementAt(0));
		_E354 obj = new _E354(_E914._E000(85168));
		obj.Name = _E914._E000(85168)._E000();
		obj.Range = new Vector2(0f, 15f);
		obj.Base = () => _E000.GetTotalWeight;
		obj.StringValue = () => _E000.GetTruncatedWeight;
		_E354 obj2 = obj;
		_charWeight._E000(obj2);
	}

	public void _E005()
	{
		this.m__E004._E008 -= _E009;
		this.m__E004._E009 -= _E00A;
		Light[] array = this.m__E00C;
		foreach (Light light in array)
		{
			if (light != null)
			{
				light.enabled = true;
			}
		}
		_E008();
		_meshHighlighter.Target = null;
		foreach (Transform item in _compactPanelContainer)
		{
			item.gameObject.SetActive(value: false);
		}
		foreach (Transform item2 in _charPanelContainer)
		{
			item2.gameObject.SetActive(value: false);
		}
		if (_tooltip.isActiveAndEnabled)
		{
			_tooltip.Close();
		}
		if ((this.m__E002 as _E284).GetMissingVitalParts.Any())
		{
			this.m__E003._E0D0(this.m__E002);
		}
		base.gameObject.SetActive(value: false);
	}

	private void _E006(Weapon _E000)
	{
		this.m__E005 = _E000.AllSlots.Where((Slot slot) => !slot.Id.StartsWith(_E914._E000(14776)) && slot.Id != _E914._E000(53749)).ToArray();
	}

	private void _E007(Weapon _E000)
	{
		ContainerCollectionView componentInChildren = _weaponPreview.GetComponentInChildren<ContainerCollectionView>();
		Slot[] array = this.m__E005;
		foreach (Slot slot in array)
		{
			Transform transform = componentInChildren._E004(slot).transform;
			if (transform != null)
			{
				ModdingScreenSlotView moddingScreenSlotView = UnityEngine.Object.Instantiate(Resources.Load<ModdingScreenSlotView>(_E914._E000(85177)));
				moddingScreenSlotView.transform.SetParent(_slotsContainer, worldPositionStays: false);
				moddingScreenSlotView.transform.localScale = Vector3.one;
				moddingScreenSlotView.transform.localPosition = Vector3.zero;
				((RectTransform)moddingScreenSlotView.transform).sizeDelta = Vector3.zero;
				moddingScreenSlotView._E004(this, slot, _E000, _menu, transform, this.m__E003, !this.m__E003._E0D6(slot.ContainedItem));
				moddingScreenSlotView._E003(_E000.GetVitalParts.Contains(slot) && this.m__E003._E000(_E000), _tooltip);
				this.m__E000[transform] = moddingScreenSlotView;
			}
			else
			{
				Debug.LogWarning(_E914._E000(85144) + slot.Id + _E914._E000(53682));
			}
		}
	}

	private void _E008()
	{
		foreach (ModdingScreenSlotView value in this.m__E000.Values)
		{
			value._E00F();
			UnityEngine.Object.DestroyImmediate(value.gameObject);
		}
		this.m__E000.Clear();
		_menu._E003();
	}

	private void _E009(_E334 _E000)
	{
		_E360 obj = _E000.To as _E360;
		if (_E000.Status == CommandStatus.Succeed && obj != null)
		{
			if (this.m__E005.Contains(obj.Slot))
			{
				_E00C();
			}
			_E00B();
			this.m__E002._E0CD();
		}
	}

	private void _E00A(_E335 _E000)
	{
		_E360 obj = _E000.From as _E360;
		if (_E000.Status == CommandStatus.Succeed && obj != null)
		{
			if (this.m__E005.Contains(obj.Slot))
			{
				_E00C();
			}
			_E00B();
			this.m__E002._E0CD();
		}
	}

	private void _E00B()
	{
		_warningPanel.SetActive(value: false);
		Slot slot = (this.m__E002 as _E284).GetMissingVitalParts.LastOrDefault();
		if (slot != null)
		{
			_warningPanel.SetActive(value: true);
			_warningLabel._E001(slot.Id._E000());
		}
	}

	private void _E00C()
	{
		_E008();
		_E006(this.m__E002 as Weapon);
		_weaponPreview._E000(this.m__E002, delegate
		{
			_E007(this.m__E002 as Weapon);
			_E002();
			_E00F();
		});
	}

	private void Update()
	{
		Cursor.visible = !this.m__E006;
		if (this.m__E00B)
		{
			return;
		}
		if (!this.m__E006 && Physics.Raycast(_viewporter.targetCamera.ScreenPointToRay(Input.mousePosition), out var hitInfo, LayerMask.NameToLayer(_E914._E000(47120))))
		{
			Transform transform = hitInfo.collider.transform;
			if (this.m__E000.TryGetValue(transform, out var value))
			{
				_E00D(transform, value.Color);
			}
		}
		else
		{
			_E00E();
		}
	}

	public void _E00D(Transform _E000, Color _E001, bool _E002 = false)
	{
		if (_E002)
		{
			this.m__E00B = true;
		}
		_meshHighlighter.Target = _E000;
		_meshHighlighter.enabled = true;
		_meshHighlighter.Color = _E001;
	}

	public void _E00E(bool _E000 = false)
	{
		if (_E000)
		{
			this.m__E00B = false;
		}
		_meshHighlighter.Target = null;
		_meshHighlighter.enabled = false;
	}

	private void _E00F()
	{
		this.m__E00A = ((RectTransform)_viewporter.transform).rect.size * 0.5f;
		float num = _ellipseRect.rect.width * 0.5f;
		float num2 = _ellipseRect.rect.height * 0.5f;
		if (this.m__E000.Count <= 0)
		{
			return;
		}
		List<KeyValuePair<float, ModdingScreenSlotView>> list = new List<KeyValuePair<float, ModdingScreenSlotView>>(this.m__E000.Count);
		foreach (KeyValuePair<Transform, ModdingScreenSlotView> item in this.m__E000)
		{
			ModdingScreenSlotView value = item.Value;
			if (value.gameObject.activeSelf)
			{
				Vector2 vector = _viewporter._E001(item.Key.position);
				value._E00A(vector);
				Vector2[] array = ((!_E5BD.True) ? _E018(new Vector2[1] { vector }, this.m__E00A, num, num2) : _E011(new Vector2[1] { vector }, this.m__E00A, num, num2));
				float num3 = _E012(array[0], this.m__E00A, num, num2);
				float key = _E015(num3, num, num2);
				list.Add(new KeyValuePair<float, ModdingScreenSlotView>(key, value));
			}
		}
		if (list.Count == 0)
		{
			return;
		}
		list.Sort((KeyValuePair<float, ModdingScreenSlotView> _E000, KeyValuePair<float, ModdingScreenSlotView> _E001) => _E000.Key.CompareTo(_E001.Key));
		List<KeyValuePair<float, ModdingScreenSlotView>> list2 = _E846._E001(list, 110f, this.m__E001._E002(num2, num));
		foreach (KeyValuePair<float, ModdingScreenSlotView> item2 in list2)
		{
			item2.Value._E00B(_E013(_E017(item2.Key, num, num2), this.m__E00A, num, num2));
		}
	}

	private static Vector2 _E010(float _E000, float _E001, float _E002)
	{
		float num = Mathf.Sin(_E000);
		float num2 = Mathf.Cos(_E000);
		float num3 = 1f / Mathf.Sqrt(_E002 * _E002 * num2 * num2 + _E001 * _E001 * num * num);
		float x = num3 * _E001 * _E002 * num2;
		float y = num3 * _E001 * _E002 * num;
		return new Vector2(x, y);
	}

	private static Vector2[] _E011(Vector2[] _E000, Vector2 _E001, float _E002, float _E003)
	{
		if (_E002 <= 0f || _E003 <= 0f)
		{
			throw new ArgumentException(_E914._E000(85122));
		}
		if (_E002 < _E003)
		{
			throw new ArgumentException(_E914._E000(85349));
		}
		int num = _E000.Length;
		Vector2[] array = new Vector2[num];
		float num2 = _E002 * _E002;
		float num3 = _E003 * _E003;
		float num4 = _E002 * _E003;
		for (int i = 0; i < num; i++)
		{
			float f = Mathf.Atan2(_E000[i].y - _E001.y, _E000[i].x - _E001.x);
			float num5 = Mathf.Sin(f);
			float num6 = Mathf.Cos(f);
			float num7 = 1f / Mathf.Sqrt(num3 * num6 * num6 + num2 * num5 * num5);
			float num8 = num7 * num4;
			array[i].x = num8 * num6;
			array[i].y = num8 * num5;
		}
		for (int j = 0; j < array.Length; j++)
		{
			array[j] += _E001;
		}
		return array;
	}

	private static float _E012(Vector2 _E000, Vector2 _E001, float _E002, float _E003)
	{
		Vector2 vector = _E000 - _E001;
		return Mathf.Atan2(vector.y * _E002, vector.x * _E003);
	}

	private static Vector2 _E013(float _E000, Vector2 _E001, float _E002, float _E003)
	{
		return new Vector2(Mathf.Cos(_E000) * _E002, Mathf.Sin(_E000) * _E003) + _E001;
	}

	private static float _E014(float _E000, float _E001, float _E002)
	{
		return _E000 * _E001;
	}

	private float _E015(float _E000, float _E001, float _E002)
	{
		return this.m__E001._E000(_E002, _E001, _E000 * 57.29578f);
	}

	private static float _E016(float _E000, float _E001, float _E002)
	{
		return _E000 / _E001;
	}

	private float _E017(float _E000, float _E001, float _E002)
	{
		return this.m__E001._E001(_E002, _E001, _E000) * ((float)Math.PI / 180f);
	}

	private static Vector2[] _E018(Vector2[] _E000, Vector2 _E001, float _E002, float _E003)
	{
		if (_E002 <= 0f || _E003 <= 0f)
		{
			throw new ArgumentException(_E914._E000(85122));
		}
		if (_E002 < _E003)
		{
			throw new ArgumentException(_E914._E000(85349));
		}
		int num = _E000.Length;
		Vector2[] array = new Vector2[num];
		float num2 = _E002 * _E002;
		float num3 = _E003 * _E003;
		float num4 = (_E002 - _E003) * (_E002 + _E003);
		float num5 = 1f / num4;
		Vector2[] array2 = _E000.Select((Vector2 vector) => vector - _E001).ToArray();
		for (int num6 = 0; num6 < num; num6++)
		{
			float num7 = Mathf.Abs(array2[num6].x);
			float num8 = Mathf.Abs(array2[num6].y);
			float num9 = Mathf.Max(_E002 * num7 - num4, _E003 * num8);
			if (num9 <= 0f && num4 <= 0f)
			{
				array[num6].x = 0f;
				array[num6].y = _E003;
				continue;
			}
			if (num9 <= 0f)
			{
				array[num6].x = num2 * array2[num6].x * num5;
				float num10 = _E002 * num7 * num5;
				float num11 = 1f - num10 * num10;
				array[num6].y = ((!(num11 > 0f)) ? 0f : (_E003 * Mathf.Sqrt(num11)));
				continue;
			}
			for (int num12 = 1; num12 < 100; num12++)
			{
				float num13 = 1f / num9;
				float num14 = 1f / (num9 + num4);
				float num15 = _E002 * num7 * num14;
				num15 *= num15;
				float num16 = _E003 * num8 * num13;
				num16 *= num16;
				float num17 = num15 + num16 - 1f;
				if (num17 <= 0f)
				{
					break;
				}
				float num18 = -2f * (num15 * num14 + num16 * num13);
				float num19 = num17 / num18;
				if (num9 == num9 - num19)
				{
					break;
				}
				num9 -= num19;
			}
			float num20 = num2 * num7 / (num9 + num4);
			float num21 = num20 / _E002;
			float num22 = 1f - num21 * num21;
			float num23 = ((!(num22 > 0f)) ? 0f : (_E003 * Mathf.Sqrt(num22)));
			float num24 = num3 * num8 / num9;
			float num25 = num24 / _E003;
			float num26 = 1f - num25 * num25;
			float num27 = ((!(num26 > 0f)) ? 0f : (_E002 * Mathf.Sqrt(num26)));
			float num28 = (num20 - num7) * (num20 - num7) + (num23 - num8) * (num23 - num8);
			float num29 = (num27 - num7) * (num27 - num7) + (num24 - num8) * (num24 - num8);
			if (num28 < num29)
			{
				array[num6].x = num20;
				array[num6].y = num23;
			}
			else
			{
				array[num6].x = num27;
				array[num6].y = num24;
			}
			if (array2[num6].x < 0f)
			{
				array[num6].x = 0f - array[num6].x;
			}
			if (array2[num6].y < 0f)
			{
				array[num6].y = 0f - array[num6].y;
			}
		}
		for (int num30 = 0; num30 < array.Length; num30++)
		{
			array[num30] += _E001;
		}
		return array;
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		if (command == ECommand.Escape)
		{
			this.m__E009();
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

	[CompilerGenerated]
	private void _E019()
	{
		this.m__E009();
	}

	[CompilerGenerated]
	private void _E01A(PointerEventData _E000)
	{
		_weaponPreview._E006(_E000.delta.x, _E000.delta.y);
		_E00F();
	}

	[CompilerGenerated]
	private void _E01B(PointerEventData _E000)
	{
		this.m__E006 = true;
	}

	[CompilerGenerated]
	private void _E01C(PointerEventData _E000)
	{
		this.m__E006 = false;
	}

	[CompilerGenerated]
	private void _E01D(bool _E000)
	{
		_E002();
		_E00F();
	}

	[CompilerGenerated]
	private void _E01E()
	{
		_infoButtonPanel.gameObject.SetActive(!_infoButtonPanel.gameObject.activeSelf);
		_characteristicsPanel.gameObject.SetActive(!_characteristicsPanel.gameObject.activeSelf);
	}

	[CompilerGenerated]
	private void _E01F(PointerEventData _E000)
	{
		_infoButtonPanel.transform.localPosition = _infoButtonPanel.transform.localPosition + (Vector3)_E000.delta;
		_characteristicsPanel.transform.localPosition = _characteristicsPanel.transform.localPosition + (Vector3)_E000.delta;
	}

	[CompilerGenerated]
	private static bool _E020(Light _E000)
	{
		return _E000.enabled;
	}

	[CompilerGenerated]
	private static bool _E021(_E353 _E000)
	{
		return _E000.DisplayType == EQualityDisplayType.FullBar;
	}

	[CompilerGenerated]
	private static bool _E022(_E353 _E000)
	{
		return _E000.DisplayType == EQualityDisplayType.Compact;
	}

	[CompilerGenerated]
	private static void _E023(_E353 _E000, CharacteristicPanel _E001)
	{
		_E001._E000(_E000);
	}

	[CompilerGenerated]
	private static void _E024(_E353 _E000, CompactCharacteristicPanel _E001)
	{
		_E001._E000(_E000);
	}

	[CompilerGenerated]
	private static bool _E025(Slot _E000)
	{
		return !_E000.Id.StartsWith(_E914._E000(14776)) && _E000.Id != _E914._E000(53749);
	}

	[CompilerGenerated]
	private void _E026(string _E000)
	{
		_E007(this.m__E002 as Weapon);
		_E002();
		_E00F();
	}

	[CompilerGenerated]
	private static int _E027(KeyValuePair<float, ModdingScreenSlotView> _E000, KeyValuePair<float, ModdingScreenSlotView> _E001)
	{
		return _E000.Key.CompareTo(_E001.Key);
	}
}
