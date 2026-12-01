using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class NotesTask : UIElement
{
	public enum NotesTaskState
	{
		Active,
		Finished
	}

	[CompilerGenerated]
	private sealed class _E804
	{
		internal NotesScreen.Task _E000;

		internal NotesTask _E001;

		internal void _E000(bool _E000)
		{
			if (_E000)
			{
				_E001._E001();
				_E001._taskDescription._E000(this._E000);
			}
			else
			{
				_E001._E002();
			}
		}
	}

	[SerializeField]
	private NotesTaskDescription _taskDescription;

	[SerializeField]
	private List<Image> _backgroundImages;

	[SerializeField]
	private Image _statusBackground;

	[SerializeField]
	private Text _taskLabel;

	[SerializeField]
	private Text _statusLabel;

	[SerializeField]
	private Text _progressLabel;

	[SerializeField]
	private Text _locationLabel;

	[SerializeField]
	private Slider _progresSlider;

	[SerializeField]
	private Text _progressValueLabel;

	[SerializeField]
	private Color _selectedBackground;

	[SerializeField]
	private Color _defaultBackground;

	[SerializeField]
	private Color _activeStatusBackground;

	[SerializeField]
	private Color _finishedStatusBackground;

	[SerializeField]
	private Color _activeFont;

	[SerializeField]
	private Color _finishedFont;

	internal void _E000(NotesScreen.Task _E000)
	{
		base._E000();
		_taskLabel.text = _E000.Name;
		_locationLabel.text = _E000.LocationName;
		_progressLabel.text = _E000.ShortDescription;
		_progresSlider.value = _E000.ProgressValue;
		_progressValueLabel.text = _progresSlider.value + _E914._E000(833) + _progresSlider.maxValue;
		switch (_E000.State)
		{
		case NotesTaskState.Active:
			_statusBackground.color = _activeStatusBackground;
			_statusLabel.text = _E914._E000(89503);
			_statusLabel.color = _activeFont;
			break;
		case NotesTaskState.Finished:
			_statusBackground.color = _finishedStatusBackground;
			_statusLabel.text = _E914._E000(89472);
			_statusLabel.color = _finishedFont;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		Toggle component = GetComponent<Toggle>();
		component.onValueChanged.RemoveAllListeners();
		component.onValueChanged.AddListener(delegate(bool flag)
		{
			if (flag)
			{
				_E001();
				_taskDescription._E000(_E000);
			}
			else
			{
				_E002();
			}
		});
	}

	private new void _E001()
	{
		_E003(_selectedBackground);
	}

	private void _E002()
	{
		_E003(_defaultBackground);
	}

	private void _E003(Color _E000)
	{
		foreach (Image backgroundImage in _backgroundImages)
		{
			backgroundImage.color = _E000;
		}
	}
}
