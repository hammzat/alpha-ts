using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class CharacterSelectionStartScreen : MonoBehaviour
{
	public enum PMC
	{
		USEC,
		BEAR
	}

	[SerializeField]
	private Button _acceptButton;

	[SerializeField]
	private Button _backButton;

	[SerializeField]
	private AnimatedToggle _usecButton;

	[SerializeField]
	private AnimatedToggle _bearButton;

	private Action<PMC> m__E000;

	private Action m__E001;

	private PMC m__E002;

	private void Awake()
	{
		_acceptButton.onClick.AddListener(delegate
		{
			this.m__E000(this.m__E002);
		});
		_backButton.onClick.AddListener(delegate
		{
			this.m__E001();
		});
		_usecButton.onValueChanged.AddListener(delegate
		{
			this.m__E002 = PMC.USEC;
		});
		_bearButton.onValueChanged.AddListener(delegate
		{
			this.m__E002 = PMC.BEAR;
		});
	}

	public void _E000(Action<PMC> _E000, Action _E001)
	{
		this.m__E000 = _E000;
		this.m__E001 = _E001;
		base.gameObject.SetActive(value: true);
	}

	public void _E001()
	{
		base.gameObject.SetActive(value: false);
	}

	[CompilerGenerated]
	private void _E002()
	{
		this.m__E000(this.m__E002);
	}

	[CompilerGenerated]
	private void _E003()
	{
		this.m__E001();
	}

	[CompilerGenerated]
	private void _E004(bool _E000)
	{
		this.m__E002 = PMC.USEC;
	}

	[CompilerGenerated]
	private void _E005(bool _E000)
	{
		this.m__E002 = PMC.BEAR;
	}
}
