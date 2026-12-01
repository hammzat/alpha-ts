using System;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SplitDialog : MonoBehaviour
{
	public enum ESplitDialogType
	{
		Int,
		Float,
		Step
	}

	[CompilerGenerated]
	private sealed class _E7FC
	{
		internal Action _E000;

		internal void _E000()
		{
			this._E000();
		}
	}

	[SerializeField]
	private RectTransform _shift;

	[SerializeField]
	private RectTransform _window;

	[SerializeField]
	private GameObject _captionPanel;

	[SerializeField]
	private Button _closeButton;

	[SerializeField]
	private Button _acceptButton;

	[SerializeField]
	private StepSlider _stepSlider;

	[SerializeField]
	private IntSlider _intSlider;

	[SerializeField]
	private Text _title;

	private Action<int> m__E000;

	private Action m__E001;

	public void Awake()
	{
		_captionPanel.AddComponent<DragTrigger>()._E000 += delegate(PointerEventData _E000)
		{
			_shift.transform.localPosition = _shift.transform.localPosition + (Vector3)_E000.delta;
			_E003();
		};
		_closeButton.onClick.AddListener(delegate
		{
			this.m__E001();
		});
	}

	public void _E000(string _E000, int _E001, Vector2 _E002, Action<int> _E003, Action _E004, ESplitDialogType _E005 = ESplitDialogType.Step)
	{
		this._E001(_E000, 1, _E001, 1, _E001, _E001, _E002, _E003, _E004, _E005);
	}

	public void _E001(string _E000, int _E001, int _E002, int _E003, int _E004, int _E005, Vector2 _E006, Action<int> _E007, Action _E008, ESplitDialogType _E009 = ESplitDialogType.Step)
	{
		base.gameObject.SetActive(value: true);
		_title.text = _E000;
		_shift.anchoredPosition = _E006;
		this._E003();
		this.m__E000 = _E007;
		this.m__E001 = _E008;
		switch (_E009)
		{
		case ESplitDialogType.Int:
		case ESplitDialogType.Float:
			this._E002(delegate
			{
				this.m__E000((int)_intSlider._E2D3());
			});
			_stepSlider.gameObject.SetActive(value: false);
			_intSlider.gameObject.SetActive(value: true);
			_intSlider._E003(_E001, _E002, _E003, _E004, _E005);
			break;
		case ESplitDialogType.Step:
			this._E002(delegate
			{
				this.m__E000((int)_stepSlider._E2D3());
			});
			_intSlider.gameObject.SetActive(value: false);
			_stepSlider.gameObject.SetActive(value: true);
			_stepSlider._E000(_E003, _E004, _E005);
			break;
		default:
			throw new ArgumentOutOfRangeException(_E914._E000(27425), _E009, null);
		}
	}

	private void _E002(Action _E000)
	{
		_acceptButton.onClick.RemoveAllListeners();
		_acceptButton.onClick.AddListener(delegate
		{
			_E000();
		});
	}

	private void _E003()
	{
		_window._E004((RectTransform)base.transform);
	}

	public void _E004()
	{
		base.gameObject.SetActive(value: false);
	}

	[CompilerGenerated]
	private void _E005(PointerEventData _E000)
	{
		_shift.transform.localPosition = _shift.transform.localPosition + (Vector3)_E000.delta;
		_E003();
	}

	[CompilerGenerated]
	private void _E006()
	{
		this.m__E001();
	}

	[CompilerGenerated]
	private void _E007()
	{
		this.m__E000((int)_intSlider._E2D3());
	}

	[CompilerGenerated]
	private void _E008()
	{
		this.m__E000((int)_stepSlider._E2D3());
	}
}
