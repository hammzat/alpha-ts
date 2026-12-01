using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Reflection;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Forms;
using System.Windows.Input;
using ComponentAce.Compression.Libs.zlib;

namespace EFT_Launcher;

internal class ViewModel : INotifyPropertyChanged
{
	internal enum State
	{
		Start,
		Folder,
		Work,
		Error,
		Login,
		Ready
	}

	private readonly LauncherController _controller;

	private readonly MainWindow _mainWindow;

	private SynchronizationContext _synchronizationContext;

	private State _state;

	private bool _startState;

	private bool _loginState;

	private bool _folderState;

	private bool _errorState;

	private bool _workState;

	private bool _readyState;

	private ICommand _exitCommand;

	private ICommand _minimizeCommand;

	private ICommand _menuCommand;

	public ICommand _loginCommand;

	private ICommand _retryCommand;

	public ICommand _playCommand;

	public ICommand _checkIntegrity;

	private ICommand _checkUpdates;

	private ICommand _logOut;

	private ICommand _deleteGame;

	private ICommand _getFolderMenuCommand;

	private ICommand _acceptButtonCommand;

	private ICommand _cancelButtonCommand;

	private DateTime _previousTime = DateTime.Now;

	public State CurrentState
	{
		get
		{
			return _state;
		}
		set
		{
			_state = value;
		}
	}

	public bool StartState
	{
		get
		{
			return _startState;
		}
		set
		{
			_startState = value;
			RaisePropertyChanged("StartState");
		}
	}

	public bool LoginState
	{
		get
		{
			return _loginState;
		}
		set
		{
			_loginState = value;
			RaisePropertyChanged("LoginState");
		}
	}

	public bool FolderState
	{
		get
		{
			return _folderState;
		}
		set
		{
			_folderState = value;
			RaisePropertyChanged("FolderState");
		}
	}

	public bool ErrorState
	{
		get
		{
			return _errorState;
		}
		set
		{
			_errorState = value;
			RaisePropertyChanged("ErrorState");
		}
	}

	public bool WorkState
	{
		get
		{
			return _workState;
		}
		set
		{
			_workState = value;
			RaisePropertyChanged("WorkState");
		}
	}

	public bool ReadyState
	{
		get
		{
			return _readyState;
		}
		set
		{
			_readyState = value;
			RaisePropertyChanged("ReadyState");
		}
	}

	private string _logged { get; set; }

	public string Logged
	{
		get
		{
			return (!string.IsNullOrEmpty(_logged)) ? $"{Localization.LoggedCaption} _{_logged}" : string.Empty;
		}
		set
		{
			_logged = value;
			RaisePropertyChanged("Logged");
		}
	}

	private string _reportText { get; set; }

	public string ReportText
	{
		get
		{
			return _reportText;
		}
		set
		{
			_reportText = value;
			RaisePropertyChanged("ReportText");
		}
	}

	private string _errorText { get; set; }

	public string ErrorText
	{
		get
		{
			return _errorText;
		}
		set
		{
			_errorText = value;
			RaisePropertyChanged("ErrorText");
		}
	}

	private string _downloadProgressText { get; set; }

	public string DownloadProgressText
	{
		get
		{
			return _downloadProgressText;
		}
		set
		{
			_downloadProgressText = value;
			RaisePropertyChanged("DownloadProgressText");
		}
	}

	private int _downloadProgress { get; set; }

	public int DownloadProgress
	{
		get
		{
			return _downloadProgress;
		}
		set
		{
			_downloadProgress = value;
			RaisePropertyChanged("DownloadProgress");
		}
	}

	private string _version { get; set; }

	public string Version
	{
		get
		{
			return $"{Localization.GameCaption}: {_version} | {Localization.LauncherCaption}: {Assembly.GetEntryAssembly().GetName().Version}";
		}
		set
		{
			_version = value;
			RaisePropertyChanged("Version");
		}
	}

	private bool _isRemember { get; set; }

	public bool IsRemember
	{
		get
		{
			return _isRemember;
		}
		set
		{
			_isRemember = value;
			RaisePropertyChanged("IsRemember");
		}
	}

	private bool _menuButtonVisible { get; set; }

	public bool MenuButtonVisible
	{
		get
		{
			return _menuButtonVisible;
		}
		set
		{
			_menuButtonVisible = value;
			RaisePropertyChanged("MenuButtonVisible");
		}
	}

	private bool _menuVisible { get; set; }

	public bool MenuVisible
	{
		get
		{
			return _menuVisible;
		}
		set
		{
			_menuVisible = value;
			RaisePropertyChanged("MenuVisible");
		}
	}

	private string _login { get; set; }

	public string Login
	{
		get
		{
			return _login;
		}
		set
		{
			_login = value;
			RaisePropertyChanged("Login");
		}
	}

	private string _password { get; set; }

	public string Password
	{
		get
		{
			return _password;
		}
		set
		{
			_password = value;
			RaisePropertyChanged("Password");
		}
	}

	private string _folderPath { get; set; }

	public string FolderPath
	{
		get
		{
			return _folderPath;
		}
		set
		{
			_folderPath = value;
			RaisePropertyChanged("FolderPath");
		}
	}

	public ICommand ExitCommand => _exitCommand ?? (_exitCommand = new Command(delegate
	{
		Environment.Exit(0);
	}, canExecute: true));

	public ICommand MinimizeCommand => _minimizeCommand ?? (_minimizeCommand = new Command(delegate
	{
		_mainWindow.WindowState = WindowState.Minimized;
	}, canExecute: true));

	public ICommand MenuCommand => _menuCommand ?? (_menuCommand = new Command(delegate
	{
		MenuVisible = !MenuVisible;
	}, canExecute: true));

	public ICommand LoginCommand => _loginCommand ?? (_loginCommand = new Command<object>(LoginCallback));

	public ICommand RetryCommand => _retryCommand ?? (_retryCommand = new Command(start, canExecute: true));

	public ICommand PlayCommand => _playCommand ?? (_playCommand = new Command(delegate
	{
		string arguments = string.Format("-{0}={1} -{2}={3}", "bC5vLmcuaS5u", _controller.UserData.LoginAppData, LauncherHelpers.Token, _controller.SessionId);
		Process.Start($"{_controller.UserData.Folder + Path.DirectorySeparatorChar + LauncherHelpers.DefaultConfig.DefaultProcessName}.exe", arguments);
		Environment.Exit(0);
	}, canExecute: true));

	public ICommand CheckIntegrity => _checkIntegrity ?? (_checkIntegrity = new Command(delegate
	{
		setState(State.Work, async delegate
		{
			await _controller.TryRepairApp();
			setState(State.Ready, delegate
			{
				Version = LauncherHelpers.GetBuildVersion(_controller.UserData.Folder + Path.DirectorySeparatorChar + LauncherHelpers.DefaultConfig.DefaultVersionFileName).ToString();
			});
			MenuVisible = false;
		});
	}, canExecute: true));

	public ICommand CheckUpdates => _checkUpdates ?? (_checkUpdates = new Command(delegate
	{
		setState(State.Work, async delegate
		{
			ReportMessage(Localization.CheckUpdatesCaption + "...");
			await Task.Run(delegate
			{
				if (!_controller.CheckGameAppVersion())
				{
					string patch = _controller.CheckGameAppUpdates();
					_controller.GetGameAppPatch(patch);
					_controller.CheckApp();
				}
			});
			setState(State.Ready, delegate
			{
				Version = LauncherHelpers.GetBuildVersion(_controller.UserData.Folder + Path.DirectorySeparatorChar + LauncherHelpers.DefaultConfig.DefaultVersionFileName).ToString();
			});
			MenuVisible = false;
			ReportMessage(Localization.VersionCheckedCaption + "!");
		});
	}, canExecute: true));

	public ICommand LogOut => _logOut ?? (_logOut = new Command(delegate
	{
		if (System.Windows.Forms.MessageBox.Show(Localization.SureCaption, Localization.LogOutCaption, MessageBoxButtons.YesNo).ToString() == "Yes")
		{
			CurrentState = State.Login;
			Login = string.Empty;
			Logged = string.Empty;
			Password = string.Empty;
			LauncherHelpers.DeleteLoginInfo();
			setState(State.Start, null);
		}
	}, canExecute: true));

	public ICommand DeleteGame => _deleteGame ?? (_deleteGame = new Command(delegate
	{
		if (System.Windows.Forms.MessageBox.Show(Localization.SureCaption, Localization.DeleteGameCaption, MessageBoxButtons.YesNo).ToString() == "Yes")
		{
			ReportMessage(Localization.DeletingGameCaption + "...");
			DirectoryInfo directoryInfo = new DirectoryInfo(_controller.UserData.Folder);
			try
			{
				directoryInfo.Delete(recursive: true);
			}
			catch (IOException ex)
			{
				App.Logger.Info(ex.Message);
				System.Windows.Forms.MessageBox.Show(Localization.UninstallErrorCaption + "!");
			}
		}
		MenuVisible = false;
	}, canExecute: true));

	public ICommand GetFolderMenuCommand => _getFolderMenuCommand ?? (_getFolderMenuCommand = new Command(GetFolderCallback, canExecute: true));

	public ICommand AcceptButtonCommand => _acceptButtonCommand ?? (_acceptButtonCommand = new Command(AcceptPathCallback, canExecute: true));

	public ICommand CancelButtonCommand => _cancelButtonCommand ?? (_cancelButtonCommand = new Command(CancelGettingPathCallback, canExecute: true));

	public event PropertyChangedEventHandler PropertyChanged;

	private void start()
	{
		if (_controller.TryLoadUserData())
		{
			setState(State.Login, delegate
			{
				Backend.Instance.Login(_controller.UserData.LoginData, loginFinished);
			});
		}
		else
		{
			setState(State.Start, null);
		}
	}

	private void loginFinished(JsonResponse response, string sessionId)
	{
		App.Logger.Info<JsonResponse>("LoginFinished. Response: {0}", response);
		if (response == null || string.IsNullOrEmpty(sessionId))
		{
			setState(State.Start, delegate
			{
				ReportMessage(Localization.NoConnectionCaption);
			});
			return;
		}
		App.Logger.Info<int, string, object>("LoginFinished. Err: {0}, errmsg: {1}, data: {2}", response.err, response.errmsg, response.data);
		if (response.err == 0)
		{
			processLoginFinished(sessionId);
			if (string.IsNullOrEmpty(_controller.UserData.Folder))
			{
				setState(State.Folder, null);
			}
			else
			{
				setState(State.Work, _controller.FullCheck);
			}
		}
		else
		{
			setState(State.Start, delegate
			{
				ReportMessage(Localization.LoginErrorCaption);
			});
		}
	}

	private void processLoginFinished(string sessionId)
	{
		LoginRequestData loginRequestData = Backend.Instance.ExtractLoginData(_controller.UserData.LoginData);
		Logged = loginRequestData.email;
		if (IsRemember)
		{
			LauncherHelpers.SaveUserData(_controller.UserData);
		}
		Version buildVersion = LauncherHelpers.GetBuildVersion(_controller.UserData.Folder + Path.DirectorySeparatorChar + LauncherHelpers.DefaultConfig.DefaultVersionFileName);
		Version = ((buildVersion != null) ? buildVersion.ToString() : "-");
		_controller.SessionId = sessionId;
		_controller.Timer.Tick += delegate
		{
			try
			{
				using WebClient webClient = new WebClient();
				webClient.Headers.Add(HttpRequestHeader.Cookie, sessionId);
				webClient.Headers.Add(HttpRequestHeader.ContentType, "application/json");
				byte[] array = webClient.UploadData(new Uri(Backend.Instance.keepAliveUrl), "POST", new byte[0]);
				if (array.Length == 0)
				{
					App.Logger.Info("Keepalive error - response length 0");
					return;
				}
				string s2 = SimpleZlib.Decompress(array, (Encoding)null);
				byte[] bytes = Encoding.UTF8.GetBytes(s2);
				using MemoryStream stream = new MemoryStream(bytes);
				DataContractJsonSerializer dataContractJsonSerializer = new DataContractJsonSerializer(typeof(JsonResponse));
				JsonResponse jsonResponse = dataContractJsonSerializer.ReadObject((Stream)stream) as JsonResponse;
				if (jsonResponse.err != 0)
				{
					App.Logger.Info("Keepalive error - ErrorId: " + jsonResponse.err + ", Error: " + jsonResponse.errmsg + ", sessionId = " + sessionId);
				}
			}
			catch (Exception ex)
			{
				App.Logger.Info("Keepalive error: " + ex.Message);
			}
		};
		_controller.Timer.Start();
	}

	private void GetFolderCallback()
	{
		string userPath = LauncherHelpers.GetUserPath();
		if (!string.IsNullOrEmpty(userPath))
		{
			FolderPath = userPath;
			_controller.UserData.Folder = userPath;
		}
	}

	private void AcceptPathCallback()
	{
		if (string.IsNullOrEmpty(_controller.UserData.Folder))
		{
			ReportMessage(Localization.FolderPathCanNotBeEmptyCaption);
			return;
		}
		Directory.CreateDirectory(_controller.UserData.Folder);
		LauncherHelpers.SaveFolder(_controller.UserData.Folder);
		setState(State.Work, _controller.FullCheck);
	}

	private void CancelGettingPathCallback()
	{
		LoginRequestData loginData = Backend.Instance.ExtractLoginData(_controller.UserData.LoginData);
		_controller.UserData.Folder = string.Empty;
		setState(State.Start, delegate
		{
			Login = loginData.email;
		});
	}

	private void LoginCallback(object obj)
	{
		string text = string.Empty;
		using (MD5 md5Hash = MD5.Create())
		{
			text = LauncherHelpers.GetMd5Hash(md5Hash, ((PasswordBox)obj).Password);
		}
		((PasswordBox)obj).Password = string.Empty;
		if (text == "d41d8cd98f00b204e9800998ecf8427e" || string.IsNullOrEmpty(Login))
		{
			ReportMessage(Localization.InvalidLoginOrPasswordCaption);
			return;
		}
		string loginData = Backend.Instance.CreateLoginData(Login, text);
		string loginAppData = Backend.Instance.CreateLoginAppData(Login, text, IsRemember);
		_controller.UserData.LoginData = loginData;
		_controller.UserData.LoginAppData = loginAppData;
		Backend.Instance.Login(loginData, loginFinished);
		((PasswordBox)obj).Password = string.Empty;
	}

	public ViewModel(MainWindow mainWindow)
	{
		MenuVisible = false;
		MenuButtonVisible = false;
		_mainWindow = mainWindow;
		_controller = new LauncherController(this, LauncherHelpers.DefaultConfig);
		_synchronizationContext = SynchronizationContext.Current;
		_mainWindow.ContentRendered += delegate
		{
			setState(State.Start, start);
		};
	}

	private void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	internal void setState(State state, Action command)
	{
		StartState = false;
		LoginState = false;
		WorkState = false;
		ReadyState = false;
		ErrorState = false;
		FolderState = false;
		MenuButtonVisible = false;
		switch (state)
		{
		case State.Start:
			StartState = true;
			command?.Invoke();
			break;
		case State.Folder:
			FolderState = true;
			command?.Invoke();
			ReportMessage(string.Empty);
			break;
		case State.Login:
			ReportMessage(Localization.AuthorizationCaption);
			LoginState = true;
			command?.Invoke();
			ReportMessage(string.Empty);
			break;
		case State.Work:
			WorkState = true;
			ReportMessage(Localization.WorkingCaption);
			command?.Invoke();
			ReportMessage(string.Empty);
			break;
		case State.Error:
			ErrorState = true;
			if (command != null)
			{
				_retryCommand = new Command(command, canExecute: true);
			}
			ReportMessage(string.Empty);
			break;
		case State.Ready:
			ReadyState = true;
			MenuButtonVisible = true;
			command?.Invoke();
			break;
		}
	}

	internal void ErrorMessage(string text)
	{
		ErrorText = text;
	}

	internal void ReportMessage(string message)
	{
		ReportText = message;
	}

	internal void ReportProgress(Tuple<string, int> value)
	{
		DateTime now = DateTime.Now;
		if ((now - _previousTime).Milliseconds > 20)
		{
			_synchronizationContext.Post(delegate(object state)
			{
				Tuple<string, int> tuple = (Tuple<string, int>)state;
				DownloadProgressText = tuple.Item1;
				DownloadProgress = tuple.Item2;
			}, value);
			_previousTime = now;
		}
	}
}
