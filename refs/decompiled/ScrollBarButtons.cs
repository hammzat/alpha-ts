using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.UI;

public class ScrollBarButtons : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _E828
	{
		internal Scrollbar _E000;

		internal void _E000()
		{
			this._E000.value += 0.1f;
		}

		internal void _E001()
		{
			this._E000.value -= 0.1f;
		}
	}

	[SerializeField]
	private Button _positiveButton;

	[SerializeField]
	private Button _negativeButton;

	private void Start()
	{
		Scrollbar component = GetComponent<Scrollbar>();
		_positiveButton.onClick.AddListener(delegate
		{
			component.value += 0.1f;
		});
		_negativeButton.onClick.AddListener(delegate
		{
			component.value -= 0.1f;
		});
	}
}
