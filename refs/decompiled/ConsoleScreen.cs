using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using EFT.Tools;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ConsoleScreen : UIInputNode, IScrollHandler, IEventSystemHandler
{
	[CompilerGenerated]
	private sealed class _E6D7
	{
		internal string _E000;

		internal bool _E000(_E6D4 _E000)
		{
			return _E000._E000(this._E000);
		}
	}

	private new const int m__E000 = 60;

	public static List<_E6D4> Commands = new List<_E6D4>();

	[SerializeField]
	private InputField _enterCommandField;

	[SerializeField]
	private InputField _logInputField;

	[SerializeField]
	private Slider _consoleSlider;

	[SerializeField]
	private Text _conditionsLabel;

	private LinkedList<string> m__E001 = new LinkedList<string>();

	private LinkedList<string> m__E002 = new LinkedList<string>();

	private int m__E003;

	private Action m__E004;

	private Action<bool> m__E005;

	private int m__E006;

	private bool m__E007 = true;

	private bool m__E008 = true;

	private bool m__E009 = true;

	private List<string> m__E00A = new List<string>();

	[CompilerGenerated]
	private static Action<Match> m__E00B;

	[CompilerGenerated]
	private static Func<string, string, string> m__E00C;

	[CompilerGenerated]
	private static Func<_E6D4, string> m__E00D;

	private new int _E000
	{
		get
		{
			return this.m__E003;
		}
		set
		{
			this.m__E003 = value;
			_consoleSlider.value = this.m__E003;
		}
	}

	public new void _E000()
	{
		Application.logMessageReceived += _E001;
	}

	private void Awake()
	{
		_enterCommandField.onEndEdit.AddListener(_E005);
		_consoleSlider.onValueChanged.AddListener(delegate(float _E000)
		{
			this._E000 = (int)_E000;
			_E004();
		});
		Commands._E000(new _E6D4(_E914._E000(43521), delegate
		{
			IEnumerable<_E6D4> enumerable = Commands.OrderBy((_E6D4 obj) => obj._E002).Reverse();
			foreach (_E6D4 item in enumerable)
			{
				_E003(item._E002, _E002(_E914._E000(43746)));
			}
		}));
		Commands._E000(new _E6D4(_E914._E000(43524), delegate(Match _E000)
		{
			FPSCounter fPSCounter = UnityEngine.Object.FindObjectOfType<FPSCounter>();
			if (null == fPSCounter)
			{
				GameObject gameObject = new GameObject(_E914._E000(43687));
				UnityEngine.Object.DontDestroyOnLoad(gameObject);
				fPSCounter = gameObject.AddComponent<FPSCounter>();
			}
			string value = _E000.Groups[1].Value;
			if (int.TryParse(value, out var result))
			{
				fPSCounter.enabled = result > 0;
			}
		}));
	}

	private void _E001(string _E000, string _E001, LogType _E002)
	{
		if (_E002 == LogType.Log || _E002 == LogType.Warning)
		{
			return;
		}
		if (_E000.Length > 250)
		{
			_E000 = _E000.Substring(0, 250) + _E914._E000(43762);
		}
		string text = string.Concat(_E914._E000(10953), _E002, _E914._E000(43766), _E000);
		string empty = string.Empty;
		if (_E002 == LogType.Exception || _E002 == LogType.Error || _E002 == LogType.Assert)
		{
			text = _E001.Split('\n').Aggregate(text, (string text4, string text3) => text3 + _E914._E000(12001) + text4);
		}
		string[] array = text.Split('\n');
		foreach (string text2 in array)
		{
			switch (_E002)
			{
			case LogType.Warning:
				if (this.m__E007)
				{
					empty = ConsoleScreen._E002(_E914._E000(43769));
					_E003(text2, empty);
				}
				break;
			case LogType.Error:
			case LogType.Assert:
			case LogType.Exception:
				if (this.m__E008)
				{
					empty = ConsoleScreen._E002(_E914._E000(51663));
					_E003(text2, empty);
				}
				break;
			default:
				if (this.m__E009)
				{
					empty = ConsoleScreen._E002(_E914._E000(43746));
					_E003(text2, empty);
				}
				break;
			}
		}
	}

	private static string _E002(string _E000)
	{
		return _E914._E000(43748) + _E000 + _E914._E000(64006) + DateTime.Now.ToString(_E914._E000(43756)) + _E914._E000(43737);
	}

	public void _E003(string _E000, string _E001)
	{
		this.m__E001.AddFirst(_E000);
		this.m__E002.AddFirst(_E001);
		this.m__E006 = 0;
		if (this._E000 > 0)
		{
			this._E000 += _E000.Split('\n').Length;
		}
		if (base.isActiveAndEnabled)
		{
			_E004();
		}
	}

	private void _E004()
	{
		this.m__E003 = Mathf.Clamp(this._E000, 0, Mathf.Max(0, this.m__E001.Count));
		_conditionsLabel.text = string.Join(_E914._E000(12001), this.m__E002.Skip(this._E000).Take(60).ToArray());
		_logInputField.text = string.Join(_E914._E000(12001), this.m__E001.Skip(this._E000).Take(60).ToArray());
		_consoleSlider.maxValue = this.m__E001.Count;
	}

	public void _E005(string _E000)
	{
		if (!string.IsNullOrEmpty(_E000))
		{
			_enterCommandField.text = string.Empty;
			bool flag = false;
			if (Commands.Any((_E6D4 obj) => obj._E000(_E000)))
			{
				this.m__E00A.Add(_E000);
				_E003(_E000 + _E914._E000(43718), _E002(_E914._E000(51653)));
				flag = true;
			}
			if (!flag && _E000 != _E914._E000(43721) && _E000 != _E914._E000(43727) && _E000 != _E914._E000(43724))
			{
				this.m__E00A.Add(_E000);
				_E003(_E000 + _E914._E000(43697), _E002(_E914._E000(43769)));
			}
			_enterCommandField.ActivateInputField();
			_enterCommandField.Select();
		}
	}

	public void _E006(Action _E000, Action<bool> _E001 = null)
	{
		base.gameObject.SetActive(value: true);
		this.m__E004 = _E000;
		if (_E001 != null)
		{
			this.m__E005 = _E001;
		}
		_enterCommandField.ActivateInputField();
		_enterCommandField.Select();
		_E004();
	}

	public void _E007()
	{
		base.gameObject.SetActive(value: false);
	}

	private void OnEnable()
	{
		this._E000 = 0;
		_E004();
	}

	private void _E008()
	{
		if (this.m__E00A.Count > 0)
		{
			this.m__E006 = Mathf.Clamp(this.m__E006, 1, this.m__E00A.Count);
			_enterCommandField.text = this.m__E00A[this.m__E00A.Count - this.m__E006];
		}
	}

	public void LateUpdate()
	{
		if (this.m__E00A.Count > 0)
		{
			if (Input.GetKeyDown(KeyCode.UpArrow))
			{
				this.m__E006--;
				_E008();
			}
			else if (Input.GetKeyDown(KeyCode.DownArrow))
			{
				this.m__E006++;
				_E008();
			}
		}
		if (Input.GetKeyDown(KeyCode.BackQuote))
		{
			this.m__E004();
		}
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		if (command == ECommand.Escape)
		{
			this.m__E004();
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

	private void OnDestroy()
	{
		Application.logMessageReceived -= _E001;
	}

	public void OnScroll(PointerEventData eventData)
	{
		this._E000 += ((!(eventData.scrollDelta.y > 0f)) ? 2 : (-2));
		_consoleSlider.value = this._E000;
		_E004();
	}

	[CompilerGenerated]
	private void _E009(float _E000)
	{
		this._E000 = (int)_E000;
		_E004();
	}

	[CompilerGenerated]
	private void _E00A(Match _E000)
	{
		IEnumerable<_E6D4> enumerable = Commands.OrderBy((_E6D4 obj) => obj._E002).Reverse();
		foreach (_E6D4 item in enumerable)
		{
			_E003(item._E002, _E002(_E914._E000(43746)));
		}
	}

	[CompilerGenerated]
	private static void _E00B(Match _E000)
	{
		FPSCounter fPSCounter = UnityEngine.Object.FindObjectOfType<FPSCounter>();
		if (null == fPSCounter)
		{
			GameObject gameObject = new GameObject(_E914._E000(43687));
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			fPSCounter = gameObject.AddComponent<FPSCounter>();
		}
		string value = _E000.Groups[1].Value;
		if (int.TryParse(value, out var result))
		{
			fPSCounter.enabled = result > 0;
		}
	}

	[CompilerGenerated]
	private static string _E00C(string _E000, string _E001)
	{
		return _E001 + _E914._E000(12001) + _E000;
	}

	[CompilerGenerated]
	private static string _E00D(_E6D4 _E000)
	{
		return _E000._E002;
	}
}
