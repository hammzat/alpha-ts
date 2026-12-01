using System.Runtime.CompilerServices;
using Assets.Scripts.UGUI.Utilities;
using Assets.Scripts.UGUI.WeaponPreview;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UGUI;

public class ItemInfoWindowLabels : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E7B4
	{
		internal WeaponPreview _E000;

		internal void _E000(PointerEventData _E000)
		{
			this._E000._E006(_E000.delta.x, _E000.delta.y);
		}

		internal void _E001(PointerEventData _E000)
		{
			this._E000._E007(_E000.scrollDelta.y * 0.1f);
		}
	}

	[SerializeField]
	private GameObject _previewPanel;

	[SerializeField]
	private Text _caption;

	[SerializeField]
	private Text _itemType;

	[SerializeField]
	private Text _description;

	[SerializeField]
	private Text _weightText;

	internal void _E000(WeaponPreview _E000)
	{
		_previewPanel.AddComponent<DragTrigger>()._E000 += delegate(PointerEventData pointerEventData)
		{
			_E000._E006(pointerEventData.delta.x, pointerEventData.delta.y);
		};
		_previewPanel.AddComponent<ScrollTrigger>()._E000 += delegate(PointerEventData pointerEventData)
		{
			_E000._E007(pointerEventData.scrollDelta.y * 0.1f);
		};
	}

	internal void _E001(string _E000)
	{
		_caption.text = _E000;
	}

	internal void _E002(string _E000, bool _E001 = false)
	{
		_itemType.text = ((!_E001) ? _E000 : (_itemType.text + _E000));
	}

	internal void _E003(string _E000)
	{
		_description.text = _E000;
	}

	internal void _E004(string _E000)
	{
		_weightText.text = _E000;
	}
}
