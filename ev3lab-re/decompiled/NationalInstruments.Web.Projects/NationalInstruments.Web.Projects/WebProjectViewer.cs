using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Input;
using NationalInstruments.Core.Platform.Restricted;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.SilverlightSupport;
using NationalInstruments.Web.StorageServices;
using NationalInstruments.Web.StorageServices.Project;
using NationalInstruments.Web.StorageServices.Quota;

namespace NationalInstruments.Web.Projects;

public partial class WebProjectViewer : UserControl, INotifyPropertyChanged
{
	private class DeleteProjectState
	{
		public IProjectProvider ProjectProvider { get; private set; }

		public ProjectMetadata ProjectMetadata { get; private set; }

		public DeleteProjectState(IProjectProvider projectProvider, ProjectMetadata projectMetadata)
		{
			ProjectProvider = projectProvider;
			ProjectMetadata = projectMetadata;
		}
	}

	private bool _canChangeStorageType;

	private bool _showStorageTypes;

	private ProjectServicesClient _client;

	private ObservableCollection<ProjectMetadata> _projectCollection;

	private QuotaData _quota;










	public ProjectServicesClient Client => _client;

	public ObservableCollection<ProjectMetadata> ProjectCollection => _projectCollection;

	public QuotaData Quota => _quota;

	public ProjectMetadata SelectedProject
	{
		get
		{
			return _Projects.SelectedItem as ProjectMetadata;
		}
		set
		{
			if (value != null)
			{
				_Projects.SelectedItem = value;
			}
		}
	}

	public StorageTypeData SelectedStorageType => ((Selector)_projectStorageLocation).SelectedItem as StorageTypeData;

	public bool ShowStorageTypes
	{
		get
		{
			return _showStorageTypes;
		}
		set
		{
			_showStorageTypes = value;
			NotifyPropertyChanged("ShowStorageTypes");
		}
	}

	public bool CanChangeStorageType
	{
		get
		{
			return _canChangeStorageType;
		}
		set
		{
			_canChangeStorageType = value;
			NotifyPropertyChanged("CanChangeStorageType");
		}
	}

	[Import]
	public WebProjectErrorHelper ErrorHelper { get; set; }

	[Import(AllowDefault = true)]
	public IApplicationFeatureSet AppPersonality { get; set; }

	[ImportMany]
	[SuppressMessage("Microsoft.Design", "CA1006:DoNotNestGenericTypesInMemberSignatures", Justification = "TODO")]
	public IEnumerable<Lazy<IStorageType, IStorageTypeInfo>> StorageTypes { get; set; }

	[SuppressMessage("Microsoft.Design", "CA1002:DoNotExposeGenericLists", Justification = "TODO")]
	public List<StorageTypeData> FilteredStorageTypes { get; private set; }

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "OK", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "OK", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	public bool DialogOK { get; private set; }

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<EventArgs> ProjectSelectionCommitted;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event EventHandler<EventArgs> ProjectSelectionChanged;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public WebProjectViewer()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Unloaded += WebProjectViewer_Unloaded;
	}

	private void WebProjectViewer_Unloaded(object sender, RoutedEventArgs e)
	{
		_progressBar.IsIndeterminate = false;
	}

	private void NotifyPropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "StorageService", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "StorageService", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "IStorageType", Justification = "TODO")]
	[SuppressMessage("Microsoft.Maintainability", "CA1506:AvoidExcessiveClassCoupling", Justification = "TODO")]
	[SuppressMessage("Microsoft.Naming", "CA2204:Literalsshouldbespelledcorrectly", MessageId = "IStorageType", Justification = "TODO")]
	public void Initialize(IStorageType storageType)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Expected Obj, but got Unknown
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Expected Obj, but got Unknown
		((BindingHelper)((FrameworkElement)(object)this).FindResource("self")).Value = this;
		((UIElement)this).KeyDown += OpenWebProjectDialog_KeyDown;
		_Projects.KeyEnterDown += _Projects_KeyEnterDown;
		_Projects.MouseDoubleClickRow += _Projects_MouseDoubleClickRow;
		_projectCollection = new ObservableCollection<ProjectMetadata>();
		_ProjectCollectionView.Source = ProjectCollection;
		_Projects.SelectionChanged += _Projects_SelectionChanged;
		FilteredStorageTypes = new List<StorageTypeData>();
		if (storageType == null)
		{
			foreach (Lazy<IStorageType, IStorageTypeInfo> storageType2 in StorageTypes)
			{
				bool flag = true;
				if (AppPersonality != null)
				{
					flag = AppPersonality.AllowStorageManager(storageType2.Metadata);
				}
				if (flag && storageType2.Value.CreateStorageManager() is StorageServiceStorageManager storageServiceStorageManager)
				{
					FilteredStorageTypes.Add(new StorageTypeData(storageType2.Value, storageType2.Metadata, storageServiceStorageManager.CreateProjectServicesClient()));
				}
			}
			FilteredStorageTypes.Sort((StorageTypeData x, StorageTypeData y) => x.Metadata.Weight.CompareTo(y.Metadata.Weight));
		}
		else
		{
			IStorageTypeInfo info = null;
			IEnumerable<Lazy<IStorageType, IStorageTypeInfo>> source = StorageTypes.Where((Lazy<IStorageType, IStorageTypeInfo> pair) => pair.Value == storageType);
			if (source.Count() > 0)
			{
				info = source.First().Metadata;
			}
			if (!(storageType.CreateStorageManager() is StorageServiceStorageManager storageServiceStorageManager2))
			{
				throw new InvalidOperationException("IStorageType must be StorageService based");
			}
			FilteredStorageTypes.Add(new StorageTypeData(storageType, info, storageServiceStorageManager2.CreateProjectServicesClient()));
		}
		((ItemsControl)_projectStorageLocation).ItemsSource = FilteredStorageTypes;
		CanChangeStorageType = FilteredStorageTypes.Count > 1;
		bool showStorageTypes = CanChangeStorageType;
		if (FilteredStorageTypes.Count == 1)
		{
			showStorageTypes = FilteredStorageTypes[0].Client is IQuota;
		}
		ShowStorageTypes = showStorageTypes;
		if (((PresentationFrameworkCollection<object>)(object)((ItemsControl)_projectStorageLocation).Items).Count > 0)
		{
			((Selector)_projectStorageLocation).SelectedIndex = 0;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void OnProjectStorageSelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		NotifyPropertyChanged("SelectedStorageType");
		ReloadProjectPanel(null);
	}

	private void _Projects_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (ProjectSelectionChanged != null)
		{
			ProjectSelectionChanged(this, EventArgs.Empty);
		}
		NotifyPropertyChanged("SelectedProject");
	}

	private void OnProjectSelectionCommited(object sender, EventArgs e)
	{
		if (ProjectSelectionCommitted != null)
		{
			ProjectSelectionCommitted(sender, e);
		}
	}

	private void OpenWebProjectDialog_KeyDown(object sender, KeyEventArgs e)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)e.Key == 3)
		{
			e.Handled = true;
			OnProjectSelectionCommited(this, EventArgs.Empty);
		}
	}

	private void _Projects_KeyEnterDown(object sender, KeyEventArgs e)
	{
		e.Handled = true;
		OnProjectSelectionCommited(this, EventArgs.Empty);
	}

	private void _Projects_MouseDoubleClickRow(object sender, MouseButtonEventArgs e)
	{
		e.Handled = true;
		OnProjectSelectionCommited(this, EventArgs.Empty);
	}

	public void ReloadProjectPanel(ProjectMetadata projectToSelect)
	{
		if (!(((Selector)_projectStorageLocation).SelectedItem is StorageTypeData storageTypeData))
		{
			return;
		}
		_client = storageTypeData.Client;
		((UIElement)_ProjectsPanel).Visibility = (Visibility)1;
		((UIElement)_ProjectsLoadingPanel).Visibility = (Visibility)0;
		_progressBar.IsIndeterminate = true;
		((UIElement)_ProjectsErrorPanel).Visibility = (Visibility)1;
		if (_client is IQuota)
		{
			((IQuota)_client).GetQuotaCompleted += _client_GetQuotaCompleted;
		}
		ReloadQuotaInfo();
		_client.GetProjectsForCurrentUserAsync(_client, (GetProjectsForCurrentUserCompletedEventArgs e) =>
		{
			if (e.UserState == _client)
			{
				_projectCollection.Clear();
				((UIElement)_ProjectsLoadingPanel).Visibility = (Visibility)1;
				_progressBar.IsIndeterminate = false;
				if (e.Error == null)
				{
					((UIElement)_ProjectsPanel).Visibility = (Visibility)0;
					((UIElement)_ProjectsErrorPanel).Visibility = (Visibility)1;
					IEnumerable<ProjectMetadata> projects = e.GetProjects();
					_projectCollection.AddRange(projects);
					ReloadQuotaInfo();
					if (projectToSelect != null)
					{
						ProjectMetadata projectMetadata = projects.Where((ProjectMetadata proj) => proj.Id == projectToSelect.Id).FirstOrDefault();
						if (projectMetadata != null)
						{
							SelectedProject = projectMetadata;
							_Projects.ScrollIntoView(projectMetadata, _Projects.Columns[0]);
						}
					}
					else if (_projectCollection.Count > 0)
					{
						_Projects.SelectedIndex = 0;
					}
					((Control)_Projects).Focus();
				}
				else
				{
					((UIElement)_ProjectsPanel).Visibility = (Visibility)1;
					((UIElement)_ProjectsErrorPanel).Visibility = (Visibility)0;
					WebProjectError errorMessage = ErrorHelper.GetErrorMessage(e.Error);
					((FrameworkElement)_ProjectsErrorPanel).DataContext = errorMessage;
					((Control)_ProjectsErrorPanel).Focus();
				}
			}
		});
	}

	public void ReloadQuotaInfo()
	{
		if (_client is IQuota)
		{
			IQuota quota = (IQuota)_client;
			((UIElement)_ProjectsQuotaPanel).Visibility = (Visibility)0;
			_quota = new QuotaData(_client is IQuotaIncrease);
			((BindingHelper)((FrameworkElement)(object)this).FindResource("quota")).Value = _quota;
			quota.GetQuotaAsync(null);
		}
		else
		{
			((UIElement)_ProjectsQuotaPanel).Visibility = (Visibility)1;
		}
	}

	private void _client_GetQuotaCompleted(object sender, GetQuotaCompletedEventArgs e)
	{
		if (e.Error == null)
		{
			_quota.AvailableQuotaMB = (double)e.AvailableQuotaBytes / 1048576.0;
			_quota.TotalQuotaMB = (double)e.TotalQuotaBytes / 1048576.0;
			_quota.UsedQuotaMB = (double)e.UsedQuotaBytes / 1048576.0;
		}
	}

	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	[SuppressMessage("Microsoft.Performance", "CA1811:AvoidUncalledPrivateCode", Justification = "TODO")]
	private void IncreaseQuota_Click(object sender, RoutedEventArgs e)
	{
		if (_client is IQuotaIncrease quotaIncrease && _quota != null)
		{
			long bytes;
			if (_quota.TotalQuotaMB < 20.0)
			{
				bytes = 20971520L;
			}
			else
			{
				bytes = ((!(_quota.TotalQuotaMB < 562949953421312.0)) ? 1073741824 : Convert.ToInt64(_quota.TotalQuotaMB * 2.0 * 1048576.0));
			}
			quotaIncrease.IncreaseQuota(bytes);
			quotaIncrease.GetQuotaAsync(null);
		}
	}

}
