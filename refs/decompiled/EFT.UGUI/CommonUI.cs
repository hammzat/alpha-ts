using Assets.Scripts.UGUI.Handbook_Screen;

namespace EFT.UGUI;

public sealed class CommonUI : MonoBehaviourSingleton<CommonUI>
{
	public InventoryScreen InventoryScreen;

	public MenuScreen MenuScreen;

	public ReconnectionScreen ReconnectionScreen;

	public SettingsScreen SettingsScreen;

	public HandbookScreen HandbookScreen;

	public MenuChatBar MenuChatBar;
}
