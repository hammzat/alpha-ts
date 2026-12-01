using System;
using System.CodeDom.Compiler;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Navigation;

namespace EFT_Launcher;

public class MainWindow : Window, IComponentConnector
{
	internal Grid baseGrid;

	internal Grid commonGrid;

	internal new Image Background;

	internal Button exitButton;

	internal Button minimizeButton;

	internal Button playButton;

	internal Label reportLabel;

	internal Label versionLabel;

	internal Label loggedLabel;

	internal Grid folderGrid;

	internal Grid pathTextBox;

	internal TextBox folderPath;

	internal Button getFolderButton;

	internal Button acceptButton;

	internal Button cancelButton;

	internal Grid menuGrid;

	internal Button optionsButton;

	internal Grid menu;

	internal Button integrityButton;

	internal Button checkUpdatesButton;

	internal Button DeleteGameButton;

	internal Button logOutButton;

	internal Grid loginGrid;

	internal TextBox login;

	internal PasswordBox password;

	internal Button loginButton;

	internal Label label;

	internal Grid workGrid;

	internal Image image;

	internal Label downloadProgressLabel;

	internal Grid errorGrid;

	internal Label errorLabel;

	internal Button retryButton;

	private bool _contentLoaded;

	[STAThread]
	public static void Main(string[] args)
	{
		string name = Marshal.GetTypeLibGuidForAssembly(Assembly.GetExecutingAssembly()).ToString();
		Mutex mutex = new Mutex(initiallyOwned: true, name, out var createdNew);
		if (createdNew || (args.Any() && args[0] == "r"))
		{
			mutex.WaitOne();
			App app = new App();
			app.InitializeComponent();
			InitLocalization();
			app.Run();
			mutex.ReleaseMutex();
		}
		else
		{
			MessageBox.Show(Localization.ApplicationAlreadyRunningCaption, Localization.ErrorCaption);
			Thread.Sleep(3000);
		}
	}

	public MainWindow()
	{
		InitializeComponent();
		base.DataContext = new ViewModel(this);
	}

	private static void InitLocalization()
	{
		string name = Thread.CurrentThread.CurrentUICulture.Name;
		ResourceDictionary resourceDictionary = new ResourceDictionary();
		string text = name;
		if (text == "ru-RU")
		{
			resourceDictionary.Source = new Uri($"Resources/lang.{name}.xaml", UriKind.Relative);
		}
		else
		{
			resourceDictionary.Source = new Uri("Resources/lang.xaml", UriKind.Relative);
		}
		ResourceDictionary resourceDictionary2 = Application.Current.Resources.MergedDictionaries.Where((ResourceDictionary d) => d.Source != null && d.Source.OriginalString.StartsWith("/Resources/lang.")).FirstOrDefault();
		if (resourceDictionary2 != null)
		{
			int index = Application.Current.Resources.MergedDictionaries.IndexOf(resourceDictionary2);
			Application.Current.Resources.MergedDictionaries.Remove(resourceDictionary2);
			Application.Current.Resources.MergedDictionaries.Insert(index, resourceDictionary);
		}
		else
		{
			Application.Current.Resources.MergedDictionaries.Add(resourceDictionary);
		}
	}

	private void Window_MouseDown(object sender, MouseButtonEventArgs e)
	{
		if (e.ChangedButton == MouseButton.Left)
		{
			DragMove();
		}
	}

	private void Hyperlink_RequestNavigate(object sender, RequestNavigateEventArgs e)
	{
		Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri));
		e.Handled = true;
	}

	private void loginButton_PreviewTextInput(object sender, TextCompositionEventArgs e)
	{
		e.Handled = !new Regex("[a-zA-Z0-9@._-]").IsMatch(e.Text);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			Uri resourceLocator = new Uri("/EFT_Launcher;component/mainwindow.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	[EditorBrowsable(EditorBrowsableState.Never)]
	void IComponentConnector.Connect(int connectionId, object target)
	{
		switch (connectionId)
		{
		case 1:
			((MainWindow)target).MouseDown += Window_MouseDown;
			break;
		case 2:
			baseGrid = (Grid)target;
			break;
		case 3:
			commonGrid = (Grid)target;
			break;
		case 4:
			Background = (Image)target;
			break;
		case 5:
			exitButton = (Button)target;
			break;
		case 6:
			minimizeButton = (Button)target;
			break;
		case 7:
			playButton = (Button)target;
			break;
		case 8:
			reportLabel = (Label)target;
			break;
		case 9:
			versionLabel = (Label)target;
			break;
		case 10:
			((Hyperlink)target).RequestNavigate += Hyperlink_RequestNavigate;
			break;
		case 11:
			((Hyperlink)target).RequestNavigate += Hyperlink_RequestNavigate;
			break;
		case 12:
			loggedLabel = (Label)target;
			break;
		case 13:
			folderGrid = (Grid)target;
			break;
		case 14:
			pathTextBox = (Grid)target;
			break;
		case 15:
			folderPath = (TextBox)target;
			break;
		case 16:
			getFolderButton = (Button)target;
			break;
		case 17:
			acceptButton = (Button)target;
			break;
		case 18:
			cancelButton = (Button)target;
			break;
		case 19:
			menuGrid = (Grid)target;
			break;
		case 20:
			optionsButton = (Button)target;
			break;
		case 21:
			menu = (Grid)target;
			break;
		case 22:
			integrityButton = (Button)target;
			break;
		case 23:
			checkUpdatesButton = (Button)target;
			break;
		case 24:
			DeleteGameButton = (Button)target;
			break;
		case 25:
			logOutButton = (Button)target;
			break;
		case 26:
			loginGrid = (Grid)target;
			break;
		case 27:
			login = (TextBox)target;
			login.PreviewTextInput += loginButton_PreviewTextInput;
			break;
		case 28:
			password = (PasswordBox)target;
			break;
		case 29:
			loginButton = (Button)target;
			break;
		case 30:
			label = (Label)target;
			break;
		case 31:
			workGrid = (Grid)target;
			break;
		case 32:
			image = (Image)target;
			break;
		case 33:
			downloadProgressLabel = (Label)target;
			break;
		case 34:
			errorGrid = (Grid)target;
			break;
		case 35:
			errorLabel = (Label)target;
			break;
		case 36:
			retryButton = (Button)target;
			break;
		default:
			_contentLoaded = true;
			break;
		}
	}
}
