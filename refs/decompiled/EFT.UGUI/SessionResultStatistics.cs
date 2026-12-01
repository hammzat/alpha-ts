using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class SessionResultStatistics : UIScreen
{
	public class _E7F1
	{
		public List<Profile._E514._E515> StatItems = new List<Profile._E514._E515>();

		public string Caption;
	}

	[SerializeField]
	private UIButtonSpawner _nextButton;

	[SerializeField]
	private UIButtonSpawner _backButton;

	[SerializeField]
	private StatisticsSpawn _statsSpawn;

	[SerializeField]
	private Image _preview;

	[SerializeField]
	private Text _locationName;

	private new Action m__E000;

	private Action m__E001;

	private void Awake()
	{
		_nextButton.SpawnedObject.onClick.AddListener(delegate
		{
			this.m__E000();
		});
		_backButton.SpawnedObject.onClick.AddListener(delegate
		{
			this.m__E001();
		});
	}

	public void _E000(Profile _E000, _E18C._E18D _E001, Action _E002, Action _E003)
	{
		_E2D4();
		this.m__E001 = _E003;
		this.m__E000 = _E002;
		_locationName.text = (_E001._Id + _E914._E000(1105))._E000();
		_statsSpawn._E000(_E000, StatisticsSpawn.Type.Session);
	}

	protected override ETranslateResult TranslateCommand(ECommand command)
	{
		if (command == ECommand.Escape)
		{
			this.m__E001();
			return ETranslateResult.BlockAll;
		}
		return ETranslateResult.Block;
	}

	[CompilerGenerated]
	private void _E001()
	{
		this.m__E000();
	}

	[CompilerGenerated]
	private void _E002()
	{
		this.m__E001();
	}
}
