using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class JournalNote : UIElement, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
{
	private const string _stringETC = "...";

	[SerializeField]
	private Text _noteName;

	[SerializeField]
	private Text _noteDescription;

	[SerializeField]
	private Button _deleteNoteButton;

	[SerializeField]
	private Button _editNoteButton;

	[SerializeField]
	private LayoutElement _layoutElement;

	[SerializeField]
	private RectTransform _mask;

	[SerializeField]
	private int _maxTitleLength;

	public _E3FE Note;

	private float _minHeight;

	private float _minTextHeight;

	private static JournalNote _selectedNote;

	private void Awake()
	{
		_minHeight = _layoutElement.preferredHeight;
		_minTextHeight = _noteDescription.rectTransform.rect.height;
		_deleteNoteButton.gameObject.SetActive(value: false);
		_editNoteButton.gameObject.SetActive(value: false);
	}

	private void OnDestroy()
	{
		if (_selectedNote == this)
		{
			_selectedNote = null;
		}
	}

	public void Init(Action<_E3FE> editButtonPressed, Action<_E3FE> destroyButtonPressed)
	{
		_editNoteButton.onClick.RemoveAllListeners();
		_editNoteButton.onClick.AddListener(delegate
		{
			if (editButtonPressed != null)
			{
				editButtonPressed(Note);
			}
		});
		_deleteNoteButton.onClick.RemoveAllListeners();
		_deleteNoteButton.onClick.AddListener(delegate
		{
			if (destroyButtonPressed != null)
			{
				destroyButtonPressed(Note);
			}
		});
	}

	internal void Show(_E3FE note)
	{
		Note = note;
		_E000();
		string empty = string.Empty;
		string text = string.Empty;
		int num = note.Text.IndexOf("\n");
		if (num == -1)
		{
			num = note.Text.Length;
		}
		num = Math.Min(num, _maxTitleLength - 1);
		num = Math.Min(num, note.Text.Length - 1);
		bool flag = false;
		if (note.Text[num] != '\n' && note.Text[num] != ' ' && num < note.Text.Length - 1)
		{
			int num2 = note.Text.LastIndexOf(' ', num);
			if (num2 == -1)
			{
				num2 = num;
			}
			num = num2;
			flag = true;
		}
		empty = note.Text.Substring(0, num + 1);
		if (num + 1 < note.Text.Length)
		{
			text = note.Text.Substring(num + 1, note.Text.Length - (num + 1));
		}
		empty = empty.Trim();
		text = text.Trim();
		if (flag)
		{
			empty += "...";
			text = "..." + text;
		}
		string arg = _E031._E000(note.Time).ToString("dd.MM.yyyy");
		_noteName.text = empty;
		_noteDescription.text = $"[{arg}]<color=#00000000>_</color>{text}";
	}

	public void ShowFull()
	{
		_layoutElement.preferredHeight = _minHeight + _noteDescription.rectTransform.rect.height - _minTextHeight;
		_mask.sizeDelta = _noteDescription.rectTransform.sizeDelta;
	}

	public void HideFull()
	{
		_layoutElement.preferredHeight = _minHeight;
		_mask.sizeDelta = new Vector2(_noteDescription.rectTransform.sizeDelta.x, _minTextHeight);
	}

	public void OnButtonClick()
	{
		if (_selectedNote != null && _selectedNote != this)
		{
			_selectedNote.HideFull();
		}
		if (_selectedNote == this)
		{
			_selectedNote.HideFull();
			_selectedNote = null;
		}
		else
		{
			ShowFull();
			_selectedNote = this;
		}
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		_deleteNoteButton.gameObject.SetActive(value: true);
		_editNoteButton.gameObject.SetActive(value: true);
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		_deleteNoteButton.gameObject.SetActive(value: false);
		_editNoteButton.gameObject.SetActive(value: false);
	}
}
