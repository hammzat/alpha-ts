using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using EFT.InventoryLogic;
using UnityEngine;

namespace EFT.UGUI.DragAndDrop;

public class ContextMenu : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E785
	{
		internal _E7BA _E000;

		internal _E357 _E001;

		internal Item _E002;

		internal ContextMenu _E003;

		internal void _E000()
		{
			_E003._E00A();
			this._E000._E2CD(_E003.m__E002);
		}

		internal void _E001()
		{
			_E003.m__E000.InfoInteractions[EItemInfoButton.Examine]();
		}
	}

	[CompilerGenerated]
	private sealed class _E786
	{
		internal EItemInfoButton _E000;

		internal Action _E001;

		internal _E785 _E002;

		internal void _E000()
		{
			if (this._E000 == EItemInfoButton.Dispose)
			{
				_E002._E000._E2CF(_E001, (!_E002._E001._E0D6(_E002._E002)) ? _E914._E000(42007)._E000() : _E002._E002.ShortName);
			}
			else
			{
				_E001();
			}
		}
	}

	[CompilerGenerated]
	private sealed class _E787
	{
		internal _E494 _E000;

		internal _E28D _E001;

		internal int _E002;

		internal void _E000(int _E000)
		{
			_E049<SplitDialog>.Instance._E004();
			this._E000._E1C8(_E001, (float)_E000 / (float)_E002);
		}
	}

	[CompilerGenerated]
	private sealed class _E788
	{
		internal EItemInfoButton _E000;

		internal bool _E000(KeyValuePair<ContextMenuButton, EItemInfoButton> _E000)
		{
			return _E000.Value == this._E000;
		}
	}

	[CompilerGenerated]
	private sealed class _E789
	{
		internal EItemInfoButton _E000;

		internal bool _E000(KeyValuePair<ContextMenuButton, EItemInfoButton> _E000)
		{
			return _E000.Value == this._E000;
		}
	}

	[SerializeField]
	private InventoryScreen _inventoryScreen;

	[SerializeField]
	private TraderScreensGroup _traderScreen;

	[SerializeField]
	private ContextMenuButton _buttonTemplate;

	[SerializeField]
	private ContextMenuButton _disposeButtonTemplate;

	[SerializeField]
	private RectTransform _buttonsContainer;

	[SerializeField]
	private RectTransform _placeholder;

	[SerializeField]
	private Sprite _inspectSprite;

	private _E7AD m__E000;

	private readonly Dictionary<ContextMenuButton, EItemInfoButton> m__E001 = new Dictionary<ContextMenuButton, EItemInfoButton>();

	private ItemView m__E002;

	private Item m__E003;

	[CompilerGenerated]
	private static Action m__E004;

	public void _E000(Vector2 _E000)
	{
		base.gameObject.SetActive(value: true);
		_E006();
		base.transform.localPosition = _E000;
		_E003();
	}

	public void _E001(ItemView _E000, _E357 _E001, _E6A5 _E002, _E284[] _E003, _E284[] _E004, _E494 _E005, EIngameStatus _E006, Profile _E007)
	{
		this.m__E002 = _E000;
		Item item = this.m__E002.Item;
		List<EItemInfoButton> getItemInteractionButtons = item.GetItemInteractionButtons;
		bool flag = (_E003.Length > 0 && !_E347._E004(_E004).Contains(_E000.Item)) || (_E003.Length > 0 && _E347._E004(_E003).Contains(_E000.Item));
		_E284[] array = _E004.Concat(_E003).ToArray();
		this.m__E000 = new _E7AD(_E001, item, _E000, _inventoryScreen, array, _E005, _E006, _E002, flag, _E00A);
		object obj;
		if (_traderScreen == null)
		{
			_E7BA inventoryScreen = _inventoryScreen;
			obj = inventoryScreen;
		}
		else
		{
			obj = _traderScreen;
		}
		_E7BA obj2 = (_E7BA)obj;
		this._E007(_E914._E000(48376), _inspectSprite, delegate
		{
			_E00A();
			obj2._E2CD(this.m__E002);
		});
		if (_E006 == EIngameStatus.Trading)
		{
			this._E007(_E914._E000(48352), _E7AD._E013(EItemInfoButton.Examine), delegate
			{
				this.m__E000.InfoInteractions[EItemInfoButton.Examine]();
			}, EItemInfoButton.Examine);
		}
		else
		{
			for (int num = 0; num < getItemInteractionButtons.Count; num++)
			{
				int index = num;
				EItemInfoButton eItemInfoButton = getItemInteractionButtons.ElementAt(index);
				Action action = this.m__E000.InfoInteractions[eItemInfoButton];
				this._E007(eItemInfoButton.ToString(), _E7AD._E013(eItemInfoButton), delegate
				{
					if (eItemInfoButton == EItemInfoButton.Dispose)
					{
						obj2._E2CF(action, (!_E001._E0D6(item)) ? _E914._E000(42007)._E000() : item.ShortName);
					}
					else
					{
						action();
					}
				}, getItemInteractionButtons[index]);
			}
		}
		this.m__E000._E011(_E008, _E009);
	}

	private _E528 _E002(string _E000, float _E001 = 0f)
	{
		_E528 obj = new _E528(_E000, new _E51A._E520[0]);
		obj.Current = _E001;
		return obj;
	}

	private void _E003()
	{
		StaticManager.Instance._E001(0f, delegate
		{
			base.transform._E004(_placeholder);
		});
	}

	public static void _E004(_E494 _E000, _E28D _E001, Vector2 _E002)
	{
		int maxResource = _E001.MaxResource;
		int num = maxResource - _E001.hpPercent + 1;
		Vector2 vector = new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f);
		_E049<SplitDialog>.Instance._E001(_E914._E000(48360)._E000().ToUpper(), 1, maxResource, num, maxResource, maxResource, vector, delegate(int num2)
		{
			_E049<SplitDialog>.Instance._E004();
			_E000._E1C8(_E001, (float)num2 / (float)maxResource);
		}, delegate
		{
			_E049<SplitDialog>.Instance._E004();
		}, SplitDialog.ESplitDialogType.Int);
	}

	private void _E005(_E357 _E000, Item _E001)
	{
		_E362 obj = ((_E362)this.m__E002.Item.Parent).Grid._E002(_E001);
		if (obj != null)
		{
			_E000.Add(_E001, obj);
		}
	}

	private void _E006()
	{
		foreach (KeyValuePair<ContextMenuButton, EItemInfoButton> item in this.m__E001)
		{
			UnityEngine.Object.DestroyImmediate(item.Key.gameObject);
		}
		this.m__E001.Clear();
	}

	public void _E007(string _E000, Sprite _E001, Action _E002, EItemInfoButton _E003 = EItemInfoButton.Other)
	{
		ContextMenuButton contextMenuButton = ((_E003 != EItemInfoButton.Dispose) ? UnityEngine.Object.Instantiate(_buttonTemplate) : UnityEngine.Object.Instantiate(_disposeButtonTemplate));
		contextMenuButton.gameObject.SetActive(value: true);
		contextMenuButton.transform.SetParent(_buttonsContainer, worldPositionStays: false);
		contextMenuButton._E000(_E000, _E001, _E002);
		this.m__E001.Add(contextMenuButton, _E003);
	}

	private void _E008(EItemInfoButton _E000, bool _E001)
	{
		KeyValuePair<ContextMenuButton, EItemInfoButton> keyValuePair = this.m__E001.FirstOrDefault((KeyValuePair<ContextMenuButton, EItemInfoButton> keyValuePair2) => keyValuePair2.Value == _E000);
		if (keyValuePair.Key != null)
		{
			keyValuePair.Key._E001(_E001);
		}
	}

	private void _E009(EItemInfoButton _E000, bool _E001)
	{
		KeyValuePair<ContextMenuButton, EItemInfoButton> keyValuePair = this.m__E001.FirstOrDefault((KeyValuePair<ContextMenuButton, EItemInfoButton> keyValuePair2) => keyValuePair2.Value == _E000);
		if (keyValuePair.Key != null)
		{
			keyValuePair.Key.gameObject.SetActive(_E001);
		}
	}

	private void Update()
	{
		if (Input.GetMouseButtonUp(0) || Input.GetMouseButtonUp(1) || Input.GetMouseButtonUp(2))
		{
			_E00A();
		}
	}

	public void _E00A()
	{
		this.m__E000._E012();
		base.gameObject.SetActive(value: false);
	}

	[CompilerGenerated]
	private void _E00B()
	{
		base.transform._E004(_placeholder);
	}

	[CompilerGenerated]
	private static void _E00C()
	{
		_E049<SplitDialog>.Instance._E004();
	}
}
