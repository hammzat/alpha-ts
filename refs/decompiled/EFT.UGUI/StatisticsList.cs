using UnityEngine;

namespace EFT.UGUI;

public class StatisticsList : MonoBehaviour
{
	[SerializeField]
	private StatsListElement _linePattern;

	public void _E000(Profile._E514 _E000)
	{
	}

	public void _E001(_E517 _E000)
	{
		Profile._E514._E515[] sessionStats = _E000.SessionStats;
		foreach (Profile._E514._E515 obj in sessionStats)
		{
			StatsListElement statsListElement = Object.Instantiate(_linePattern);
			statsListElement.transform.SetParent(base.transform, worldPositionStays: false);
			statsListElement._E000(obj);
		}
	}

	public void _E002()
	{
		base.gameObject.SetActive(value: false);
	}
}
