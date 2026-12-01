using EFT;
using UnityEngine;
using UnityEngine.EventSystems;

public class ButtonSoundAnother : MonoBehaviour, IEventSystemHandler, IPointerClickHandler
{
	public void OnPointerClick(PointerEventData eventData)
	{
		_E049<GUISounds>.Instance._E005(new ResourceKey
		{
			path = _E914._E000(47553),
			rcid = _E914._E000(48746)
		});
	}
}
