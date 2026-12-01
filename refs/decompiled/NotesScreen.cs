using System;
using System.Collections.Generic;
using System.Linq;
using EFT.UGUI;
using UnityEngine;
using UnityEngine.UI;

public class NotesScreen : UIElement
{
	public class Task
	{
		public string Name;

		public NotesTask.NotesTaskState State;

		public string LocationName;

		public string ShortDescription;

		public string FullDescription;

		public int ProgressValue;
	}

	[SerializeField]
	private NotesTask _notesTaskTemplate;

	[SerializeField]
	private NotesTaskDescription _notesTaskDescription;

	[SerializeField]
	private RectTransform _notesTaskContent;

	[SerializeField]
	private JournalNote _noteTemplate;

	[SerializeField]
	private RectTransform _notesContent;

	[SerializeField]
	private UIButtonSpawner _addNoteButton;

	[SerializeField]
	private UIButtonSpawner _backButton;

	[SerializeField]
	private NoteWindow _noteWindow;

	[SerializeField]
	private Text _notesCounter;

	[SerializeField]
	private InputField _searchField;

	private _E357 _itemController;

	private _E3FF _notesManager;

	private _E8D5 _onBackButtonPressed;

	private readonly List<JournalNote> _notes = new List<JournalNote>();

	private void Awake()
	{
		_backButton.SpawnedObject.onClick.AddListener(delegate
		{
			if (_onBackButtonPressed != null)
			{
				_onBackButtonPressed();
			}
		});
		_addNoteButton.SpawnedObject.onClick.AddListener(delegate
		{
			_noteWindow.Show(new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f), delegate(string text)
			{
				if (text != string.Empty)
				{
					_E3FE obj = new _E3FE
					{
						Text = text,
						Time = DateTime.UtcNow._E003()
					};
					_itemController._E0E4(_notesManager, obj);
					CreateNote(obj);
				}
				_noteWindow.Hide();
			}, delegate
			{
				_noteWindow.Hide();
			});
		});
	}

	public void Show(_E357 itemController, _E3FF notesManager, _E8D5 onBackButtonPressed)
	{
		_E000();
		_itemController = itemController;
		_notesManager = notesManager;
		_onBackButtonPressed = onBackButtonPressed;
		CleanNotes();
		CreateNotes();
		UpdateNotesCounter();
	}

	private void CreateNotes()
	{
		foreach (_E3FE note in _notesManager.Notes)
		{
			CreateNote(note);
		}
	}

	private void CleanNotes()
	{
		foreach (JournalNote note in _notes)
		{
			UnityEngine.Object.Destroy(note.gameObject);
		}
		_notes.Clear();
	}

	private void CreateNote(_E3FE note)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(_noteTemplate.gameObject);
		gameObject.transform.SetParent(_notesContent, worldPositionStays: false);
		gameObject.transform.SetAsFirstSibling();
		JournalNote component = gameObject.GetComponent<JournalNote>();
		component.Init(EditNote, DestroyNote);
		component.Show(note);
		_notes.Add(component);
		UpdateNotesCounter();
	}

	private JournalNote GetNoteView(_E3FE note)
	{
		return _notes.FirstOrDefault((JournalNote _E000) => _E000.Note == note);
	}

	private int VisibleViewsCount()
	{
		return _notes.Count((JournalNote journalNote) => journalNote.gameObject.activeSelf);
	}

	private void UpdateNotesCounter()
	{
		_notesCounter.text = $"{VisibleViewsCount()}/{50}";
		_addNoteButton.SpawnedObject.interactable = _notesManager.Notes.Count < 50;
	}

	private void EditNote(_E3FE note)
	{
		_noteWindow.Show(new Vector2((float)Screen.width * 0.5f, (float)Screen.height * 0.5f), delegate(string _E000)
		{
			if (_E000 != string.Empty)
			{
				note.Text = _E000;
				int num = _notesManager.Notes.IndexOf(note);
				_itemController._E0E5(_notesManager, num, note);
				JournalNote noteView = GetNoteView(note);
				noteView.Show(note);
			}
			else
			{
				DestroyNote(note);
			}
			_noteWindow.Hide();
		}, delegate
		{
			_noteWindow.Hide();
		});
		_noteWindow.FillData(note);
	}

	private void DestroyNote(_E3FE note)
	{
		int num = _notesManager.Notes.IndexOf(note);
		_itemController._E0E6(_notesManager, num);
		JournalNote noteView = GetNoteView(note);
		UnityEngine.Object.Destroy(noteView.gameObject);
		_notes.Remove(noteView);
		UpdateNotesCounter();
	}

	public void OnSearchTextChanged()
	{
		foreach (JournalNote note in _notes)
		{
			note.gameObject.SetActive(string.IsNullOrEmpty(_searchField.text) || note.Note.Text.IndexOf(_searchField.text, StringComparison.OrdinalIgnoreCase) >= 0);
		}
		UpdateNotesCounter();
	}

	public override void Close()
	{
		base.Close();
		if (_notesTaskDescription != null)
		{
			_notesTaskDescription.Close();
		}
	}
}
