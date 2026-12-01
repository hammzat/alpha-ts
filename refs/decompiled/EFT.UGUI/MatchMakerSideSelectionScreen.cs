using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class MatchMakerSideSelectionScreen : UIScreen
{
	public enum ESideType
	{
		Pmc,
		Savage,
		Random
	}

	[CompilerGenerated]
	private sealed class _E7D3
	{
		internal Profile _E000;

		internal Action<ESideType> _E001;

		internal Action _E002;

		internal ESideType _E003;

		internal MatchMakerSideSelectionScreen _E004;

		internal void _E000()
		{
			_E004._E2D4();
			_E004.m__E003 = this._E000;
			_E004.m__E001 = _E001;
			_E004.m__E002 = _E002;
			_E004._sideDescriptionText.text = ((this._E000.Info.Side != EPlayerSide.Bear) ? _E914._E000(85849)._E000() : _E914._E000(85865)._E000());
			switch (_E003)
			{
			case ESideType.Pmc:
				_E004._pmcButton._E000 = true;
				break;
			case ESideType.Savage:
				_E004._savagesButton._E000 = true;
				break;
			case ESideType.Random:
				_E004._randomButton._E000 = true;
				break;
			}
			bool flag = false;
			_E004._randomButton.gameObject.SetActive(flag);
			_E004._randomIcon.gameObject.SetActive(flag);
			_E004._savagesButton.SpawnedObject.interactable = flag;
			_E004._playerModelView._E000(_E004.m__E003);
			_E004.UI._E000(_E004._playerModelView);
			_E004._savageBlockMessage._E001(10);
		}
	}

	[SerializeField]
	private UIButtonSpawner _nextButton;

	[SerializeField]
	private UIButtonSpawner _backButton;

	[SerializeField]
	private UIAnimatedToggleSpawner _randomButton;

	[SerializeField]
	private UIAnimatedToggleSpawner _savagesButton;

	[SerializeField]
	private UIAnimatedToggleSpawner _pmcButton;

	[SerializeField]
	private PlayerModelView _playerModelView;

	[SerializeField]
	private LocalizedText _savageBlockMessage;

	[SerializeField]
	private Text _sideDescriptionText;

	[SerializeField]
	private Image _randomIcon;

	[SerializeField]
	private Image _lockIcon;

	private new Action m__E000;

	private Action<ESideType> m__E001;

	private Action m__E002;

	private Profile m__E003;

	private ESideType m__E004;

	private void Awake()
	{
		_pmcButton.SpawnedObject.onValueChanged.AddListener(delegate
		{
			this.m__E004 = ESideType.Pmc;
		});
		_savagesButton.SpawnedObject.onValueChanged.AddListener(delegate
		{
			this.m__E004 = ESideType.Savage;
		});
		_randomButton.SpawnedObject.onValueChanged.AddListener(delegate
		{
			this.m__E004 = ESideType.Random;
		});
		_nextButton.SpawnedObject.onClick.AddListener(delegate
		{
			this.m__E001(this.m__E004);
		});
		_backButton.SpawnedObject.onClick.AddListener(delegate
		{
			this.m__E002();
		});
	}

	public void _E000(Profile _E000, ESideType _E001, Action<ESideType> _E002, Action _E003)
	{
		this.m__E000 = delegate
		{
			_E2D4();
			this.m__E003 = _E000;
			this.m__E001 = _E002;
			this.m__E002 = _E003;
			_sideDescriptionText.text = ((_E000.Info.Side != EPlayerSide.Bear) ? _E914._E000(85849)._E000() : _E914._E000(85865)._E000());
			switch (_E001)
			{
			case ESideType.Pmc:
				_pmcButton._E000 = true;
				break;
			case ESideType.Savage:
				_savagesButton._E000 = true;
				break;
			case ESideType.Random:
				_randomButton._E000 = true;
				break;
			}
			bool flag = false;
			_randomButton.gameObject.SetActive(flag);
			_randomIcon.gameObject.SetActive(flag);
			_savagesButton.SpawnedObject.interactable = flag;
			_playerModelView._E000(this.m__E003);
			UI._E000(_playerModelView);
			_savageBlockMessage._E001(10);
		};
		this.m__E000();
	}

	public override void _E2B7()
	{
		base._E2B7();
		this.m__E000();
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		if (command == ECommand.Escape)
		{
			this.m__E002();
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
	private void _E001(bool _E000)
	{
		this.m__E004 = ESideType.Pmc;
	}

	[CompilerGenerated]
	private void _E002(bool _E000)
	{
		this.m__E004 = ESideType.Savage;
	}

	[CompilerGenerated]
	private void _E003(bool _E000)
	{
		this.m__E004 = ESideType.Random;
	}

	[CompilerGenerated]
	private void _E004()
	{
		this.m__E001(this.m__E004);
	}

	[CompilerGenerated]
	private void _E005()
	{
		this.m__E002();
	}
}
