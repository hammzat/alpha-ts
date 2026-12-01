namespace EFT.UGUI;

public sealed class GameUI : MonoBehaviourSingleton<GameUI>
{
	public BattleUiScreen BattleUiScreen;

	public TimerPanel TimerPanel;

	public BattleUIPanelDeath BattleUiPanelDeath;

	public BattleUIPanelExitTrigger BattleUiPanelExitTrigger;

	public AmmoSelector AmmoSelector;

	public ExitScreen ExitScreen;
}
