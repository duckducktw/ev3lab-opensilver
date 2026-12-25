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
		// OpenSilver/WASM port: serve /LEGO/MINDSTORMS EV3/Resources/* over HTTP from wwwroot/ev3res/
		if (OperatingSystem.IsBrowser())
		{
			string baseUri = Environment.GetEnvironmentVariable("EV3_BASE_URI");
			if (!string.IsNullOrEmpty(baseUri))
			{
				string norm = text.Replace('\\', '/');
				const string rootPrefix = "/LEGO/MINDSTORMS EV3/";
				if (norm.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase))
				{
					string rel = norm.Substring(rootPrefix.Length);
					string encoded = string.Join("/", rel.Split('/').Select(Uri.EscapeDataString));
					return new Uri(baseUri.TrimEnd('/') + "/ev3res/" + encoded, UriKind.Absolute);
				}
			}
		}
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
		// OpenSilver/WASM port: provide an in-browser MEMFS Save/Open file dialog instead of waiting on desktop SocketServer
		if (OperatingSystem.IsBrowser())
		{
			ShowBrowserStorageDialog(options, promptComplete);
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

	public static string PendingDownloadAfterSavePath
	{
		get => Environment.GetEnvironmentVariable("EV3_PENDING_DOWNLOAD");
		set => Environment.SetEnvironmentVariable("EV3_PENDING_DOWNLOAD", value);
	}

	public static void TriggerBrowserDownload(string path, string mimeType = "application/octet-stream")
	{
		if (!OperatingSystem.IsBrowser() || string.IsNullOrEmpty(path) || !File.Exists(path))
		{
			return;
		}
		try
		{
			byte[] bytes = File.ReadAllBytes(path);
			string b64 = Convert.ToBase64String(bytes);
			string fileName = Path.GetFileName(path);
			OpenSilver.Interop.ExecuteJavaScriptVoid("window.ev3DownloadBase64 && window.ev3DownloadBase64($0, $1, $2)", fileName, b64, mimeType);
			Console.WriteLine($"[DOWNLOAD] {fileName} ({bytes.Length} bytes)");
		}
		catch (Exception ex)
		{
			Console.WriteLine("[DOWNLOAD] Failed: " + ex.Message);
		}
	}

	public static void PersistFileToIdb(string path)
	{
		if (!OperatingSystem.IsBrowser() || string.IsNullOrEmpty(path) || !File.Exists(path))
		{
			return;
		}
		try
		{
			byte[] bytes = File.ReadAllBytes(path);
			string b64 = Convert.ToBase64String(bytes);
			OpenSilver.Interop.ExecuteJavaScriptVoid("window.ev3IdbSaveFile && window.ev3IdbSaveFile($0, $1)", path, b64);
			Console.WriteLine($"[IDB] Queued save: {path} ({bytes.Length} bytes)");
		}
		catch (Exception ex)
		{
			Console.WriteLine("[IDB] Save failed: " + ex.Message);
		}
	}

	private void ShowBrowserStorageDialog(X3PromptForStorageNameOptions options, X3PromptForStorageNameComplete promptComplete)
	{
		const string projectsDir = "/LEGO/Projects";
		const string uploadsDir = "/LEGO/Uploads";
		Directory.CreateDirectory(projectsDir);
		Directory.CreateDirectory(uploadsDir);

		string filterLower = (options.Filter ?? "").ToLowerInvariant();
		bool isImageFilter = filterLower.Contains(".png") || filterLower.Contains(".jpg") || filterLower.Contains(".rgf") || filterLower.Contains(".bmp");
		bool isSoundFilter = filterLower.Contains(".wav") || filterLower.Contains(".rso") || filterLower.Contains(".rsf") || filterLower.Contains(".mp3");
		string baseDir = projectsDir;
		string uploadDestDir = projectsDir;
		string accept = ".ev3";
		if (isImageFilter)
		{
			baseDir = "/LEGO/MINDSTORMS EV3/Resources/BrickResources/Education/Images/files";
			uploadDestDir = uploadsDir;
			accept = ".png,.jpg,.jpeg,.bmp,.rgf";
		}
		else if (isSoundFilter)
		{
			baseDir = "/LEGO/MINDSTORMS EV3/Resources/BrickResources/Education/Sounds/files";
			uploadDestDir = uploadsDir;
			accept = ".wav,.rso,.rsf,.mp3";
		}

		var win = new System.Windows.Controls.ChildWindow();
		win.Title = options.PromptForOpen ? (isImageFilter ? "Open Image" : isSoundFilter ? "Open Sound" : "Open Project") : "Save Project";
		win.Width = 460;

		var root = new System.Windows.Controls.StackPanel { Margin = new Thickness(12) };
		string defaultExt = ".ev3";
		if (!string.IsNullOrEmpty(options.Filter))
		{
			int starDot = options.Filter.IndexOf("*.");
			if (starDot >= 0)
			{
				int end = options.Filter.IndexOfAny(new[] { ';', '|', ' ', ')' }, starDot);
				string ext = (end > starDot ? options.Filter.Substring(starDot + 1, end - starDot - 1) : options.Filter.Substring(starDot + 1)).Trim();
				if (ext.StartsWith(".") && ext.Length > 1 && !ext.Contains("*"))
				{
					defaultExt = ext;
				}
			}
		}

		bool completed = false;
		Action<List<string>> finish = (List<string> files) =>
		{
			if (completed) return;
			completed = true;
			promptComplete?.Invoke(files);
		};

		if (options.PromptForOpen)
		{
			var label = new System.Windows.Controls.TextBlock
			{
				Text = isImageFilter ? "EV3 Image resources & uploads:" : isSoundFilter ? "EV3 Sound resources & uploads:" : "Saved files in browser workspace (" + projectsDir + "):",
				Margin = new Thickness(0, 0, 0, 6)
			};
			root.Children.Add(label);

			var listBox = new System.Windows.Controls.ListBox { Height = 180, Margin = new Thickness(0, 0, 0, 10) };
			var pathMap = new Dictionary<string, string>();
			IEnumerable<string> discovered = Enumerable.Empty<string>();
			if (isImageFilter || isSoundFilter)
			{
				var upl = Directory.Exists(uploadsDir) ? Directory.GetFiles(uploadsDir) : Array.Empty<string>();
				var res = Directory.Exists(baseDir) ? Directory.GetFiles(baseDir, "*.*", SearchOption.AllDirectories) : Array.Empty<string>();
				discovered = upl.Concat(res).Take(250);
			}
			else
			{
				discovered = Directory.Exists(projectsDir) ? Directory.GetFiles(projectsDir) : Array.Empty<string>();
			}
			foreach (string f in discovered.OrderBy(x => x))
			{
				string display = (isImageFilter || isSoundFilter)
					? (f.StartsWith(uploadsDir) ? "[Upload] " + Path.GetFileName(f) : f.Substring(Math.Min(baseDir.Length + 1, f.Length)).Replace('\\', '/'))
					: Path.GetFileName(f);
				pathMap[display] = f;
				listBox.Items.Add(display);
			}
			if (listBox.Items.Count > 0)
			{
				listBox.SelectedIndex = 0;
			}
			else
			{
				root.Children.Add(new System.Windows.Controls.TextBlock
				{
					Text = "(No saved projects yet — save a project or open from computer.)",
					Margin = new Thickness(0, 0, 0, 8)
				});
			}
			root.Children.Add(listBox);

			var btnPanel = new System.Windows.Controls.StackPanel
			{
				Orientation = System.Windows.Controls.Orientation.Horizontal,
				HorizontalAlignment = HorizontalAlignment.Right
			};
			var uploadBtn = new System.Windows.Controls.Button { Content = "Open from computer…", Margin = new Thickness(0, 0, 8, 0), Padding = new Thickness(8, 3, 8, 3) };
			var downloadBtn = new System.Windows.Controls.Button { Content = "Download", Margin = new Thickness(0, 0, 8, 0), Padding = new Thickness(8, 3, 8, 3) };
			var openBtn = new System.Windows.Controls.Button { Content = "Open", Width = 72, Margin = new Thickness(0, 0, 8, 0) };
			var cancelBtn = new System.Windows.Controls.Button { Content = "Cancel", Width = 72 };

			uploadBtn.Click += (s, e) =>
			{
				OpenSilver.Interop.ExecuteJavaScriptVoid("window.ev3TriggerFileUpload && window.ev3TriggerFileUpload($0)", accept);
				var timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromMilliseconds(150) };
				timer.Tick += (ts, te) =>
				{
					try
					{
						bool done = OpenSilver.Interop.ExecuteJavaScriptGetResult<bool>("!!(window.__ev3UploadState && window.__ev3UploadState.done)");
						if (!done) return;
						timer.Stop();
						string name = OpenSilver.Interop.ExecuteJavaScriptGetResult<string>("(window.__ev3UploadState && window.__ev3UploadState.name) || ''");
						string b64 = OpenSilver.Interop.ExecuteJavaScriptGetResult<string>("(window.__ev3UploadState && window.__ev3UploadState.data) || ''");
						if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(b64))
						{
							string safeName = Path.GetFileName(name);
							string dest = Path.Combine(uploadDestDir, safeName);
							Directory.CreateDirectory(uploadDestDir);
							File.WriteAllBytes(dest, Convert.FromBase64String(b64));
							if (uploadDestDir == projectsDir)
							{
								PersistFileToIdb(dest);
							}
							Console.WriteLine($"[UPLOAD] Wrote {dest} ({new FileInfo(dest).Length} bytes)");
							finish(new List<string> { dest });
							win.Close();
						}
					}
					catch (Exception ex)
					{
						timer.Stop();
						Console.WriteLine("[UPLOAD] Error: " + ex.Message);
					}
				};
				timer.Start();
			};
			downloadBtn.Click += (s, e) =>
			{
				string sel = listBox.SelectedItem as string;
				if (!string.IsNullOrEmpty(sel) && pathMap.TryGetValue(sel, out string fullPath))
				{
					TriggerBrowserDownload(fullPath, fullPath.EndsWith(".ev3", StringComparison.OrdinalIgnoreCase) ? "application/zip" : "application/octet-stream");
				}
			};
			openBtn.Click += (s, e) =>
			{
				string sel = listBox.SelectedItem as string;
				if (!string.IsNullOrEmpty(sel) && pathMap.TryGetValue(sel, out string fullPath))
				{
					finish(new List<string> { fullPath });
				}
				else
				{
					finish(new List<string>());
				}
				win.Close();
			};
			cancelBtn.Click += (s, e) =>
			{
				finish(new List<string>());
				win.Close();
			};
			btnPanel.Children.Add(uploadBtn);
			btnPanel.Children.Add(downloadBtn);
			btnPanel.Children.Add(openBtn);
			btnPanel.Children.Add(cancelBtn);
			root.Children.Add(btnPanel);
		}
		else
		{
			var label = new System.Windows.Controls.TextBlock
			{
				Text = "File name (saved to " + projectsDir + "):",
				Margin = new Thickness(0, 0, 0, 6)
			};
			root.Children.Add(label);

			string defName = string.IsNullOrWhiteSpace(options.DefaultFileName) ? "Project" + defaultExt : Path.GetFileName(options.DefaultFileName);
			if (!defName.EndsWith(defaultExt, StringComparison.OrdinalIgnoreCase))
			{
				defName += defaultExt;
			}
			var tb = new System.Windows.Controls.TextBox { Text = defName, Margin = new Thickness(0, 0, 0, 12) };
			root.Children.Add(tb);

			var btnPanel = new System.Windows.Controls.StackPanel
			{
				Orientation = System.Windows.Controls.Orientation.Horizontal,
				HorizontalAlignment = HorizontalAlignment.Right
			};
			var saveBtn = new System.Windows.Controls.Button { Content = "Save", Width = 72, Margin = new Thickness(0, 0, 8, 0) };
			var saveDownloadBtn = new System.Windows.Controls.Button { Content = "Save & Download", Padding = new Thickness(8, 3, 8, 3), Margin = new Thickness(0, 0, 8, 0) };
			var cancelBtn = new System.Windows.Controls.Button { Content = "Cancel", Width = 72 };
			Func<string> getTargetPath = () =>
			{
				string name = (tb.Text ?? "").Trim();
				if (string.IsNullOrEmpty(name))
				{
					name = "Project" + defaultExt;
				}
				if (!name.EndsWith(defaultExt, StringComparison.OrdinalIgnoreCase))
				{
					name += defaultExt;
				}
				return Path.Combine(projectsDir, name);
			};
			saveBtn.Click += (s, e) =>
			{
				PendingDownloadAfterSavePath = null;
				finish(new List<string> { getTargetPath() });
				win.Close();
			};
			saveDownloadBtn.Click += (s, e) =>
			{
				string target = getTargetPath();
				PendingDownloadAfterSavePath = target;
				finish(new List<string> { target });
				win.Close();
			};
			cancelBtn.Click += (s, e) =>
			{
				PendingDownloadAfterSavePath = null;
				finish(new List<string>());
				win.Close();
			};
			btnPanel.Children.Add(saveBtn);
			btnPanel.Children.Add(saveDownloadBtn);
			btnPanel.Children.Add(cancelBtn);
			root.Children.Add(btnPanel);
		}

		win.Closed += (s, e) => finish(new List<string>());
		win.Content = root;
		win.Show();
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
