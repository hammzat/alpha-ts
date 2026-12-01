namespace EFT_Launcher;

public class Config
{
	public string DefaultDiffServerHostLink;

	public string DefaultFilelistName;

	public string DefaultProcessName;

	public string DefaultClientLink;

	public string DefaultPatchesFolder;

	public string DefaultBuildDataFolder;

	public string DefaultVersionFileName;

	public string LauncherVersionRequest => string.Format("{0}?{1}=", DefaultDiffServerHostLink, "launcher_version");

	public string FilelistRequest => string.Format("{0}?{1}=", DefaultDiffServerHostLink, "filelist");

	public string GameAppVersionRequest => string.Format("{0}?{1}=", DefaultDiffServerHostLink, "version");

	public string LauncherChecksumRequest => string.Format("{0}?{1}=", DefaultDiffServerHostLink, "launcher_checksum");

	public string LauncherUrlRequest => string.Format("{0}?{1}=", DefaultDiffServerHostLink, "launcher_url");

	public string BuildUrlRequest => string.Format("{0}?{1}=", DefaultDiffServerHostLink, "build_url");

	public string BuildWeightRequest => string.Format("{0}?{1}=", DefaultDiffServerHostLink, "build_weight");

	public string FileServerPathRequest => string.Format("{0}?{1}=", DefaultDiffServerHostLink, "fileserver_path");

	public string NextVersionRequest => string.Format("{0}?{1}=", DefaultDiffServerHostLink, "next_version");
}
