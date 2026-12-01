using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts.UGUI.Utilities;
using EFT.InventoryLogic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MapMarkerWindow : MonoBehaviour
{
	[Serializable]
	public class ToggleData
	{
		public MapMarkerType Type;

		public Toggle Toggle;
	}

	[SerializeField]
	private RectTransform _mainWindow;

	[SerializeField]
	private GameObject _captionPanel;

	[SerializeField]
	private Button _closeButton;

	[SerializeField]
	private Button _acceptButton;

	[SerializeField]
	private InputField _note;

	[SerializeField]
	private Text _lettersCounter;

	[SerializeField]
	private ToggleData[] _toggles;

	private Action<MapMarkerType, string> _acceptAction;

	private Action _cancelAction;

	private MapMarkerType _selectedType = MapMarkerType.Other;

	public void Awake()
	{
		_captionPanel.AddComponent<DragTrigger>()._E000 += delegate(PointerEventData pointerData)
		{
			_mainWindow.transform.localPosition = _mainWindow.transform.localPosition + (Vector3)pointerData.delta;
			CorrectPosition();
		};
		_closeButton.onClick.AddListener(delegate
		{
			_cancelAction();
		});
		_acceptButton.onClick.AddListener(delegate
		{
			_acceptAction(_selectedType, _note.text);
		});
		ToggleData[] toggles = _toggles;
		foreach (ToggleData toggleData in toggles)
		{
			ToggleData toggleData2 = toggleData;
			toggleData.Toggle.onValueChanged.AddListener(delegate(bool _E000)
			{
				OnMarkerTypeChanged(toggleData2.Type, _E000);
			});
		}
	}

	public void Show(Vector2 position, Action<MapMarkerType, string> acceptAction, Action cancelAction)
	{
		_acceptAction = acceptAction;
		_cancelAction = cancelAction;
		_note.text = string.Empty;
		_note.characterLimit = 75;
		_mainWindow.anchoredPosition = position;
		CorrectPosition();
		base.gameObject.SetActive(value: true);
	}

	private void CorrectPosition()
	{
		_mainWindow.transform._E004((RectTransform)base.transform);
	}

	public void FillWithData(MapMarker marker)
	{
		_note.text = marker.Note;
		SelectToggle(marker.Type);
	}

	public void Hide()
	{
		base.gameObject.SetActive(value: false);
	}

	public void OnMarkerTypeChanged(MapMarkerType type, bool value)
	{
		if (value)
		{
			_selectedType = type;
		}
	}

	public void OnTextChanged(string value)
	{
		_lettersCounter.text = $"{_note.text.Length}/{75}";
	}

	private void SelectToggle(MapMarkerType type)
	{
		using IEnumerator<ToggleData> enumerator = _toggles.Where((ToggleData _E000) => _E000.Type == type).GetEnumerator();
		if (enumerator.MoveNext())
		{
			ToggleData current = enumerator.Current;
			current.Toggle.isOn = true;
		}
	}
}
