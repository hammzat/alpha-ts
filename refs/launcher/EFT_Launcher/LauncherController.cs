using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Threading;
using DiffCommon.Entities;
using DiffCommon.Helpers;

namespace EFT_Launcher;

internal class LauncherController
{
	private readonly ViewModel _windowViewModel;

	private readonly Config _config;

	internal DispatcherTimer Timer;

	internal UserData UserData = new UserData();

	internal string SessionId;

	private Version CurrentVersion;

	private const int _MB = 1048576;

	public async void FullCheck()
	{
		App.Logger.Info("Starting fullcheck.");
		App.Logger.Info("Checking connection.");
		if (!(await Task.Run(() => CheckConnection())))
		{
			_windowViewModel.ErrorMessage(Localization.NoConnectionCaption);
			_windowViewModel.setState(ViewModel.State.Error, delegate
			{
				_windowViewModel.setState(ViewModel.State.Work, FullCheck);
			});
			App.Logger.Info("Connection failed.");
			return;
		}
		App.Logger.Info("Connection checked.");
		if (!(await Task.Run(() => CheckLauncherUpdates())))
		{
			await Task.Run(delegate
			{
				TryUpdateLauncher();
			});
			Environment.Exit(0);
		}
		await CheckApp();
		Version version = LauncherHelpers.GetBuildVersion(UserData.Folder + Path.DirectorySeparatorChar + LauncherHelpers.DefaultConfig.DefaultVersionFileName);
		_windowViewModel.setState(ViewModel.State.Ready, delegate
		{
			_windowViewModel.Version = ((version != null) ? version.ToString() : string.Empty);
		});
		App.Logger.Info("Fullcheck complete. Version: {0}", _windowViewModel.Version);
	}

	internal async Task CheckApp()
	{
		App.Logger.Info("CheckApp.");
		if (!IntegrityFirstCheck())
		{
			await TryRepairApp();
			return;
		}
		if (await Task.Run(() => CheckGameAppVersion()))
		{
			await TryRepairApp();
		}
		else
		{
			string patch = default(string);
			_ = patch;
			patch = await Task.Run(() => CheckGameAppUpdates());
			if (string.IsNullOrEmpty(patch))
			{
				await TryRepairApp();
				return;
			}
			await Task.Run(delegate
			{
				GetGameAppPatch(patch);
			});
			CheckApp();
		}
		App.Logger.Info("CheckApp compplete.");
	}

	internal async Task TryRepairApp()
	{
		App.Logger.Info("Try repair.");
		List<FileEntity> list = default(List<FileEntity>);
		_ = list;
		list = await Task.Run(() => CheckAppIntegrity());
		App.Logger.Info("Repair list length: " + list.Count);
		if (list != null && list.Any())
		{
			await Task.Run(delegate
			{
				RepairGameApp(list);
			});
		}
		App.Logger.Info("Try repair compplete.");
	}

	internal bool IntegrityFirstCheck()
	{
		DirectoryInfo directoryInfo = new DirectoryInfo(UserData.Folder);
		return directoryInfo.Exists && directoryInfo.GetFileSystemInfos().Any() && directoryInfo.GetFileSystemInfos().Any((FileSystemInfo f) => f.Name == LauncherHelpers.DefaultConfig.DefaultVersionFileName) && directoryInfo.GetFileSystemInfos().Any((FileSystemInfo f) => f.Name == LauncherHelpers.DefaultConfig.DefaultProcessName + ".exe");
	}

	internal List<FileEntity> CheckAppIntegrity()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Expected O, but got Unknown
		//IL_00fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0104: Expected O, but got Unknown
		App.Logger.Info("Check application completeness started.");
		if (!DownloadFilelist())
		{
			return null;
		}
		List<FileEntity> list = new List<FileEntity>();
		string text = UserData.Folder + Path.DirectorySeparatorChar + _config.DefaultFilelistName;
		App.Logger.Info("Deserialize file list.");
		FileList val = FileHelpers.DeserializeFileList(text);
		string[] files = Directory.GetFiles(UserData.Folder, "*.*", SearchOption.AllDirectories);
		FileList val2 = new FileList
		{
			Entities = new List<FileEntity>()
		};
		int num = 0;
		string[] array = files;
		foreach (string text2 in array)
		{
			_windowViewModel.ReportProgress(new Tuple<string, int>($"Checking files {num} / {files.Count()}", num * 100 / files.Count()));
			val2.Entities.Add(new FileEntity(text2, UserData.Folder));
			num++;
		}
		list = val.Entities.Except(val2.Entities).ToList();
		App.Logger.Info("Check application completeness ended.");
		return list;
	}

	internal string CheckGameAppUpdates()
	{
		App.Logger.Info("Cheking game app updates started.");
		string result = null;
		try
		{
			using WebClient webClient = new WebClient();
			result = webClient.DownloadString($"{_config.NextVersionRequest}{CurrentVersion}");
		}
		catch (WebException ex)
		{
			App.Logger.Info("Checking game app updets error: {0}.", ex.Message);
			return null;
		}
		return result;
	}

	internal bool CheckGameAppVersion()
	{
		App.Logger.Info("Checking game app version started.");
		string versionFile = UserData.Folder + Path.DirectorySeparatorChar + LauncherHelpers.DefaultConfig.DefaultVersionFileName;
		Version buildVersion = LauncherHelpers.GetBuildVersion(versionFile);
		Version result;
		using (WebClient webClient = new WebClient())
		{
			try
			{
				string input = webClient.DownloadString(new Uri(_config.GameAppVersionRequest));
				Version.TryParse(input, out result);
			}
			catch (WebException ex)
			{
				string text = $"Checking game app version error: {ex.Message}.";
				_windowViewModel.ReportMessage(text);
				App.Logger.Info(text);
				return false;
			}
		}
		App.Logger.Info("Checking game app version completed.");
		CurrentVersion = buildVersion;
		return buildVersion == result;
	}

	private bool CheckConnection()
	{
		using (WebClient webClient = new WebClient())
		{
			try
			{
				webClient.DownloadString($"{_config.DefaultDiffServerHostLink}?=");
			}
			catch (WebException)
			{
				return false;
			}
		}
		return true;
	}

	private bool CheckLauncherUpdates()
	{
		App.Logger.Info("Checking launcher started.");
		Version version = Assembly.GetEntryAssembly().GetName().Version;
		string fileChecksum = FileHelpers.GetFileChecksum(Assembly.GetExecutingAssembly().Location);
		Version result;
		using (WebClient webClient = new WebClient())
		{
			try
			{
				string input = webClient.DownloadString(_config.LauncherVersionRequest);
				Version.TryParse(input, out result);
			}
			catch (Exception ex)
			{
				App.Logger.Info<string, string>("Launcher version request exception: {0}.\n{1}.", ex.Message, "Checking launcher aborted");
				return false;
			}
			try
			{
				string text = webClient.DownloadString(new Uri(_config.LauncherChecksumRequest));
			}
			catch (WebException ex2)
			{
				App.Logger.Info<string, string>("Launcher checksum request exception: {0}.\n{1}.", ex2.Message, "Checking launcher aborted");
				return false;
			}
		}
		bool flag = version == result;
		App.Logger.Info("Checking launcher completed. Result: {0}.", flag);
		return flag;
	}

	public LauncherController(ViewModel viewModel, Config config)
	{
		App.Logger.Info("Form controller initialized.");
		CheckTmpData();
		_windowViewModel = viewModel;
		_config = config;
		Timer = new DispatcherTimer
		{
			Interval = new TimeSpan(0, 1, 0)
		};
	}

	private void CheckTmpData()
	{
		if (File.Exists(LauncherHelpers.tmpExecutableFileName))
		{
			try
			{
				File.Delete(LauncherHelpers.tmpExecutableFileName);
			}
			catch (Exception ex)
			{
				App.Logger.Info(ex.Message);
			}
		}
	}

	public bool TryLoadUserData()
	{
		string text = LauncherHelpers.LoadLoginInfo();
		string loginAppData = LauncherHelpers.LoadLoginAppInfo();
		string folder = LauncherHelpers.LoadFolderInfo();
		UserData = new UserData
		{
			LoginData = text,
			LoginAppData = loginAppData,
			Folder = folder
		};
		if (string.IsNullOrEmpty(text))
		{
			return false;
		}
		return true;
	}

	private void TryUpdateLauncher()
	{
		App.Logger.Info("Try update launcher.");
		using (WebClient webClient = new WebClient())
		{
			string text;
			try
			{
				text = webClient.DownloadString(new Uri(_config.LauncherVersionRequest));
			}
			catch (WebException ex)
			{
				_windowViewModel.ReportProgress(new Tuple<string, int>(Localization.NoConnectionCaption, 0));
				App.Logger.Info("Launcher update error: {0}.", ex.Message);
				return;
			}
			Version version = Assembly.GetExecutingAssembly().GetName().Version;
			if (string.IsNullOrEmpty(text) || !Version.TryParse(text, out var result) || result == version)
			{
				return;
			}
			string text2 = null;
			try
			{
				text2 = webClient.DownloadString(new Uri(_config.LauncherUrlRequest));
			}
			catch (WebException ex2)
			{
				App.Logger.Info("Launcher update error: {0}.", ex2.Message);
			}
			webClient.DownloadProgressChanged += delegate(object s, DownloadProgressChangedEventArgs a)
			{
				_windowViewModel.ReportProgress(new Tuple<string, int>(Localization.UpdatingLauncherCaption, a.ProgressPercentage));
			};
			if (string.IsNullOrEmpty(text2))
			{
				App.Logger.Info("Launcher url is null");
				_windowViewModel.ReportMessage(Localization.LaucherUpdateErrorCaption);
				return;
			}
			try
			{
				webClient.DownloadFileTaskAsync(text2, LauncherHelpers.newExecutableFileName).Wait();
			}
			catch (WebException ex3)
			{
				App.Logger.Info("Actual launcher download error: {0}.", ex3.Message);
				_windowViewModel.ReportMessage(Localization.LaucherUpdateErrorCaption);
				return;
			}
		}
		_windowViewModel.ReportMessage(Localization.RestartingCaption + "...");
		try
		{
			File.Move(LauncherHelpers.eftExecutableFileName, LauncherHelpers.tmpExecutableFileName);
			File.Move(LauncherHelpers.newExecutableFileName, LauncherHelpers.eftExecutableFileName);
		}
		catch (Exception ex4)
		{
			_windowViewModel.ReportMessage(Localization.LaucherUpdateErrorCaption);
			App.Logger.Info("Launcher update error: {0}.", ex4.Message);
		}
		string eftExecutableFileName = LauncherHelpers.eftExecutableFileName;
		Process.Start(eftExecutableFileName, "r");
	}

	private bool DownloadFilelist()
	{
		App.Logger.Info("Downloading file list started.");
		using (WebClient webClient = new WebClient())
		{
			string text;
			try
			{
				App.Logger.Info("Filelist request.");
				text = webClient.DownloadString(_config.FilelistRequest);
			}
			catch (WebException ex)
			{
				App.Logger.Info("Filelist request error. {0}", ex.Message);
				return false;
			}
			try
			{
				App.Logger.Info("Downloading filelist.");
				if (string.IsNullOrEmpty(text))
				{
					return false;
				}
				string fileName = UserData.Folder + Path.DirectorySeparatorChar + _config.DefaultFilelistName;
				webClient.DownloadFile(new Uri(text), fileName);
				App.Logger.Info("Downloading filelist completed.");
				return true;
			}
			catch (WebException ex2)
			{
				App.Logger.Info("Downloading filelist error. {0}", ex2.Message);
			}
		}
		return false;
	}

	private void RepairGameApp(List<FileEntity> missedOrModifiedFiles)
	{
		if (missedOrModifiedFiles == null)
		{
			App.Logger.Info("Repairing game app not started. File list to repair is null");
			return;
		}
		App.Logger.Info("Repairing game app started.");
		using WebClient webClient = new WebClient();
		string text = string.Empty;
		try
		{
			text = webClient.DownloadString(string.Format("{0}?{1}=", _config.DefaultDiffServerHostLink, "build_directory"));
		}
		catch (WebException ex)
		{
			App.Logger.Info("Repairing game app error: {0}. No CDN connection.", ex.Message);
		}
		catch (Exception ex2)
		{
			App.Logger.Info<Exception>(ex2);
		}
		float buildWeight = missedOrModifiedFiles.Sum((FileEntity entity) => entity.Weight);
		buildWeight /= 1048576f;
		float summaryWeight = 0f;
		webClient.DownloadProgressChanged += delegate(object s, DownloadProgressChangedEventArgs a)
		{
			float num2 = summaryWeight + (float)(a.BytesReceived / 1048576);
			float num3 = (1f - (buildWeight - num2) / buildWeight) * 100f;
			_windowViewModel.ReportProgress(new Tuple<string, int>($"{Localization.Downloaded}: {num2} / {(int)buildWeight} Mb", (int)num3));
		};
		for (int num = 0; num < missedOrModifiedFiles.Count(); num++)
		{
			FileEntity val = missedOrModifiedFiles[num];
			try
			{
				string text2 = UserData.Folder + Path.DirectorySeparatorChar;
				Uri address = new Uri(text + val.Path);
				string directoryName = Path.GetDirectoryName(text2 + val.Path);
				string fileName = Path.GetFileName(val.Path);
				string text3 = directoryName + Path.DirectorySeparatorChar + fileName;
				if (directoryName != null && !Directory.Exists(directoryName))
				{
					Directory.CreateDirectory(directoryName);
				}
				App.Logger.Info("Downloading file. File path: {0}.", text3);
				webClient.DownloadFileAsync(address, text3);
				while (webClient.IsBusy)
				{
					Thread.Sleep(1);
				}
				summaryWeight += (long)val.Weight / 1048576;
			}
			catch (WebException ex3)
			{
				App.Logger.Info("Repairing game app error: {0}.", ex3.Message);
			}
			catch (Exception ex4)
			{
				App.Logger.Info(ex4.Message);
			}
		}
	}

	internal void GetGameAppPatch(string patch)
	{
		if (string.IsNullOrEmpty(patch))
		{
			App.Logger.Info("[ApplyGameAppPatch] Patch link is null.");
			return;
		}
		App.Logger.Info("Applying game application patch...");
		_windowViewModel.ReportMessage($"{Localization.PatchingCaption}...");
		using (WebClient webClient = new WebClient())
		{
			string text = Directory.GetCurrentDirectory() + Path.DirectorySeparatorChar + _config.DefaultPatchesFolder;
			string patchPath = text + Path.GetFileName(patch);
			if (!Directory.Exists(text))
			{
				Directory.CreateDirectory(text);
			}
			webClient.OpenRead(patch);
			long weight = Convert.ToInt64(webClient.ResponseHeaders["Content-Length"]) / 1048576;
			webClient.DownloadProgressChanged += delegate(object s, DownloadProgressChangedEventArgs a)
			{
				_windowViewModel.ReportProgress(new Tuple<string, int>($"{Localization.DownloadingPatchCaption} {Path.GetFileNameWithoutExtension(patch)}: {weight} / {a.BytesReceived / 1048576} Mb", a.ProgressPercentage));
			};
			webClient.DownloadFileCompleted += delegate
			{
				if (!File.Exists(patchPath))
				{
					App.Logger.Info("[ApplyGameAppPatch] Patch file not found.");
					return;
				}
				App.Logger.Info("Applying patch: {0}.", patchPath);
				try
				{
					ApplyPatch(patchPath);
				}
				catch (Exception ex2)
				{
					App.Logger.Info("Patch apply error: " + ex2.Message);
					_windowViewModel.ReportMessage(Localization.PatchingCaption + "!");
				}
			};
			App.Logger.Info<string, string>("Downloading patch: {0}, path: {1}", patch, patchPath);
			try
			{
				webClient.DownloadFileTaskAsync(new Uri(patch), patchPath).Wait();
			}
			catch (WebException ex)
			{
				App.Logger.Info("Download patch error {0}.", ex.Message);
			}
		}
		_windowViewModel.ReportMessage(string.Empty);
	}

	private void ApplyPatch(string patchPath)
	{
		App.Logger.Info("Getting patch archive.");
		if (string.IsNullOrEmpty(patchPath) || !File.Exists(patchPath))
		{
			App.Logger.Info("Patch not found.");
			return;
		}
		using (FileStream stream = new FileStream(patchPath, FileMode.Open))
		{
			ZipArchive zipArchive = new ZipArchive(stream);
			ReadOnlyCollection<ZipArchiveEntry> entries = zipArchive.Entries;
			ZipArchiveEntry source = entries.Single((ZipArchiveEntry f) => f.Name == _config.DefaultFilelistName);
			string text = $"{Path.GetTempPath()}{_config.DefaultFilelistName}";
			source.ExtractToFile(text, overwrite: true);
			ApplyFilePatches(text, zipArchive);
			ZipArchiveEntry source2 = entries.Single((ZipArchiveEntry f) => f.Name == _config.DefaultVersionFileName);
			string text2 = $"{Path.GetTempPath()}{_config.DefaultVersionFileName}";
			source2.ExtractToFile(text2, overwrite: true);
			Version buildVersion = LauncherHelpers.GetBuildVersion(text2);
			LauncherHelpers.SetBuildVersion(buildVersion);
		}
		File.Delete(patchPath);
	}

	private void ApplyFilePatches(string filelist, ZipArchive archive)
	{
		App.Logger.Info("[ApplyFilePatches] Applaying started!");
		FileList val = FileHelpers.DeserializeFileList(filelist);
		int num = 0;
		foreach (FileEntity entity in val.Entities)
		{
			num++;
			_windowViewModel.ReportProgress(new Tuple<string, int>(Localization.ApplyingPatchCaption + "...", num * 100 / val.Entities.Count));
			if (entity != null && !string.IsNullOrEmpty(entity.Path))
			{
				ProcessFileEntity(entity, archive);
			}
		}
	}

	private void ProcessFileEntity(FileEntity entity, ZipArchive archive)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Expected I4, but got Unknown
		string entryName = Path.GetFileName(entity.Path);
		EFileEntityType type = entity.Type;
		switch ((int)type)
		{
		case 0:
		{
			string text5 = UserData.Folder + Path.DirectorySeparatorChar + entity.Path;
			string directoryName2 = Path.GetDirectoryName(text5);
			if (!Directory.Exists(text5) && directoryName2 != null)
			{
				try
				{
					Directory.CreateDirectory(directoryName2);
				}
				catch (Exception ex5)
				{
					App.Logger.Info("[ApplyGameAppPatch] Directory operation error: {0}.", ex5.Message);
				}
			}
			try
			{
				ZipArchiveEntry source = archive.Entries.Single((ZipArchiveEntry e) => e.Name == entryName);
				source.ExtractToFile(text5, overwrite: true);
				break;
			}
			catch (Exception ex6)
			{
				App.Logger.Info("File extracting error: " + ex6.Message);
				break;
			}
		}
		case 2:
		{
			ZipArchiveEntry zipArchiveEntry = archive.Entries.Single((ZipArchiveEntry e) => e.Name == entryName + ".patch");
			string text = $"{Path.GetTempPath()}{zipArchiveEntry.Name}";
			zipArchiveEntry.ExtractToFile(text, overwrite: true);
			string directoryName = Path.GetDirectoryName(zipArchiveEntry.Name);
			if (!Directory.Exists(_config.DefaultBuildDataFolder + directoryName))
			{
				try
				{
					Directory.CreateDirectory(_config.DefaultBuildDataFolder + directoryName);
				}
				catch (Exception ex2)
				{
					App.Logger.Info("[ApplyGameAppPatch] Directory operation error: {0}.", ex2.Message);
				}
			}
			string text2 = $"{Path.GetTempPath()}{zipArchiveEntry.Name}";
			string text3 = $"{Path.GetTempPath()}{Path.GetFileNameWithoutExtension(zipArchiveEntry.Name)}";
			string text4 = UserData.Folder + Path.DirectorySeparatorChar + Path.GetDirectoryName(zipArchiveEntry.FullName) + Path.DirectorySeparatorChar + Path.GetFileNameWithoutExtension(zipArchiveEntry.Name);
			if (!File.Exists(text4))
			{
				App.Logger.Info("[ApplyGameAppPatch] Patch target file {0} don't exists.", text4);
				break;
			}
			try
			{
				FileHelpers.ApplyPatch(text4, text2, text3);
				App.Logger.Info("[ApplyGameAppPatch] Patch applied: {0}.", text2);
			}
			catch (Exception ex3)
			{
				App.Logger.Info<string, string>("[ApplyGameAppPatch] Patch applying error: {0}. Patch file: {1}", ex3.Message, text2);
			}
			try
			{
				File.Delete(text4);
				File.Move(text3, text4);
				File.Delete(text);
				break;
			}
			catch (Exception ex4)
			{
				App.Logger.Info("[ApplyGameAppPatch] File operation error: {0}.", ex4.Message);
				break;
			}
		}
		case 1:
			try
			{
				File.Delete(_config.DefaultBuildDataFolder + Path.GetFileNameWithoutExtension(entity.Path));
				App.Logger.Info("[ApplyGameAppPatch] Entity removed: {0}.", entity.Path);
				break;
			}
			catch (Exception ex)
			{
				App.Logger.Info("[ApplyGameAppPatch] File operation error: {0}.", ex.Message);
				break;
			}
		}
	}
}
