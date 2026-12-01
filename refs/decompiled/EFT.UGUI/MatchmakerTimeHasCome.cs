using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class MatchmakerTimeHasCome : UIScreen
{
	[CompilerGenerated]
	private sealed class _E7D7
	{
		internal _E18C._E18D _E000;

		internal _E6A0 _E001;

		internal Action _E002;

		internal MatchMakerSideSelectionScreen.ESideType _E003;

		internal MatchmakerTimeHasCome _E004;

		internal void _E000()
		{
			_E004._E2D4(_E000: true);
			_E004._bannersPanel._E000(this._E000, _E001);
			_E004._E001(_E000: true);
			_E004.m__E002 = _E002;
			_E004.m__E000 = DateTime.Now;
			_E004._locationName.text = ((this._E000 == null) ? _E914._E000(85556) : (this._E000._Id + _E914._E000(1105)))._E000();
			_E004._levelPanel._E000(_E001.Session.Profile.Info.Level);
			if (_E003 == MatchMakerSideSelectionScreen.ESideType.Savage)
			{
				_E004._savageImage.SetActive(value: true);
			}
			else
			{
				_E004._savageImage.SetActive(value: false);
				_E004._playerModelView._E000(_E001.Session.Profile);
				_E004.UI._E000(_E004._playerModelView);
			}
			_E004.m__E003 = string.Format(_E914._E000(85784), _E914._E000(85765)._E000());
		}
	}

	[SerializeField]
	private PlayerModelView _playerModelView;

	[SerializeField]
	private GameObject _savageImage;

	[SerializeField]
	private Text _locationName;

	[SerializeField]
	private Image _preview;

	[SerializeField]
	private PlayerLevelPanel _levelPanel;

	[SerializeField]
	private MatchmakerBannersPanel _bannersPanel;

	[SerializeField]
	private Text _deployingText;

	[SerializeField]
	private UIButtonSpawner _cancelButton;

	private new DateTime m__E000;

	private Action m__E001;

	private Action m__E002;

	private string m__E003;

	private void Awake()
	{
		_cancelButton.SpawnedObject.onClick.AddListener(delegate
		{
			this.m__E002();
		});
	}

	public void _E000(_E6A0 _E000, MatchMakerSideSelectionScreen.ESideType _E001, _E18C._E18D _E002, Action _E003)
	{
		this.m__E001 = delegate
		{
			_E2D4(_E000: true);
			_bannersPanel._E000(_E002, _E000);
			this._E001(_E000: true);
			this.m__E002 = _E003;
			this.m__E000 = DateTime.Now;
			_locationName.text = ((_E002 == null) ? _E914._E000(85556) : (_E002._Id + _E914._E000(1105)))._E000();
			_levelPanel._E000(_E000.Session.Profile.Info.Level);
			if (_E001 == MatchMakerSideSelectionScreen.ESideType.Savage)
			{
				_savageImage.SetActive(value: true);
			}
			else
			{
				_savageImage.SetActive(value: false);
				_playerModelView._E000(_E000.Session.Profile);
				UI._E000(_playerModelView);
			}
			this.m__E003 = string.Format(_E914._E000(85784), _E914._E000(85765)._E000());
		};
		this.m__E001();
	}

	public override void _E2B7()
	{
		base._E2B7();
		this.m__E001();
	}

	public void _E001(bool _E000)
	{
		_cancelButton.gameObject.SetActive(_E000);
	}

	public void _E002(string _E000, float? _E001 = null)
	{
		this.m__E003 = ((!_E001.HasValue) ? string.Format(_E914._E000(85784), _E000._E000()) : string.Format(_E914._E000(85802), _E000._E000(), Mathf.RoundToInt(_E001.Value * 100f)));
	}

	private void Update()
	{
		TimeSpan timeSpan = DateTime.Now - this.m__E000;
		_deployingText.text = this.m__E003 + _E914._E000(7270) + string.Format(_E914._E000(47417), (int)timeSpan.TotalMinutes, timeSpan.Seconds) + _E914._E000(7275);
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

	[CompilerGenerated]
	private void _E003()
	{
		this.m__E002();
	}
}
