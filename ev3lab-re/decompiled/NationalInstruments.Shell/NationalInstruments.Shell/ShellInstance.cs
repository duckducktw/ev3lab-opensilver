using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Windows;
using System.Windows.Browser;
using System.Windows.Resources;
using Divelements.SandDock;
using Divelements.SandRibbon;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.Web.NiDotComServices;

namespace NationalInstruments.Shell;

[Export(typeof(IUserInterface))]
public sealed class ShellInstance : IUserInterface
{
	private string _rootDirectory;

	private DocumentEditControl _activeDocumentEditor;

	private List<IDesignerItem> _activeSelection = new List<IDesignerItem>();

	private Dictionary<IProvidePresentationResources, ResourceDictionary> _addedProviders;

	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1823:AvoidUnusedPrivateFields", Justification = "TODO")]
	private static System.Windows.Window _mainWindow;

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	public string RootDirectory => _rootDirectory;

	public Document ActiveDocument
	{
		get
		{
			if (DocumentManager != null)
			{
				DocumentManager documentManager = (DocumentManager)DocumentManager;
				if (documentManager.ActiveAde != null)
				{
					return documentManager.ActiveAde.ActiveDocument;
				}
			}
			return null;
		}
		set
		{
			OnDocumentActivated(this, new ActiveDocumentChangedArgs(value));
		}
	}

	public DocumentEditControl ActiveDocumentEditor
	{
		get
		{
			return _activeDocumentEditor;
		}
		internal set
		{
			if (_activeDocumentEditor != value)
			{
				_activeDocumentEditor = value;
				if (_activeDocumentEditor == null)
				{
					ActiveSelection = null;
				}
				if (ActiveEditorChanged != null)
				{
					ActiveEditorChanged(this, new ActiveEditorChangedArgs(_activeDocumentEditor));
				}
			}
		}
	}

	public DependencyObject ActiveRootVisual
	{
		get
		{
			if (DocumentManager != null)
			{
				return (DependencyObject)(object)((DocumentManager)DocumentManager).ActiveAde;
			}
			return null;
		}
	}

	public IUserInterface UserInterface => this;

	public IEnumerable<IDesignerItem> ActiveSelection
	{
		get
		{
			return _activeSelection;
		}
		internal set
		{
			_activeSelection.Clear();
			if (value != null)
			{
				_activeSelection.AddRange(value);
			}
			OnSelectionChanged(this, new SelectedChangedArgs(_activeSelection));
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Params", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Params", Justification = "TODO")]
	public IDictionary<string, string> InitParams { get; private set; }

	public event EventHandler<SelectedChangedArgs> SelectedChanged;

	public event EventHandler<ActiveDocumentChangedArgs> ActiveDocumentChanged;

	public event EventHandler<ActiveEditorChangedArgs> ActiveEditorChanged;

	public ShellInstance()
	{
		PlatformInit();
	}

	internal void OnSelectionChanged(object sender, SelectedChangedArgs e)
	{
		if (SelectedChanged != null)
		{
			SelectedChanged(sender, e);
		}
	}

	internal void OnDocumentActivated(object sender, ActiveDocumentChangedArgs e)
	{
		if (ActiveDocumentChanged != null)
		{
			ActiveDocumentChanged(sender, e);
		}
	}

	public void AddApplicationResources(IProvidePresentationResources resourceProvider)
	{
		if (_addedProviders == null)
		{
			_addedProviders = new Dictionary<IProvidePresentationResources, ResourceDictionary>();
		}
		if (resourceProvider != null && !_addedProviders.ContainsKey(resourceProvider))
		{
			ResourceDictionary applicationResources = resourceProvider.GetApplicationResources();
			if (applicationResources != null && Application.Current != null)
			{
				Application.Current.Resources.MergedDictionaries.Add(applicationResources);
			}
			_addedProviders.Add(resourceProvider, applicationResources);
		}
	}

	public void RemoveApplicationResources(IProvidePresentationResources resourceProvider)
	{
		if (_addedProviders != null && resourceProvider != null && _addedProviders.ContainsKey(resourceProvider))
		{
			ResourceDictionary val = _addedProviders[resourceProvider];
			_addedProviders.Remove(resourceProvider);
			if (val != null && Application.Current != null)
			{
				Application.Current.Resources.MergedDictionaries.Remove(val);
			}
		}
	}

	public void AddApplicationResources(ResourceDictionary resources)
	{
		if (resources != null && resources != null && Application.Current != null && !Application.Current.Resources.MergedDictionaries.Contains(resources))
		{
			Application.Current.Resources.MergedDictionaries.Add(resources);
		}
	}

	public void RemoveApplicationResources(ResourceDictionary resources)
	{
		if (resources != null && resources != null && Application.Current != null)
		{
			Application.Current.Resources.MergedDictionaries.Remove(resources);
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "OK to fail and go on")]
	public static void CreatePage(string productName)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		FrameworkElement val = null;
		if (Application.Current.IsRunningOutOfBrowser)
		{
			val = (FrameworkElement)(object)new InBrowserPage(productName);
			try
			{
				Point preference = PreferencesHelper.GetPreference<Point>(null, "OOBPosition", new Point(0.0, 0.0));
				if (preference.X != 0.0 && preference.Y != 0.0)
				{
					Application.Current.MainWindow.Left = preference.X;
					Application.Current.MainWindow.Top = preference.Y;
				}
				Size preference2 = PreferencesHelper.GetPreference<Size>(null, "OOBSize", new Size(0.0, 0.0));
				if (preference2.Width != 0.0 && preference2.Height != 0.0)
				{
					Application.Current.MainWindow.Width = preference2.Width;
					Application.Current.MainWindow.Height = preference2.Height;
				}
				if (PreferencesHelper.GetPreference(null, "OOBMaximized", defaultValue: false))
				{
					Application.Current.MainWindow.WindowState = (System.Windows.WindowState)2;
				}
			}
			catch (Exception)
			{
			}
			Application.Current.Exit += ApplicationExit;
		}
		else
		{
			val = (FrameworkElement)(object)new InBrowserPage(productName);
		}
		Application.Current.RootVisual = (UIElement)(object)val;
		if (HtmlPage.IsEnabled)
		{
			try
			{
				HtmlPage.Document.Body.Focus();
				HtmlPage.Plugin.Focus();
			}
			catch (InvalidOperationException)
			{
			}
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "CreatePage", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "RootVisual", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "RootVisual", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM007:DoNotThrowExceptionsDirectly", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "CreatePage", Justification = "TODO")]
	public static void InitializePage(ICompositionHost host, Action onInitialized)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Invalid comparison between Unknown and I4
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Expected Obj, but got Unknown
		if (!(Application.Current.RootVisual is IApplicationPage applicationPage))
		{
			throw new InvalidOperationException("The current RootVisual was not created by CreatePage()");
		}
		if (Application.Current.IsRunningOutOfBrowser && (int)Application.Current.InstallState == 2)
		{
			Application.Current.CheckAndDownloadUpdateCompleted += OnCheckAndDownloadUpdateCompleted;
			Application.Current.CheckAndDownloadUpdateAsync();
		}
		if (Application.Current.IsRunningOutOfBrowser)
		{
			_mainWindow = Application.Current.MainWindow;
		}
		CompositionBatch batch = new CompositionBatch();
		batch.AddPart(Application.Current.RootVisual as InBrowserPage);
		host.CompositionContainer.Compose(batch);
		applicationPage.ShowShell();
		WaitForInitializationComplete(applicationPage, host, onInitialized);
	}

	private static void WaitForInitializationComplete(IApplicationPage page, ICompositionHost host, Action onInitialized)
	{
		IUserInterface exportedValue = host.GetExportedValue<IUserInterface>();
		if (exportedValue.ActiveRootVisual == null || DocumentEditSite.GetEditSite(exportedValue.ActiveRootVisual) == null)
		{
			((DependencyObject)Deployment.Current).Dispatcher.BeginInvoke((Delegate)new Action<IApplicationPage, ICompositionHost, Action>(WaitForInitializationComplete), new object[3] { page, host, onInitialized });
		}
		else
		{
			page.HandleShellInitialized();
			onInitialized?.Invoke();
		}
	}

	private static void OnCheckAndDownloadUpdateCompleted(object sender, CheckAndDownloadUpdateCompletedEventArgs e)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Expected Obj, but got Unknown
		Application.Current.CheckAndDownloadUpdateCompleted -= OnCheckAndDownloadUpdateCompleted;
		if (e.UpdateAvailable && e.Error == null)
		{
			((IApplicationPage)Application.Current.RootVisual).HandleUpdateAvailable();
		}
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "OK to fail and go on")]
	private static void ApplicationExit(object sender, EventArgs e)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Invalid comparison between Unknown and I4
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		if (Application.Current.IsRunningOutOfBrowser)
		{
			try
			{
				bool flag = (int)Application.Current.MainWindow.WindowState == 2;
				PreferencesHelper.SetPreference(null, "OOBMaximized", flag);
				if ((int)Application.Current.MainWindow.WindowState == 0)
				{
					Size val = new Size(Application.Current.MainWindow.Width, Application.Current.MainWindow.Height);
					PreferencesHelper.SetPreference(null, "OOBSize", val);
					Point val2 = new Point(Application.Current.MainWindow.Left, Application.Current.MainWindow.Top);
					PreferencesHelper.SetPreference(null, "OOBPosition", val2);
				}
			}
			catch (Exception)
			{
			}
		}
		_mainWindow = null;
	}

	public static ICompositionHost InitializeNew()
	{
		NationalInstruments.Composition.CompositionHost compositionHost = NationalInstruments.Composition.CompositionHost.InitializeNew(null);
		InitializeNew(compositionHost);
		return compositionHost;
	}

	public static void InitializeNew(ICompositionHost host)
	{
		DockSite.ActivateProduct("2105|National Instruments|IG1eYpTeB6sGeRWeRL0AuzcJMU4=");
		Ribbon.ActivateProduct("2105|National Instruments|Is/xwomWOzgWRSwo0qSv+oQ9du0=");
		CompositionBatch batch = new CompositionBatch();
		ServiceState exportedValue = InitializeServiceState(host);
		batch.AddExportedValue(exportedValue);
		host.CompositionContainer.Compose(batch);
		batch = new CompositionBatch();
		batch.AddExportedValue((IProvideLinks)host.CreateInstance<LinkServiceLinkProvider>());
		host.CompositionContainer.Compose(batch);
		host.CompositionContainer.GetExportedValue<IUserInterface>();
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Params", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Params", Justification = "TODO")]
	public static void InitializeNew(ICompositionHost host, IDictionary<string, string> initParams)
	{
		InitializeNew(host);
		ShellInstance shellInstance = host.CompositionContainer.GetExportedValue<IUserInterface>() as ShellInstance;
		shellInstance.InitParams = initParams;
	}

	private static ServiceState InitializeServiceState(ICompositionHost host)
	{
		Uri endpointUrl = new Uri("https://newton.niwsc.com/webuibuilder/api/uibuilder-eap.xml");
		StreamResourceInfo resourceStream = Application.GetResourceStream(new Uri("ServiceEndpoint.txt", UriKind.Relative)).Result;
		if (resourceStream != null && resourceStream.Stream != null)
		{
			using StreamReader streamReader = new StreamReader(resourceStream.Stream);
			try
			{
				string uriString = streamReader.ReadToEnd().Trim();
				endpointUrl = new Uri(uriString, UriKind.Absolute);
			}
			catch (IOException)
			{
			}
			catch (UriFormatException)
			{
			}
		}
		IProvideCredentials credentialProvider = host.CreateInstance<LoginDialogCredentialProvider>();
		return new ServiceState(endpointUrl, "uibuilder-eap", null, credentialProvider);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void PlatformInit()
	{
	}
}
