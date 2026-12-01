using System;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClickTrigger : MonoBehaviour, IEventSystemHandler, IPointerClickHandler
{
	public event Action<PointerEventData> _E000;

	public void OnPointerClick(PointerEventData eventData)
	{
		if (_E000 != null)
		{
			_E000(eventData);
		}
	}
}
