using System;
using System.Collections.Generic;
using System.Linq;
using EFT.InventoryLogic;
using EFT.UGUI.DragAndDrop;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UGUI;

public class PocketMapMarkerManager : MonoBehaviour, IEventSystemHandler, IPointerClickHandler
{
	[Serializable]
	public class ToggleData
	{
		public MapMarkerType Type;

		public Toggle Toggle;

		public Text Label;
	}

	[SerializeField]
	private GameObject _markerPrefab;

	[SerializeField]
	private RectTransform _container;

	[SerializeField]
	private GameObject _legend;

	[SerializeField]
	private SpriteMap _spriteMap;

	[SerializeField]
	private ToggleData[] _toggles;

	[SerializeField]
	private Text _markersCounter;

	private _E2B9 _map;

	private _E355 _mapOwner;

	private _E357 _itemController;

	private EFT.UGUI.DragAndDrop.ContextMenu _contextMenu;

	private MapMarkerWindow _markerWindow;

	private MessageWindow _messageWindow;

	private List<PocketMapMarker> _markers = new List<PocketMapMarker>();

	private void Awake()
	{
		ToggleData[] toggles = _toggles;
		foreach (ToggleData toggleData in toggles)
		{
			ToggleData toggleData2 = toggleData;
			toggleData.Toggle.onValueChanged.AddListener(delegate(bool _E000)
			{
				SetMarkersVisible(toggleData2.Type, _E000);
			});
		}
	}

	public void Show(_E2B9 map, _E357 itemController, EFT.UGUI.DragAndDrop.ContextMenu contextMenu, MapMarkerWindow markerWindow, MessageWindow messageWindow)
	{
		CleanUp();
		_map = map;
		_mapOwner = map.Parent._E000();
		_itemController = itemController;
		_contextMenu = contextMenu;
		_markerWindow = markerWindow;
		_messageWindow = messageWindow;
		_mapOwner._E00E += OnCreateMapMarkerEvent;
		_mapOwner._E00F += OnEditMapMarkerEvent;
		_mapOwner._E010 += OnDeleteMapMarkerEvent;
		CreateMarkersViews();
	}

	private void CleanUp()
	{
		if (_mapOwner != null)
		{
			_mapOwner._E00E -= OnCreateMapMarkerEvent;
			_mapOwner._E00F -= OnEditMapMarkerEvent;
			_mapOwner._E010 -= OnDeleteMapMarkerEvent;
		}
		RemoveAllMarkersViews();
	}

	public void Hide()
	{
		CleanUp();
	}

	private void OnCreateMapMarkerEvent(_E33F args)
	{
		if (args.Item as _E2B9 == _map)
		{
			if (args.Status == CommandStatus.Begin)
			{
				CreateMarkerView(args.MapMarker);
			}
			else if (args.Status == CommandStatus.Failed)
			{
				RemoveMarkerView(args.MapMarker.X, args.MapMarker.Y);
			}
			UpdateLegend();
		}
	}

	private void OnEditMapMarkerEvent(_E340 args)
	{
		if (args.Item as _E2B9 == _map)
		{
			if (args.Status == CommandStatus.Begin)
			{
				EditMarkerView(args.X, args.Y, args.MapMarker);
			}
			else if (args.Status == CommandStatus.Failed)
			{
				DiscardEditMarkerView(args.X, args.Y);
			}
			UpdateLegend();
		}
	}

	private void OnDeleteMapMarkerEvent(_E341 args)
	{
		if (args.Item as _E2B9 == _map)
		{
			if (args.Status == CommandStatus.Begin)
			{
				RemoveMarkerView(args.X, args.Y);
			}
			else if (args.Status == CommandStatus.Failed)
			{
				MapMarker marker = _map._E000(args.X, args.Y);
				CreateMarkerView(marker);
			}
			UpdateLegend();
		}
	}

	private void OnDestroy()
	{
		_mapOwner._E00E -= OnCreateMapMarkerEvent;
		_mapOwner._E00F -= OnEditMapMarkerEvent;
		_mapOwner._E010 -= OnDeleteMapMarkerEvent;
	}

	private void CreateMarkersViews()
	{
		foreach (MapMarker marker in _map.Markers)
		{
			CreateMarkerView(marker);
		}
		UpdateLegend();
	}

	private void RemoveAllMarkersViews()
	{
		foreach (PocketMapMarker marker in _markers)
		{
			UnityEngine.Object.Destroy(marker.gameObject);
		}
		_markers.Clear();
	}

	private void CreateMarkerView(MapMarker marker)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(_markerPrefab);
		gameObject.transform.SetParent(_container);
		gameObject.transform.position = Vector3.one;
		gameObject.transform.localScale = Vector3.one;
		gameObject.SetActive(IsMarkerTypeVisible(marker.Type));
		PocketMapMarker component = gameObject.GetComponent<PocketMapMarker>();
		component._E000(marker, this);
		_markers.Add(component);
		component.transform.localPosition = new Vector3(marker.X, marker.Y, 0f);
	}

	private void EditMarkerView(int x, int y, MapMarker marker)
	{
		PocketMapMarker markerView = GetMarkerView(x, y);
		if (markerView == null)
		{
			Debug.LogErrorFormat("cant find pocket map marker view at {0}x{1} (edit)", x, y);
		}
		else
		{
			markerView._E000(marker, this);
		}
	}

	private void DiscardEditMarkerView(int x, int y)
	{
		MapMarker mapMarker = _map._E000(x, y);
		if (mapMarker == null)
		{
			Debug.LogErrorFormat("cant find pocket map marker at {0}x{1} (discard)", x, y);
			return;
		}
		PocketMapMarker markerView = GetMarkerView(x, y);
		if (markerView == null)
		{
			Debug.LogErrorFormat("cant find pocket map marker view at {0}x{1} (discard)", x, y);
		}
		else
		{
			markerView._E000(mapMarker, this);
		}
	}

	private void RemoveMarkerView(int x, int y)
	{
		foreach (PocketMapMarker marker in _markers)
		{
			if (marker.Marker.X == x && marker.Marker.Y == y)
			{
				UnityEngine.Object.Destroy(marker.gameObject);
				_markers.Remove(marker);
				break;
			}
		}
	}

	private PocketMapMarker GetMarkerView(int x, int y)
	{
		foreach (PocketMapMarker marker in _markers)
		{
			if (marker.Marker.X == x && marker.Marker.Y == y)
			{
				return marker;
			}
		}
		return null;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		RectTransformUtility.ScreenPointToLocalPointInRectangle(_container, eventData.position, null, out var localPoint);
		if (_container.rect.Contains(localPoint))
		{
			if (eventData.button == PointerEventData.InputButton.Right)
			{
				ShowCreateContextMenu(eventData.position);
			}
			else if (eventData.button == PointerEventData.InputButton.Left && eventData.clickCount > 1)
			{
				MarkerCreate(eventData.position);
			}
		}
	}

	private void ShowCreateContextMenu(Vector2 position)
	{
		_contextMenu._E000(position);
		_contextMenu._E007("MarkerCreate"._E000(), _spriteMap["create"], delegate
		{
			MarkerCreate(position);
		});
	}

	public void ShowEditContextMenu(Vector2 position, MapMarker marker)
	{
		_contextMenu._E000(position);
		_contextMenu._E007("MarkerEdit"._E000(), _spriteMap["edit"], delegate
		{
			MarkerEdit(position, marker);
		});
		_contextMenu._E007("MarkerDelete"._E000(), _spriteMap["delete"], delegate
		{
			MarkerDelete(marker);
		});
	}

	private void HideMarkerWindow()
	{
		_markerWindow.Hide();
	}

	private void MarkerCreate(Vector2 position)
	{
		if (_map.Markers.Count + 1 >= _map.MaxMarkersCount)
		{
			_messageWindow._E000(position, "Alert"._E000(), "PocketMapMarkersLimitReached"._E000(), delegate
			{
				_messageWindow._E003();
			}, delegate
			{
				_messageWindow._E003();
			}, 0f);
			return;
		}
		_markerWindow.Show(position, delegate(MapMarkerType _E000, string _E001)
		{
			RectTransformUtility.ScreenPointToLocalPointInRectangle(_container, position, null, out var localPoint);
			MapMarker mapMarker = new MapMarker(_E000, (int)localPoint.x, (int)localPoint.y, _E001);
			_itemController._E0E1(_map, mapMarker);
			HideMarkerWindow();
		}, HideMarkerWindow);
	}

	private void MarkerEdit(Vector2 position, MapMarker marker)
	{
		_markerWindow.Show(position, delegate(MapMarkerType _E000, string _E001)
		{
			MapMarker mapMarker = (MapMarker)marker.Clone();
			mapMarker.Type = _E000;
			mapMarker.Note = _E001;
			_itemController._E0E2(_map, marker.X, marker.Y, mapMarker);
			HideMarkerWindow();
		}, HideMarkerWindow);
		_markerWindow.FillWithData(marker);
	}

	private void MarkerDelete(MapMarker marker)
	{
		_itemController._E0E3(_map, marker.X, marker.Y);
	}

	private int GetMarkersCount(MapMarkerType type)
	{
		return _map.Markers.Count((MapMarker _E000) => _E000.Type == type);
	}

	private void UpdateLegend()
	{
		ToggleData[] toggles = _toggles;
		foreach (ToggleData toggleData in toggles)
		{
			int markersCount = GetMarkersCount(toggleData.Type);
			toggleData.Label.text = string.Format("{0} ({1})", ("MapMarkerType_" + toggleData.Type)._E000(), markersCount);
		}
		_markersCounter.text = $"{_map.Markers.Count}/{_map.MaxMarkersCount}";
	}

	private bool IsMarkerTypeVisible(MapMarkerType type)
	{
		ToggleData[] toggles = _toggles;
		foreach (ToggleData toggleData in toggles)
		{
			if (toggleData.Type == type)
			{
				return toggleData.Toggle.isOn;
			}
		}
		return false;
	}

	public void SetMarkersVisible(MapMarkerType type, bool value)
	{
		foreach (PocketMapMarker marker in _markers)
		{
			if (marker.Marker.Type == type)
			{
				marker.gameObject.SetActive(value);
			}
		}
	}

	public void OnLegendToggle()
	{
		_legend.SetActive(!_legend.activeSelf);
	}
}
