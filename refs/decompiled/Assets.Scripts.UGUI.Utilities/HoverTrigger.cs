using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Scripts.UGUI.Utilities;

public class HoverTrigger : MonoBehaviour, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	public event Action<PointerEventData> _E000;

	public event Action<PointerEventData> _E001;

	public void _E000(Action<PointerEventData> _E000, Action<PointerEventData> _E001)
	{
		this._E000 = _E000;
		this._E001 = _E001;
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (_E000 != null)
		{
			_E000(eventData);
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (_E001 != null)
		{
			_E001(eventData);
		}
	}
}
