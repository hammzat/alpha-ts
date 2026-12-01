using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

namespace EFT;

public class PhraseTestView : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E81D
	{
		internal BaseSpeaker _E000;

		internal PhraseTestView _E001;

		internal void _E000()
		{
			_E001._E001(this._E000);
		}
	}

	[SerializeField]
	private GameObject _speakersPanel;

	[SerializeField]
	private GameObject _soundsPanel;

	[SerializeField]
	private GameObject _mainPanel;

	[SerializeField]
	private Button _showUi;

	[SerializeField]
	private Button _speakerLayoutButton;

	[SerializeField]
	private Button _soundLayoutButton;

	private int m__E000;

	private void Awake()
	{
		if (_showUi != null)
		{
			_showUi.onClick.AddListener(delegate
			{
				_mainPanel.SetActive(!_mainPanel.activeSelf);
			});
		}
	}

	private void _E000()
	{
		_E002(_speakersPanel);
		foreach (BaseSpeaker speaker in _E65E.Instance.Speakers)
		{
			Button button = Object.Instantiate(_speakerLayoutButton);
			button.transform.SetParent(_speakersPanel.transform);
			button.GetComponent<RectTransform>().localScale = Vector3.one;
			button.gameObject.SetActive(value: true);
			button.GetComponentInChildren<Text>().text = speaker.gameObject.name;
			button.GetComponent<Image>().color = new Color(Random.Range(0f, 1f), Random.Range(0f, 1f), Random.Range(0f, 1f));
			BaseSpeaker baseSpeaker = speaker;
			button.onClick.AddListener(delegate
			{
				_E001(baseSpeaker);
			});
		}
	}

	public void _E001(BaseSpeaker _E000)
	{
		_E002(_soundsPanel);
		int num = _E000.Phrases.Length;
		for (int i = 0; i < num; i++)
		{
			Button button = Object.Instantiate(_soundLayoutButton);
			button.transform.SetParent(_soundsPanel.transform);
			button.GetComponent<RectTransform>().localScale = Vector3.one;
			button.gameObject.SetActive(value: true);
			_E000.Source.source1.maxDistance = 10f;
		}
	}

	private void _E002(GameObject _E000)
	{
		Button[] componentsInChildren = _E000.GetComponentsInChildren<Button>();
		Button[] array = componentsInChildren;
		foreach (Button button in array)
		{
			Object.DestroyImmediate(button.gameObject);
		}
	}

	[CompilerGenerated]
	private void _E003()
	{
		_mainPanel.SetActive(!_mainPanel.activeSelf);
	}
}
