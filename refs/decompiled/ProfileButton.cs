using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class ProfileButton : UIElement
{
	[SerializeField]
	private Button _inventoryButton;

	[SerializeField]
	private Button _dressRoomButton;

	[SerializeField]
	private Text _profileName;

	private new Action m__E000;

	private new Action m__E001;

	private void Awake()
	{
		_inventoryButton.onClick.AddListener(delegate
		{
			this.m__E000();
		});
		_dressRoomButton.onClick.AddListener(delegate
		{
			this.m__E001();
		});
	}

	public void _E000(string _E000, Action _E001, Action _E002)
	{
		base._E000();
		_profileName.text = _E000;
		this.m__E000 = _E001;
		this.m__E001 = _E002;
	}

	[CompilerGenerated]
	private new void _E001()
	{
		this.m__E000();
	}

	[CompilerGenerated]
	private void _E002()
	{
		this.m__E001();
	}
}
