using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UGUI.Handbook_Screen;

public class EntityListElement : MonoBehaviour
{
	[SerializeField]
	private Text _entityName;

	[SerializeField]
	private Toggle _toggle;

	[SerializeField]
	private Entity _entity;

	[CompilerGenerated]
	private Action m__E000;

	internal Action _E000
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

	public void _E000(HandbookScreen._E79D _E000, Transform _E001)
	{
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(value: true);
		}
		base.transform.SetParent(_E001, worldPositionStays: false);
		int num = HandbookScreen._E002(_E000.Id, _E000.Children);
		_entityName.text = _E000.Name + ((num > 0) ? (_E914._E000(7270) + num + _E914._E000(7275)) : string.Empty);
		_toggle.group = _E001.GetComponent<ToggleGroup>();
		_toggle.onValueChanged.AddListener(delegate
		{
			if (this._E000 != null)
			{
				this._E000();
			}
		});
	}

	[CompilerGenerated]
	private void _E001(bool _E000)
	{
		if (this._E000 != null)
		{
			this._E000();
		}
	}
}
