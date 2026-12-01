using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class EffectsPanel : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E76F
	{
		internal string _E000;

		internal EffectsPanel _E001;

		internal bool _E000(Image _E000)
		{
			return _E000.name == this._E000;
		}

		internal void _E001(PointerEventData _E000)
		{
			this._E001.m__E000._E000(this._E000._E000(), _E000.position, 0.25f);
		}

		internal void _E002(PointerEventData _E000)
		{
			this._E001.m__E000.Close();
		}
	}

	[CompilerGenerated]
	private sealed class _E770
	{
		internal string _E000;

		internal bool _E000(Image _E000)
		{
			return _E000.name == this._E000;
		}
	}

	private SimpleTooltip m__E000;

	public void _E000(IEnumerable<_E476> _E000, SimpleTooltip _E001)
	{
		this.m__E000 = _E001;
		foreach (_E476 item in _E000)
		{
			string iconId = item.IconId;
			if (!string.IsNullOrEmpty(iconId))
			{
				_E002(iconId);
			}
		}
		base.gameObject.SetActive(value: true);
	}

	public void _E001()
	{
		_E004();
		if (this.m__E000.isActiveAndEnabled)
		{
			this.m__E000.Close();
		}
		base.gameObject.SetActive(value: false);
	}

	public void _E002(string _E000)
	{
		Image[] componentsInChildren = GetComponentsInChildren<Image>();
		if (componentsInChildren == null || componentsInChildren.Any((Image image2) => image2.name == _E000))
		{
			return;
		}
		Sprite sprite = Resources.Load<Sprite>(_E914._E000(48725) + _E000);
		if (sprite == null)
		{
			Debug.LogWarning(_E914._E000(48650));
			return;
		}
		GameObject gameObject = new GameObject();
		Image image = gameObject.AddComponent<Image>();
		image.sprite = sprite;
		image.SetNativeSize();
		RectTransform component = gameObject.GetComponent<RectTransform>();
		if (component != null)
		{
			component.pivot = new Vector2(0f, 1f);
		}
		gameObject.name = _E000;
		gameObject.transform.SetParent(base.transform);
		gameObject.transform.localPosition = Vector3.zero;
		HoverTrigger hoverTrigger = gameObject.AddComponent<HoverTrigger>();
		hoverTrigger._E000 += delegate(PointerEventData pointerEventData)
		{
			this.m__E000._E000(_E000._E000(), pointerEventData.position, 0.25f);
		};
		hoverTrigger._E001 += delegate
		{
			this.m__E000.Close();
		};
	}

	public void _E003(string _E000)
	{
		foreach (Image item in from image in GetComponentsInChildren<Image>()
			where image.name == _E000
			select image)
		{
			Object.DestroyImmediate(item.gameObject);
		}
		if (this.m__E000.isActiveAndEnabled)
		{
			this.m__E000.Close();
		}
	}

	public void _E004()
	{
		Image[] componentsInChildren = GetComponentsInChildren<Image>();
		foreach (Image image in componentsInChildren)
		{
			Object.DestroyImmediate(image.gameObject);
		}
	}
}
