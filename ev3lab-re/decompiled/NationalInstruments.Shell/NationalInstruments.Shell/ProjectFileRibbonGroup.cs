using System;
using System.Diagnostics;
using System.Windows;
using NationalInstruments.ShellControls.Ribbon;
using NationalInstruments.SourceModel.Shell;

namespace NationalInstruments.Shell;

public partial class ProjectFileRibbonGroup : RibbonGroup
{
	public static readonly DependencyProperty DocumentManagerProperty = DependencyProperty.Register("DocumentManager", typeof(IDocumentManager), typeof(ProjectFileRibbonGroup), (PropertyMetadata)null);







	public IDocumentManager DocumentManager
	{
		get
		{
			return ((DependencyObject)this).GetValue(DocumentManagerProperty) as IDocumentManager;
		}
		set
		{
			((DependencyObject)this).SetValue(DocumentManagerProperty, (object)value);
		}
	}

	public ProjectFileRibbonGroup()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Expected Obj, but got Unknown
		InitializeComponent();
		((FrameworkElement)this).Loaded += HandleLoaded;
		_newProjectButton.Command = ShellCommands.NewProject;
		_openProjectButton.Command = ShellCommands.OpenProject;
		_saveAllButton.Command = ShellCommands.SaveAll;
		_closeProjectButton.Command = ShellCommands.CloseProject;
		_manageProjectsButton.Command = ShellCommands.ManageProjects;
	}

	private void HandleLoaded(object sender, RoutedEventArgs e)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Expected Obj, but got Unknown
		if (DocumentManager == null)
		{
			DocumentEditSite editSite = DocumentEditSite.GetEditSite((DependencyObject)(object)this);
			if (editSite != null)
			{
				((FrameworkElement)this).Loaded -= HandleLoaded;
				DocumentManager = editSite.Host.CompositionContainer.GetExportedValue<IDocumentManager>();
				DocumentManager.AddOpenProjectCommands(_openProjectButton);
			}
		}
	}

}
