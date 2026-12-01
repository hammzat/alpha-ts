using System;
using System.Collections;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Utilities;
using EFT.UGUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MessageWindow : MonoBehaviour
{
	[SerializeField]
	private RectTransform _windowTransform;

	[SerializeField]
	private GameObject _captionPanel;

	[SerializeField]
	private Button _closeButton;

	[SerializeField]
	private UIButtonSpawner _acceptButton;

	[SerializeField]
	private UIButtonSpawner _cancelButton;

	[SerializeField]
	private Text _title;

	[SerializeField]
	private Text _message;

	private Action m__E000;

	private Action m__E001;

	private Coroutine m__E002;

	[CompilerGenerated]
	private string m__E003;

	public string Description
	{
		[CompilerGenerated]
		get
		{
			return this.m__E003;
		}
		[CompilerGenerated]
		private set
		{
			this.m__E003 = value;
		}
	}

	public void Awake()
	{
		_captionPanel.AddComponent<DragTrigger>()._E000 += delegate(PointerEventData _E000)
		{
			_windowTransform.transform.localPosition = _windowTransform.transform.localPosition + (Vector3)_E000.delta;
			_E001();
		};
		_closeButton.onClick.AddListener(delegate
		{
			this.m__E001();
		});
		_acceptButton.SpawnedObject.onClick.AddListener(delegate
		{
			this.m__E000();
		});
		if (_cancelButton != null)
		{
			_cancelButton.SpawnedObject.onClick.AddListener(delegate
			{
				this.m__E001();
			});
		}
	}

	public void _E000(Vector2 _E000, string _E001, string _E002, Action _E003, Action _E004, float _E005 = 0f)
	{
		base.gameObject.SetActive(value: true);
		this.m__E000 = _E003;
		this.m__E001 = _E004;
		Description = _E002;
		_title.text = _E001;
		_message.text = _E002;
		_windowTransform.anchoredPosition = Vector2.zero;
		this._E001();
		if (this.m__E002 != null)
		{
			StopCoroutine(this.m__E002);
		}
		if (_E005 > 0f)
		{
			this.m__E002 = StartCoroutine(this._E002(DateTime.Now.AddSeconds(_E005), _E004));
		}
	}

	private void _E001()
	{
		_windowTransform.transform._E004((RectTransform)base.transform);
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Y))
		{
			this.m__E000();
		}
		else if (Input.GetKeyDown(KeyCode.N))
		{
			this.m__E001();
		}
	}

	private IEnumerator _E002(DateTime _E000, Action _E001)
	{
		while (DateTime.Now < _E000)
		{
			_message.text = Description + _E914._E000(48156) + (int)(_E000 - DateTime.Now).TotalSeconds + _E914._E000(24357) + _E914._E000(11596)._E000();
			yield return null;
		}
		_E001();
	}

	public void _E003()
	{
		base.gameObject.SetActive(value: false);
	}

	[CompilerGenerated]
	private void _E004(PointerEventData _E000)
	{
		_windowTransform.transform.localPosition = _windowTransform.transform.localPosition + (Vector3)_E000.delta;
		_E001();
	}

	[CompilerGenerated]
	private void _E005()
	{
		this.m__E001();
	}

	[CompilerGenerated]
	private void _E006()
	{
		this.m__E000();
	}

	[CompilerGenerated]
	private void _E007()
	{
		this.m__E001();
	}
}
