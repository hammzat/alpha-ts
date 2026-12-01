using Assets.Scripts.UGUI;
using EFT;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonFeedback : MonoBehaviour, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
	[SerializeField]
	private bool _onPointerEnterSound = true;

	[SerializeField]
	private bool _onPointerClickSound = true;

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (_onPointerEnterSound)
		{
			_E049<GUISounds>.Instance._E005(new ResourceKey
			{
				path = _E914._E000(47553),
				rcid = _E914._E000(47532)
			});
		}
		_E77A._E000(ECursorType.Hover);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_E77A._E000(ECursorType.Idle);
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (_onPointerClickSound)
		{
			_E049<GUISounds>.Instance._E005(new ResourceKey
			{
				path = _E914._E000(47512),
				rcid = _E914._E000(48746)
			});
		}
		_E77A._E000(ECursorType.Idle);
	}
}
