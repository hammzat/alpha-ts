using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class SearchButton : Button
{
	[SerializeField]
	private Text _buttonCaption;

	[SerializeField]
	private GameObject _loader;

	[SerializeField]
	private GameObject _searchIcon;

	[SerializeField]
	private Button _stopSearchButton;

	private Action<bool> m__E000;

	protected override void Awake()
	{
		base.Awake();
		base.onClick.AddListener(delegate
		{
			this.m__E000(obj: true);
		});
		_stopSearchButton.onClick.AddListener(delegate
		{
			this.m__E000(obj: false);
		});
	}

	public void _E000(Action<bool> _E000)
	{
		this.m__E000 = _E000;
		_E001(_E000: true);
		_E002(_E000: false);
	}

	public void _E001(bool _E000)
	{
		base.enabled = _E000;
		GetComponent<CanvasGroup>().alpha = ((!_E000) ? 0.3f : 1f);
	}

	public void _E002(bool _E000)
	{
		_loader.SetActive(_E000);
		_searchIcon.SetActive(!_E000);
		_buttonCaption.text = ((!_E000) ? _E914._E000(45133)._E000().ToUpper() : _E914._E000(45122)._E000().ToUpper());
		_stopSearchButton.gameObject.SetActive(_E000);
		base.enabled = !_E000;
	}

	[CompilerGenerated]
	private void _E003()
	{
		this.m__E000(obj: true);
	}

	[CompilerGenerated]
	private void _E004()
	{
		this.m__E000(obj: false);
	}
}
