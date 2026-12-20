using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Windows;
using System.Windows.Input;
using NationalInstruments.Core.Localization.Restricted;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Envoys;

namespace NationalInstruments.SourceModel.Shell;

public abstract class ApplicationFeatureSet : IApplicationFeatureSet
{
	public virtual string ApplicationName => LocalizationHelpers.GetLocalizedString(GetType(), "ApplicationName");

	public virtual bool ShowHomeRibbonTab => true;

	public virtual bool ShowProjectRibbonTab => true;

	public virtual bool ShowViewRibbonTab => true;

	public virtual bool StartRibbonMinimized => false;

	public virtual bool SingleDocumentEditor => false;

	public virtual string ProjectFileNamePattern => Project.DefaultFileNamePattern;

	public virtual string SingleFileZipProjectFileNamePattern => Project.DefaultSingleFileZipFileNamePattern;

	public virtual bool SaveAllDocumentsOnCloseWithoutPrompt => false;

	public virtual bool WebUIBuilderSavingIdiosyncrasiesEnabled => true;

	public virtual void InitializeApplicationWindow(FrameworkElement rootWindow)
	{
	}

	public virtual void InitializeProject(Project project)
	{
	}

	public virtual void InitializeTarget(TargetEnvoy target)
	{
	}

	public virtual bool AllowToolWindow(IToolWindowTypeInfo toolWindowID)
	{
		return true;
	}

	public virtual bool AllowStorageManager(IStorageTypeInfo storageTypeInfo)
	{
		if (Guid.Parse(storageTypeInfo.UniqueID) == StandardStorageTypeIDs.FileStorageID && !Application.Current.IsRunningOutOfBrowser)
		{
			return false;
		}
		return true;
	}

	public virtual ProjectSaveFormat GetProjectSaveFormats(IStorageTypeInfo storageTypeInfo)
	{
		return ProjectSaveFormat.Any;
	}

	public virtual IEnumerable<RibbonTab> CreateCustomRibbonTabs()
	{
		return null;
	}

	public virtual FrameworkElement GetWelcomeWindowContent()
	{
		return null;
	}

	public virtual void InitializeApplication(Application app)
	{
	}

	public virtual void CustomizeDefaultRibbonTabs(IEnumerable<RibbonTab> ribbonTab)
	{
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public virtual void PreviewCanExecute(object sender, CanExecuteRoutedEventArgs e)
	{
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public virtual void PreviewExecuted(object sender, ExecutedRoutedEventArgs e)
	{
	}
}
