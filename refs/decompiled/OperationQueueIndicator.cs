using System.Runtime.CompilerServices;
using UnityEngine;

public class OperationQueueIndicator : UIElement
{
	[CompilerGenerated]
	private sealed class _E7E5
	{
		internal _E6A1 _E000;

		internal OperationQueueIndicator _E001;

		internal void _E000(bool _E000)
		{
			_E001._loader.SetActive(this._E000.AwaitingResponse);
		}
	}

	[SerializeField]
	private GameObject _loader;

	public void _E000(_E6A1 _E000)
	{
		base._E000();
		UI._E003(_E000.QueueStatusChanged, delegate
		{
			_loader.SetActive(_E000.AwaitingResponse);
		});
	}

	private void OnDestroy()
	{
		Close();
	}
}
