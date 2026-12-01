using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Tab : MonoBehaviour, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
	[SerializeField]
	private GameObject _normalVersion;

	[SerializeField]
	private GameObject _selectedVersion;

	[SerializeField]
	private Image _targetImage;

	[SerializeField]
	private Sprite _hoverSprite;

	private Sprite m__E000;

	private bool m__E001;

	public bool Interactable = true;

	private Action m__E002;

	private Action m__E003;

	private Action _E004;

	private void Awake()
	{
		if (_targetImage != null)
		{
			this.m__E000 = _targetImage.sprite;
		}
	}

	public void _E000(Action _E000, Action _E001, Action _E002)
	{
		this.m__E002 = _E000;
		this.m__E003 = _E001;
		_E004 = _E002;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!this.m__E001 && Interactable)
		{
			_E004();
		}
	}

	public void _E001()
	{
		this.m__E001 = true;
		_E003();
		this.m__E002();
	}

	public void _E002()
	{
		this.m__E001 = false;
		_E003();
		this.m__E003();
	}

	internal virtual void _E2D0(bool _E000)
	{
		_targetImage._E001((!_E000) ? 0.15f : 1f);
		Interactable = _E000;
	}

	private void _E003()
	{
		_normalVersion.gameObject.SetActive(!this.m__E001);
		_selectedVersion.gameObject.SetActive(this.m__E001);
	}

	public virtual void OnPointerEnter(PointerEventData eventData)
	{
		if (Interactable)
		{
			_targetImage.sprite = _hoverSprite;
		}
	}

	public virtual void OnPointerExit(PointerEventData eventData)
	{
		if (Interactable)
		{
			_targetImage.sprite = this.m__E000;
		}
	}
}
