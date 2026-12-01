using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Tabs;
using Assets.Scripts.UGUI.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DropDownBox : MonoBehaviour, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler, _E827
{
	[CompilerGenerated]
	private sealed class _E825
	{
		internal int _E000;

		internal DropDownBox _E001;

		internal void _E000()
		{
			_E001._E2D1(this._E000);
			_E001.OnValueChanged._E005();
			_E001._E000(!_E001.m__E000);
		}
	}

	[SerializeField]
	private Text _currentValueText;

	[SerializeField]
	private Button _button;

	[SerializeField]
	private RectTransform _openPanel;

	[SerializeField]
	private RectTransform _elementsContainer;

	[SerializeField]
	private Button _elementTemplate;

	[SerializeField]
	private LayoutElement _scrollRectLayoutElement;

	[SerializeField]
	private Image _buttonOpen;

	[SerializeField]
	private Image _buttonClosed;

	[SerializeField]
	private RectTransform _overlayLayer;

	[SerializeField]
	private float _maxVisibleHeight = 120f;

	private bool m__E000;

	private Action<float> m__E001;

	private bool m__E002;

	public _E5C5 OnValueChanged = new _E5C5();

	private Dictionary<string, bool> m__E003 = new Dictionary<string, bool>();

	[CompilerGenerated]
	private int m__E004;

	public int CurrentIndex
	{
		[CompilerGenerated]
		get
		{
			return this.m__E004;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E004 = value;
		}
	}

	private void Awake()
	{
		_button.onClick.AddListener(delegate
		{
			_E000(!this.m__E000);
		});
		HoverTrigger hoverTrigger = _openPanel.gameObject.AddComponent<HoverTrigger>();
		hoverTrigger._E000 += delegate
		{
			_E005(_E000: true);
		};
		hoverTrigger._E001 += delegate
		{
			_E005(_E000: false);
		};
		_openPanel.gameObject.SetActive(value: false);
		_E001();
	}

	private void _E000(bool _E000)
	{
		this.m__E000 = _E000;
		_buttonClosed.gameObject.SetActive(!_E000);
		_buttonOpen.gameObject.SetActive(_E000);
		_openPanel.gameObject.SetActive(_E000);
		_openPanel.SetParent((!_E000) ? base.transform : _overlayLayer, worldPositionStays: true);
		if (_E000)
		{
			for (int i = 0; i < this.m__E003.Keys.Count; i++)
			{
				Button button = UnityEngine.Object.Instantiate(_elementTemplate);
				HoverTooltipArea component = button.GetComponent<HoverTooltipArea>();
				if (component != null)
				{
					bool flag = this.m__E003.Values.ElementAt(i);
					component._E001(flag, _E001: false);
				}
				button.GetComponentsInChildren<Text>(includeInactive: true)[0].text = this.m__E003.Keys.ElementAt(i);
				button.transform.SetParent(_elementsContainer, worldPositionStays: false);
				int num = i;
				button.onClick.AddListener(delegate
				{
					_E2D1(num);
					OnValueChanged._E005();
					this._E000(!this.m__E000);
				});
				button.gameObject.SetActive(value: true);
			}
		}
		else
		{
			_E001();
		}
	}

	internal void _E001()
	{
		for (int num = _elementsContainer.childCount - 1; num >= 0; num--)
		{
			UnityEngine.Object.Destroy(_elementsContainer.GetChild(num).gameObject);
		}
	}

	public void _E002(string[] _E000)
	{
		this.m__E003.Clear();
		foreach (string key in _E000)
		{
			this.m__E003.Add(key, value: true);
		}
	}

	public void _E003(Dictionary<string, bool> _E000)
	{
		this.m__E003 = _E000;
	}

	public void _E2D1(float _E000, bool _E001 = true, float? _E002 = null, float? _E003 = null)
	{
		if (this.m__E003 != null && this.m__E003.Count != 0)
		{
			_E000 = ((!_E002.HasValue || !_E003.HasValue) ? Mathf.Clamp(_E000, 0f, this.m__E003.Count - 1) : Mathf.Clamp(_E000, _E002.Value, _E003.Value));
			CurrentIndex = (int)_E000;
			_currentValueText.text = this.m__E003.Keys.ElementAt(CurrentIndex);
			if (this.m__E001 != null && _E001)
			{
				this.m__E001(_E000);
			}
		}
	}

	public void _E2D2(Action<float> _E000)
	{
		this.m__E001 = _E000;
	}

	public float _E2D3()
	{
		return this.m__E000 ? 1 : 0;
	}

	private void Update()
	{
		_scrollRectLayoutElement.minHeight = Mathf.Min(_elementsContainer.sizeDelta.y, _maxVisibleHeight);
		if (Input.GetMouseButtonDown(0) && !this.m__E002 && this.m__E000)
		{
			_E000(_E000: false);
		}
	}

	internal void _E004()
	{
		_E000(_E000: false);
	}

	private void _E005(bool _E000)
	{
		this.m__E002 = _E000;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		_E000(!this.m__E000);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_E005(_E000: true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_E005(_E000: false);
	}

	[CompilerGenerated]
	private void _E006()
	{
		_E000(!this.m__E000);
	}

	[CompilerGenerated]
	private void _E007(PointerEventData _E000)
	{
		_E005(_E000: true);
	}

	[CompilerGenerated]
	private void _E008(PointerEventData _E000)
	{
		_E005(_E000: false);
	}
}
