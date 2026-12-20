using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.SourceModel.Common;

public interface IApplicationFeatureSet
{
	string ApplicationName { get; }

	bool ShowHomeRibbonTab { get; }

	bool ShowProjectRibbonTab { get; }

	bool ShowViewRibbonTab { get; }

	bool StartRibbonMinimized { get; }

	bool SingleDocumentEditor { get; }

	string ProjectFileNamePattern { get; }

	string SingleFileZipProjectFileNamePattern { get; }

	bool SaveAllDocumentsOnCloseWithoutPrompt { get; }

	bool WebUIBuilderSavingIdiosyncrasiesEnabled { get; }

	void InitializeApplicationWindow(FrameworkElement rootWindow);

	void InitializeApplication(Application app);

	void InitializeProject(Project project);

	void InitializeTarget(TargetEnvoy target);

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "ID", Justification = "TODO")]
	bool AllowToolWindow(IToolWindowTypeInfo toolWindowID);

	bool AllowStorageManager(IStorageTypeInfo storageTypeInfo);

	ProjectSaveFormat GetProjectSaveFormats(IStorageTypeInfo storageTypeInfo);

	IEnumerable<RibbonTab> CreateCustomRibbonTabs();

	[SuppressMessage("Microsoft.Design", "CA1024:UsePropertiesWhereAppropriate", Justification = "TODO")]
	FrameworkElement GetWelcomeWindowContent();

	void CustomizeDefaultRibbonTabs(IEnumerable<RibbonTab> ribbonTab);

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	void PreviewCanExecute(object sender, CanExecuteRoutedEventArgs e);

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	void PreviewExecuted(object sender, ExecutedRoutedEventArgs e);
}
