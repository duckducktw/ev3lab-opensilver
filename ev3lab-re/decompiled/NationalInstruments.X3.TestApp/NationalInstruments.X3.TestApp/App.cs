using System;
using System.Collections.Generic;
using System.ComponentModel.Composition.Hosting;
using System.ComponentModel.Composition.Primitives;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Markup;
using ImageTools.IO;
using ImageTools.IO.Jpeg;
using ImageTools.IO.Png;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.ShellControls;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Communication.SocketClient;
using NationalInstruments.X3.LauncherClient;
using NationalInstruments.X3.LauncherShared;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design;
using NationalInstruments.X3.X3VI.Design.View;
using NationalInstruments.X3.X3VI.Design.ViewModel.App;

namespace NationalInstruments.X3.TestApp;

public partial class App : Application
{
	private ConfigTokens _configTokens;

	private IClient _client;

	private PreferencesManager _preferencesManager;

	private MultiProjectSupport _multiProjectSupport;

	private X3LanguageProvider _x3LanguageProvider;


	private NationalInstruments.Composition.CompositionHost RootHost { get; set; }

	public static NationalInstruments.X3.Menu.MenuManager BrowserMenuManager { get; private set; }

	public static void ExecuteBrowserMenuCommand(string tag)
	{
		if (string.IsNullOrEmpty(tag) || Application.Current?.RootVisual == null)
		{
			return;
		}
		var disp = ((DependencyObject)Application.Current.RootVisual).Dispatcher;
		disp.BeginInvoke((Action)(() =>
		{
			try
			{
				if (tag == "__DELETE__")
				{
					System.Windows.Input.ApplicationCommands.Delete.Execute(null, Application.Current.RootVisual);
					return;
				}
				if (tag == "__SELECT_ALL__")
				{
					System.Windows.Input.ApplicationCommands.SelectAll.Execute(null, Application.Current.RootVisual);
					return;
				}
				BrowserMenuManager?.ExecuteCommand(tag);
			}
			catch (Exception ex)
			{
				Console.WriteLine("[MENU] Command failed (" + tag + "): " + ex.Message);
			}
		}));
	}

	public App()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Expected Obj, but got Unknown
		((Application)this).Startup += Application_Startup;
		((Application)this).UnhandledException += Application_UnhandledException;
		try
		{
			X3Log.Initialize();
			string andEnsurePathToLauncherCommincationFile = Helpers.GetAndEnsurePathToLauncherCommincationFile("x3silverlightLaunched_40566762-4CB3-4726-AC48-40723862C499");
			CreateEmptyFile(andEnsurePathToLauncherCommincationFile);
			InitializeComponent();
			Encoders.AddEncoder<PngEncoder>();
			Encoders.AddEncoder<JpegEncoder>();
		}
		catch (Exception ex)
		{
			var tb = new TextBlock();
			tb.Text = "CTOR: " + ex.ToString();
			tb.TextWrapping = TextWrapping.Wrap;
			tb.FontSize = 12;
			((Application)this).RootVisual = tb;
		}
	}

	public void CreateEmptyFile(string path)
	{
		if (!File.Exists(path))
		{
			string text = Path.Combine(Path.GetDirectoryName(path), Guid.NewGuid().ToString());
			using (File.Create(text))
			{
			}
			File.Move(text, path);
		}
	}

	private void Application_Startup(object sender, StartupEventArgs e)
	{
		try
		{
			Application_StartupCore(sender, e);
		}
		catch (Exception ex)
		{
			var tb = new TextBlock();
			tb.Text = DumpException(ex);
			tb.TextWrapping = TextWrapping.Wrap;
			tb.FontSize = 12;
			((Application)this).RootVisual = tb;
		}
	}

	private void Application_StartupCore(object sender, StartupEventArgs e)
	{
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Expected Obj, but got Unknown
		//IL_06ee: Unknown result type (might be due to invalid IL or missing references)
		//IL_06f5: Expected Obj, but got Unknown
		//IL_06ff: Unknown result type (might be due to invalid IL or missing references)
		//IL_0706: Expected Obj, but got Unknown
		//IL_0714: Unknown result type (might be due to invalid IL or missing references)
		//IL_071e: Expected Obj, but got Unknown
		//IL_0467: Unknown result type (might be due to invalid IL or missing references)
		//IL_046e: Expected Obj, but got Unknown
		X3Log.DebugLog.WriteLine("In Application_Startup");
		ValidateNoLocalizationResourcesInXap();
		string andEnsurePathToLauncherCommincationFile = Helpers.GetAndEnsurePathToLauncherCommincationFile("x3rootDirectory_40566762-4CB3-4726-AC48-40723862C499");
		string text = "/LEGO/MINDSTORMS EV3";
		if (File.Exists(andEnsurePathToLauncherCommincationFile))
		{
			text = File.ReadAllText(andEnsurePathToLauncherCommincationFile);
		}
		PreferencesHelper.InitializeIsolatedStoragePathWithoutExtension(Helpers.IsolatedStoragePathWithoutExtension);
		PreferencesHelper.SetInstallationSpecificSuffix(text);
		if (!Profiling.IsProfiling)
		{
			try { File.Delete(andEnsurePathToLauncherCommincationFile); } catch { }
		}
		string path = Pseudopaths.AbsolutizePathCore(Pseudopaths.EducationFilePath, text, educationVersion: false);
		bool educationResourceFileExists = File.Exists(path);
		string path2 = Pseudopaths.AbsolutizePathCore(Pseudopaths.DeveloperFilePath, text, educationVersion: false);
		bool developerResourceFileExists = File.Exists(path2);
		bool flag = ConfigTokens.DetermineIfEducationVersion(educationResourceFileExists, developerResourceFileExists);
		X3Log.DebugLog.WriteLine("Starting plugin loading");
		string path3 = Pseudopaths.AbsolutizePathCore(Pseudopaths.PluginsCommonDirectory, text, flag);
		IEnumerable<string> first = (Directory.Exists(path3) ? Directory.EnumerateFiles(path3) : Enumerable.Empty<string>());
		string path4 = Pseudopaths.AbsolutizePathCore(Pseudopaths.PluginsEducationRetailSpecificDirectory, text, flag);
		IEnumerable<string> second = (Directory.Exists(path4) ? Directory.EnumerateFiles(path4) : Enumerable.Empty<string>());
		string path5 = Pseudopaths.AbsolutizePathCore(Pseudopaths.ToolsCommonDirectory, text, flag);
		IEnumerable<string> second2 = (Directory.Exists(path5) ? Directory.EnumerateFiles(path5) : Enumerable.Empty<string>());
		IEnumerable<string> enumerable = first.Concat(second).Concat(second2);
		List<AssemblyCatalog> list = new List<AssemblyCatalog>();
		if (!OperatingSystem.IsBrowser())
		{
			foreach (string item2 in enumerable)
			{
				if (Path.GetExtension(item2).Equals(".dll", StringComparison.OrdinalIgnoreCase))
				{
					AssemblyPart val = new AssemblyPart();
					list.Add(new AssemblyCatalog(val.Load((Stream)File.OpenRead(item2))));
				}
			}
		}
		AggregateCatalog aggregateCatalog = new AggregateCatalog();
		if (OperatingSystem.IsBrowser())
		{
			string[] allAssemblies = new string[]
			{
			"DH.Scrypt",
			"Divelements.SandDock",
			"Divelements.SandRibbon",
			"ICSharpCode.SharpZipLib.Silverlight",
			"ImageTools",
			"ImageTools.Filtering",
			"ImageTools.IO.Jpeg",
			"ImageTools.IO.Png",
			"ImageTools.Utils",
			"MathNet.Numerics",
			"Microsoft.Silverlight.Testing",
			"Microsoft.VisualStudio.QualityTools.UnitTesting.Silverlight",
			"NationalInstruments.Common",
			"NationalInstruments.Composition",
			"NationalInstruments.ContextHelp",
			"NationalInstruments.ContextHelp.Associations",
			"NationalInstruments.Controls",
			"NationalInstruments.Controls.Booleans",
			"NationalInstruments.Controls.Graphs",
			"NationalInstruments.Controls.Industry",
			"NationalInstruments.Controls.LabVIEW",
			"NationalInstruments.Controls.LabVIEW.Design",
			"NationalInstruments.Controls.Numerics",
			"NationalInstruments.Core",
			"NationalInstruments.Core.TestUtilities",
			"NationalInstruments.ExternalFileSupport",
			"NationalInstruments.GuidedHelpFramework.Design",
			"NationalInstruments.GuidedHelpFramework.Interfaces",
			"NationalInstruments.GuidedHelpFramework.Model",
			"NationalInstruments.LabVIEW.ArrayUtilities",
			"NationalInstruments.LabVIEW.Compiler",
			"NationalInstruments.LabVIEW.Compiler.Interfaces",
			"NationalInstruments.LabVIEW.CoreRuntime",
			"NationalInstruments.LabVIEW.Design",
			"NationalInstruments.LabVIEW.DFIR",
			"NationalInstruments.LabVIEW.DFIRTransforms",
			"NationalInstruments.LabVIEW.DFIRVIModelTranslation",
			"NationalInstruments.LabVIEW.ExecutionFramework",
			"NationalInstruments.LabVIEW.ExecutionFramework.Interfaces",
			"NationalInstruments.LabVIEW.FrontPanelRuntime",
			"NationalInstruments.LabVIEW.ILBackEndCompiler",
			"NationalInstruments.LabVIEW.Math",
			"NationalInstruments.LabVIEW.SemanticAnalysis",
			"NationalInstruments.LabVIEW.SkinProviders",
			"NationalInstruments.LabVIEW.StringUtilities",
			"NationalInstruments.LabVIEW.VI.Design",
			"NationalInstruments.LabVIEW.VI.SourceModel",
			"NationalInstruments.LabVIEW.VI.VirtualMachine.Compiler",
			"NationalInstruments.LabVIEW.VI.VirtualMachine.CompilerVisualizations",
			"NationalInstruments.LabVIEW.VI.VirtualMachine.Emit",
			"NationalInstruments.LabVIEW.VI.VirtualMachine.Target",
			"NationalInstruments.LabVIEW.VI.WireRouting",
			"NationalInstruments.PlatformFramework.Diagnostics",
			"NationalInstruments.ProjectExplorer",
			"NationalInstruments.PropertyEditing.Design",
			"NationalInstruments.Shell",
			"NationalInstruments.ShellControls",
			"NationalInstruments.SourceModel",
			"NationalInstruments.SourceModel.PropertyEditing",
			"NationalInstruments.SourceModel.WireRouting",
			"NationalInstruments.VirtualMachine.CompilerAutomated.Tests",
			"NationalInstruments.VirtualMachine.Runtime.Core",
			"NationalInstruments.VirtualMachine.TextCompiler",
			"NationalInstruments.VI.VirtualMachine.Runtime",
			"NationalInstruments.Web.NiDotComServices",
			"NationalInstruments.Web.Projects",
			"NationalInstruments.Web.StorageServices",
			"NationalInstruments.X3.ActivityEditor.Design",
			"NationalInstruments.X3.App",
			"NationalInstruments.X3.Base",
			"NationalInstruments.X3.BrickServerClient",
			"NationalInstruments.X3.BrickServerShared",
			"NationalInstruments.X3.ClientInterfaces",
			"NationalInstruments.X3.Communication.SocketClient",
			"NationalInstruments.X3.DataLogExperiment.DataServices",
			"NationalInstruments.X3.DataLogExperiment.ViewModels",
			"NationalInstruments.X3.DataLogExperiment.Views",
			"NationalInstruments.X3.LauncherClient",
			"NationalInstruments.X3.LauncherShared",
			"NationalInstruments.X3.Localization",
			"NationalInstruments.X3.Menu",
			"NationalInstruments.X3.Model",
			"NationalInstruments.X3.PluginInterfaces",
			"NationalInstruments.X3.Plugins.Common",
			"NationalInstruments.X3.Plugins.ImageEditor",
			"NationalInstruments.X3.Plugins.SoundEditor",
			"NationalInstruments.X3.ServerInterfaces",
			"NationalInstruments.X3.Shared",
			"NationalInstruments.X3.TestApp",
			"NationalInstruments.X3.X3VI.Design",
			"Newtonsoft.Json",
			"niauthclient",
			"WriteableBitmapEx",
			};
			foreach (string name in allAssemblies)
			{
				try
				{
					System.Reflection.Assembly.Load(new System.Reflection.AssemblyName(name));
				}
				catch (Exception)
				{
				}
			}
		}
		ComposablePartCatalog item = NationalInstruments.Composition.CompositionHost.CreateCatalog();
		aggregateCatalog.Catalogs.Add(item);
		foreach (System.Reflection.Assembly asm in AppDomain.CurrentDomain.GetAssemblies())
		{
			try
			{
				aggregateCatalog.Catalogs.Add(new AssemblyCatalog(asm));
			}
			catch (Exception)
			{
			}
		}
		aggregateCatalog.Catalogs.AddRange(list);
		X3Log.DebugLog.WriteLine("Starting InitializeNewRespectingForRootCatalog");
		RootHost = NationalInstruments.Composition.CompositionHost.InitializeNewRespectingForRootCatalog(aggregateCatalog);
		X3Log.DebugLog.WriteLine("Starting GetExportedValue<RootCompositionHostWrapper>()");
		RootHost.CompositionContainer.GetExportedValue<RootCompositionHostWrapper>().Initialize(RootHost);
		X3Log.DebugLog.WriteLine("Starting GetExportedValue<IClient, ConfigTokens, PreferencesManager, MultiProjectSupport>()");
		_client = RootHost.CompositionContainer.GetExportedValue<IClient>();
		_configTokens = RootHost.CompositionContainer.GetExportedValue<ConfigTokens>();
		if (!OperatingSystem.IsBrowser())
		{
			SimpleSocketClient exportedValue = RootHost.CompositionContainer.GetExportedValue<SimpleSocketClient>();
			exportedValue.Initialize(int.Parse(_configTokens.SocketServerPort), _configTokens.SocketServerSharedSecret, ((Client)_client).ReceiveServerMessage);
			exportedValue.Start();
		}
		_preferencesManager = RootHost.CompositionContainer.GetExportedValue<PreferencesManager>();
		_multiProjectSupport = RootHost.CompositionContainer.GetExportedValue<MultiProjectSupport>();
		X3Log.DebugLog.WriteLine("Starting GetExportedValue<VersionProvider>()");
		VersionProvider exportedValue2 = RootHost.CompositionContainer.GetExportedValue<VersionProvider>();
		X3Log.DebugLog.WriteLine("MINDSTORMS EV3 version: " + exportedValue2.Version.ToString());
		string path6 = Pseudopaths.AbsolutizePathCore(Pseudopaths.WaitForDebuggerFilePath, text, educationVersion: false);
		if (File.Exists(path6))
		{
			bool flag2 = true;
			while (flag2)
			{
				int num = 0;
				num++;
			}
		}
		X3Localizer.EducationVersion = _configTokens.EducationVersion;
		X3Log.DebugLog.WriteLine("MINDSTORMS EV3 running as: " + (flag ? "Education" : "Retail"));
		X3Log.DebugLog.WriteLine("Starting setup phase 1");
		GetLanguageInfo(out var languageToUseAtStartup, out var noLanguageAvailable, out var actionWhenReadyToShowDialogs);
		X3Log.DebugLog.WriteLine("MINDSTORMS EV3 language: " + languageToUseAtStartup);
		X3Log.DebugLog.WriteLine("Starting setup phase 2");
		_x3LanguageProvider = RootHost.CompositionContainer.GetExportedValue<X3LanguageProvider>();
		if (!noLanguageAvailable)
		{
			string path7 = ComputeLanguageDllDirectory(_client, languageToUseAtStartup);
			CultureInfo cultureInfo = new CultureInfo(languageToUseAtStartup);
			Thread.CurrentThread.CurrentCulture = cultureInfo;
			Thread.CurrentThread.CurrentUICulture = cultureInfo;
			X3Localizer.Culture = cultureInfo;
			if (languageToUseAtStartup != cultureInfo.Name)
			{
				throw new InvalidOperationException("ourCulture.Name (" + cultureInfo.Name + ") differs from languageToUseAtStartup (" + languageToUseAtStartup + ")");
			}
			_x3LanguageProvider.LanguageString = cultureInfo.Name;
			if (Directory.Exists(path7))
			{
				IEnumerable<string> enumerable2 = Directory.EnumerateFiles(path7);
				foreach (string item3 in enumerable2)
				{
					if (Path.GetExtension(item3).Equals(".dll", StringComparison.OrdinalIgnoreCase))
					{
						AssemblyPart val2 = new AssemblyPart();
						val2.Load((Stream)File.OpenRead(item3));
					}
				}
			}
		}
		else
		{
			_x3LanguageProvider.LanguageString = Thread.CurrentThread.CurrentCulture.Name;
			X3Localizer.Culture = null;
		}
		DoFontStuff();
		Application.Current.Host.Settings.EnableAutoZoom = true;
		X3Log.DebugLog.WriteLine("Starting setup phase 3");
		RootHost.CompositionContainer.GetExportedValue<X3ThemeLoader>().LoadTheme(_configTokens.Wingdings);
		X3Log.DebugLog.WriteLine("Starting setup phase 4");
		DeliverInitialSilverlightSuppliedInfoRequest deliverInitialSilverlightSuppliedInfoRequest = new DeliverInitialSilverlightSuppliedInfoRequest();
		if (Helpers.IsMac)
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			dictionary["{BA0CEDD8-8BE6-4992-8B32-149BE6CB82BC}"] = MenuStrings.HelpAbout;
			dictionary["{CA8A1AE1-0A18-4825-B355-293A87D804BA}"] = MenuStrings.HelpSoftwareUpdate;
			dictionary["{4C9645AD-C745-48BF-B6A2-55D1423C9AA0}"] = MessagesWarningsErrors.MenuStrings_ApplicationHideSelf;
			dictionary["{07387D86-4AB2-4CDC-9F12-4B8464E98C77}"] = MessagesWarningsErrors.MenuStrings_ApplicationHideOthers;
			dictionary["{D0C1A103-BAD4-494E-B645-BFA97307BE53}"] = MessagesWarningsErrors.MenuStrings_ApplicationShowAll;
			dictionary["{7782CFE5-BAAE-41CC-B139-B8A8F777C541}"] = MenuStrings.FileExit;
			deliverInitialSilverlightSuppliedInfoRequest.MacApplicationMenuTagsToTitles = new List<XmlSerializableKeyValuePair>();
			foreach (KeyValuePair<string, string> item4 in dictionary)
			{
				deliverInitialSilverlightSuppliedInfoRequest.MacApplicationMenuTagsToTitles.Add(new XmlSerializableKeyValuePair
				{
					Key = item4.Key,
					Value = item4.Value
				});
			}
		}
		X3MenuDefinition exportedValue3 = RootHost.CompositionContainer.GetExportedValue<X3MenuDefinition>();
		BrowserMenuManager = RootHost.CompositionContainer.GetExportedValue<NationalInstruments.X3.Menu.MenuManager>();
		deliverInitialSilverlightSuppliedInfoRequest.Menus = exportedValue3.TopLevelMenus;
		string windowTitle;
		if (_configTokens.EducationVersion)
		{
			windowTitle = ((!_configTokens.TeacherVersion) ? GeneralEditor.WindowTitleEducationStudent : GeneralEditor.WindowTitleEducationTeacher);
		}
		else
		{
			windowTitle = GeneralEditor.WindowTitleRetail;
		}
		deliverInitialSilverlightSuppliedInfoRequest.WindowTitle = windowTitle;
		deliverInitialSilverlightSuppliedInfoRequest.LocalizedEditorHasCrashedString = MessagesWarningsErrors.AppCrashedShutdownMessage;
		deliverInitialSilverlightSuppliedInfoRequest.ApplicationLanguageString = X3Localizer.Culture.Name;
		RootHost.CompositionContainer.GetExportedValue<IClient>().IssueRequest(deliverInitialSilverlightSuppliedInfoRequest, null);
		X3Log.DebugLog.WriteLine("Starting setup phase 5");
		RootHost.CompositionContainer.GetExportedValue<IClient>().OnServerShutdown += App_OnServerShutdown;
		RootHost.CompositionContainer.GetExportedValue<IClient>().OnGetMainMenu += App_OnGetMainMenu;
		if (_configTokens.DisableToolTips)
		{
			Style val3 = new Style(typeof(ToolTip));
			ControlTemplate val4 = (ControlTemplate)XamlReader.Load("\r\n<ControlTemplate TargetType=\"ToolTip\" xmlns=\"http://schemas.microsoft.com/winfx/2006/xaml/presentation\">\r\n    <ContentPresenter Visibility=\"Collapsed\"/>\r\n</ControlTemplate>");
			((PresentationFrameworkCollection<SetterBase>)(object)val3.Setters).Add((SetterBase)new Setter(Control.TemplateProperty, (object)val4));
			((Application)this).Resources.Add((object)typeof(ToolTip), (object)val3);
		}
		X3Log.DebugLog.WriteLine("Starting setup phase 6");
		LoadNeededImports();
		X3Log.DebugLog.WriteLine("Starting setup phase 7");
		Page page = new Page();
		((FrameworkElement)page).Language = XmlLanguage.GetLanguage(X3Localizer.Culture.Name);
		RootEditSite rootEditSite = new RootEditSite(RootHost);
		((DependencyObject)page).SetValue(RootEditSite.EditSiteProperty, (object)rootEditSite);
		RootViewModel exportedValue4 = RootHost.CompositionContainer.GetExportedValue<RootViewModel>();
		exportedValue4.SetActionWhenEditorReadyToShowDialogs(actionWhenReadyToShowDialogs);
		exportedValue4.EditorShuttingDown = noLanguageAvailable;
		((FrameworkElement)page).DataContext = exportedValue4;
		X3Log.DebugLog.WriteLine("Starting setup phase 8");
		((Application)this).RootVisual = (UIElement)(object)page;
		X3Log.DebugLog.WriteLine("Starting setup phase 9");
		RootMenuRibbonProvider exportedValue5 = RootHost.CompositionContainer.GetExportedValue<RootMenuRibbonProvider>();
		CommandHelpers.ConnectToUIElement(((Application)this).RootVisual, exportedValue5.CommandBindings, exportedValue5.InputBindings);
		X3Log.DebugLog.WriteLine("Startup done");
	}

	private void DoFontStuff()
	{
		//IL_01e2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e9: Expected Obj, but got Unknown
		string implicitFallbackString = null;
		LauncherRequest launcherRequest = null;
		Func<FontPushedIntoDllResponse, bool> func = null;
		if (_configTokens.ExplicitFontPathOnDiskAndFamilyName != null)
		{
			X3Log.DebugLog.WriteLine("Explicit font file via ExplicitFontPathOnDiskAndFamilyName = \"" + _configTokens.ExplicitFontPathOnDiskAndFamilyName + "\"");
			SpecifyFontFileAndPushIntoDllRequest specifyFontFileAndPushIntoDllRequest = new SpecifyFontFileAndPushIntoDllRequest();
			specifyFontFileAndPushIntoDllRequest.FontFilePathAndFamilyName = _configTokens.ExplicitFontPathOnDiskAndFamilyName;
			launcherRequest = specifyFontFileAndPushIntoDllRequest;
		}
		else if (_configTokens.ExplicitPostscriptFontNameAndFamilyName != null)
		{
			X3Log.DebugLog.WriteLine("ExplicitPostscriptFontNameAndFamilyName= \"" + _configTokens.ExplicitPostscriptFontNameAndFamilyName + "\"");
			string explicitPostscriptFontNameAndFamilyName = _configTokens.ExplicitPostscriptFontNameAndFamilyName;
			int num = explicitPostscriptFontNameAndFamilyName.LastIndexOf('#');
			if (num > 0 && num < explicitPostscriptFontNameAndFamilyName.Length - 1)
			{
				string postscriptName = explicitPostscriptFontNameAndFamilyName.Substring(0, num);
				string familyName = explicitPostscriptFontNameAndFamilyName.Substring(num + 1);
				FindFontAndPushIntoDllRequest findFontAndPushIntoDllRequest = new FindFontAndPushIntoDllRequest();
				findFontAndPushIntoDllRequest.PostscriptName = postscriptName;
				findFontAndPushIntoDllRequest.FamilyName = familyName;
				launcherRequest = findFontAndPushIntoDllRequest;
			}
		}
		else if (Helpers.IsMac && _x3LanguageProvider.LanguageString == "zh-Hans")
		{
			X3Log.DebugLog.WriteLine("Trying to find appropriate zh-Hans font on Mac");
			FindFontAndPushIntoDllRequest findFontAndPushIntoDllRequest2 = new FindFontAndPushIntoDllRequest();
			findFontAndPushIntoDllRequest2.PostscriptName = "STXihei";
			findFontAndPushIntoDllRequest2.FamilyName = "STHeiti";
			launcherRequest = findFontAndPushIntoDllRequest2;
		}
		if (launcherRequest != null)
		{
			AutoResetEvent autoResetEvent = new AutoResetEvent(initialState: false);
			FontPushedIntoDllResponse responseInUIThread = null;
			_client.IssueRequest(launcherRequest, (object sender, RequestCompletedEventArgs e) =>
			{
				if (!e.Cancelled && e.Error == null)
				{
					responseInUIThread = (FontPushedIntoDllResponse)e.Response;
				}
				autoResetEvent.Set();
			}, null, responseCanBeOnAnyThread: true);
			autoResetEvent.WaitOne();
			if (responseInUIThread != null && !string.IsNullOrEmpty(responseInUIThread.DllPath))
			{
				X3Log.DebugLog.WriteLine("Font embedded into dll at \"" + responseInUIThread.DllPath + "\"");
				if (func == null || func(responseInUIThread))
				{
					AssemblyPart val = new AssemblyPart();
					using (FileStream fileStream = File.OpenRead(responseInUIThread.DllPath))
					{
						val.Load((Stream)fileStream);
					}
					implicitFallbackString = responseInUIThread.FallbackString;
				}
				File.Delete(responseInUIThread.DllPath);
			}
			else
			{
				X3Log.DebugLog.WriteLine("Font discovery/embedding unsuccessful. See desktop log.");
			}
		}
		_x3LanguageProvider.Initialize(implicitFallbackString);
	}

	private void GetLanguageInfo(out string languageToUseAtStartup, out bool noLanguageAvailable, out Action actionWhenReadyToShowDialogs)
	{
		AvailableLanguagesProvider availableLanguagesProvider = RootHost.CompositionContainer.GetExportedValue<AvailableLanguagesProvider>();
		languageToUseAtStartup = _preferencesManager.LanguageToUseAtStartup;
		if (string.IsNullOrEmpty(languageToUseAtStartup))
		{
			if (availableLanguagesProvider.InstalledAvailableLanguages.Contains(_configTokens.DefaultLanguageString) || !availableLanguagesProvider.InstalledLanguages.Any())
			{
				languageToUseAtStartup = _configTokens.DefaultLanguageString;
			}
			else
			{
				languageToUseAtStartup = availableLanguagesProvider.InstalledLanguages.First();
			}
			_preferencesManager.LanguageToUseAtStartup = languageToUseAtStartup;
		}
		noLanguageAvailable = false;
		actionWhenReadyToShowDialogs = () =>
		{
		};
		if (availableLanguagesProvider.InstalledAvailableLanguages.Contains(languageToUseAtStartup))
		{
			return;
		}
		string badLanguage = languageToUseAtStartup;
		string languageToUseAtStartupLocal = languageToUseAtStartup;
		bool noLanguageAvailableLocal = false;
		if (availableLanguagesProvider.InstalledAvailableLanguages.Any())
		{
			if (availableLanguagesProvider.InstalledAvailableLanguages.Contains(_configTokens.DefaultLanguageString))
			{
				languageToUseAtStartup = _configTokens.DefaultLanguageString;
			}
			else
			{
				languageToUseAtStartup = availableLanguagesProvider.InstalledAvailableLanguages.First();
			}
			languageToUseAtStartupLocal = languageToUseAtStartup;
			_preferencesManager.LanguageToUseAtStartup = languageToUseAtStartup;
		}
		else
		{
			noLanguageAvailable = true;
			noLanguageAvailableLocal = true;
		}
		actionWhenReadyToShowDialogs = () =>
		{
			bool flag = !AvailableLanguagesProvider.IsCultureAvailableFromOperatingSystem(badLanguage);
			string text = null;
			text = (noLanguageAvailableLocal ? ((!availableLanguagesProvider.InstalledLanguages.Any()) ? string.Format(MessagesWarningsErrors.NoLanguagesInstalled, new object[0]) : ((!flag) ? string.Format(MessagesWarningsErrors.LanguageNotInstalledFallbackNotFound, new CultureInfo(badLanguage).DisplayName) : string.Format(MessagesWarningsErrors.CultureNotSupportedByOperatingSystemFallbackNotFound, badLanguage))) : ((!flag) ? string.Format(MessagesWarningsErrors.LanguageNotInstalledFallbackFound, new CultureInfo(badLanguage).DisplayName, new CultureInfo(languageToUseAtStartupLocal).DisplayName) : string.Format(MessagesWarningsErrors.CultureNotSupportedByOperatingSystemFallbackFound, badLanguage, new CultureInfo(languageToUseAtStartupLocal).DisplayName)));
			MessageDialog.ShowWarning(text, GeneralEditor.OkButton, () =>
			{
				if (noLanguageAvailableLocal)
				{
					_multiProjectSupport.DoShutdown();
				}
			});
		};
	}

	private void LoadNeededImports()
	{
		RootHost.CompositionContainer.GetExportedValue<BlockCollectionModelCore>();
	}

	private static void ValidateNoLocalizationResourcesInXap()
	{
	}

	private string ComputeLanguageDllDirectory(IClient client, string languageToUseAtStartup)
	{
		string path = Path.Combine(Pseudopaths.LanguagesDirectory, languageToUseAtStartup);
		return client.AbsolutizePath(path);
	}

	private void App_OnServerShutdown(object sender, ServerShutdownArgs e)
	{
		RootMenuRibbonProvider.ExitCommand.Execute(null, null);
	}

	private void App_OnGetMainMenu(object sender, GetMainMenuArgs e)
	{
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "We want to catch all exceptions here.")]
	private void Application_UnhandledException(object sender, ApplicationUnhandledExceptionEventArgs e)
	{
		if (Debugger.IsAttached)
		{
			Debugger.Break();
		}
		e.Handled = true;
		try
		{
			if (!Directory.Exists(CrashPaths.LogDirectory))
			{
				Directory.CreateDirectory(CrashPaths.LogDirectory);
			}
			string text = "Unhandled exception occurred at " + CrashPaths.CurrentTimeString + Environment.NewLine + X3Log.GetStringForException(e.ExceptionObject) + Environment.NewLine;
			File.AppendAllText(CrashPaths.LastCrashLogPathSilverlight, text);
			X3Log.DebugLog.WriteLine(text);
			X3Log.DebugLog.WriteLine("App exiting (crash)");
			try
			{
				var tb2 = new TextBlock();
				tb2.Text = "UNHANDLED: " + DumpException(e.ExceptionObject as Exception ?? new Exception(e.ExceptionObject == null ? "null exception object" : e.ExceptionObject.ToString()));
				tb2.TextWrapping = TextWrapping.Wrap;
				tb2.FontSize = 12;
				((Application)this).RootVisual = tb2;
			}
			catch { }
		}
		finally
		{
			RootHost.CompositionContainer.GetExportedValue<IClient>().IssueRequest(new AppShutdownRequest
			{
				KillApp = true
			}, null);
		}
	}



	internal static string DumpException(Exception ex, int depth = 0)
	{
		System.Text.StringBuilder sb = new System.Text.StringBuilder();
		sb.AppendLine(ex.GetType().FullName + ": " + ex.Message);
		sb.AppendLine(ex.StackTrace ?? "(no stack)");
		if (depth > 5) return sb.ToString();
		System.Reflection.PropertyInfo prop = ex.GetType().GetProperty("Errors");
		if ((object)prop != null)
		{
			try
			{
				System.Collections.IEnumerable errs = prop.GetValue(ex) as System.Collections.IEnumerable;
				if (errs != null)
				{
					foreach (object err in errs)
					{
						System.Reflection.PropertyInfo ep = err.GetType().GetProperty("Exception");
						object inner = (ep != null) ? ep.GetValue(err) : err;
						Exception ie = inner as Exception;
						sb.AppendLine("--ERR: " + ((ie != null) ? DumpException(ie, depth + 1) : ((inner != null) ? inner.ToString() : err.ToString())));
					}
				}
			}
			catch (Exception)
			{
			}
		}
		if (ex.InnerException != null)
		{
			sb.AppendLine("INNER: " + DumpException(ex.InnerException, depth + 1));
		}
		return sb.ToString();
	}
}
