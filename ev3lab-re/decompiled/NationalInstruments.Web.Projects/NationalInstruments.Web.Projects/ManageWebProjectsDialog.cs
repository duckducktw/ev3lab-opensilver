using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.IO.IsolatedStorage;
using System.Windows;
using System.Windows.Controls;
using NationalInstruments.Composition;
using NationalInstruments.Core;
using NationalInstruments.Core.Platform;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.SourceModel.SilverlightSupport;
using NationalInstruments.SourceModel.Storage;
using NationalInstruments.Web.NiDotComServices;
using NationalInstruments.Web.StorageServices;
using NationalInstruments.Web.StorageServices.Project;

namespace NationalInstruments.Web.Projects;

public partial class ManageWebProjectsDialog : BaseWindow, INotifyPropertyChanged, IPartImportsSatisfiedNotification
{
	private class ProjectState
	{
		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
		public IProjectProvider ProjectProvider { get; private set; }

		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
		public ProjectMetadata ProjectMetadata { get; private set; }

		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
		[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
		public ProjectState(IProjectProvider projectProvider, ProjectMetadata projectMetadata)
		{
			ProjectProvider = projectProvider;
			ProjectMetadata = projectMetadata;
		}
	}

	private object _pendingOperationLock = new object();

	private int _pendingOperations;

	private string _baseTitle;








	[Import]
	public WebProjectErrorHelper ErrorHelper { get; set; }

	[Import(AllowDefault = true)]
	public ServiceState SessionState { get; set; }

	[Import(AllowDefault = true)]
	public IApplicationFeatureSet AppPersonality { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	[ImportMany]
	public IEnumerable<Lazy<IStorageType, IStorageTypeInfo>> StorageTypes { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<IProjectProvider> OpenedProjects { get; private set; }

	public ProjectMetadata SelectedProject => _projectViewer.SelectedProject;

	public ProjectServicesClient Client => _projectViewer.Client;

	private int PendingOperations
	{
		get
		{
			return _pendingOperations;
		}
		set
		{
			_pendingOperations = value;
			NotifyPropertyChanged("HasPendingOperations");
			NotifyPropertyChanged("HasNoPendingOperations");
		}
	}

	public bool HasPendingOperations => PendingOperations > 0;

	public bool HasNoPendingOperations => PendingOperations == 0;

	internal BaseWindow ActiveModalDialog { get; private set; }

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public ManageWebProjectsDialog()
	{
		InitializeComponent();
		_baseTitle = Title;
		_projectViewer.PropertyChanged += _projectViewer_PropertyChanged;
		OpenedProjects = new List<IProjectProvider>();
		((BindingHelper)((FrameworkElement)(object)this).FindResource("projectContext")).Value = _projectViewer;
		((BindingHelper)((FrameworkElement)(object)this).FindResource("self")).Value = this;
		Closing += OnClosing;
	}

	private void OnClosing(object sender, CancelEventArgs e)
	{
		_progressBar.IsIndeterminate = false;
	}

	private void _projectViewer_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		if (e.PropertyName == "SelectedStorageType")
		{
			StorageTypeData selectedStorageType = _projectViewer.SelectedStorageType;
			if (selectedStorageType != null && selectedStorageType.Metadata != null)
			{
				Title = _baseTitle + " - " + selectedStorageType.Metadata.Name;
			}
		}
	}

	public void OnImportsSatisfied()
	{
		Host.CompositionContainer.SatisfyImportsOnce(_projectViewer);
		_projectViewer.Initialize(null);
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnClose(object sender, RoutedEventArgs e)
	{
		Close();
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void Rename_Click(object sender, RoutedEventArgs e)
	{
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedProject == null)
		{
			return;
		}
		ProjectMetadata metadata = SelectedProject;
		IProjectProvider projectProvider = Client.CreateProjectProvider(metadata.Id);
		bool flag = true;
		foreach (IProjectProvider openedProject in OpenedProjects)
		{
			if (openedProject.Equals(projectProvider))
			{
				flag = false;
			}
		}
		if (flag)
		{
			ProjectState renState = new ProjectState(projectProvider, metadata);
			NotifyAsyncOperationBegin();
			renState.ProjectProvider.ReadItemAsync("Project.zip", (ReadItemCompletedEventArgs readZipArgs) =>
			{
				NotifyAsyncOperationEnd();
				RenameProjectDialog renameProjectDialog = null;
				StorageServiceStorageManager storageServiceStorageManager = _projectViewer.SelectedStorageType.StorageType.CreateStorageManager() as StorageServiceStorageManager;
				if (storageServiceStorageManager != null)
				{
					storageServiceStorageManager.ProjectProvider = projectProvider;
				}
				if (readZipArgs.Error == null)
				{
					ZipStorageManager zipStorageManager = Host.CreateInstance<ZipStorageManager>();
					zipStorageManager.SetZipStorage(readZipArgs.Stream);
					readZipArgs.Stream.Dispose();
					zipStorageManager.BackingStorageManager = storageServiceStorageManager;
					zipStorageManager.BackingStorageFilename = "Project.zip";
					renameProjectDialog = new RenameProjectDialog(metadata.ProjectName, zipStorageManager, Host);
				}
				else
				{
					if ((!(readZipArgs.Error is ServiceException) || ((ServiceException)readZipArgs.Error).ErrorCode != ErrorCode.FileNotFound) && !(readZipArgs.Error is FileNotFoundException) && !(readZipArgs.Error is IsolatedStorageException))
					{
						ShowError("Rename Project Failed", readZipArgs.Error);
						return;
					}
					renameProjectDialog = new RenameProjectDialog(metadata.ProjectName, storageServiceStorageManager, Host);
				}
				ActiveModalDialog = renameProjectDialog;
				renameProjectDialog.ShowModal(Host.GetExportedValue<IUserInterface>().ActiveRootVisual, OnRenameProjectComplete, renState);
			});
		}
		else
		{
			NIMessageBox.Show("Cannot rename - the selected project is currently open. Please close it and try again.");
		}
	}

	private void OnRenameProjectComplete(BaseWindow window, object state)
	{
		ProjectState renState = state as ProjectState;
		RenameProjectDialog dlg = window as RenameProjectDialog;
		ActiveModalDialog = null;
		if (!dlg.DialogOK)
		{
			return;
		}
		ZipStorageManager zipManager = dlg.StorageManager as ZipStorageManager;
		if (zipManager != null)
		{
			try
			{
				NotifyAsyncOperationBegin();
				zipManager.RenameItemInZip(renState.ProjectMetadata.RootItem, dlg.ProjectFileName, ((DependencyObject)this).Dispatcher, (bool success, Exception error) =>
				{
					NotifyAsyncOperationEnd();
					zipManager.Dispose();
					if (error != null)
					{
						ShowError("Rename Project Failed", error);
					}
					else
					{
						ProjectMetadata metadata = new ProjectMetadata(dlg._ProjectName.Text, dlg.ProjectFileName);
						NotifyAsyncOperationBegin();
						renState.ProjectProvider.SaveMetadataAsync(metadata, (SaveMetadataCompletedEventArgs smArgs) =>
						{
							NotifyAsyncOperationEnd();
							if (smArgs.Error == null)
							{
								_projectViewer.ReloadProjectPanel(renState.ProjectMetadata);
							}
							else
							{
								ShowError("Rename Project Failed", smArgs.Error);
							}
						});
					}
				});
				return;
			}
			catch (ArgumentException exception)
			{
				ShowError("Rename Project Failed", exception);
				return;
			}
		}
		RenameProjectNonZipBased(dlg, renState);
	}

	private void RenameProjectNonZipBased(RenameProjectDialog dlg, ProjectState renState)
	{
		NotifyAsyncOperationBegin();
		try
		{
			renState.ProjectProvider.RenameItemAsync(renState.ProjectMetadata.RootItem, dlg.ProjectFileName, (RenameItemCompletedEventArgs args) =>
			{
				NotifyAsyncOperationEnd();
				if (args.Error == null)
				{
					ProjectMetadata metadata = new ProjectMetadata(dlg._ProjectName.Text, dlg.ProjectFileName);
					NotifyAsyncOperationBegin();
					renState.ProjectProvider.SaveMetadataAsync(metadata, (SaveMetadataCompletedEventArgs smArgs) =>
					{
						NotifyAsyncOperationEnd();
						if (smArgs.Error == null)
						{
							_projectViewer.ReloadProjectPanel(renState.ProjectMetadata);
						}
						else
						{
							ShowError("Rename Project Failed", smArgs.Error);
						}
					});
				}
				else
				{
					ShowError("Rename Project Failed", args.Error);
				}
			});
		}
		catch (ArgumentException exception)
		{
			NotifyAsyncOperationEnd();
			ShowError("Rename Project Failed", exception);
		}
	}

	private void NotifyAsyncOperationBegin()
	{
		lock (_pendingOperationLock)
		{
			PendingOperations++;
		}
	}

	private void NotifyAsyncOperationEnd()
	{
		lock (_pendingOperationLock)
		{
			PendingOperations--;
		}
	}

	private void ShowError(string title, Exception exception)
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		WebProjectError errorMessage = ErrorHelper.GetErrorMessage(exception);
		string text = "Error: " + exception.Message;
		if (!string.IsNullOrEmpty(errorMessage.Error))
		{
			text = errorMessage.Error + "\n\n" + errorMessage.Suggestions + "\n\n" + text;
		}
		NIMessageBox.Show(text, title, (MessageBoxButton)0);
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void Export_Click(object sender, RoutedEventArgs e)
	{
		if (SelectedProject != null)
		{
			ProjectMetadata selectedProject = SelectedProject;
			IProjectProvider provider = Client.CreateProjectProvider(selectedProject.Id);
			ExportProjectDialog exportProjectDialog = Host.CreateInstance<ExportProjectDialog>();
			exportProjectDialog.Initialize(provider);
			ActiveModalDialog = exportProjectDialog;
			exportProjectDialog.ShowModal(Host.GetExportedValue<IUserInterface>().ActiveRootVisual, (BaseWindow win, object obj) =>
			{
				ActiveModalDialog = null;
			}, null);
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void Delete_Click(object sender, RoutedEventArgs e)
	{
		//IL_00af: Unknown result type (might be due to invalid IL or missing references)
		if (SelectedProject == null)
		{
			return;
		}
		ProjectMetadata selectedProject = SelectedProject;
		IProjectProvider projectProvider = Client.CreateProjectProvider(selectedProject.Id);
		bool flag = true;
		foreach (IProjectProvider openedProject in OpenedProjects)
		{
			if (openedProject.Equals(projectProvider))
			{
				flag = false;
			}
		}
		if (flag)
		{
			ConfirmProjectDeleteDialog confirmProjectDeleteDialog = new ConfirmProjectDeleteDialog(Host, projectProvider, selectedProject);
			ProjectState userState = new ProjectState(projectProvider, selectedProject);
			ActiveModalDialog = confirmProjectDeleteDialog;
			confirmProjectDeleteDialog.ShowModal(Host.GetExportedValue<IUserInterface>().ActiveRootVisual, OnDeleteProjectComplete, userState);
		}
		else
		{
			NIMessageBox.Show("Cannot delete - the selected project is currently open. Please close it and try again.");
		}
	}

	private void OnDeleteProjectComplete(BaseWindow window, object state)
	{
		ProjectState projectState = state as ProjectState;
		ConfirmProjectDeleteDialog confirmProjectDeleteDialog = window as ConfirmProjectDeleteDialog;
		ActiveModalDialog = null;
		if (confirmProjectDeleteDialog.DialogOK)
		{
			NotifyAsyncOperationBegin();
			projectState.ProjectProvider.DeleteAsync(projectState.ProjectMetadata, _projectProvider_DeleteCompleted);
		}
	}

	private void _projectProvider_DeleteCompleted(DeleteCompletedEventArgs e)
	{
		NotifyAsyncOperationEnd();
		if (e.Error == null)
		{
			ProjectMetadata item = e.UserState as ProjectMetadata;
			_projectViewer.ProjectCollection.Remove(item);
			_projectViewer.ReloadQuotaInfo();
		}
		else
		{
			ShowError("Delete Failed", e.Error);
			_projectViewer.ReloadProjectPanel(null);
		}
	}

}
