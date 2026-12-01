using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Assets.Scripts.UGUI.Utilities;

public class DragTrigger : MonoBehaviour, IEventSystemHandler, IDragHandler, IBeginDragHandler, IEndDragHandler
{
	public event Action<PointerEventData> _E000;

	public event Action<PointerEventData> _E001;

	public event Action<PointerEventData> _E002;

	public void OnDrag(PointerEventData eventData)
	{
		if (_E000 != null)
		{
			_E000(eventData);
		}
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if (_E001 != null)
		{
			_E001(eventData);
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (_E002 != null)
		{
			_E002(eventData);
		}
	}
}
