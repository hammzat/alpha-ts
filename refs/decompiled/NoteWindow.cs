using System;
using Assets.Scripts.UGUI.Utilities;
using EFT.UGUI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class NoteWindow : MonoBehaviour
{
	[SerializeField]
	private RectTransform _mainWindow;

	[SerializeField]
	private GameObject _captionPanel;

	[SerializeField]
	private Button _closeButton;

	[SerializeField]
	private InputField _note;

	[SerializeField]
	private Text _lettersCounter;

	[SerializeField]
	private UIButtonSpawner _button;

	private Action<string> _acceptAction;

	private Action _cancelAction;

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
		_button.SpawnedObject.onClick.AddListener(delegate
		{
			_acceptAction(_note.text.Trim());
		});
		_note.characterLimit = 1024;
	}

	public void Show(Vector2 position, Action<string> acceptAction, Action cancelAction)
	{
		_note.text = string.Empty;
		_acceptAction = acceptAction;
		_cancelAction = cancelAction;
		_mainWindow.anchoredPosition = position;
		CorrectPosition();
		UpdateAcceptButton();
		base.gameObject.SetActive(value: true);
	}

	public void FillData(_E3FE note)
	{
		_note.text = note.Text;
	}

	private void CorrectPosition()
	{
		_mainWindow.transform._E004((RectTransform)base.transform);
	}

	public void Hide()
	{
		base.gameObject.SetActive(value: false);
	}

	public void OnTextChanged(string value)
	{
		_lettersCounter.text = $"{_note.text.Length}/{1024}";
		UpdateAcceptButton();
	}

	public void OnTitleChanged(string value)
	{
		UpdateAcceptButton();
	}

	public void UpdateAcceptButton()
	{
		_button.SpawnedObject.interactable = _note.text.Length > 0;
	}
}
