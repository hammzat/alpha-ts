using System;
using System.Runtime.CompilerServices;
using EFT;
using EFT.UGUI;
using UnityEngine;
using UnityEngine.UI;

public class StatGroupView : UIElement
{
	[SerializeField]
	private Text _headerExperienceLabel;

	[SerializeField]
	private GameObject _headerGameObject;

	[SerializeField]
	private Text _caption;

	[SerializeField]
	private Image _icon;

	[SerializeField]
	private Transform _itemsContainer;

	[SerializeField]
	private StatItemView _statItemViewTemplate;

	[CompilerGenerated]
	private new _E833<Profile._E514._E515, StatItemView> m__E000;

	[CompilerGenerated]
	private new static Action<Profile._E514._E515, StatItemView> m__E001;

	private new _E833<Profile._E514._E515, StatItemView> _E000
	{
		[CompilerGenerated]
		get
		{
			return this.m__E000;
		}
		[CompilerGenerated]
		set
		{
			this.m__E000 = value;
		}
	}

	public void _E000(SessionResultStatistics._E7F1 _E000)
	{
		base._E000();
		if (!_headerGameObject.gameObject.activeSelf)
		{
			_headerGameObject.gameObject.SetActive(value: true);
		}
		_caption.text = _E000.Caption;
		this._E000 = UI._E006(_E000.StatItems, _statItemViewTemplate, _itemsContainer, delegate(Profile._E514._E515 obj, StatItemView _E001)
		{
			_E001._E000(obj);
		});
	}

	[CompilerGenerated]
	private static void _E001(Profile._E514._E515 _E000, StatItemView _E001)
	{
		_E001._E000(_E000);
	}
}
