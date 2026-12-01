using System;
using System.IO;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Forms;
using DiffCommon.Helpers;
using Microsoft.Win32;

namespace EFT_Launcher;

public class LauncherHelpers
{
	private static string companyName = "BattleState Games";

	private static string productName = "Escape from Tarkov Alpha";

	internal static string eftExecutableFileName = "EFT_Launcher.exe";

	internal static string tmpExecutableFileName = "tmpExec";

	internal static string newExecutableFileName = "newExec";

	private static string subProduct = "Launcher";

	internal static string Token = "token";

	internal static string ParametersFileName = "parameters.json";

	internal const string EncryptedKey1 = "bC5vLmcuaS5u";

	internal static string EncryptedKey2 = "bG9naW5fZGF0YQ==";

	public static Config DefaultConfig => new Config
	{
		DefaultDiffServerHostLink = "http://85.195.116.206/",
		DefaultFilelistName = "Filelist.json",
		DefaultProcessName = "Escape from Tarkov Alpha",
		DefaultPatchesFolder = "patches\\",
		DefaultBuildDataFolder = "Escape from Tarkov Alpha_Data\\",
		DefaultVersionFileName = "version.json"
	};

	private static string subKeyPath => $"SOFTWARE\\{companyName}\\{productName}\\{subProduct}";

	internal static Version GetBuildVersion(string versionFile = "version.json")
	{
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(BuildVersion));
		if (!File.Exists(versionFile))
		{
			return null;
		}
		using (FileStream stream = new FileStream(versionFile, FileMode.Open))
		{
			BuildVersion val = null;
			try
			{
				object obj = dataContractJsonSerializer.ReadObject((Stream)stream);
				val = (BuildVersion)((obj is BuildVersion) ? obj : null);
			}
			catch (Exception ex)
			{
				App.Logger.Info("Getting build version error: {0}.", ex.Message);
			}
			if (val != null)
			{
				return new Version(val.CurrentVersion);
			}
		}
		return null;
	}

	internal static void SetBuildVersion(Version version, string versionFile = "version.json")
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Expected O, but got Unknown
		DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(BuildVersion));
		if (!File.Exists(versionFile))
		{
			return;
		}
		BuildVersion graph = new BuildVersion
		{
			CurrentVersion = version.ToString()
		};
		using FileStream stream = new FileStream(versionFile, FileMode.Create);
		dataContractJsonSerializer.WriteObject((Stream)stream, (object)graph);
	}

	public static string GetMd5Hash(HashAlgorithm md5Hash, string input)
	{
		byte[] array = md5Hash.ComputeHash(Encoding.UTF8.GetBytes(input));
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < array.Length; i++)
		{
			stringBuilder.Append(array[i].ToString("x2"));
		}
		return stringBuilder.ToString();
	}

	internal static void SaveUserData(UserData userData)
	{
		SaveLoginData(userData.LoginData);
		SaveLoginAppData(userData.LoginAppData);
	}

	internal static string LoadFolderInfo()
	{
		string text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Path.DirectorySeparatorChar + ParametersFileName;
		string result = string.Empty;
		try
		{
			Parameters parameters = FileHelpers.DeserializeEntity<Parameters>(text);
			if (parameters != null && Directory.Exists(parameters.path))
			{
				result = parameters.path;
			}
		}
		catch (Exception ex)
		{
			App.Logger.Info(ex.Message);
		}
		return result;
	}

	internal static void SaveFolder(string folder)
	{
		Parameters parameters = new Parameters
		{
			path = folder
		};
		string text = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Path.DirectorySeparatorChar + ParametersFileName;
		try
		{
			FileHelpers.SerializeEntity((object)parameters, text);
		}
		catch (Exception ex)
		{
			App.Logger.Info(ex.Message);
		}
	}

	internal static void SaveLoginData(string data)
	{
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(subKeyPath);
			registryKey.SetValue(EncryptedKey2, data, RegistryValueKind.String);
			registryKey.Close();
		}
		catch (Exception ex)
		{
			App.Logger.Info(ex.Message);
		}
	}

	internal static void SaveLoginAppData(string data)
	{
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(subKeyPath);
			registryKey.SetValue("bC5vLmcuaS5u", data, RegistryValueKind.String);
			registryKey.Close();
		}
		catch (Exception ex)
		{
			App.Logger.Info(ex.Message);
		}
	}

	internal static void DeleteLoginInfo()
	{
		try
		{
			RegistryKey registryKey = Registry.CurrentUser.CreateSubKey(subKeyPath);
			registryKey.DeleteValue("bC5vLmcuaS5u");
			registryKey.DeleteValue(EncryptedKey2);
		}
		catch (Exception ex)
		{
			App.Logger.Info("Remove login error: " + ex.Message);
		}
	}

	internal static string LoadLoginInfo()
	{
		RegistryKey registryKey = null;
		string result = string.Empty;
		try
		{
			registryKey = Registry.CurrentUser.OpenSubKey(subKeyPath);
			result = registryKey.GetValue(EncryptedKey2).ToString();
		}
		catch (Exception ex)
		{
			App.Logger.Info("Login load error: " + ex.Message);
		}
		return result;
	}

	internal static string LoadLoginAppInfo()
	{
		RegistryKey registryKey = null;
		string result = string.Empty;
		try
		{
			registryKey = Registry.CurrentUser.OpenSubKey(subKeyPath);
			result = registryKey.GetValue("bC5vLmcuaS5u").ToString();
		}
		catch (Exception ex)
		{
			App.Logger.Info("Login load error: " + ex.Message);
		}
		return result;
	}

	internal static void DeleteFolderInfo()
	{
		try
		{
			string path = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) + Path.DirectorySeparatorChar + ParametersFileName;
			if (File.Exists(path))
			{
				File.Delete(path);
			}
		}
		catch (Exception ex)
		{
			App.Logger.Info(ex.Message);
		}
	}

	internal static string GetUserPath()
	{
		string directoryName = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
		FolderBrowserDialog folderBrowserDialog = new FolderBrowserDialog();
		folderBrowserDialog.Description = Localization.FolderCaption;
		folderBrowserDialog.ShowDialog();
		string selectedPath = folderBrowserDialog.SelectedPath;
		if (!CheckUserPath(selectedPath))
		{
			return string.Empty;
		}
		string empty = string.Empty;
		try
		{
			string path = $"{selectedPath}{Path.DirectorySeparatorChar}{DefaultConfig.DefaultProcessName}.exe";
			string text = (File.Exists(path) ? selectedPath : (selectedPath + Path.DirectorySeparatorChar + DefaultConfig.DefaultProcessName));
			empty = text;
		}
		catch (Exception ex)
		{
			App.Logger.Info("Install folder error: " + ex.Message);
			MessageBox.Show(Localization.NotValidFolderCaption);
			return string.Empty;
		}
		return empty;
	}

	private static bool CheckUserPath(string path)
	{
		if (!Directory.Exists(path))
		{
			return false;
		}
		using (WebClient webClient = new WebClient())
		{
			long result = 0L;
			try
			{
				string s = webClient.DownloadString(string.Format("{0}?{1}=", DefaultConfig.DefaultDiffServerHostLink, "build_weight"));
				long.TryParse(s, out result);
			}
			catch (WebException ex)
			{
				App.Logger.Info(ex.Message);
				MessageBox.Show(Localization.NoConnectionCaption);
				return false;
			}
			catch (Exception ex2)
			{
				App.Logger.Info(ex2.Message);
			}
			string defaultDrive = Path.GetPathRoot(path);
			long availableFreeSpace = (from d in DriveInfo.GetDrives()
				where d.Name == defaultDrive
				select d).FirstOrDefault().AvailableFreeSpace;
			if (availableFreeSpace < result * 2)
			{
				MessageBox.Show(Localization.NotEnoughSpaceCaption + defaultDrive);
				GetUserPath();
			}
		}
		return true;
	}

	internal static long GetAvailableSpaceOnDefaultDrive()
	{
		string defaultDrive = Path.GetPathRoot(Environment.SystemDirectory);
		return (from d in DriveInfo.GetDrives()
			where d.Name == defaultDrive
			select d).FirstOrDefault().AvailableFreeSpace;
	}
}
