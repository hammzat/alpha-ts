using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class SideSelectionScreen : UIScreen
{
	[SerializeField]
	private PlayerModelView _bearModelView;

	[SerializeField]
	private PlayerModelView _usecModelView;

	[SerializeField]
	private Text _descriptionLabel;

	[SerializeField]
	private GameObject _bearGodLight;

	[SerializeField]
	private GameObject _usecGodLight;

	[SerializeField]
	private List<GameObject> _bearLights;

	[SerializeField]
	private List<GameObject> _usecLights;

	[SerializeField]
	private SideSelectionToggle _bearHoverTrigger;

	[SerializeField]
	private SideSelectionToggle _usecHoverTrigger;

	[SerializeField]
	private UIButtonSpawner _nextButton;

	[SerializeField]
	private UIButtonSpawner _backButton;

	[SerializeField]
	private CanvasGroup _canvasGroup;

	private new Action<EPlayerSide> m__E000;

	private Action m__E001;

	private Profile m__E002;

	private Profile m__E003;

	private bool m__E004;

	private EPlayerSide? m__E005;

	[CompilerGenerated]
	private static Action m__E006;

	[CompilerGenerated]
	private static Action m__E007;

	private void Awake()
	{
		_bearHoverTrigger._E000(_E004);
		_usecHoverTrigger._E000(_E004);
		_backButton.SpawnedObject.onClick.AddListener(_E003);
		_nextButton.SpawnedObject.onClick.AddListener(_E002);
	}

	public void _E000(Profile _E000, Profile _E001)
	{
		this.m__E002 = _E000;
		this.m__E003 = _E001;
	}

	public void _E001(Action<EPlayerSide> _E000, Action _E001)
	{
		_E2B7();
		_bearModelView._E000(this.m__E002, delegate
		{
		}, 3f);
		_usecModelView._E000(this.m__E003, delegate
		{
		}, 0.5f);
		UI._E000(_bearModelView);
		UI._E000(_usecModelView);
		_nextButton.SpawnedObject.gameObject.SetActive(value: false);
		this.m__E001 = _E001;
		this.m__E000 = _E000;
		this.m__E005 = null;
		_E005(string.Empty, _E001: false, _E002: false);
	}

	private void _E002()
	{
		if (this.m__E005.HasValue)
		{
			this.m__E000(this.m__E005.Value);
			Close();
		}
		else
		{
			Debug.LogError(_E914._E000(88749));
		}
	}

	private void _E003()
	{
		this.m__E001();
		SoftHide(_canvasGroup, delegate
		{
			Close();
			_usecHoverTrigger.isOn = false;
			_bearHoverTrigger.isOn = false;
		});
	}

	private void _E004(EPlayerSide _E000)
	{
		switch (_E000)
		{
		case EPlayerSide.Bear:
			this.m__E005 = _E000;
			_E005(_E914._E000(88711)._E000(), _E001: true, _E002: false);
			_nextButton.SpawnedObject.gameObject.SetActive(value: true);
			break;
		case EPlayerSide.Usec:
			this.m__E005 = _E000;
			_E005(_E914._E000(88953)._E000(), _E001: false, _E002: true);
			_nextButton.SpawnedObject.gameObject.SetActive(value: true);
			break;
		default:
			this.m__E005 = null;
			Debug.LogError(_E914._E000(88915) + _E000);
			break;
		}
	}

	private void _E005(string _E000, bool _E001, bool _E002)
	{
		_descriptionLabel.text = _E000;
		foreach (GameObject bearLight in _bearLights)
		{
			bearLight.SetActive(_E001);
		}
		foreach (GameObject usecLight in _usecLights)
		{
			usecLight.SetActive(_E002);
		}
		_bearGodLight.gameObject.SetActive(_E001);
		_usecGodLight.gameObject.SetActive(_E002);
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		if (command == ECommand.Escape)
		{
			_E003();
			return ETranslateResult.BlockAll;
		}
		return ETranslateResult.Block;
	}

	[CompilerGenerated]
	private static void _E006()
	{
	}

	[CompilerGenerated]
	private static void _E007()
	{
	}

	[CompilerGenerated]
	private void _E008()
	{
		Close();
		_usecHoverTrigger.isOn = false;
		_bearHoverTrigger.isOn = false;
	}
}
