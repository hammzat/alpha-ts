using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.UGUI.Handbook_Screen;

public class EntityTextButton : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E79C
	{
		internal HandbookScreen._E79D _E000;

		internal EntityTextButton _E001;

		internal void _E000()
		{
			if (_E001._E000 != null)
			{
				_E001._E000(_E001, this._E000);
			}
		}
	}

	[SerializeField]
	private Button _button;

	[SerializeField]
	private Text _text;

	[SerializeField]
	private Entity _entity;

	internal Action<EntityTextButton, HandbookScreen._E79D> _E000;

	public void _E000(HandbookScreen._E79D _E000, Transform _E001)
	{
		if (!base.gameObject.activeSelf)
		{
			base.gameObject.SetActive(value: true);
		}
		base.transform.SetParent(_E001, worldPositionStays: false);
		_text.text = _E914._E000(45483) + _E000.Name;
		_button.onClick.AddListener(delegate
		{
			if (this._E000 != null)
			{
				this._E000(this, _E000);
			}
		});
	}
}
