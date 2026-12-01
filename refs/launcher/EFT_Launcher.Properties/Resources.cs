using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.Resources;
using System.Runtime.CompilerServices;

namespace EFT_Launcher.Properties;

[GeneratedCode("System.Resources.Tools.StronglyTypedResourceBuilder", "4.0.0.0")]
[DebuggerNonUserCode]
[CompilerGenerated]
public class Resources
{
	private static ResourceManager resourceMan;

	private static CultureInfo resourceCulture;

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static ResourceManager ResourceManager
	{
		get
		{
			if (resourceMan == null)
			{
				ResourceManager resourceManager = new ResourceManager("EFT_Launcher.Properties.Resources", typeof(Resources).Assembly);
				resourceMan = resourceManager;
			}
			return resourceMan;
		}
	}

	[EditorBrowsable(EditorBrowsableState.Advanced)]
	public static CultureInfo Culture
	{
		get
		{
			return resourceCulture;
		}
		set
		{
			resourceCulture = value;
		}
	}

	public static string AppliyngPatchCaption => ResourceManager.GetString("AppliyngPatchCaption", resourceCulture);

	public static string CheckinFilesCaption => ResourceManager.GetString("CheckinFilesCaption", resourceCulture);

	public static string CheckIntegrityCaption => ResourceManager.GetString("CheckIntegrityCaption", resourceCulture);

	public static string CheckUpdatesCaption => ResourceManager.GetString("CheckUpdatesCaption", resourceCulture);

	public static string DeleteGameCaption => ResourceManager.GetString("DeleteGameCaption", resourceCulture);

	public static string Downloaded => ResourceManager.GetString("Downloaded", resourceCulture);

	public static string DownloadingCaption => ResourceManager.GetString("DownloadingCaption", resourceCulture);

	public static string DownloadingFilesCaption => ResourceManager.GetString("DownloadingFilesCaption", resourceCulture);

	public static string DownloadingPatchCaption => ResourceManager.GetString("DownloadingPatchCaption", resourceCulture);

	public static string LoggedCaption => ResourceManager.GetString("LoggedCaption", resourceCulture);

	public static string LoginCaption => ResourceManager.GetString("LoginCaption", resourceCulture);

	public static string LogOutCaption => ResourceManager.GetString("LogOutCaption", resourceCulture);

	public static string NoConnectionCaption => ResourceManager.GetString("NoConnectionCaption", resourceCulture);

	public static string NotEnoughSpaceCaption => ResourceManager.GetString("NotEnoughSpaceCaption", resourceCulture);

	public static string NotValidFolderCaption => ResourceManager.GetString("NotValidFolderCaption", resourceCulture);

	public static string PatchingCaption => ResourceManager.GetString("PatchingCaption", resourceCulture);

	public static string PlayCaption => ResourceManager.GetString("PlayCaption", resourceCulture);

	public static string ReadyCaption => ResourceManager.GetString("ReadyCaption", resourceCulture);

	public static string RememberCaption => ResourceManager.GetString("RememberCaption", resourceCulture);

	public static string RetryCaption => ResourceManager.GetString("RetryCaption", resourceCulture);

	public static string SetFolderCaption => ResourceManager.GetString("SetFolderCaption", resourceCulture);

	public static string String => ResourceManager.GetString("String", resourceCulture);

	public static string SureCaption => ResourceManager.GetString("SureCaption", resourceCulture);

	public static string VersionCaption => ResourceManager.GetString("VersionCaption", resourceCulture);

	internal Resources()
	{
	}
}
