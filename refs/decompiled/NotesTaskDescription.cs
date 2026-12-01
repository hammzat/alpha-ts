using UnityEngine;
using UnityEngine.UI;

public class NotesTaskDescription : UIElement
{
	[SerializeField]
	private Text _taskNameLabel;

	[SerializeField]
	private Text _taskFullDescriptionLabel;

	internal void _E000(NotesScreen.Task _E000)
	{
		base._E000();
		_taskNameLabel.text = _E000.Name;
		_taskFullDescriptionLabel.text = _E000.FullDescription;
	}
}
