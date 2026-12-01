using UnityEngine;
using UnityEngine.UI;

namespace EFT.UGUI;

public class UIButtonSpawner : UISpawner<Button>
{
	[SerializeField]
	private Sprite _iconSprite;

	[SerializeField]
	private GameObject _hoverObject;

	[SerializeField]
	private bool _unavailable;

	private bool m__E000;

	protected override Button SpawnObject()
	{
		Button button = base.SpawnObject();
		button.interactable = !_unavailable;
		return button;
	}

	internal override void _E2D6(string _E000, int _E001, bool _E002)
	{
		_headerCaption = _E000;
		_headerFontSize = _E001;
		this.m__E000 = _E002;
		this._E001();
	}

	internal void _E000(Sprite _E000)
	{
		_iconSprite = _E000;
		_E001();
	}

	private void _E001()
	{
		if (_headerCaption != null && _headerFontSize != 0)
		{
			SpawnedObject.GetComponent<UISpawnableButton>()._E000(_headerCaption, _headerFontSize, this.m__E000, _iconSprite, _hoverObject);
		}
	}
}
