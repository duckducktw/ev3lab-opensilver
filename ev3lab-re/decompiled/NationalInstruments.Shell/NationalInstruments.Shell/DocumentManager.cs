using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Browser;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using ICSharpCode.SharpZipLib.Silverlight.Zip;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform;
using NationalInstruments.Shell.Resources;
using NationalInstruments.ShellControls;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.Storage;
using NationalInstruments.Web.Projects;
using NationalInstruments.X3.Shared;

namespace NationalInstruments.Shell;

[Export(typeof(IDocumentManager))]
[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
public sealed class DocumentManager : IDocumentManager, IPartImportsSatisfiedNotification, IDisposable, INotifyPropertyChanged
{
	internal class CreateNewRibbonCommand : RibbonCommand
	{
		internal IDocumentTypeInfo DocumentTypeInfo { get; set; }

		internal CreateNewRibbonCommand(string label, Type ownerType)
			: base(label, ownerType)
		{
		}
	}

	internal class OpenProjectCommand : RibbonCommand
	{
		internal IStorageType StorageType { get; set; }

		internal IStorageTypeInfo StorageTypeInfo { get; set; }

		internal OpenProjectCommand(string label, Type ownerType)
			: base(label, ownerType)
		{
		}
	}

	internal class PromptCompleteHandler
	{
		internal string StorageName { get; set; }

		internal void PromptComplete(string storageName)
		{
			StorageName = storageName;
		}
	}

	private CommandBindingCollection _commands;

	private HashSet<IDocumentTypeInfo> _didProjectInitilization;

	private Project _project;

	private SourceFile _projectSourceFile;

	public StudioWindow ActiveAde { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[ImportMany]
	public IEnumerable<Lazy<IDocumentType, IDocumentTypeInfo>> DocumentTypes { get; set; }

	[Import(AllowDefault = true)]
	public IApplicationFeatureSet FeatureSet { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public ObservableCollection<Lazy<IStorageType, IStorageTypeInfo>> FilteredStorageTypes { get; internal set; }

	[Import]
	public ICompositionHost Host { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[ImportMany]
	public IEnumerable<Lazy<IProvidePresentationResources, IProvidePresentationResourcesInfo>> PresentationProviders { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[ImportMany]
	public IEnumerable<Lazy<IStorageType, IStorageTypeInfo>> StorageTypes { get; set; }

	[Import]
	public IUserInterface UserInterface { get; set; }

	internal ObservableCollection<CreateNewRibbonCommand> CreateNewCommands { get; private set; }

	internal bool EnableProjectSupport
	{
		get
		{
			if (FeatureSet != null)
			{
				return FeatureSet.ShowProjectRibbonTab;
			}
			return true;
		}
	}

	internal ObservableCollection<OpenProjectCommand> OpenProjectCommands { get; private set; }

	internal ObservableCollection<Lazy<IDocumentType, IDocumentTypeInfo>> OrderedDocumentTypes { get; private set; }

	internal Project Project
	{
		get
		{
			return _project;
		}
		set
		{
			if (_project != null)
			{
				_project.Dispose();
			}
			_project = value;
			NotifyPropertyChanged("Project");
			NotifyPropertyChanged("ActiveProject");
		}
	}

	public SourceFile ActiveProjectFile
	{
		get
		{
			return _projectSourceFile;
		}
		internal set
		{
			_projectSourceFile = value;
			Project = (Project)_projectSourceFile.MainDefinition;
		}
	}

	public ObservableCollection<Document> OpenDocuments { get; internal set; }

	public Project ActiveProject => Project;

	public string OpenDocumentFilter
	{
		get
		{
			string text = null;
			foreach (Lazy<IDocumentType, IDocumentTypeInfo> orderedDocumentType in OrderedDocumentTypes)
			{
				if (!string.IsNullOrEmpty(orderedDocumentType.Metadata.FileExtension))
				{
					if (string.IsNullOrEmpty(text))
					{
						text = GetDocumentFilenameFilter(orderedDocumentType.Metadata);
						continue;
					}
					text += "|";
					text += GetDocumentFilenameFilter(orderedDocumentType.Metadata);
				}
			}
			return text;
		}
	}

	IEnumerable<RoutedCommand> IDocumentManager.OpenProjectCommands => OpenProjectCommands.Cast<RoutedCommand>();

	public event PropertyChangedEventHandler PropertyChanged;

	public DocumentManager()
	{
		_didProjectInitilization = new HashSet<IDocumentTypeInfo>();
		OpenDocuments = new ObservableCollection<Document>();
		OrderedDocumentTypes = new ObservableCollection<Lazy<IDocumentType, IDocumentTypeInfo>>();
		FilteredStorageTypes = new ObservableCollection<Lazy<IStorageType, IStorageTypeInfo>>();
		CreateNewCommands = new ObservableCollection<CreateNewRibbonCommand>();
		OpenProjectCommands = new ObservableCollection<OpenProjectCommand>();
		_commands = new CommandBindingCollection();
		_commands.Add(new CommandBinding(ShellCommands.OpenProject, OnOpenProject));
		_commands.Add(new CommandBinding(ShellCommands.CloseProject, OnCloseProject));
		_commands.Add(new CommandBinding(ShellCommands.NewProject, OnNewProject));
		_commands.Add(new CommandBinding(ShellCommands.SaveProject, OnSaveProject));
		_commands.Add(new CommandBinding(ShellCommands.SaveProjectAs, OnSaveProjectAs));
		_commands.Add(new CommandBinding(ShellCommands.SaveAll, OnSaveAll, CanSaveAll));
		_commands.Add(new CommandBinding(ShellCommands.NewDocument, OnNew));
		PlatformInit();
	}

	public void Dispose()
	{
		if (Project != null)
		{
			Project.Dispose();
		}
	}

	public void OnImportsSatisfied()
	{
		OrderedDocumentTypes.Clear();
		List<Lazy<IDocumentType, IDocumentTypeInfo>> list = new List<Lazy<IDocumentType, IDocumentTypeInfo>>();
		foreach (Lazy<IDocumentType, IDocumentTypeInfo> documentType in DocumentTypes)
		{
			list.Add(documentType);
		}
		list.Sort((Lazy<IDocumentType, IDocumentTypeInfo> x, Lazy<IDocumentType, IDocumentTypeInfo> y) => x.Metadata.RelativeImportance.CompareTo(y.Metadata.RelativeImportance));
		foreach (Lazy<IDocumentType, IDocumentTypeInfo> item in list)
		{
			OrderedDocumentTypes.Add(item);
		}
		BuildCreateNewCommands();
		FilteredStorageTypes.Clear();
		List<Lazy<IStorageType, IStorageTypeInfo>> list2 = new List<Lazy<IStorageType, IStorageTypeInfo>>();
		foreach (Lazy<IStorageType, IStorageTypeInfo> storageType in StorageTypes)
		{
			if (FeatureSet == null || FeatureSet.AllowStorageManager(storageType.Metadata))
			{
				list2.Add(storageType);
			}
		}
		list2.Sort((Lazy<IStorageType, IStorageTypeInfo> x, Lazy<IStorageType, IStorageTypeInfo> y) => x.Metadata.Weight.CompareTo(y.Metadata.Weight));
		foreach (Lazy<IStorageType, IStorageTypeInfo> item2 in list2)
		{
			FilteredStorageTypes.Add(item2);
		}
		BuildOpenProjectCommands();
		if (Project == null)
		{
			InitializeDefaultProject();
		}
		LoadApplicationResources();
	}

	public void OpenAndEditDocument(string fileName, bool prompt, IStorageType storageType)
	{
		if (prompt)
		{
			IStorageManager storageManager = null;
			storageManager = ((storageType == null) ? Project.StorageManager : storageType.CreateStorageManager());
			if (storageManager == null)
			{
				if (StorageTypes.Count() == 0)
				{
					throw new InvalidOperationException("No project storage types available");
				}
				storageManager = StorageTypes.First().Value.CreateStorageManager();
			}
			PromptForStorageNameOptions promptForStorageNameOptions = new PromptForStorageNameOptions(null);
			promptForStorageNameOptions.Title = NationalInstruments.Shell.Resources.DocumentManager.OpenPrompt;
			promptForStorageNameOptions.Pattern = OpenDocumentFilter;
			promptForStorageNameOptions.OpenStream = true;
			promptForStorageNameOptions.MultiSelect = true;
			promptForStorageNameOptions.PromptForOpen = true;
			promptForStorageNameOptions.AllowImport = true;
			promptForStorageNameOptions.TargetStorageManager = Project.StorageManager;
			PromptForStorageNameOptions options = promptForStorageNameOptions;
			storageManager.PromptForStorageName(options, Host.Dispatcher, (IEnumerable<FileStreamInfo> fileInfo, Exception errorInfo) =>
			{
				MultiOpenAndEditComplete(fileInfo, errorInfo);
			});
		}
		else
		{
			Project.StorageManager.OpenReadStream(fileName, Host.Dispatcher, (Stream s, Exception e) =>
			{
				OpenAndEditComplete(new FileStreamInfo(fileName, Project.StorageManager.GetFileName(fileName), s), e, editDocument: true);
			});
		}
	}

	public void SaveDocument(IReferencedFileProjectItem document, string storagePath, SaveComplete saveComplete)
	{
		bool flag = storagePath != null && storagePath.Length == 0;
		bool flag2 = false;
		if (FeatureSet == null || FeatureSet.ShowProjectRibbonTab)
		{
			flag2 = string.IsNullOrEmpty(ActiveProject.StoragePath);
		}
		if (flag || flag2 || string.IsNullOrEmpty(document.StoragePath))
		{
			IActiveTransaction projectTransaction = ActiveProject.TransactionManager.BeginTransaction("Save Document", TransactionPurpose.User);
			if (flag)
			{
				document.StoragePath = string.Empty;
			}
			if (FeatureSet != null && FeatureSet.SingleDocumentEditor)
			{
				PromptForStorageNameOptions promptForStorageNameOptions = new PromptForStorageNameOptions(((Envoy)document).Definition);
				promptForStorageNameOptions.TargetStorageManager = Project.StorageManager;
				promptForStorageNameOptions.PromptForOpen = false;
				promptForStorageNameOptions.OpenStream = false;
				promptForStorageNameOptions.Pattern = GetDocumentFilenameFilter(GetDocumentTypeInfo(((Envoy)document).DocumentTypeIdentifier));
				Project.StorageManager.PromptForStorageName(promptForStorageNameOptions, Host.Dispatcher, (IEnumerable<FileStreamInfo> infoList, Exception e) =>
				{
					bool flag3 = false;
					if (infoList != null && infoList.FirstOrDefault() != null)
					{
						string storageName = infoList.First().StorageName;
						document.StoragePath = storageName;
						flag3 = true;
						projectTransaction.Commit();
						projectTransaction.Dispose();
					}
					else
					{
						projectTransaction.Cancel();
						projectTransaction.Dispose();
					}
					if (flag3)
					{
						if (GetAlreadyBoundDocument((Envoy)document) is IPersistableDocument persistableDocument)
						{
							persistableDocument.WriteToStorage(Host.Dispatcher, saveComplete);
						}
						else
						{
							document.WriteToStorage(Host.Dispatcher, saveComplete);
						}
					}
					else if (saveComplete != null)
					{
						saveComplete(success: false, null);
					}
				});
			}
			else
			{
				MultipleSaveAsDialog dialog = Host.CreateInstance<MultipleSaveAsDialog>();
				List<IReferencedFileProjectItem> list = new List<IReferencedFileProjectItem>();
				if (flag || string.IsNullOrEmpty(document.StoragePath))
				{
					list.Add(document);
				}
				dialog.Initialize(Project, list);
				dialog.ShowModal((DependencyObject)(object)ActiveAde, (BaseWindow baseWindow, object data) =>
				{
					MultipleSaveAsComplete(document, saveComplete, projectTransaction, dialog);
				}, null);
			}
		}
		else
		{
			SaveDocumentToCurrentLocation(document, saveComplete);
		}
	}

	public void SaveProjectAndChildrenAs(Action<bool> saveComplete)
	{
		SaveProjectAndChildrenAsCore((bool success) =>
		{
			if (success)
			{
				ActiveProject.StorageManager.BeginBatchSave();
				IEnumerator<IReferencedFileProjectItem> enumerator = ActiveProject.GetDescendantsDepthFirst(null).OfType<IReferencedFileProjectItem>().GetEnumerator();
				OnSaveNext(enumerator, forceSave: true, lastSuccess: true, null, saveComplete);
			}
			else if (saveComplete != null)
			{
				saveComplete(obj: false);
			}
		});
	}

	public void SaveUnsavedProjectAs(SaveComplete saveComplete)
	{
		IActiveTransaction projectTransaction = ActiveProject.TransactionManager.BeginTransaction("Save Project As", TransactionPurpose.User);
		SaveUnnamed((bool success) =>
		{
			if (success)
			{
				projectTransaction.Commit();
				SaveProject(saveComplete);
			}
			else
			{
				projectTransaction.Cancel();
				if (saveComplete != null)
				{
					saveComplete(success: false, null);
				}
			}
			projectTransaction.Dispose();
		});
	}

	internal void AddDocument(Document item)
	{
		if (item.Envoy.Parent == null)
		{
			using IActiveTransaction activeTransaction = Project.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.User);
			Project.DefaultTarget.Children.Add(item.Envoy);
			activeTransaction.Commit();
		}
		OpenDocuments.Add(item);
	}

	internal void CloseProjectWithoutNew(bool promptToSave, Action<bool> closeComplete)
	{
		Project.IsClosed = true;
		CloseAll(promptToSave, (bool success) =>
		{
			if (!success || !Project.TransactionManager.IsDirty)
			{
				Project.IsClosed = false;
			}
			if (closeComplete != null)
			{
				closeComplete(success);
			}
		});
	}

	internal void ConnectCommands(UIElement root)
	{
		CommandHelpers.ConnectToUIElement(root, _commands, null);
	}

	internal void DisconnectCommands(UIElement root)
	{
		CommandHelpers.DisconnectFromUIElement(root, _commands, null);
	}

	internal bool SaveUnnamed(Action<bool> saveComplete)
	{
		if (ActiveAde != null)
		{
			List<IReferencedFileProjectItem> list = new List<IReferencedFileProjectItem>();
			foreach (IReferencedFileProjectItem item in ActiveProject.GetDescendantsDepthFirst(null).OfType<IReferencedFileProjectItem>())
			{
				if (item.Persistent && string.IsNullOrEmpty(item.StoragePath))
				{
					list.Add(item);
				}
			}
			if (list.Count > 0 || (EnableProjectSupport && string.IsNullOrEmpty(ActiveProject.StoragePath)))
			{
				IActiveTransaction projectTransaction = ActiveProject.TransactionManager.BeginTransaction("Save Unnamed", TransactionPurpose.User);
				MultipleSaveAsDialog dialog = Host.CreateInstance<MultipleSaveAsDialog>();
				dialog.Initialize(Project, list);
				dialog.ShowModal((DependencyObject)(object)ActiveAde, (BaseWindow baseWindow, object data) =>
				{
					if (dialog.Canceled)
					{
						projectTransaction.Cancel();
					}
					else
					{
						projectTransaction.Commit();
					}
					projectTransaction.Dispose();
					if (saveComplete != null)
					{
						saveComplete(!dialog.Canceled);
					}
				}, null);
				return true;
			}
		}
		return false;
	}

	internal void OpenProjectWithPrompt(IStorageType storageType)
	{
		IStorageManager storageManager = storageType.CreateStorageManager();
		PromptForStorageNameOptions promptForStorageNameOptions = new PromptForStorageNameOptions(null);
		promptForStorageNameOptions.OpenStream = true;
		promptForStorageNameOptions.ForProject = true;
		promptForStorageNameOptions.Title = NationalInstruments.Shell.Resources.DocumentManager.ProjectOpenPrompt;
		PromptForStorageNameOptions promptForStorageNameOptions2 = promptForStorageNameOptions;
		ProjectSaveFormat projectSaveFormat = ProjectSaveFormat.Any;
		Lazy<IStorageType, IStorageTypeInfo> lazy = StorageTypes.Where((Lazy<IStorageType, IStorageTypeInfo> pair) => pair.Value == storageManager.StorageType).FirstOrDefault();
		if (lazy != null && FeatureSet != null)
		{
			projectSaveFormat = FeatureSet.GetProjectSaveFormats(lazy.Metadata);
		}
		switch (projectSaveFormat)
		{
		case ProjectSaveFormat.Any:
			promptForStorageNameOptions2.Pattern = Project.GetFileNamePattern(Host) + "|" + Project.GetSingleFileZipFileNamePattern(Host);
			break;
		case ProjectSaveFormat.LooseFiles:
			promptForStorageNameOptions2.Pattern = Project.GetFileNamePattern(Host);
			break;
		case ProjectSaveFormat.SingleFileZip:
			promptForStorageNameOptions2.Pattern = Project.GetSingleFileZipFileNamePattern(Host);
			break;
		}
		storageManager.PromptForStorageName(promptForStorageNameOptions2, Host.Dispatcher, (IEnumerable<FileStreamInfo> info, Exception exception) =>
		{
			OnOpenProjectPromptComplete(prompt: true, storageManager, info, exception, null);
		});
	}

	internal void SaveItemsInProject()
	{
		foreach (TargetEnvoy item in Project.Children.OfType<TargetEnvoy>())
		{
			foreach (SourceFileReference child in item.Children)
			{
				child.WriteToStorage(null, null);
			}
		}
	}

	[Todo("steveno", "We need to change this to get the label title from metadata directly rather than using a formatted string.")]
	private void BuildCreateNewCommands()
	{
		CreateNewCommands.Clear();
		foreach (Lazy<IDocumentType, IDocumentTypeInfo> orderedDocumentType in OrderedDocumentTypes)
		{
			if (orderedDocumentType.Metadata.UserCreatable)
			{
				string text = string.Format(CultureInfo.CurrentCulture, NationalInstruments.Shell.Resources.DocumentManager.NewDocumentFormat, new object[1] { orderedDocumentType.Metadata.Name });
				CreateNewRibbonCommand createNewRibbonCommand = new CreateNewRibbonCommand(text, typeof(DocumentManager));
				createNewRibbonCommand.LabelTitle = text;
				createNewRibbonCommand.LargeImageSource = GetImageForDocumentType(orderedDocumentType.Metadata.ModelDefinitionType, DocumentTypeIconKind.createNewLargeIcon);
				createNewRibbonCommand.SmallImageSource = GetImageForDocumentType(orderedDocumentType.Metadata.ModelDefinitionType, DocumentTypeIconKind.createNewSmallIcon);
				createNewRibbonCommand.DocumentTypeInfo = orderedDocumentType.Metadata;
				CreateNewCommands.Add(createNewRibbonCommand);
				_commands.Add(new CommandBinding(createNewRibbonCommand, OnNewDocument));
			}
		}
	}

	private void BuildOpenProjectCommands()
	{
		OpenProjectCommands.Clear();
		foreach (Lazy<IStorageType, IStorageTypeInfo> filteredStorageType in FilteredStorageTypes)
		{
			OpenProjectCommand openProjectCommand = new OpenProjectCommand(filteredStorageType.Metadata.Name, typeof(DocumentManager));
			openProjectCommand.LabelTitle = filteredStorageType.Metadata.Name;
			openProjectCommand.StorageType = filteredStorageType.Value;
			openProjectCommand.StorageTypeInfo = filteredStorageType.Metadata;
			openProjectCommand.LargeImageSource = GetImageForStorageType(filteredStorageType.Value, filteredStorageType.Metadata, largeImage: true);
			openProjectCommand.SmallImageSource = GetImageForStorageType(filteredStorageType.Value, filteredStorageType.Metadata, largeImage: false);
			OpenProjectCommands.Add(openProjectCommand);
			_commands.Add(new CommandBinding(openProjectCommand, OnOpenProject));
		}
	}

	private void CanSaveAll(object sender, CanExecuteRoutedEventArgs e)
	{
		bool canExecute = true;
		foreach (IPersistableDocument item in OpenDocuments.OfType<IPersistableDocument>())
		{
			if (!item.CanWriteToStorage)
			{
				canExecute = false;
				break;
			}
		}
		e.CanExecute = canExecute;
	}

	private void CloseChildDocuments(Envoy envoy)
	{
		SourceFileReference[] array = envoy.Children.OfType<SourceFileReference>().ToArray();
		SourceFileReference[] array2 = array;
		foreach (SourceFileReference envoy2 in array2)
		{
			Document alreadyBoundDocument = GetAlreadyBoundDocument(envoy2);
			if (alreadyBoundDocument != null)
			{
				CloseDocument(alreadyBoundDocument, promptToSave: false, null);
			}
		}
	}

	private void CreateNewProject(IStorageType storageType)
	{
		if (storageType == null)
		{
			if (Enumerable.Count(FilteredStorageTypes) == 0)
			{
				throw new InvalidOperationException("Cannot create project: no project storage types available");
			}
			storageType = FilteredStorageTypes.First().Value;
		}
		_didProjectInitilization.Clear();
		SourceFile activeProjectFile = Project.CreateNewProject(Host, storageType);
		ActiveProjectFile = activeProjectFile;
	}

	private ImageSource GetImageForDocumentType(string modelDefinitionType, DocumentTypeIconKind kind)
	{
		ImageSource val = null;
		IDocumentTypeInfo documentTypeInfo = null;
		IDocumentType assemblySource = null;
		foreach (Lazy<IDocumentType, IDocumentTypeInfo> documentType in DocumentTypes)
		{
			if (documentType.Metadata.ModelDefinitionType == modelDefinitionType)
			{
				assemblySource = documentType.Value;
				documentTypeInfo = documentType.Metadata;
				break;
			}
		}
		if (kind == DocumentTypeIconKind.createNewLargeIcon || kind == DocumentTypeIconKind.largeIcon)
		{
			string text = ((kind == DocumentTypeIconKind.createNewLargeIcon) ? documentTypeInfo.CreateNewLargeImage : documentTypeInfo.LargeImage);
			if (!string.IsNullOrEmpty(text))
			{
				val = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, text);
			}
			if (val == null)
			{
				string imageName = "Shell/Images/placeholder_32x32.png";
				val = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(typeof(DocumentCommands), imageName);
			}
		}
		else
		{
			string text2 = ((kind == DocumentTypeIconKind.createNewSmallIcon) ? documentTypeInfo.CreateNewSmallImage : documentTypeInfo.SmallImage);
			if (!string.IsNullOrEmpty(text2))
			{
				val = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(assemblySource, text2);
			}
			if (val == null)
			{
				string imageName2 = "Shell/Images/placeholder_16x16.png";
				val = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(typeof(DocumentCommands), imageName2);
			}
		}
		return val;
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private ImageSource GetImageForStorageType(IStorageType storageType, IStorageTypeInfo info, bool largeImage)
	{
		ImageSource val = null;
		if (largeImage)
		{
			string largeImage2 = info.LargeImage;
			if (!string.IsNullOrEmpty(largeImage2))
			{
				val = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(storageType, largeImage2);
			}
			if (val == null)
			{
				string imageName = "Shell/Images/placeholder_32x32.png";
				val = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(typeof(DocumentManager), imageName);
			}
		}
		else
		{
			string smallImage = info.SmallImage;
			if (!string.IsNullOrEmpty(smallImage))
			{
				val = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(storageType, smallImage);
			}
			if (val == null)
			{
				string imageName2 = "Shell/Images/placeholder_16x16.png";
				val = (ImageSource)(object)ResourceHelpers.LoadBitmapImage(typeof(DocumentManager), imageName2);
			}
		}
		return val;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Exception is shown to the user")]
	private bool ImportProjectItems(ZipStorageManager manager, Project project, IEnumerable<string> items)
	{
		IEnumerable<SourceFileReference> source = project.GetDescendantsDepthFirst(null).OfType<SourceFileReference>();
		foreach (string item in items)
		{
			Func<SourceFileReference, bool> predicate = (SourceFileReference srf) => Path.GetFileName(srf.StoragePath) == Path.GetFileName(item);
			SourceFileReference srcRef = source.Where(predicate).FirstOrDefault();
			bool exceptionOccurred = false;
			if (srcRef == null)
			{
				continue;
			}
			manager.OpenReadStreamSynchronously(item, (Stream s, Exception e) =>
			{
				if (e == null)
				{
					try
					{
						using (srcRef.TransactionManager.BeginTransaction("Initialize", TransactionPurpose.User))
						{
							srcRef.InitializeSourceFileReference(s);
						}
						BindDocument(srcRef);
						using IActiveTransaction activeTransaction = srcRef.TransactionManager.BeginTransaction("Clear storage path", TransactionPurpose.User);
						srcRef.FullStoragePath = null;
						activeTransaction.Commit();
					}
					catch (Exception)
					{
						ShowLoadError(item);
						exceptionOccurred = true;
					}
				}
			});
			if (exceptionOccurred)
			{
				return false;
			}
		}
		return true;
	}

	private void InitializeDefaultProject()
	{
		CreateNewProject(null);
	}

	private void LoadApplicationResources()
	{
		foreach (Lazy<IProvidePresentationResources, IProvidePresentationResourcesInfo> presentationProvider in PresentationProviders)
		{
			if (presentationProvider.Metadata.ModelDefinitionType == "StudioWindow")
			{
				UserInterface.AddApplicationResources(presentationProvider.Value);
			}
		}
	}

	private void LoadDocumentResources(string modelDefinitionType)
	{
		foreach (Lazy<IProvidePresentationResources, IProvidePresentationResourcesInfo> presentationProvider in PresentationProviders)
		{
			if (presentationProvider.Metadata.ModelDefinitionType == modelDefinitionType)
			{
				UserInterface.AddApplicationResources(presentationProvider.Value);
			}
		}
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "errorInfo", Justification = "TODO")]
	private void MultiOpenAndEditComplete(IEnumerable<FileStreamInfo> fileInfo, Exception errorInfo)
	{
		if (fileInfo == null)
		{
			return;
		}
		bool editDocuments = fileInfo.Count() == 1;
		IEnumerator<FileStreamInfo> current = fileInfo.GetEnumerator();
		Action go = null;
		go = () =>
		{
			if (current.MoveNext())
			{
				((UIElement)ActiveAde).UpdateLayout();
				OpenAndEditComplete(current.Current, null, editDocuments);
				((DependencyObject)ActiveAde).Dispatcher.BeginInvoke(go);
			}
		};
		((DependencyObject)ActiveAde).Dispatcher.BeginInvoke(go);
	}

	private void MultipleSaveAsComplete(IReferencedFileProjectItem document, SaveComplete saveComplete, IActiveTransaction projectTransaction, MultipleSaveAsDialog dialog)
	{
		if (dialog == null || !dialog.Canceled)
		{
			projectTransaction.Commit();
			ActiveProject.StorageManager.BeginBatchSave();
			SaveProject(null);
			SaveComplete saveComplete2 = (bool success, Exception error) =>
			{
				ActiveProject.StorageManager.EndBatchSave(Host.Dispatcher, ShowSaveErrorIfNeeded);
				ShowSaveErrorIfNeeded(success, error);
				if (saveComplete != null)
				{
					if (Host.Dispatcher != null)
					{
						Host.Dispatcher.BeginInvoke((Action)(() =>
						{
							saveComplete(success, error);
						}));
					}
					else
					{
						saveComplete(success, error);
					}
				}
			};
			if (GetAlreadyBoundDocument((Envoy)document) is IPersistableDocument persistableDocument)
			{
				persistableDocument.WriteToStorage(Host.Dispatcher, saveComplete2);
			}
			else
			{
				document.WriteToStorage(Host.Dispatcher, saveComplete2);
			}
		}
		else
		{
			projectTransaction.Cancel();
			if (saveComplete != null)
			{
				saveComplete(!dialog.Canceled, null);
			}
		}
		projectTransaction.Dispose();
	}

	private void NotifyPropertyChanged(string name)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(name));
		}
	}

	private void OnCloseNext(bool success, IEnumerator<Document> documents, Action<bool> closeComplete)
	{
		if (!success)
		{
			if (closeComplete != null)
			{
				closeComplete(obj: false);
			}
		}
		else if (documents.MoveNext())
		{
			Document current = documents.Current;
			CloseDocument(current, promptToSave: true, (bool currentSuccess) =>
			{
				OnCloseNext(currentSuccess, documents, closeComplete);
			});
		}
		else if (closeComplete != null)
		{
			closeComplete(obj: true);
		}
	}

	private void OnCloseProject(object sender, ExecutedRoutedEventArgs e)
	{
		CloseProject(promptToSave: true, null);
	}

	private void OnDeleteNext(IEnumerator<SourceFileReference> documentEnum, bool lastSuccess, Exception lastException, SaveComplete deleteComplete)
	{
		if (!lastSuccess)
		{
			if (deleteComplete != null)
			{
				deleteComplete(success: false, lastException);
			}
		}
		else
		{
			if (documentEnum == null)
			{
				return;
			}
			if (documentEnum.MoveNext())
			{
				SourceFileReference current = documentEnum.Current;
				if (Project.StorageManager != null)
				{
					Project.StorageManager.DeleteProjectItem(current, ((DependencyObject)ActiveAde).Dispatcher, (bool success, Exception exception) =>
					{
						OnDeleteNext(documentEnum, success, exception, deleteComplete);
					});
				}
			}
			else if (deleteComplete != null)
			{
				deleteComplete(success: true, null);
			}
		}
	}

	private void OnNew(object sender, ExecutedRoutedEventArgs e)
	{
		Document document = CreateNewDocument(string.Empty, null);
		if (document != null)
		{
			EditDocument(document, activateExisting: true);
		}
	}

	private void OnNewDocument(object sender, ExecutedRoutedEventArgs e)
	{
		CreateNewRibbonCommand createNewRibbonCommand = e.Command as CreateNewRibbonCommand;
		string text = createNewRibbonCommand.DocumentTypeInfo.ModelDefinitionType;
		if (string.IsNullOrEmpty(text))
		{
			text = createNewRibbonCommand.DocumentTypeInfo.Name;
		}
		Document document = CreateNewDocument(text, null);
		if (document != null)
		{
			EditDocument(document, activateExisting: true);
		}
	}

	private void OnNewProject(object sender, ExecutedRoutedEventArgs e)
	{
		NewProject(promptToCloseExisting: true, null, null);
	}

	private void OnOpenProject(object sender, ExecutedRoutedEventArgs e)
	{
		IStorageType storageType = null;
		if (e.Command is OpenProjectCommand openProjectCommand)
		{
			storageType = openProjectCommand.StorageType;
		}
		else
		{
			if (Enumerable.Count(FilteredStorageTypes) == 0)
			{
				throw new InvalidOperationException(NationalInstruments.Shell.Resources.DocumentManager.Error_NoProjectStorageTypes);
			}
			storageType = FilteredStorageTypes.First().Value;
		}
		OpenProjectWithPrompt(storageType);
	}

	private IEnumerable<string> GetProjectFileNames(ZipStorageManager zipStorageManager)
	{
		string projectFileExtension = Project.GetFileNamePattern(Host).GetFilenameExtension();
		return zipStorageManager.Filenames.Where((string s) => s.EndsWith(projectFileExtension, StringComparison.CurrentCultureIgnoreCase));
	}

	private void OnOpenProjectPromptComplete(bool prompt, IStorageManager storageManager, IEnumerable<FileStreamInfo> fileInfo, Exception e, Action<bool, Exception> readComplete)
	{
		string storageName = string.Empty;
		if (fileInfo != null)
		{
			storageName = fileInfo.First().StorageName;
		}
		if (string.IsNullOrEmpty(storageName) || e != null)
		{
			if (readComplete != null)
			{
				readComplete(arg1: false, e);
			}
			return;
		}
		if (storageName.EndsWith(Project.GetSingleFileZipFileNamePattern(Host).GetFilenameExtension(), StringComparison.OrdinalIgnoreCase))
		{
			ZipStorageManager zipManager = Host.CreateInstance<ZipStorageManager>();
			zipManager.SetZipStorage(fileInfo.First().FileStream);
			zipManager.BackingStorageManager = storageManager;
			zipManager.BackingStorageFilename = storageName;
			IEnumerable<string> projectFileNames = GetProjectFileNames(zipManager);
			if (projectFileNames.Count() != 1)
			{
				ShowLoadProjectFromZipError(projectFileNames);
				fileInfo.First().FileStream.Dispose();
				return;
			}
			string projectFilename = projectFileNames.First();
			zipManager.OpenReadStream(projectFilename, Host.Dispatcher, (Stream stream, Exception error) =>
			{
				OnOpenProjectPromptComplete(prompt, zipManager, new FileStreamInfo[1]
				{
					new FileStreamInfo(projectFilename, projectFilename, stream)
				}, error, readComplete);
			});
			return;
		}
		CloseProjectWithoutNew(prompt, (bool success) =>
		{
			Exception ex = null;
			try
			{
				if (success)
				{
					SourceFile sourceFile = Host.CreateInstance<SourceFile>();
					using (Stream stream = fileInfo.First().FileStream)
					{
						sourceFile.Load(stream, new ModelParserOptions
						{
							Name = storageName
						});
					}
					using (IActiveTransaction activeTransaction = sourceFile.TransactionManager.BeginTransaction(string.Empty, TransactionPurpose.NonUser))
					{
						activeTransaction.AddTag(new BasicTag("ParseTransaction"));
						Project project = (Project)sourceFile.MainDefinition;
						project.StoragePath = storageName;
						project.UpdateStorageManager(storageManager, migrateProjectItems: false);
						project.StorageManager.Initialize(project);
						activeTransaction.Commit();
					}
					ActiveProjectFile = sourceFile;
					if (ActiveAde != null)
					{
						ActiveAde.ShowToolWindow(StandardToolWindowIDs.ProjectExplorerWindowID, activate: true);
					}
				}
			}
			catch (ModelParserException ex2)
			{
				ex = ex2;
				X3Log.DebugLog.ReportError(ex, "Parsing file " + storageName);
			}
			if (readComplete != null)
			{
				readComplete(success && ex == null, ex);
			}
		});
	}

	private void OnSaveAll(object sender, ExecutedRoutedEventArgs e)
	{
		SaveAll(null);
	}

	private void OnSaveItemsInProject(object sender, ExecutedRoutedEventArgs e)
	{
		SaveItemsInProject();
	}

	private void OnSaveNext(IEnumerator<IReferencedFileProjectItem> documentEnum, bool forceSave, bool lastSuccess, Exception lastException, Action<bool> saveComplete)
	{
		if (!lastSuccess)
		{
			ShowSaveErrorIfNeeded(lastSuccess, lastException);
			if (saveComplete != null)
			{
				saveComplete(obj: false);
			}
		}
		else
		{
			if (documentEnum == null)
			{
				return;
			}
			while (documentEnum.MoveNext())
			{
				IReferencedFileProjectItem current = documentEnum.Current;
				if (current.Persistent && (current.IsDirty || forceSave))
				{
					SaveComplete saveComplete2 = (bool success, Exception exception) =>
					{
						OnSaveNext(documentEnum, forceSave, success, exception, saveComplete);
					};
					if (GetAlreadyBoundDocument((Envoy)documentEnum.Current) is IPersistableDocument persistableDocument)
					{
						persistableDocument.WriteToStorage(null, saveComplete2);
					}
					else
					{
						current.WriteToStorage(null, saveComplete2);
					}
					return;
				}
			}
			if (Project.TransactionManager.IsDirty || forceSave)
			{
				SaveProject((bool success, Exception exception) =>
				{
					ShowSaveErrorIfNeeded(success, exception);
					ActiveProject.StorageManager.EndBatchSave(Host.Dispatcher, (bool batchSuccess, Exception batchError) =>
					{
						ShowSaveErrorIfNeeded(batchSuccess, batchError);
						if (saveComplete != null)
						{
							saveComplete(success && batchSuccess);
						}
					});
				});
				return;
			}
			ActiveProject.StorageManager.EndBatchSave(Host.Dispatcher, (bool batchSuccess, Exception batchError) =>
			{
				ShowSaveErrorIfNeeded(batchSuccess, batchError);
				if (saveComplete != null)
				{
					saveComplete(batchSuccess);
				}
			});
		}
	}

	private void OnSaveProject(object sender, ExecutedRoutedEventArgs e)
	{
		SaveProject(null);
	}

	private void OnSaveProjectAndChildrenAsLoadComplete(List<IReferencedFileProjectItem> documentsToSave, IActiveTransaction projectTransaction, Action<bool> saveComplete)
	{
		if (documentsToSave.Count > 0 || EnableProjectSupport)
		{
			MultipleSaveAsDialog dialog = Host.CreateInstance<MultipleSaveAsDialog>();
			dialog.Initialize(Project, documentsToSave);
			dialog.ShowModal((DependencyObject)(object)ActiveAde, (BaseWindow baseWindow, object data) =>
			{
				if (dialog.Canceled)
				{
					projectTransaction.Cancel();
				}
				else
				{
					projectTransaction.Commit();
				}
				projectTransaction.Dispose();
				if (saveComplete != null)
				{
					saveComplete(!dialog.Canceled);
				}
			}, null);
		}
		else
		{
			projectTransaction.Cancel();
			projectTransaction.Dispose();
			if (saveComplete != null)
			{
				saveComplete(obj: false);
			}
		}
	}

	private void OnSaveProjectAs(object sender, ExecutedRoutedEventArgs e)
	{
		SaveProjectAndChildrenAs(null);
	}

	[Todo("steveno", "Transactiondescriptionneedslocalization")]
	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Exception is shown to the user")]
	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "errorInfo", Justification = "TODO")]
	private bool OpenAndEditComplete(FileStreamInfo info, Exception errorInfo, bool editDocument)
	{
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		if (!string.IsNullOrEmpty(info.StorageName))
		{
			IEnumerable<SourceFileReference> source = from sourceFileReference2 in Project.GetDescendantsDepthFirst(null).OfType<SourceFileReference>()
				where sourceFileReference2.MatchesStoragePath(info.StorageName)
				select sourceFileReference2;
			SourceFileReference sourceFileReference = source.FirstOrDefault();
			if (sourceFileReference != null)
			{
				if (info.FileStream != null)
				{
					info.FileStream.Dispose();
				}
				if (editDocument)
				{
					NIMessageBox.Show(NationalInstruments.Shell.Resources.DocumentManager.Error_FileAlreadyInProject, NationalInstruments.Shell.Resources.DocumentManager.Error_OpenFailedTitle, (MessageBoxButton)0);
				}
				return false;
			}
		}
		DefinitionReference envoy = null;
		try
		{
			using (IActiveTransaction activeTransaction = Project.TransactionManager.BeginTransaction("Add project document", TransactionPurpose.User))
			{
				if (!string.IsNullOrEmpty(info.StorageName))
				{
					try
					{
						envoy = Project.AddSourceFileReference(info.FileStream, info.StorageName);
					}
					catch (Exception)
					{
						envoy = Project.AddExternalFile(info.StorageName);
						editDocument = false;
					}
				}
				else
				{
					QualifiedName name = null;
					if (!string.IsNullOrEmpty(info.FileName))
					{
						name = new QualifiedName(info.FileName);
					}
					envoy = Project.AddSourceFileReference(info.FileStream, name);
				}
				activeTransaction.Commit();
			}
			if (editDocument)
			{
				Document document = BindDocument(envoy);
				if (document != null)
				{
					EditDocument(document, activateExisting: true);
				}
			}
		}
		catch (Exception)
		{
			ShowLoadError(info.FileName);
			return false;
		}
		return true;
	}

	private void ProcessCloseDialog(Document document, MessageBoxResult result, SaveComplete canCloseComplete)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Invalid comparison between Unknown and I4
		if ((int)result == 6 || (int)result == 1)
		{
			SaveDocument(document, null, canCloseComplete);
		}
		else
		{
			canCloseComplete((int)result != 2, null);
		}
	}

	private void SaveDocumentToCurrentLocation(IReferencedFileProjectItem document, SaveComplete saveComplete)
	{
		if (FeatureSet.WebUIBuilderSavingIdiosyncrasiesEnabled)
		{
			ActiveProject.StorageManager.BeginBatchSave();
			SaveProject(null);
		}
		SaveComplete saveComplete2 = (bool success, Exception error) =>
		{
			if (FeatureSet.WebUIBuilderSavingIdiosyncrasiesEnabled)
			{
				ActiveProject.StorageManager.EndBatchSave(Host.Dispatcher, ShowSaveErrorIfNeeded);
			}
			ShowSaveErrorIfNeeded(success, error);
			if (saveComplete != null)
			{
				if (Host.Dispatcher != null)
				{
					Host.Dispatcher.BeginInvoke((Action)(() =>
					{
						saveComplete(success, error);
					}));
				}
				else
				{
					saveComplete(success, error);
				}
			}
		};
		if (GetAlreadyBoundDocument((Envoy)document) is IPersistableDocument persistableDocument)
		{
			persistableDocument.WriteToStorage(Host.Dispatcher, saveComplete2);
		}
		else
		{
			document.WriteToStorage(Host.Dispatcher, saveComplete2);
		}
	}

	[Todo("steveno", "Transaction description needs localization")]
	private void SaveProjectAndChildrenAsCore(Action<bool> saveComplete)
	{
		if (ActiveAde == null)
		{
			if (saveComplete != null)
			{
				saveComplete(obj: false);
			}
			return;
		}
		List<IReferencedFileProjectItem> documentsToSave = new List<IReferencedFileProjectItem>();
		foreach (IReferencedFileProjectItem item in ActiveProject.GetDescendantsDepthFirst(null).OfType<IReferencedFileProjectItem>())
		{
			if (item.Persistent)
			{
				documentsToSave.Add(item);
			}
		}
		IStorageManager storageManager = ActiveProject.StorageManager;
		IActiveTransaction projectTransaction = ActiveProject.TransactionManager.BeginTransaction("Save Project And Children As", TransactionPurpose.User);
		if (EnableProjectSupport)
		{
			ActiveProject.UpdateStorageManager(null, migrateProjectItems: true);
			ActiveProject.StoragePath = string.Empty;
		}
		if (storageManager != null && storageManager.HasActiveReadOperations)
		{
			WaitForProjectLoad(storageManager, (bool success) =>
			{
				if (success)
				{
					OnSaveProjectAndChildrenAsLoadComplete(documentsToSave, projectTransaction, saveComplete);
				}
				else
				{
					projectTransaction.Cancel();
					projectTransaction.Dispose();
					if (saveComplete != null)
					{
						saveComplete(obj: false);
					}
				}
			});
		}
		else
		{
			OnSaveProjectAndChildrenAsLoadComplete(documentsToSave, projectTransaction, saveComplete);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void ShowLoadError(string fileName)
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		string messageBoxText = (string.IsNullOrEmpty(fileName) ? NationalInstruments.Shell.Resources.DocumentManager.Error_UnknownProblem : string.Format(CultureInfo.CurrentCulture, NationalInstruments.Shell.Resources.DocumentManager.Error_UnknownProblemLoadingFormat, new object[1] { fileName }));
		NIMessageBox.Show(messageBoxText, NationalInstruments.Shell.Resources.DocumentManager.Error_LoadErrorTitle, (MessageBoxButton)0);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private void ShowLoadProjectFromZipError(IEnumerable<string> projectFiles)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int num = projectFiles.Count();
		if (num == 0)
		{
			NIMessageBox.Show(NationalInstruments.Shell.Resources.DocumentManager.Error_CannotLoadFromZIP, NationalInstruments.Shell.Resources.DocumentManager.Error_ImportProjectFailedTitle, (MessageBoxButton)0);
		}
		else if (num > 1)
		{
			NIMessageBox.Show(NationalInstruments.Shell.Resources.DocumentManager.Error_InvalidProjectZIP, NationalInstruments.Shell.Resources.DocumentManager.Error_ImportProjectFailedTitle, (MessageBoxButton)0);
		}
	}

	private void ShowSaveErrorIfNeeded(bool success, Exception exception)
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (exception != null)
		{
			X3Log.DebugLog.ReportError(exception, "Exception passed to DocumentManager.ShowSaveErrorIfNeeded");
			if (!string.IsNullOrEmpty(ActiveProject.StoragePath) && ActiveProject.StorageManager != null)
			{
				ActiveProject.StorageManager.HandleError(NationalInstruments.Shell.Resources.DocumentManager.Error_SaveErrorTitle, exception);
			}
			else
			{
				NIMessageBox.Show(exception.Message, NationalInstruments.Shell.Resources.DocumentManager.Error_SaveErrorTitle, (MessageBoxButton)0);
			}
		}
	}

	private void WaitForProjectLoad(IStorageManager storageManager, Action<bool> onComplete)
	{
		if (ActiveAde != null)
		{
			LoadingDocumentsDialog dlg = new LoadingDocumentsDialog(storageManager);
			dlg.ShowModal((DependencyObject)(object)ActiveAde, (BaseWindow baseWindow, object data) =>
			{
				onComplete(dlg.DialogOK);
			}, null);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "2#", Justification = "TODO")]
	public void OpenProject(bool promptToCloseExisting, IStorageType storageType, string projectFileName, Action<bool, Exception> openComplete)
	{
		if (storageType == null)
		{
			if (Enumerable.Count(FilteredStorageTypes) == 0)
			{
				throw new InvalidOperationException(NationalInstruments.Shell.Resources.DocumentManager.Error_NoProjectStorageTypes);
			}
			storageType = FilteredStorageTypes.First().Value;
		}
		IStorageManager storageManager = storageType.CreateStorageManager();
		OpenProject(promptToCloseExisting, storageManager, projectFileName, openComplete);
	}

	public void OpenProject(bool promptToCloseExisting, IStorageManager storageManager, string projectFileName, Action<bool, Exception> openComplete)
	{
		storageManager.OpenReadStream(projectFileName, Host.Dispatcher, (Stream s, Exception e) =>
		{
			FileStreamInfo fileStreamInfo = new FileStreamInfo(projectFileName, storageManager.GetFileName(projectFileName), s);
			FileStreamInfo[] fileInfo = new FileStreamInfo[1] { fileStreamInfo };
			OnOpenProjectPromptComplete(promptToCloseExisting, storageManager, fileInfo, e, openComplete);
		});
	}

	public void CloseProject(bool promptToSave, Action<bool> closeComplete)
	{
		CloseProjectWithoutNew(promptToSave, (bool success) =>
		{
			if (success)
			{
				InitializeDefaultProject();
			}
			if (closeComplete != null)
			{
				closeComplete(success);
			}
		});
	}

	public void NewProject(bool promptToCloseExisting, IStorageType storageType, Action<bool> createComplete)
	{
		CloseProjectWithoutNew(promptToCloseExisting, (bool success) =>
		{
			if (success)
			{
				CreateNewProject(storageType);
			}
			if (createComplete != null)
			{
				createComplete(success);
			}
		});
	}

	public bool ImportProjectFromZip(Stream zipStream)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		ZipStorageManager zipStorageManager = Host.CreateInstance<ZipStorageManager>();
		zipStorageManager.SynchronousIO = true;
		try
		{
			zipStorageManager.SetZipStorage(zipStream);
		}
		catch (ArgumentException)
		{
			NIMessageBox.Show("Invalid ZIP file or file is not a ZIP.", "Import project failed", (MessageBoxButton)0);
			return false;
		}
		IEnumerable<string> items = zipStorageManager.Filenames;
		IEnumerable<string> projectFileNames = GetProjectFileNames(zipStorageManager);
		if (projectFileNames.Count() != 1)
		{
			ShowLoadProjectFromZipError(projectFileNames);
			zipStorageManager.Dispose();
			return false;
		}
		items = items.Except(projectFileNames);
		bool valueToReturn = false;
		zipStorageManager.OpenReadStreamSynchronously(projectFileNames.First(), (Stream s, Exception e) =>
		{
			if (e == null)
			{
				SourceFile sourceFile = Host.CreateInstance<SourceFile>();
				using (Stream stream = s)
				{
					sourceFile.Load(stream);
				}
				ActiveProjectFile = sourceFile;
				valueToReturn = ImportProjectItems(zipStorageManager, Project, items);
			}
		});
		return valueToReturn;
	}

	public Document BindDocument(SourceFile sourceFile)
	{
		return ActiveProject.GetDocument(sourceFile);
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "SourceFile", Justification = "TODO")]
	[Todo("steveno", "Dotheseargumentexceptionsneedlocalization?Theylookveryrough.")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "DocumentType", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "IDocumentType", Justification = "TODO")]
	public Document BindDocument(Envoy envoy)
	{
		if (envoy == null)
		{
			throw new ArgumentException("envoy must not be null", "envoy");
		}
		if (envoy is IReferencedFileProjectItem { ReferencedFileLoaded: false })
		{
			throw new ArgumentException("Envoy's Referenced File must not be null and must be loaded", "envoy");
		}
		Document alreadyBoundDocument = GetAlreadyBoundDocument(envoy);
		if (alreadyBoundDocument != null)
		{
			return alreadyBoundDocument;
		}
		Document document = null;
		string b = envoy.DocumentTypeIdentifier;
		if (!string.IsNullOrEmpty(envoy.OverridingModelDefinitionType))
		{
			b = envoy.OverridingModelDefinitionType;
		}
		foreach (Lazy<IDocumentType, IDocumentTypeInfo> documentType in DocumentTypes)
		{
			if (string.Equals(documentType.Metadata.ModelDefinitionType, b))
			{
				IDocumentType value = documentType.Value;
				document = value.CreateDocument();
				document.InitializeToEnvoy(envoy);
				if (!_didProjectInitilization.Contains(documentType.Metadata))
				{
					_didProjectInitilization.Add(documentType.Metadata);
				}
				LoadDocumentResources(documentType.Metadata.ModelDefinitionType);
				break;
			}
		}
		if (document != null)
		{
			AddDocument(document);
			return document;
		}
		throw new InvalidOperationException("The Envoy / SourceFile type does not have a corresponding document type, you must define a DocumentType which corresponds to your model type.  See the definition of IDocumentType for further details");
	}

	public Document GetAlreadyBoundDocument(Envoy envoy)
	{
		if (envoy == null)
		{
			throw new ArgumentException("envoy must not be null", "envoy");
		}
		foreach (Document openDocument in OpenDocuments)
		{
			if (openDocument.Envoy == envoy)
			{
				return openDocument;
			}
		}
		return null;
	}

	public bool IsOpen(Document document)
	{
		return OpenDocuments.Contains(document);
	}

	public void CloseDocument(Document document, bool promptToSave, Action<bool> closeComplete)
	{
		if (document.Editors.Count > 0)
		{
			ActiveAde.CloseDocument(document, promptToSave, closeComplete);
			return;
		}
		bool flag = false;
		IPersistableDocument persistableDocument = document as IPersistableDocument;
		Envoy envoy = document.Envoy;
		if (persistableDocument != null && string.IsNullOrEmpty(persistableDocument.StoragePath) && !persistableDocument.NewlyImported)
		{
			flag = true;
			envoy.IsDeleted = true;
		}
		document.FinalizeClose();
		if (flag)
		{
			CloseChildDocuments(envoy);
			envoy.RemoveFromProject();
		}
		OpenDocuments.Remove(document);
		if (document is IDisposable disposable)
		{
			disposable.Dispose();
		}
		closeComplete?.Invoke(obj: true);
	}

	public void CloseAll(bool promptToSave, Action<bool> closeComplete)
	{
		if (ActiveAde != null)
		{
			ActiveAde.CloseAllDocuments(promptToSave, closeComplete);
			return;
		}
		List<Document> list = new List<Document>();
		foreach (Document openDocument in OpenDocuments)
		{
			list.Add(openDocument);
		}
		if (promptToSave)
		{
			OnCloseNext(success: true, list.GetEnumerator(), closeComplete);
			return;
		}
		foreach (Document item in list)
		{
			CloseDocument(item, promptToSave: false, null);
		}
		closeComplete?.Invoke(obj: true);
	}

	[Todo("steveno", "Thesavepromptshouldnotbehard-codedtohaveadialogtitleofLabVIEW")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "LabVIEW", Justification = "TODO")]
	public void PromptToSaveOnClose(Document document, bool prompt, SaveComplete saveComplete)
	{
		if (document is IPersistableDocument { IsDirty: not false })
		{
			if (prompt && !FeatureSet.SaveAllDocumentsOnCloseWithoutPrompt)
			{
				YesNoCancelDialog dialog = new YesNoCancelDialog(string.Format(CultureInfo.CurrentCulture, NationalInstruments.Shell.Resources.DocumentManager.SavePrompMessagetFormat, new object[1] { document.DocumentName }));
				dialog.ShowModal((DependencyObject)(object)Application.Current.RootVisual, (BaseWindow who, object state) =>
				{
					//IL_001c: Unknown result type (might be due to invalid IL or missing references)
					ProcessCloseDialog(document, dialog.Result, saveComplete);
				}, null);
			}
			else
			{
				ProcessCloseDialog(document, (MessageBoxResult)6, saveComplete);
			}
		}
		else if (saveComplete != null)
		{
			saveComplete(success: true, null);
		}
	}

	public void SaveDocument(Document document, string storagePath, SaveComplete saveComplete)
	{
		if (document.Envoy is IReferencedFileProjectItem { Persistent: not false } referencedFileProjectItem)
		{
			if (referencedFileProjectItem != null)
			{
				SaveDocument(referencedFileProjectItem, storagePath, saveComplete);
			}
		}
		else
		{
			saveComplete?.Invoke(success: false, null);
		}
	}

	public void SaveAll(Action<bool> saveComplete)
	{
		if (ActiveProject.StorageManager is ZipStorageManager)
		{
			ZipStorageManager zipStorageManager = (ZipStorageManager)ActiveProject.StorageManager;
			if (zipStorageManager.BackingStorageFilename == null && !zipStorageManager.SavingToMemoryOnlyInProgress)
			{
				zipStorageManager.BackingStorageManager.PromptForStorageName(new PromptForStorageNameOptions(null)
				{
					PromptForOpen = false,
					OpenStream = false,
					Pattern = Project.GetSingleFileZipFileNamePattern(Host)
				}, null, (IEnumerable<FileStreamInfo> files, Exception errorInfo) =>
				{
					if (errorInfo == null && files != null && files.Any() && !string.IsNullOrEmpty(files.First().StorageName))
					{
						zipStorageManager.BackingStorageFilename = files.First().StorageName;
						SaveAll(saveComplete);
					}
					else if (saveComplete != null)
					{
						saveComplete(obj: false);
					}
				});
				return;
			}
		}
		if (!SaveUnnamed((bool success) =>
		{
			if (success)
			{
				((DependencyObject)ActiveAde).Dispatcher.BeginInvoke((Delegate)(Action)(() =>
				{
					SaveAll(saveComplete);
				}), (object[])null);
			}
			else if (saveComplete != null)
			{
				saveComplete(obj: false);
			}
		}))
		{
			ActiveProject.StorageManager.BeginBatchSave();
			IEnumerator<IReferencedFileProjectItem> enumerator = ActiveProject.GetDescendantsDepthFirst(null).OfType<IReferencedFileProjectItem>().GetEnumerator();
			OnSaveNext(enumerator, forceSave: false, lastSuccess: true, null, saveComplete);
		}
	}

	public void SaveProject(SaveComplete saveComplete)
	{
		if (string.IsNullOrEmpty(Project.StoragePath))
		{
			SaveUnsavedProjectAs(saveComplete);
		}
		else
		{
			Project.Save(null, saveComplete);
		}
	}

	public void EditDocument(Document document, bool activateExisting)
	{
		if (ActiveAde != null)
		{
			ActiveAde.EditDocument(document, activateExisting, ActivationFocusMode.AlwaysFocus);
		}
	}

	public DocumentEditor EditDocumentInNewDocumentEditor(Document document)
	{
		DocumentEditor documentEditor = new DocumentEditor(ActiveAde);
		documentEditor.EditDocument(document, null, usePrimaryEditor: true, hosted: true);
		return documentEditor;
	}

	public IHostedDocumentEditor CreateHostedEditor(Document document)
	{
		DocumentEditor documentEditor = new DocumentEditor(ActiveAde);
		documentEditor.EditDocument(document, null, usePrimaryEditor: true, hosted: true);
		DocumentRootHostedWindow documentRootHostedWindow = null;
		DocumentRootHostedWindow documentRootHostedWindow2 = null;
		try
		{
			documentRootHostedWindow = new DocumentRootHostedWindow(ActiveAde);
			documentRootHostedWindow.DocumentEditor = documentEditor;
			documentRootHostedWindow2 = documentRootHostedWindow;
			documentRootHostedWindow = null;
			return documentRootHostedWindow2;
		}
		finally
		{
			documentRootHostedWindow?.Dispose();
		}
	}

	private void OnGetSourceFileForExportProject(Stream outputStream)
	{
		if (ActiveProject.StorageManager is ZipStorageManager zipStorageManager)
		{
			zipStorageManager.CopyZipToStream(outputStream);
			return;
		}
		ZipStorageManager zipStorageManager2 = Host.CreateInstance<ZipStorageManager>();
		IEnumerable<SourceFileReference> enumerable = from item in _project.GetDescendantsDepthFirst(null).OfType<SourceFileReference>()
			where item.Persistent
			select item;
		IActiveTransaction activeTransaction = Project.TransactionManager.BeginTransaction("Set names for Export Project", TransactionPurpose.User);
		Project.UpdateStorageManager(null, migrateProjectItems: false);
		Dictionary<string, byte[]> dictionary = new Dictionary<string, byte[]>();
		string text = Project.StoragePath;
		if (string.IsNullOrEmpty(text))
		{
			text = "Project".AddPathExtensionIfNeeded(Project.GetFileNamePattern(Host));
		}
		else if (zipStorageManager2.ValidateStoragePath(text) != StoragePathValidationResult.NoError)
		{
			text = Path.GetFileName(text);
		}
		foreach (SourceFileReference item in enumerable)
		{
			if (string.IsNullOrEmpty(item.StoragePath))
			{
				IDocumentTypeInfo documentTypeInfo = GetDocumentTypeInfo(item);
				if (documentTypeInfo != null)
				{
					string leaf = item.Name.Leaf;
					string text2 = leaf.AddPathExtensionIfNeeded(documentTypeInfo.FileExtension);
					if (leaf != text2)
					{
						text2 = Project.GetUniqueStorageName(text2);
					}
					item.FullStoragePath = text2;
				}
			}
			else if (zipStorageManager2.ValidateStoragePath(item.RelativeStoragePath) == StoragePathValidationResult.NoError)
			{
				item.FullStoragePath = item.RelativeStoragePath;
			}
			else
			{
				string fullStoragePath = item.FullStoragePath;
				string fileName = Path.GetFileName(fullStoragePath);
				item.FullStoragePath = fileName;
			}
		}
		dictionary.Add(text, ActiveProjectFile.Save());
		foreach (SourceFileReference item2 in enumerable)
		{
			if (item2.ReferencedFileLoaded)
			{
				dictionary.Add(item2.StoragePath, item2.ReferencedFile.Save());
			}
		}
		activeTransaction.Cancel();
		ZipOutputStream zipOutputStream = new ZipOutputStream(outputStream);
		zipOutputStream.IsStreamOwner = false;
		using ZipOutputStream zipOutputStream2 = zipOutputStream;
		foreach (KeyValuePair<string, byte[]> item3 in dictionary)
		{
			ZipEntry zipEntry = new ZipEntry(item3.Key);
			zipEntry.Size = item3.Value.Length;
			zipOutputStream2.PutNextEntry(zipEntry);
			zipOutputStream2.Write(item3.Value, 0, item3.Value.Length);
		}
		zipOutputStream2.Finish();
	}

	public void ExportProjectToZipStream(Stream resultStream, Action<bool> exportComplete)
	{
		IEnumerable<SourceFileReference> enumerable = from item in _project.GetDescendantsDepthFirst(null).OfType<SourceFileReference>()
			where item.Persistent
			select item;
		bool flag = false;
		foreach (SourceFileReference item in enumerable)
		{
			if (!item.ReferencedFileLoaded)
			{
				flag = true;
				item.BeginGetSourceFile(null, null);
			}
		}
		bool exportSucceeded = true;
		if (flag && _project.StorageManager != null)
		{
			WaitForProjectLoad(_project.StorageManager, (bool success) =>
			{
				if (success)
				{
					OnGetSourceFileForExportProject(resultStream);
				}
				else
				{
					exportSucceeded = false;
				}
				if (exportComplete != null)
				{
					exportComplete(exportSucceeded);
				}
			});
		}
		else
		{
			OnGetSourceFileForExportProject(resultStream);
			if (exportComplete != null)
			{
				exportComplete(exportSucceeded);
			}
		}
	}

	public void EditDocument(Document document, Type initialEditorType, bool activateExisting)
	{
		if (ActiveAde != null)
		{
			ActiveAde.EditDocument(document, initialEditorType, activateExisting, ActivationFocusMode.AlwaysFocus);
		}
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	[Todo("steveno", "Transactiondescriptionneedslocalization")]
	public Document CreateNewDocument(string documentTypeName, Envoy parent)
	{
		return CreateNewDocument(documentTypeName, parent, persistent: true);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	[Todo("steveno", "Transactiondescriptionneedslocalization")]
	public Document CreateNewDocument(string documentTypeName, Envoy parent, bool persistent)
	{
		Envoy envoy = null;
		if (documentTypeName.Length == 0)
		{
			Lazy<IDocumentType, IDocumentTypeInfo> lazy = OrderedDocumentTypes.FirstOrDefault();
			if (lazy == null)
			{
				return null;
			}
			documentTypeName = lazy.Metadata.ModelDefinitionType;
		}
		IDocumentTypeInfo documentTypeInfo = GetDocumentTypeInfo(documentTypeName);
		if (documentTypeInfo == null)
		{
			return null;
		}
		using (IActiveTransaction transaction = ((Project.TransactionManager != null && Project.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? Project.TransactionManager.BeginTransaction("Add To Project", TransactionPurpose.User) : null))
		{
			if (parent == null)
			{
				parent = Project.DefaultTarget;
			}
			string identifier = documentTypeInfo.DefaultDocumentName;
			if (string.IsNullOrWhiteSpace(documentTypeInfo.DefaultDocumentName))
			{
				IDocumentType documentType = GetDocumentType(documentTypeName);
				identifier = documentType.OverrideDefaultDocumentName;
			}
			envoy = parent.AddNewSourceFileReference(documentTypeName, new QualifiedName(identifier), persistent);
			transaction.CheckNullCommit();
		}
		return BindDocument(envoy);
	}

	public Document GetDocumentByName(string documentName)
	{
		foreach (Document openDocument in OpenDocuments)
		{
			if (string.Equals(openDocument.DocumentName, documentName))
			{
				return openDocument;
			}
		}
		throw new ArgumentException(NationalInstruments.Shell.Resources.DocumentManager.Error_NoDocumentMatchesName, documentName);
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public void DeleteSourceFileReference(SourceFileReference sourceFile, bool prompt, SaveComplete deleteComplete)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Invalid comparison between Unknown and I4
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		if (ActiveAde != null)
		{
			SaveComplete deleteComplete2 = (bool success, Exception error) =>
			{
				//IL_0001: Unknown result type (might be due to invalid IL or missing references)
				//IL_001e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0020: Invalid comparison between Unknown and I4
				//IL_0018: Unknown result type (might be due to invalid IL or missing references)
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				MessageBoxResult val2 = (MessageBoxResult)1;
				if (prompt && !success)
				{
					val2 = NIMessageBox.Show(NationalInstruments.Shell.Resources.DocumentManager.Error_DeleteFailedMessage, NationalInstruments.Shell.Resources.DocumentManager.Error_DeleteFailedTitle, (MessageBoxButton)1);
				}
				if ((int)val2 == 1)
				{
					sourceFile.RemoveFromProject();
				}
				if (!string.IsNullOrEmpty(Project.StoragePath) && FeatureSet.WebUIBuilderSavingIdiosyncrasiesEnabled)
				{
					SaveProject(null);
					Project.StorageManager.EndBatchSave(((DependencyObject)ActiveAde).Dispatcher, ShowSaveErrorIfNeeded);
				}
				if (deleteComplete != null)
				{
					if (((DependencyObject)ActiveAde).Dispatcher != null)
					{
						((DependencyObject)ActiveAde).Dispatcher.BeginInvoke((Delegate)deleteComplete, new object[2] { success, error });
					}
					else
					{
						deleteComplete(success, error);
					}
				}
			};
			List<SourceFileReference> list = sourceFile.Children.OfType<SourceFileReference>().ToList();
			MessageBoxResult val = (MessageBoxResult)1;
			if (prompt)
			{
				string messageBoxText = string.Format(CultureInfo.CurrentCulture, (Enumerable.Count(list) > 1) ? NationalInstruments.Shell.Resources.DocumentManager.DeletePromptMultipleFormat : NationalInstruments.Shell.Resources.DocumentManager.DeletePromptOneFormat, new object[1] { sourceFile.Name });
				val = NIMessageBox.Show(messageBoxText, NationalInstruments.Shell.Resources.DocumentManager.DeletePromptTitle, (MessageBoxButton)1);
			}
			if ((int)val == 1)
			{
				sourceFile.IsDeleted = true;
				CloseChildDocuments(sourceFile);
				Document alreadyBoundDocument = GetAlreadyBoundDocument(sourceFile);
				if (alreadyBoundDocument != null)
				{
					CloseDocument(alreadyBoundDocument, promptToSave: false, null);
				}
				if (!string.IsNullOrEmpty(Project.StoragePath) && FeatureSet.WebUIBuilderSavingIdiosyncrasiesEnabled)
				{
					ActiveProject.StorageManager.BeginBatchSave();
				}
				sourceFile.DeleteReferencedFile();
				sourceFile.RemoveFromProject();
				OnDeleteNext(list.GetEnumerator(), lastSuccess: true, null, deleteComplete2);
			}
			else if (deleteComplete != null)
			{
				if (((DependencyObject)ActiveAde).Dispatcher != null)
				{
					((DependencyObject)ActiveAde).Dispatcher.BeginInvoke((Delegate)deleteComplete, new object[2] { false, null });
				}
				else
				{
					deleteComplete(success: false, null);
				}
			}
		}
		else if (deleteComplete != null)
		{
			deleteComplete(success: false, null);
		}
	}

	public void RemoveFromProject(Envoy envoy)
	{
		envoy.IsDeleted = true;
		CloseChildDocuments(envoy);
		Document alreadyBoundDocument = GetAlreadyBoundDocument(envoy);
		if (alreadyBoundDocument != null)
		{
			CloseDocument(alreadyBoundDocument, promptToSave: false, null);
		}
		envoy.RemoveFromProject();
	}

	[SuppressMessage("Microsoft.Naming", "CA1725:ParameterNamesShouldMatchBaseDeclaration", MessageId = "0#", Justification = "TODO")]
	public ImageSource GetIconForSourceFileReference(SourceFileReference envoy, DocumentTypeIconKind kind)
	{
		return GetImageForDocumentType(envoy.DocumentTypeIdentifier, kind);
	}

	public ImageSource GetIconForDocument(Document document, DocumentTypeIconKind kind)
	{
		return GetIconForDocumentType(document.Envoy.DocumentTypeIdentifier, kind);
	}

	public ImageSource GetIconForDocumentType(string modelDefinitionType, DocumentTypeIconKind kind)
	{
		return GetImageForDocumentType(modelDefinitionType, kind);
	}

	public IDocumentTypeInfo GetDocumentTypeInfo(string modelDefinitionType)
	{
		foreach (Lazy<IDocumentType, IDocumentTypeInfo> documentType in DocumentTypes)
		{
			if (documentType.Metadata.ModelDefinitionType == modelDefinitionType)
			{
				return documentType.Metadata;
			}
		}
		return null;
	}

	public IDocumentType GetDocumentType(string modelDefinitionType)
	{
		foreach (Lazy<IDocumentType, IDocumentTypeInfo> documentType in DocumentTypes)
		{
			if (documentType.Metadata.ModelDefinitionType == modelDefinitionType)
			{
				return documentType.Value;
			}
		}
		return null;
	}

	public IDocumentTypeInfo GetDocumentTypeInfo(Envoy envoy)
	{
		if (!string.IsNullOrEmpty(envoy.OverridingModelDefinitionType))
		{
			IDocumentTypeInfo documentTypeInfo = GetDocumentTypeInfo(envoy.OverridingModelDefinitionType);
			if (documentTypeInfo != null)
			{
				return documentTypeInfo;
			}
		}
		return GetDocumentTypeInfo(envoy.DocumentTypeIdentifier);
	}

	public string GetDocumentTypeFilenameFilter(string modelDefinitionType, string overridingModelDefinitionType)
	{
		string result = string.Empty;
		IDocumentTypeInfo documentTypeInfo = ((overridingModelDefinitionType != null) ? GetDocumentTypeInfo(overridingModelDefinitionType) : null);
		if (documentTypeInfo == null || string.IsNullOrEmpty(documentTypeInfo.FileExtension))
		{
			documentTypeInfo = GetDocumentTypeInfo(modelDefinitionType);
		}
		if (documentTypeInfo != null && !string.IsNullOrEmpty(documentTypeInfo.FileExtension))
		{
			result = GetDocumentFilenameFilter(documentTypeInfo);
		}
		return result;
	}

	[SuppressMessage("Microsoft.Naming", "CA1702:CompoundWordsShouldBeCasedCorrectly", MessageId = "Filename", Justification = "TODO")]
	public static string GetDocumentFilenameFilter(IDocumentTypeInfo documentTypeInfo)
	{
		return documentTypeInfo.Name.MakeFilenameFilter(documentTypeInfo.FileExtension);
	}

	public ICommand GetCreateNewCommand(string modelDefinitionType)
	{
		IDocumentTypeInfo documentTypeInfo = GetDocumentTypeInfo(modelDefinitionType);
		foreach (CreateNewRibbonCommand createNewCommand in CreateNewCommands)
		{
			if (createNewCommand.DocumentTypeInfo == documentTypeInfo)
			{
				return createNewCommand;
			}
		}
		return null;
	}

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Collections.Generic.List`1<NationalInstruments.SourceModel.Envoys.IReferencedFileProjectItem>", Justification = "TODO")]
	[SuppressMessage("Microsoft.Usage", "CA1806:DoNotIgnoreMethodResults", MessageId = "System.Collections.Generic.List`1<NationalInstruments.SourceModel.Envoys.IReferencedFileProjectItem>", Justification = "TODO")]
	[ScriptableMember]
	public string GetUnloadWarningMessage()
	{
		string result = string.Empty;
		bool flag = false;
		string text = string.Empty;
		if (ActiveProjectFile.TransactionManager.IsDirty)
		{
			flag = true;
			text = text + "  " + (string.IsNullOrEmpty(Project.StoragePath) ? Project.UntitledProjectName : Project.StoragePath) + "\n";
		}
		int num = 0;
		new List<IReferencedFileProjectItem>();
		foreach (IReferencedFileProjectItem item in ActiveProject.GetDescendantsDepthFirst(null).OfType<IReferencedFileProjectItem>())
		{
			if ((item.Persistent && string.IsNullOrEmpty(item.StoragePath)) || item.IsDirty)
			{
				flag = true;
				num++;
				if (num <= 8)
				{
					text = text + "    " + item.Name + "\n";
				}
			}
		}
		if (num > 8)
		{
			object obj = text;
			text = string.Concat(new object[4]
			{
				obj,
				"    ... (",
				num - 8,
				" more) ...\n"
			});
		}
		if (flag)
		{
			result = "Warning: Your project has unsaved changes which will be lost:\n" + text;
			result += "Please cancel and perform a Save All.";
		}
		return result;
	}

	[SuppressMessage("Microsoft.Design", "CA1031:DoNotCatchGeneralExceptionTypes", Justification = "Exceptions are shown to the user")]
	internal void ImportFiles(Dictionary<string, Stream> files)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<string, Stream> file in files)
		{
			if (!TryImportFile(file.Key, file.Value, null, openEditor: true))
			{
				string messageBoxText = "The selected files cannot be added to a project.";
				NIMessageBox.Show(messageBoxText, "Import Failed", (MessageBoxButton)0, justLogTheMessage: true);
			}
		}
	}

	public bool TryImportFile(string name, Stream stream, Envoy parent, bool openEditor)
	{
		try
		{
			LoadSourceFileFromStream(name, stream, (parent == null) ? Project.DefaultTarget : parent, openEditor);
		}
		catch (Exception)
		{
			return false;
		}
		return true;
	}

	private void PlatformInit()
	{
		_commands.Add(new CommandBinding(ShellCommands.ImportDocument, OnImport));
		_commands.Add(new CommandBinding(ShellCommands.ManageProjects, OnManageProjects));
		_commands.Add(new CommandBinding(ShellCommands.ImportProject, OnImportProject));
		_commands.Add(new CommandBinding(ShellCommands.ExportProject, OnExportProject));
		InitConfirmOnClose();
	}

	private void InitConfirmOnClose()
	{
		if (!Application.Current.IsRunningOutOfBrowser)
		{
			HtmlPage.RegisterScriptableObject("Bridge", (object)this);
			string id = HtmlPage.Plugin.Id;
			try
			{
				string text = string.Format(CultureInfo.InvariantCulture, "window.onbeforeunload = function () {{\r\n                          var slApp = document.getElementById('{0}');\r\n                          if (slApp != null)\r\n                          {{\r\n                            var result = slApp.Content.{1}.GetUnloadWarningMessage();\r\n                            if (result.length > 0)\r\n                                return result;\r\n                          }}\r\n                       }}", new object[2] { id, "Bridge" });
				HtmlPage.Window.Eval(text);
			}
			catch (InvalidOperationException)
			{
			}
		}
	}

	private void OnImportProject(object sender, ExecutedRoutedEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		OpenFileDialog val = new OpenFileDialog();
		val.Filter = Project.GetSingleFileZipFileNamePattern(Host);
		if (!val.ShowDialog().Value)
		{
			return;
		}
		FileStream stream = val.File.OpenRead();
		CloseProject(promptToSave: true, (bool success) =>
		{
			if (success)
			{
				ImportProjectFromZip(stream);
				ActiveAde.ShowToolWindow(StandardToolWindowIDs.ProjectExplorerWindowID, activate: true);
			}
		});
	}

	private void OnExportProject(object sender, ExecutedRoutedEventArgs e)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Expected Obj, but got Unknown
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		Stream resultStream = null;
		SaveFileDialog val = new SaveFileDialog();
		val.Filter = Project.GetSingleFileZipFileNamePattern(Host);
		if (val.ShowDialog().Value)
		{
			try
			{
				resultStream = val.OpenFile();
			}
			catch (DirectoryNotFoundException ex)
			{
				NIMessageBox.Show(ex.Message, "Error Opening File", (MessageBoxButton)0);
			}
			catch (IOException ex2)
			{
				NIMessageBox.Show(ex2.Message, "Error Opening File", (MessageBoxButton)0);
			}
		}
		if (resultStream != null)
		{
			ExportProjectToZipStream(resultStream, (bool success) =>
			{
				resultStream.Dispose();
			});
		}
	}

	private SourceFileReference LoadSourceFileFromStream(string itemId, Stream stream, Envoy parent, bool openEditor)
	{
		string uniqueStorageName = Project.GetUniqueStorageName(itemId);
		SourceFileReference sourceFileReference = null;
		using (IActiveTransaction activeTransaction = Project.TransactionManager.BeginTransaction("Load document", TransactionPurpose.User))
		{
			sourceFileReference = parent.AddNewSourceFileReference(stream, new QualifiedName(uniqueStorageName));
			activeTransaction.Commit();
		}
		Document document = null;
		try
		{
			document = BindDocument(sourceFileReference);
		}
		catch (InvalidOperationException)
		{
			sourceFileReference.RemoveFromProject();
			sourceFileReference = null;
			throw;
		}
		if (openEditor)
		{
			EditDocument(document, activateExisting: true);
		}
		return sourceFileReference;
	}

	private void OnImport(object sender, ExecutedRoutedEventArgs e)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Expected Obj, but got Unknown
		OpenFileDialog val = new OpenFileDialog();
		val.Filter = OpenDocumentFilter;
		string text = string.Empty;
		string[] array = val.Filter.Split(new char[1] { '|' });
		int num = 1;
		while (num < array.Length)
		{
			text += array[num];
			num += 2;
			if (num < array.Length)
			{
				text += ";";
			}
		}
		val.Filter = "All Supported (" + text + ")|" + text + "|" + val.Filter;
		val.Multiselect = true;
		bool? flag = val.ShowDialog();
		Dictionary<string, Stream> dictionary = new Dictionary<string, Stream>();
		if (!flag.Value)
		{
			return;
		}
		foreach (FileInfo file in val.Files)
		{
			dictionary.Add(file.Name, file.OpenRead());
		}
		ImportFiles(dictionary);
		ActiveAde.ShowToolWindow(StandardToolWindowIDs.ProjectExplorerWindowID, activate: true);
	}

	private void OnManageProjects(object sender, ExecutedRoutedEventArgs e)
	{
		ManageWebProjectsDialog manageWebProjectsDialog = Host.CreateInstance<ManageWebProjectsDialog>();
		if (ActiveProject.StorageManager is StorageServiceStorageManager { ProjectProvider: not null } storageServiceStorageManager)
		{
			manageWebProjectsDialog.OpenedProjects.Add(storageServiceStorageManager.ProjectProvider);
		}
		manageWebProjectsDialog.ShowModal((DependencyObject)(object)Application.Current.RootVisual, null, null);
	}
}
