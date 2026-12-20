using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using NationalInstruments.Composition;
using NationalInstruments.GuidedHelpFramework.Model;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.Block;
using NationalInstruments.X3.Model.NamedGlobalData;

namespace NationalInstruments.X3.X3VI.Design.ViewModel;

public class ProjectPageViewModel : INotifyPropertyChanged
{
	private ObservableCollection<ProjectPropertiesViewModel> _projectPropertiesViewModels;

	public FileFilter CurrentFileFilter { get; set; }

	[Import(typeof(ICompositionHost))]
	public ICompositionHost Host { get; set; }

	[Import(typeof(ArbitraryFileHelper))]
	public ArbitraryFileHelper ArbitraryFileHelper { get; set; }

	[Import(typeof(DaisyChainModel))]
	public DaisyChainModel DaisyChainModel { get; set; }

	[Import(typeof(ConfigTokens))]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public CurrentProjectSupport CurrentProjectSupport { get; set; }

	[Import]
	public NamedGlobalDataModelProvider NamedGlobalDataModelProvider { get; set; }

	[Import]
	public UserVisibleHelper UserVisibleHelper { get; set; }

	public ObservableCollection<ProjectPropertiesViewModel> ProjectPropertiesViewModels
	{
		get
		{
			return _projectPropertiesViewModels;
		}
		private set
		{
			if (value != _projectPropertiesViewModels)
			{
				_projectPropertiesViewModels = value;
				RaisePropertyChanged("ProjectPropertiesViewModels");
			}
		}
	}

	[Import]
	public IDocumentManager DocumentManager { get; set; }

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	public ProjectPageViewModel(ICompositionHost host)
	{
		host.CompositionContainer.SatisfyImportsOnce(this);
		_projectPropertiesViewModels = new ObservableCollection<ProjectPropertiesViewModel>();
		_projectPropertiesViewModels.CollectionChanged += _projectFiles_CollectionChanged;
	}

	private void _projectFiles_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
	{
		if (e.NewItems != null)
		{
			foreach (ProjectPropertiesViewModel newItem in e.NewItems)
			{
				newItem.PropertyChanged += ProjectFileViewModel_PropertyChanged;
			}
		}
		if (e.OldItems == null)
		{
			return;
		}
		foreach (ProjectPropertiesViewModel oldItem in e.OldItems)
		{
			oldItem.PropertyChanged -= ProjectFileViewModel_PropertyChanged;
		}
	}

	private void ProjectFileViewModel_PropertyChanged(object sender, PropertyChangedEventArgs e)
	{
		ProjectFileViewModel viewModel = sender as ProjectFileViewModel;
		if (viewModel == null || (!(e.PropertyName == "Show") && !(e.PropertyName == "TeacherOnly")) || (!viewModel.Name.EndsWith(".ev3p", StringComparison.OrdinalIgnoreCase) && !viewModel.Name.EndsWith(".ev3e", StringComparison.OrdinalIgnoreCase)))
		{
			return;
		}
		Envoy envoy = ArbitraryFileHelper.FindEnvoyInProject(viewModel.Name);
		if (e.PropertyName == "Show")
		{
			X3DocumentSettings.ChangeX3DocumentSettings(envoy, (X3DocumentSettings t) =>
			{
				t.ShowFileOnStartup = viewModel.Show;
			});
		}
		else if (e.PropertyName == "TeacherOnly")
		{
			X3DocumentSettings.ChangeX3DocumentSettings(envoy, (X3DocumentSettings t) =>
			{
				t.IsTeacherOnlyFile = viewModel.TeacherOnly;
			});
		}
	}

	internal void Refresh(FileFilter fileFilter)
	{
		CurrentFileFilter = fileFilter;
		ProjectPropertiesViewModels.Clear();
		if (fileFilter == FileFilter.Variables && NamedGlobalDataModelProvider.Model != null)
		{
			foreach (NamedGlobalDatum datum in NamedGlobalDataModelProvider.Model.Data)
			{
				ProjectPropertiesViewModels.Add(new ProjectVariableViewModel(datum.Name, datum.DatumType));
			}
			return;
		}
		foreach (Envoy item in ArbitraryFileHelper.GetEnvoysInProject())
		{
			AddFileViewModel(item);
		}
	}

	private void UpdateVMSettings(ProjectFileViewModel viewModel)
	{
		if (viewModel.Name.EndsWith(".ev3p", StringComparison.OrdinalIgnoreCase) || viewModel.Name.EndsWith(".ev3e", StringComparison.OrdinalIgnoreCase))
		{
			Envoy envoy = ArbitraryFileHelper.FindEnvoyInProject(viewModel.Name);
			viewModel.Show = X3DocumentSettings.ShouldShowFileOnStartup(envoy);
			viewModel.TeacherOnly = X3DocumentSettings.IsEnvoyTeacherOnlyFile(envoy);
		}
	}

	internal void AddVariableViewModel(string variableName, X3Type x3Type)
	{
		ProjectVariableViewModel item = new ProjectVariableViewModel(variableName, x3Type);
		ProjectPropertiesViewModels.Add(item);
	}

	private bool ShowInPrograms(Envoy envoy)
	{
		if (UserVisibleHelper.IsDataloggingAndDataloggingNotAllowed(envoy) && !ConfigTokens.EducationVersion)
		{
			return false;
		}
		string text = envoy.Name.ToString();
		if (!text.EndsWith(".ev3p", StringComparison.OrdinalIgnoreCase) && !text.EndsWith(".ev3e", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		if (text.EndsWith(".ev3p", StringComparison.OrdinalIgnoreCase))
		{
			string blockDefinitionNameFromProgramName = BlockCollectionModel.GetBlockDefinitionNameFromProgramName(text);
			if (ArbitraryFileHelper.DoesFileExistInProject(blockDefinitionNameFromProgramName))
			{
				return false;
			}
		}
		return true;
	}

	private bool ShowInSounds(Envoy envoy)
	{
		string text = envoy.Name.ToString();
		return text.EndsWith(".rsf", StringComparison.OrdinalIgnoreCase);
	}

	private bool ShowInImages(Envoy envoy)
	{
		string text = envoy.Name.ToString();
		return text.EndsWith(".rgf", StringComparison.OrdinalIgnoreCase);
	}

	private bool ShowInMyBlocks(Envoy envoy)
	{
		string text = envoy.Name.ToString();
		if (!text.EndsWith(".ev3p", StringComparison.OrdinalIgnoreCase))
		{
			return false;
		}
		string blockDefinitionNameFromProgramName = BlockCollectionModel.GetBlockDefinitionNameFromProgramName(text);
		if (!ArbitraryFileHelper.DoesFileExistInProject(blockDefinitionNameFromProgramName))
		{
			return false;
		}
		return true;
	}

	private bool ShouldShow(Envoy envoy)
	{
		if (CurrentFileFilter != FileFilter.AllDeveloper)
		{
			if (!ConfigTokens.TeacherVersion && X3DocumentSettings.IsEnvoyTeacherOnlyFile(envoy))
			{
				return false;
			}
			if (X3DocumentSettings.IsEnvoyHiddenDependency(envoy))
			{
				return false;
			}
		}
		switch (CurrentFileFilter)
		{
		case FileFilter.AllDeveloper:
			if (UserVisibleHelper.IsDataloggingAndDataloggingNotAllowed(envoy))
			{
				return ConfigTokens.EducationVersion;
			}
			return true;
		case FileFilter.Exportable:
			if (!ShowInPrograms(envoy) && !ShowInSounds(envoy) && !ShowInImages(envoy))
			{
				return ShowInMyBlocks(envoy);
			}
			return true;
		case FileFilter.Programs:
			return ShowInPrograms(envoy);
		case FileFilter.Images:
			return ShowInImages(envoy);
		case FileFilter.Sounds:
			return ShowInSounds(envoy);
		case FileFilter.MyBlocks:
			return ShowInMyBlocks(envoy);
		case FileFilter.Variables:
			return false;
		default:
			return false;
		}
	}

	private void AddFileViewModel(Envoy envoy)
	{
		if (ShouldShow(envoy))
		{
			ProjectFileViewModel projectFileViewModel = new ProjectFileViewModel(envoy);
			ProjectPropertiesViewModels.Add(projectFileViewModel);
			UpdateVMSettings(projectFileViewModel);
		}
	}

	internal void DeleteFile(string filename)
	{
		CurrentProjectSupport.DeleteFile(filename);
		int num = ProjectPropertiesViewModels.FindIndex((ProjectPropertiesViewModel a) => a.Name == filename);
		if (num >= 0)
		{
			ProjectPropertiesViewModels.RemoveAt(num);
		}
	}

	internal void DeleteVariable(string filename)
	{
		using (IActiveTransaction activeTransaction = NamedGlobalDataModelProvider.Model.TransactionManager.BeginTransaction("Delete Datum", TransactionPurpose.User))
		{
			NamedGlobalDataModelProvider.Model.DeleteDatum(filename);
			activeTransaction.Commit();
		}
		int num = ProjectPropertiesViewModels.FindIndex((ProjectPropertiesViewModel a) => a.Name == filename);
		if (num >= 0)
		{
			ProjectPropertiesViewModels.RemoveAt(num);
		}
	}

	private void RaisePropertyChanged(string propertyName)
	{
		if (PropertyChanged != null)
		{
			PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
		}
	}
}
