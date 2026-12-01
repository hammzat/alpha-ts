using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class InteractionButton : UIElement
{
	[CompilerGenerated]
	private sealed class _E771
	{
		internal _E447 _E000;

		internal _E446 _E001;

		internal InteractionButton _E002;

		internal void _E000(bool _E000)
		{
			bool flag = this._E000.SelectedAction == _E001;
			_E002._image.color = ((!flag) ? InteractionButton._E002 : InteractionButton.m__E000);
			_E002._text.color = (flag ? InteractionButton._E002 : ((!_E001.Disabled) ? InteractionButton.m__E000 : InteractionButton._E001));
		}
	}

	[SerializeField]
	private Text _text;

	[SerializeField]
	private Image _image;

	private new static readonly Color m__E000;

	private new static readonly Color _E001;

	private static readonly Color _E002;

	static InteractionButton()
	{
		InteractionButton.m__E000 = new Color(0.514f, 0.514f, 0.514f, 1f);
		_E001 = new Color(0.25f, 0.25f, 0.25f, 1f);
		_E002 = new Color(0f, 0f, 0f, 1f);
	}

	public void _E000(_E447 _E000, _E446 _E001)
	{
		base._E000();
		_text.text = _E001.Name._E000().ToUpper();
		UI._E003(_E000.CurrentActionChanged, delegate
		{
			bool flag = _E000.SelectedAction == _E001;
			_image.color = ((!flag) ? _E002 : InteractionButton.m__E000);
			_text.color = (flag ? _E002 : ((!_E001.Disabled) ? InteractionButton.m__E000 : InteractionButton._E001));
		});
	}
}
