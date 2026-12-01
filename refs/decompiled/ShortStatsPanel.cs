using EFT.UGUI;
using UnityEngine;

public class ShortStatsPanel : MonoBehaviour
{
	[SerializeField]
	private LocalizedText _raids;

	[SerializeField]
	private LocalizedText _kills;

	[SerializeField]
	private LocalizedText _leaveRate;

	[SerializeField]
	private LocalizedText _survivalRate;

	[SerializeField]
	private LocalizedText _killsDeathRate;

	[SerializeField]
	private LocalizedText _onlineTime;

	public void _E000(float _E000, float _E001, float _E002, float _E003, float _E004, string _E005)
	{
		_raids._E001(_E000);
		_kills._E001(_E001);
		_leaveRate._E001(_E002);
		_survivalRate._E001(_E003);
		_killsDeathRate._E001(_E004);
		_onlineTime._E001(_E005);
	}
}
