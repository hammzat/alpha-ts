using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.EventSystems;

namespace EFT.UGUI;

public class StretchButton : MonoBehaviour, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler, IDragHandler, IPointerDownHandler, IPointerUpHandler
{
	[CompilerGenerated]
	private sealed class _E7B9
	{
		internal RectTransform _E000;

		internal StretchType _E001;

		internal float _E002;

		internal float _E003;

		internal void _E000(Vector2 _E000)
		{
			float x = this._E000.sizeDelta.x;
			float y = this._E000.sizeDelta.y;
			if (_E001 == StretchType.Horizontal || _E001 == StretchType.Corner)
			{
				x = Mathf.Clamp(_E000.x - this._E000.anchoredPosition.x, _E002, _E003);
			}
			if (_E001 == StretchType.Vertical || _E001 == StretchType.Corner)
			{
				y = Mathf.Clamp(this._E000.anchoredPosition.y - _E000.y, _E002, _E003);
			}
			this._E000.sizeDelta = new Vector2(x, y);
		}
	}

	[SerializeField]
	private StretchType _type;

	private bool m__E000;

	private bool m__E001;

	private Action<Vector2> m__E002;

	public void _E000(RectTransform _E000, float _E001, float _E002, StretchType _E003)
	{
		this.m__E002 = delegate(Vector2 vector)
		{
			float x = _E000.sizeDelta.x;
			float y = _E000.sizeDelta.y;
			if (_E003 == StretchType.Horizontal || _E003 == StretchType.Corner)
			{
				x = Mathf.Clamp(vector.x - _E000.anchoredPosition.x, _E001, _E002);
			}
			if (_E003 == StretchType.Vertical || _E003 == StretchType.Corner)
			{
				y = Mathf.Clamp(_E000.anchoredPosition.y - vector.y, _E001, _E002);
			}
			_E000.sizeDelta = new Vector2(x, y);
		};
	}

	public void OnDrag(PointerEventData eventData)
	{
		this.m__E002(eventData.position);
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		_E001(out this.m__E000, _E001: true, _E002(_type));
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		_E001(out this.m__E000, _E001: false, _E914._E000(11181), !this.m__E001);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_E001(out this.m__E001, _E001: true, _E002(_type));
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_E001(out this.m__E001, _E001: false, _E914._E000(11181), !this.m__E000);
	}

	private static void _E001(out bool _E000, bool _E001, string _E002, bool _E003 = true)
	{
		if (_E003)
		{
			_E77A._E001(_E002);
		}
		_E000 = _E001;
	}

	private static string _E002(StretchType _E000)
	{
		return _E000 switch
		{
			StretchType.Horizontal => _E914._E000(84585), 
			StretchType.Vertical => _E914._E000(84551), 
			StretchType.Corner => _E914._E000(84543), 
			_ => throw new ArgumentOutOfRangeException(_E914._E000(27425), _E000, null), 
		};
	}
}
