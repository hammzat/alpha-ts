using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MinimizeButton : MonoBehaviour, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
	[SerializeField]
	private Image _openIcon;

	[SerializeField]
	private Image _closeIcon;

	[SerializeField]
	private Button _button;

	[SerializeField]
	private Image _targetImage;

	[SerializeField]
	private Sprite _hoverSprite;

	private Sprite m__E000;

	private bool m__E001;

	private Action<bool> m__E002;

	public bool IsClosed => this.m__E001;

	private void Awake()
	{
		this.m__E000 = _targetImage.sprite;
	}

	public void _E000(Action<bool> _E000)
	{
		this.m__E002 = _E000;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		this.m__E001 = !this.m__E001;
		_E003();
		if (this.m__E002 != null)
		{
			this.m__E002(this.m__E001);
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_targetImage.sprite = _hoverSprite;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_targetImage.sprite = this.m__E000;
	}

	public void _E001()
	{
		this.m__E001 = true;
		_E003();
	}

	public void _E002()
	{
		this.m__E001 = false;
		_E003();
	}

	private void _E003()
	{
		_openIcon.gameObject.SetActive(!this.m__E001);
		_closeIcon.gameObject.SetActive(this.m__E001);
	}
}
