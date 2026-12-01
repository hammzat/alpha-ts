using UnityEngine.EventSystems;

namespace EFT.UGUI;

public sealed class MenuUI : MonoBehaviourSingleton<MenuUI>
{
	public EventSystem EventSystem;

	public TradersScreen TradersScreen;

	public MatchMakerSideSelectionScreen MatchMakerSideSelectionScreen;

	public MatchMakerSelectionLocationScreen MatchMakerSelectionLocationScreen;

	public MatchMakerAcceptScreen MatchMakerAcceptScreen;

	public MatchmakerTimeHasCome MatchmakerTimeHasCome;

	public MatchmakerOfflineRaid MatchmakerOfflineRaid;

	public MatchmakerFinalCountdown MatchmakerFinalCountdown;

	public OperationQueueIndicator OperationQueueIndicator;
}
