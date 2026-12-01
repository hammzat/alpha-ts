using System;
using System.CodeDom.Compiler;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using NLog;
using NLog.Config;
using NLog.Layouts;
using NLog.Targets;

namespace EFT_Launcher;

public class App : Application
{
	private bool _contentLoaded;

	public static Logger Logger
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected O, but got Unknown
			//IL_0007: Unknown result type (might be due to invalid IL or missing references)
			//IL_000d: Expected O, but got Unknown
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0076: Expected O, but got Unknown
			LoggingConfiguration val = new LoggingConfiguration();
			FileTarget val2 = new FileTarget();
			val2.FileName = Layout.op_Implicit(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "log.txt"));
			((TargetWithLayout)val2).Layout = Layout.op_Implicit("[${date:format=dd\\.MM\\.yyyy HH\\:mm\\:ss}] ${level} [${callsite}] ${message}");
			val2.CreateDirs = true;
			val2.KeepFileOpen = true;
			val.AddTarget("file", (Target)(object)val2);
			val.LoggingRules.Add(new LoggingRule("*", LogLevel.Info, (Target)(object)val2));
			LogManager.Configuration = val;
			return LogManager.GetCurrentClassLogger();
		}
	}

	public App()
	{
		AppDomain.CurrentDomain.AssemblyResolve += ResolveAssembly;
	}

	private static Assembly ResolveAssembly(object sender, ResolveEventArgs args)
	{
		Assembly executingAssembly = Assembly.GetExecutingAssembly();
		string name = args.Name.Substring(0, args.Name.IndexOf(',')) + ".dll";
		string name2 = executingAssembly.GetManifestResourceNames().First((string s) => s.EndsWith(name));
		using Stream stream = executingAssembly.GetManifestResourceStream(name2);
		byte[] array = new byte[stream.Length];
		stream.Read(array, 0, array.Length);
		return Assembly.Load(array);
	}

	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public void InitializeComponent()
	{
		if (!_contentLoaded)
		{
			_contentLoaded = true;
			base.StartupUri = new Uri("MainWindow.xaml", UriKind.Relative);
			Uri resourceLocator = new Uri("/EFT_Launcher;component/app.xaml", UriKind.Relative);
			Application.LoadComponent(this, resourceLocator);
		}
	}

	[STAThread]
	[DebuggerNonUserCode]
	[GeneratedCode("PresentationBuildTasks", "4.0.0.0")]
	public static void Main()
	{
		App app = new App();
		app.InitializeComponent();
		app.Run();
	}
}
