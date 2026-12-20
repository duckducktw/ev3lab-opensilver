using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.VI.SourceModel;
using NationalInstruments.Shell;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.Storage;
using NationalInstruments.X3.App;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Base.View;
using NationalInstruments.X3.ClientInterfaces;
using NationalInstruments.X3.Localization;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Model.ProjectOrigin;
using NationalInstruments.X3.Shared;
using NationalInstruments.X3.X3VI.Design.View.App;
using NationalInstruments.X3.X3VI.Design.ViewModel.App;

namespace NationalInstruments.X3.X3VI.Design;

[PartMetadata("ForRootCatalog", null)]
[Export(typeof(MultiProjectSupport))]
[Export(typeof(IMultiProjectSupport))]
public class MultiProjectSupport : IMultiProjectSupport, IPartImportsSatisfiedNotification
{
	public const string InternalProjectsFolderName = "Internal";

	public const string NewProgrammingProjectNameWithoutExtension = "FreePlayProgram";

	public const string NewDataloggingProjectNameWithoutExtension = "FreePlayDatalogger";

	public const string EditorCachingProjectNameEducationWithoutExtension = "EditorCachingEducation";

	public const string EditorCachingProjectNameRetailWithoutExtension = "EditorCachingRetail";

	private const int MaxNumberOfCachedX3ProjectInstances = 5;

	private bool _alreadyInCloseProject;

	private List<string> _projectsOpening = new List<string>();

	private int _shutdownAttemptInProgress;

	[Import]
	public IClient Client { get; set; }

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public X3Editor X3Editor { get; set; }

	[Import]
	public RecentFilesManager RecentFilesManager { get; set; }

	[Import]
	public RootViewModel RootViewModel { get; set; }

	[Import]
	public RootCompositionHostWrapper RootCompositionHostWrapper { get; set; }

	[Import]
	public RelativePathSupportBase RelativePathSupportBase { get; set; }

	[Import]
	public AdobeAnalyticsLogger Logger { get; set; }

	private List<X3ProjectInstance> CachedX3ProjectInstances { get; set; }

	public ObservableCollection<X3ProjectInstance> OpenedProjects { get; private set; }

	public event EventHandler<X3ProjectInstanceReadyEventArgs> X3ProjectInstanceReady;

	public MultiProjectSupport()
	{
		OpenedProjects = new ObservableCollection<X3ProjectInstance>();
		CachedX3ProjectInstances = new List<X3ProjectInstance>();
	}

	public void SaveAll()
	{
		throw new NotImplementedException();
	}

	public void PromptAndOpenProject()
	{
		X3OpenFileDialog ofd = new X3OpenFileDialog(Client);
		ofd.Filter = FileFilters.EV3Project;
		ofd.ShowDialog((bool result) =>
		{
			if (result)
			{
				OpenProject(ofd.File.FullName);
			}
		});
	}

	private X3ProjectInstance GetAvailableProjectInstance()
	{
		X3ProjectInstance x3ProjectInstance;
		if (CachedX3ProjectInstances.Any())
		{
			x3ProjectInstance = CachedX3ProjectInstances.Last();
			CachedX3ProjectInstances.RemoveAt(CachedX3ProjectInstances.Count - 1);
		}
		else
		{
			x3ProjectInstance = CreateNewX3ProjectInstance();
		}
		OpenedProjects.Add(x3ProjectInstance);
		NotifyX3ProjectInstanceReady(x3ProjectInstance);
		return x3ProjectInstance;
	}

	private X3ProjectInstance CreateNewX3ProjectInstance()
	{
		X3StudioWindow x3StudioWindow = new X3StudioWindow();
		x3StudioWindow.HostedShell = false;
		ICompositionHost compositionHost = RootCompositionHostWrapper.Host.CreateDuplicateHost();
		CompositionBatch batch = new CompositionBatch();
		X3ApplicationFeatureSet exportedValue = compositionHost.CreateInstance<X3ApplicationFeatureSet>();
		batch.AddExportedValue((IApplicationFeatureSet)exportedValue);
		compositionHost.CompositionContainer.Compose(batch);
		ShellInstance.InitializeNew(compositionHost);
		CompositionBatch batch2 = new CompositionBatch();
		batch2.AddPart(x3StudioWindow);
		compositionHost.CompositionContainer.Compose(batch2);
		return new X3ProjectInstance(x3StudioWindow);
	}

	public void NotifyX3ProjectInstanceReady(X3ProjectInstance x3ProjectInstance)
	{
		X3ProjectInstanceReady?.Invoke(this, new X3ProjectInstanceReadyEventArgs(x3ProjectInstance));
	}

	public X3ProjectInstance GetX3ProjectInstanceForHost(ICompositionHost host)
	{
		return OpenedProjects.Where((X3ProjectInstance t) => t.GetExportedValue<ICompositionHost>() == host).FirstOrDefault();
	}

	private ProjectCloseAction MapSavePromptNonInteractiveOptionToProjectCloseAction(SavePromptOption savePromptOption)
	{
		if (savePromptOption != SavePromptOption.SaveNoPrompt && savePromptOption != SavePromptOption.DiscardNoPrompt)
		{
			throw new ArgumentException("savePromptOption must be noninteractive in MapSavePromptNoninteractiveOptionToProjectCloseAction");
		}
		if (savePromptOption != SavePromptOption.SaveNoPrompt)
		{
			return ProjectCloseAction.Discard;
		}
		return ProjectCloseAction.Save;
	}

	private void CallSaveComplete(SaveComplete saveComplete, bool success, Exception errorInfo)
	{
		saveComplete?.Invoke(success, errorInfo);
	}

	public void CloseProject(X3ProjectInstance x3ProjectInstance, SavePromptOption savePromptOption, SaveComplete saveComplete)
	{
		if (_alreadyInCloseProject)
		{
			CallSaveComplete(saveComplete, success: false, null);
			return;
		}
		_alreadyInCloseProject = true;
		EditorHelpers.PerformActionWhenNoLoadsPending(x3ProjectInstance.Project, () =>
		{
			if (!x3ProjectInstance.IsDirty)
			{
				FinishCloseProject(x3ProjectInstance, ProjectCloseAction.NothingToSave, saveComplete);
			}
			else if (savePromptOption != SavePromptOption.Prompt)
			{
				ProjectCloseAction action = MapSavePromptNonInteractiveOptionToProjectCloseAction(savePromptOption);
				FinishCloseProject(x3ProjectInstance, action, saveComplete);
			}
			else
			{
				string message = string.Format(X3Localizer.Culture, MessagesWarningsErrors.UnsavedChangesPrompt, new object[1] { x3ProjectInstance.ProjectFileName });
				MessageDialog.ShowMessage(message, GeneralEditor.YesButton, () =>
				{
					FinishCloseProject(x3ProjectInstance, ProjectCloseAction.Save, saveComplete);
				}, GeneralEditor.NoButton, () =>
				{
					FinishCloseProject(x3ProjectInstance, ProjectCloseAction.Discard, saveComplete);
				}, GeneralEditor.CancelButton, () =>
				{
					FinishCloseProject(x3ProjectInstance, ProjectCloseAction.Cancel, saveComplete);
				}, () =>
				{
					FinishCloseProject(x3ProjectInstance, ProjectCloseAction.Cancel, saveComplete);
				});
			}
		}, () =>
		{
			FinishCloseProjectCore(x3ProjectInstance, saveComplete, success: false, null);
		});
	}

	public void CloseAllProjects(SavePromptOption savePromptOption, SaveComplete saveComplete)
	{
		List<X3ProjectInstance>.Enumerator enumerator = OpenedProjects.ToList().GetEnumerator();
		CloseAllProjectsCore(enumerator, savePromptOption, saveComplete);
	}

	private void CloseAllProjectsCore(IEnumerator<X3ProjectInstance> currentProjectEnumerator, SavePromptOption savePromptOption, SaveComplete saveComplete)
	{
		if (currentProjectEnumerator.MoveNext())
		{
			CloseProject(currentProjectEnumerator.Current, savePromptOption, (bool success, Exception errorInfo) =>
			{
				if (success && errorInfo == null)
				{
					CloseAllProjectsCore(currentProjectEnumerator, savePromptOption, saveComplete);
				}
				else if (saveComplete != null)
				{
					saveComplete(success, errorInfo);
				}
			});
		}
		else if (saveComplete != null)
		{
			saveComplete(success: true, null);
		}
	}

	private void FinishCloseProjectCore(X3ProjectInstance x3ProjectInstance, SaveComplete saveComplete, bool success, Exception errorInfo)
	{
		if (success)
		{
			RemoveAndRelinquishX3ProjectInstance(x3ProjectInstance, null);
		}
		_alreadyInCloseProject = false;
		CallSaveComplete(saveComplete, success, errorInfo);
	}

	private void FinishCloseProject(X3ProjectInstance x3ProjectInstance, ProjectCloseAction action, SaveComplete saveComplete)
	{
		if (action == ProjectCloseAction.Save)
		{
			x3ProjectInstance.Project.Host.CompositionContainer.GetExportedValue<CurrentProjectSupport>().Save(promptForNewPath: false, (bool success, Exception errorInfo) =>
			{
				FinishCloseProjectCore(x3ProjectInstance, saveComplete, success, errorInfo);
			});
		}
		else
		{
			FinishCloseProjectCore(x3ProjectInstance, saveComplete, action != ProjectCloseAction.Cancel, null);
		}
	}

	private void RemoveAndRelinquishX3ProjectInstance(X3ProjectInstance x3ProjectInstance, Action actionWhenDone)
	{
		OpenedProjects.Remove(x3ProjectInstance);
		x3ProjectInstance.RootVisual.SavePreferences();
		WeakReference weakStudioWindow = new WeakReference(x3ProjectInstance.RootVisual);
		WeakReference weakDocumentManager = new WeakReference(x3ProjectInstance.GetExportedValue<IDocumentManager>());
		WeakReference weakProject = new WeakReference(((IDocumentManager)weakDocumentManager.Target).ActiveProject);
		WeakReference weakStorageManager = new WeakReference(((Project)weakProject.Target).StorageManager);
		x3ProjectInstance.GetExportedValue<IDocumentManager>().CloseProject(promptToSave: false, (bool t) =>
		{
			bool x3ProjectInstanceDisposed = false;
			if (ConfigTokens.DisableX3ProjectInstanceReuse || Enumerable.Count(CachedX3ProjectInstances) >= 5)
			{
				x3ProjectInstance.RootVisual.HostedClose();
				x3ProjectInstance.RootVisual.Host.Dispose();
				x3ProjectInstance.Dispose();
				x3ProjectInstanceDisposed = true;
			}
			else
			{
				RelinquishX3ProjectInstance(x3ProjectInstance);
			}
			if (actionWhenDone != null)
			{
				actionWhenDone();
			}
			if (ConfigTokens.DeveloperMode && !OperatingSystem.IsBrowser())
			{
				Thread thread = new Thread(() =>
				{
					Thread.Sleep(5000);
					GC.Collect();
					Thread.Sleep(5000);
					GC.Collect();
					List<bool> list = new List<bool> { weakProject.IsAlive, weakStorageManager.IsAlive };
					if (x3ProjectInstanceDisposed)
					{
						list.Add(weakStudioWindow.IsAlive);
						list.Add(weakDocumentManager.IsAlive);
					}
					if (list.Contains(item: true))
					{
						string message = "Warning: Memory leak of project; please report to NI but you can safely continue using EV3";
						if (ConfigTokens.AssertOnProjectLeaks)
						{
							X3Log.DebugLog.Assert(condition: false, message);
						}
						else
						{
							X3Log.DebugLog.WriteLine(message);
						}
					}
					X3Log.DebugLog.Assert(list.Distinct().Count() == 1, "Warning: some things leaked but not others???");
				});
				thread.Name = "RemoveAndDisposeProject";
				thread.Start();
			}
		});
	}

	private void RelinquishX3ProjectInstance(X3ProjectInstance x3ProjectInstance)
	{
		StudioWindowModel exportedValue = x3ProjectInstance.GetExportedValue<ICompositionHost>().GetExportedValue<StudioWindowModel>();
		exportedValue.IsLoading = true;
		CachedX3ProjectInstances.Add(x3ProjectInstance);
	}

	public void OnImportsSatisfied()
	{
		Client.OnOpenFileFromShell += OnOpenFileFromShell;
	}

	private void OnOpenFileFromShell(object sender, OpenFileFromShellArgs e)
	{
		if (e.Filename.EndsWith(".ev3", StringComparison.OrdinalIgnoreCase) && !_projectsOpening.Contains(e.Filename))
		{
			_projectsOpening.Add(e.Filename);
			((DependencyObject)Application.Current.RootVisual).Dispatcher.BeginInvoke((Action)(() =>
			{
				OpenProject(e.Filename);
			}));
		}
	}

	public void OpenProject(string projectPath)
	{
		X3ProjectInstance existingProject = OpenedProjects.Where((X3ProjectInstance t) =>
		{
			string projectFilePath = t.ProjectFilePath;
			return projectPath != null && projectFilePath != null && projectFilePath.Equals(projectPath, StringComparison.Ordinal);
		}).FirstOrDefault();
		if (existingProject != null)
		{
			RootViewModel.RootViewSelectedTab = RootViewModel.RootViewTabs.Where((ProjectTabItem t) => t.X3ProjectInstance == existingProject).First();
		}
		else
		{
			OpenProjectCore(projectPath, instantiateNew: false, null);
		}
	}

	public void CreateNewFromProjectTemplate(string projectPath)
	{
		OpenProjectCore(projectPath, instantiateNew: true, null);
	}

	public void OpenProjectTemplateLink(string link, X3ProjectInstance referringProjectInstance)
	{
		string text = referringProjectInstance.GetExportedValue<RelativePathSupport>().AbsolutizeProjectLink(link);
		if (text != null && File.Exists(text))
		{
			OpenProjectCore(text, instantiateNew: true, null);
		}
	}

	private void InitializeX3ProjectInstanceCache()
	{
		if (ConfigTokens.CreateAndRelinquishX3ProjectInstanceAtLaunch)
		{
			X3Log.DebugLog.Assert(Application.Current.RootVisual != null, "Application.Current.RootVisual is null - context help system won't get initialized right!");
			if (!ConfigTokens.DisableX3ProjectInstanceReuse)
			{
				DateTime now = DateTime.Now;
				RelinquishX3ProjectInstance(CreateNewX3ProjectInstance());
				DateTime now2 = DateTime.Now;
				X3Log.DebugLog.WriteLine("Time for CreateAndRelinquishX3ProjectInstanceAtLaunch (seconds): " + (now2 - now).TotalSeconds);
			}
			else
			{
				X3Log.DebugLog.Assert(condition: false, "Doesn't make sense to CreateAndRelinquishX3ProjectInstanceAtLaunch when DisableX3ProjectInstanceReuse == true");
			}
		}
	}

	public void DoLaunchEditorCaching(Action actionWhenDone)
	{
		if (!ConfigTokens.LoadAndUnloadEV3ProjectAtLaunch)
		{
			InitializeX3ProjectInstanceCache();
			actionWhenDone?.Invoke();
			return;
		}
		X3Log.DebugLog.WriteLine("Doing LoadAndUnloadEV3ProjectAtLaunch (time consumed follows on next line)");
		string text = (ConfigTokens.EducationVersion ? "EditorCachingEducation" : "EditorCachingRetail");
		string projectPath = Path.Combine(new string[4]
		{
			Pseudopaths.InternalProjectsDirectory,
			"nonlocalized",
			"Internal",
			text + ".ev3"
		});
		OpenProjectCore(projectPath, instantiateNew: true, actionWhenDone ?? ((Action)(() =>
		{
		})));
	}

	public void DoShutdown()
	{
		if (Interlocked.CompareExchange(ref _shutdownAttemptInProgress, 1, 0) != 0)
		{
			return;
		}
		CloseAllProjects(SavePromptOption.Prompt, (bool success, Exception errorInfo) =>
		{
			if (success && errorInfo == null)
			{
				X3Log.DebugLog.WriteLine("App exiting");
				X3Editor.NotifyApplicationExit();
				string fileName = Helpers.GetAndEnsurePathToLauncherCommincationFile("x3ShutdownCleared_40566762-4CB3-4726-AC48-40723862C499");
				if (File.Exists(fileName))
				{
					File.Delete(fileName);
				}
				Client.IssueRequest(new AppShutdownRequest(), (object _, RequestCompletedEventArgs __) =>
				{
					try
					{
						RootCompositionHostWrapper.Host.Dispose();
					}
					catch (Exception)
					{
					}
					finally
					{
						string text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Personal), "x3ShutdownClearedBeforeMove_40566762-4CB3-4726-AC48-40723862C499");
						using (File.Create(text))
						{
						}
						File.Move(text, fileName);
					}
				});
			}
			else
			{
				Interlocked.Exchange(ref _shutdownAttemptInProgress, 0);
			}
		});
	}

	public void CreateNewProgrammingProject()
	{
		string text = Path.Combine(new string[4]
		{
			Pseudopaths.ProjectsDirectory,
			X3Editor.LanguageString,
			"Internal",
			"FreePlayProgram.ev3"
		});
		if (File.Exists(Client.AbsolutizePath(text)))
		{
			CreateNewFromProjectTemplate(text);
			return;
		}
		text = Path.Combine(new string[4]
		{
			Pseudopaths.InternalProjectsDirectory,
			"nonlocalized",
			"Internal",
			"FreePlayProgram.ev3"
		});
		if (File.Exists(Client.AbsolutizePath(text)))
		{
			CreateNewFromProjectTemplate(text);
		}
	}

	public void CreateNewDataloggingProject()
	{
		string text = Path.Combine(new string[4]
		{
			Pseudopaths.ProjectsDirectory,
			X3Editor.LanguageString,
			"Internal",
			"FreePlayDatalogger.ev3"
		});
		if (File.Exists(Client.AbsolutizePath(text)))
		{
			CreateNewFromProjectTemplate(text);
			return;
		}
		text = Path.Combine(new string[4]
		{
			Pseudopaths.InternalProjectsDirectory,
			"nonlocalized",
			"Internal",
			"FreePlayDatalogger.ev3"
		});
		if (File.Exists(Client.AbsolutizePath(text)))
		{
			CreateNewFromProjectTemplate(text);
		}
	}

	public string GetUniqueName(string baseName, IEnumerable<string> stringsInUse)
	{
		string name = baseName;
		int num = 2;
		baseName = baseName.TrimEnd(new char[10] { '0', '1', '2', '3', '4', '5', '6', '7', '8', '9' });
		while (true)
		{
			IEnumerable<string> source = stringsInUse.Where((string t) => t?.Equals(name, StringComparison.OrdinalIgnoreCase) ?? false);
			if (!source.Any())
			{
				break;
			}
			name = baseName + num.ToString(new NumberFormatInfo());
			num++;
		}
		return name;
	}

	[SuppressMessage("Microsoft.Globalization", "CA1307:SpecifyStringComparison", MessageId = "System.String.EndsWith(System.String)", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1502:AvoidExcessiveComplexity", Justification = "TODO")]
	private void OpenProjectCore(string projectPath, bool instantiateNew, Action actionWhenJustForCache)
	{
		if (!instantiateNew && !ConfigTokens.DiskImagesAndVideos && RelativePathSupportBase.ComputeTemplateProjectOriginPath(projectPath) != null)
		{
			MessageDialog.ShowMessage(MessagesWarningsErrors.InstalledProjectTemplatesCannotBeOpenedDirectly);
			return;
		}
		DateTime startTime = DateTime.Now;
		X3Log.DebugLog.WriteLine("Loading project from \"" + projectPath + "\"");
		Stream stream;
		try
		{
			stream = Client.OpenRead(projectPath);
		}
		catch (Exception)
		{
			return;
		}
		X3ProjectInstance x3ProjectInstance = null;
		bool flag = false;
		try
		{
			RootViewModel.EditorDisabled = true;
			x3ProjectInstance = GetAvailableProjectInstance();
			DocumentManager documentManager = (DocumentManager)x3ProjectInstance.GetExportedValue<IDocumentManager>();
			ZipStorageManager zipStorageManager = x3ProjectInstance.GetExportedValue<ICompositionHost>().CreateInstance<ZipStorageManager>();
			zipStorageManager.BackingStorageManager = documentManager.FilteredStorageTypes.First().Value.CreateStorageManager();
			zipStorageManager.BackingStorageFilename = (instantiateNew ? null : projectPath);
			try
			{
				zipStorageManager.SetZipStorage(stream);
			}
			catch (ArgumentException innerException)
			{
				throw new IOException("File is not a zip file.", innerException);
			}
			flag = true;
			documentManager.OpenProject(promptToCloseExisting: false, zipStorageManager, "Project.lvprojx", (bool openSuccess, Exception exception) =>
			{
				if (openSuccess)
				{
					((X3ApplicationFeatureSet)documentManager.FeatureSet).InitializeProjectCore(documentManager.ActiveProject, instantiateNew ? projectPath : null);
					IEnumerable<string> stringsInUse = from t in OpenedProjects
						where t != x3ProjectInstance
						select t.ProjectFileName;
					string text = x3ProjectInstance.GetExportedValue<CurrentProjectSupport>().GetProjectTitle();
					if (text == null && projectPath != null)
					{
						text = Path.GetFileNameWithoutExtension(projectPath);
					}
					string uniqueName = GetUniqueName(text, stringsInUse);
					x3ProjectInstance.SetNeverBeenSavedName(uniqueName);
					ZipStorageManager zipStorageManager2 = documentManager.ActiveProject.StorageManager as ZipStorageManager;
					zipStorageManager2.SavingToMemoryOnlyInProgress = true;
					documentManager.SaveAll((bool saveAllSuccess) =>
					{
						zipStorageManager2.SavingToMemoryOnlyInProgress = false;
						if (saveAllSuccess)
						{
							documentManager.OpenDocuments.CollectionChanged += OpenDocuments_CollectionChanged;
							ListenToIsDirtyOnDocuments(documentManager.OpenDocuments);
							if (!instantiateNew)
							{
								RecentFilesManager.Add(projectPath);
							}
							EditorHelpers.PerformActionWhenNoLoadsPending(documentManager.ActiveProject, () =>
							{
								IEnumerable<VirtualInstrument> vis = from d in documentManager.OpenDocuments.OfType<X3VIDocument>()
									where d.Persistent
									select d.VirtualInstrument;
								TabletImportHelpers.CleanupTabletImportPrograms(vis);
								DateTime now = DateTime.Now;
								X3Log.DebugLog.WriteLine("Time to load project (seconds): " + (now - startTime).TotalSeconds);
								StudioWindowModel exportedValue = x3ProjectInstance.GetExportedValue<ICompositionHost>().GetExportedValue<StudioWindowModel>();
								exportedValue.IsLoading = false;
								if (actionWhenJustForCache != null)
								{
									RemoveAndRelinquishX3ProjectInstance(x3ProjectInstance, actionWhenJustForCache);
								}
								RootViewModel.EditorDisabled = false;
							});
						}
						else
						{
							RemoveAndRelinquishX3ProjectInstance(x3ProjectInstance, actionWhenJustForCache);
							RootViewModel.EditorDisabled = false;
						}
					});
				}
				else
				{
					RemoveAndRelinquishX3ProjectInstance(x3ProjectInstance, actionWhenJustForCache);
					RootViewModel.EditorDisabled = false;
					if (exception is ModelFromFutureException)
					{
						MessageDialog.ShowWarning(FakeEmpire.ProjectFromFutureUpdateRequiredWarning);
					}
				}
				if (!instantiateNew)
				{
					_projectsOpening.Remove(projectPath);
				}
			});
		}
		catch (IOException)
		{
		}
		finally
		{
			stream.Dispose();
			if (!flag)
			{
				if (x3ProjectInstance != null)
				{
					RemoveAndRelinquishX3ProjectInstance(x3ProjectInstance, actionWhenJustForCache);
				}
				RootViewModel.EditorDisabled = false;
			}
		}
	}

	private void OpenDocuments_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.Action == NotifyCollectionChangedAction.Add)
		{
			ListenToIsDirtyOnDocuments(e.NewItems);
		}
	}

	private void ListenToIsDirtyOnDocuments(IList documents)
	{
		foreach (Document document in documents)
		{
			SourceFileDocument sourceFileDocument = document as SourceFileDocument;
			if (sourceFileDocument == null)
			{
				continue;
			}
			TransactionManager sourceFileTransactionManager = (TransactionManager)sourceFileDocument.SourceFile.TransactionManager;
			sourceFileTransactionManager.PropertyChanged += (object sender, PropertyChangedEventArgs e) =>
			{
				if (e.PropertyName == "IsDirty" && sourceFileDocument.SourceFileReference.Persistent && sourceFileTransactionManager.IsDirty)
				{
					sourceFileTransactionManager.Host.GetExportedValue<IDocumentManager>().ActiveProjectFile.TransactionManager.DefaultDirtyState = true;
				}
			};
		}
	}
}
