using System.ComponentModel.Composition;
using System.Linq;
using System.Windows;
using NationalInstruments.Composition;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.App;
using NationalInstruments.X3.Base;
using NationalInstruments.X3.Model;
using NationalInstruments.X3.Model.NamedGlobalData;
using NationalInstruments.X3.Model.ProjectOrigin;
using NationalInstruments.X3.X3VI.Design.View.ProjectProperties;

namespace NationalInstruments.X3.X3VI.Design;

[Export(typeof(IX3ProjectInitializer))]
public class X3ProjectItemInitializer : IX3ProjectInitializer
{
	private UserVisibleHelper _userVisibleHelper;

	public IDocumentManager DocumentManager => Host.GetExportedValue<IDocumentManager>();

	public IUserInterface UserInterface => Host.GetExportedValue<IUserInterface>();

	[Import]
	public ConfigTokens ConfigTokens { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	public UserVisibleHelper UserVisibleHelper
	{
		get
		{
			if (_userVisibleHelper == null)
			{
				_userVisibleHelper = Host.GetExportedValue<UserVisibleHelper>();
			}
			return _userVisibleHelper;
		}
	}

	public CurrentProjectSupport CurrentProjectSupport => Host.GetExportedValue<CurrentProjectSupport>();

	public RelativePathSupport RelativePathSupport => Host.GetExportedValue<RelativePathSupport>();

	public void Initialize(Project project, string templateProjectPath)
	{
		CurrentProjectSupport.CreateRunSelectedVirtualInstrument(project);
		ProjectSettings projectSettings = project.Children.OfType<ProjectSettings>().SingleOrDefault();
		using (IActiveTransaction transaction = ((project.TransactionManager != null && project.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? project.TransactionManager.BeginTransaction("Project Initialization and Mutation", TransactionPurpose.User) : null))
		{
			if (projectSettings == null)
			{
				projectSettings = Host.CreateInstance<ProjectSettings>();
				project.Children.Add(projectSettings);
			}
			if (!projectSettings.Children.Where((Element t) => t is NamedGlobalDataModel).Any())
			{
				NamedGlobalDataModel namedGlobalDataModel = Host.CreateInstance<NamedGlobalDataModel>();
				namedGlobalDataModel.InitializeNew();
				projectSettings.Children.Add(namedGlobalDataModel);
			}
			project.EnsureProjectOriginModelExists(Host);
			if (templateProjectPath != null)
			{
				project.ProjectOriginModel().Origin = RelativePathSupport.ComputeTemplateProjectOriginPath(templateProjectPath);
			}
			project.EnsureProjectPropertiesModelExists(Host);
			transaction.CheckNullCommit();
		}
		OpenFilesOnProjectOpen(project);
	}

	public void OpenFilesOnProjectOpen(Project project)
	{
		if (project != DocumentManager.ActiveProject)
		{
			return;
		}
		foreach (SourceFileReference item in project.GetDescendantsDepthFirst(null).OfType<SourceFileReference>())
		{
			if (item.Name.Head != "Activity.x3a" && X3DocumentSettings.ShouldShowFileOnStartup(item) && !X3DocumentSettings.IsEnvoyHiddenDependency(item) && !UserVisibleHelper.IsDataloggingAndDataloggingNotAllowed(item) && (ConfigTokens.TeacherVersion || !X3DocumentSettings.IsEnvoyTeacherOnlyFile(item)))
			{
				item.Edit();
			}
		}
		X3StudioWindow x3StudioWindow = (X3StudioWindow)(object)UserInterface.ActiveRootVisual;
		if (x3StudioWindow != null && x3StudioWindow.ActivityWindow != null && x3StudioWindow.ActivityWindow != null)
		{
			x3StudioWindow.ActivityWindow.LoadCurrentActivityIntoWindow();
		}
	}

	public FrameworkElement CreateWelcomeWindowContent()
	{
		return (FrameworkElement)(object)new ProjectPropertiesControl();
	}
}
