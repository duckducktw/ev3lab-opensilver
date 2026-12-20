using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Windows;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Communication.SocketClient;
using NationalInstruments.X3.LauncherShared;
using NationalInstruments.X3.Menu;
using NationalInstruments.X3.ServerInterfaces;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.X3.LauncherClient;

[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRT001:AllTypesAreInNationalInstrumentsNamespace", Justification = "TODO")]
[PartMetadata("ForRootCatalog", null)]
[SuppressMessage("Microsoft.Design", "CA1063:ImplementIDisposableCorrectly", Justification = "False positive. SocketClientBase implements IDisposable that IClient requires.")]
[PartCreationPolicy(CreationPolicy.Shared)]
[Export(typeof(IClient))]
public class Client : SocketClientBase, IPartImportsSatisfiedNotification, IClient, IClientBase, IFileSystemClient, IDisposable
{
	private ServerMessageProcessing _serverMessageProcessing;

	private List<EventArgs> _queuedEvents;

	private Dictionary<string, bool> _fileExistsResult = new Dictionary<string, bool>();

	private InteractionBlocker _interactionBlocker = new InteractionBlocker();

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public MenuManager MenuManager { get; set; }

	[Import]
	public PreferencesManager PreferencesManager { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1056:UriPropertiesShouldNotBeStrings", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "URL", Justification = "TODO")]
	private string URLServiceBase { get; set; }

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<ServerShutdownArgs> OnServerShutdown
	{
		add
		{
			_onServerShutdown = Delegate.Combine(_onServerShutdown, value) as EventHandler<ServerShutdownArgs>;
			lock (_queuedEvents)
			{
				List<EventArgs> list = new List<EventArgs>();
				foreach (EventArgs item in _queuedEvents.Where((EventArgs ev) => ev is ServerShutdownArgs))
				{
					ServerShutdownArgs serverShutdownArgs = item as ServerShutdownArgs;
					_onServerShutdown(this, serverShutdownArgs);
					list.Add(serverShutdownArgs);
				}
				foreach (EventArgs item2 in list)
				{
					_queuedEvents.Remove(item2);
				}
			}
		}
		remove
		{
			_onServerShutdown = Delegate.Remove(_onServerShutdown, value) as EventHandler<ServerShutdownArgs>;
		}
	}

	private event EventHandler<ServerShutdownArgs> _onServerShutdown;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<OpenFileFromShellArgs> OnOpenFileFromShell
	{
		add
		{
			_onOpenFileFromShell = Delegate.Combine(_onOpenFileFromShell, value) as EventHandler<OpenFileFromShellArgs>;
			List<EventArgs> list = new List<EventArgs>();
			foreach (EventArgs item in _queuedEvents.Where((EventArgs ev) => ev is OpenFileFromShellArgs))
			{
				OpenFileFromShellArgs openFileFromShellArgs = item as OpenFileFromShellArgs;
				_onOpenFileFromShell(this, openFileFromShellArgs);
				list.Add(openFileFromShellArgs);
			}
			foreach (EventArgs item2 in list)
			{
				_queuedEvents.Remove(item2);
			}
		}
		remove
		{
			_onOpenFileFromShell = Delegate.Remove(_onOpenFileFromShell, value) as EventHandler<OpenFileFromShellArgs>;
		}
	}

	private event EventHandler<OpenFileFromShellArgs> _onOpenFileFromShell;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<GetMainMenuArgs> OnGetMainMenu
	{
		add
		{
			_onGetMainMenu = Delegate.Combine(_onGetMainMenu, value) as EventHandler<GetMainMenuArgs>;
			List<EventArgs> list = new List<EventArgs>();
			foreach (EventArgs item in _queuedEvents.Where((EventArgs ev) => ev is OpenFileFromShellArgs))
			{
				GetMainMenuArgs getMainMenuArgs = item as GetMainMenuArgs;
				_onGetMainMenu(this, getMainMenuArgs);
				list.Add(getMainMenuArgs);
			}
			foreach (EventArgs item2 in list)
			{
				_queuedEvents.Remove(item2);
			}
		}
		remove
		{
			_onGetMainMenu = Delegate.Remove(_onGetMainMenu, value) as EventHandler<GetMainMenuArgs>;
		}
	}

	private event EventHandler<GetMainMenuArgs> _onGetMainMenu;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "Not needed or wanted")]
	public event EventHandler<FileDialogFinishedEventArgs> OnFileDialogFinished;

	public void OnImportsSatisfied()
	{
		Initialize(LauncherRequest.AllClasses, LauncherResponse.AllClasses, ServerMessage.AllClasses);
		URLServiceBase = "http://localhost:" + ConfigTokens.WebServerPort;
	}

	public void StartShutdown()
	{
		ProcessServerMessage(new ServerShuttingDownMessage());
	}

	protected override void Initialize(Type[] requestTypes, Type[] responseTypes, Type[] serverMessageTypes)
	{
		_queuedEvents = new List<EventArgs>();
		_serverMessageProcessing = new ServerMessageProcessing();
		_serverMessageProcessing.RegisterCallback(typeof(ServerShuttingDownMessage), ProcessServerShuttingDownMessage);
		_serverMessageProcessing.RegisterCallback(typeof(OpenFileFromShellMessage), ProcessOpenFileFromShellMessage);
		_serverMessageProcessing.RegisterCallback(typeof(MenuItemSelectedMessage), ProcessMenuItemSelectedMessage);
		_serverMessageProcessing.RegisterCallback(typeof(GetMainMenuMessage), ProcessGetMainMenuMessage);
		_serverMessageProcessing.RegisterCallback(typeof(FileDialogFinishedMessage), ProcessFileDialogFinishedMessage);
		base.Initialize(requestTypes, responseTypes, serverMessageTypes);
	}

	private void ProcessFileDialogFinishedMessage(ServerMessage message)
	{
		if (OnFileDialogFinished != null)
		{
			FileDialogFinishedMessage fileDialogFinishedMessage = (FileDialogFinishedMessage)message;
			FileDialogFinishedEventArgs e = new FileDialogFinishedEventArgs();
			e.Files = fileDialogFinishedMessage.Files;
			e.Canceled = fileDialogFinishedMessage.Canceled;
			FileDialogFinishedEventArgs e2 = e;
			OnFileDialogFinished(this, e2);
		}
		else
		{
			X3Log.DebugLog.Assert(condition: false, " No listener for file dialog result?");
		}
	}

	private void ProcessServerShuttingDownMessage(ServerMessage message)
	{
		lock (_queuedEvents)
		{
			ServerShutdownArgs serverShutdownArgs = new ServerShutdownArgs();
			if (_onServerShutdown == null)
			{
				_queuedEvents.Add(serverShutdownArgs);
			}
			else
			{
				_onServerShutdown(this, serverShutdownArgs);
			}
		}
	}

	private void ProcessOpenFileFromShellMessage(ServerMessage message)
	{
		lock (_queuedEvents)
		{
			OpenFileFromShellArgs openFileFromShellArgs = new OpenFileFromShellArgs();
			openFileFromShellArgs.Filename = (message as OpenFileFromShellMessage).Filename;
			OpenFileFromShellArgs openFileFromShellArgs2 = openFileFromShellArgs;
			if (_onOpenFileFromShell == null)
			{
				_queuedEvents.Add(openFileFromShellArgs2);
			}
			else
			{
				_onOpenFileFromShell(this, openFileFromShellArgs2);
			}
		}
	}

	private void ProcessMenuItemSelectedMessage(ServerMessage message)
	{
		MenuManager.ExecuteCommand((message as MenuItemSelectedMessage).SelectedItemTag);
	}

	private void ProcessGetMainMenuMessage(ServerMessage message)
	{
		lock (_queuedEvents)
		{
			GetMainMenuArgs getMainMenuArgs = new GetMainMenuArgs();
			if (_onGetMainMenu == null)
			{
				_queuedEvents.Add(getMainMenuArgs);
			}
			else
			{
				_onGetMainMenu(this, getMainMenuArgs);
			}
		}
	}

	protected override void ProcessServerMessage(ServerMessage message)
	{
		((DependencyObject)Deployment.Current).Dispatcher.BeginInvoke((Action)(() =>
		{
			_serverMessageProcessing.Execute(message);
		}));
	}

	public Uri GetUriForFileRead(string path)
	{
		string text = AbsolutizePath(path);
		text = (Helpers.IsMac ? "file:///" : "file://") + text.Replace(Path.DirectorySeparatorChar, '/');
		return new Uri(text, UriKind.Absolute);
	}

	[SuppressMessage("Microsoft.Naming", "CA1704:IdentifiersShouldBeSpelledCorrectly", MessageId = "Webserver", Justification = "TODO")]
	public Uri GetUriForWebserver(string path)
	{
		if (path.StartsWith(Pseudopaths.WebServerDirectory, StringComparison.OrdinalIgnoreCase))
		{
			path = path.Replace(Pseudopaths.WebServerDirectory, string.Empty).TrimStart(new char[1] { Path.DirectorySeparatorChar });
			return new Uri(URLServiceBase + '/' + path.Replace('\\', '/'));
		}
		throw new ArgumentException("path must start with Pseudopaths.WebServerDirectory");
	}

	public Stream OpenRead(string path)
	{
		string path2 = AbsolutizePath(path);
		return File.OpenRead(path2);
	}

	public bool FileExists(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return false;
		}
		string path2 = AbsolutizePath(path);
		return File.Exists(path2);
	}

	public bool FileExistsCached(string path)
	{
		if (path == null)
		{
			return false;
		}
		if (_fileExistsResult.ContainsKey(path))
		{
			return _fileExistsResult[path];
		}
		bool flag = FileExists(path);
		_fileExistsResult[path] = flag;
		return flag;
	}

	public string AbsolutizePath(string path)
	{
		return Pseudopaths.AbsolutizePathCore(path, ConfigTokens.RootDirectoryAbsolutePath, ConfigTokens.EducationVersion);
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "No")]
	public void PromptForStorageName(X3PromptForStorageNameOptions options, X3PromptForStorageNameComplete promptComplete)
	{
		if (_interactionBlocker.CurrentlyBlocking)
		{
			promptComplete(new List<string>());
			return;
		}
		_interactionBlocker.StartBlocking();
		EventHandler<FileDialogFinishedEventArgs> onFileDialogFinished = null;
		onFileDialogFinished = (object sender, FileDialogFinishedEventArgs fileDialogFinishedArgs) =>
		{
			List<string> list = new List<string>();
			if (!fileDialogFinishedArgs.Canceled)
			{
				if (fileDialogFinishedArgs.Files.Any())
				{
					string directoryName = Path.GetDirectoryName(fileDialogFinishedArgs.Files.First());
					PreferencesManager.InitialDirectory = directoryName;
				}
				foreach (string file in fileDialogFinishedArgs.Files)
				{
					list.Add(file);
				}
			}
			OnFileDialogFinished -= onFileDialogFinished;
			_interactionBlocker.StopBlocking();
			promptComplete(list);
		};
		OnFileDialogFinished += onFileDialogFinished;
		string initialDirectory = options.InitialDirectory;
		initialDirectory = ComputeInitialDirectory(initialDirectory);
		X3StartPromptForStorageNameRequest x3StartPromptForStorageNameRequest = new X3StartPromptForStorageNameRequest();
		x3StartPromptForStorageNameRequest.Options = options;
		X3StartPromptForStorageNameRequest x3StartPromptForStorageNameRequest2 = x3StartPromptForStorageNameRequest;
		x3StartPromptForStorageNameRequest2.Options.InitialDirectory = initialDirectory;
		IssueRequest(x3StartPromptForStorageNameRequest2, null);
	}

	public string ComputeInitialDirectory(string initialInitialDirectory)
	{
		string text = initialInitialDirectory;
		if (string.IsNullOrEmpty(text) || !Directory.Exists(text))
		{
			text = PreferencesManager.InitialDirectory;
		}
		if (string.IsNullOrEmpty(text) || !Directory.Exists(text))
		{
			text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "LEGO Creations", "MINDSTORMS EV3 Projects");
		}
		if (!Directory.Exists(text))
		{
			text = null;
		}
		return text;
	}

	public string ComputeInitialDirectoryOrGuaranteedFallback(string initialInitialDirectory)
	{
		string text = ComputeInitialDirectory(initialInitialDirectory);
		if (text == null)
		{
			return Environment.GetFolderPath(Environment.SpecialFolder.Personal);
		}
		return text;
	}

	private Stream OpenReadStream(string filePath)
	{
		string path = AbsolutizePath(filePath);
		if (File.Exists(path))
		{
			return new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
		}
		return null;
	}
}
