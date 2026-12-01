using System;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UGUI;

public class PocketMapMarker : MonoBehaviour, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
	[SerializeField]
	private Image _image;

	[SerializeField]
	private Text _note;

	[SerializeField]
	private RectTransform _noteBack;

	[SerializeField]
	private Image _shadow;

	[SerializeField]
	private SpriteMap _spriteMap;

	[NonSerialized]
	public MapMarker Marker;

	private PocketMapMarkerManager m__E000;

	private static PocketMapMarker m__E001;

	private bool _E002;

	private void Start()
	{
		_shadow.gameObject.SetActive(value: false);
		_E001(_E000: false);
	}

	private void OnDestroy()
	{
		if (PocketMapMarker.m__E001 == this)
		{
			PocketMapMarker.m__E001 = null;
		}
	}

	public void _E000(MapMarker _E000, PocketMapMarkerManager _E001)
	{
		Marker = _E000;
		this.m__E000 = _E001;
		_image.sprite = _spriteMap[Marker.Type];
		_image.SetNativeSize();
		_note.text = Marker.Note;
	}

	private void OnGUI()
	{
		if (_E002)
		{
			_noteBack.sizeDelta = new Vector2(_noteBack.sizeDelta.x, _note.rectTransform.rect.height + 16f);
			_E002 = false;
		}
	}

	public void _E001(bool _E000)
	{
		_noteBack.gameObject.SetActive(_E000);
		if (_E000)
		{
			base.transform.SetAsLastSibling();
			_E002 = true;
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button != PointerEventData.InputButton.Left)
		{
			if (eventData.button == PointerEventData.InputButton.Right)
			{
				_E001(_E000: false);
				this.m__E000.ShowEditContextMenu(eventData.position, Marker);
			}
			return;
		}
		if (PocketMapMarker.m__E001 == this)
		{
			_E001(_E000: false);
			PocketMapMarker.m__E001 = null;
			return;
		}
		if (PocketMapMarker.m__E001 != null)
		{
			PocketMapMarker.m__E001._E001(_E000: false);
		}
		PocketMapMarker.m__E001 = this;
		if (!string.IsNullOrEmpty(Marker.Note))
		{
			_E001(_E000: true);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_shadow.gameObject.SetActive(value: true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_shadow.gameObject.SetActive(value: false);
	}
}
