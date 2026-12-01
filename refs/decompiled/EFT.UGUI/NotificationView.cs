using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UGUI;

public class NotificationView : MonoBehaviour, IEventSystemHandler, IPointerClickHandler
{
	[SerializeField]
	private Image _icon;

	[SerializeField]
	private Text _text;

	private _E6C7 _notification;

	private Action _onDone;

	public void Init(_E6C7 notification, Sprite sprite, Action onDone)
	{
		_notification = notification;
		_onDone = onDone;
		_icon.sprite = sprite;
		_text.text = GetText();
	}

	private string GetText()
	{
		if (_notification is _E6C8)
		{
			_E6C8 obj = _notification as _E6C8;
			return string.Format("{0} has restocked"._E000(), (obj.TraderId + " Nickname")._E000());
		}
		if (_notification is _E6D0)
		{
			_E6D0 obj2 = _notification as _E6D0;
			return obj2.Text;
		}
		if (_notification is _E6D1)
		{
			_E6D1 obj3 = _notification as _E6D1;
			return obj3.Text;
		}
		if (_notification is _E6C9)
		{
			_E6C9 obj4 = _notification as _E6C9;
			return string.Format("Player {0} accepted your invitation"._E000(), obj4.Name);
		}
		if (_notification is _E6CA)
		{
			_E6CA obj5 = _notification as _E6CA;
			return string.Format("Player {0} declined your invitation"._E000(), obj5.Name);
		}
		if (_notification is _E6CB)
		{
			_E6CB obj6 = _notification as _E6CB;
			return string.Format("Player {0} has left the group"._E000(), obj6.Name);
		}
		if (_notification is _E6CC)
		{
			return "Group max count reached!"._E000();
		}
		if (_notification is _E6CD)
		{
			return "Party is ready. Starting the game..."._E000();
		}
		if (_notification is _E6CE)
		{
			return "You are now the leader of the group"._E000();
		}
		if (_notification is _E6CF)
		{
			return "Group disbanded by a leader"._E000();
		}
		Debug.LogError("no text specified for notification: " + _notification);
		return string.Empty;
	}

	public void OnAnimationDone()
	{
		_onDone();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		_onDone();
	}
}
