using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Scripts.UGUI.Tabs;

public class HoverTooltipArea : MonoBehaviour, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField]
	private Transform _tooltipContainer;

	[SerializeField]
	private string _message = _E914._E000(46960);

	private SimpleTooltip m__E000;

	private CanvasGroup m__E001;

	private CanvasGroup _E000 => this.m__E001 ?? (this.m__E001 = GetComponent<CanvasGroup>());

	private void Awake()
	{
		this.m__E000 = Object.Instantiate(Resources.Load<SimpleTooltip>(_E914._E000(89592)));
		Transform parent = ((!(_tooltipContainer != null)) ? Object.FindObjectOfType<Canvas>().transform : _tooltipContainer);
		this.m__E000.transform.SetParent(parent);
		(this.m__E000.transform as RectTransform)._E001();
		this.m__E000.Close();
	}

	public void _E000(string _E000)
	{
		_message = _E000;
	}

	public void _E001(bool _E000, bool _E001 = true)
	{
		base.enabled = !_E000;
		this._E000.alpha = ((!_E000) ? 0.3f : 1f);
		this._E000.interactable = _E000;
		if (_E001)
		{
			this._E000.blocksRaycasts = !_E000;
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (!string.IsNullOrEmpty(_message))
		{
			this.m__E000._E000(_message._E000(), eventData.position, 0f);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		this.m__E000.Close();
	}

	private void OnDisable()
	{
		if (this.m__E000.isActiveAndEnabled)
		{
			this.m__E000.Close();
		}
	}
}
