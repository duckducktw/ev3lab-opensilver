using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Composition;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using NationalInstruments.Composition;
using NationalInstruments.LabVIEW.Design;
using NationalInstruments.Shell.Restricted;
using NationalInstruments.SourceModel.Common;
using NationalInstruments.SourceModel.Envoys;
using NationalInstruments.SourceModel.Modeling;
using NationalInstruments.SourceModel.Naming;
using NationalInstruments.SourceModel.Shell;
using NationalInstruments.X3.ClientInterfaces;

namespace NationalInstruments.X3.App;

[Export(typeof(IApplicationFeatureSet))]
[PartNotDiscoverable]
public class X3ApplicationFeatureSet : ApplicationFeatureSet, INotifyPropertyChanged
{
	public const string TargetTypePropertyName = "TargetType";

	private const string ViLibPrefix = "vi.lib_";

	private string _targetType;

	private static List<string> _allowedWindowIDs = new List<string> { "{BD4709B6-D2E4-4926-81F5-FF2EFBF0AFB6}", "{658190E3-007E-47FF-9226-9206294768DE}", "{F90D16E4-A3E1-451D-8B65-BAD963DB9E26}", "{CA8AB5D8-ECD0-4362-9B4D-74AE018E0E40}", "{8A701AFA-BE17-4099-81E7-58FF8548D3B9}", "{AE0A038B-306A-4FA0-A032-4D2452F4E00D}", "{0399FA8C-D9E6-4F22-AC7F-FA39E2E7368B}", "{40799628-A321-4BFB-AE40-19E2B8F0AD6C}", "{904b435c-a447-4a94-a5f8-d9317b9eaa83}" };

	public string TargetType
	{
		get
		{
			return _targetType;
		}
		private set
		{
			if (_targetType != value)
			{
				_targetType = value;
				RaisePropertyChanged("TargetType");
			}
		}
	}

	[Import]
	public AsyncTransactionAvoider AsyncTransactionAvoider { get; set; }

	[Import]
	public ICompositionHost Host { get; set; }

	[Import]
	public IClient Client { get; set; }

	[Import]
	public IX3ProjectInitializer X3ProjectInitializer { get; set; }

	public IDocumentManager DocumentManager => Host.GetExportedValue<IDocumentManager>();

	public override string ApplicationName => "X3";

	public override bool StartRibbonMinimized => true;

	public override string SingleFileZipProjectFileNamePattern => "EV3 Project".MakeFilenameFilter(".ev3");

	public override bool SaveAllDocumentsOnCloseWithoutPrompt => true;

	public override bool WebUIBuilderSavingIdiosyncrasiesEnabled => false;

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRE003:EventsHaveProtectedEventRaiserMethods", Justification = "TODO")]
	public event PropertyChangedEventHandler PropertyChanged;

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Vi", Justification = "TODO")]
	public void RefreshViLibForNewTarget(string newTargetType, Project project)
	{
		AsyncTransactionAvoider.DoActionWhenSafe(() =>
		{
			RefreshViLibForNewTargetCore(newTargetType, project);
		});
	}

	[SuppressMessage("Microsoft.Naming", "CA1709:IdentifiersShouldBeCasedCorrectly", MessageId = "Vi", Justification = "TODO")]
	public void RefreshViLibForNewTargetCore(string newTargetType, Project project)
	{
		if (!(newTargetType != TargetType))
		{
			return;
		}
		TargetType = newTargetType;
		InitializeViLib(project);
		foreach (SourceFile item in project.DefaultTarget.RootScope.Children.OfType<SourceFile>())
		{
			Definition definition = item.Envoy.Definition;
			foreach (IQualifiedDependency qualifiedDependency in definition.QualifiedDependencies)
			{
				if (!qualifiedDependency.QualifiedObjects.Any())
				{
					definition.Resolve(qualifiedDependency.Name);
				}
			}
			item.Envoy.QueryService<IVICompilerService>().FirstOrDefault()?.IncrementCompileCounter();
		}
	}

	private string GetViLibTargetFolderName()
	{
		return TargetType;
	}

	public X3ApplicationFeatureSet()
	{
		TargetType = "PBR";
	}

	public override void InitializeProject(Project project)
	{
		TargetEnvoy defaultTarget = project.AddNewTarget("VIVMTarget", new QualifiedName("VI Virtual Machine"));
		project.DefaultTarget = defaultTarget;
		TempAddReference(project, "NationalInstruments.VI.VirtualMachine.Runtime, Version=0.0.0.0");
		TempAddReference(project, "NationalInstruments.LabVIEW.CoreRuntime, Version=0.0.0.0");
		InitializeProjectCore(project, null);
	}

	[SuppressMessage("Microsoft.Usage", "CA1801:ReviewUnusedParameters", MessageId = "projectPath", Justification = "TODO")]
	public void InitializeProjectCore(Project project, string templateProjectPath)
	{
		if (project == DocumentManager.ActiveProject)
		{
			X3ProjectInitializer.Initialize(project, templateProjectPath);
		}
		InitializeViLib(project);
	}

	public override void InitializeApplicationWindow(FrameworkElement rootWindow)
	{
		base.InitializeApplicationWindow(rootWindow);
		X3ProjectInitializer.OpenFilesOnProjectOpen(DocumentManager.ActiveProject);
	}

	[SuppressMessage("Microsoft.Performance", "CA1822:MarkMembersAsStatic", Justification = "TODO")]
	private List<EmbeddedProjectReference> GetVILibs(Project project)
	{
		List<EmbeddedProjectReference> existingVILibs = new List<EmbeddedProjectReference>();
		project.ForEachDescendantOfType((Element a) => true, (EmbeddedProjectReference t) =>
		{
			existingVILibs.Add(t);
		});
		return existingVILibs;
	}

	private EmbeddedProjectReference GetCommonViLib(Project project)
	{
		return (from t in GetVILibs(project)
			where t.Name.Head.Equals("vi.lib_")
			select t).FirstOrDefault();
	}

	private EmbeddedProjectReference GetTargetSpecificViLib(Project project)
	{
		return (from t in GetVILibs(project)
			where t.Name.Head.Contains("vi.lib_") && !t.Name.Head.Equals("vi.lib_")
			select t).FirstOrDefault();
	}

	private void InitializeViLib(Project project)
	{
		Envoy defaultTarget = project.DefaultTarget;
		if (defaultTarget == null)
		{
			return;
		}
		using IActiveTransaction activeTransaction = ((project.TransactionManager != null && project.TransactionManager.ShouldBeginTransaction() == BeginTransactionState.ShouldBeginTransaction) ? project.TransactionManager.BeginTransaction("Refresh VILib", TransactionPurpose.User) : null);
		EmbeddedProjectReference commonViLib = GetCommonViLib(project);
		EmbeddedProjectReference targetSpecificViLib = GetTargetSpecificViLib(project);
		if (targetSpecificViLib != null)
		{
			DocumentManager.RemoveFromProject(targetSpecificViLib);
		}
		if (commonViLib == null)
		{
			AddViLib(defaultTarget, null);
		}
		AddViLib(defaultTarget, GetViLibTargetFolderName());
		activeTransaction?.Commit();
	}

	private static void AddViLib(Envoy envoy, string subfolderName)
	{
		envoy.AddNewEmbeddedProjectReference("NationalInstruments.X3.App.X3FolderLoaderDefinition", new QualifiedName("vi.lib_" + subfolderName));
	}

	private void TempAddReference(Project project, string referenceName)
	{
		AssemblyReference assemblyReference = Host.CreateInstance<AssemblyReference>();
		project.Children[0].Children.Add(assemblyReference);
		assemblyReference.Initialize(referenceName, null);
	}

	public override bool AllowToolWindow(IToolWindowTypeInfo toolWindowID)
	{
		return ListHelper.Find(_allowedWindowIDs, (string a) => a == toolWindowID.UniqueID) != null;
	}

	public override FrameworkElement GetWelcomeWindowContent()
	{
		return X3ProjectInitializer.CreateWelcomeWindowContent();
	}

	public override bool AllowStorageManager(IStorageTypeInfo storageTypeInfo)
	{
		string[] source = new string[2] { "{618EB4AF-0278-4CC9-ACFF-0A7390BD24EB}", "{2915D894-A7B9-4DC5-A9BB-7379BE9588FA}" };
		return Enumerable.Contains(source, storageTypeInfo.UniqueID);
	}

	private void RaisePropertyChanged(string propertyName)
	{
		PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public override void PreviewCanExecute(object sender, CanExecuteRoutedEventArgs e)
	{
		base.PreviewCanExecute(sender, e);
		_ = e.Command;
		if (!e.CanExecute && e.Command is RoutedCommand && object.ReferenceEquals(e.Command, DocumentCommands.DocumentTabDoubleClick))
		{
			e.CanExecute = true;
		}
	}

	[SuppressMessage("NationalInstruments.MeasurementStudio.Libraries", "LRM001:EventHandlerMethodsArePrivateOrProtected", Justification = "TODO")]
	public override void PreviewExecuted(object sender, ExecutedRoutedEventArgs e)
	{
		base.PreviewExecuted(sender, e);
		if (!e.Handled)
		{
			_ = e.Command;
			e.Handled = e.Command is RoutedCommand && object.ReferenceEquals(e.Command, DocumentCommands.DocumentTabDoubleClick);
			if (e.Handled)
			{
				object parameter = e.Parameter;
				AdornerLayer adornerLayer = AdornerLayer.GetAdornerLayer((UIElement)((parameter is UIElement) ? parameter : null));
				object parameter2 = e.Parameter;
				adornerLayer.Add(new DocumentNameEditorAdorner((FrameworkElement)((parameter2 is FrameworkElement) ? parameter2 : null), doSaveOnRename: false, adornerLayer));
			}
		}
	}
}
