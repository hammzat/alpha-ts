using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Scripts.UGUI.Utilities;

public class ScrollTrigger : MonoBehaviour, IScrollHandler, IEventSystemHandler
{
	public event Action<PointerEventData> _E000;

	public void OnScroll(PointerEventData eventData)
	{
		if (_E000 != null)
		{
			_E000(eventData);
		}
	}
}
