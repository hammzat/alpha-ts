namespace EFT.UGUI;

public sealed class LoginUI : MonoBehaviourSingleton<LoginUI>
{
	public LoginScreen LoginScreen;

	public ValidateDeviceIdScreen ValidateDeviceIdScreen;

	public WelcomeScreen WelcomeScreen;

	public SetNicknameScreen SetNicknameScreen;

	public SideSelectionScreen SideSelectionScreen;

	public RestorePasswordScreen RestorePasswordScreen;

	public ProfileLoadingScreen ProfileLoadingScreen;

	public NicknameInputStartScreen NicknameInputStartScreen;
}
